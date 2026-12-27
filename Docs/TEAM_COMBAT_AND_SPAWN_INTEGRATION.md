# Team Combat and Spawn Integration

## Current source-level building blocks

- `NusantaraTeamAssignment.TryCreateBalancedTeams` accepts exactly ten unique, non-empty player IDs and deterministically assigns five Garuda and five Rajawali.
- `NusantaraRoomRosterSnapshot.TryCreate` validates up to ten unique accounts/participants. A locked roster must contain exactly ten assigned players split 5/5.
- `NusantaraTeamRosterApplier.TryApplyAssignments` validates ten assignment IDs, ten distinct player objects, and a 5/5 split before applying team identities. It is a local helper; it must receive trusted host/server assignments.
- `NusantaraRoomStartReadiness.TryValidate` is a local start gate: it accepts only a locked 10-player roster with five players per team, all assigned, and every participant currently Connected. `NusantaraRoomService.TryValidateCurrentRoomStart` additionally compares that roster count with the active Unity session count and checks room capacity. These are local preflight checks only; they do not prove host authority, lock a service-side roster, or start gameplay.
- `TeamIdentity` stores a combatant's team.
- `EnemyChase` now selects living players with a known opposing team only.
- `PlayerHealth.TakeDamage(amount, attacker)` now rejects damage when attacker and victim have the same known team.
- `TeamSpawnPoint` marks a transform for Garuda or Rajawali.
- `PlayerHealth` now chooses a random spawn marker matching its current `TeamIdentity` after the respawn delay. It filters out points blocked by nearby level colliders and points within 8 metres of a living opponent; if no safe team point is found, it falls back to the configured legacy respawn point, then its initial position.
- The prototype scene builder now creates five spawn markers for each team at opposite ends of the greybox map.
- `TeamDeathmatchManager` counts eliminations by Garuda/Rajawali identity and rejects same-team scoring.

## Remaining integration work

These components are not yet wired into one authoritative match flow. In particular:
1. A trusted host/server must create the ten-player roster and publish the locked snapshot.
2. `NusantaraTeamRosterApplier` can apply a validated assignment to local player objects. Production integration must call it only after the trusted host/server locks the roster; clients must not self-assign.
3. The current local prototype creates five markers per team, but production scenes still need reviewed, safe spawn placement. The selector checks nearby colliders and living opposing combatants within 8 metres. It does not yet check line of sight, spawn camping beyond that radius, moving hazards, or network authority.
4. Online respawn selection must run on the trusted server and replicate the result; the current selector is local prototype logic.
5. Match start must wait until the authoritative roster is locked and all required player objects are ready.
6. The room start gate is currently a local validation helper only. The trusted host/server must own roster locking, connection-state truth, and the actual match-start decision.
7. Online damage, elimination, respawn, score, and match-end state must be server-authoritative. The current MonoBehaviour prototype is local-only and is not a secure online implementation.
8. Add Unity tests for exact 10-player roster, duplicate/missing IDs, 5/5 lock, disconnected/reconnecting start rejection, assignment application, friendly-fire rejection, opposing-team damage, correct scoring, and team-specific respawn.

## Acceptance checklist for the first local prototype

- [ ] Ten test players can be represented as five Garuda and five Rajawali.
- [ ] A locked roster with fewer/more than ten or an uneven team split is rejected.
- [ ] Every player receives the server-selected team identity (local application helper added; network integration pending).
- [ ] Same-team damage does not reduce health or award score.
- [ ] Opposing-team damage can eliminate and award exactly one score.
- [ ] Respawn returns the player to a safe spawn belonging to their team (source logic added; Unity runtime verification pending).
- [ ] The HUD consistently displays GARUDA and RAJAWALI.
- [ ] Scene runs without Console errors and is checked on Android.

## Status

This document describes integration requirements. Existing source helpers, friendly-fire safeguards, team spawn markers, and local team-specific respawn selection have been committed. The local roster-to-player application helper, local room-start readiness gate, session-count preflight check, and basic spawn safety filters are now present. Host/server wiring, line-of-sight and advanced spawn-camping checks, Unity tests, authoritative online combat, and Android verification are not complete.


## Match-end combat shutdown guard (2026-12-27)

- Practice `EnemyChase` stops updating when the local TDM manager is stopped or finished.
- `PlayerWeapon.Fire()` blocks firing for a dead owner and after the local match ends.
- `PlayerHealth` prevents its delayed local respawn from occurring after match completion. The dead player's controller remains disabled; end-screen and lobby transition are not yet implemented.
- These are client/prototype safeguards only, not server-authoritative online match enforcement. Unity compilation, Play Mode, and Android validation remain pending.
