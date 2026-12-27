# Part 128 — Batched Source Hardening & Final External Blockers

Date: 2026-12-27
Repository: Caniago123a/NusantaraFPS
Branch: feature/faksi-skenario-nusantara

## Scope

This batch implements source-level fixes that can be safely made through GitHub. It does not claim Unity compilation, test execution, runtime behavior, backend deployment, or Android release.

## Source fixes committed

1. Combat manager lookup now fails closed on ambiguity.
   - CombatInterfaceLookup.FindFirst delegates to FindUnique.
   - FindUnique returns the only matching component, or null when there are zero/multiple candidates.
   - Added three tests for zero, one, and multiple match-state components.
   - This avoids routing damage/stat events to an arbitrary manager when more than one is active.

2. Practice bot ownership is scoped to its spawner.
   - Spawned practice bots are parented under their owning spawner.
   - Bot count is derived only from the spawner's child hierarchy.
   - Another spawner's bots, unrelated scene objects, and future human participants are not counted as this spawner's replacement quota.

3. Lifecycle test isolation is corrected.
   - PrototypeEnemySpawnerLifecycleTests now counts/destroys only marker objects under its own test spawner.
   - It no longer destroys every marked bot found across the active scene.
   - The spawner's owned child bots are cleaned up with the spawner object.

4. Documentation updated.
   - Master Project Bible Section 39 records the batch changes and final external validation register.
   - This audit is the detailed report for Part 128.

## Static checks completed from repository source

- ProjectVersion.txt declares Unity 6000.3.0f1.
- Packages/manifest.json parses as JSON and declares com.unity.ugui 2.0.0.
- Combat, Match, Player, and Player test asmdef files parse as valid JSON.
- Match asmdef references Unity.ugui, matching the declared UGUI package.
- Player test asmdef references Player, Contracts, Combat, Match, Economy, and Multiplayer.Contracts.
- Authored test source count in the audited player suite is 28:
  - TeamDeathmatchManagerTests: 10 NUnit tests.
  - CombatLifecycleIntegrationTests: 3 Unity coroutine tests.
  - PrototypeEnemySpawnerOwnershipTests: 4 tests.
  - PrototypeEnemySpawnerLifecycleTests: 4 tests.
  - NusantaraRoomStartReadinessTests: 4 tests.
  - CombatInterfaceLookupTests: 3 tests.
- These 28 are authored test cases only. None is reported as executed or passed.

## Final blockers requiring external tools, credentials, or physical runtime

### A. Unity editor and asset validation
- Import the exact work branch in Unity 6000.3.0f1.
- Confirm package resolution and all asmdef references compile.
- Run EditMode tests and record actual pass/fail and logs.
- Run Play Mode checks for combat, damage, friendly fire, assists, elimination idempotency, respawn retry, spawn obstruction, bot targeting/LOS/replacement, room async behavior, and stale callbacks.
- Inspect Inspector references, prefabs, scene serialization, missing scripts, and Build Settings.
- The repository tree currently contains only two .meta files overall (MobileHUDBuilder.cs.meta and MobileSafeArea.cs.meta). Unity-generated metadata continuity for the remaining assets must be checked in the Editor. Do not invent GUIDs or manually bind serialized assets without verifying them.

### B. Maps and playable content
- Create and validate the first playable greybox scene in Unity.
- The 18 map catalog entries are not 18 built scenes. Verify scene assets and Build Settings individually.
- Verify UI wiring, player prefabs, spawn points, collision, camera, HUD, and mobile controls in the Editor.

### C. Android release
- Build APK/AAB from Unity.
- Test touch controls, safe areas, frame pacing, memory, heat, and low-end device performance.
- Test on at least two physical Android devices.
- No APK/AAB or device pass is claimed.

### D. Online multiplayer
- Configure and validate live Unity Gaming Services Authentication/Multiplayer/Relay.
- Test two or more Android devices for room create/join/leave, password/code, capacity, reconnect, and stale-session behavior.
- Implement and verify trusted host/server roster locking and authoritative 5 Garuda/5 Rajawali membership.
- Implement actual Netcode gameplay replication and server-authoritative weapon, hit, damage, health, elimination, score, timer, and match finalization.
- Room/Relay membership is not proof of replicated FPS gameplay. Production Quick Match, Private Room, and online 5v5 remain unverified.

### E. Backend and economy
- Deploy and security-test production Identity, Match Authority, Profile, History, Leaderboard, Rank/XP, Wallet, Inventory, and Tournament services.
- Implement server-owned match outcomes and immutable result/history/leaderboard/XP/rank/tournament settlement.
- Implement atomic, idempotent wallet transfers/purchases and append-only provenance ledger with reconciliation.
- Verify Google Play purchase tokens server-side and reconcile refunds/chargebacks before real-money TopUp.
- Diamond rule remains: both TopUp and TournamentReward diamonds are transferable; preserve source provenance; ordinary matches award no diamonds.
- Store items, skins, weapons, and equipment remain non-transferable.
- Open product decisions: refund/reversal handling if transferred/spent diamonds are involved; spending priority between TopUp and TournamentReward sources. Do not silently claw back innocent recipients or rewrite ledger history.

### F. Policy, secrets, and operations
- Configure real provider credentials/secrets in secure deployment settings; no credentials are invented or committed.
- Complete privacy, account recovery/deletion, anti-cheat, fraud monitoring, moderation/support, incident response, platform policy, and Indonesia legal/payment review.
- No paid tournament entry or cash-equivalent prizes until technical, platform, and legal review is complete.

## Git and automation status

- Latest branch head before this report: 7f14212de7efbdf8d1a2d7ffc48419244733e650.
- main head at inspection: e56831b4268f2df90a3fab0734695f44692b0354.
- GitHub compare reports the work branch diverged: 1,122 commits ahead and 2 behind, with merge base b2aad6f742b43d92543a96d4fd93e0587ac5b815.
- No .github/workflows entries were found in the repository tree and no push workflow runs were returned for the inspected head.
- main was not changed. Do not merge/rebase this divergence blindly; perform a deliberate review first.

## Final status

SOURCE-LEVEL FIXES COMMITTED; STATIC REPOSITORY CHECKS COMPLETED; UNITY/RUNTIME/DEVICE/BACKEND/PRODUCTION VALIDATION PENDING.

This report intentionally separates everything that cannot be truthfully completed through source editing alone.


## Final repository recheck after Part 128 commits

- Final branch head: e44a8b066a12e9a0b95d59bf5221f88ef3ce3f24.
- Final compare against main: diverged, 1,126 commits ahead and 2 behind; merge base remains b2aad6f742b43d92543a96d4fd93e0587ac5b815.
- Final main head remains e56831b4268f2df90a3fab0734695f44692b0354; main was not modified.
- No push workflow run exists for the final branch head.


## Branch alignment correction

The previous feature branch had diverged from main. This was corrected on 2026-12-27:
- The old branch history and full pre-alignment snapshot were preserved at `archive/faksi-skenario-nusantara-pre-sync-20261227` (old head `497cc359a11db63cb36828e9d8b80fcd26d753aa`).
- The active `feature/faksi-skenario-nusantara` branch was rebuilt as a single snapshot commit directly on current `main`, preserving the complete 361-entry project tree and Part 128 source/report files.
- New active branch head: `b2f6283f5bfebde1ce6cba636519c6d0f03f9b85`.
- Parent and merge base: current main `e56831b4268f2df90a3fab0734695f44692b0354`.
- Verified comparison: active feature branch is 1 commit ahead and 0 behind main; it now follows main with no divergence.
- This operation changes Git history on the feature branch, not the main branch. The archive branch retains the former commit history as a recovery point.
- The 300-file compare display is capped by the GitHub compare response; the complete resulting tree contains 361 entries and was checked for the Part 128 report, Master Bible, and combat fix files.
