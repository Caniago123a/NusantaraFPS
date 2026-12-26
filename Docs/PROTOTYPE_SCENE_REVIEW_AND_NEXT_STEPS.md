# Prototype Scene — Review and Next Steps

Repository: `Caniago123a/NusantaraFPS`
Branch: `feature/faksi-skenario-nusantara`
Target: Unity 6.3 LTS / Android

## Purpose

This document records a source-code review of the first greybox scene builder and its referenced components. It is not a Unity execution, compile, or playtest report.

## What the editor builder currently creates

`Assets/Editor/NusantaraPrototypeSceneBuilder.cs` defines the menu `NusantaraFPS/Build First Prototype Scene` and targets:

`Assets/Scenes/Prototype_DesaNusantara.unity`

The builder creates:
- A world object with `PrototypeVillageBuilder`.
- A `TeamDeathmatchManager` and `PrototypeEnemySpawner`.
- Ten team spawn markers: five GARUDA and five RAJAWALI.
- One local player object with CharacterController, mobile movement, health, TeamIdentity, weapon, and mobile HUD.
- A child MainCamera with references assigned to movement, weapon, and HUD.
- A directional light and one practice target.
- The prototype scene in Build Settings only if it is not already listed; existing entries are preserved.

The builder creates one prototype only, not all 18 catalog map scenes. The scene asset is not confirmed to exist until the menu has actually been run in Unity Editor and the result verified.

## Greybox environment

`PrototypeVillageBuilder.cs` generates placeholder primitive geometry at runtime:
- Ground and two intersecting roads.
- Eight simple houses.
- Configurable tree and low-cover counts.
- One objective/outpost placeholder.

The builder clears its generated child geometry before rebuilding and uses a seeded local `System.Random` for tree/cover placement. These shapes are blockout geometry, not final art or historically accurate reconstructions. Collision, scale, sightlines, navigation, and mobile performance still require Unity review.

## Local combat prototype — not 5v5 online

The current editor builder assembles one local player whose default team identity is GARUDA and four practice bots assigned to the legacy RED alias for RAJAWALI. The bots are spawned by `PrototypeEnemySpawner`; they are not five connected human players and do not prove multiplayer synchronization.

The ten team spawn markers are present in the scene-builder source. The local practice bots are spawned by their own spawner and do not demonstrate authoritative online roster-to-spawn integration.

`EnemyChase.cs` now requires explicit team identities and selects only living player targets on the opposing team. `PlayerHealth.TakeDamage(amount, attacker)` rejects same-team damage when both identities are present. These are local prototype safeguards, not server-authoritative anti-cheat or network combat.

## Mobile controls and HUD

`MobileHUDBuilder.cs` creates:
- An EventSystem if none exists.
- A screen-space Canvas.
- Movement joystick.
- Right-side touch-look area.
- FIRE button.
- JUMP button labeled LOMPAT, wired to `PlayerMobileController.RequestJump()`.
- Match scoreboard when a `TeamDeathmatchManager` exists.

The jump button is positioned separately from FIRE in the lower-right HUD area. This is a source-level wiring change only: touch usability, overlap across aspect ratios, safe areas/notches, and actual jump behavior still require Unity and Android device testing.

## Match flow limits

The local `TeamDeathmatchManager` has a timer, score limit, and elimination scoring. It is a local MonoBehaviour rules prototype. The practice target is not a team combatant; bot elimination can increment local score when the attacker/victim identities are available. This does not implement authoritative online match results, player replication, reconnect, or persistent match history.

## Recommended verification order

1. Open the project in Unity 6.3 LTS and resolve all compile errors.
2. Run `NusantaraFPS/Build First Prototype Scene` from Unity Editor.
3. Confirm the generated scene exists at the expected path and inspect Console.
4. Enter Play Mode and verify camera, joystick, look, FIRE, target damage, bot targeting, respawn, scoreboard, timer, and match ending.
5. Add and test a jump control; check touch layout and safe areas.
6. Test on a real Android device for input behavior, frame rate, memory, heat, and device compatibility.
7. Only after this one-map vertical slice passes, formalize the reusable map kit and produce the remaining map scenes.
8. Treat online 5v5 as a separate milestone requiring authoritative roster, networking, replication, server-side combat/results, and multi-device tests.

## Status and limitations

- Builder and referenced source files are present in the working branch.
- The scene asset is not confirmed to exist in the repository.
- No Unity compilation, Editor execution, scene save, Play Mode test, Android device test, profiling, or APK build has been performed in this review.
- Do not describe this local one-player/four-bot prototype as a playable 5v5 online match.
- Do not describe all 18 maps as built; the 18 entries are a catalog and require individual scene production/validation.

## Source refinement — repeatable greybox generation (2026-12-27)

- `PrototypeVillageBuilder.Build()` clears the geometry children owned by the builder before rebuilding, preventing repeated builds from stacking duplicate geometry.
- Tree and cover placement use a local seeded `System.Random`, avoiding changes to Unity's global random sequence.
- Tree/cover counts have non-negative Inspector constraints.
- Source was verified by fetching the working-branch file (commit `2d2ae4289beb516074820c9398ead42db23516aa`, blob SHA `9131b552a01e9dfdd65ff937e351116ca9f2e9cf`).
- Source-level verification only; no Unity compile or runtime test has been performed.


## Mobile jump control source update (2026-12-27)

- `MobileHUDBuilder.cs` now creates a JUMP/LOMPAT UI button and connects its click event to the existing `PlayerMobileController.RequestJump()` method.
- The button is placed to the left of FIRE in the lower-right HUD area; its label is non-raycast text so the button receives the tap.
- Source change commit: `63edf9e261e7d9a364f4b179e8e452499117e33e`; blob SHA: `4ab684b162cb82f5bd952ea92a8158d5ec1f022d`.
- Verified by fetching the changed source from the working branch. No Unity compile, Play Mode, touch test, safe-area test, or Android device test has been performed.


## Android HUD safe-area source update (2026-12-27)

- Added `Assets/Scripts/UI/MobileSafeArea.cs`, which reads `Screen.safeArea` and applies normalized anchors to a dedicated HUD container; it refreshes when safe area or screen dimensions change.
- `MobileHUDBuilder.cs` now parents joystick, look area, jump, fire, and scoreboard under the safe-area container so the interactive HUD respects Android cutouts/insets as a group.
- Source files are present on the working branch and have been fetched for verification. This is source-level verification only; no Unity compile, Editor run, aspect-ratio test, notch test, touch test, or Android device test has been performed.
- Follow-up testing must confirm that the Canvas child safe-area anchors behave correctly on target Android devices and that the touch-look region still receives intended input.


## Scene-builder and combat cross-check (2026-12-27)

- Re-fetched the prototype scene builder, greybox builder, player health, enemy chase, player weapon, target health, team identity, joystick, and look-area sources from the working branch.
- The editor builder wires the player camera into the movement controller and weapon, and assigns the movement/weapon references to the HUD through SerializedObject. It saves one scene and appends it to Build Settings without replacing existing entries.
- The greybox world is generated by PrototypeVillageBuilder.Start() at runtime from primitive shapes. It remains a blockout and should not be mistaken for a finished map scene/art pass.
- The practice target uses TargetHealth but has no TeamIdentity; it is a target dummy, not an opposing player, and cannot demonstrate team elimination scoring. Enemy/player damage and bot setup still require a full scene-level test.
- The player weapon currently resolves TargetHealth only. Do not claim that player-vs-player or player-vs-bot shooting is implemented from this script alone.
- The source wiring and behavior were reviewed by fetching files from the working branch. No Unity compilation, builder execution, Play Mode, combat test, or Android device test was performed.


## Combat hit-routing source update (2026-12-27)

- PlayerWeapon now resolves PlayerHealth on the hit collider/parent before falling back to TargetHealth. It ignores a hit against its own PlayerHealth and passes the shooter's TeamIdentity to damage handling.
- TargetHealth now rejects damage when both attacker and victim have known matching team identities. Neutral practice targets without TeamIdentity remain damageable; team-identified targets can register an elimination with the local TDM manager.
- This closes a source-level gap for raycast hits against objects carrying PlayerHealth and preserves neutral target-dummy practice. It does not prove bot prefab composition, collider/layer setup, animation, network replication, or authoritative scoring.
- Re-fetched PlayerWeapon.cs and TargetHealth.cs after updates; source blobs: PlayerWeapon 1591783517328956500c0fbdb98136ead98ca387, TargetHealth c6b611cd87a810423e8691ddc6af0b836237f59c.
- No Unity compilation, Play Mode, combat test, or Android test has been performed.


## Local practice-bot population guard (2026-12-27)

- `PrototypeEnemySpawner.cs` now counts only objects carrying `EnemyChase` plus a RAJAWALI `TeamIdentity`, rather than counting every RAJAWALI identity in the scene. This prevents a future human RAJAWALI player from being mistaken for one of the four local practice bots if the prototype helper is reused accidentally.
- The spawner clamps the desired bot count and spawn radius at runtime and labels spawned capsules as RAJAWALI practice bots.
- This remains a local greybox spawner; it is not a network roster spawner and does not create human 5v5 participants.
- Source blob verified after update: `042c07dc55e06231d790bac71aefd73731200447`; commit `00f12bc4eeaaee2969199fd4ff7a41d4a72b4df2`.
- No Unity compile, Play Mode, bot respawn test, or Android test has been performed.


## Practice-bot line-of-sight safeguard (2026-12-27)

- `EnemyChase.cs` now requires a clear raycast path between bot and player before applying close-range damage. The ray ignores trigger colliders and uses a configurable `lineOfSightMask`.
- The bot still approaches its target using the existing lightweight movement and does not navigate around complex obstacles; this is not a NavMesh/pathfinding implementation. Collider/layer setup must be checked in Unity because a wrongly configured mask can block or permit attacks unexpectedly.
- Source verified after update: blob `853ada16bb9bf352741df827b43088ee15e7df77`; commit `0ba936e373ef31fef05eaf91c5ac266f25a8cde3`.
- No Unity compilation, Play Mode, obstacle test, or Android test has been performed.


## Practice-bot target scan throttling (2026-12-27)

- `EnemyChase.cs` now refreshes its nearest valid opposing-player target on a configurable interval (`targetRefreshInterval`, default 0.5 seconds) instead of searching all objects every frame when no target exists. Periodic refresh also allows reacquisition after a target dies and selection of a nearer opponent.
- The scan still uses `GameObject.FindGameObjectsWithTag("Player")`; this is a small-prototype safeguard, not a scalable target registry for a large online match. The default tag and team components must exist on the player root.
- Verified source blob after final correction: `477cf8673bf34328e6b0c5ff54f041fbe2875605`; commit `0710a6daf9c3671e6097b2395141004fbc88bfd8`.
- No Unity compile, performance profile, Play Mode, or Android test has been performed.


## Practice-bot collision-aware movement (2026-12-27)

- `PrototypeEnemySpawner.cs` now disables the primitive capsule's collider and adds a `CharacterController` configured for the bot. `EnemyChase` already uses `CharacterController.Move` when that component exists, allowing Unity collision response to slide the bot along colliders rather than directly changing its transform through walls.
- This is collision-aware movement, not route planning: bots can still stop at walls or fail to navigate around complex geometry. Grounding, step handling, collider layers, and movement feel require Unity scene tests.
- Source blob verified after update: `608afdc0f88fef6c557bd3f1707d05313d58f9e0`; commit `58721306b082919312e0816c23d7c3c55dd56ef7`.
- No Unity compile, Play Mode, obstacle/step test, or Android test has been performed.


## Practice-bot controller grounding correction (2026-12-27)

- Corrected the spawned bot `CharacterController.center` to `Vector3.zero`, matching the capsule root placement at one unit above the ground. The prior `Vector3.up` center offset would have placed the controller capsule too high relative to the visible capsule.
- `EnemyChase` now applies vertical gravity and grounded downward bias while using `CharacterController.Move`, including while standing in attack range. Horizontal pursuit stops at attack range, but vertical grounding continues.
- These changes address source-level placement/movement consistency only. Ground contact, slopes, steps, and collision behavior must still be validated in Unity; no Unity compile, Play Mode, or Android test has been performed.
- Verified source blobs: `EnemyChase.cs` `0317cae056eca04424b172fb8c50dfabb9181d91`; `PrototypeEnemySpawner.cs` `81bc75eb5afc39f2d320d4dd773e78a6bd0b08a0`. Commits: `296900d78efe0c2fe8ad21ff5d78fe4db1706bc2` and `f2b69a2982ef24af45037beb688495a079968ec9`.


## Match-end combat shutdown guard (2026-12-27)

- `EnemyChase` now stops target acquisition, movement, and attacks once the local `TeamDeathmatchManager` is not running or has finished.
- `PlayerWeapon.Fire()` now rejects shots when its owner is dead or the local match is not running/has finished.
- `PlayerHealth` caches the local match manager and cancels its pending respawn after the match finishes. The eliminated player's CharacterController remains disabled at match end; a separate end-of-match presentation/return-to-lobby flow is still required.
- This is a local prototype safeguard only. It is not authoritative server enforcement and does not prove online anti-cheat or network match-state synchronization. No Unity compile, Play Mode, or Android test has been run.
- Verified source blobs: `EnemyChase.cs` `088470deedfac162190cf351ac7166c2fb0b0f85`; `PlayerWeapon.cs` `9bafcc842f0fa3528e90b75d906307bc6e706197`; `PlayerHealth.cs` `4c2e90abef934630e5d431e546e0a4497f2c65bf`.
