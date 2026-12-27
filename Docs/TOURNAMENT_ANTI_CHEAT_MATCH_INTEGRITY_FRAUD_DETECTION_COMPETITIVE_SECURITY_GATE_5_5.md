# NusantaraFPS — Tournament Anti-Cheat Enforcement, Match Integrity Review, Fraud Detection & Competitive Security Gate 5.5

**Status: security policy, authority boundaries and review workflow only. No live anti-cheat client, detection model, enforcement service, fraud engine or production tournament security system is claimed.**

## 1. Purpose and security principles

Gate 5.5 protects competitive tournament integrity across identity, roster, match execution, results, disputes and prize settlement. It extends Gate 2.9 security operations and uses Gate 2.6 dedicated server authority, Gate 4.9 ranked match integrity, Gate 5.1 event roster lock, Gate 5.2 match lifecycle and Gate 5.4 referee/dispute operations.

Core principles:
- Server authority: client telemetry and client-reported outcomes are never authoritative for match results, score, rewards or sanctions.
- Evidence before enforcement: an anomaly is a signal, not proof of cheating.
- Proportionality and due process: high-impact sanctions require human review, reasoned decisions, notice where safe and appeal.
- Least privilege and privacy: collect the minimum necessary data and restrict access.
- Separation of duties: detection, review, tournament disposition, moderation sanction and wallet settlement are distinct authorities.
- Reversibility and audit: preserve evidence provenance and append corrections rather than silently rewriting history.

## 2. Threat model and protected assets

Threat categories include unauthorized client modification, automation or input manipulation, tampered match messages, replayed/stale requests, identity/account abuse, roster substitution outside policy, collusion or deliberate match manipulation, result spoofing, server compromise/outage, spectator information abuse, dispute/evidence tampering, and tournament reward/transfer fraud.

Protected assets include:
- internal account identity and provider credentials;
- event registration, participant consent, locked roster and captain authority;
- match server allocation, ruleset, arena/map version and authoritative event stream;
- score, match result, bracket revision, season/qualification records;
- evidence, referee decisions, moderation cases and appeals;
- wallet ledger, tournament reward issuance, inventory and progression;
- staff roles, service credentials, audit logs and operational infrastructure.

This threat model does not assert that any player or account is cheating. Detection policy must be validated against legitimate gameplay, network variability, device diversity and accessibility needs.

## 3. Authority and trust boundaries

- Identity Authority resolves authenticated account and session; public player ID is not authentication.
- Tournament Authority owns event eligibility, roster lock, schedule, match lifecycle, dispute routing and bracket progression.
- Dedicated Match Server owns real-time simulation under Gate 2.6.
- Match Authority validates server identity/event stream and finalizes trusted match result.
- Security Operations aggregates risk signals and coordinates investigation; it does not manufacture match results.
- Moderation Authority owns player sanctions and appeals.
- Tournament Referee/Dispute Reviewer acts only within event-scoped delegated authority and cannot overwrite raw server events.
- Wallet Authority alone issues/reverses diamond ledger entries; Inventory/Progression Authorities own their grants.
- Notification Authority informs users and cannot enforce outcomes.

No dashboard, referee, support agent, client or automated risk model may bypass these boundaries.

## 4. Server-side match integrity controls

Every tournament match binds:
- event ID and tournament policy revision;
- match ID and bracket revision;
- locked roster snapshot and active lineup;
- match ruleset and arena/map content version;
- dedicated server allocation/instance reference;
- authenticated server identity and session;
- monotonic event sequence and server timestamps;
- Match Authority finalization reference.

Server validates player input intent against authoritative movement, collision, weapon state, ammo/reload, hit/damage, death/respawn, score and match clock. Client prediction is presentation only. Client-submitted scoreboards, kill counts, winner claims, local logs or screenshots cannot finalize a result.

For standard 5v5, the active lineup is exactly 10 unique human accounts, five GARUDA and five RAJAWALI. No silent bot substitution. Any approved exceptional tournament format must be explicitly versioned in event policy and independently validated.

Replay, duplicate, stale, out-of-order, impossible-state and roster-mismatch events must be rejected or quarantined according to server protocol. Match Authority must fail closed on missing/invalid authoritative evidence; no winner, XP, MMR, achievement, leaderboard or prize is created from an invalid or incomplete match.

## 5. Detection signals and confidence handling

Candidate signals may include:
- protocol/authentication violations and invalid server event sequences;
- impossible or inconsistent movement/combat state as determined by authoritative server validation;
- repeated integrity failures across independent matches;
- unusual account/device/session patterns subject to privacy/legal approval;
- suspicious roster, identity, queue or match relationship patterns;
- statistically unusual match outcomes or repeated coordinated behavior;
- unauthorized client build/version or failed integrity attestation where platform support permits;
- anomalous tournament result, dispute or reward request patterns.

Signals must include source, time window, affected event/match/account references, policy/model version, confidence/limitations and corroborating evidence references. Avoid single-metric thresholds and public accusations. A detection score is not a verdict.

Legitimate causes—latency, packet loss, device performance, accessibility settings, unusual but valid tactics, reconnects, shared networks and service outages—must be considered. Thresholds and model features require offline validation, false-positive analysis, privacy review and documented change control. Do not invent numeric thresholds or claim machine-learning capability exists.

## 6. Investigation and evidence handling

Investigation workflow:
1. Create a security case with unique ID and event/match/account references.
2. Preserve authorized server event references, integrity metadata and provenance.
3. Record signal source, detection version, time window and known limitations.
4. Apply conflict-of-interest and least-privilege assignment.
5. Correlate independent evidence; do not treat reports, screenshots or automated scores as conclusive proof.
6. Give affected parties an opportunity to respond where appropriate and safe.
7. Produce a reasoned recommendation with policy revision and evidence references.
8. Route tournament disposition to Tournament Authority and platform sanction to Moderation Authority.
9. Notify affected parties using privacy-safe language and provide appeal route where applicable.
10. Close with retention/deletion schedule and immutable audit trail.

Evidence must be minimized, encrypted in transit/at rest, access-controlled, integrity-checked and retained only under approved legal/policy period. Never request passwords, OTPs, refresh tokens, recovery secrets or payment tokens. Voice recording/transcription remains off by default.

## 7. Tournament collusion and match manipulation

Potential patterns include intentional match throwing, coordinated forfeits, prohibited account sharing, roster/identity substitution, result manipulation attempts, improper staff influence and spectator-assisted tactical disclosure.

A relationship or statistical anomaly alone does not prove collusion. Investigators must consider legitimate team relationships, common networks, shared households, device changes, schedule constraints and normal competitive strategy. Do not automatically punish a player for low kills, defensive play, disconnect, a loss or a report count.

Tournament Authority may place an affected match/result/advancement on hold only under published event rules and authorized workflow. Match Authority retains result validation. Referees cannot rewrite server telemetry. Bracket correction must create a new revision with audit and affected-party notice.

## 8. Account, roster and staff abuse protection

- Event participation requires authenticated account and explicit participant acceptance under Gate 5.1.
- Captain role is event-scoped and cannot impersonate another participant or alter account ownership.
- Locked roster changes use published substitution workflow and create new revisions.
- Account recovery and identity linking remain Identity Authority functions; support/referee cannot transfer accounts.
- Staff access uses individual accounts, least-privilege event scope, revocation, step-up authentication for high-risk actions and auditable break-glass.
- Staff conflicts of interest require reassignment or independent review.
- No shared admin credentials or unrestricted production secrets.

## 9. Diamond, prize and reward fraud controls

- Tournament award eligibility is based on finalized event/standing and policy revision under Gate 1.5.
- Wallet alone credits or reverses diamond ledger entries; Tournament Authority supplies a trusted award instruction, not direct balance mutation.
- Idempotency, unique award grant keys, atomic ledger/outbox, receipt and provenance are mandatory.
- Duplicate claim, replay, account mismatch, abnormal transfer patterns or inconsistent award state may trigger review, but do not automatically establish fraud.
- Corrections use audited compensating ledger entries through Wallet Authority; no direct database/balance edit.
- All TopUp and tournament reward diamonds remain transferable under the current global rule; source provenance is retained for audit. Gate 5.5 does not restrict transferability or decide store-spending priority.
- Mission/Achievement/Ranked reward diamond sources remain blocked until separately approved by Wallet. Do not reuse TournamentPrize or TopUp as a workaround.
- Support, referee and organizer cannot promise, grant or confiscate diamond balances.

## 10. Enforcement, sanctions and appeals

Possible temporary protective actions may include enhanced review, holding a disputed result or pausing an affected event transition when explicitly permitted by event policy. These are not final findings of guilt.

Sanctions—warning, temporary restriction, match/event disqualification, suspension or account action—must be defined by approved policy, proportionate to substantiated conduct, issued by the owning authority, documented with reasons and subject to appeal where required. No automatic permanent ban solely from one anomaly, automated score, report count or unverified allegation.

Emergency containment must be narrow, time-limited, reviewed and audited. Reinstatement, correction and compensation follow the owning domain's approved process. Public communication must avoid disclosing private evidence or falsely labeling a player.

## 11. Integration with Gate 5.2–5.4

- Gate 5.2: match schedule, lobby, arena and roster binding are integrity-checked; only trusted finalized Match Authority result advances bracket.
- Gate 5.3: spectator feed remains read-only and delayed under approved anti-collusion policy; spectator access logs and abuse reports can inform review but are not proof.
- Gate 5.4: organizer/referee dashboard shows permission-filtered case/status data; reviewers cannot access unrestricted security telemetry or mutate owning-domain state.
- Gate 2.8: security incidents use observability, incident response, backup and recovery runbooks; telemetry is not itself authoritative match evidence unless provenance is validated.
- Gate 3.7: platform sanctions and appeals remain Moderation Authority responsibilities.

## 12. Proposed API surface — not implemented

- GET /v1/admin/security/tournament-cases
- GET /v1/admin/security/tournament-cases/{case_id}
- POST /v1/admin/security/tournament-cases/{case_id}/assign
- POST /v1/admin/security/tournament-cases/{case_id}/evidence-references
- POST /v1/admin/security/tournament-cases/{case_id}/review
- POST /v1/admin/tournaments/{tournament_id}/matches/{match_id}/integrity-hold-requests
- GET /v1/admin/tournaments/{tournament_id}/matches/{match_id}/integrity-status

These are proposed contracts only. Authorization, event scope, evidence access, idempotency, policy revision and audit are mandatory. No client-facing endpoint can set a cheat verdict, alter a match result or impose a sanction.

## 13. Acceptance criteria

1. Dedicated server and Match Authority remain authoritative for match simulation and final result.
2. Every match is bound to authenticated server, locked roster, ruleset, arena version and event/bracket revision.
3. Client-reported scores, screenshots and reports cannot finalize results or rewards.
4. Risk signals retain provenance, version, limitations and confidence; signal alone is not proof.
5. False-positive review includes latency, device, accessibility, network and legitimate-play considerations.
6. Investigations are case-based, least-privilege, conflict-checked and auditable.
7. Tournament dispositions and platform sanctions are separated by authority.
8. High-impact sanctions have reasoned decisions and appeal path; no permanent auto-ban from one signal.
9. Diamond issuance/reversal is Wallet-owned, idempotent and provenance-preserving.
10. Existing TopUp and tournament reward diamond transferability is unchanged.
11. Security evidence and personal data are minimized, protected and retained under approved policy.
12. Failure, crash, invalid event stream or unresolved dispute cannot create a winner, advancement, XP, MMR or award.
13. Security, false-positive, replay, tamper, account/roster abuse, privilege, ledger idempotency, privacy and recovery tests pass before release.

## 14. Open decisions

Anti-cheat technology/provider, client integrity support, server telemetry schema, detection features/thresholds, review staffing, evidence retention, sanction matrix, appeal timelines, account/device policy, privacy/legal basis, tournament-specific rules, emergency hold authority, incident SLA, regions, operational cost and external security audit remain open. No numeric threshold, sanction duration, provider, budget or detection accuracy is invented.

## 15. Implementation status

Documentation and security contract only. No anti-cheat client/runtime, detection model, fraud scoring service, tournament case backend, enforcement automation, moderation integration, security operations dashboard, production alerting, deployment, Unity/Android test or live tournament enforcement has been implemented or verified.


## Addendum — Championship/Hall of Fame Gate 5.6

Security findings under Gate 5.5 may block publication until Tournament Authority resolves the affected integrity case under published policy. A risk signal alone does not establish a false champion or justify public accusation. Champion/MVP publication must reference finalized trusted records; no Hall of Fame mutation is authorized by Security Operations alone.


## Addendum — Series integrity and annual awards Gate 5.7

Security cases and integrity holds affecting an event must be resolved or explicitly excluded under the published series policy before its placement contributes to finalized series standings. Risk signals are not verdicts. Annual awards cannot be published from pending, disputed, voided or unverified event records. No scoring or award formula is selected here.


## Addendum — Tournament integrity education Gate 5.11

Player education may explain prohibited conduct, account sharing, unauthorized software, collusion, bug exploitation, fair-play reporting and dispute channels. It must not expose hidden anti-cheat signals, thresholds or evasion details. Tutorial completion, quiz answers or reports are not proof of innocence/guilt and do not trigger automatic sanctions. Moderation and appeal authority remain unchanged.


## Addendum — Security and tournament integrity QA Gate 5.13

QA must include adversarial tests for replay, forged client results, account sharing, roster/captain abuse, spectator leakage, unauthorized staff operations, false-positive review and appeal. Risk signals are not proof; no automatic permanent sanction may be inferred from one signal. Invalid/incomplete server event streams hold results and block bracket/reward progression. No anti-cheat runtime or security certification is claimed.
