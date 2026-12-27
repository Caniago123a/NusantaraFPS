# NusantaraFPS — Ranked Match Integrity, Disconnect Penalties, Reconnect Protection, AFK Detection & Competitive Fair Play Gate 4.9

**Status: competitive integrity policy and authority contract only. No live AFK detector, disconnect penalty engine, reconnect service, ranked enforcement or online 5v5 validation is claimed.**

## 1. Purpose and authority boundaries

Gate 4.9 defines how Ranked matches handle unexpected disconnects, intentional abandonment, inactivity, reconnects, server faults and fair-play incidents without punishing players on unreliable evidence.

- Matchmaking Authority admits eligible players and issues server-owned queue tickets.
- Match Authority locks the 10-human roster, factions, match identity and final result.
- Dedicated Match Server owns authoritative simulation, connection/session observations, match clock and server event stream (Gate 2.6).
- Identity/Session Authority authenticates the account and validates session/device credentials.
- Rating Authority applies ranked rating consequences only from trusted finalized Match Authority outcomes under versioned policy.
- Security/Fair Play Authority evaluates integrity signals and coordinates human review where required.
- Moderation Authority owns sanctions, evidence access, appeals and audit.
- Support Authority accepts player reports and routes technical or competitive disputes; it cannot alter results or rating.
- Season Authority supplies season/policy revision and finalization lifecycle.

No client, party leader, teammate, moderator UI or support agent can directly declare a winner, assign a loss, modify rating, change roster or grant compensation.

## 2. Ranked match identity and immutable context

At authoritative roster lock, persist:
- match ID and server allocation reference;
- exactly 10 unique human account IDs, five GARUDA and five RAJAWALI;
- locked roster revision and party/queue ticket references;
- season ID, playlist, ruleset and rating-policy revisions;
- server instance/build identity and authoritative start time;
- connection lifecycle event references;
- equipment snapshot reference and server event-stream integrity metadata.

A reconnecting client resumes only the same authorized account and match context. It cannot change account, faction, roster slot, party, equipment entitlement or season revision by reconnecting. Public player ID and username are never authentication credentials.

## 3. Connection lifecycle and disconnect classification

Track server-observed states with authoritative timestamps:
- CONNECTED
- DEGRADED (only when supported by reliable server/network evidence)
- DISCONNECTED
- RECONNECT_AUTH_PENDING
- RECONNECTED
- ABANDONMENT_REVIEW
- MATCH_TERMINAL

A disconnect event is an observation, not proof of intent. Classify incidents only from combined evidence such as server transport state, authenticated session lifecycle, repeated reconnect attempts, server health, match timeline and corroborating integrity signals.

Distinguish:
- transient network interruption;
- client app/process termination or device sleep;
- account/session expiry or revocation;
- server/region/hosting failure;
- deliberate leave action;
- repeated disconnect/reconnect behavior;
- suspected manipulation or exploit.

Do not infer deliberate abandonment solely from a lost heartbeat, packet loss, low FPS, device model, battery state, mobile network type or a single timeout. Client telemetry may help diagnose but is not authoritative proof.

## 4. Reconnect protection

Reconnect must:
- reauthenticate the same internal `game_account_id` and validate current session/revocation state;
- prove authorization for the same match and locked roster slot;
- route to the original live match server or an explicitly approved recovery path;
- restore only server-authoritative state (position, health, ammo, cooldowns, objective, score and match phase);
- reject stale, replayed, cross-account or cross-match reconnect tokens;
- use short-lived, single-purpose credentials and replay-safe/idempotent operations;
- prevent reconnect from resetting an AFK timer, clearing a valid penalty or changing the outcome;
- preserve match audit and connection history.

Reconnected clients must not submit a replacement state snapshot as truth. Server simulation remains authoritative; client prediction/interpolation are presentation only.

Reconnect grace duration, token lifetime, retry limits, state restoration behavior and whether the player returns to the same spawn/state are open policy/engineering decisions. No numeric values are invented.

## 5. AFK detection and false-positive protection

AFK detection is a risk/eligibility signal, not an automatic verdict. A future detector may consider multiple server-observed signals:
- absence of meaningful gameplay input over a policy-defined window;
- repeated identical or non-responsive input patterns;
- server-confirmed objective participation or lack thereof where meaningful;
- confirmed app/session state and match timeline;
- corroborating repeated behavior across matches, subject to privacy and retention limits.

Safeguards:
- Do not equate no kills, low score, defensive play, support role, camping, poor aim or losing with AFK.
- Do not rely on client-side AFK flags, local clock or self-reported activity.
- Account for spawn, death/respawn, loading, spectator/transition states, accessibility needs and approved pauses.
- Network degradation or server incidents must not be mislabeled as inactivity.
- Avoid invasive device fingerprinting or collecting unrelated personal data.
- Thresholds, sampling, confidence and review policy must be versioned, tested and approved before enforcement.

No AFK timer, warning interval, inactivity threshold or penalty amount is defined by this gate.

## 6. Voluntary leave, abandonment and penalties

A deliberate leave action may be recorded as a player action, but the competitive consequence is applied only after Match Authority evaluates the final match state and approved policy.

Possible policy outcomes to evaluate (not enabled by this document):
- warning or reconnect opportunity;
- no contest/void/remake where a verified server fault invalidates the match;
- match loss for a confirmed abandonment under approved conditions;
- temporary ranked queue restriction for repeated validated conduct;
- rating consequence only from the finalized result and Rating Authority policy;
- moderation review for exploitative or abusive patterns.

A teammate's accusation, report count, social block or single disconnect cannot independently impose a loss or ban. Do not punish the remaining team or award a win automatically until Match Authority validates the match outcome. No automatic bot substitution is allowed in standard ranked 5v5.

All penalty thresholds, durations, escalation rules, exemptions and appeal windows remain undecided. No numeric values are invented.

## 7. Match validity, remake, void and server incidents

Match Authority must classify terminal outcomes using authenticated server event stream and infrastructure health evidence:
- VALID_COMPLETED
- INVALID_SERVER_FAULT
- INVALID_INTEGRITY_FAILURE
- CANCELLED_BEFORE_START
- DISPUTED_REVIEW_REQUIRED

Exact terminal enum values are proposed and may be refined. A match is not final merely because a client displays a result screen.

A remake/void requires an approved reason and source evidence. A server crash, region outage, invalid event stream or authoritative simulation failure must not create a fabricated winner, loss, XP, leaderboard update, achievement, tournament result or ranked rating change.

If a match is invalidated:
- preserve original match and incident records;
- mark the outcome noncompetitive under approved policy;
- ensure downstream rating, progression, leaderboard, achievement, reward and season systems ignore it;
- notify players with safe, non-sensitive status;
- allow dispute/support routing without direct result edits.

No remake threshold, outage cutoff or compensation amount is defined.

## 8. Team fairness and anti-abuse

Fair-play controls should detect and investigate:
- coordinated disconnects to manipulate results;
- intentional reconnect loops to disrupt play;
- queue dodging after roster/side reveal, if such reveal exists;
- repeated AFK farming or input spoofing;
- account sharing or identity/session abuse;
- exploit attempts against reconnect, match clock or result finalization;
- collusion or win trading supported by corroborating trusted evidence.

Signals are not proof. Automated detection may rate-limit or route for review only within approved reversible safeguards; severe or permanent sanctions require established moderation process, human review and appeal. Do not publish detection thresholds or expose anti-cheat telemetry to opponents.

Party membership does not exempt players from individual conduct review. A party member's misconduct must not automatically punish all party members absent an approved evidence-based rule.

## 9. Rating, leaderboard, progression and rewards isolation

- Rating Authority updates MMR only from trusted finalized competitive Match Authority results and its approved policy.
- Leaderboard Authority consumes only eligible finalized results and season snapshots.
- Progression Authority grants XP only from approved trusted sources.
- Achievement Authority evaluates finalized eligible events; client progress is never accepted.
- Reward Orchestrator (Gate 4.7) consumes final eligible season/milestone sources only.
- Tournament Authority is separate; a Ranked disconnect outcome is not a tournament result.
- Wallet and Inventory cannot be modified by a disconnect detector, client, moderator or support agent.

No mission/achievement/ranked diamond source is implied. Ranked diamond rewards remain blocked pending dedicated Wallet source approval. Existing TopUp and tournament reward diamonds remain transferable with provenance audit.

## 10. Player communication, reports and appeals

Player-facing messages should distinguish reconnect available, match under review, match invalidated, finalized result and ranked restriction without exposing anti-cheat signals or another player's private data.

Players may report:
- connection or server incident;
- false AFK/abandonment classification;
- missing reconnect opportunity;
- suspected exploit or coordinated abuse;
- incorrect match validity or ranked consequence.

Support routes evidence to Match, Session, Security, Rating or Moderation Authority. Agents cannot edit roster, match result, rating, wallet or inventory. Appeals must preserve original decision, evidence provenance, reviewer, policy revision and final disposition. Evidence retention and player privacy follow Gate 3.7 and Gate 3.8.

## 11. Proposed APIs/events — not deployed

Possible internal events:
- `RankedConnectionStateChanged`
- `RankedReconnectRequested`
- `RankedReconnectAuthorized`
- `RankedReconnectRejected`
- `RankedAbandonmentSignalRaised`
- `RankedAfkRiskSignalRaised`
- `RankedMatchIntegrityReviewRequested`
- `RankedMatchValidityFinalized`
- `RankedPenaltyDecisionRecorded`

Possible read/command routes:
- `POST /v1/matches/{match_id}/reconnect`
- `GET /v1/me/matches/{match_id}/connection-status`
- `POST /v1/me/matches/{match_id}/integrity-appeals`
- `GET /v1/me/matches/{match_id}/integrity-status`

These are proposals only. Commands require authenticated account/session, match-scoped authorization, replay protection, rate limits and audit. Client cannot submit AFK verdict, abandonment classification, penalty, match validity or final result.

## 12. Audit, telemetry and reconciliation

Record correlation IDs linking queue ticket, roster lock, match server, session, disconnect/reconnect attempts, server health, terminal match result, rating decision and appeal. Keep client diagnostics separate from authoritative server evidence.

Monitor:
- disconnect/reconnect frequency and success by server/region/network cohort without over-collecting device data;
- server crashes and region health;
- false-positive appeals and overturned decisions;
- reconnect authorization failures and replay attempts;
- match invalidation and result-finalization lag;
- duplicate or conflicting terminal events;
- downstream rating/leaderboard/XP/reward events from invalid matches.

Redact credentials, private chat/voice content, payment data and unnecessary PII. Retention and access must be role-controlled and audited.

## 13. Acceptance checklist — NOT RUN

- [ ] Ranked connection lifecycle and incident classifications approved.
- [ ] Reconnect reauthenticates same account and same locked match/roster slot.
- [ ] Reconnect credentials are short-lived, scoped, replay-safe and revocable.
- [ ] Restored state comes only from authoritative server state.
- [ ] AFK detection has tested false-positive safeguards and approved thresholds.
- [ ] Network/server faults are distinguished from voluntary abandonment.
- [ ] Penalties are versioned, proportional, auditable and appealable.
- [ ] Match Authority finalizes valid/invalid/disputed outcome exactly once.
- [ ] Invalid matches cannot update MMR, leaderboard, XP, achievements, tournament or rewards.
- [ ] No automatic bot substitution or client-declared winner in Ranked 5v5.
- [ ] Security signals are reviewed without treating reports as proof.
- [ ] Support/moderation cannot directly edit match, rating, wallet or inventory.
- [ ] Disconnect, reconnect, server crash, replay, race, abuse and load tests pass.
- [ ] Unity compile, Play Mode, Android device/network tests and real online ranked 5v5 validation pass before release.

## 14. Open decisions

Reconnect grace, token TTL, retry policy, AFK definition/thresholds, warning flow, abandonment classification, match remake/void policy, penalty types/durations, repeated-offense escalation, exemptions, appeal window, evidence retention, regional handling, server health criteria, monitoring/SLO/cost and operational ownership. No values are invented.

## 15. Verified status and exit criteria

- [x] Gate 2.5/2.6, Gate 2.9, Gate 3.7/3.8 and Gate 4.5/4.6/4.8 boundaries reviewed.
- [x] Disconnect classification, reconnect protection, AFK safeguards, penalty authority, match validity and downstream isolation documented.
- [ ] Policy thresholds and penalty schedule approved — pending.
- [ ] Reconnect service and match-server connection lifecycle implemented — not done.
- [ ] AFK signal engine, review workflow and appeal integration implemented — not done.
- [ ] Match validity and Rating Authority integrations implemented — not done.
- [ ] Security, false-positive, reconnect, outage, concurrency and load tests run — not run.
- [ ] Unity compile, Play Mode, Android device/network and live ranked 5v5 tests — not run.

**Gate 4.9 is documentation and integration contract only. No live AFK detector, disconnect penalty engine, reconnect service, ranked enforcement or online 5v5 validation is claimed.**


## Addendum — Ranked tournament qualification and championship Gate 5.0

Tournament qualification must use a finalized immutable season snapshot and published qualification policy. Tournament Authority owns registration, roster, seeding, bracket, disputes and finalization. Ranked rank/MMR is not itself tournament placement. See `Docs/RANKED_TOURNAMENT_QUALIFICATION_SEEDING_CHAMPIONSHIP_INTEGRATION_GATE_5_0.md`. No tournament qualification or bracket runtime is implemented.


## Addendum — Tournament disconnect and fair-play review Gate 5.5

Disconnect, reconnect, AFK and anomaly signals must be evaluated against authoritative server evidence and contextual network/device conditions. A disconnect, low score, defensive play, loss or player report alone does not prove misconduct. Tournament hold/forfeit/remake follows published event policy; no automatic winner or permanent sanction is created by a signal. No detection service is implemented.
