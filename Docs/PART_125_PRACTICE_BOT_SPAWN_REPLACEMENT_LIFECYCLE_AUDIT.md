# Part 125 — Practice Bot Spawn & Replacement Lifecycle Audit

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Objective

Continue Part 124 by validating the local practice-bot lifecycle: initial wave, replenishment after elimination, and stopping all spawning/replacement when the match is not active or has finished.

## Source change

Updated `Assets/Scripts/Match/PrototypeEnemySpawner.cs`:
- `Start` now only resolves the local `TeamDeathmatchManager`; it does not spawn bots before match state is known.
- `Update` waits while an existing manager is not running or is finished.
- The initial wave is created once, guarded by `hasSpawnedInitialWave`.
- Subsequent replenishment runs only after the configured respawn check interval and counts only explicitly marked Rajawali practice bots with `EnemyChase`.
- Once match state becomes finished, the spawner returns before initial spawn or replenishment. This prevents replacement after finalization.
- If no manager exists, the helper retains standalone local-greybox behavior and may spawn its initial practice wave. This is not an online or competitive mode.

## Added test source

Added `Assets/Tests/EditMode/Player/PrototypeEnemySpawnerLifecycleTests.cs` with four authored tests:
1. Spawner waits for the manager to enter running state before initial spawn.
2. Initial wave is spawned once, not duplicated by repeated Update calls.
3. Missing practice bot is replenished after the respawn check becomes due.
4. No initial spawn or replacement occurs after match finish.

Together with Part 124 ownership tests, this isolates the local spawner's counting and lifecycle expectations. These files are authored test sources only; Unity discovery, compilation and execution have not been performed.

## Boundaries

- This is a local greybox prototype lifecycle, not server-authoritative AI, online roster, network spawning, or 5v5 matchmaking.
- `PrototypeBotMarker` remains a local ownership marker only.
- No changes to player combat, weapon damage, K/D/A, assists, wallet, diamonds, inventory, tournament, match result, history, leaderboard, rank, or XP contracts.
- No new bot difficulty, navigation package, prefab catalog, AI strategy, or gameplay balance rule is introduced.

## Remaining validation

- [ ] Unity 6000.3.0f1 import and compile.
- [ ] Discover and run the four Part 125 lifecycle tests and four Part 124 ownership tests.
- [ ] Run all existing Player EditMode tests and confirm no regression.
- [ ] Play Mode confirm initial bot count, death/replacement delay, and no duplicates over repeated cycles.
- [ ] Play Mode confirm spawner remains stopped after score-limit or timer finalization.
- [ ] Verify the intended scene has a running match manager and that script execution order does not produce premature spawns.
- [ ] Android device build and runtime validation remain pending.

## Status

**PART 125 SOURCE CHANGE AND TEST AUTHORING COMPLETE; UNITY VALIDATION PENDING.**

No Unity compile, Test Runner execution, Play Mode simulation, scene build, Android APK/AAB build, device test, backend deployment, or online 5v5 test was performed or verified.
