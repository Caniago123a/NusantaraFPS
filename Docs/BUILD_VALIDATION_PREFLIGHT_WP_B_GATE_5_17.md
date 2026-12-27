# WP-B — Build & Validation Preflight (Gate 5.17)

Status: source-level preflight and one configuration correction committed. Unity import, compilation, test execution, scene generation, Android build and device validation have NOT been run.

Repository: `Caniago123a/NusantaraFPS`
Branch: `feature/faksi-skenario-nusantara`

## 1. Preflight findings

### 1.1 Unity version and package manifest
- `ProjectSettings/ProjectVersion.txt` declares Unity `6000.3.0f1`.
- `Packages/manifest.json` includes Multiplayer Services `2.6.0`, Test Framework `1.4.5`, TextMeshPro `3.0.9`, UGUI `2.0.0`.
- Manifest is syntactically valid JSON by source inspection. Unity Package Manager resolution and package compatibility have not been tested.

### 1.2 Player assembly engine-reference correction
The original `Assets/Scripts/Player/NusantaraFPS.Player.asmdef` set `noEngineReferences: true`, while `Assets/Scripts/Player/PlayerMobileController.cs` imports and uses `UnityEngine` types such as `MonoBehaviour`, `CharacterController`, `Vector2`, `Vector3`, `Time` and `Quaternion`.

This is an incompatible assembly configuration: the Player assembly needs Unity Engine references. The setting was changed to `noEngineReferences: false` in commit `8511701510b5ccd1fcffbf0f2e9509d6c8fffeec` (file blob `f837a888762f2e1900cbebf7b9250c1fb9ad0c62`).

This is a source-level correction only. It is not yet proven to resolve all compiler errors; Unity must import and compile the project to confirm.

### 1.3 Test assembly setup
- Economy and Player EditMode test assembly definitions reference their corresponding production assemblies.
- Both test assembly definitions use `UNITY_INCLUDE_TESTS` and `TestAssemblies`.
- Test sources exist, but no test was run. Test discovery and runner compatibility remain unverified.

### 1.4 Scene and Build Settings
- No `ProjectSettings/EditorBuildSettings.asset` is tracked in the inspected repository snapshot.
- The prototype scene builder creates `Assets/Scenes` when needed, generates `Prototype_DesaNusantara.unity`, and appends it to Build Settings.
- The scene builder has not been run in Unity. No generated scene or Build Settings asset is claimed.
- The map validator is read-only and checks 18 catalog entries against scene files and enabled Build Settings paths. The 18 map scenes are not present in the inspected tree.

### 1.5 Mobile HUD and prototype scene
- The builder creates a player, CharacterController, camera, weapon, HUD, match manager, practice enemy spawner, spawn markers and a practice target.
- The HUD builder creates an EventSystem if absent, then builds touch controls and a local scoreboard.
- The source has not been visually inspected in a running scene. Safe area, touch hit areas, orientation, scaling, input conflicts, performance and gameplay wiring remain unverified.
- Prototype village geometry is generated at runtime by `PrototypeVillageBuilder.Start()`; repeated generation clears only its owned child objects.

## 2. Source-level correction log

| File | Change | Reason | Verification |
|---|---|---|---|
| `Assets/Scripts/Player/NusantaraFPS.Player.asmdef` | `noEngineReferences` changed from `true` to `false` | Player assembly contains scripts that use UnityEngine | Source verified; Unity compile pending |

No unrelated gameplay or economy logic was changed.

## 3. Required Unity validation sequence

1. Open the repository in Unity `6000.3.0f1` on a suitable Unity-capable environment.
2. Allow Package Manager resolution to complete; record errors and resolved package versions.
3. Wait for asset import and inspect Console compiler errors.
4. Confirm Player and Economy assemblies compile.
5. Run all EditMode tests; capture total discovered, passed, failed and skipped tests.
6. Use menu `NusantaraFPS > Build First Prototype Scene` to generate the greybox scene.
7. Open the generated scene and inspect player/camera references, HUD, EventSystem, spawn markers, collisions, ground, lighting, practice bots and target.
8. Run Play Mode and check movement, look, jump, fire, match timer, score, death/respawn and match end.
9. Use `NusantaraFPS > Validate Map Scenes`; expect the 18 map scenes to remain missing until they are actually authored.
10. Configure Android Build Profiles/Player Settings, build an APK and test on a real device only after editor validation passes.

## 4. Acceptance evidence

A successful WP-B build milestone requires:
- Exact source commit and Unity editor revision.
- Package Manager resolution log.
- Clean compilation log or documented non-blocking warnings.
- EditMode test report with test counts.
- Generated scene path and committed scene/metadata if the scene is accepted.
- Play Mode checklist and recorded results.
- Android build artifact digest and real-device test record.

Until those artifacts exist, the state remains **source-preflight corrected; Unity validation pending**.

## 5. Device and budget constraint

The owner currently works from an Android phone with very limited funds. Repository inspection and small edits can continue via GitHub mobile/browser. Unity Editor import, compilation, Play Mode and Android build cannot be honestly substituted by reading source code on a phone. Do not purchase or provision paid services without explicit approval. If no suitable Unity environment is available, keep the Unity-dependent tasks blocked and continue only with phone-feasible source review.

## 6. Explicit non-claims

This preflight does not claim that the project compiles, tests pass, scene exists, HUD works, map scenes are complete, Android build succeeds, APK exists, online 5v5 is operational or any backend/payment service is deployed.

## 7. Follow-up source inspection — assembly and test boundaries

Reviewed the Economy production assembly definition, both EditMode test assembly definitions, the Player assembly definition, and representative wallet/profile test sources on the working branch.

- `NusantaraFPS.Economy.asmdef` keeps `noEngineReferences: true`. The inspected Economy source files use .NET/System APIs and reference the Player assembly for attribute contracts; no UnityEngine dependency was found in the inspected Economy sources. This setting is therefore intentionally retained.
- `NusantaraFPS.Economy.Tests.asmdef` and `NusantaraFPS.Player.Tests.asmdef` both target Editor, require `UNITY_INCLUDE_TESTS`, reference `TestAssemblies`, and reference their respective production assembly. The inspected test sources use NUnit and do not show a UnityEngine dependency; `noEngineReferences: true` is retained.
- `NusantaraFPS.Player.asmdef` now has `noEngineReferences: false`, consistent with `PlayerMobileController.cs` using UnityEngine types.
- No further assembly-definition change is justified by this source inspection. This is a static configuration review only; Unity assembly compilation, test discovery and test execution remain pending.

| Area | Static finding | Action | Runtime evidence |
|---|---|---|---|
| Economy production assembly | Pure System/.NET-style contracts and service boundary in inspected files | Keep engine references disabled | Not compiled |
| Economy EditMode tests | Editor + TestAssemblies + Economy reference | Keep current definition | Not discovered/executed |
| Player EditMode tests | Editor + TestAssemblies + Player reference | Keep current definition | Not discovered/executed |
| Player production assembly | UnityEngine API usage | Keep engine references enabled | Not compiled |

No source code or gameplay behavior was changed in this follow-up.

## 8. Newly identified blocking issue — cyclic assembly dependency

A deeper dependency review found a source-level assembly cycle that the earlier per-assembly settings review did not catch:

- Assets/Scripts/Economy/NusantaraStoreContracts.cs imports NusantaraFPS.Player and uses NusantaraAttributeBonus plus NusantaraPlayerInventorySnapshot.
- Assets/Scripts/Player/NusantaraAttributeEquipmentLoadout.cs, NusantaraAttributeLoadoutResolver.cs, and NusantaraCosmeticLoadout.cs import NusantaraFPS.Economy and use store catalog/item contract types.
- The Economy asmdef currently has an empty references array, while Player source files directly use Economy types. Simply adding Player to Economy references would therefore create a circular assembly dependency; simply adding Economy to Player would leave Economy's Player dependency unresolved.

This is a real dependency-graph defect visible from source structure, not a Unity compiler result. No assembly reference was changed in this pass.

### Required resolution before compile

Refactor the assembly boundary so each dependency points in one direction. Candidate approaches include moving the store/loadout contract family into a single owning assembly, or introducing a small shared contracts assembly for the types genuinely shared by Player and Economy. Before editing, inventory every source/test reference to the affected types, select one ownership model, update all asmdefs and file locations together, and add/adjust EditMode tests. Do not apply a one-line reference-only patch that creates a cycle.

WP-B source preflight remains **blocked on assembly dependency refactor**, in addition to the unavailable Unity Editor validation. No compile or test result is claimed.

## 9. Source refactor applied — shared Contracts assembly

The Player/Economy dependency cycle identified in section 8 has been addressed at source/configuration level with a shared `NusantaraFPS.Contracts` assembly.

Moved without namespace changes into `Assets/Scripts/Contracts/`:
- `NusantaraProgressionCatalog.cs`
- `NusantaraWeaponEntitlement.cs`
- `NusantaraAttributeBonus.cs`
- `NusantaraPlayerInventorySnapshot.cs`

Assembly reference direction is now:

`NusantaraFPS.Player` → `NusantaraFPS.Economy` → `NusantaraFPS.Contracts`

and `NusantaraFPS.Player` → `NusantaraFPS.Contracts`.

`NusantaraFPS.Economy` no longer needs a reference to Player because the shared Player-domain data contracts it consumes now compile in Contracts while retaining their existing `NusantaraFPS.Player` namespace. The Player EditMode test assembly references Player, Economy and Contracts so test sources can resolve all public contract types.

This is a source-level refactor only. It has not been compiled by Unity; assembly graph correctness, package import, NUnit discovery, EditMode execution, scene generation, Play Mode and Android builds remain unverified. If Unity reports additional unresolved references, capture the exact compiler output before further edits.

## 10. Post-refactor dependency verification

Verified the repository tree at the latest recorded project commit and fetched the seven Economy production source files plus the four relocated Contracts files and three Player loadout source files.

Findings:
- The only Economy source file importing `NusantaraFPS.Player` is `NusantaraStoreContracts.cs`; the referenced `NusantaraAttributeBonus` and `NusantaraPlayerInventorySnapshot` types now live in `NusantaraFPS.Contracts` while retaining the `NusantaraFPS.Player` namespace. Economy's direct assembly reference to Contracts resolves that ownership boundary without an assembly reference back to Player.
- Player loadout/resolver/cosmetic source still imports `NusantaraFPS.Economy` for store catalog/item types and consumes the relocated attribute/inventory types from Contracts. Player references both Economy and Contracts.
- Inspected Economy source files do not import UnityEngine. Contracts sources use System/.NET APIs; their asmdef keeps engine references disabled.
- The two Economy EditMode tests only import Economy. The Player EditMode test assembly references Player, Economy and Contracts.
- Repository tree contains no tracked Unity scenes or prefabs, and only two unrelated `.meta` files. No existing serialized scene/prefab references to the relocated scripts were available to inspect. Unity will need to generate/import metadata in the Editor; this has not been checked.

Static source inspection supports the intended one-way assembly graph. This is not compiler evidence. Unity package resolution, assembly compilation, test discovery/execution, scene generation, Play Mode and Android build/device validation remain pending.

## 11. Unity package and test-assembly preflight

Inspected `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`, both EditMode test assembly definitions, representative test sources, and the complete Git tree at the audited snapshot.

Findings:
- Editor version is pinned to Unity `6000.3.0f1`.
- `com.unity.services.multiplayer` is pinned to `2.6.0`; Unity's official 6000.3 released-package listing identifies Multiplayer Services 2.6.0 as released for Editor 6000.3. This is a positive compatibility signal, not proof of package resolution or runtime behavior. (Unity docs: https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-services-multiplayer)
- `com.unity.test-framework` is pinned to `1.4.5`. Unity 6.3 documents Test Framework as a core package distributed with the Editor; core package versions are fixed to the Editor distribution. The exact resolved package version in this checkout cannot be confirmed because `Packages/packages-lock.json` is not tracked. Do not change the pin without checking Package Manager resolution in Unity 6000.3.0f1. (Unity docs: https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-core/com-unity-test-framework and https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-core)
- Other explicit manifest pins: Collab Proxy 2.7.1, Visual Studio Editor 2.0.23, TextMeshPro 3.0.9, uGUI 2.0.0, Android JNI/Physics/UI built-in modules 1.0.0. Their actual resolution was not run here.
- Economy and Player test asmdefs are Editor-only, constrained by `UNITY_INCLUDE_TESTS`, and opt into `TestAssemblies`. Their inspected source uses NUnit; sampled files do not import UnityEngine. This static check does not prove test discovery or execution.
- The complete tracked tree has no `Packages/packages-lock.json`, no `.github/workflows` CI workflow, no tracked Unity scenes, and no prefabs. Package resolution, automated build/test, and scene generation therefore remain unverified.
- Unity 6.3's official documentation describes running EditMode/PlayMode tests through Test Runner; actual execution still requires Unity Editor. (https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/test-framework-introduction)

No package version was changed because the exact resolved package state is unavailable and changing a core-package pin without Editor verification would be speculative. Next action remains an Editor-side package resolve and compile on Unity 6000.3.0f1, followed by EditMode test discovery and execution. No successful build or test is claimed.

## 12. Android build settings and prototype scene preflight

A focused static review was completed for `NusantaraPrototypeSceneBuilder.cs`, `NusantaraMapSceneValidator.cs`, `MobileHUDBuilder.cs`, and `PlayerMobileController.cs`.

- The Editor menu `NusantaraFPS/Build First Prototype Scene` creates one local scene at `Assets/Scenes/Prototype_DesaNusantara.unity`, creates five Garuda and five Rajawali spawn markers, local match/practice components, player/camera/weapon/HUD, and appends the scene to Build Settings without removing existing entries.
- This builder is not the 18-map catalog generator and does not create online 5v5 server gameplay. It has not been run in Unity.
- The read-only map validator checks 18 catalog entries against `Map_<id>.unity` files and enabled Build Settings entries. It has not been run; the tracked repository currently has no `.unity` scenes.
- Mobile HUD is runtime-generated using Screen Space Overlay, CanvasScaler, EventSystem, joystick/look/jump/fire controls and local scoreboard. Visual/touch/safe-area behavior remains unverified on a device.
- The only tracked `ProjectSettings` file is `ProjectVersion.txt`; `EditorBuildSettings.asset` and `ProjectSettings.asset` are absent. No custom Android manifest, Gradle template, keystore, APK or AAB is tracked. This does not prove Android support is unavailable; Editor configuration, SDK/NDK/JDK and Android module status must be checked in Unity.

Detailed checklist: `Docs/ANDROID_BUILD_SETTINGS_AND_PROTOTYPE_SCENE_PREFLIGHT_WP_B_GATE_5_17.md`.

WP-B remains blocked on actual Unity Editor access for package resolution, compile, EditMode tests, prototype scene generation, Play Mode and Android device build. No successful build or test is claimed.

## 13. Combat prototype source audit — target damage and bot scoring

Inspected `EnemyChase.cs`, `PrototypeEnemySpawner.cs`, `PlayerWeapon.cs`, `TargetHealth.cs`, `PlayerHealth.cs`, `TeamDeathmatchManager.cs`, `MatchHUD.cs`, `TeamIdentity.cs`, `TeamSpawnPoint.cs`, and mobile input scripts.

- The practice spawner creates local Rajawali capsule bots with `CharacterController`, `TeamIdentity`, `TargetHealth`, and `EnemyChase`; it is explicitly a local greybox helper, not a network player spawner.
- `EnemyChase` periodically seeks opposing objects tagged `Player`, moves/attacks locally, and uses line-of-sight raycasts. It does not implement server authority or network replication.
- `PlayerWeapon` fires a center-screen raycast, applies damage to `PlayerHealth` or `TargetHealth`, and has local fire-rate/range/damage settings. These are prototype values, not approved competitive balance values.
- Static review found a score/statistics inconsistency: `TargetHealth` previously used the score-only elimination method, so player kills against team-identified practice bots did not increment local K/D/A or contribute assist attribution. Updated `TargetHealth` to record valid opposing damage and route team-identified eliminations through `RegisterPlayerElimination`, which updates K/D/A, assists and team score. Commit: `f0bf360de637e325e04e108ea1e8f39c5bfa6f3c`.
- `PlayerHealth` retains the local player object and runs a delayed respawn; spawn selection prefers safe same-team markers. The match-end coroutine and physical spawn safety still require runtime verification.
- HUD reads local TDM state; it is not a trusted persistent or online result source.
- Mobile joystick/look handlers are pointer-driven; source inspection cannot establish multitouch behavior, device compatibility or layout usability.

No Unity compilation, EditMode/Play Mode test, bot simulation, Android test or online test was run. The code change is source-level only and must be validated in Unity before release.

## 14. Respawn, healing, HUD and combat lifecycle follow-up

Follow-up review covered `PlayerHealth.cs`, `TeamDeathmatchManager.cs`, `MatchHUD.cs`, `TeamIdentity.cs`, `TeamSpawnPoint.cs`, `EnemyChase.cs`, `PrototypeEnemySpawner.cs`, `TargetHealth.cs`, and `PlayerWeapon.cs`.

- Confirmed local same-team damage is rejected in player and target health handlers when both identities exist. Neutral practice targets remain damageable by design.
- Confirmed player death is guarded by `IsDead`, target death by `isDead`; this prevents repeated health callbacks from counting multiple eliminations through the current damage entry points. Manager stats remain local-only and are not trusted online results.
- Confirmed respawn waits for the configured delay, disables/re-enables CharacterController, prefers same-team spawn markers, checks clearance/opponent distance, and suppresses respawn after the manager marks the match finished. Physical spawn geometry and timing remain untested.
- Confirmed bot spawner replaces only `EnemyChase` objects identified as Rajawali, and stops replacement after a finished match. Bot AI stops when its manager reports the match is not running/finished.
- Confirmed HUD subscribes/unsubscribes to match-end events and displays local score, timer, K/D/A and result panel. No UI runtime/visual validation.
- Found a defensive health-range inconsistency: `Awake` and respawn clamp maximum health to at least one, but `RestoreHealth` previously used raw serialized `maxHealth`. Updated healing to reject non-positive amounts/dead players and clamp health to `[1, max(1, maxHealth)]`. Commit: `9328e37f376929ec46da6a911f0972ac1537d5f8`.
- No further source changes made to assist attribution or match-end logic because static inspection did not establish a reproducible additional defect. Test coverage/runtime behavior still needs Unity validation.

No compilation, EditMode tests, Play Mode, bot simulation, or Android device testing was performed.
