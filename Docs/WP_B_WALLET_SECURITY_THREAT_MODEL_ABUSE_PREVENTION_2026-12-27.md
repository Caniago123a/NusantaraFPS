# WP-B Section 70 — wallet security threat model and abuse prevention design

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`  
Status: SECURITY DESIGN / REPOSITORY AUDIT ONLY. No backend, database, provider or production telemetry was accessed.

## 1. Purpose and security boundary

Define assets, threat actors, attack paths, preventive controls, detection signals and response safeguards for future diamond wallet services. This extends the existing wallet security test plan and Gate 2.9 security operations design; it does not claim an operational fraud system.

Wallet Authority is the sole authority for balances and ledger mutations. Identity Authority verifies sessions and resolves provider principals to canonical `game_account_id`. Store Authority verifies Google Play purchases. Tournament Authority settles only finalized, trusted awards. The Android client is an untrusted presentation/request surface.

## 2. Protected assets

- Canonical account ownership and provider-to-account mappings.
- TopUp and TournamentReward bucket balances and their provenance.
- Immutable posted transaction/ledger history, idempotency records and reversal links.
- Google Play purchase verification evidence and tournament award authorization.
- Session credentials, service credentials, signing keys, database secrets and privileged operator access.
- Player privacy, support cases, fraud evidence and audit records.

## 3. Threat actors and abuse cases

| Threat actor / source | Abuse case | Primary security objective |
|---|---|---|
| Modified or automated Android client | Forge sender, amount, balance, recipient, bucket or request fields | Derive authority from verified server state; validate every field |
| Unauthenticated or compromised account | Read another wallet, transfer without permission, replay stolen session | Server-side auth, account state checks, revocation and scoped sessions |
| Malicious authenticated player | Spam transfers, probe recipients, exploit limits, create mule/circular flows | Server-side rate/policy controls and risk review |
| Network attacker / unstable network | Replay, alter, intercept or duplicate requests; exploit timeout ambiguity | TLS, idempotency, strict request binding and safe retry |
| Payment fraudster | Replay receipt/token, exploit pending purchase, chargeback after credit | Official server verification, unique purchase evidence and reversal policy |
| Tournament colluder | Forge award, duplicate settlement, exploit unfinalized result | Trusted finalized award and unique award identity |
| Insider / compromised service | Abuse admin adjustments, read secrets or rewrite balances/history | Least privilege, separation of duties and append-only audit |
| Infrastructure / dependency attacker | Exfiltrate credentials or alter service artifacts | Secret management, dependency review, patching and incident response |

## 4. Mandatory preventive controls

### A. Authentication, identity and authorization
- Verify provider/game-session credentials on the trusted backend. Validate issuer, audience/project/environment, expiry, signature or provider status, subject and revocation where supported.
- Resolve verified provider principal to exactly one active canonical `game_account_id`. Never accept client-supplied sender identity as authority.
- Authorize each wallet read against the authenticated account; ignore arbitrary account IDs in query/header/body for self-wallet access.
- Bind each transfer request to authenticated sender, request ID and canonical payload fingerprint.
- Revoke/expire sessions on account recovery, compromise, restriction or provider unlink according to the approved lifecycle policy.
- Use separate, scoped service identities for Identity, Wallet, Store and Tournament authorities. No shared all-powerful service credential.

### B. Request and transport integrity
- Require TLS for all production API traffic; reject insecure transport and production/staging credential crossover.
- Validate content type, schema, required fields, exact bucket enum spelling, positive integer amount, maximum integer bounds, recipient format and body size.
- Reject unknown fields for the strict v1 wire contract; reject sender identity fields if present rather than trusting them.
- Require `Idempotency-Key` to equal `requestId`; store a canonical payload hash bound to sender and operation.
- Same sender + same request ID + same payload returns the original outcome; same ID with different payload is rejected. Concurrent duplicate submissions must converge on one committed outcome.
- On timeout or malformed success response, client must not invent a new request ID or optimistically change balances; reconcile through an approved server mechanism when available.
- Never expose recipient balance to sender. Recipient reads only their own wallet.

### C. Ledger and balance integrity
- Debit and credit are committed atomically in one database transaction, same amount and same source bucket.
- Enforce non-negative balance, checked integer arithmetic, deterministic locking/concurrency control and uniqueness constraints at the database boundary.
- Posted ledger history is append-only for normal application roles. Corrections use separately authorized compensating/reversal transactions linked to the original.
- Balance projection must reconcile to posted ledger history per account and per bucket.
- Both `TopUp` and `TournamentReward` remain transferable. Preserve provenance on every posting; do not block transfers based on source.
- Ordinary matches award no diamonds. Only Store Authority can credit verified purchases; only Tournament Authority can credit finalized awards.

### D. Purchase and tournament credit
- Verify Google Play purchase evidence server-side using the official provider verification path and configured package/product/environment.
- Enforce unique purchase-token hash/order evidence and idempotent fulfillment; pending, invalid, duplicate, refunded or revoked purchases must not be credited as a new purchase.
- Store only required receipt identifiers/hashes and verification metadata; never log or expose reusable purchase tokens.
- Tournament awards require trusted issuer, finalized match/tournament reference, policy version, unique award ID and replay protection. Client score/result is not award authority.
- Refund/chargeback and award correction handling must use audited compensating entries; never silently edit history.

### E. Rate limits and abuse resistance
- Enforce limits server-side at multiple scopes: account, recipient, IP/network risk context and service capacity. IP is a supporting signal, not a sole identity or sanction basis.
- Separate request-rate limiting (429) from business transfer policy rejection (422 `transfer_limit_exceeded` / `transfer_cooldown_active`).
- Candidate policy dimensions: transfer count and volume windows, new-account eligibility, recipient concentration, repeated failures, recipient enumeration and rapid account/device/session changes.
- Numeric thresholds, windows, cooldowns, account-age requirements and transfer caps remain UNSET until abuse analysis, economy modeling, privacy review and operational capacity approval. Do not invent or hardcode values from this design.
- Use bounded request sizes, pagination, concurrency caps, timeouts and circuit breakers to protect service availability.

## 5. Detection signals — not automatic proof

Candidate signals include:
- Many failed authentication or transfer attempts; request-ID/payload mismatch spikes.
- Unusual transfer velocity, amount distribution, recipient concentration or rapid fan-out/fan-in.
- Repeated circular transfers, reciprocal groups, linked mule patterns or rapid movement after account recovery.
- Purchase-token replay, duplicate provider order IDs, refund/chargeback after fulfillment.
- Tournament award duplicates, issuer anomalies or award references inconsistent with finalized results.
- Repeated account linking/recovery, session revocation and device/network changes near high-value actions.
- Ledger/projection mismatch, duplicate posting, negative-balance attempt, outbox backlog or abnormal admin adjustment.

Signals must be contextualized for legitimate gifting, shared networks, travel, network retries and normal tournament activity. A client report, one anomaly, IP/device correlation or automated score is not proof. No automatic permanent ban, diamond confiscation, tournament disqualification or irreversible account closure may rely solely on an unreviewed signal.

## 6. Response and player-protection workflow

1. Record a minimal, privacy-limited security event with event ID, server timestamp, relevant transaction/request reference, policy version and reason code.
2. Apply proportionate reversible friction where policy permits (e.g. step-up verification or temporary transfer hold); do not silently change balances.
3. Route high-impact cases to trained human review with access controls and evidence provenance.
4. Preserve relevant ledger, idempotency, provider verification and audit evidence; restrict access and retention to documented purpose.
5. Notify/support affected players when safe and legally appropriate; provide a dispute and appeal route.
6. If a transaction outcome is uncertain, stop duplicate mutation and reconcile by request/transaction ID. Never manually credit/debit based on a client screenshot.
7. For confirmed compromise, revoke sessions/credentials, contain service access, rotate affected secrets and follow incident response.
8. Record decision, reviewer, policy basis, evidence, action, expiry and appeal outcome. Separate investigator, approver and ledger-adjustment permissions.

## 7. Privileged operations and audit

- No direct database access from Android clients.
- Admin adjustments require a dedicated privileged workflow, strong authentication, least privilege, reason code, ticket/reference, independent approval for high-impact changes and immutable audit event.
- Support staff may inspect permitted transaction metadata but cannot edit balances or ledger.
- Secrets must be stored in an approved server-side secret manager; never in source control, app assets, client configuration or logs.
- Logs must redact access tokens, provider tokens, purchase tokens, full payment data and unnecessary personal information.
- Monitor access to wallet data and administrative actions; alert on unusual access, privilege changes, failed verification and ledger invariants.
- Define retention, deletion, legal hold and access policies before production; avoid collecting unrelated contacts, microphone, screen or device files.

## 8. Security test matrix before any activation

- Forged sender/account ID and cross-account wallet read/write attempts.
- Missing, expired, revoked, wrong issuer/audience/environment and invalid-signature credentials.
- Modified bucket, amount, recipient, unknown fields, oversized body, fractional/overflow amount and malformed content type.
- Same idempotency request replay; changed-payload replay; concurrent duplicate; timeout before/after commit.
- Concurrent spending, lock contention, deadlock retry, database failure at every transaction boundary and rollback atomicity.
- Recipient enumeration, rate-limit bypass, distributed request bursts and account restriction enforcement.
- Duplicate/replayed Google Play evidence, pending/refunded/revoked purchase, wrong package/product/environment.
- Forged, duplicate, unfinalized or unauthorized tournament award.
- Ledger mutation privilege denial, admin separation-of-duties, audit completeness and secret/log redaction.
- Backup restore and per-account/per-bucket ledger-to-projection reconciliation.
- False-positive, legitimate gifting, appeal and support workflows.

All tests must run in isolated staging with synthetic accounts and no real-money value. Passing client-side tests is not evidence of backend security.

## 9. Open decisions — do not guess

- Production identity provider and exact server verification mechanism.
- Backend hosting, secret manager, database version and service-to-service credential design.
- Numeric rate limits, transfer caps, cooldowns, account-age rules and risk thresholds.
- Risk scoring method, alert routing, human review staffing and appeal service levels.
- Purchase refund/chargeback policy, tournament dispute and award-reversal policy.
- Event/log retention periods, privacy/legal review and incident notification obligations.
- Whether a transfer-status reconciliation endpoint will be implemented; Section 65 endpoint remains a proposal, not a live capability.

## 10. Release gates and current status

Wallet, TopUp, tournament diamond settlement and player transfers remain disabled until identity verification, server authorization, atomic ledger, idempotency, purchase/award verification, abuse controls, human review, recovery, privacy, staging tests and operational incident procedures are implemented and approved.

This section is a design document only. No backend endpoint, database policy, rate limiter, fraud detector, admin console, purchase verifier, tournament settlement service or client integration was implemented or tested. No production telemetry or user data was accessed. No Unity compilation, EditMode test, Android build, backend deployment or live transaction was performed.

## 11. Next gate

Create a Wallet Security Acceptance Test Traceability Matrix that maps every threat/control above to a specific server-side test, required evidence, owner and release gate. Keep numeric thresholds explicitly pending policy approval.
