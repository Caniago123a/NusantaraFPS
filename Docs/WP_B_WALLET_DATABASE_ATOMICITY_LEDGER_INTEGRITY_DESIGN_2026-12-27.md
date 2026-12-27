# WP-B Section 66 — wallet backend database atomicity and ledger integrity design

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`

## 1. Scope and repository evidence

Re-fetched and reviewed:
- `Backend/postgres/001_wallet_schema.sql`
- `Backend/postgres/002_economy_canonical_ledger_schema.sql`
- Section 55 SQL dependency/atomic transaction audit
- Section 65 idempotency retention/reconciliation contract
- Current wallet API and Master Project Bible

Repository currently contains two independent schema drafts:
- Migration 001: `wallet_balances`, `wallet_transfers`, `wallet_ledger`.
- Migration 002: `economy_transactions`, `economy_wallet_balances`, `economy_ledger_entries`, `economy_outbox`, plus purchase/award/order records.

They have no compatibility bridge or shared foreign-key graph. Section 55 already identifies migration 002 as the intended canonical economy architecture and migration 001 as legacy reference/prototype. This section preserves that decision; it does not deploy or alter either SQL file.

## 2. Canonical source-of-truth decision

For future backend implementation:
- Migration 002's transaction envelope + append-only ledger + balance projection + transactional outbox is the only planned authoritative economy write model.
- Migration 001 is legacy reference only. Do not activate both engines, dual-write to both, or treat their balances as interchangeable.
- The authoritative financial history is posted ledger entries linked to a committed economy transaction. `economy_wallet_balances` is a derived projection for efficient reads, not independent truth.
- Every wallet owner/actor column must ultimately mean stable Nusantara Account ID. Rename legacy `player_id` / `actor_player_id` vocabulary only through a reviewed additive migration before first deployment; never reinterpret existing production data without an identity migration plan.
- Unity Authentication Player ID is only an authentication principal mapped by the trusted backend. It is never a wallet owner key.

## 3. Required atomic transaction boundary

A single transfer command must execute within one database transaction. The commit boundary includes:
1. Claim sender-scoped idempotency key and validate canonical payload fingerprint.
2. Validate sender/recipient accounts and policy restrictions.
3. Lock all affected wallet rows in deterministic order.
4. Check source-bucket funds and checked integer arithmetic.
5. Insert one transaction envelope.
6. Insert exactly two ledger postings: sender debit and recipient credit, same amount and same bucket.
7. Update both wallet balance projections and revisions.
8. Mark transaction `posted` with server timestamp.
9. Insert one transactional outbox event for downstream notification/projection work.
10. Commit all writes together.

If any step fails before commit, roll back every mutation. Never return success before commit. A response lost after commit is recovered by the same idempotency key and original payload, not by a new transfer.

For transfers, `TopUp` maps to `top_up`; `TournamentReward` maps to `tournament_reward`. Both buckets are transferable, and the source bucket must not change. Ordinary matches do not mint diamonds.

## 4. Ledger invariants

The backend transaction engine and database enforcement/tests must guarantee:

### Transfer invariants
- Exactly two posted ledger lines for a simple player-to-player transfer.
- Exactly one debit and one credit.
- Equal positive amounts.
- Same bucket on both lines.
- Debit account is authenticated sender; credit account is validated recipient.
- Both lines reference the same transaction ID.
- Sender and recipient are different accounts.
- No balance can become negative.
- A posted transfer cannot be missing either ledger line.
- A transaction cannot be marked posted before all required postings and projection updates exist.

### General economy invariants
- Every ledger amount is a positive integer in BIGINT range.
- Bucket and operation combinations are valid (e.g. a player transfer has a debit and credit; a verified TopUp is a credit to top_up).
- Reversal/refund/chargeback uses compensating postings linked to the original transaction; posted history is never edited or deleted.
- Transaction idempotency is unique for authenticated actor + operation + idempotency key, with payload fingerprint comparison.
- Outbox event ID is unique and consumers deduplicate before side effects.

The existing migration 002 DDL provides useful primary/unique keys and row-level checks, but does not itself enforce all cross-row invariants (balanced postings, exact transfer line count, same-bucket pair, or account registry ownership). Comments describe requirements; comments are not database enforcement.

## 5. Locking and concurrency design

For a transfer touching two wallet rows:
1. Ensure both account/bucket rows exist using a concurrency-safe insert-if-absent operation.
2. Lock both rows in deterministic order by stable Account ID and bucket, independent of sender/recipient role.
3. Keep the lock order identical in every transaction path that touches multiple wallets.
4. Read the locked sender source-bucket balance and validate amount.
5. Update sender and recipient projection rows with checked arithmetic and increment revisions.
6. Write ledger postings and final transaction state before commit.

Do not rely on a prior unlocked balance read. Do not lock sender first and recipient second without ordering, because reciprocal transfers can deadlock. Handle database deadlock/serialization retry only at the backend transaction boundary with the same idempotency identity and a bounded policy.

The final debit should also be guarded by a database predicate equivalent to `balance >= amount`; a stale application check alone is insufficient. BIGINT overflow on recipient credit and revision increment must fail safely and roll back the entire command.

## 6. Idempotency integration

Use the Section 65 sender-scoped request identity:
- Unique key: authenticated stable sender Account ID + operation + idempotency key.
- Store a canonical, versioned payload fingerprint including recipient Account ID, source bucket and amount.
- Same key + same fingerprint returns the original final outcome without new ledger postings.
- Same key + different fingerprint returns the documented 409 response.
- Concurrent duplicates cannot both own execution.
- The idempotency outcome and ledger/projection commit must be atomic, or use a rigorously specified claim/recovery protocol that cannot expose a false final result.
- Do not delete an idempotency tombstone in a way that makes a late request executable again. Retention values remain unapproved and must not be guessed.

A long-running `PROCESSING` state must have a lease/recovery protocol. If all transfer writes occur in one database transaction, an uncommitted claim is not externally visible; if a separate claim transaction is used, its lease, fencing token, crash recovery and duplicate behavior must be designed explicitly. Do not mix these two models casually.

## 7. Database enforcement architecture to design before SQL implementation

The next SQL implementation review must choose and test an enforcement strategy for cross-row invariants. Candidate controls:
- Restrict direct table writes to a dedicated backend database role.
- Expose mutations only through reviewed stored procedures or one trusted transaction service.
- Add deferred constraint triggers or equivalent commit-time validation for posted transaction ledger shape and balance.
- Use foreign keys to a canonical account registry once its schema and lifecycle are approved.
- Add check constraints for local invariants (positive amounts, nonnegative balances, valid states, timestamp consistency).
- Add unique constraints for idempotency and source-event deduplication.
- Add append-only privileges/triggers for posted ledger history.
- Add reconciliation jobs that recompute projections from posted ledger entries and alert on divergence.

A normal row-level CHECK constraint cannot validate aggregate conditions across multiple ledger rows. Do not claim that a simple CHECK enforces balanced transactions. Any deferred trigger/procedure design must be tested under concurrent commits and rollback.

## 8. Balance projection and reconciliation

- Treat `economy_wallet_balances` as a projection maintained in the same transaction as ledger postings.
- Define one canonical sign convention: ledger direction determines whether a line adds or subtracts from a player's bucket; never infer direction from operation names.
- A reconciliation routine must recompute expected balance per Account ID and bucket from posted ledger entries, including approved opening balances and compensating reversals.
- Compare expected balance to the projection and revision metadata; record mismatch details in restricted operational logs and alert.
- Do not silently overwrite mismatches. Pause affected wallet mutations or enter a controlled repair workflow with an auditable adjustment transaction.
- Define opening-balance/import procedure before any legacy wallet migration; do not invent balances or silently copy from migration 001.
- Reconciliation must be repeatable and idempotent.

## 9. Transactional outbox

- Insert outbox event in the same database transaction as the posted transfer.
- Outbox payload contains only the minimum event data required; no bearer token, payment secret, or unnecessary private recipient data.
- Publisher may deliver more than once; consumers deduplicate by event ID and make side effects idempotent.
- A failed notification must not reverse a committed transfer.
- Outbox delivery status is operational metadata, not proof of ledger settlement.
- Restrict update privileges to the publisher role for delivery metadata; never allow it to edit ledger postings.

## 10. Identity, provenance and privacy

- Resolve sender Account ID from verified authentication server-side.
- Validate recipient Account ID against the canonical account registry and transfer eligibility.
- Both TopUp and TournamentReward buckets remain transferable; transfer credit must use the exact same source bucket as debit.
- Ordinary matches grant no diamonds.
- Sender receives only their own wallet snapshot. Reconciliation/status lookups are scoped to authenticated sender.
- Database credentials remain server-side; Android client never connects directly to PostgreSQL.
- Do not log raw access tokens, payment purchase tokens, private account attributes or full sensitive payloads.
- Restrict support and operator access; privileged adjustments require authorization, reason, audit record and compensating ledger entries.

## 11. Migration and rollout gates

Before any database migration is executed:
1. Confirm whether any environment has already applied migration 001 or 002; migration state is currently unknown.
2. Select and pin the PostgreSQL major version and hosting environment.
3. Finalize canonical account registry, foreign keys and Account ID migration.
4. Approve the single canonical economy schema and mark migration 001 legacy-only.
5. Design additive migrations; never rewrite an applied migration.
6. Implement transaction procedures/service, row privileges, append-only controls and cross-row ledger validation.
7. Implement idempotency retention and reconciliation contract from Section 65.
8. Build automated SQL integration tests for concurrency, rollback, deadlock, overflow, duplicate replay, partial failure and reconciliation.
9. Test backup/restore and operational recovery.
10. Complete security, privacy, payment-policy and legal review before production value is enabled.

## 12. Acceptance test matrix

Future PostgreSQL/backend tests must cover:
- Successful transfer creates exactly two equal, opposite, same-bucket postings and correct projections.
- Insufficient balance creates no partial transaction, ledger line or balance mutation.
- Failure after each write stage rolls back all writes.
- Reciprocal concurrent transfers do not deadlock indefinitely or overspend.
- Concurrent same-key requests execute once; same key/different payload rejects.
- Worker crash before commit leaves no partial posting; crash after commit is replayable.
- Recipient BIGINT overflow or revision overflow rolls back sender debit.
- Posted ledger rows cannot be updated/deleted by application role.
- Cross-row deferred invariant rejects unbalanced posted transfer.
- Projection reconciliation detects a deliberately introduced mismatch in a test fixture.
- Duplicate outbox delivery does not repeat downstream side effects.
- TopUp and TournamentReward provenance remains unchanged.
- Account identity and recipient privacy rules are enforced.
- Restore from backup reproduces ledger/projection consistency.

## 13. Changes and validation status

- Added this design report and a matching Master Project Bible entry only.
- No SQL migration, schema, trigger, procedure, index, role, grant, backend service, API/OpenAPI, C# code, test, fixture or UI was changed.
- No PostgreSQL parser, migration, database instance, concurrency test, backend/API test, Unity compilation/EditMode test, Android build, deployment or live transfer was run.
- Migration 002 remains a design draft and migration 001 remains legacy reference. No live wallet database or transfer capability is implied.
