# WP-B Multiplayer Contracts Extraction & EditMode Test Source — 2026-12-27

## Changes
- Pure multiplayer source moved under `Assets/Scripts/Multiplayer/Contracts/`:
  - `NusantaraRoomRosterSnapshot.cs`
  - `NusantaraRoomStartReadiness.cs`
  - `NusantaraTeamAssignment.cs`
- Added `NusantaraFPS.Multiplayer.Contracts.asmdef`, referencing `NusantaraFPS.Contracts`, with `noEngineReferences: true`.
- Left `NusantaraRoomService.cs` and `NusantaraTeamRosterApplier.cs` in the predefined runtime assembly. They depend on Unity Services and Combat's `TeamIdentity`, respectively.
- Added EditMode test assembly `Assets/Tests/EditMode/Multiplayer/NusantaraFPS.Multiplayer.Contracts.Tests.asmdef`.
- Added `NusantaraMultiplayerContractTests.cs` containing 8 NUnit tests.

## Coverage in source
1. Participant rejects blank account IDs.
2. Unlocked roster accepts partial participants without assignments.
3. Duplicate account IDs and participant IDs are rejected.
4. Locked roster requires exactly 10 participants and a 5/5 team split.
5. Locked roster requires every participant to have a team.
6. Start readiness requires all 10 participants to be Connected.
7. Team assignment is deterministic and yields five players per team.
8. Duplicate IDs and wrong player counts are rejected by assignment.

## Important validation status
- GitHub source writes completed and fetched for verification after commit.
- Unity 6.3 Editor import/compile: NOT RUN.
- EditMode test discovery: NOT RUN.
- NUnit execution: NOT RUN.
- Android build/device verification: NOT RUN.
- The new tests are not evidence of a passing build or passing runtime behavior.

## Next work
- Inspect dependency and serialization impact of the GameTeam source move in Unity 6.3.
- Add test coverage for snapshot immutability, null/over-capacity roster, negative version, unlocked readiness, and TeamIdentity applier only after its runtime assembly boundary is safe.
- Review the room service password policy and room lifecycle tests without exposing Unity Services calls to pure contract tests.
