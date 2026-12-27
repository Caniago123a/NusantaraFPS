# NusantaraFPS — Dedicated Match Server, Network Architecture & Real-Time Combat Authority Gate 2.6

**Status: architecture/security contract only.** This gate specifies how an online match server should own real-time simulation and combat. It does not implement a dedicated server, select a hosting provider, deploy infrastructure, or prove live online 5v5.

## 1. Core principle and authority boundary

For competitive online matches, the server is authoritative for game state. Android clients submit player intent/input and render server-approved state; they never authoritatively decide position, hit, damage, death, respawn, score, faction, match result, XP or rewards.

- Identity/session authority verifies the account and session.
- Matchmaking (Gate 2.5) selects candidates and requests allocation; it is not the combat simulation.
- Match Authority (Gate 0.8) owns match lifecycle, locked roster, start/end and trusted finalization.
- Dedicated Match Server simulates the live match using server-controlled rules and emits authenticated authoritative events.
- Wallet, progression, inventory, tournament, profile and leaderboard services consume only authorized finalized events from their owning authorities.
- Client-side prediction and interpolation are presentation techniques, never sources of trusted state.
- Relay or peer/listen-host transport alone does not provide authoritative dedicated-server simulation.

## 2. Server allocation, identity and lifecycle

A match allocation must bind an opaque match ID, approved build/ruleset version, server instance identity, region, locked roster revision, per-player authenticated session bindings and a short-lived server-issued connection credential.

Proposed lifecycle:
- PROVISIONING: trusted host capacity is requested.
- READY: server health/build/ruleset and match assignment validated.
- CONNECTING: roster members authenticate and connect.
- RUNNING: authoritative simulation is active.
- ENDING: termination conditions reached; inputs are closed or bounded.
- FINALIZING: Match Authority validates final event stream/result.
- CLOSED: server resources and credentials revoked.
- FAILED: allocation failed; matchmaking reconciliation begins.

The control plane must authenticate server instances and prevent a client from impersonating a server. Match server credentials are scoped to one match/instance, short-lived, rotatable and unavailable to clients. Secrets never enter Unity assets, source control, logs or mobile builds.

A match starts only after Match Authority confirms the locked roster and the server confirms readiness under the selected policy. Exact minimum connected players, reconnect grace and start timeout remain product decisions; do not invent values.

## 3. Real-time simulation model

The server owns authoritative simulation time, tick progression, movement state, collision world, weapon state, ammunition, reload, cooldown, health, armor if approved, death, respawn, objective state, score and match clock.

- Choose a fixed or otherwise explicitly bounded simulation-step model before implementation; tick rate and catch-up limits require profiling and approval.
- Bound input rate, payload size, command queue depth and per-client work to prevent resource exhaustion.
- Every input command carries a session-scoped sequence number and bounded client timestamp/intent metadata. Server validates monotonicity, duplicates, stale/future values and legal action transitions.
- Server simulation must not trust client delta time, frame rate, transform, velocity, hit claim or local cooldown.
- Physics/collision determinism requirements and acceptable platform variance must be specified for the selected Unity/server runtime.
- Server overload must degrade safely; never allow unbounded catch-up loops or silently skip authoritative validation.

## 4. Movement, client prediction and reconciliation

The client may predict its own immediate movement for responsiveness, but server state remains canonical.

- Client sends input intents (movement axes, jump request, stance/action state) rather than authoritative transform or velocity.
- Server validates movement against movement mode, acceleration, speed, jump availability, collision, map bounds, status effects and approved equipment snapshot.
- Server periodically sends authoritative state and acknowledgement of processed input sequence.
- Client reconciles prediction to authoritative state and replays only still-valid unacknowledged inputs.
- Remote players use interpolation from server snapshots; extrapolation is bounded and corrected when authoritative updates arrive.
- Teleports, respawn, map transitions, faction change or other discontinuities reset prediction history.
- Mobile touch controls, variable frame rate, background/resume and packet loss must not change server movement rules.
- Speed/acceleration/jump parameters are not to be invented in this gate; use approved gameplay tuning assets/config.

## 5. Weapon, hit validation and damage authority

The client sends a fire/action intent. It does not send a trusted "I hit player X" or damage amount.

Server validates:
- Player is alive, spawned, authorized in the current match and allowed to fire.
- Weapon is owned/entitled for the match, selected, compatible with the immutable match equipment snapshot and not disabled by rules.
- Ammo, reload, fire interval, cooldown, action state, input sequence and weapon state permit the action.
- Origin, aim direction, range, line of sight, collision, target state and map geometry are evaluated by server simulation.
- Damage amount, hit region, armor/reduction (if approved), assist, kill and death are calculated by authoritative rules.
- Invalid, duplicated, stale or impossible actions are rejected and recorded for risk analysis; a single anomaly is not automatic proof of cheating.
- Client hit markers, recoil animation and predicted effects are cosmetic until confirmed by server.

Hitscan/projectile model, spread/recoil algorithm, head/body multipliers, penetration, damage values, fire rates and lag compensation window remain game-balance decisions and must not be fabricated here.

## 6. Latency, lag compensation and fairness

Potential techniques include bounded server-side rewind for hit validation, interpolation delay and input buffering. They must be selected and bounded after measured network testing.

- Server time is authoritative; client clock is untrusted.
- Any rewind uses server-recorded historical snapshots and a strict maximum window.
- Rewind cannot reveal future state, bypass walls at current authoritative geometry, extend weapon cooldown or grant impossible movement.
- Region selection and latency policy must be disclosed and based on measured server/network data, not client claims.
- High latency, jitter and packet loss should produce predictable degradation and clear UI status, not hidden damage or movement advantages.
- Platform/input fairness and cross-region play require explicit product decisions.
- No latency threshold, rewind duration, tick rate or regional guarantee is approved by this document.

## 7. Respawn, death and match rules

Server owns life state transitions, spawn eligibility, spawn point selection, invulnerability windows (if approved), death attribution, score and objective state.

- Client respawn button is a request; server checks match mode, death state, cooldown and legal spawn rules.
- Spawn points and team assignment are derived from the locked Match Authority roster and approved map/mode rules.
- Client cannot choose an arbitrary spawn transform or clear death state.
- Reconnect cannot create a second life, duplicate player entity or reset cooldown.
- Match end conditions, tie-breaks, score caps and overtime must be specified by the relevant mode rules; do not invent them here.
- Practice bots remain local practice entities unless a distinct approved online bot policy exists. Standard competitive 5v5 must not silently replace disconnected humans with bots.

## 8. Replication, bandwidth and mobile performance

Replicate only the state each authorized client needs.

- Use server snapshots/deltas with sequence/versioning and bounded packet sizes.
- Define interest management by map region, team, visibility and gameplay relevance; never leak hidden enemy state through unnecessary replication.
- Reliable delivery is reserved for state transitions/events that require it; high-frequency movement snapshots may use a loss-tolerant strategy with sequence numbers.
- Separate control-plane traffic (auth, allocation, lifecycle) from high-frequency simulation traffic.
- Validate packet framing, lengths, enum values, IDs, rates and serialization boundaries before processing.
- Compression, interpolation and update frequency must be profiled on low-end Android devices and realistic mobile networks.
- Network loss, duplication, reordering, jitter, reconnect and server migration/failure must have defined safe behavior.
- No bandwidth target, tick frequency, packet budget or hardware tier is approved until profiling.

## 9. Disconnect, reconnect and server failure

- A disconnect does not immediately erase the authoritative player or grant a new identity; apply the approved reconnect grace policy.
- Reconnect requires a fresh verified session and match-scoped credential exchange; stale tokens are rejected.
- Server restores the canonical match player state, not client-saved health, ammo, position, kills or cooldown.
- Duplicate concurrent connections for one roster slot are resolved server-side.
- If the server process fails, Match Authority and orchestration determine whether a trusted recovery is possible or the match is voided under an explicit policy.
- Do not fabricate a winner or award XP/diamonds from incomplete/untrusted state.
- Recovery, migration, compensation and player-facing outage rules remain open decisions.

## 10. Equipment, attributes and fairness

- Match server loads an immutable server-validated equipment/loadout snapshot at match admission.
- Client cosmetic display cannot grant weapon entitlement, stat bonus, armor, ammo or combat authority.
- Gate 1.7 attribute formula, balance and server runtime are not approved as live competitive effects yet. AttributeEquipment bonuses remain disabled for competitive stat calculation until those approvals and tests exist.
- Server validates weapon entitlement and item compatibility against trusted inventory/progression records; client inventory snapshots are display data only.
- Loadout changes during match are rejected except for explicitly approved server-controlled mode transitions.
- Respawn, reconnect, weapon swap and scene reload must not apply attribute bonuses more than once.
- No pay-to-win stat effect may be activated by client configuration or unverified store item data.

## 11. Match event ledger and trusted finalization

The match server emits ordered, authenticated events with match ID, roster revision, server sequence, server timestamp, event type, actor/target references and ruleset version.

- Events are append-only or otherwise tamper-evident under the selected storage design.
- Duplicate/replayed events are idempotently ignored or rejected.
- Client telemetry is advisory evidence only and cannot directly set final kills, deaths, assists, score, winner or duration.
- Match Authority validates server health, roster, lifecycle, event continuity and final result before finalization.
- Finalized result is the only source for career/season statistics, XP, achievements, leaderboard and eligible tournament processing.
- Wallet credits and store purchases remain separate trusted workflows; a match result cannot directly mint diamonds.
- Dispute/review and invalid-match handling require explicit policy, audit and appeal procedures.

## 12. Security, anti-cheat and observability

Threat model includes speed/teleport, aim/fire-rate manipulation, wall/visibility abuse, fake hit/damage, ammo/reload bypass, replay, packet tampering, session theft, server impersonation, denial of service, modified client and collusion.

- Server validates every gameplay action and never trusts client transforms/results.
- Use least-privilege service identities, scoped secrets, credential rotation and encrypted transport.
- Protect allocation/control APIs separately from real-time data plane.
- Rate-limit and bound per-session commands; detect impossible state transitions and anomalous patterns.
- Detection produces evidence/risk signals for review; do not auto-ban solely from one heuristic or report count.
- Audit match build, ruleset, server instance, roster revision, lifecycle, result finalization and operator actions.
- Logs must avoid access tokens, private chat/voice content and unnecessary personal data.
- Monitoring covers tick health, CPU/memory, packet loss, RTT/jitter, input rejection, simulation backlog, crash/restart, allocation failures and finalization delay.
- Define incident response, evidence retention, player appeals and service rollback before production.

## 13. Hosting/provider selection gate

No hosting provider is selected here. Evaluate candidates using:
- Dedicated authoritative server process support and Unity 6.3 compatibility.
- Android client networking compatibility, regions near target players and measurable latency.
- Autoscaling, orchestration, health checks, graceful drain, restart and match placement.
- Cost per active match/player-hour, idle capacity, bandwidth/egress, logs, observability and support.
- Security controls, data location, contractual terms, service limits and operational burden.
- Build pipeline, headless server build support, deployment/rollback and reproducible versioning.
- Load-test evidence at expected concurrency, not marketing claims.

A peer/listen-host or relay service can assist connectivity but is not equivalent to a dedicated authoritative simulation host. Hosting cost and minimum viable concurrency must fit the project's very limited budget; no paid deployment is authorized by this gate.

## 14. Proposed service/API boundaries — not deployed

Illustrative control-plane operations:
- POST /internal/matches/{matchId}/server-allocation — request trusted instance allocation.
- POST /internal/matches/{matchId}/server-ready — authenticated server readiness.
- POST /internal/matches/{matchId}/connect-credential — issue short-lived roster-bound connection credential.
- POST /internal/matches/{matchId}/events/batch — authenticated server event ingestion.
- POST /internal/matches/{matchId}/finalize — request Match Authority finalization after validation.

These are internal proposals, not public client endpoints or deployed APIs. Gameplay packets use a separately designed real-time transport protocol. Never expose internal server credentials or event-ingestion authority to Android clients.

## 15. Acceptance tests — NOT RUN

- [ ] Client cannot authoritatively set transform, velocity, health, ammo, reload, hit, damage, death, respawn, score or match result.
- [ ] Input sequence replay, duplication, stale/future timestamps and malformed payloads are rejected safely.
- [ ] Server simulation uses bounded time steps, command queues, packet sizes and per-client processing.
- [ ] Movement validation blocks speed/teleport/jump/collision/map-boundary exploits.
- [ ] Fire validation checks life state, weapon entitlement, ammo, cooldown, origin, range, line of sight and target state.
- [ ] Server calculates damage, hit attribution, kill/death/assist and score.
- [ ] Client prediction reconciles to server state; remote interpolation and discontinuity resets behave correctly.
- [ ] Lag compensation, if enabled, uses bounded server history and cannot bypass authoritative rules.
- [ ] Respawn and reconnect cannot duplicate entities/lives or reset authoritative state.
- [ ] Match-scoped credentials reject stale, cross-match, expired and forged connections.
- [ ] Server instance identity is authenticated; client cannot impersonate server or submit trusted events.
- [ ] Replication does not leak unauthorized hidden enemy state and remains within profiled mobile budgets.
- [ ] Disconnect, packet loss, jitter, server crash/restart and allocation failure reconcile without fabricated winners/rewards.
- [ ] Immutable equipment snapshot is server-validated; AttributeEquipment remains disabled until Gate 1.7 approval.
- [ ] Event ledger is ordered, authenticated, replay-safe and finalized only by Match Authority.
- [ ] Security, exploit, load, soak, latency, concurrency, outage and recovery tests pass.
- [ ] Unity 6.3 dedicated/headless server build, Android client build, Play Mode and real multi-device 10-player 5v5 tests run before release.

## 16. Open decisions

- Hosting provider, topology, server regions, orchestration and deployment pipeline.
- Simulation tick rate, physics model, command/snapshot rates and bandwidth budgets.
- Weapon models, damage/armor rules, recoil/spread, hit regions and map collision policy.
- Lag compensation/rewind policy, latency fairness and cross-region rules.
- Disconnect/reconnect grace, duplicate connection and server-failure/void-match policy.
- Spawn, respawn, overtime, tie-break and match-end rules by playlist.
- Anti-cheat telemetry, review, sanctions, appeals and evidence retention.
- Server cost ceilings, concurrency targets, operational support and data location.

Do not invent tick rate, weapon values, damage, latency limits, hosting provider, cost, region guarantee or reconnect durations.

## 17. Verified status

- [x] Gate 0.8 Match Authority, Gate 1.7 equipment/attribute boundary, Gate 2.4 Party and Gate 2.5 matchmaking/private-room contracts reviewed.
- [x] Dedicated server trust boundary, simulation, movement, weapon/damage, replication, reconnect, event finalization and hosting selection criteria specified.
- [ ] Dedicated server runtime/build and trusted host provider selected — not done.
- [ ] Real-time transport, input protocol, replication and server simulation implemented — not done.
- [ ] Server-side movement/combat/respawn and anti-cheat validation implemented — not done.
- [ ] Match server orchestration, credentials, event ingestion and finalization deployed — not done.
- [ ] Load/soak/exploit/latency/recovery tests run — not run.
- [ ] Unity 6.3 server build, Android client build and 10-player online tests — not run.

**Gate 2.6 is an authoritative dedicated-server architecture/security contract only. No dedicated server, live combat authority, hosting provider, production deployment or operational online 5v5 is claimed.**

## Addendum — Build artifact and deployment lifecycle Gate 2.7

Dedicated match server release must use a separately built, immutable server artifact identified by source commit, toolchain, protocol version and digest; Android client builds are separate. Deployment/orchestration may allocate, drain and retire instances but cannot change combat authority or match outcomes. A draining instance must stop new allocations and preserve active matches according to an approved policy. Failed allocation/server startup must reconcile tickets and match state; no winner/reward may be fabricated. Provider, server platform, CI, regions, capacity and cost remain open. See `Docs/SERVER_DEPLOYMENT_PIPELINE_BUILD_AUTOMATION_INFRASTRUCTURE_COST_CONTROL_GATE_2_7.md`. No server artifact or deployment is implemented by this addendum.

## Addendum — Operational telemetry and match recovery Gate 2.8

Dedicated match servers must emit privacy-safe authoritative health signals for tick health, resource saturation, packet loss/jitter, allocation readiness, abnormal termination and event handoff. Client telemetry is diagnostic only and cannot establish trusted combat outcomes. If server state or event stream cannot be validated after failure, Match Authority must hold/void/reconcile according to approved playlist policy; it must not fabricate a winner, XP, leaderboard result or tournament reward. Live simulation restart is not assumed to resume a match. Numeric SLOs, reconnect/void policy, region recovery and retention remain open. See `Docs/SERVER_OBSERVABILITY_SRE_INCIDENT_RESPONSE_CAPACITY_DISASTER_RECOVERY_GATE_2_8.md`. No observability or recovery runtime is implemented.

## Addendum — Anti-cheat evidence and false-positive safeguards Gate 2.9

Dedicated server validates legal movement, weapon, ammo, cooldown, hit and state transitions; client-reported telemetry or post-match statistics are supplementary signals only. Detection must account for latency, packet loss, device variance and accessibility. Evidence must be privacy-minimized and versioned; a single anomaly/report must not trigger irreversible sanction. Match Authority alone finalizes results and downstream rewards. See `Docs/SECURITY_OPERATIONS_ANTI_CHEAT_FRAUD_DETECTION_PLAYER_PROTECTION_GATE_2_9.md`. No anti-cheat runtime or enforcement is implemented.


## Addendum — Match history provenance and finalized participant records Gate 4.3

Dedicated Match Server hanya memasok event combat kepada Match Authority melalui authenticated server event stream. Gate 4.3 boleh membaca match/participant records setelah Match Authority memvalidasi dan memfinalisasi hasil. Client telemetry, screenshot scoreboard, local history dan event stream yang tidak tervalidasi tidak boleh menjadi match history atau performance aggregate. Jika hasil void/dispute/correction, state harus eksplisit dan projection mengikuti revision resmi; timeline tidak menentukan winner. Lihat `Docs/PLAYER_CAREER_TIMELINE_MATCH_HISTORY_SEASON_RECORDS_PERFORMANCE_OVERVIEW_GATE_4_3.md`. Tidak ada match server atau history runtime baru.


## Addendum — Rating update requires finalized authoritative result Gate 4.5

Dedicated Match Server hanya memasok authenticated simulation events; Match Authority memvalidasi dan memfinalisasi match result. Rating Authority tidak boleh membaca client scoreboard, telemetry atau local result sebagai sumber rating. Roster ranked 5v5 harus terkunci 10 akun unik manusia dengan faction assignment authoritative. Disconnect, crash, remake, draw, dispute dan void memerlukan policy eksplisit sebelum rating update. Lihat `Docs/COMPETITIVE_MATCHMAKING_MMR_SKILL_RATING_FAIRNESS_GATE_4_5.md`. Tidak ada rating runtime.


## Addendum — Ranked reconnect and integrity Gate 4.9

Dedicated Match Server remains authoritative for simulation, connection lifecycle evidence and match event stream. Reconnect restores only server state for the same authenticated account and locked match/roster; client state is never accepted as truth. Disconnect is not proof of abandonment. Match validity and terminal result must be finalized exactly once before downstream rating/progression/reward. Lihat `Docs/RANKED_MATCH_INTEGRITY_DISCONNECT_PENALTIES_RECONNECT_AFK_FAIR_PLAY_GATE_4_9.md`. Tidak ada reconnect/AFK runtime.


## Addendum — Tournament match execution boundary Gate 5.2

Tournament Authority schedules and binds an event match to a locked roster, arena and ruleset. Dedicated Match Server executes authoritative simulation under Gate 2.6; Match Authority validates authenticated server event stream and finalizes the result. A lobby, client scoreboard or callback cannot act as match/result authority. Gate 5.2 does not implement server allocation or combat runtime.


## Addendum — Spectator read-only isolation Gate 5.3

Spectator feeds and observer cameras must remain isolated from dedicated server player input and match-control channels. They consume only approved filtered projections and cannot inspect or modify authoritative simulation state. Spectator load/outage must not affect match tick, combat, result finalization or server capacity reserved for active matches. No live feed implementation is claimed.


## Addendum — Tournament authoritative event integrity Gate 5.5

Tournament match events must bind authenticated dedicated server identity, match, event/bracket revision, locked roster, ruleset, arena version, monotonic sequence and timestamps. Replay, stale, duplicate, invalid or roster-mismatched events are rejected/quarantined. Match Authority alone finalizes; client-reported outcomes cannot produce competitive results. No runtime implementation is claimed.
