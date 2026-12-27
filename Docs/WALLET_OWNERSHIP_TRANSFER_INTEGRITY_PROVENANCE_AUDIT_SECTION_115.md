# NusantaraFPS — Wallet Ownership, Transfer Integrity & Diamond Provenance Security Audit (Section 115)

**Date:** 27 December 2026  
**Branch:** `feature/faksi-skenario-nusantara`  
**Status:** Contract/documentation audit only. No wallet backend, database, payment provider, or live transfer is implemented.

## 1. Scope inspected

- `Docs/DIAMOND_WALLET_BACKEND_API.md`
- `Docs/WALLET_BACKEND_SECURITY_TEST_PLAN.md`
- `Docs/DIAMOND_WALLET_OPENAPI.yaml`
- `Docs/DIAMOND_WALLET_UI_FLOW.md`
- `Docs/NUSANTARAFPS_MASTER_PROJECT_BIBLE.md`

Existing contract already requires server-derived sender identity, atomic debit/credit, idempotency, append-only ledger, concurrency protection, positive integer amounts, and preservation of the two source buckets. Existing client DTO/service seams are not a deployed HTTP adapter.

## 2. Non-negotiable economy invariants

1. **TopUp diamonds are transferable.**
2. **TournamentReward diamonds are transferable.**
3. Transfer preserves provenance: TopUp remains TopUp; TournamentReward remains TournamentReward.
4. Provenance is retained for audit/accounting, never used to prohibit transfer based on source.
5. Ordinary matches do not grant diamonds.
6. Diamond transfer is in-game movement only; no cash-out is included.

## 3. Ownership and authorization

- Protected wallet operations require the Nusantara-issued game-session credential, not provider proof. Provider proof is exchange-only.
- Server derives sender account from the authenticated session on every request. Client-supplied sender/account IDs, Unity Player ID, public player ID, username, and display name cannot select wallet ownership.
- Recipient reference is a destination only, resolved through an approved privacy-safe lookup. It does not grant access to recipient wallet data.
- A session for Account A cannot read, debit, or mutate Account B wallet. Account restrictions and authorization are checked server-side.
- Wallet responses disclose only the authenticated player's balances. Sender responses never contain the recipient's balance or private identity data.

## 4. Transfer atomicity and idempotency

A committed transfer must be one atomic operation containing:
- one debit from the authenticated sender;
- one credit to the recipient;
- the same positive integer amount and same source bucket on both sides;
- one transfer identity linking the paired ledger postings;
- consistent balance/revision updates.

If any step fails before commit, no partial mutation may remain. Concurrent requests must not overspend a balance. Database-specific locking/isolation and bounded retry behavior must be selected and tested when a backend/database is chosen.

Idempotency is scoped to the authenticated sender. The server stores enough canonical request data/fingerprint to distinguish an exact retry from key reuse with a changed recipient, bucket, amount, or relevant payload. Exact replay returns the original result; changed-payload reuse is rejected. A timeout means outcome unknown: retry with the exact same key and payload, never create a new key blindly.

## 5. Ledger, reconciliation and correction

- Ledger postings are append-only for normal application roles.
- A completed transfer has balanced debit/credit postings with matching amount, bucket, and transfer reference.
- Balance snapshots must be maintained consistently with ledger writes.
- Reconciliation detects negative balances, missing/duplicate postings, bucket mismatches, orphan transfer rows, and balance-ledger drift.
- Reconciliation must not silently edit balances or history. Corrections require an approved privileged workflow and auditable compensating/reversal entries linked to the original event.
- Administrative adjustment must be separately authorized, reasoned, and audited.

## 6. Fraud, refund and dispute boundaries

Rate limits, account restrictions, anomaly monitoring, and any step-up authentication are server-side. Transfer limits, cooldowns, fees, account-age rules, and risk thresholds remain open; this audit sets no values.

The policy for refunds/chargebacks after purchased TopUp diamonds have been transferred remains unresolved. Do not silently claw back from an innocent recipient, freeze unrelated buckets, or rewrite ledger history without an approved product/legal policy and compensating-entry design. Support staff must not directly edit balances.

## 7. Contract alignment change

- Updated `Docs/DIAMOND_WALLET_BACKEND_API.md` with Section 115 ownership, idempotency, atomicity, ledger/reconciliation, privacy, timeout, and chargeback requirements.
- Updated `Docs/WALLET_BACKEND_SECURITY_TEST_PLAN.md` with additional NOT RUN staging tests.
- Updated `Docs/DIAMOND_WALLET_OPENAPI.yaml` so bearer credential format is not falsely fixed to JWT; the security description now identifies it as a Nusantara game-session credential while leaving its concrete format unspecified.
- No new endpoint, database engine/isolation level, migration, token format, transfer limit, payment provider, refund policy, or backend algorithm was invented.

## 8. Acceptance tests — NOT RUN

Tests now require proof of: session-only wallet access; forged sender rejection; cross-account isolation; exact idempotent replay; changed-payload key rejection; concurrency-safe non-negative balances; paired ledger invariants; rollback under injected failures; transferability of both buckets; immutable provenance; reconciliation detection; compensating-entry correction; recipient privacy; and secret redaction.

## 9. Verification boundary

The changed files are documentation/API contract artifacts only. No C# runtime code was changed. No Unity compilation or EditMode tests were run. No HTTP transport, wallet backend, database migration, payment integration, staging test, deployment, Android build, or live transfer was performed.

**Outcome:** The wallet security contract now explicitly protects account ownership, atomic movement, idempotency, ledger integrity, privacy, and provenance while preserving the user's approved rule that both diamond sources remain transferable.
