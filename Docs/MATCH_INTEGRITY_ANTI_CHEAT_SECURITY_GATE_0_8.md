# NusantaraFPS — Match Integrity & Anti-Cheat Security Gate 0.8

**Tanggal:** 27 Desember 2026  
**Branch:** feature/faksi-skenario-nusantara  
**Status:** security and match-authority design only. No anti-cheat runtime, dedicated server, authoritative simulation, or tournament settlement service is implemented.

## 1. Purpose and locked competitive rules

This gate defines how the future trusted match authority validates a 5v5 match and protects its result, player statistics, progression XP, leaderboard, and tournament awards.

Locked project rules:
- Match format: 10 unique authenticated accounts, exactly 5 GARUDA (Biru) and 5 RAJAWALI (Merah).
- Ordinary matches do not award diamonds.
- Tournament prizes are credited only after a trusted, finalized tournament award.
- Both Purchased/TopUp and TournamentPrize diamonds remain transferable between players; provenance stays separate for audit.
- Local practice/greybox and practice-bot results are never ranked, leaderboard, XP, or diamond-award evidence.
- Client-side score, kills, deaths, assists, hit reports, match-end screens, and result payloads are untrusted claims.

## 2. Trust and authority model

The competitive authority must run in a trusted server environment selected and threat-modeled before implementation. A player-hosted client, room creator, Relay join code, or client-side roster helper is not automatically trusted.

The trusted authority owns:
- authenticated participant-to-`game_account_id` mapping;
- 10-player roster, unique membership, team assignment and roster version/lock;
- match ID, lifecycle, server clock, mode/map/ruleset version;
- authoritative player state and combat validation;
- score, objective state, match timer, final result and finalization ID;
- disconnect/reconnect policy and duplicate-session handling;
- signed/ authenticated event delivery to profile, progression, leaderboard, and tournament services.

Clients may send bounded input intents (movement/control, fire intent, reload intent, interaction intent) but cannot declare authoritative position, damage, health, ammo, kills, score, winner, match duration, XP, rank, or rewards.

## 3. Match lifecycle state machine

Server-authoritative states:
- CREATED: match record exists; no roster locked.
- ROSTER_LOCKED: exactly ten unique authenticated accounts, five per faction, all eligible and connected according to the selected authority.
- RUNNING: one idempotent start decision has been committed.
- SUSPENDED: authority has paused or isolated the match under an approved operational policy; no result may finalize while unresolved.
- FINALIZING: match end condition is met and the authority is calculating/validating final state.
- FINALIZED: immutable result event committed exactly once.
- CANCELLED: invalid/aborted match closed without competitive awards under the published policy.
- DISPUTED: result held for review; no tournament prize or competitive reward is settled until resolution.

Transitions are atomic, versioned, server-timestamped, and audited. Duplicate or stale commands cannot move a match backward or finalize it twice. A cancelled or disputed match cannot be treated as a win/loss for awards unless a separately approved correction policy says otherwise.

## 4. Roster and team integrity

Before start, the authority must:
1. Resolve all ten participants from valid sessions to unique internal accounts.
2. Reject duplicate accounts, duplicate active combatants, revoked/restricted sessions, and ineligible participants.
3. Assign exactly five GARUDA and five RAJAWALI on the server; clients cannot select or overwrite teams.
4. Publish a versioned roster snapshot and atomically lock that exact version.
5. Invalidate readiness and refuse start if any participant disconnects/leaves before lock/start according to the state machine.
6. Bind every combatant, event, and final result to the locked roster version.

After start, a reconnect must map to the same account and existing participant slot. A different account cannot inherit a disconnected player's slot. Team changes, substitutions, and spectator transitions require explicit match policy and an audited authority event; do not allow ad hoc client changes.

## 5. Combat and simulation integrity

The authority must validate every state-changing combat event using server-owned state:
- fire cadence, weapon ownership/equip state, ammunition, reload state, cooldowns and legal weapon configuration;
- attacker/victim membership, opposing team, alive state, match state and spawn protection;
- hit/damage plausibility against authoritative positions, movement, line-of-sight or a documented lag-compensation model;
- movement speed, acceleration, jump, teleport/displacement bounds and legal movement states;
- health, damage, elimination, respawn and spawn-point selection;
- score/objective changes and match-end conditions.

The server must not trust a client-reported hit, damage amount, death, kill, assist, location, cooldown, or score. Friendly fire must follow the approved ruleset and cannot award opposing-team score. Practice targets and local bots must not leak into ranked participant statistics.

Networking model, tick rate, latency compensation, movement tolerances, weapon values, detection thresholds, and hardware/hosting choice are technical/product decisions requiring measurement. This gate intentionally assigns no invented numeric thresholds.

## 6. Event ledger, K/D/A, and result finalization

- Every accepted event has a unique event ID, match ID, locked roster version, server sequence number, server timestamp, actor/victim account references, event type, and ruleset version as applicable.
- Event ingestion is authenticated, bounded, schema-validated, ordered or reconciled under a documented policy, and idempotent.
- Kills, deaths, assists, score and objectives are derived from accepted server events, not client counters.
- Assist attribution uses a versioned server policy and damage contribution records; it cannot be submitted as a client-selected list.
- A match finalization transaction stores one immutable result and a unique finalization ID.
- Repeated finalization or event delivery must not duplicate career stats, match history, leaderboard points, XP, tournament standings, or rewards.
- Corrections append an audited correction/reversal event linked to the original; never silently overwrite the original result.
- Profile, XP, leaderboard and tournament consumers verify authority, schema/ruleset version, roster membership, event uniqueness and finalization status before processing.

## 7. Anti-cheat detection and enforcement

Detection signals may include:
- impossible or statistically implausible movement/combat sequences under the measured ruleset;
- repeated invalid fire/reload/ammo/hit requests;
- duplicate account/session participation or conflicting participant state;
- tampered client build/version or integrity signals where platform-supported;
- repeated protocol violations, malformed payloads, replay attempts, and unusual event rates;
- coordinated boosting, intentional feeding, match collusion, and tournament manipulation supported by corroborating evidence.

Detection is not proof by itself. Use graduated, reviewable actions:
1. reject invalid event/request;
2. rate-limit or temporarily restrict the offending session;
3. flag match/account for risk review;
4. hold disputed results and valuable awards;
5. apply a time-bounded restriction or sanction only under published policy and audit;
6. provide an appeal/review path before irreversible competitive penalties where practical.

Do not permanently ban solely from one heuristic, one report, or one anomalous metric. Preserve evidence with access controls and retention limits. Avoid invasive device fingerprinting and unnecessary collection of precise location or personal data.

## 8. Disconnects, lag, server outage, and dispute handling

- Disconnect, reconnect grace, pause, abandonment, draw, cancellation, and server outage behavior must be a versioned ruleset published before ranked/tournament launch.
- Do not infer a forfeit, winner, or loss solely from a client timeout.
- If authority loses trustworthy state, mark the match unresolved/disputed or cancel under policy; never synthesize a winner from client submissions.
- Reconnect restores the same authenticated account and match participant; duplicate combatants and duplicated event sequences are rejected.
- Client clock changes and local pause do not alter server match time.
- Dispute review must retain the original immutable event/result and append the resolution record.

## 9. Tournament and economy boundary

- Tournament registration, bracket, eligibility, standings, placements, MVP, and prize awards are controlled by a trusted tournament service using finalized match results.
- A match result alone does not directly mint diamonds. Tournament service must produce a unique, finalized award instruction.
- Diamond credit must be idempotent and linked to the tournament award ID, tournament ID, player internal account, and provenance bucket.
- Ordinary matches never award diamonds.
- No XP, rank, leaderboard, or valuable tournament reward is granted from local practice, bots, untrusted clients, disputed matches, cancelled matches, or duplicate finalization.
- Diamond transfer is a separate wallet operation; both Purchased/TopUp and TournamentPrize buckets remain transferable and provenance-preserving.
- Match authority cannot debit/credit wallets or alter account identity. Tournament service cannot bypass wallet ledger controls.

## 10. Privacy, telemetry, and operations

- Collect only telemetry necessary for security, fairness, operations, and support.
- Do not log passwords, OTPs, access/refresh tokens, provider credentials, private wallet details, or unnecessary personal/device identifiers.
- Use server-side timestamps, access-controlled evidence, retention schedules, audit logs, alerting, and incident response.
- Define hosting region, server capacity, failover, backups, patching, key management, monitoring, and operational ownership before production.
- Anti-cheat thresholds and enforcement policy must be versioned, documented, and reviewable.

## 11. Required acceptance tests

Roster and lifecycle:
1. Exactly ten unique authenticated accounts and 5/5 teams are required before start.
2. Client cannot choose teams, overwrite roster, or lock a roster version.
3. Duplicate account/session, revoked session, stale roster version, or disconnected participant is rejected.
4. One match can start and finalize at most once; stale/replayed transitions are rejected.
5. Reconnect restores only the same account/participant and does not duplicate combatants or events.

Combat integrity:
6. Client-submitted damage, health, position, ammo, cooldown, kills, deaths, assists, score, winner, and timer are never accepted as authoritative.
7. Invalid fire cadence, reload, weapon ownership, movement, hit, damage, and out-of-match events are rejected by server rules.
8. Friendly-team events cannot produce opposing-team kills/score under the approved ruleset.
9. Practice bots and neutral targets do not affect ranked K/D/A or progression.
10. Lag compensation and disconnect handling follow a versioned policy and do not trust client clocks.

Result and rewards:
11. Duplicate/reordered event delivery does not duplicate K/D/A, history, XP, leaderboard points, or tournament standings.
12. Cancelled/disputed match cannot issue competitive awards before resolution.
13. Match authority cannot directly mint or transfer diamonds.
14. Ordinary matches award zero diamonds.
15. Tournament prize credit requires a unique finalized tournament award and wallet idempotency.
16. Purchased/TopUp and TournamentPrize provenance remains distinct and both buckets remain transferable.
17. Corrections preserve original records and append auditable correction events.

Anti-cheat operations:
18. Detection signal alone does not automatically cause irreversible permanent sanction.
19. Invalid requests are rejected/rate-limited and evidence is access-controlled.
20. Tokens and private data are absent from logs/telemetry.
21. Outage or lost authoritative state cannot produce a fabricated winner or prize.

All tests require synthetic accounts and a controlled test environment. No real-money transactions or live player sanctions.

## 12. Release status and next gate

- [x] Trust boundary, match lifecycle, roster integrity, combat validation, event finalization, detection, and tournament/economy boundaries specified.
- [x] K/D/A, XP, leaderboard, and tournament result idempotency requirements specified.
- [ ] Trusted hosting/authority architecture selected and deployed — not done.
- [ ] Server-authoritative movement/combat simulation — not implemented.
- [ ] Roster lock, match lifecycle, event ledger, and finalization APIs — not implemented.
- [ ] Anti-cheat telemetry, review console, appeal process, and policy — not implemented.
- [ ] Tournament settlement integration — not implemented.
- [ ] Synthetic load, exploit, latency, reconnect, and replay tests — not run.
- [ ] Unity compile, Play Mode, Android device, and 10-player online tests — not run.

Gate 0.8 is a security design and acceptance contract only. It does not implement or prove anti-cheat, authoritative online 5v5, tournament settlement, or production readiness.


## Addendum — Matchmaking and private-room authority Gate 2.5

Matchmaking may request candidate allocation but cannot declare trusted match start, roster, faction, result or finalization. Match Authority must atomically validate exactly 10 unique eligible players with 5 per faction for standard 5v5, lock the roster and bind authenticated sessions. Queue cancellation, reconnect and hosting failure must reconcile without duplicate matches or ghost tickets. Private-room admission is owned by Room Authority; room code is not an authorization credential. See `Docs/MATCHMAKING_QUICK_MATCH_PRIVATE_ROOM_GATE_2_5.md`. No authoritative match host or queue service is implemented by this addendum.


## Addendum — Real-time dedicated server combat authority Gate 2.6

The dedicated match server is authoritative for movement, collision, weapon state, hit validation, damage, death, respawn, score and match clock. Client input is intent only; client transforms, hit/damage claims and results are untrusted. Authenticated ordered server events are validated by Match Authority before finalization. Tick rate, lag compensation, weapon values and hosting provider remain open. See `Docs/DEDICATED_MATCH_SERVER_NETWORK_COMBAT_AUTHORITY_GATE_2_6.md`. No authoritative simulation is implemented by this addendum.
