# Prototype Scene — Review and Next Steps

Repository: `Caniago123a/NusantaraFPS`
Branch: `feature/faksi-skenario-nusantara`
Target: Unity 6.3 LTS / Android

## Purpose

This review records what the current first-prototype scene builder and its referenced scripts appear to assemble. It is a source-code review, not a Unity execution report.

## What the editor builder currently creates

`Assets/Editor/NusantaraPrototypeSceneBuilder.cs` creates one scene at:

`Assets/Scenes/Prototype_DesaNusantara.unity`

The builder adds:
- A world object with `PrototypeVillageBuilder`.
- Match manager and enemy-spawner components.
- A player object with CharacterController, mobile movement, health, team identity, weapon, and mobile HUD components.
- A child camera tagged MainCamera and references wired to movement, weapon, and HUD.
- Directional light and a practice target.
- The prototype scene to Build Settings only if it is not already listed; other entries are preserved.

This is one greybox prototype only. It does not create the 18 catalog scenes.

## Existing greybox environment

`PrototypeVillageBuilder.cs` builds simple primitive geometry at runtime:
- Ground plane and two intersecting roads.
- Eight simple houses.
- Configurable tree and low-cover counts.
- One objective/outpost placeholder.

These are blockout shapes, not final art, historically accurate reconstructions, or optimized production assets. Review collision, scale, visibility, navigation, and mobile performance in Unity before expanding.

## Existing mobile controls

`MobileHUDBuilder.cs` creates a screen-space Canvas, EventSystem if missing, movement joystick, touch-look area, fire button, and scoreboard when a match manager is present. The joystick and look-area scripts provide touch input components.

The current scoreboard source labels sides as BLUE and RED. Before public release, update presentation consistently to GARUDA (Biru) and RAJAWALI (Merah), without changing the underlying team IDs.

## Important gameplay limitation found in source review

`EnemyChase.cs` searches for the GameObject tagged `Player` and attacks its `PlayerHealth`. The reviewed implementation does not check whether the enemy and player have opposing `GameTeam` values before chasing/attacking. Treat it as a simple practice dummy/enemy prototype, not as a valid 5v5 team-combat implementation.

Before using it in a team mode:
1. Define explicit team assignment for every combatant.
2. Add a same-team rejection check to target acquisition and damage.
3. Ensure damage, elimination, and score are authoritative for online play; client-side MonoBehaviour logic is not sufficient for competitive multiplayer.
4. Add tests for same-team protection, opposing-team damage, disconnects, and simultaneous eliminations.

## Recommended production order

1. Open the project in Unity 6.3 LTS and resolve compile errors first.
2. Run `NusantaraFPS/Build First Prototype Scene` from the Unity Editor menu.
3. Open `Assets/Scenes/Prototype_DesaNusantara.unity` and inspect Console for errors.
4. Run the scene in Editor; check camera, movement, look, fire, target damage, HUD, and score/timer.
5. Test on a real Android device for touch layout, safe areas, frame rate, memory, and heat.
6. Fix the team identity/targeting issue before treating bots as team combatants.
7. Only after the prototype passes, produce a reusable modular map kit and then the remaining 17 scenes.

## Status and limitations

- Source files and menu commands are present in the branch.
- The prototype scene asset is not confirmed to exist in the repository.
- No Unity compilation, editor execution, playtest, Android device test, profiling, or APK build has been performed as part of this source review.
- Do not describe the prototype, all 18 maps, or online 5v5 as playable until those steps have actually been completed and verified.


## Source refinement — repeatable greybox generation (2026-12-27)

- `PrototypeVillageBuilder.Build()` now clears the geometry children owned by the builder before rebuilding, preventing repeated context-menu/build calls from stacking duplicate roads, houses, trees, and cover.
- Tree and cover placement now use a local `System.Random` seeded from the configured seed. Building the village no longer resets or consumes Unity's global `UnityEngine.Random` sequence, reducing unintended effects on unrelated gameplay randomization.
- Tree/cover counts have non-negative Inspector constraints.
- Verified by fetching the updated source from the working branch (commit `2d2ae4289beb516074820c9398ead42db23516aa`, blob SHA `9131b552a01e9dfdd65ff937e351116ca9f2e9cf`).
- This is source-level verification only. No Unity compile, Editor execution, scene save, playtest, or Android performance test has been run. The generated environment remains greybox placeholder geometry.
