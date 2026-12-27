# Part 124 — Practice Bot Ownership Isolation Audit

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Objective

Close the Part 123 finding that the local practice spawner identifies bots by the combination of `EnemyChase` and Rajawali team. A human Rajawali combatant could otherwise be counted as a bot if it reused the same AI component. Part 124 introduces an explicit local-only bot marker and verifies the counting boundary at source level.

## Source changes

### New component
Added `Assets/Scripts/Match/PrototypeBotMarker.cs`.
- Empty, sealed, disallow-multiple marker that explicitly labels a greybox practice bot.
- Documentation states it is not a network identity and is not evidence of AI ownership in authoritative online matches.

### Spawner change
Updated `Assets/Scripts/Match/PrototypeEnemySpawner.cs`.
- Newly spawned Rajawali practice bots receive `PrototypeBotMarker`.
- `CountAlivePracticeBots` counts only objects that have all three: `EnemyChase`, `PrototypeBotMarker`, and a `TeamIdentity` set to Rajawali.
- An unmarked Rajawali object is no longer treated as a practice bot merely because it has an AI component.
- A marked Garuda object is excluded.
- A marker without EnemyChase is excluded because the spawner is responsible for counting active AI practice bots, not arbitrary marked objects.

## Added test source

Added `Assets/Tests/EditMode/Player/PrototypeEnemySpawnerOwnershipTests.cs` with four authored cases:
1. Marked Rajawali bot is counted.
2. Unmarked Rajawali combatant is excluded.
3. Marked Garuda combatant is excluded.
4. Marker without EnemyChase is excluded.

These are test sources only. Unity Test Runner discovery, compilation and execution have not been performed.

## Compatibility and boundaries

- Existing team assignment remains `TeamIdentity`; the marker does not change team/faction rules.
- Player health, target health, damage, K/D/A, assist, score, respawn and match-finalization behavior are unchanged.
- This marker is a local greybox ownership tag only. Online 5v5 roster/AI ownership must be derived from trusted server-side participant records, not a client component or serialized marker.
- The spawner remains a local practice-scene helper. It is not matchmaking, network spawning, or authoritative bot control.

## Remaining validation

- [ ] Unity 6000.3.0f1 import and compile.
- [ ] Discover and run Player EditMode tests, including the four new ownership cases.
- [ ] In Play Mode, confirm the builder-spawned bots receive the marker and replenish after elimination.
- [ ] Confirm a human-like Rajawali object without the marker is never counted/replaced.
- [ ] Confirm marked objects on the wrong team and objects without EnemyChase are excluded.
- [ ] Confirm the spawner stops replenishing after match finalization.
- [ ] Android device validation remains separate and pending.

## Status

**PART 124 SOURCE CHANGE AND TEST AUTHORING COMPLETE; UNITY VALIDATION PENDING.**

No Unity compile, test execution, Play Mode simulation, scene generation, Android APK/AAB build, device test, backend deployment, or online 5v5 test was performed or verified.
