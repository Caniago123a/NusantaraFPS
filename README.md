# NusantaraFPS

A starter foundation for a mobile-first-person-shooter project targeting Android with **Unity 6.3 LTS**.

## Implemented starter systems

- Unity project metadata, package manifest, and generated-file ignore rules
- CharacterController-based player movement, jump, and camera look input
- Drag joystick component for mobile movement UI
- Touch-drag look area for camera control
- Raycast starter weapon and damageable target health
- Player health and a basic enemy chase/attack behaviour
- Team identity and a starter Team Deathmatch rules core (score limit, match timer, winner/draw event)
- Damage-to-elimination scoring for opposing team members, including bot eliminations
- Basic player respawn after elimination and automatic red-bot respawning
- Prototype spawner that creates four simple red-team bots for testing
- Optional UGUI scoreboard component (MatchHUD) for score, timer, and match result
- Mobile fire-button bridge
- Initial Unity Multiplayer Services package dependency
- Initial room service code for creating and joining 10-player sessions with optional password and Relay

## Current project status

This is a code and configuration scaffold, **not yet a complete playable or tested game**. The repository still needs a Unity scene, prefabs, UI layout, models, animations, audio, enemy setup, gameplay networking, and Android build settings. No APK has been built or device-tested.

## First scene setup in Unity 6.3 LTS

1. Create a scene named Main and save it under Assets/Scenes.
2. Create a Player object. Add a CharacterController, PlayerMobileController, PlayerHealth, and PlayerWeapon. Tag it Player.
3. Add a Camera as a child of Player, position it at eye height, and assign it to PlayerMobileController.cameraPivot and PlayerWeapon.aimCamera.
4. Create a floor with a collider so the player can stand on it.
5. Create a target cube with a collider and TargetHealth to test shooting.
6. Create a Canvas and EventSystem. Add a joystick background Image with a handle Image and MobileJoystick. Connect its On Value Changed event to PlayerMobileController.SetMoveInput.
7. Add a transparent UI Image on the right side of the screen with MobileLookArea and assign the Player. Make sure it does not cover the fire button.
8. Add a fire Button and connect its OnClick event to MobileFireButton.Fire. Assign the PlayerWeapon.
9. Create an enemy object with a collider and EnemyChase. Assign or find the Player at runtime; the Player must have the Player tag and PlayerHealth.

## Prototype scene generation

The repository includes a first greybox environment builder and an Editor menu tool. In Unity 6.3, wait for scripts to import, choose **NusantaraFPS > Build First Prototype Scene**, then open Assets/Scenes/Prototype_DesaNusantara.unity. This remains a greybox prototype and requires Editor and touchscreen testing.

The map data catalog contains all 18 planned map IDs. MapSelectionManager can load map scenes after those scenes are created and added to Build Settings. The five tournament environments remain fictional regional-inspired arenas and do not recreate disaster sites.

## Android preparation

In Unity Hub, install Unity 6.3 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK. In Unity, switch the build platform to Android and configure the package identifier, orientation, minimum API level, and quality settings before testing on a device.

## Online multiplayer roadmap

The online target is **5v5 global Quick Match plus Create Room / Join Room**. The first room service code is in `Assets/Scripts/Multiplayer/NusantaraRoomService.cs`; it provides service initialization, anonymous sign-in, session creation with Relay, public/private room selection, optional password, join code joining, and leave. The room capacity is 10.

**Online multiplayer is not implemented end-to-end or tested yet.** This service does not create the UI, synchronize FPS movement/weapons, implement team balancing, Matchmaker Quick Match, or provide an authoritative dedicated server. Unity Editor package resolution, service configuration, and Android network testing are still required. No APK has been built or device-tested.

## Tournament and diamond economy design

The initial proposed store pack is **50 diamonds for Rp5.000**. Both Top-Up and Tournament Reward diamonds are planned to be transferable in-game while preserving their source buckets. Product rules are documented in `Docs/TOURNAMENT_AND_DIAMOND_ECONOMY.md`; the conceptual secure backend API, atomic transfer flow, and ledger requirements are documented in `Docs/DIAMOND_WALLET_BACKEND_API.md`. These are planning documents and DTO scaffolding only: payments, backend wallet, transfers, brackets, and automated prizes are not implemented or enabled.
