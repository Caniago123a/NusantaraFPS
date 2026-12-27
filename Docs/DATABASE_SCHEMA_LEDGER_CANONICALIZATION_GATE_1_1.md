# NusantaraFPS — Database Schema & Ledger Canonicalization Gate 1.1

**Status:** schema design and repository documentation only. Migration has not been applied or executed.

## 1. Canonical bucket vocabulary

The database storage vocabulary is:
- `top_up`: equivalent provenance to legacy `TopUp` and `Purchased`.
- `tournament_reward`: equivalent provenance to legacy `TournamentReward` and `TournamentPrize`.

The mapping is semantic only; it must be implemented explicitly at API boundaries. Never infer a bucket from a transaction label alone. The bucket field is the source-of-funds provenance and must be preserved by transfers and reversals.

| Canonical DB bucket | Legacy C# / API labels | Meaning | Transferable |
|---|---|---|---|
| `top_up` | `TopUp`, `Purchased` | Verified purchase-origin diamonds | Yes |
| `tournament_reward` | `TournamentReward`, `TournamentPrize` | Finalized tournament award-origin diamonds | Yes |

No conversion occurs when transferred. A TopUp debit is credited as TopUp; a tournament reward debit is credited as tournament reward.

## 2. New additive schema draft

New file: `Backend/postgres/002_economy_canonical_ledger_schema.sql`.

It proposes:
- `economy_transactions`: operation envelope, actor, idempotency key, canonical payload hash, policy version and status.
- `economy_wallet_balances`: per-player/per-bucket nonnegative balance projection and revision.
- `economy_ledger_entries`: immutable posting lines for all economic operations.
- `verified_store_purchases`: provider verification references and purchase-token hash; no raw reusable token is stored.
- `verified_tournament_awards`: unique award ID and trusted finalization reference.
- `economy_store_orders`: server-resolved catalog revision, price and spend bucket.
- `economy_outbox`: transactional event delivery with consumer deduplication.

Migration 001 remains unchanged. If it is ever applied, do not rewrite it; migration 002 is a separate design draft and must be reviewed against the actual schema before deployment.

## 3. Ledger operation matrix

| Operation | Permitted source | Required authority | Posting |
|---|---|---|---|
| TopUp credit | top_up | Verified Google Play server receipt | Credit |
| Tournament reward credit | tournament_reward | Authenticated Tournament service + final award | Credit |
| Player transfer | either bucket | Authenticated wallet backend | Same-bucket debit + credit |
| Store purchase | approved spend bucket | Server catalog + ownership/price validation | Debit + inventory grant |
| Refund / chargeback | original purchase | Provider event/review | Compensating reversal |
| Admin adjustment | approved bucket | Privileged dual-control workflow | Audited compensating posting |

All amounts are positive integer diamond units. Direction is represented separately. Never mutate or delete posted ledger history.

## 4. Atomicity and idempotency

Every economic command must be one logical database transaction:
1. Verify session/service identity and derive actor from trusted credentials.
2. Canonicalize operation, actor, idempotency key and payload; calculate payload hash.
3. Resolve the source reference and reject duplicates.
4. Lock affected player/bucket rows in deterministic order.
5. Check account status, policy, amount, bucket, and available balance.
6. Write transaction envelope and all ledger lines.
7. Update balance projections and revisions.
8. Insert outbox event in the same DB transaction.
9. Mark transaction posted and commit.
10. Return success only after commit.

Retry with same key and same payload returns the original outcome. Same key with a different payload is a conflict. Any failed step rolls back all economic writes. External event delivery happens from the outbox after commit and consumers deduplicate by event ID.

## 5. Provenance and subsystem boundaries

- Identity service verifies user identity; it does not create economic balance.
- Billing service verifies provider purchase state; only wallet service posts TopUp credit.
- Tournament service verifies eligibility/results and signs award instruction; only wallet service posts TournamentReward credit.
- Store service resolves catalog and entitlement; wallet/inventory mutation must be atomic or use a recoverable transaction protocol.
- Match client, local practice bots, and client-reported results cannot mint XP or diamond.
- Wallet service does not determine match winners and does not accept arbitrary admin commands from game clients.

## 6. Important limits of this migration draft

The SQL file defines data structures and comments the required transaction rules. It does **not** provide:
- stored procedures or transaction implementation;
- database roles, grants, row-level security or triggers;
- verified auth/provider integration;
- a complete inventory ownership/grant schema;
- refund/chargeback event consumer;
- tournament service authentication/signature verifier;
- reconciliation worker, backup, restore, monitoring or production deployment.

The DDL must be syntax-checked and reviewed against the selected PostgreSQL version and provider before use. No claim is made that it has been executed.

## 7. Decisions intentionally left open

No invented policy values for transfer limits/cooldowns, spend priority between buckets, fees, product IDs, price/diamond packages, refund treatment for already-transferred funds, account-age restrictions, or retention. These require product approval, provider capability review, Google Play policy review, and applicable Indonesian legal/payment review.

## 8. Acceptance checklist — NOT RUN

- [ ] Migration 002 parses and applies on a disposable PostgreSQL version matching chosen hosting.
- [ ] Canonical bucket mapping round-trips without loss for all legacy enum/API values.
- [ ] TopUp and tournament reward balances remain separate; both transfer with source bucket unchanged.
- [ ] Transfer posts exactly two equal same-bucket ledger lines and cannot overspend under concurrency.
- [ ] Idempotent retry returns original result; changed payload with same key is rejected.
- [ ] Duplicate purchase token hash/provider order cannot credit twice.
- [ ] Unverified, wrong-package, wrong-product, refunded or revoked purchase cannot mint new spendable TopUp balance.
- [ ] Duplicate or unauthenticated tournament award cannot credit twice.
- [ ] Store debit cannot commit without its inventory grant; retry cannot duplicate either.
- [ ] Refund/chargeback creates compensating entries linked to original transaction; no ledger history mutation.
- [ ] Outbox consumer replay cannot repeat an external side effect.
- [ ] Reconciliation detects projection/ledger mismatch and restore test recovers consistent state.
- [ ] Least-privilege DB role cannot update/delete posted ledger entries.
- [ ] No database credential, provider secret, purchase token or signing key is present in client or repository.

## 9. Verified status

- [x] Existing migration 001 reviewed and left unchanged.
- [x] New additive schema draft 002 committed.
- [x] Canonical bucket mapping and operation matrix documented.
- [x] Master Bible and acceptance checklist updated.
- [ ] SQL execution/syntax validation — not run.
- [ ] Database deployment/migration — not done.
- [ ] API/backend transaction procedures — not implemented.
- [ ] Google Play verification/store/tournament award integrations — not implemented.
- [ ] Unity compile, Play Mode, Android build/device tests — not run.

**Gate 1.1 is a schema proposal and contract, not a live wallet database.**
