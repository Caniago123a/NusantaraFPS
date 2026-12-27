# NusantaraFPS — Tournament Launch Strategy, Soft Launch, Beta Testing, Player Feedback & Controlled Rollout Gate 5.14

**Status: launch governance and operational strategy only. No beta program, public launch, live event, production rollout or player cohort is currently claimed.**

## 1. Purpose

Gate 5.14 defines how tournament features may progress from internal validation to a limited beta and, only after evidence and approvals, broader availability. The strategy prioritizes safety, reliability, player trust, low operating cost and the ability to stop or roll back quickly.

A launch is not a marketing date. It is a controlled operational change whose scope, eligibility, risk, support capacity, monitoring and rollback must be approved. Passing Gate 5.13 QA is necessary but not sufficient: production dependencies, legal/platform reviews, operational ownership and actual measured capacity must also be ready.

## 2. Launch principles

- No public or paid tournament launch while critical security, wallet, identity, match integrity, privacy, legal or recovery blockers remain open.
- Start with the smallest practical internal cohort and synthetic data; expand only when measured evidence supports it.
- Use opt-in participation and clear disclosure for beta features, data collection, known limitations and feedback channels.
- Avoid artificial scarcity, misleading countdowns, fake player counts, fabricated tournament results or promises of prize delivery.
- No paid entry fee, prize payout, sponsorship commitment, ad SDK or monetized Tournament Pass is activated by this gate.
- No infrastructure spend, paid provider, marketing budget or external commitment without explicit owner approval and a cost ceiling.
- Rollout must be reversible; feature flags and kill switches must fail safely without corrupting active matches, wallet ledger or event history.
- A limited beta does not mean the system is production-certified for all users.

## 3. Launch stages

### Stage 0 — Internal readiness review

Scope: project maintainers and authorized testers only.

Entry requirements:
- Gate 5.13 release dossier template populated for the exact candidate.
- Known blockers, risks, dependencies and open product decisions documented.
- Synthetic test accounts/data and isolated environment.
- QA, security, privacy, operations and support owners identified.
- Feature flags, monitoring, stop criteria and rollback plan reviewed.

Exit: evidence review approves a non-production internal test. Missing evidence means HOLD.

### Stage 1 — Private technical alpha

Scope: explicitly invited internal testers, isolated environment, synthetic event data. No public discovery, real prizes, real payments or production wallet mutations.

Validate:
- sign-in/session lifecycle and account isolation;
- event discovery, rule revision, registration simulation and explicit roster acceptance;
- captain boundaries, check-in simulation and lobby authorization;
- 5v5 roster validation and trusted match result flow in the test environment;
- notifications, support routing, disputes and failure recovery;
- Android device/accessibility/network behavior and telemetry redaction.

No real money, production diamond, real tournament settlement or public ranking is involved.

### Stage 2 — Closed player beta

May begin only after Stage 1 evidence and separate approvals. Participation is invitation/opt-in, with clear beta disclosure, supported device scope, known limitations, privacy notice and support route.

The beta must have:
- bounded cohort selected under a documented, non-discriminatory policy;
- isolated or explicitly approved production-like environment;
- no real-money entry or prize payout unless all separate legal/platform/payment approvals and controls are completed;
- test-only or disabled rewards unless Wallet and reward authorities explicitly approve the exact environment and source;
- moderation coverage and abuse reporting route;
- incident owner, escalation path, feedback triage and stop switch;
- no use of private player data beyond approved minimum.

Cohort size, duration, eligibility and invitation method remain undecided until infrastructure, staffing, legal review and budget are known.

### Stage 3 — Limited production availability

Only after production certification and explicit launch approval. Enable a limited feature cohort or region only when regional/legal policy, capacity, support and moderation coverage are confirmed. The launch is read-only/low-risk first where practical; high-risk mutations remain disabled until their owning services are certified.

Feature flags must be server-controlled for privileged operations. Client flags may hide UI but never authorize access or bypass server checks.

### Stage 4 — Gradual expansion

Expand only after the current cohort meets approved reliability, integrity, support, abuse and cost criteria over a reviewed observation window. Expansion must be an explicit change record with evidence, owners and rollback.

No automatic expansion based only on elapsed time or marketing demand.

### Stage 5 — General availability

Requires all launch gates, production certification, legal/platform approvals, operational coverage, incident/restore drills, support readiness, privacy/security signoff and product owner authorization. No GA date is promised here.

## 4. Feature flags, kill switches and safe degradation

Feature flags should be server-owned, environment-scoped, auditable, revisioned and protected by role-based access. They may control event discovery, registration, check-in, lobby allocation, spectator, chat/voice, rewards and monetization independently.

Kill switches must:
- stop new registrations/allocations or high-risk mutations without deleting existing event history;
- preserve active matches where safe, or use documented controlled shutdown when continuation is unsafe;
- prevent duplicate or partial wallet/reward issuance;
- disable new reward settlement while retaining reconciliation and audit;
- keep support/incident information available;
- communicate status through official channels without exposing security-sensitive details.

A client-side hidden button is not a kill switch. A flag change must not bypass locked roster, Match Authority, Wallet or Moderation Authority.

## 5. Cohort selection and fairness

Cohort selection must be documented and privacy-minimized. Do not infer eligibility from precise location, sensitive traits, device fingerprint or private social graph. If region-specific beta is needed, use explicit policy and approved region assignment rather than silently inferring it from device location.

Avoid selecting only high-spending players or using purchase history to grant competitive advantage. Beta access, match outcome, MMR, tournament qualification and rewards must not be influenced by purchases.

Participants must be able to understand beta limitations and how to leave or withdraw where policy permits. Withdrawal does not erase required audit records or override event rules already in effect.

## 6. Feedback, bug reports and player research

Provide clear in-app or official support routes for:
- reproducible bug reports;
- registration/check-in confusion;
- performance, crash and connectivity problems;
- accessibility barriers;
- suspected cheating, abuse or account compromise;
- reward or result disputes.

Feedback collection must be opt-in where appropriate, purpose-limited and privacy-reviewed. Do not collect passwords, OTPs, refresh tokens, payment tokens, recovery secrets, private chat/voice content or unnecessary personal documents.

Suggested report fields: app version, device/OS class (if consented and necessary), affected feature, approximate time, steps to reproduce, expected/observed behavior and optional redacted screenshot. Do not require screenshot or sensitive device fingerprint.

Feedback is a signal, not proof. Competitive disputes follow Tournament/Match Authority and Moderation processes; a survey or popular vote cannot decide a match result, sanction or reward.

## 7. Metrics and launch health

Use privacy-minimized, aggregate operational measures:
- crash/ANR and app startup/screen latency;
- API error/latency and timeout reconciliation;
- queue/lobby allocation success and failure reasons;
- registration/check-in completion and abandonment at aggregate level;
- match server stability, invalid stream and reconnect outcomes;
- bracket finalization and reward idempotency anomalies;
- support volume, unresolved case age and moderation coverage;
- abuse/fraud signals, false-positive review and appeal outcomes;
- infrastructure utilization and cost per approved test/launch profile.

Do not optimize for raw engagement at the expense of fairness, safety or player well-being. Do not publish metrics that expose private player information or security-sensitive anti-cheat signals.

Numeric thresholds, observation windows, cohort sizes, conversion goals, retention targets and SLOs remain open pending baseline measurements and owner approval.

## 8. Incident response and pause criteria

Pause expansion or disable affected feature flags when:
- unauthorized access, account takeover or cross-account data exposure is suspected;
- roster, match result, bracket or reward integrity cannot be trusted;
- duplicate/unauthorized diamond or item grant is detected;
- payment verification or refund/chargeback reconciliation is unsafe;
- critical crash/ANR, data loss or widespread connectivity failure exceeds approved thresholds;
- moderation/support coverage is insufficient for the cohort;
- privacy/legal/platform approval is missing, withdrawn or violated;
- actual infrastructure cost threatens the approved cap.

Incident response follows Gate 2.8 and Gate 2.9 runbooks. Preserve evidence, restrict access, communicate verified facts and avoid speculation. Restart requires documented root-cause review, corrective evidence and explicit owner approval.

## 9. Player communication

Before beta/rollout, explain:
- what features are included and excluded;
- supported Android/device scope and known limitations;
- whether data collection/feedback is optional and how it is used;
- whether event, ranking, rewards and payments are test-only, disabled or production;
- how to report a bug, security issue or dispute;
- how status updates and service interruptions will be communicated.

Official announcements are owned by the appropriate authority and use Gate 5.10. Push is best-effort; in-app inbox/status remains authoritative. Do not promise launch dates, uptime, prizes, support response times or refunds unless approved and supportable.

## 10. Monetization, payments and prize restrictions

Gate 5.14 does not authorize:
- paid tournament entry;
- cash or cash-equivalent prize payout;
- paid Tournament Pass;
- ad SDK or rewarded ads;
- sponsor contracts or sponsor data access;
- external payment links or workarounds;
- new diamond reward source.

Gate 5.8 legal, Google Play, consumer protection, contest/sweepstakes/gambling, tax, refund, payout and privacy review remain prerequisites for any relevant monetized feature.

All existing TopUp and tournament reward diamonds remain transferable with provenance retained for audit. No launch flag may restrict transfer by source. Store-spending priority remains undecided. No new reward may be credited through TopUp or TournamentPrize as a workaround.

## 11. Operational ownership and launch decision

Each stage requires named accountable owners for product, engineering, QA, security, privacy/legal as applicable, SRE/operations, moderation and support. One person may hold multiple roles only if segregation-of-duties and high-risk approval rules remain satisfied.

Launch decision record must include:
- stage and exact scope;
- source/artifact/configuration revision;
- test dossier and unresolved defects;
- security/privacy/legal/platform review;
- support/moderation staffing and escalation;
- monitoring, stop criteria and rollback;
- budget/cost ceiling and provider approval;
- approval names, timestamp and expiration/review date.

No approval is implied by this document or a repository commit.

## 12. Proposed launch APIs/control plane — not implemented

Potential control-plane operations:
- GET /v1/launch/status
- GET /v1/launch/features
- GET /v1/launch/announcements
- POST /v1/beta/feedback
- POST /v1/operations/feature-flags/{flag}/change (staff-only, audited, approval-gated)

These are proposals, not implemented endpoints. Feature-flag mutation requires staff authorization, environment and scope checks, revision precondition, audit record and approval policy. Public clients cannot change flags or cohort eligibility. Feedback API must validate size/content, rate limit, minimize data and route reports to owning authority.

## 13. Acceptance criteria

1. Every launch stage has explicit entry/exit criteria and accountable owners.
2. Internal alpha uses isolated synthetic data and no real payments/prizes.
3. Closed beta requires opt-in disclosure, support, moderation and incident readiness.
4. Production rollout requires Gate 5.13 evidence for exact candidate and separate approvals.
5. Feature flags are server-owned, scoped, audited and reversible.
6. Kill switches stop unsafe new mutations without corrupting active matches or ledgers.
7. Cohort selection is documented, privacy-minimized and purchase-neutral.
8. Feedback collection avoids secrets and unnecessary PII and routes disputes to proper authority.
9. Metrics are privacy-minimized and thresholds are approved from measured baselines.
10. Pause/rollback criteria are actionable and rehearsed.
11. Monetization, paid entry, prize payout and ad SDK remain disabled absent Gate 5.8 approvals.
12. Existing TopUp and tournament reward diamond transfer rule and provenance remain unchanged.
13. No public launch, beta cohort or production status is claimed without evidence.
14. Any expansion is a reviewed, approved change with a current rollback plan.

## 14. Open decisions

Beta cohort size and eligibility, supported regions, duration, feature scope, opt-in mechanics, feedback retention, analytics consent, moderation/support coverage, launch SLOs, observation windows, numeric pause thresholds, flag infrastructure, rollback mechanics, budget cap, legal/platform review owners and GA criteria remain open. No dates, cohort numbers, costs, conversion goals or service guarantees are invented.

## 15. Implementation status

Documentation and launch governance only. No beta program, cohort invitation, feature flag service, feedback API, analytics dashboard, support staffing, production environment, public event, paid monetization, launch approval or rollout is implemented or verified.

## 16. Cross-gate dependencies

- Gate 2.7–2.9: deployment, observability, incident response, recovery and security operations.
- Gate 3.7–3.8: moderation, appeals and support readiness.
- Gate 5.4–5.5: tournament operations, disputes and integrity.
- Gate 5.8: monetization and financial/legal controls.
- Gate 5.9–5.10: participant portal and official communications.
- Gate 5.11–5.12: onboarding, accessibility and low-bandwidth mobile UX.
- Gate 5.13: QA, release certification and production readiness.


## Addendum — Post-launch operations Gate 5.15

Gate 5.14 rollout approval does not itself provide a live operations team or service. Any future stage must assign event operations, SRE, support and moderation ownership; use authoritative service state; define safe pause/recovery; and complete post-event review. No live event or operations coverage is currently claimed.


## Addendum — Long-term governance Gate 5.16

Gate 5.14 rollout stages require ongoing governance beyond initial launch approval: named accountable owners, risk review, budget ceiling, vendor exit considerations and documented stop/review conditions. Beta or public rollout does not imply permanent funding, legal approval or service guarantees.
\n\n## Addendum — Tahapan rollout pada roadmap Gate 5.17\n\nSetiap tahap Gate 5.14 harus menunggu work package upstream Gate 5.17 dan bukti Gate 5.13 yang relevan. Internal alpha, closed beta, limited rollout dan GA adalah tahapan bersyarat, bukan jadwal atau komitmen. Fitur kritis yang belum diuji, review legal/platform, privasi, security, operasi atau budget yang belum disetujui berarti HOLD. Tidak ada beta/rollout yang diklaim.\n