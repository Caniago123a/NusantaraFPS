# NusantaraFPS

A starter foundation for a mobile-first-person-shooter project targeting Android with **Unity 6.3 LTS**.

## Current foundation

- Unity project metadata and package manifest
- Git ignore rules for generated Unity files
- Basic CharacterController movement with mobile UI input hooks
- Camera look input hook
- Raycast starter weapon
- Simple damageable target health
- UI fire-button bridge

## Important status

This repository is a **starter scaffold**, not a finished or tested Unity game. It does not yet contain scenes, prefabs, models, animations, audio, touch joystick UI, enemy AI, menus, or Android build configuration. Open it in Unity 6.3 LTS, allow Unity to resolve packages, then create and wire the scene objects before building.

## Suggested first scene setup

1. Create a scene named Main.
2. Add a Player object with CharacterController and PlayerMobileController.
3. Add a camera as a child of Player and assign it to cameraPivot.
4. Add a target object with a Collider and TargetHealth.
5. Add PlayerWeapon to the Player and assign the camera.
6. Add a Canvas with movement/look controls and a fire Button. Connect the UI events to the public methods on the player and weapon components.

## Android preparation

In Unity Hub, install Unity 6.3 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK. In Unity, switch the build platform to Android and configure the package identifier and orientation before testing on a device.
