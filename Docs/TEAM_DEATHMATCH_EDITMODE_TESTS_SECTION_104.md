# NusantaraFPS — Team Deathmatch EditMode Test Coverage (Section 104)

**Date:** 27 December 2026  
**Branch:** `feature/faksi-skenario-nusantara`  
**Status:** Test source added; execution and Unity compilation remain unverified.

## 1. Changes

- Updated `Assets/Scripts/Match/TeamDeathmatchManager.cs` so the legacy `RegisterElimination` entry point delegates to `RegisterPlayerElimination`. Both public entry points now share one per-life idempotency guard and one local K/D/A + score path.
- Added `Assets/Tests/EditMode/Player/TeamDeathmatchManagerTests.cs` with six EditMode cases covering duplicate elimination, respawn re-arming, legacy entry-point consistency, same-team elimination, match reset, and score-limit finish.
- Changed `Assets/Tests/EditMode/Player/NusantaraFPS.Player.Tests.asmdef` to allow Unity Engine references for the new GameObject-based EditMode tests. Runtime assemblies and production scene setup were not changed by this assembly-definition adjustment.

## 2. Test design

The test fixture resolves the existing global prototype components by assembly-qualified type name and invokes their public API. This avoids adding a runtime assembly definition or moving existing gameplay scripts solely for tests.

Coverage assertions include:
- A victim can increment deaths and the opposing attacker can increment kills only once during one life.
- Calling `RegisterPlayerRespawned` re-arms the next life, while duplicate events in that new life remain blocked.
- The legacy elimination API records the same local stats and team score as the newer API.
- Same-team elimination does not award a kill or team score.
- `BeginMatch` clears the previous score, stats, and per-life duplicate marker.
- Reaching the configured score limit marks the local prototype match finished.

## 3. Verification boundary

The source files were written to and read back from the stated GitHub branch. The six tests have **not** been executed in Unity, and compilation has **not** been verified. Reflection-based type resolution and the test assembly's Unity references must be confirmed in Unity 6.3 LTS before treating these tests as passing.

These are local prototype bookkeeping tests only. They do not validate a dedicated server, trusted combat simulation, online 5v5, anti-cheat enforcement, persistent match history, leaderboard settlement, or tournament rewards.
