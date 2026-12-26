# Team Combat and Spawn Integration

## Current source-level building blocks

- `NusantaraTeamAssignment.TryCreateBalancedTeams` accepts exactly ten unique, non-empty player IDs and deterministically assigns five Garuda and five Rajawali.
- `NusantaraRoomRosterSnapshot.TryCreate` validates up to ten unique accounts/participants. A locked roster must contain exactly ten assigned players split 5/5.
- `TeamIdentity` stores a combatant's team.
- `EnemyChase` now selects living players with a known opposing team only.
- `PlayerHealth.TakeDamage(amount, attacker)` now rejects damage when attacker and victim have the same known team.
- `TeamDeathmatchManager` counts eliminations by Garuda/Rajawali identity and rejects same-team scoring.

## Remaining integration work

These components are not yet wired into one authoritative match flow. In particular:
1. A trusted host/server must create the ten-player roster and publish the locked snapshot.
2. The roster assignment must be applied to each spawned player's `TeamIdentity`; clients must not self-assign.
3. Each team needs five configured spawn transforms. A server-side spawn selector must choose a valid spawn for the assigned team and avoid spawning inside opponents or geometry.
4. Respawn must use the player's current team's spawn set, not only the single optional `PlayerHealth.respawnPoint` field.
5. Match start must wait until the authoritative roster is locked and all required player objects are ready.
6. Online damage, elimination, respawn, score, and match-end state must be server-authoritative. The current MonoBehaviour prototype is local-only and is not a secure online implementation.
7. Add Unity tests for exact 10-player roster, duplicate/missing IDs, 5/5 lock, assignment application, friendly-fire rejection, opposing-team damage, correct scoring, and team-specific respawn.

## Acceptance checklist for the first local prototype

- [ ] Ten test players can be represented as five Garuda and five Rajawali.
- [ ] A locked roster with fewer/more than ten or an uneven team split is rejected.
- [ ] Every player receives the server-selected team identity.
- [ ] Same-team damage does not reduce health or award score.
- [ ] Opposing-team damage can eliminate and award exactly one score.
- [ ] Respawn returns the player to a spawn belonging to their team.
- [ ] The HUD consistently displays GARUDA and RAJAWALI.
- [ ] Scene runs without Console errors and is checked on Android.

## Status

This document describes integration requirements. Existing source helpers and friendly-fire safeguards have been committed, but roster-to-player wiring, team spawn selection, Unity tests, authoritative online combat, and Android verification are not complete.
