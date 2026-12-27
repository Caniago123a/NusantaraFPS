# Part 123 — Combat Lifecycle Integration Audit

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Objective

Continue WP-B by checking the integration boundary between `PlayerHealth`, `TargetHealth`, `EnemyChase`, `PrototypeEnemySpawner`, and `TeamDeathmatchManager`. This Part does not recreate Match History contracts or repeat Parts 121–122.

## Source findings

### PlayerHealth → TeamDeathmatchManager
- `PlayerHealth.TakeDamage` rejects non-positive damage, repeated damage while dead, and known same-team damage.
- Valid opposing damage is registered before health reduction; lethal damage enters the manager's idempotent per-life elimination path.
- The respawn coroutine disables the CharacterController during its delay, stops without respawning after match finalization, restores health/position, re-arms the manager's per-life elimination guard, and re-enables the controller.
- `RestoreHealth` rejects healing while dead/non-positive and clamps to a safe maximum of at least one.
- Respawn selection checks same-team spawn points, local geometry clearance, and distance from living opponents, then falls back to the configured respawn point or initial transform.
- This remains local Unity prototype behavior; it is not server-authoritative respawn.

### TargetHealth → TeamDeathmatchManager
- Target damage rejects invalid amounts, already-dead targets, and known same-team hits.
- For team-identified targets, valid damage is recorded for assist attribution and lethal damage uses the same player-elimination/stat/score path as PlayerHealth.
- Neutral practice targets remain damageable without team scoring.
- On lethal damage, the target root is destroyed. The local practice spawner later replaces missing Rajawali AI bots.
- The root-destruction assumption is suitable for the current primitive bot setup; nested production prefabs need an explicit ownership/destruction boundary before reuse.

### EnemyChase and PrototypeEnemySpawner
- Bot target acquisition requires a living PlayerHealth, a Player tag, and a known opposing TeamIdentity. Target refresh is periodic rather than every frame.
- Bots stop updating when the local manager is stopped or finished; attacks also require line of sight.
- The spawner creates local Rajawali practice bots with CharacterController, TeamIdentity, TargetHealth and EnemyChase; it stops replenishing after match finish.
- The current spawner's bot count is based on objects carrying EnemyChase plus Rajawali TeamIdentity. This is acceptable for the isolated greybox practice scene, but must be replaced by an explicit bot ownership/marker registry before human Rajawali players can share the scene.
- These are local AI practice bots, not a network roster or 5v5 human matchmaking implementation.

### Manager consistency
- The reviewed flow routes player and bot lethal events through `RegisterPlayerElimination`, guarded once per victim life.
- Respawn calls `RegisterPlayerRespawned` to re-arm one new elimination and clear stale damage contributions for that victim.
- Match finish prevents new manager damage/elimination events and stops the local bot/spawner loops.
- Local K/D/A, assists, score, timer and winner remain prototype state. Competitive online values must come from trusted Match Authority.

## Integration test source added

Added `Assets/Tests/EditMode/Player/CombatLifecycleIntegrationTests.cs` with three authored integration cases:
1. PlayerHealth lethal damage updates the same manager K/D/A and score path.
2. PlayerHealth rejects same-team damage without changing health or score.
3. TargetHealth rejects same-team damage and routes opposing lethal damage through manager stats/score.

The earlier `TeamDeathmatchManagerTests.cs` contains 10 authored manager-level cases. These are source files only; no Unity Test Runner discovery, compilation, or execution is claimed.

## Risks and remaining validation

- [ ] Run Unity 6000.3.0f1 import and compile; resolve any actual compiler output before further code edits.
- [ ] Discover and run all Player EditMode tests, including the 10 manager cases and 3 lifecycle integration cases.
- [ ] Play Mode validate real respawn delay, controller disable/re-enable, safe spawn/fallback, and no respawn after match end.
- [ ] Play Mode validate bot target acquisition, wall occlusion, bot death/replacement, bot stop at match end, and no duplicate score.
- [ ] Before a mixed human/bot scene, replace spawner-wide EnemyChase counting with explicit prototype-bot ownership.
- [ ] Android device validation for touch controls, HUD safe area, performance, heat and memory.
- [ ] Keep online 5v5 authority, network respawn, server-owned combat stats, result finalization and history separate from this local prototype.

## Status

**PART 123 SOURCE AUDIT AND TEST AUTHORING COMPLETE; UNITY VALIDATION PENDING.**

No Unity compile, EditMode execution, Play Mode simulation, Android APK/AAB build, device test, backend deployment, or online 5v5 test was performed or verified.
