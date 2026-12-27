# WP-B — Wallet SQL dependency and atomic transaction audit (Section 55)

Date: 2026-12-27
Branch: `feature/faksi-skenario-nusantara`
Repository head audited: `20fcd44f324812cfeec79e2bb3abebeb5e625e05`
Scope: focused audit of all tracked `Backend/` files and wallet/economy integration documents. The recursive repository tree contained 228 tracked paths and was not truncated.

## 1. Scope and source artifacts

Backend artifacts present in the feature-branch tree:
- `Backend/postgres/001_wallet_schema.sql`
- `Backend/postgres/002_economy_canonical_ledger_schema.sql`
- `Backend/postgres/TRANSFER_TRANSACTION.md`

Additional contracts inspected:
- `Docs/WALLET_BACKEND_TRANSACTION_ENGINE_GATE_1_2.md`
- `Docs/WALLET_BACKEND_SECURITY_TEST_PLAN.md`
- `Docs/DIAMOND_WALLET_BACKEND_API.md`
- `Docs/DIAMOND_WALLET_OPENAPI.yaml`
- `Docs/DIAMOND_TRANSFER_BACKEND_SERVICE_CONTRACT.md`
- `Docs/WALLET_API_IDENTITY_INTEGRATION_GATE_1_3.md`
- `Docs/TOURNAMENT_AND_DIAMOND_ECONOMY.md`
- Section 54 database migration design.

No other tracked backend implementation file was present under `Backend/` in the inspected tree. This does not exclude external services, untracked files, or systems outside this repository.

## 2. SQL object inventory — migration 001

### Tables and keys

- `wallet_balances`: primary key `(player_id, bucket)`; nonnegative balance and revision checks.
- `wallet_transfers`: primary key `request_id`; positive amount and sender-not-recipient check; payload hash format check.
- `wallet_ledger`: identity primary key `ledger_id`; foreign key `transfer_id → wallet_transfers(request_id)`; unique `(transfer_id, player_id, entry_type)`; positive amount check.

### Indexes

- `wallet_transfers_sender_created_idx` on `(sender_player_id, created_at DESC)`.
- `wallet_transfers_recipient_created_idx` on `(recipient_player_id, created_at DESC)`.
- `wallet_ledger_player_created_idx` on `(player_id, created_at DESC, ledger_id DESC)`.

### Dependency and enforcement findings

- The only declared foreign key in this schema links ledger rows to transfer records. There is no account table or FK validating sender, recipient, balance owner, or ledger owner against a trusted Nusantara account registry.
- The schema does not itself enforce that each transfer has exactly one debit and one credit with identical amount and bucket. That remains a trusted transaction-engine responsibility and requires explicit tests/constraints or a reviewed database procedure.
- The transfer row stores the idempotency request ID, but the complete same-key/same-payload replay algorithm is described in comments, not implemented as a function or service.
- The SQL contains no declared trigger, stored procedure, view, row-level security policy, or grant/role setup.
- Column renames affect primary/unique constraint definitions and index definitions semantically, but object names may retain legacy wording. Object-name cleanup is separate from data correctness.

## 3. SQL object inventory — migration 002

### Tables, constraints, and relationships

- `economy_transactions`: primary key `transaction_id`; unique `(actor_player_id, operation, idempotency_key)`; payload hash and status/timestamp checks.
- `economy_wallet_balances`: primary key `(player_id, bucket)`; nonnegative balance and revision checks.
- `economy_ledger_entries`: primary key `entry_id`; FK `transaction_id → economy_transactions(transaction_id)`; unique `(transaction_id, line_number)`; positive amount check.
- `verified_store_purchases`: primary key `purchase_record_id`; unique purchase-token hash and provider order ID; optional unique transaction FK.
- `verified_tournament_awards`: primary key `award_id`; optional unique transaction FK.
- `economy_store_orders`: primary key `order_id`; optional unique transaction FK.
- `economy_outbox`: primary key `event_id`; FK to economy transaction.

### Indexes

- `economy_transactions_actor_created_idx` on `(actor_player_id, created_at DESC)`.
- `economy_ledger_player_history_idx` on `(player_id, created_at DESC, entry_id DESC)`.
- Partial `economy_ledger_source_reference_idx` on non-null source references.
- Partial `economy_outbox_pending_idx` on unpublished outbox rows.

### Dependency and enforcement findings

- Actor and account-owner columns have no FK to a canonical account table. Purchase and tournament award ownership is not relationally validated against a Nusantara account registry by these drafts.
- The ledger schema enforces unique transaction line numbers, but not balanced debit/credit totals, same-bucket transfer semantics, or valid account ownership by DDL alone.
- The transaction idempotency uniqueness scope is actor + operation + key. The payload-hash comparison and safe replay algorithm remain backend responsibilities.
- Purchase and award source references have uniqueness protections for selected identifiers, but fulfillment verification, account mapping, and atomic posting are not implemented in this SQL.
- No trigger, stored procedure, view, RLS policy, or grants/roles are declared in this draft.

## 4. Critical architecture finding: two transaction models

The repository contains two distinct SQL designs:
- Migration 001: `wallet_transfers`, `wallet_balances`, and `wallet_ledger`.
- Migration 002: `economy_transactions`, `economy_wallet_balances`, `economy_ledger_entries`, and `economy_outbox`.

They are not connected by declared foreign keys or a migration/compatibility bridge. If both were independently used as authoritative mutation paths, they could produce divergent wallet projections and duplicate/conflicting history. The transaction-engine Gate 1.2 describes the canonical economy transaction model, while the older transfer schema remains a separate draft.

**Decision for implementation planning:** do not activate both transaction engines. Treat migration 002's economy transaction envelope, balance projection, ledger, and outbox as the intended canonical architecture for future wallet/economy writes, subject to full design review. Migration 001 remains a legacy reference/prototype draft unless a future ADR explicitly chooses it. Do not delete or rewrite an applied migration; its deployment state is currently unknown.

## 5. Identity and documentation compatibility findings

- Current API v1 and OpenAPI use `accountId` and `recipientAccountId`; sender identity is derived from verified authentication.
- SQL migration drafts still use legacy `player_id`, `sender_player_id`, `recipient_player_id`, and `actor_player_id`. Section 53/54 require these to mean stable Nusantara Account IDs only, but no actual stored data has been verified.
- `Docs/WALLET_BACKEND_TRANSACTION_ENGINE_GATE_1_2.md` still uses `player_id` in prose and lock ordering. It needs an explicit terminology alignment to `account_id` / `actor_account_id` before implementation.
- `Docs/WALLET_API_IDENTITY_INTEGRATION_GATE_1_3.md` contains an older incompatible API shape: public `playerId`, `recipientPlayerId`, `bucket`, and legacy bucket strings. This conflicts with the later approved Section 51 v1 contract. Gate 1.3 must be marked superseded or revised before client/backend integration; do not implement both wire shapes as competing v1 contracts.
- The v1 API documents and SQL drafts do not yet share a concrete account registry FK because no canonical account database schema has been selected or implemented.

## 6. Atomic transfer design requirements

Before any transfer endpoint is implemented, one canonical command path must guarantee:
1. Verify caller credential and resolve stable Nusantara Account ID server-side.
2. Validate recipient Account ID, account state, transfer eligibility, amount, bucket, limits and self-transfer rule.
3. Reserve idempotency identity under unique `(actor_account_id, operation, idempotency_key)`.
4. Canonicalize the complete payload server-side; same key/same payload returns the original committed result, same key/different payload rejects.
5. Ensure both balance rows exist, then lock sender and recipient `(account_id, bucket)` rows in one deterministic global order.
6. Re-read locked balances; reject insufficient funds and BIGINT overflow.
7. In one database transaction, update both balance projections/revisions, append the matching debit and credit ledger lines, mark transaction posted, and insert one outbox event.
8. Commit before returning success. Any failure rolls back all economic writes.
9. Retry only the complete transaction with the same idempotency key after eligible deadlock/serialization failures.
10. Reconcile each account/bucket projection against posted ledger totals.

The source bucket must remain unchanged: both TopUp and TournamentReward diamonds are transferable, but each debit/credit pair stays in its original bucket. Ordinary matches grant no diamonds.

## 7. Recommended dependency order

1. Choose the canonical account registry and prove how verified Unity Player IDs map to stable Nusantara Account IDs.
2. Select one transaction architecture; current recommendation is migration 002's canonical economy model.
3. Complete a full SQL dependency and migration-state review against the actual PostgreSQL catalog before authoring executable DDL.
4. Align Gate 1.2 and Gate 1.3 documents with canonical AccountId and API v1 names.
5. Define account FK strategy and deletion/retention policy. Wallet/ledger history should not cascade-delete when an account is closed; use an approved tombstone/retention design.
6. Define and test database-level protections for balanced transfer postings and append-only ledger permissions.
7. Implement one trusted backend transaction service, then test concurrent requests, idempotent replay, deadlocks, insufficient funds, overflow, failures before/after commit, and outbox retries.
8. Only after those gates, coordinate C# DTO/transport migration and enable wallet UI.

## 8. Not performed

- No SQL DDL or migration was changed or executed.
- No live database, PostgreSQL catalog, migration registry, or provider was available.
- No triggers, stored procedures, RLS, grants, or account table were implemented.
- No backend API, serializer, C# source, Unity build, Android build, or online multiplayer test was performed.
- No claim is made that SQL drafts compile, that the transaction model is production safe, or that wallet transfer is active.

## Outcome

Section 55 identifies the SQL constraints, indexes, FK gaps, missing enforcement mechanisms, duplicate transaction architectures, and stale Gate 1.3 wire contract. The next safe task is documentation alignment and a decision record selecting one canonical transaction model, followed by a provider-specific disposable-database test plan. No production migration is authorized by this audit.
