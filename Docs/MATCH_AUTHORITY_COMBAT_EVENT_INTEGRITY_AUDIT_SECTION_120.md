# NusantaraFPS — Match Authority Security & Combat Event Integrity Audit (Section 120)

Date: 2026-12-27
Repository: Caniago123a/NusantaraFPS
Branch: feature/faksi-skenario-nusantara

## Scope and status

Security contract for the planned 5v5 Match Authority. This is a documentation audit, not an implementation claim. It extends Section 119's locked loadout and server-authoritative combat requirements.

## Existing source evidence

Inspected on the working branch:
- `Assets/Scripts/Match/TeamDeathmatchManager.cs`
- `Assets/Scripts/Combat/PlayerWeapon.cs`
- `Assets/Scripts/Combat/TargetHealth.cs`
- Section 119 combat audit and acceptance matrix
- Master Project Bible Section 29

Current source behavior:
- `TeamDeathmatchManager` keeps scores, K/D/A, assist contributions, elimination-per-life tracking, timer and finish state in local process memory.
- Its elimination guard is keyed by a local `TeamIdentity` object and is cleared on local respawn. It is useful for the local prototype but does not provide durable cross-process or distributed idempotency.
- `PlayerWeapon` uses a local camera raycast, local clock and serialized local weapon values, then directly invokes target damage.
- `TargetHealth` mutates local health and destroys the local root object.
- These sources do not prove authenticated event origin, server-side sequencing, cross-reconnect replay protection, durable event processing, or authoritative online finalization.

## Required Match Authority trust model

1. A protected combat command is accepted only from a currently valid Nusantara game-session credential, mapped by trusted Identity to the canonical Nusantara Account ID and an active participant in the exact match.
2. Provider access tokens/proofs remain exchange-only; public Player IDs, display names, client-supplied account IDs, team labels, roster indices and Unity object references are not credentials.
3. Match, participant, team, locked loadout, weapon entitlement and match phase are resolved from server-owned match state. Client claims may identify intent but cannot assign authority.
4. Authority rejects commands from revoked/expired sessions, non-roster accounts, wrong match, wrong participant binding, spectators, eliminated/dead players where disallowed, or finished/cancelled matches.
5. A client event never directly mutates durable K/D/A, score, match history, rank, XP, tournament evidence or wallet.

## Combat command validation

Before applying a shot/damage/elimination transition, authority validates:
- authenticated session and canonical participant binding;
- exact active match and permitted match phase;
- locked loadout and currently entitled/selected weapon;
- authoritative weapon cadence, ammo, reload and state;
- bounded and legal input data under the approved network contract;
- server-evaluated hit/target/geometry and target's current life/team state;
- event identity/sequence and replay status;
- legal mode rules, including friendly/self-target restrictions where applicable.

Client-reported hit, damage, target health, ammo, cooldown, timestamp, kill, assist, score or winner is never authoritative evidence.

## Event identity, replay and idempotency

- Every accepted state-changing command/event must be associated with a server-recognized unique event identity and match/participant scope. Exact identifier format is intentionally not defined here.
- Re-delivery of the same command identity must not apply damage or state transitions twice. Return/reconstruct the prior accepted outcome where safe; do not create a second damage, elimination, assist, score, history or reward effect.
- Reuse of an identity with a different payload is a conflict and must not be treated as a new command.
- Event identity must be bound to authenticated participant and match context. An identity from another match/account cannot be replayed to affect this match.
- Server-side ordering/sequence checks prevent stale, reordered or future commands from rolling weapon, life or match state backward. Exact sequence policy, tolerated gaps, buffering and timeout behavior require protocol design.
- Idempotency records and match state transitions must be committed atomically or through a recoverable durable processing design. A process restart must not reopen already accepted state-changing commands.
- Do not acknowledge an event as durably accepted before its authoritative state transition is safely committed.
- If a response is lost after commit, retry resolves to the same outcome. If commit status is unknown, do not guess success or issue a second effect.

## Atomic combat and score transitions

- Accepted damage, authoritative health change, damage contribution update and resulting elimination transition must be consistent as one logical transaction.
- One victim life may transition to eliminated only once. A second lethal event against the same life cannot create another death or team point.
- Kill attribution, assist attribution, death, team score and elimination record must derive from the same accepted elimination transition.
- Assist rules use only server-accepted damage contributions and server time. The assist window/value remains the already approved game rule; no new window or threshold is invented here.
- Respawn creates a new authoritative life/state generation only after the approved respawn transition. Old-life events cannot damage or eliminate the new life.
- Friendly/self damage, environmental damage, disconnect elimination and bot behavior must follow explicitly approved mode rules. This audit does not invent those rules.
- A match state revision or equivalent concurrency control must prevent simultaneous conflicting updates from overwriting one another. Exact implementation/database isolation is unresolved.

## Match lifecycle and finalization

- Authority owns match lifecycle transitions. Only valid server-controlled transitions may move a match through its approved states.
- Finalization is a one-way immutable boundary. After finalization, late/replayed combat commands cannot alter score, winner, duration, roster, K/D/A, assists or finalized evidence.
- A final result is derived from authoritative match state, locked roster and accepted event history, not a client summary or local Unity callback.
- Finalization retries must resolve to the same immutable result. Duplicate finalization requests cannot produce duplicate match history or downstream effects.
- If finalization or persistence has an unknown outcome, keep the operation pending/reconcilable; do not fabricate success or create a second result.
- Match history, leaderboard, rank, XP and tournament award pipelines consume only the trusted finalized result reference/record. Each downstream consumer must be idempotent against retries.
- Ordinary matches award no diamonds. Combat events, match score, client requests and finalized ordinary-match records cannot create wallet credits.

## Audit trail and operational integrity

- Preserve append-only or otherwise tamper-evident authoritative records for accepted/rejected state-changing commands, transitions, finalization and downstream reconciliation.
- Record enough correlation to investigate match, participant, event identity, state revision and decision reason without exposing provider secrets, session credentials or internal account identifiers in public DTOs/logs.
- Administrative/support access must not silently rewrite live match state or finalized results. Corrections require an approved, attributable, auditable correction process and must preserve original evidence.
- Monitoring should detect replay bursts, identity mismatch, impossible state transitions, repeated rejected commands and reconciliation gaps. Alert thresholds and automated sanctions require separate approval; do not invent them.

## Failure and concurrency scenarios

- Two lethal hits arrive concurrently for one victim life.
- Same shot/damage/elimination command is retried after timeout or reconnect.
- Same event identity is resent with altered target or payload.
- An old event arrives after respawn or after match finalization.
- Two commands race to consume the final ammunition or cross a reload boundary.
- Participant changes account/session while an old session request remains in flight.
- Server process restarts after state commit but before response delivery.
- Finalization commits but downstream history/leaderboard/tournament consumer times out.
- Match cancellation/disconnect overlaps with combat command acceptance.
- Two workers attempt to process the same match transition concurrently.

Expected invariant: no duplicate or unauthorized state mutation, no rollback to older state, no cross-account effects, and no false durable success. Recovery behavior must be deterministic and auditable.

## Required release gates

1. Trusted session-to-participant binding and match roster enforcement.
2. Server-owned combat state machine, hit validation and legal match phase checks.
3. Event identity, replay detection, payload-conflict handling and sequence/order policy.
4. Atomic/recoverable damage-to-elimination-to-score processing.
5. Life-generation isolation across respawn and stale event rejection.
6. Immutable, idempotent match finalization and downstream consumer deduplication.
7. Durable audit/reconciliation and operational monitoring.
8. Concurrency, process-restart, timeout, reconnect, duplicate and altered-payload staging tests.
9. End-to-end 5v5 staging and Android verification before any production-ready claim.

## Explicitly unresolved — do not invent

- Network protocol, command/event envelope and event ID format.
- Sequence number, gap, retry, buffering, timeout and ordering policy.
- Server runtime/provider, distributed processing model and database technology/isolation.
- Exact transaction/outbox/queue implementation and idempotency retention duration.
- Lag compensation, authoritative hitbox/rewind and clock tolerance.
- Disconnect, cancellation, environmental damage, bot and friendly-fire mode rules.
- Finalization schema, downstream endpoint names, error codes and service credentials.
- Monitoring thresholds, anti-cheat scores, automated penalties and appeal policy.

## Status

**AUDIT / SECURITY CONTRACT ONLY.** No Match Authority service, transport, durable event store, database transaction, replay cache, network replication, anti-cheat system or runtime code was implemented. No Unity compilation, EditMode/PlayMode execution, multiplayer staging, load/concurrency test, Android build or live 5v5 test is claimed.
