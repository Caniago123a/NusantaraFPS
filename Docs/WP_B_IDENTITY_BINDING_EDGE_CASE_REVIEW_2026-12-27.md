# WP-B — Identity Binding Edge-Case Review
Date: 2026-12-27

## Scope
Reviewed the pure room identity-binding contract and extended its EditMode test source:
- `Assets/Scripts/Multiplayer/Contracts/NusantaraRoomIdentityBinding.cs`
- `Assets/Scripts/Multiplayer/Contracts/NusantaraRoomRosterSnapshot.cs`
- `Assets/Scripts/Multiplayer/Contracts/NusantaraRoomStartReadiness.cs`
- `Assets/Scripts/Multiplayer/Contracts/NusantaraTeamAssignment.cs`
- `Assets/Tests/EditMode/Multiplayer/NusantaraMultiplayerContractTests.cs`

## Review observations
- Trusted session membership must contain exactly ten entries. Null members and duplicate stable AccountId or session ParticipantId values are rejected.
- AccountId and ParticipantId are compared as distinct identifiers; roster-to-session matching requires the exact pair.
- Assignment dictionary keys are canonical trimmed AccountIds. A padded key is not silently normalized and therefore cannot impersonate the canonical roster key.
- Spawned-player AccountIds are trimmed before set comparison; blanks and duplicates after trimming are rejected.
- The validator still requires an exact ten-player locked/ready 5v5 roster and exact assignment/team agreement.
- `Dictionary.TryAdd` is used by the pure validator. This is expected to be available in the Unity 6.3/.NET Standard 2.1 profile, but package/compiler compatibility has not been proven by an actual Unity import/compile.

## Test source
Added three NUnit methods:
1. Reject null trusted members and duplicate trusted AccountId or ParticipantId.
2. Reject non-canonical whitespace-padded assignment keys.
3. Accept normalized spawned AccountIds while rejecting blank IDs.

The test source now contains 23 `[Test]` methods, verified by re-fetching the committed file. This count describes source methods only; no test execution is implied.

## Security boundary and remaining work
This contract checks consistency only. It does not authenticate the membership source, prove the caller is host/server, or protect against a modified client. The current `NusantaraRoomService` still does not supply a verified AccountId-to-ParticipantId membership adapter, and the roster applier is not wired to this binding contract. Do not pass client-supplied roster values as trusted membership.

## Verification status
- GitHub source update committed and re-fetched.
- Unity 6.3 import/compile: NOT RUN.
- NUnit discovery/execution: NOT RUN.
- Runtime/session adapter integration: NOT IMPLEMENTED.
- Android build/device test and online 5v5: NOT RUN.
