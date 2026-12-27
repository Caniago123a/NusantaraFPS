# Android Build Settings & Prototype Scene Preflight — WP-B / Gate 5.17

## Purpose
Static repository audit of the Android build configuration, prototype scene generation path, and map-scene validation path. This document records what exists in Git; it is not a Unity build or device-test report.

## Snapshot inspected
- Branch: `feature/faksi-skenario-nusantara`
- Unity Editor target: `6000.3.0f1`
- Source files inspected:
  - `Assets/Editor/NusantaraPrototypeSceneBuilder.cs`
  - `Assets/Editor/NusantaraMapSceneValidator.cs`
  - `Assets/Scripts/UI/MobileHUDBuilder.cs`
  - `Assets/Scripts/Player/PlayerMobileController.cs`

## Findings

### 1. Prototype scene builder
- Editor-only source is guarded by `#if UNITY_EDITOR`.
- Menu command: `NusantaraFPS/Build First Prototype Scene`.
- Generates one scene at `Assets/Scenes/Prototype_DesaNusantara.unity`.
- Creates a local prototype world, team spawn markers (five Garuda and five Rajawali), match manager, practice enemy spawner, local player, camera, weapon, mobile HUD, directional light and one practice target.
- Saves the generated scene and appends it to Build Settings only if it is not already listed; existing Build Settings entries are preserved.
- The builder's success dialog explicitly says gameplay still requires testing. It must not be interpreted as proof that the scene compiled, rendered correctly, or plays correctly.
- This generator is for a first local prototype, not the complete 18-map catalog and not an online 5v5 server scene.

### 2. Map scene validator
- Editor-only source is guarded by `#if UNITY_EDITOR`.
- Menu command: `NusantaraFPS/Validate Map Scenes`.
- Read-only validator expects 18 catalog entries and checks for `Assets/Scenes/Map_<id>.unity` plus enabled Build Settings entries.
- It does not create scenes or repair Build Settings.
- No tracked `.unity` scene exists in the inspected Git tree. Therefore map validation cannot currently be reported as passed.

### 3. Mobile HUD source review
- HUD is generated at runtime by `MobileHUDBuilder`.
- Uses Screen Space Overlay Canvas, CanvasScaler, GraphicRaycaster, EventSystem, joystick, look area, jump/fire buttons and local match scoreboard when a local match manager exists.
- The source review does not establish visual safe-area correctness, touch hit-target usability, device orientation behavior, frame rate, or input behavior on a physical Android device.
- Those require Unity Play Mode and Android device checks.

### 4. Android project configuration and artifacts
- The only tracked file under `ProjectSettings/` in the inspected tree is `ProjectSettings/ProjectVersion.txt`.
- `ProjectSettings/EditorBuildSettings.asset` and `ProjectSettings/ProjectSettings.asset` are not tracked.
- No custom Android manifest, Gradle template, keystore, APK, or AAB is tracked.
- This is an absence-of-tracked-files observation, not proof that Unity cannot generate default settings or that Android build support is installed.
- Android Build Support module, SDK/NDK/JDK resolution, package identifier, minimum/target API levels, scripting backend, architecture, permissions, signing, and final Build Settings must be reviewed in Unity Editor before a build.
- Never commit signing credentials or keystore passwords to Git.

## Required Editor-side sequence
1. Open the repository with Unity `6000.3.0f1` on a computer with Android Build Support installed.
2. Resolve packages and wait for import/compilation; capture Console errors before proceeding.
3. Run EditMode tests and record actual discovered/passed/failed counts.
4. Run `NusantaraFPS/Build First Prototype Scene`; confirm the scene file is generated and opens.
5. Inspect scene hierarchy, missing scripts, lighting, camera, player controller, spawn points, EventSystem, and HUD in Editor.
6. Enter Play Mode; test movement, look, jump, fire, bot behavior, scoring, timer, respawn, and match-end UI.
7. Run `NusantaraFPS/Validate Map Scenes`; record missing scene/build-setting counts. Do not mark the 18 maps complete until actual scene assets exist and are validated.
8. Configure Android Player Settings and Build Settings; resolve SDK/NDK/JDK; create a development build.
9. Install on a physical Android device and test touch controls, safe areas, orientation, thermal/performance behavior, and stability.
10. Only after successful checks, archive logs, test results, and build artifact metadata.

## Current gate status
- Static builder/validator/HUD inspection: completed for the listed files.
- Prototype scene generation: not run.
- Map validator: not run.
- Unity compilation and EditMode tests: not run.
- Play Mode: not run.
- Android configuration/build/device test: not run.
- APK/AAB: not produced or verified.

## Decision
Do not add guessed Android settings or fabricate scenes from GitHub source edits. The next meaningful evidence must come from Unity Editor on a supported computer. Given the project's phone-only and very limited-budget constraint, keep the repository changes documentation-only until an actual Unity environment is available.