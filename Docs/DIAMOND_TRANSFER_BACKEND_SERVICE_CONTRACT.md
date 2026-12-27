# NusantaraFPS — Diamond Transfer Backend Service Contract

**Status: provider-agnostic backend design contract.** This document defines the required behavior of a future trusted service. It is not a deployed API, database schema, or live transfer implementation.

## 1. Locked product rules

1. Every diamond is transferable between players, including TopUp-origin diamonds and TournamentReward-origin diamonds.
2. `TopUp` and `TournamentReward` are canonical API provenance buckets; `Purchased` and `TournamentPrize` are legacy aliases only for audit and accounting, not transfer eligibility classes.
3. Ordinary matches do not award diamonds.
4. Tournament rewards are credited only from a verified, finalized tournament award.
5. Diamond purchases, tournament prize credits, Store debits, and player transfers are separate ledger event types.
6. Store bucket spending priority, transfer limits, fees, and self-transfer policy remain unapproved product decisions. The service must not invent values for them.

## 2. Trust boundary and identity

- Require a valid authenticated session and verify its issuer, audience, signature, expiry, revocation/session status, and required claims.
- Resolve the sender's internal `game_account_id` from the verified session. Never accept sender account ID, sender player ID, wallet owner ID, balance, or ownership from the request body.
- Resolve `recipientAccountId` (a stable Nusantara Account ID) to one active internal account on the server. If the product UI accepts a public player handle, resolve that handle server-side before constructing the canonical request. Do not reveal private account or provider identity data.
- Reject unknown, unavailable, restricted, or otherwise ineligible recipient accounts according to the account security policy.
- Re-check account transfer restrictions and session status immediately before committing.
- Apply rate limits and risk controls at account/session/network levels. Thresholds must be configured and approved server-side, not embedded in the client.

## 3. Request contract

The client intent contains only:
- `requestId`: bounded idempotency key generated for one user intent.
- `recipientAccountId`: stable Nusantara Account ID of the recipient.
- `sourceBucket`: exact string `TopUp` or `TournamentReward`.
- `amount`: positive integer diamond amount.

The client cannot set sender identity, account IDs, price, fee, balance, transaction ID, ledger direction, timestamps, or resulting ownership.

Validate identifier format and length, known bucket enum, positive amount, request size, and request schema version. Do not use floating-point values for diamond amounts.

## 4. Idempotency and replay protection

- Scope the idempotency key to the authenticated sender's internal account and operation type.
- Persist the request fingerprint and final result in the same database transaction as the wallet mutation.
- Same key + same normalized payload: return the exact previously committed result without another debit or credit.
- Same key + different payload: reject with an idempotency conflict; never reinterpret the old key.
- Concurrent requests with the same key must serialize to one committed transfer.
- Retain idempotency records for at least the full lifetime required by financial/audit policy; exact retention is a launch decision.
- A client timeout is an unknown outcome, not proof of failure. The client must retry with the same key or query the existing result, never create a new key automatically for the same intent.

## 5. Atomic transfer transaction

The service must perform the following as one ACID database transaction:

1. Authenticate sender and resolve recipient.
2. Claim or lock the sender-scoped idempotency record.
3. Load both internal accounts and the sender's selected provenance bucket.
4. Validate sender/recipient eligibility, selected-bucket available balance, amount, configured limits, and risk decision.
5. Apply any approved fee only if a versioned fee policy exists; absent an approved policy, do not invent or deduct a fee.
6. Debit the sender's selected bucket by the exact transfer amount.
7. Credit the recipient's matching provenance bucket by the exact amount, preserving the exact `TopUp` versus `TournamentReward` source bucket.
8. Append immutable debit and credit ledger entries linked by one transfer transaction/group ID, with both account references, bucket, amount, UTC server timestamp, and source PlayerTransfer.
9. Update both wallet revisions and store the idempotent response.
10. Commit once. If any step fails, roll back all wallet and ledger mutations.

Use row-level locking, serializable isolation, conditional balance updates, or equivalent database guarantees. When locking two accounts, use a deterministic internal account ordering to reduce deadlocks. A balance update must include a condition that prevents the selected bucket from becoming negative. Check integer overflow before crediting the recipient.

## 6. Ledger and provenance

Each transfer creates a paired immutable record:
- Sender side: selected bucket, PlayerTransfer, Debit, positive amount, recipient counterparty.
- Recipient side: same bucket, PlayerTransfer, Credit, positive amount, sender counterparty.
- Both sides share a transfer group/transaction identifier and server timestamp.
- Provenance is not converted during transfer. TopUp remains TopUp; TournamentReward remains TournamentReward. Legacy storage/API aliases must be translated only by an explicit versioned adapter.
- Corrections or reversals are new audited compensating entries linked to the original transfer. Never silently edit or delete committed ledger history.
- A transfer must not mint or destroy diamonds. Without fees, total balance across sender and recipient remains conserved per provenance bucket.

## 7. Response and client behavior

- Return a stable transaction ID, accepted/rejected state, safe error code, and the authenticated sender's updated wallet snapshot/revision.
- Never return the recipient's private wallet balance or ledger.
- The response must be emitted only after commit. A rolled-back transaction must never be reported as accepted.
- Client displays success only after an authenticated trusted service response passes DTO validation.
- On timeout, show pending/unknown and reconcile using the same idempotency key. Do not optimistically debit or credit.
- Do not expose detailed anti-fraud signals or private recipient-account status in error messages.

## 8. Required backend security and consistency tests

- Unauthenticated, expired, wrong-issuer, wrong-audience, revoked, and malformed sessions are rejected.
- Sender identity in a forged request body is ignored or rejected; the session account remains authoritative.
- Unknown, self, restricted, and unavailable recipients follow the explicitly approved policy without account enumeration.
- Both TopUp and TournamentReward balances can be transferred.
- Insufficient balance in the selected bucket rejects the request even if the other bucket has funds, unless a future explicit product rule changes the request semantics.
- Zero, negative, fractional, overflow, malformed, and excessive amounts are rejected.
- Concurrent transfers cannot spend the same balance twice or produce negative balances.
- Same idempotency key and same payload returns one stable result; same key with changed payload is rejected.
- A crash/failure at every transaction step leaves either all paired ledger/wallet changes committed or none.
- Sender debit and recipient credit use the same provenance bucket and amount.
- Replaying a request after timeout does not duplicate either ledger side.
- Ledger records are append-only; corrections are auditable compensating entries.
- Wallet revisions increase consistently and stale snapshots cannot overwrite newer state.
- Store purchase, TopUp fulfillment, tournament prize credit, and transfer events cannot be forged by client requests.
- Restricted/recovery-review accounts obey server transfer restrictions.
- Logs contain correlation IDs and safe metadata but no bearer tokens, secrets, or unnecessary personal data.

## 9. Operational requirements

- Use TLS for client/service transport and authenticated service-to-service calls.
- Keep signing keys, provider secrets, and database credentials in managed secret storage, never in Unity assets or the mobile app.
- Monitor failed auth, idempotency conflicts, unusual transfer velocity, balance anomalies, and ledger reconciliation failures.
- Provide an audited administrative freeze/review path; support staff must not edit balances directly.
- Back up wallet and ledger data and test restoration/reconciliation.
- Publish versioned request/response schemas and safe error codes.
- Reconcile paired transfer entries and aggregate bucket balances continuously or on a defined schedule.

## 10. Decisions still required before production

- Backend/database provider and hosting region.
- Public player ID format and recipient lookup policy.
- Whether self-transfer is prohibited.
- Per-transfer, daily, and account-age limits.
- Fees, if any.
- Risk review and account restriction policy.
- Idempotency retention and ledger retention periods.
- Support dispute, reversal, and appeal workflow.
- Transfer UX, confirmation, and pending-state copy.

Do not turn these open decisions into client constants. No production transfer service should be enabled until the rules are approved, backend security tests pass, and end-to-end tests are completed.

## 11. Current implementation status

The repository contains client-side wallet, ledger, transfer request/result DTOs, and acceptance documentation. This contract adds the required server behavior but does not implement a backend runtime, database, endpoint, authentication provider, anti-fraud system, or live player transfer. No backend deployment, Unity compilation, Play Mode test, or Android device test is claimed.


## Section 53 — canonical identity and bucket vocabulary alignment (2026-12-27)

This contract follows the approved wallet v1 wire contract:
- Request field is `recipientAccountId`, never `recipientPlayerId`.
- Request bucket field is `sourceBucket`, with exact API strings `TopUp` and `TournamentReward`.
- Sender is derived from verified authentication and mapped to stable Nusantara Account ID. The request contains no sender identity.
- Legacy `Purchased` and `TournamentPrize` labels may exist in old storage/design material, but may only be mapped through an explicit adapter; they are not the canonical v1 API vocabulary.
- Internal database account identifiers must be stable Nusantara Account IDs, not Unity Authentication Player IDs. Existing SQL draft columns named `player_id` are ambiguous and must be resolved by a reviewed additive migration before deployment; do not infer their meaning or edit an already-applied migration in place.
- Transfer success follows wallet API v1: sender snapshot only; never expose recipient balance or ledger to sender.
