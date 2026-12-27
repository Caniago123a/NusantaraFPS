# WP-A — Repository Source Baseline Audit (Gate 5.17)

Audit date: 2026-12-27 (repository snapshot retrieved during this work session)
Repository: `Caniago123a/NusantaraFPS`
Branch: `feature/faksi-skenario-nusantara`
Inspected Git tree commit: `b2320f273648bd0e2e1a8504f576c563ec1c72c9`
Tree response: complete (`truncated=false`).

## 1. Scope and limitations

This is a read-only GitHub source/tree inventory and targeted file review. It is not a Unity Editor import, C# compilation, EditMode/PlayMode test run, Android build, device test, security audit or runtime verification. File presence and code comments are not proof of successful execution.

## 2. Repository inventory

The inspected recursive Git tree contains 194 files:
- Assets: 79 files.
- Backend: 3 files.
- Docs: 108 files.
- Packages: 1 file.
- ProjectSettings: 1 file.
- Root README and .gitignore: 2 files.

Extension summary:
- 73 C# files.
- 109 Markdown files (108 under Docs plus README).
- 4 assembly definition files.
- 2 SQL files.
- 1 package manifest, 1 Unity project version file, 1 YAML file, 2 .meta files and 1 .gitignore.

Unity content inventory:
- Tracked `.unity` scenes: 0.
- Tracked prefabs: 0.
- Tracked materials: 0.
- Tracked Unity metadata files: 2.
- The repository contains scripts that can generate a greybox prototype scene from the Unity Editor, but the generated scene is not present in this Git tree.

Test inventory:
- 15 C# EditMode test source files.
- 2 test assembly definition files.
- Tests exist in source; none were executed during this audit.

## 3. Unity version and package baseline

`ProjectSettings/ProjectVersion.txt` declares Unity `6000.3.0f1`, consistent with the project's Unity 6.3 LTS target.

`Packages/manifest.json` pins:
- `com.unity.services.multiplayer`: `2.6.0`
- `com.unity.test-framework`: `1.4.5`
- `com.unity.textmeshpro`: `3.0.9`
- `com.unity.ugui`: `2.0.0`
- Unity Collaborate proxy and Visual Studio integration packages.
- Android JNI, Physics and UI built-in modules.

Package resolution and compatibility were not tested in Unity Editor.

## 4. Targeted source observations

### Android player prototype
`PlayerMobileController.cs` contains CharacterController movement, jump request, camera pitch and touch-look input methods. Presence does not prove scene wiring or device behavior.

### Room and multiplayer foundation
`NusantaraRoomService.cs` uses Unity Services Authentication, Unity Services Core and Unity Services Multiplayer. It signs in anonymously and creates/joins sessions with Relay. The source explicitly describes session/Relay management, not FPS gameplay synchronization or authoritative dedicated-server simulation. The local room-start check is not server proof of host authority or roster lock.

### Wallet client boundary
`DiamondWalletService.cs` delegates to `IDiamondWalletTransport`; `IDiamondWalletTransport.cs` explicitly has no concrete implementation because the backend and production URL do not exist. Therefore the client service is not a live wallet integration.

### SQL drafts
`Backend/postgres/001_wallet_schema.sql` and `002_economy_canonical_ledger_schema.sql` are present. Both are design drafts and have not been executed or deployed. Migration compatibility and reconciliation still require a reviewed migration plan.

### Maps
The map catalog and a read-only validator exist. The validator checks for `Assets/Scenes/Map_<id>.unity` and enabled Build Settings entries. No `.unity` scene exists in the inspected Git tree; map scene production and validation remain incomplete.

### Prototype scene builder
`NusantaraPrototypeSceneBuilder.cs` contains an Editor menu action to generate `Assets/Scenes/Prototype_DesaNusantara.unity` and append that generated scene to Build Settings. The generated scene and Build Settings asset are not present in the inspected tree.

## 5. Initial blockers and priorities

P0:
1. Obtain a Unity-capable environment and perform first import/compile with the declared editor and package manifest.
2. Record all compiler/package errors against this exact source revision.
3. Generate the greybox scene in Unity Editor, then verify scene references, UI, input, tags, colliders, spawn points and Build Settings.
4. Execute existing EditMode tests and capture Unity Test Runner evidence.
5. Establish an Android build configuration and build/device validation path before claiming Android readiness.

P1:
1. Review missing or minimal Unity metadata/assets and determine stable asset import workflow.
2. Add test coverage for room roster validation and other security-sensitive pure contracts where feasible.
3. Keep UGS room/session flow clearly separated from authoritative online combat and match-result authority.
4. Implement a concrete wallet transport only after the trusted backend and identity verification exist.

P2:
1. Build the planned map scenes after prototype/build pipeline is reproducible.
2. Proceed with full online 5v5, tournament and monetization only after their upstream server, identity, wallet, security and QA gates pass.

## 6. Risks and cautions

- No tracked Unity scenes, prefabs or materials means this repository is currently a code/configuration scaffold rather than a self-contained playable Unity project.
- A generated greybox scene is not yet a checked-in scene and has not been run.
- 15 test source files do not mean tests pass.
- UGS anonymous session creation and Relay do not constitute permanent account recovery or an authoritative dedicated server.
- Wallet DTOs and a client orchestration service do not constitute a deployed wallet backend.
- SQL schema drafts must not be run against production.
- The README's product pack description is a proposal and must be reconciled with the approved current store catalog before public pricing is shown. No price, diamond quantity or revenue claim is approved by this audit.

## 7. Exit status

WP-A inventory is complete for the inspected Git tree and the listed targeted files. Runtime/build verification remains BLOCKED pending access to Unity 6.3 LTS Editor and a suitable build environment. The next safe action is a controlled Unity import/compile and test run, not a broad code rewrite.

No Unity compilation, test execution, APK, Android device test, backend deployment, payment integration, online 5v5 or production feature is claimed.
