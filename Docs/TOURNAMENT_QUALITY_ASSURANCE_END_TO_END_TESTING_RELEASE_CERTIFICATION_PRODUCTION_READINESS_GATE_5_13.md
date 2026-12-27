# NusantaraFPS — Tournament Quality Assurance, End-to-End Testing, Release Certification & Production Readiness Gate 5.13

**Status: QA strategy, test contracts and release governance only. No tests, builds, certification, production deployment or release approval are claimed.**

## 1. Purpose

Gate 5.13 defines a verifiable quality system for tournament features before staging or production release. It connects product requirements from Gates 5.0–5.12 with test evidence, security review, operational readiness, Android validation, rollback planning and explicit release authorization.

A document, code commit, passing unit test or successful local prototype alone does not prove production readiness. Each release candidate must be tested against the exact source revision, build artifact, backend configuration, schema/catalog versions and environment intended for release.

## 2. Release principles

- Test the behavior and authority boundaries, not only screen navigation.
- Every test result records requirement ID, test ID, environment, build/source revision, test data version, timestamp, outcome and evidence location.
- Separate unit, contract, integration, end-to-end, security, performance, accessibility, recovery and operational tests.
- Use isolated synthetic accounts and test currency/items; never use real player balances or production payment credentials in staging.
- A test must not create a real tournament result, real reward, paid entry or production mutation.
- Fail closed when identity, roster, result, payment or reward state is ambiguous.
- A skipped, blocked or unexecuted test is not a pass.
- Production release requires named owner approval and a documented rollback/incident plan.
- Release certification applies only to the exact artifact and configuration tested; any relevant change invalidates affected evidence.

## 3. Test environments and data isolation

Define separate development, QA, staging and production environments with independent credentials, databases, service identities, secrets, event IDs, provider projects and observability access.

Staging requirements:
- synthetic player accounts and synthetic event data;
- sandbox payment verification only, no real money settlement;
- isolated Wallet ledger and test-only diamond buckets/data;
- no production push audience or real player notifications;
- no real player PII, private reports, voice recordings or moderation evidence;
- explicit visual/environment indicator to prevent staff confusing staging with production;
- seeded test fixtures versioned and reproducible;
- reset process must preserve audit evidence and must never touch production.

Production data must not be copied into QA by default. Any exceptional data use requires privacy/legal approval, minimization and controlled anonymization.

## 4. Test pyramid and required evidence

### 4.1 Static and source validation

- formatting, compile/static analysis, dependency/license review, secret scanning and configuration validation;
- schema migration review and backward/forward compatibility analysis;
- API schema and generated contract consistency;
- dependency inventory/SBOM and build provenance;
- no secrets, private keys, payment tokens or service credentials in client or repository.

### 4.2 Unit and property tests

Test deterministic domain rules, state transitions, validation, idempotency keys, revision checks, pagination cursors, permission boundaries, ledger invariants and failure paths. Property tests should include duplicate/reordered requests, boundary values, malformed inputs and concurrent attempts.

### 4.3 Contract and integration tests

Verify service-to-service contracts and ownership:
- Identity authenticates principal; public player ID is not credential.
- Tournament Authority owns event/registration/roster/check-in/bracket.
- Match Authority validates and finalizes trusted results.
- Dedicated Match Server owns real-time simulation.
- Wallet alone owns diamond ledger and balance.
- Inventory owns permanent item grants.
- Progression owns XP.
- Moderation owns sanctions and appeals.
- Notification only informs; Support only routes cases.
- Client/UI cannot override authoritative state.

### 4.4 End-to-end player journeys

Run synthetic scenarios:
1. Discover event, inspect current rules revision and eligibility.
2. Register account/team and receive explicit acceptance from each roster participant.
3. Exercise captain invitations and reject attempts to impersonate another player.
4. Confirm roster revision and authorized substitution flow.
5. Check in using server time and reject screenshot/client-clock claims.
6. Allocate a valid lobby and verify current match-scoped authorization.
7. Start standard 5v5 only with ten unique human accounts, five GARUDA and five RAJAWALI; no silent bot substitution.
8. Complete trusted server match stream and finalize result.
9. Verify bracket advances exactly once for the committed bracket revision.
10. Exercise dispute hold, review, correction and appeal without rewriting history.
11. Issue tournament reward only after finalization and approved settlement gate; verify Wallet ledger idempotency and receipt.
12. Deliver inbox/push notice without treating notification as consent, check-in or reward authority.
13. Confirm post-event records reflect only finalized authoritative outcomes.

### 4.5 Negative and adversarial tests

Attempt:
- duplicate registration, acceptance, check-in, bracket advancement and reward issuance;
- replayed/expired invitation, stale roster revision and unauthorized captain action;
- forged room code, screenshot, Tournament Pass or QR admission;
- client-submitted kills, score, winner, XP, MMR, leaderboard or reward;
- forged, pending or duplicate Google Play purchase token in test sandbox;
- unauthorized Wallet credit, cross-account inventory access or transfer replay;
- blocked-user interaction, hidden profile enumeration and unauthorized staff access;
- modified client clock, offline mutation, replayed session and expired credentials;
- invalid server event stream, match crash, out-of-order events and conflicting finalization;
- direct database edits or unauthorized admin actions.

Expected outcome is rejection, safe hold or audited recovery according to owning authority; never silent success.

## 5. Tournament integrity and economy invariants

- Standard online competitive 5v5 requires exactly ten unique human players and a locked 5/5 faction roster.
- Local practice and bots never count as tournament competitive result.
- Match crash, invalid event stream, unresolved dispute or incomplete match cannot automatically create a winner or advance bracket.
- Bracket transition and result finalization are idempotent and revision-bound.
- Tournament prize credit requires finalized eligible event state and Gate 1.5 Wallet authority; paired ledger entries and idempotency must be verified.
- Test environments use isolated synthetic ledger fixtures; no staging-to-production balance copying.
- All TopUp and tournament reward diamonds remain transferable under current product rule, with source provenance retained for audit. QA must not introduce source-based transfer restrictions.
- No new diamond source, spending priority, reward amount, paid entry fee or payout promise is introduced by this gate.
- Refund/chargeback and correction tests use provider sandbox and compensating ledger entries, never direct balance edits.
- Mission, achievement and ranked-season diamond sources remain blocked until their separate Wallet source approvals exist.

## 6. Security, privacy and abuse testing

- Threat model and test cases map to Gate 5.5 and platform security operations.
- Verify least privilege, event-scoped staff roles, revocation, dual approval where designated, immutable audit trail and access review.
- Risk signals are not proof; test human review, evidence provenance, appeal and false-positive recovery.
- Do not use real private chat/voice content or production PII in routine QA.
- Verify secrets redaction in logs, traces, crash reports and support attachments.
- Verify account recovery, session revocation, block/privacy rules, data export/deletion policy and abuse controls where implemented.
- Do not expose anti-cheat detection thresholds or internal risk scores to players.

## 7. Android client quality gate

Test the exact Android artifact on an approved device/OS matrix:
- install, upgrade, launch, sign-in/session expiry and logout;
- touch controls, responsive tournament screens, safe areas and Android back navigation;
- TalkBack, scalable text, contrast, reduced motion and screen-reader focus;
- low memory, low storage, background/foreground, process kill and relaunch;
- Data Saver, high latency, packet loss, offline transition and reconnect;
- private cache isolation across account switch;
- app permissions denied/revoked; no forced microphone/camera/contact permission;
- notification disabled/delayed; in-app inbox remains usable;
- crash, ANR, battery, memory, startup and screen-load measurements.

A device test must identify device model/class, OS version, app build, network profile and reproducible steps. Passing emulator tests alone does not certify physical-device behavior.

## 8. Performance, load and resilience testing

Load profiles and targets must be derived from approved capacity planning and budget, not invented. Test:
- event discovery, registration, roster updates, check-in, lobby allocation, match start/finalization and reward bursts;
- hot event contention and simultaneous registration/acceptance;
- database connection exhaustion, queue backlog, outbox retry and provider rate limits;
- packet loss, region latency, reconnect storms and service degradation;
- dependency outage, database failover, worker restart and delayed notification delivery;
- idempotent reconciliation after timeout and partial failure.

Measure throughput, p50/p95/p99 latency, error rate, saturation, queue age, DB contention, memory/CPU, cost per test profile and recovery behavior. No production traffic or paid scale test without explicit budget approval.

## 9. Backup, restore, incident and rollback drills

Before release, verify applicable runbooks and recovery procedures:
- restore encrypted backup in isolated environment;
- validate wallet ledger consistency, idempotency records, inventory ownership, progression, tournament snapshots, bracket revision and outbox state;
- ensure no duplicate reward or bracket advancement after recovery;
- reconcile pending Google Play verification and tournament settlement safely;
- verify alert routing, incident severity, responder ownership and communication templates;
- rollback client/backend/schema/configuration using tested compatible paths;
- halt new match allocation or tournament mutation safely during incident without corrupting active matches.

RPO, RTO, restore frequency, retention and on-call coverage remain open until provider, workload and budget are approved. A written runbook without a successful drill is not evidence of recovery readiness.

## 10. Release candidate and certification record

Each candidate should produce a release dossier containing:
- source commit and branch/tag;
- Android artifact digest and server artifact digest, where applicable;
- build toolchain, dependency/SBOM and provenance;
- environment/configuration and database migration versions;
- requirement-to-test traceability matrix;
- unit/contract/integration/E2E/security/performance/accessibility/device test results;
- known issues, severity, mitigations and accepted residual risks;
- privacy/legal/platform review status where applicable;
- monitoring dashboards, alert/runbook links and backup/restore evidence;
- rollback artifact, owner and rehearsal result;
- named engineering, QA, security, operations and product approvals.

A certification record must state scope and exclusions. It cannot certify features that were not implemented or tested.

## 11. Severity, defect triage and release blockers

Proposed release blockers include:
- unauthorized identity, roster, staff, match, wallet or inventory mutation;
- duplicate or forged diamond/item/XP reward;
- invalid or disputed match automatically advancing bracket;
- account data leakage or cross-account cache exposure;
- critical crash/ANR or data loss in essential event flow;
- inaccessible critical action without an approved alternative;
- unrecoverable migration, backup or rollback failure;
- payment/Google Play verification bypass;
- unresolved high-risk security/privacy/legal issue.

Severity definitions, response targets and accepted-risk authority must be approved by project governance. No defect may be hidden by changing test data or deleting evidence.

## 12. Release gates

**Gate A — Requirements ready:** scope, owners, acceptance criteria, threat model and dependencies approved.

**Gate B — Build ready:** reproducible source/build, scans, dependencies, secrets and migration review complete.

**Gate C — QA ready:** automated tests, contract/integration and critical negative cases pass.

**Gate D — Device and operations ready:** Android matrix, accessibility, performance, load, monitoring, backup/restore and rollback evidence accepted.

**Gate E — Production authorization:** product, engineering, QA, security, operations and required legal/platform owners approve the exact release candidate.

Failure or missing evidence at a gate means HOLD, not presumed pass. Approval cannot be inferred from a GitHub commit.

## 13. CI/CD integration proposal — not implemented

Potential pipeline stages:
1. pull request checks and source validation;
2. compile/build reproducibility;
3. unit/property/contract tests;
4. dependency/license/secret/SBOM scans;
5. isolated integration and synthetic E2E;
6. Android device farm/manual accessibility checks;
7. security, load and resilience suites;
8. staging release dossier and human approval;
9. controlled production rollout and health observation;
10. rollback/stop criteria.

Exact provider, runner, device farm, deployment target, budget, concurrency and rollout percentages remain undecided. Secrets are injected from approved secret management and never embedded in Android artifacts.

## 14. Acceptance criteria

1. Each critical requirement maps to one or more reproducible test cases.
2. Test evidence identifies exact source and artifact revisions.
3. Development, QA, staging and production data/credentials are isolated.
4. No real-money or production-wallet mutation occurs in staging.
5. Critical player journeys and negative authority-boundary tests pass.
6. 5v5 roster uniqueness and faction balance are validated server-side.
7. Invalid, incomplete or disputed matches cannot finalize or advance bracket.
8. Tournament reward issuance is idempotent and uses Wallet authority.
9. Android device, accessibility, network and lifecycle tests are recorded.
10. Performance/load targets are approved from measured capacity and cost.
11. Backup/restore, incident and rollback drills produce evidence.
12. Release dossier and required human approvals exist for exact candidate.
13. Any material code/config/schema change triggers impacted test rerun and recertification.
14. No unverified feature is described as production-ready.

## 15. Open decisions

Supported Android versions/device matrix, CI provider, server build environment, test automation framework, test data strategy, security assessor, performance/load profiles, numeric SLOs, defect severity targets, backup/restore cadence, RPO/RTO, rollout strategy, approval roles, release cadence and QA budget remain open. No numerical production threshold or release date is invented.

## 16. Implementation status

Documentation and QA/release governance contract only. No automated test suite, test report, Android build, dedicated server build, device-farm run, penetration test, load test, restore drill, certification dossier, deployment pipeline or production release is implemented or verified.

## 17. Cross-gate dependencies

- Gate 1.5: tournament reward verification and Wallet settlement.
- Gate 2.6–2.9: dedicated server, deployment, SRE, disaster recovery and security operations.
- Gate 3.0–3.8: identity, profile privacy, moderation, support and appeals.
- Gate 5.1–5.5: registration, bracket, administration, integrity and disputes.
- Gate 5.6–5.10: finals, seasons, monetization, participant portal and communication.
- Gate 5.11–5.12: onboarding, accessibility, Android UX and low-bandwidth behavior.


## Addendum — Controlled launch and rollout Gate 5.14

Gate 5.13 certification evidence is a prerequisite but not an automatic launch approval. Each rollout stage requires exact candidate identity, test dossier, legal/platform/security/privacy review as applicable, operational/support/moderation readiness, budget approval, monitoring, stop criteria and rehearsed rollback. Internal alpha uses synthetic isolated data. Closed beta is opt-in and disclosed. Public/paid launch is prohibited while critical integrity, wallet, identity, privacy, recovery or legal blockers remain. No launch or beta is currently claimed.


## Addendum — Live event monitoring and continuous improvement Gate 5.15

Release evidence under Gate 5.13 must be supplemented by event-level monitoring, incident ownership, privacy-safe feedback triage, regression validation and post-event corrective actions. Operations dashboards are coordination/read models only and cannot override Match Authority, Tournament Authority, Wallet or Moderation Authority. No monitoring runtime or live operations capability is implied.
\n\n## Addendum — Bukti QA sebagai gerbang roadmap Gate 5.17\n\nGate 5.17 menggunakan Gate 5.13 sebagai gerbang bukti: source revision, toolchain, artifact digest, automated/manual test, security/privacy review, rollback dan persetujuan harus terikat pada kandidat rilis yang sama. Missing/failed evidence berarti HOLD. Roadmap tidak menyatakan pengujian atau sertifikasi telah dilakukan.\n