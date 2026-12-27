# NusantaraFPS — Security Operations, Anti-Cheat Monitoring, Fraud Detection & Player Protection Gate 2.9

**Status: security architecture, detection and player-protection contract only.** This gate defines trust boundaries, evidence handling, risk signals, review and appeal safeguards. It does not implement anti-cheat software, automated sanctions, fraud scoring, account protection service or live moderation operations.

## 1. Purpose and governing principles

- Protect fair play, accounts, player communications, payments, diamond transfers, store ownership, tournament results and personal data.
- Security decisions must be based on validated evidence, proportional response and documented review.
- A client report, client telemetry, one statistical anomaly or automated score is a signal for investigation, not proof of cheating or fraud.
- No irreversible sanction, permanent account closure, tournament disqualification or diamond confiscation may be based solely on an unreviewed automated signal.
- Match Authority, Wallet Authority, Identity Authority, Store Authority, Tournament Authority and Moderation Authority retain their own data and mutation boundaries.
- Security controls must not weaken the approved rule that **all diamond balances are transferable**, including TopUp-origin and tournament-reward-origin diamonds. Provenance is retained for audit, not used to deny transfer by source.
- Ordinary matches do not award diamonds. Tournament awards are issued only through the trusted tournament settlement path.
- Do not invent risk thresholds, transfer limits, cooldowns, sanction durations, fraud-loss amounts or device bans.

## 2. Threat model and trust boundaries

Threat categories include:
- Modified clients, memory tampering, automation, macros, aim assistance, wall/visibility cheats, speed manipulation and protocol abuse.
- Forged/replayed input, stale or cross-match credentials, packet manipulation, event injection and client-side result fabrication.
- Account takeover, credential stuffing, phishing, session theft, recovery abuse and impersonation.
- Payment fraud, duplicate purchase fulfillment, chargeback/voided purchase abuse and replayed Google Play purchase tokens.
- Diamond transfer scams, collusion, mule accounts, circular transfers, compromised recipients and attempts to exploit idempotency/concurrency.
- Tournament collusion, smurfing, roster substitution, match fixing, result manipulation and dispute abuse.
- Social abuse: harassment, spam, threats, malicious links, report brigading, ban evasion and privacy leakage.
- Insider misuse, excessive staff privileges, secret leakage, dependency/supply-chain compromise and provider compromise.

Trust rules:
- Client device, local save, UI state, reported stats and client-generated identifiers are untrusted.
- Authenticated identity must be derived from verified server session; public player ID is not authentication.
- Match inputs are validated by dedicated server; trusted results are finalized by Match Authority.
- Payment ownership is verified server-side against official purchase verification; pending/unverified purchases are not fulfilled.
- Wallet mutations are server-authoritative, atomic, idempotent and auditable. Client cannot credit, debit or set a balance.
- Moderation staff can review evidence and apply authorized sanctions but cannot alter match results or wallet ledger directly.
- Service-to-service calls use scoped credentials, least privilege, auditable identities and replay protection.

## 3. Anti-cheat telemetry and detection

Candidate server-authoritative signals:
- Movement/physics violations against server simulation constraints.
- Fire rate, reload, ammo, cooldown, weapon entitlement and impossible action sequences.
- Hit validation anomalies, impossible line-of-sight claims, invalid target state and suspicious server/client divergence.
- Repeated stale, duplicate, malformed, out-of-order or replayed commands.
- Repeated disconnect/reconnect patterns correlated with match state, without assuming every disconnect is malicious.
- Statistical performance outliers across sufficient trusted matches, adjusted for mode, skill, sample size, map and legitimate variance.

Requirements:
- Server checks must enforce legal state transitions at action time; post-match statistical detection is supplementary.
- Never trust client-provided kill/death/score, aim direction, hit confirmation, position, ammo, result or anti-cheat verdict.
- Detection must account for latency, packet loss, device performance, accessibility needs, controller/touch differences and legitimate skilled play.
- Keep raw evidence minimal and purpose-limited. Avoid collecting unrelated files, contacts, microphone content, screen recordings or invasive device data.
- No kernel-level driver or invasive Android privilege is assumed. Any device-integrity or platform attestation must be reviewed for Android compatibility, privacy, accessibility, false positives and store policy.
- Detection model/rules need versioning, test datasets, drift review, false-positive measurement and human escalation paths.
- Do not publish exact thresholds or exploitable detection internals to players; document them in restricted operational material.

## 4. Account security and session protection

- Require verified identity and server-owned session lifecycle; anonymous identity alone is not durable account recovery.
- Provide secure account linking/recovery with reauthentication, ownership proof, rate limits, notification and auditable state transitions.
- Use short-lived access/session credentials, rotation/revocation, secure transport and protection against replay and cross-account use.
- Apply rate limits and abuse detection to login, recovery, linking, invite, room-code, transfer, purchase and report endpoints.
- Notify players about high-risk security changes using privacy-safe messages; notifications do not grant authority or expose sensitive account details.
- Support session/device management and revocation only after identity/recovery policy and privacy review.
- Do not permanently ban an account solely because several users share a network, device model or public IP; shared households/mobile networks are legitimate.
- Recovery and account-linking disputes require human review and an auditable process.

## 5. Diamond, payment and store fraud controls

### Diamond ledger and transfers
- Preserve both provenance buckets (TopUp/Purchased and TournamentPrize/TournamentReward) for accounting, audit and dispute review.
- Both buckets remain transferable between players under the approved project rule. Do not create a source-based transfer restriction.
- Transfer request must be authenticated, recipient-resolved, idempotent and processed atomically as paired debit/credit entries with immutable counterparty and provenance records.
- Prevent negative balances, duplicate requests, replay, concurrent overspend and self-transfer if/when its policy is decided; self-transfer policy remains open.
- Risk signals may include unusual velocity, rapid circular flows, many newly created counterparties, repeated reversals/disputes, account takeover indicators and unusual recipient concentration.
- Risk signals may trigger step-up verification, temporary review of the affected operation where lawful and safe, or human review. They must not silently confiscate funds or permanently block all transfers.
- Do not invent per-transfer limits, daily caps, fees, holding periods or cooldowns. Product policy and legal review are required before adding them.

### Google Play TopUp and store purchases
- Verify purchase tokens server-side; fulfill only verified PURCHASED transactions, not pending purchases.
- Enforce globally unique purchase-token processing, idempotent grant, authoritative Google re-fetch for purchase lifecycle notifications, acknowledgement/consumption retry and voided/refund reconciliation.
- Store price and ownership are resolved by Store Authority, not client UI values.
- Atomic store purchase couples wallet debit, order, permanent ownership, balance and outbox event; retries must not double debit or duplicate ownership.
- Chargeback/refund/revocation behavior must use documented policy and audited compensating entries; never rewrite ledger history.
- Staging and test environments must not issue real-value purchases or rewards.

### Tournament integrity
- Tournament Authority locks eligible roster and bracket state; Match Authority supplies trusted finalized result; Wallet Authority issues the approved prize.
- Investigate roster substitution, collusion, repeated suspicious pairings, account sharing and coordinated result patterns using validated context, not a single association.
- Dispute window, prize amounts, paid entry fees and sanctions remain governed by separate approvals; paid tournament fees are not enabled by this gate.

## 6. Player reports, moderation and appeals

- Reports are untrusted allegations until reviewed. A report may preserve server-resolved evidence but does not prove its claim.
- Prevent report brigading with rate limits, duplicate clustering and reviewer context; do not discard legitimate repeated reports without review.
- Reporter identity, report reason and private evidence must not be disclosed to the reported player except where legally required and approved.
- Moderation actions must have reason codes, evidence references, actor identity, policy version, timestamp, scope, duration where applicable and audit trail.
- Use proportional staged actions where appropriate: warning, communication restriction, temporary feature restriction, temporary suspension and permanent sanction only under approved policy and review.
- Permanent sanctions and high-impact economic/tournament actions require human review and documented appeal path.
- Appeals must be reviewed by an authorized person not solely relying on the original automated signal; preserve relevant evidence for the approved appeal period.
- Do not automatically restore or punish based only on social graph, friendship, block status, shared IP or a single model score.
- Block/report behavior must preserve Gate 2.1 rules: blocking overrides social interactions and invitations; reports do not automatically ban; unblock does not silently restore revoked invitations.

## 7. Evidence, privacy and retention

- Evidence records should include source authority, event ID, server time, correlation ID, build/rule version, integrity metadata and access history.
- Preserve immutable authoritative match events, ledger entries and moderation audit references; do not retain excessive raw payloads.
- Use encryption in transit/at rest, role-based access, least privilege, audit logs and controlled export.
- Redact passwords, tokens, payment credentials, private chat/voice content and unnecessary personal data.
- Voice recording/transcription remains off by default unless separate consent, privacy and legal review authorizes a specific feature.
- Define retention, deletion, legal hold, player access and appeal evidence windows before launch; no duration is invented here.
- Restrict access to anti-cheat rule internals to prevent evasion while giving affected players a meaningful explanation of action category and appeal path.

## 8. Security operations and incident response

- Maintain security event taxonomy, severity, service owner, escalation contact and runbook for each critical system.
- Detect secret exposure, anomalous privileged access, unusual session issuance, mass account recovery, suspicious wallet mutations, payment verification failures, server integrity anomalies and abnormal API traffic.
- Use alert deduplication and correlation to avoid alert storms; alerts must be actionable and tested end-to-end.
- On suspected compromise: contain affected credentials/services, revoke sessions, preserve minimal evidence, assess affected accounts/data and communicate verified impact.
- On wallet anomaly: safely pause affected mutation path if integrity cannot be guaranteed; preserve ledger and process reconciliation through Wallet Authority only.
- On match integrity anomaly: hold result finalization and downstream rewards pending Match Authority review; never substitute client results.
- On anti-cheat false-positive spike: pause the affected rule/model, retain evidence, review impacted sanctions and provide appeal/reversal process.
- Security staff access must be time-limited, least-privilege, reviewed and audited; break-glass use requires post-event review.
- Incident response must integrate Gate 2.8 SRE and disaster-recovery runbooks.

## 9. Testing and abuse simulation

Required test categories:
- Forged/replayed/stale input, cross-match credential, client memory/state manipulation and server validation bypass.
- Movement/fire-rate/ammo/reload/hit/score tampering and network jitter/packet-loss false-positive cases.
- Credential stuffing, account recovery/linking abuse, session theft and revocation.
- Duplicate/replayed purchase token, pending purchase, void/refund notification, acknowledgement retry and concurrent fulfillment.
- Diamond transfer replay, concurrency/overspend, recipient substitution, circular transfer signals and ledger reconciliation.
- Tournament roster substitution, match-fixing indicators, duplicate finalization and dispute workflow.
- Report brigading, malicious links/spam, block bypass, reviewer privilege abuse and appeal evidence access.
- Privacy tests for logs, traces, crash reports, push payloads and staff exports.
- False-positive, false-negative, model drift and accessibility/device variance review.

Tests must use synthetic accounts and non-production value. Never test fraud controls using real player balances or real payments without explicit approval and a safe sandbox.

## 10. Acceptance checklist — NOT RUN

- [ ] Server is authoritative for movement/combat and clients cannot submit trusted match outcomes.
- [ ] Anti-cheat rules validate state transitions server-side and reject replay/stale/malformed actions.
- [ ] Client telemetry and statistical anomalies are treated as signals, not proof.
- [ ] False-positive, latency, packet-loss, device and accessibility cases are tested.
- [ ] Account recovery, linking, session revocation and rate limits are secure and auditable.
- [ ] Diamond transfers remain allowed from both provenance buckets and are atomic/idempotent.
- [ ] Provenance remains auditable without source-based transfer restriction.
- [ ] Risk signals do not silently confiscate diamonds or impose permanent automatic sanctions.
- [ ] Google Play purchase token verification, pending state, duplicate replay, void/refund and retry are tested.
- [ ] Store debit and permanent ownership grant are atomic and idempotent.
- [ ] Tournament rewards require trusted roster, finalized result and Wallet Authority settlement.
- [ ] Reports do not automatically ban; moderation evidence, reason codes and appeals are auditable.
- [ ] High-impact/permanent sanctions receive human review and independent appeal path.
- [ ] Staff privileges are least-privilege, time-limited and audited.
- [ ] Evidence handling, retention, redaction, privacy and access are approved.
- [ ] Security incident runbooks and anti-cheat false-positive rollback are rehearsed.
- [ ] Adversarial, concurrency, privacy, false-positive, payment and ledger tests pass before release.
- [ ] No anti-cheat, fraud, moderation or account-security feature is described as live until implemented and verified.

## 11. Open decisions

- Anti-cheat provider/approach, Android device-integrity support and privacy review.
- Detection rules/models, validation dataset, confidence handling and review staffing.
- Account recovery methods, device/session management and step-up verification.
- Transfer risk policy, self-transfer policy, limits/cooldowns/fees if any and legal treatment.
- Chargeback/refund/revocation policy and tournament dispute/appeal policy.
- Moderation categories, sanction ladder, reviewer roles, evidence retention and appeal windows.
- Privacy notice, data residency, lawful basis, deletion and regulatory notification.
- Security operations coverage, incident escalation, budget and provider.

Do not invent thresholds, product limits, sanction periods, legal conclusions or vendor choices. All future transfer safeguards must preserve the confirmed rule that TopUp and tournament-reward diamonds are both transferable.

## 12. Verified status

- [x] Threat model, trust boundaries, anti-cheat signals, account security, diamond/payment fraud controls, moderation, appeals and evidence safeguards documented.
- [ ] Anti-cheat runtime/provider, detection pipeline or moderation console implemented — not done.
- [ ] Account recovery/session security service deployed — not done.
- [ ] Fraud scoring, transfer risk workflow or automated case management deployed — not done.
- [ ] Security/privacy/legal review and operational staffing approved — not done.
- [ ] Adversarial, false-positive, payment, wallet concurrency, privacy and appeal tests run — not run.
- [ ] Live anti-cheat enforcement or fraud detection operational — not done.

**Gate 2.9 is a security operations and player-protection design contract only. No anti-cheat engine, fraud detector, automated sanction, moderation service, account protection deployment or security test completion is claimed.**

## Addendum — Account lifecycle and recovery security Gate 3.0

Account takeover, credential stuffing, identity-link collision, recovery abuse, refresh-token reuse and account enumeration are explicit threat cases. Recovery and linking require server-verified proof, one-time scoped challenges, rate limits, audit and conflict-safe handling; public player ID/display name is never sufficient proof. Session revocation after recovery and privacy-safe security notifications are required. Staff must never request passwords, OTPs, full tokens or recovery codes. Gate 3.0 does not change diamond transfer rights or provenance. No live account recovery/security control is claimed.

## Addendum — Provider token and session abuse Gate 3.1

Threat cases include forged/expired/wrong-audience/wrong-environment provider tokens, replay, identity-subject collision, concurrent first-login duplication, refresh-token reuse, stolen session and credential leakage. Required defenses include official server-side provider verification, unique atomic identity mapping, short-lived scoped game sessions, refresh rotation/revocation, rate limits, environment isolation, redaction and auditable security events. Client-side token decoding is not proof of identity. No provider verifier, session manager or live abuse control is deployed by this addendum.


## Addendum — Player safety moderation and appeals Gate 3.7

Gate 3.7 merinci player safety: report adalah risk signal, bukan proof; coordinated/retaliatory reporting harus dipertimbangkan; automated detection tidak boleh menjatuhkan permanent sanction sendiri. Evidence access, moderator roles, least privilege, audit, reversible containment, notification privacy dan independent appeal harus disiapkan. Block state tetap dimiliki Social Authority. Lihat `Docs/PLAYER_SAFETY_BLOCK_REPORT_MODERATION_APPEAL_GATE_3_7.md`. Tidak ada live anti-abuse/moderation runtime yang ditambahkan.


## Addendum — Achievement, trophy and title abuse Gate 4.0

Threat model Gate 4.0 mencakup event spoof/replay, farming, kill trading, collusion, multi-account abuse, tournament result manipulation, forged client trophy/title ownership dan reward duplication. Hanya trusted source event yang diterima; duplicate event/reward harus idempotent; altered payload conflicts menjadi signal. Automated risk score bukan proof dan tidak boleh sendirian memicu permanent sanction atau irreversible confiscation. Corrections/revocations memerlukan source evidence, actor, reason, timestamp, audit dan appeal path sesuai policy. Public profile tidak boleh membocorkan anti-cheat thresholds atau private moderation evidence. Achievement/mission diamond tetap blocked sampai Wallet source resmi tersedia; semua existing TopUp dan tournament-reward diamonds tetap transferable dengan provenance audit. Lihat `Docs/PLAYER_ACHIEVEMENT_CAREER_MILESTONES_TITLES_BADGES_TROPHIES_GATE_4_0.md`. Tidak ada live anti-cheat/fraud control baru.


## Addendum — Leaderboard manipulation and competitive season safeguards Gate 4.4

Risiko leaderboard meliputi win trading, boosting, collusion, smurfing, queue/region manipulation, intentional feeding dan replay/duplicate result. Semua ranking input harus berasal dari finalized trusted Match Authority records dengan dedupe/revision checks. Risk signal bukan bukti dan tidak boleh sendirian memicu permanent sanction atau irreversible rank confiscation. Koreksi leaderboard harus dapat diaudit, berbasis source evidence, policy revision dan appeal. Public leaderboard tidak boleh membocorkan threshold anti-cheat atau moderation evidence. Lihat `Docs/PLAYER_LEADERBOARD_GLOBAL_REGIONAL_COMPETITIVE_SEASONS_GATE_4_4.md`. Tidak ada anti-cheat/ranking runtime baru.


## Addendum — MMR manipulation, boosting and rating abuse Gate 4.5

Threat model rating meliputi boosting, win trading, collusion, smurf/alternate accounts, intentional feeding/losses, queue dodging, party manipulation, disconnect abuse dan region hopping. Rating update hanya dari trusted finalized Match Authority result dan harus idempotent/auditable. Risk signals hanya memicu investigasi; tidak menjadi bukti tunggal untuk permanent sanction atau irreversible rating confiscation. Koreksi perlu source evidence, authorized actor, policy revision, audit dan appeal. Lihat `Docs/COMPETITIVE_MATCHMAKING_MMR_SKILL_RATING_FAIRNESS_GATE_4_5.md`. Tidak ada anti-cheat/rating runtime baru.


## Addendum — Ranked eligibility, disconnect and sanction safeguards Gate 4.6

Ranked eligibility harus membaca canonical account/moderation state dari owning authority; risk score tidak boleh sendirian dianggap bukti atau memicu permanent ranked ban. Disconnect/server outage, forfeit, remake, no-contest dan rating correction memerlukan authoritative terminal state dari Match Authority serta audit/appeal policy. Public rank tidak boleh mengungkap private anti-cheat evidence. Lihat `Docs/RANKED_MODE_COMPETITIVE_PLAYLIST_PLACEMENT_PROMOTION_DEMOTION_GATE_4_6.md`. Tidak ada ranked enforcement runtime.


## Addendum — AFK/disconnect evidence and ranked fair play Gate 4.9

AFK, disconnect and collusion detections are risk signals, not proof. A single report, heartbeat loss, low score or network degradation cannot alone impose a loss or permanent sanction. Enforcement must be proportionate, audited, reviewable and appealable; thresholds remain open. Lihat `Docs/RANKED_MATCH_INTEGRITY_DISCONNECT_PENALTIES_RECONNECT_AFK_FAIR_PLAY_GATE_4_9.md`. Tidak ada detector/enforcement runtime.


## Addendum — Spectator abuse and competitive information protection Gate 5.3

Public spectator viewing must not reveal hidden player state, privileged anti-cheat signals, private team communication or real-time tactical information outside the approved anti-collusion policy. Access is revocable and auditable; rate limits, scraping defenses and privacy filtering are required. Reports remain signals, not proof. No monitoring/detection runtime is implemented.


## Addendum — Privileged tournament administration security Gate 5.4

Staff identity, event-scoped RBAC, least privilege, revocation, step-up authentication, dual control for designated high-risk actions, immutable/tamper-evident audit, conflict-of-interest checks and break-glass review are required. Anti-cheat/fraud signals remain leads, not proof. Dashboard must not expose secrets or unrestricted raw security telemetry. No RBAC/admin security runtime is implemented.


## Addendum — Tournament security and integrity Gate 5.5

Gate 5.5 applies threat modeling, detection-signal provenance, investigation workflow, proportional enforcement and appeal to tournament operations. Signals are not verdicts; no permanent sanction solely from a single automated anomaly or report count. Tournament match results remain Match Authority-owned and platform sanctions remain Moderation Authority-owned. No security runtime is implemented.


## Addendum — Security governance and succession Gate 5.16

Critical access must be role-based, least-privilege, recoverable and auditable. Do not store secrets in repository or continuity documents. Key-person unavailability triggers safe freeze of high-risk changes and authorized succession, not credential sharing. Risk documentation does not replace technical security controls or human review.
\n\n## Addendum — Security gate pada roadmap Gate 5.17\n\nSetiap work package Gate 5.17 harus memiliki threat review, least privilege, secret handling, audit trail dan failure/abuse tests sesuai risikonya. Sinyal anti-cheat/fraud tetap petunjuk untuk investigasi, bukan bukti tunggal atau hukuman otomatis. Roadmap tidak menggantikan kontrol keamanan runtime.\n