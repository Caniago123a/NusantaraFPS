# WP-B Section 71 — wallet security acceptance test traceability matrix

Date: 2026-12-27
Branch: `feature/faksi-skenario-nusantara`
Status: TRACEABILITY / RELEASE-GATE DESIGN ONLY. No production backend, database, credentials, provider environment or telemetry was accessed. No test in this matrix is claimed to have passed.

## 1. Purpose and decision

Convert the Section 70 threat model and the existing wallet backend security test plan into testable release evidence. This matrix is a gate for a future server implementation; it does not authorize wallet activation.

Current decision: **NO-GO for production wallet activation**. The repository contains client contracts and design specifications, but no verified production Wallet Authority, Identity Authority, Store Authority or Tournament Authority deployment. Live schema/migration state and staging evidence are unknown. A Unity client test cannot substitute for server-side security evidence.

## 2. Evidence states

Use only these states in implementation tracking:
- **NOT IMPLEMENTED** — control or test has no verified implementation.
- **IMPLEMENTED / UNVERIFIED** — code exists but has not been run against the required environment.
- **PASS WITH EVIDENCE** — exact test, commit/build, environment, timestamp and sanitized result are retained.
- **FAIL / BLOCKED** — test failed or its required dependency/evidence is unavailable.

A document, mock, fake transport, client-side validation or screenshot is not a PASS for a server-side control.

## 3. Traceability matrix

| ID | Threat / failure mode | Required control | Acceptance test and expected result | Evidence required | Accountable owner | Release gate |
|---|---|---|---|---|---|---|
| IAM-01 | Missing, expired, forged or wrong-environment token | Verify signature/status, issuer, audience, expiry, subject and environment server-side | Missing/invalid/expired/revoked/wrong-issuer/audience/environment credentials return 401; no state change | Automated identity integration-test report and verifier configuration review | Identity Authority owner | Critical |
| IAM-02 | Client forges sender or reads another account | Resolve sender from verified principal to canonical `game_account_id`; authorize self-read | Alter sender/account IDs in body, query and headers; cross-account read/write denied; no foreign data disclosed | Authenticated two-account test logs with redacted identifiers | Identity + Wallet owners | Critical |
| IAM-03 | Ambiguous provider identity or account linking | One canonical account registry; verified provider mapping; explicit conflict/recovery handling | Unlinked, duplicate, conflicting and revoked mappings fail closed; no display-name/device-ID ownership inference | Mapping tests, unique constraints, recovery test and audit records | Identity owner + database owner | Critical |
| API-01 | Malformed or hostile request | Strict v1 schema, exact enum casing, bounded body and checked int64 values | Reject missing/null/unknown fields, wrong casing/type, fractional/zero/negative/overflow amounts, invalid IDs and wrong content type | OpenAPI validation and server integration-test report | Wallet API owner | Critical |
| API-02 | Client supplies authority-only fields | Sender, balance and award authority are server-derived | Requests containing sender identity, balance or client authorization fields are rejected; no balance mutation | Negative request tests and API schema review | Wallet API owner | Critical |
| TXN-01 | Partial debit/credit or ledger corruption | Atomic same-bucket debit/credit and append-only ledger | Inject failures at each transaction boundary; either exactly one transfer plus two matching ledger postings commit, or no state changes | Database integration tests, transaction traces and ledger reconciliation | Wallet + database owners | Critical |
| TXN-02 | Concurrent overspending / deadlock | Deterministic row-lock order, non-negative constraints, bounded retry | Concurrent spends cannot overdraw; balances equal ledger projection; deadlock retry is bounded | Repeatable concurrency/load test report and SQL constraint review | Database owner | Critical |
| IDEM-01 | Duplicate transfer after retry or timeout | Sender-bound idempotency key and canonical payload fingerprint | Same sender/key/payload returns original outcome; changed payload or sender is rejected; timeout retry never double-posts | Duplicate/replay/timeout integration tests and idempotency-table evidence | Wallet API owner | Critical |
| PROV-01 | Bucket conversion or restricted transfer | Transfer both buckets without changing provenance | TopUp transfer debits/credits TopUp; TournamentReward transfer debits/credits TournamentReward; neither bucket is blocked solely by source | Per-bucket ledger assertions and end-to-end tests | Wallet owner + economy product owner | Critical |
| PUR-01 | Forged, replayed or refunded purchase | Server verifies Google Play purchase evidence and unique token/order; audited reversal | Invalid, pending, duplicate, wrong product/package/environment and refunded/revoked evidence cannot mint a new credit | Store verification sandbox report, replay tests and reversal audit | Store Authority owner | Critical before paid launch |
| TRN-01 | Forged or duplicate tournament award | Trusted Tournament Authority issues unique finalized award | Client-created/unfinalized/duplicate award is rejected; only one settlement for a trusted award ID | Tournament-to-wallet integration tests and signed settlement audit | Tournament Authority owner | Critical before tournament rewards |
| ABU-01 | Recipient enumeration, spam, mule/circular abuse | Server-side account/recipient/network limits and policy controls | Enumeration and bursts are bounded; policy rejections do not leak recipient existence or private balance | Rate-limit tests, privacy review and security-event samples | Security + Wallet owners | High |
| ABU-02 | False-positive fraud action | Human review, proportional reversible friction, appeal and evidence provenance | One anomaly/IP/device correlation cannot trigger irreversible ban, confiscation or disqualification; review decisions are auditable | Case workflow tests, reviewer permissions and appeal drill | Trust & Safety owner | High |
| OPS-01 | Secret exposure / excessive privilege | Secret manager, least privilege, separated service identities, redacted logs | Scan source/build/log samples; no secrets or reusable tokens; each service cannot perform another authority's actions | Secret scan, IAM matrix, log review and penetration-test report | Security + platform owners | Critical |
| OPS-02 | Backup loss or ledger/projection drift | Restorable backups, reconciliation and alerting | Restore isolated backup; reconcile every account/bucket to ledger; inject mismatch and verify alert | Restore drill, reconciliation report and alert evidence | Database/SRE owner | Critical |
| OPS-03 | Unsafe admin adjustment | Dedicated privileged workflow, reason, actor, approval and immutable audit | Normal support role cannot mutate wallet; privileged action requires approved identity/reason and creates audit record | Permission tests and sampled audit trail | Security + operations owner | High |
| REL-01 | Unreviewed release / unproven readiness | Staging, independent review, rollback/forward-fix and policy sign-off | All Critical tests pass; High controls accepted; migration/restore, privacy, support, refund and incident drills complete | Signed release checklist tied to exact backend commit and deployment | Release manager + accountable owners | Blocking |

## 4. Mandatory test execution order

1. **Environment and identity:** identify actual database/migration state; establish canonical account mapping; verify token issuer/audience/environment and revocation.
2. **Wire contract:** validate OpenAPI v1, strict DTO parsing, exact JSON casing, status/error mapping and golden fixtures.
3. **Ledger correctness:** atomicity, source-bucket preservation, non-negative balances, append-only ledger and reconciliation.
4. **Idempotency and concurrency:** duplicate submissions, altered-payload replay, timeout after commit, simultaneous spends and database failure injection.
5. **External authorities:** Google Play purchase verification and finalized tournament award settlement in provider-approved test environments.
6. **Abuse and operations:** rate limits, enumeration resistance, privacy-safe security events, privileged actions, backup restore and incident/appeal drills.
7. **Release review:** independent security review, policy/legal review, staging evidence, rollback/forward-fix plan and exact-build sign-off.

Do not run destructive migration tests against production. Use disposable staging data and a rehearsed restore path.

## 5. Evidence record template

For every test, retain:
- Matrix ID and test case ID.
- Repository/backend commit SHA and build artifact digest.
- Environment name (never secrets), schema/migration checksum and test data fixture version.
- Test runner/version, UTC execution time, result and sanitized logs.
- Reviewer, defect/exception reference, expiry and retest result.
- For manual approvals: accountable approver, policy version and signed decision.

Do not attach access tokens, purchase tokens, database credentials, full payment data or unnecessary personal data to evidence.

## 6. Policy values deliberately left unset

Transfer caps, request-rate thresholds, cooldowns, account-age eligibility, recipient concentration thresholds, risk thresholds and retention periods are **UNSET**. Product/economy, security, privacy and operations owners must approve these values using abuse analysis and operational capacity. Do not hardcode invented thresholds from this matrix.

## 7. Ownership and go/no-go rules

Role names above are accountable functions, not claims that named people or deployed services currently exist. Before implementation, assign actual owners and escalation contacts.

- Any failed or missing Critical test means NO-GO.
- Unknown account namespace, migration state, backup restore result or ledger reconciliation means NO-GO.
- No production credentials or real-money transactions in client builds or test fixtures.
- No production launch based solely on Unity EditMode tests, fake transports, mock servers or documentation.
- TopUp and TournamentReward remain transferable with source provenance preserved. Ordinary matches award no diamonds.
- After accepted transactions, use audited compensating/forward-fix entries; never silently rewrite posted ledger history.

## 8. Scope and non-claims

This report is a traceability design only. It does not implement or execute backend controls, SQL, authentication, payment verification, rate limiting, fraud detection, admin tooling, test fixtures or Unity code. No database was queried, no staging test was run, no backend was deployed, and no Unity compile/EditMode test or Android build was performed.

**Next implementation gate:** obtain an authorized, redacted environment evidence pack and accountable owner assignments. Only then can the team implement server controls and convert matrix rows from NOT IMPLEMENTED to evidence-backed results.
