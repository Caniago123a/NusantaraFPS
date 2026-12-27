# NusantaraFPS — Tournament Bracket Engine, Match Scheduling, Arena Assignment, Match Lobby & Tournament Match Flow Gate 5.2

**Status: tournament execution workflow and integration contract only. No live bracket engine, scheduler, arena allocator, tournament lobby, match orchestration backend, dedicated server allocation or online tournament is claimed.**

## 1. Purpose and authority

Gate 5.2 defines the operational path from a locked tournament roster to completed tournament matches and bracket progression. Tournament Authority owns bracket state, round progression, schedule, arena assignment, lobby admission, match readiness and tournament-level transitions. Matchmaking/Allocation Authority provisions eligible match capacity. Match Authority and the dedicated match server own live match execution and trusted result finalization. Tournament Authority consumes only the trusted finalized result to advance the bracket.

Gate 5.0 qualification and seeding and Gate 5.1 registration, check-in and roster lock are prerequisites. A bracket slot or lobby display is never proof of eligibility or authority.

## 2. Bracket model and state

Every event uses a versioned bracket definition and immutable bracket revisions. Tournament policy must explicitly select single elimination, double elimination, groups, Swiss, round robin or another supported format; this gate selects none. The engine must represent entrants, seeds, rounds, match slots, byes, dependencies, standings and advancement rules without assuming one format.

Proposed match states: CREATED → SCHEDULED → READY_CHECK → LOBBY_OPEN → ROSTER_VALIDATED → SERVER_ALLOCATING → SERVER_READY → IN_PROGRESS → RESULT_PENDING → FINALIZED. Exception states include POSTPONED, DELAYED, DISPUTED, VOID, REMAKE_PENDING, FORFEIT_REVIEW and CANCELLED. Only Tournament Authority may perform tournament state transitions; every transition has an authorized actor/service, event ID, bracket revision, idempotency key, reason and audit record.

Bracket progression is derived from a finalized Match Authority result or an explicitly approved administrative disposition under published event rules. No client or lobby host may set winner, score, advancement or next opponent.

## 3. Match scheduling

Schedules are server-owned and expressed in UTC with localized display derived for the player. A scheduled match binds event, stage/round, match ID, bracket revision, participants, arena/map policy, expected time window and schedule revision.

Scheduling policy must define minimum notice, check-in/readiness window, grace period, reschedule request rules, conflict handling, time-zone display, maintenance/outage handling, simultaneous matches and stage dependencies. No duration, match start time, event calendar, grace period or automatic forfeit deadline is invented here.

Reschedule requests are proposals, not schedule changes. Tournament Authority validates all affected participants, bracket dependencies, arena/server capacity and published rules before publishing a new schedule revision. Notifications are informational and cannot create or alter a schedule.

## 4. Arena and map assignment

Arena Assignment is a Tournament Authority-controlled selection of an approved tournament map/arena ID and versioned ruleset. Assignment must be compatible with event format, stage policy, region/hosting availability and map availability. Client asset names, local scene state or player preference cannot override the authoritative assignment.

Map selection methods—fixed map, rotation, captain choice, veto/pick, random draw or stage-specific pool—remain event-policy decisions. No map pool order, veto count, side selection, map version or random seed is invented. If a draw is used, its seed, input set, algorithm version and result must be auditable.

Use the previously approved tournament arena concepts respectfully; fictionalized tournament environments must not misrepresent sacred sites or turn memorial locations into combat spectacle. Map asset/scene readiness must be verified separately before an arena is enabled in production.

## 5. Tournament match lobby

The tournament lobby is a pre-match coordination surface, not the authority for roster, team, faction, eligibility or results. Lobby access requires a verified account session and a short-lived server-issued admission authorization bound to event, match, bracket revision, roster snapshot, account, expiry and nonce.

Lobby must display only approved event details: match state, scheduled time, authorized participants, team/faction assignment, assigned arena, readiness/check-in state and safe system notices. Private account IDs, recovery/session data, moderation evidence and hidden anti-cheat signals must never be exposed.

Invited participants cannot join by guessing a match ID or room code. Spectator access, coach access, substitute access, staff observation, stream delay and broadcast permissions are separate policy decisions and remain disabled unless explicitly approved. Party membership or friendship does not grant lobby admission.

## 6. Readiness and match start gate

Before allocation/start, Tournament Authority verifies the current locked roster revision, check-in state, participant eligibility, event status, bracket dependency, match policy and arena assignment. Match Authority independently validates the final active lineup and authenticated unique accounts.

For standard 5v5, the active match lineup is exactly 10 unique human accounts: five GARUDA and five RAJAWALI. No silent bot fill or substitution is permitted. A tournament format that differs requires a separately published and approved ruleset; it cannot silently override the standard format.

Readiness signals are explicit authenticated actions with server timestamps and expiry. A client countdown, UI state or captain attestation cannot bypass missing participant or server readiness. Timeout, no-show, outage, disconnect and remake outcomes follow published event policy; this gate invents no penalty or grace period.

## 7. Server allocation and live match execution

After readiness validation, allocation service provisions an approved dedicated authoritative match server and binds it to the tournament match, ruleset, arena/map version and locked roster snapshot. Server allocation failure leaves the match in a recoverable pending/delayed state; it must not advance a bracket.

Dedicated server owns movement, collision, weapon/ammo/reload, hit validation, damage, death, respawn, score and match clock under Gate 2.6. Client input is intent only. Relay or peer/listen-host architecture alone is not equivalent to authoritative dedicated tournament simulation.

Match server emits authenticated, ordered, replay-resistant result events. Match Authority validates stream completeness, server identity, roster binding, match policy, event sequence and finalization idempotency before producing a trusted result reference. Tournament Authority never accepts client scoreboards, screenshots, chat claims or an unauthenticated server callback as final result.

## 8. Results, disputes and bracket advancement

After match completion, state becomes RESULT_PENDING until Match Authority finalizes the trusted result. If a dispute, server crash, invalid event stream, participant mismatch or incomplete match is detected, the match enters hold/review; neither side advances automatically.

Tournament Authority applies the finalized result to the exact bracket revision and match slot. Advancement is an atomic, idempotent transition. Retries cannot create duplicate next-round slots, duplicate match assignments or two winners. A correction after advancement creates a new bracket revision and audited downstream reconciliation; prior revisions remain inspectable.

Remakes, forfeits, walkovers, disqualifications, double forfeits, unresolved ties and administrative rulings require explicit published rules and authorized review. No default winner or tie-break is invented.

## 9. Notifications and participant experience

Notification Authority may send schedule publication/change, lobby-open, readiness reminder, server allocation, match start, result pending, final result, dispute and next-round notices. Notifications are best-effort information; authoritative state must always be fetched from Tournament Authority.

Deep links require fresh authentication and object-level authorization. Push delivery, offline device state or a notification tap cannot auto-check-in, auto-accept a match, join a lobby, mark ready or change a bracket.

## 10. Reliability, security and observability

Use server-derived identity, object-level access checks, short-lived admission grants, idempotency keys, revision checks, atomic state transitions, event outbox, retry-safe allocation and audit trails. Protect against replay, stale bracket writes, lobby enumeration, unauthorized spectator access, schedule races, arena tampering, duplicate server callbacks and result spoofing.

Correlate event ID, bracket revision, match ID, allocation ID, server instance reference and Match Authority finalization reference. Redact secrets, session credentials, private player data and unnecessary network/device telemetry. Operational dashboards and alerts must not expose anti-cheat evidence to players or unauthorized staff.

Recovery must reconcile authoritative match and bracket state before accepting new mutations. An allocation timeout or worker retry cannot create a second active server for the same match without an explicit fenced replacement procedure.

## 11. Proposed API surface — not implemented

- GET /v1/tournaments/{tournament_id}/bracket
- GET /v1/tournaments/{tournament_id}/schedule
- GET /v1/tournaments/{tournament_id}/matches/{match_id}
- POST /v1/tournaments/{tournament_id}/matches/{match_id}/readiness
- POST /v1/tournaments/{tournament_id}/matches/{match_id}/reschedule-requests
- POST /v1/tournaments/{tournament_id}/matches/{match_id}/lobby-admission
- GET /v1/tournaments/{tournament_id}/matches/{match_id}/lobby

Bracket mutation, arena assignment, server allocation, match finalization, dispute resolution and advancement are privileged service workflows, not public client mutation endpoints.

## 12. Acceptance criteria

1. Bracket format and policy revision are explicit and immutable for each published revision.
2. Schedule is UTC server-owned and every change creates a revision and notification event.
3. Arena/map assignment is approved, versioned and server-enforced.
4. Lobby admission is authenticated, short-lived, match/roster/revision scoped and replay-safe.
5. Party/friendship/room code does not grant tournament admission.
6. Readiness validates locked roster, check-in, event state and match policy.
7. Standard 5v5 starts only with 10 unique humans, five per faction, without silent bot fill.
8. Dedicated authoritative server allocation is bound to one match and fenced against duplicate active allocation.
9. Match Authority finalizes only authenticated trusted server events.
10. Disputed, incomplete, invalid or crashed matches cannot advance automatically.
11. Bracket advancement is atomic, idempotent and tied to exact bracket revision.
12. Reschedule, remake, forfeit, walkover and correction workflows are auditable.
13. Notification cannot change authoritative state.
14. Retry, race, stale revision, server crash, allocation timeout, duplicate callback and recovery tests pass before release.

## 13. Open decisions

Bracket format, event stage rules, match duration, scheduling notice, check-in/readiness/grace windows, reschedule policy, map pool, arena assignment method, veto/pick, side selection, region/hosting, lobby capacity, spectator/broadcast access, server allocation provider, tick/network profile, remake/forfeit/tie rules, dispute SLA, notification channels, operating hours, budget and legal/platform review remain open. No numerical value or provider is selected here.

## 14. Implementation status

This gate is documentation and integration contract only. No bracket engine, scheduler, arena allocator, tournament lobby, server allocation integration, match orchestration backend, spectator system, admin console, deployment, Unity UI, Android test or live tournament operation has been implemented or verified.

## Addendum — Spectator and broadcast separation Gate 5.3

Spectator is an optional read-only view, never a tournament match authority. Spectator authorization must bind event/match, policy revision and approved audience role. Broadcast/scoreboard cannot change match state, readiness, score, result or bracket. Public viewing must honor approved anti-collusion delay and privacy filtering. See Gate 5.3; no spectator service is implemented.


## Addendum — Tournament operations and referee controls Gate 5.4

Tournament admin dashboard is a read/orchestration surface. It cannot alter match simulation, result or bracket directly. Match holds, reschedule, remake, void, correction and advancement must be performed by owning authority under published policy, revision checks and audit. No live referee console is implemented.


## Addendum — Match and bracket hold on integrity uncertainty Gate 5.5

If authoritative server event integrity, roster binding or result finalization is uncertain, Tournament Authority holds the affected progression under published policy. No automatic winner, bracket advancement, XP, MMR, achievement or award is produced until Match Authority resolves the trusted result. Corrections create auditable bracket revisions. No enforcement runtime is implemented.


## Addendum — Grand Final bracket finalization Gate 5.6

Championship readiness requires all predecessor matches finalized against the current bracket revision, valid event roster revisions and approved ruleset. The final match result must be finalized by Match Authority and unresolved dispute/integrity holds resolved before Tournament Authority atomically commits final placement. Corrections create new revisions; no inferred placement from an incomplete bracket.


## Addendum — Multi-event schedule and bracket separation Gate 5.7

Season calendar coordinates event schedule references but does not own or bypass event bracket, match lobby, roster lock, check-in or Match Authority result. Event schedule changes remain Tournament Authority-controlled and versioned; calendar display is not authorization to join or change a match.


## Addendum — Bracket, lobby and result E2E QA Gate 5.13

E2E tests must validate event-scoped lobby authorization, current locked roster revision, exactly ten unique humans with five per faction, no silent bot substitution, trusted Match Authority finalization and atomic/idempotent bracket advancement. Duplicate, stale, replayed, disputed, incomplete and crashed-match scenarios must fail closed or enter authorized hold. No live bracket or match flow test has been run.
