# WP-B — Pure room identity-binding contract (2026-12-27)

## Implementation
Added `Assets/Scripts/Multiplayer/Contracts/NusantaraRoomIdentityBinding.cs` in the pure Multiplayer.Contracts assembly.

The contract:
- Models a stable AccountId separately from the session-scoped ParticipantId.
- Requires a locked, fully ready ten-player roster.
- Requires exactly ten trusted session-member identity pairs, with unique account and participant IDs.
- Requires exact AccountId-to-ParticipantId pair matches between the trusted session membership input and room roster.
- Requires exactly ten account-keyed team assignments, with each team matching the locked roster.
- Requires the spawned-player AccountId collection to match the roster AccountId set exactly, without blanks or duplicates.
- Rejects missing, extra, mismatched, duplicate, or swapped identity mappings.

## Test source
Added five NUnit methods to `NusantaraMultiplayerContractTests.cs`:
1. `IdentityBinding_AcceptsExactTrustedSessionRosterAssignmentsAndSpawnedPlayers`
2. `IdentityBinding_RejectsParticipantIdThatDoesNotMatchTrustedSessionMember`
3. `IdentityBinding_RejectsMissingOrExtraAssignmentAccount`
4. `IdentityBinding_RejectsAssignmentTeamThatDiffersFromLockedRoster`
5. `IdentityBinding_RejectsSpawnedPlayerSetWithMissingOrDuplicateAccount`

The test source now contains 20 test methods in total (15 prior + 5 new).

## Security boundary
This is a pure consistency contract, not authentication. The caller must obtain `trustedSessionMembers` from a verified Unity session/backend adapter. Passing client-forged data into this method does not make it trusted. The current room service has not yet been wired to a trusted member enumeration API, and the roster applier has not yet been changed to call this contract.

## Verification status
GitHub source writes are the only verified result. Unity 6.3 import/compile, EditMode discovery/execution, runtime integration, Android build, and two-device online multiplayer tests were NOT RUN.
