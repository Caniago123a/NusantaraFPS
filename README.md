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
- Initial Unity Multiplayer Services package dependency for future online integration

## Current project status

This is a code and configuration scaffold, **not yet a complete playable or tested game**. The repository still needs a Unity scene, prefabs, UI layout, models, animations, audio, enemy setup, networking implementation, and Android build settings. No APK has been built or device-tested.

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

The repository includes a first greybox environment builder and an Editor menu tool:

1. Open the project in Unity 6.3 LTS.
2. Wait for scripts and packages to import.
3. In the Unity menu, choose **NusantaraFPS > Build First Prototype Scene**.
4. Open Assets/Scenes/Prototype_DesaNusantara.unity and press Play.
5. The prototype creates a simple village layout from Unity primitives, a player, a camera, a directional light, a practice target, and a generated touch HUD (left movement joystick, right-side look area, fire button, and live TDM scoreboard).
6. This is still a greybox prototype, not a finished game. The generated touch controls are wired in code but must be tested on a real touchscreen. Enemy AI placement, art, audio, TDM bot balance, respawn timing, audio, scoreboard layout, and Android performance still need integration and testing.

The map data catalog contains all 18 planned map IDs. MapSelectionManager can load map scenes after those scenes are created and added to Build Settings. The five tournament environments remain fictional regional-inspired arenas and do not recreate disaster sites.

## Android preparation

In Unity Hub, install Unity 6.3 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK. In Unity, switch the build platform to Android and configure the package identifier, orientation, minimum API level, and quality settings before testing on a device.

## Important limitations

The scripts are starter components. Mobile input events, scene references, colliders, UI raycast settings, bot behavior, respawn logic, scoreboard layout, and gameplay balance must be tested in the Unity Editor. Enemy movement is deliberately simple and does not use NavMesh pathfinding.

## Rancangan map Nusantara

Rancangan konten 18 map telah dicatat di Docs/MAP_DESIGN.md:
- 13 map utama yang terinspirasi sejarah dan lanskap dari berbagai wilayah Indonesia.
- 5 arena turnamen fiksi yang terinspirasi lanskap regional.

Map Aceh menggunakan konsep **Kota Bersejarah Banda Aceh**, bukan masjid atau tempat ibadah. Tempat ibadah dan lokasi memorial tidak dijadikan arena baku tembak. Dokumen tersebut masih berupa rancangan; map 3D dan scene Unity belum dibuat atau diuji.

## Respawn prototype

The prototype restores the player after a short delay at the original spawn position (or an assigned respawn point), and the red-team spawner replaces eliminated bots while the match is active. Bot eliminations against the player also add a point to the red team. These are starter rules only: spawn protection, multiple spawn locations, anti-spawn-camping, and full match lifecycle handling remain future work.

## Online multiplayer roadmap

The online target is **5v5 global Quick Match plus Create Room / Join Room**. Private rooms can optionally require a password, alongside the Lobby join code. See Docs/ONLINE_MULTIPLAYER_PLAN.md for the flow, security requirements, architecture, and implementation phases.

**Online multiplayer is not implemented yet.** The Multiplayer Services package dependency is only the first setup step. Lobby, authentication, password-protected room creation/joining, Matchmaker, Relay, Netcode, authoritative dedicated servers, online UI, and Android network testing still need implementation. A Relay connection alone is not an authoritative anti-cheat server.