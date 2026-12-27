# Part 127 — Deep Assembly, Roster Membership & Respawn Hardening

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Scope and status language

This part follows the deeper source audit after Part 126. It records concrete source changes and the validation still required. A committed source change is not a Unity compile or a passing test.

## Findings addressed in source

### 1. Assembly dependency boundary

The prior Player assembly contained `PlayerHealth`, while combat and match scripts were left in the predefined `Assembly-CSharp` assembly. PlayerHealth directly referenced `TeamIdentity` and `TeamDeathmatchManager`; combat scripts also referenced PlayerHealth and Match types. That graph could not be represented safely by the existing one-way asmdef references and risked compiler errors or circular dependencies.

Changes:
- Added `Assets/Scripts/Combat/NusantaraFPS.Combat.asmdef`, referencing Contracts.
- Added `Assets/Scripts/Match/NusantaraFPS.Match.asmdef`, referencing Combat, Contracts and Unity UGUI.
- Updated Player asmdef to reference Combat.
- Added `CombatInterfaces.cs` with `ICombatantHealth`, `ICombatDamageable`, `ICombatMatchState` and component lookup helpers.
- PlayerHealth implements `ICombatantHealth` and consumes `ICombatMatchState`.
- TeamDeathmatchManager implements `ICombatMatchState`.
- EnemyChase, PlayerWeapon and TargetHealth now use interfaces rather than direct references across Player/Match assembly boundaries.
- Updated reflection-based tests to use the explicit assembly names.

Expected dependency graph:
`Player -> Combat -> Contracts`; `Match -> Combat + Contracts + Unity.ugui`; `Tests -> Player + Match + Combat + Multiplayer.Contracts + Contracts + Economy`.
No reverse Combat-to-Player or Combat-to-Match dependency is intended.

This is a source-level architecture correction only. Unity package resolution, assembly compilation, type loading and test discovery remain unverified.

### 2. Room roster membership

The prior local room-start check compared counts and roster readiness but did not compare the actual roster participant IDs with the active Unity session membership.

Changes:
- Added `NusantaraRoomStartReadiness.TryValidateConnectedParticipants`.
- It rejects null/empty IDs, duplicate IDs, count mismatch and any roster participant absent from the current session ID set.
- `NusantaraRoomService.TryValidateCurrentRoomStart` now obtains the current SDK player IDs and requires an exact set match against roster `ParticipantId` values.
- Added `NusantaraRoomStartReadinessTests.cs` with four acceptance cases: exact set, same-count wrong member, duplicate ID and missing member.

Important boundary:
- This requires each `ParticipantId` to be populated from the trusted Unity session membership mapping. It must never come from display-name or arbitrary client text.
- `AccountId` remains a separate canonical Nusantara identity; a Unity player ID is not promoted to AccountId.
- The relationship between the roster's `RoomId` and a Unity session identifier is not yet formally defined. This part does not invent that mapping. A trusted Room/Identity service must define and validate it before authoritative online start.
- This local Unity check is not a server/host authorization boundary.

### 3. Stale room-session callbacks

The previous event handlers read the mutable `activeSession` field. A late callback from a prior session could therefore observe a newer active session.

Changes:
- Event delegates now capture the exact originating `ISession`.
- Event handlers verify reference identity against the active session before publishing state or clearing it.
- Detach uses the stored delegate instances and the originating session.
- `OnDestroy` detaches the service's active session callbacks so a destroyed scene component does not remain subscribed.

This closes the obvious stale-callback cross-session path in source. SDK event ordering, callback races and reconnect behavior still need runtime tests.

### 4. Respawn fallback safety

The previous respawn path validated team spawn markers but used the configured respawn point or initial position without running the same safety checks.

Changes:
- Added position-based spawn safety validation.
- Team markers, configured fallback and initial position now all use the same geometry-clearance and living-opponent-distance checks.
- If no safe position exists, the player remains dead and retries after the configured delay instead of spawning at an unchecked location.
- A finished match still prevents respawn.

This remains local prototype logic. Physics behavior, retry behavior and match-end interaction need Play Mode tests.

## Current checklist — unresolved or not yet verified

### A. Unity project and assembly validation
- [ ] Open the exact branch in Unity 6000.3.0f1.
- [ ] Allow package resolution/import to finish without errors.
- [ ] Confirm the three asmdef JSON files are accepted by Unity.
- [ ] Confirm `Unity.ugui` resolves from package `com.unity.ugui 2.0.0`.
- [ ] Confirm Player test assembly references `NusantaraFPS.Multiplayer.Contracts` for the roster readiness tests.
- [ ] Confirm no assembly cycle or missing assembly reference.
- [ ] Confirm no duplicate type/namespace or compiler error.
- [ ] Inspect Console for missing-script, missing-GUID and serialization warnings.
- [ ] Inspect metadata continuity for moved/previously untracked scripts; do not fabricate GUIDs.
- [ ] Confirm all Editor scripts still compile against the new runtime assemblies.

### B. Test discovery and execution
- [ ] Confirm `NusantaraFPS.Player.Tests` is discovered by Unity Test Runner.
- [ ] Confirm all reflection lookups resolve to the intended assemblies.
- [ ] Run the 10 TeamDeathmatchManager tests.
- [ ] Run the 3 CombatLifecycleIntegration tests.
- [ ] Run the 4 PrototypeEnemySpawnerOwnership tests.
- [ ] Run the 4 PrototypeEnemySpawnerLifecycle tests.
- [ ] Run the 4 new NusantaraRoomStartReadiness tests.
- [ ] Record actual pass/fail counts and Unity log; authored tests are not test results.
- [ ] Improve bot lifecycle test isolation so it only counts/destroys objects created by that test.
- [ ] Add targeted tests for interface lookup when a manager is absent or multiple candidates exist.

### C. Combat, spawn and bot lifecycle
- [ ] Play Mode: player damage, friendly-fire rejection and one elimination per life.
- [ ] Play Mode: assist window, multiple contributors, self/environment elimination and respawn reset.
- [ ] Play Mode: all spawn fallbacks reject blocked or opponent-near positions.
- [ ] Play Mode: retry remains dead while no safe spawn exists, then respawns when one becomes safe.
- [ ] Play Mode: match finalization cancels respawn and bot replacement.
- [ ] Play Mode: bot target refresh, line of sight, wall occlusion, bot death and replacement.
- [ ] Verify `CombatInterfaceLookup.FindFirst` resolves exactly the intended match manager in each supported scene.
- [ ] Verify PlayerWeapon interface lookup on child colliders and nested prefabs.

### D. Room and multiplayer
- [ ] Add tests around Create/Join/Leave serialization and exception cleanup.
- [ ] Test stale callbacks from session A after session B becomes active.
- [ ] Runtime-test event detach and service destruction while callbacks are pending.
- [ ] Confirm ParticipantId is exactly the trusted Unity session player ID used by the snapshot builder.
- [ ] Define the authoritative mapping for `NusantaraRoomRosterSnapshot.RoomId` versus Unity session identity.
- [ ] Add host authorization and server-side roster locking; local validation is not authority.
- [ ] Validate 5/5 team assignment on the trusted server, not just client snapshot.
- [ ] Test two Android devices joining the same room, leaving, reconnecting and handling full/password-protected rooms.
- [ ] Implement and test actual network gameplay replication, authoritative combat and match lifecycle; Relay room membership alone is not gameplay synchronization.
- [ ] Implement production Quick Match and Private Room flow; UI wiring and service operation are not yet release-ready.

### E. Backend, economy and competitive integrity
- [ ] Deploy and security-test authoritative Identity, Match Authority, Profile, History, Leaderboard, Wallet, Inventory and Tournament services.
- [ ] Keep provider proof, Unity player ID and Nusantara AccountId separate.
- [ ] Verify TopUp purchases through Google Play server-side verification and reconciliation before enabling real purchases.
- [ ] Verify all diamond sources remain transferable with source provenance retained.
- [ ] Preserve no-diamond rewards for ordinary matches.
- [ ] Implement atomic wallet transfer/purchase, idempotency, append-only ledger and reconciliation.
- [ ] Resolve refund/reversal policy and TopUp-vs-TournamentReward spending priority before launch.
- [ ] Keep store items/skins/weapons/equipment non-transferable unless the product owner explicitly changes the rule.
- [ ] Implement server-owned match result, history, rank, XP and tournament settlement; local Unity K/D/A is not authoritative.

### F. Maps, Android and release
- [ ] Generate and review the first playable greybox scene in Unity.
- [ ] Run the map validator and confirm all expected scene files and Build Settings entries.
- [ ] Do not treat the 18 map catalog entries as 18 created scenes.
- [ ] Build Android APK/AAB from Unity and inspect build logs.
- [ ] Test touch controls, safe areas, frame pacing, heat, memory and low-end device behavior.
- [ ] Test room and gameplay on at least two physical Android devices.
- [ ] Complete privacy, account recovery/deletion, anti-cheat, platform-policy and Indonesia legal/payment reviews.
- [ ] Do not activate real-money TopUp, paid tournament entry or cash-equivalent prize features before policy/legal/security review.

### G. Git and release hygiene
- [ ] Re-fetch the branch head before each subsequent change.
- [ ] Review the current divergence from `main`; do not merge/rebase blindly.
- [ ] Ensure every source file and asmdef has stable Unity metadata before relying on serialized references.
- [ ] Add CI that imports/compiles the Unity project and runs EditMode tests when a suitable licensed runner is available.
- [ ] Keep `main` untouched until a deliberate reviewed merge.

## Files changed in Part 127

- `Assets/Scripts/Combat/NusantaraFPS.Combat.asmdef`
- `Assets/Scripts/Combat/CombatInterfaces.cs`
- `Assets/Scripts/Combat/EnemyChase.cs`
- `Assets/Scripts/Combat/PlayerWeapon.cs`
- `Assets/Scripts/Combat/TargetHealth.cs`
- `Assets/Scripts/Match/NusantaraFPS.Match.asmdef`
- `Assets/Scripts/Match/TeamDeathmatchManager.cs`
- `Assets/Scripts/Player/NusantaraFPS.Player.asmdef`
- `Assets/Scripts/Player/PlayerHealth.cs`
- `Assets/Scripts/Multiplayer/NusantaraRoomService.cs`
- `Assets/Scripts/Multiplayer/Contracts/NusantaraRoomStartReadiness.cs`
- `Assets/Tests/EditMode/Player/NusantaraFPS.Player.Tests.asmdef`
- `Assets/Tests/EditMode/Player/TeamDeathmatchManagerTests.cs`
- `Assets/Tests/EditMode/Player/CombatLifecycleIntegrationTests.cs`
- `Assets/Tests/EditMode/Player/PrototypeEnemySpawnerOwnershipTests.cs`
- `Assets/Tests/EditMode/Player/PrototypeEnemySpawnerLifecycleTests.cs`
- `Assets/Tests/EditMode/Player/NusantaraRoomStartReadinessTests.cs`

## Final status

**SOURCE HARDENING COMMITTED; UNITY VALIDATION NOT RUN.**

No Unity compile, EditMode test execution, Play Mode validation, Android build, two-device multiplayer test, backend deployment or live online 5v5 test is claimed.
