# WP-B TeamIdentity Input Guard Audit — 2026-12-27

## Files reviewed
- `Assets/Scripts/Combat/TeamIdentity.cs`
- `Assets/Scripts/Combat/FactionType.cs`
- `Assets/Scripts/Multiplayer/NusantaraTeamRosterApplier.cs`
- `Assets/Scripts/Contracts/NusantaraFPS.Contracts.asmdef`

## Findings
- `NusantaraTeamRosterApplier.TryApplyAssignments` validates its complete input set before mutating identities: exact capacity, known teams, identity mapping for each assignment, unique identity objects, and 5/5 split.
- It is a local application helper, not an authentication or network-authority mechanism.
- Previously, `TeamIdentity.SetTeam` accepted undefined enum values and `SetFaction` mapped any unrecognized enum to Rajawali.

## Change
- `SetTeam` now throws `ArgumentOutOfRangeException` for values other than Garuda or Rajawali.
- `SetFaction` now rejects undefined `FactionType` values using `Enum.IsDefined`.
- Valid historical aliases of `GameTeam` continue to resolve to their underlying Garuda/Rajawali values.

## Security limitation
These guards protect against invalid local API inputs only. They do not prevent client-side tampering. Team decisions must be made and published by a trusted authoritative match service; this remains unimplemented/unverified.

## Validation
- Source and documentation saved to the target GitHub branch.
- Unity compilation, EditMode/Play Mode tests, Android build, and online multiplayer: NOT RUN.
