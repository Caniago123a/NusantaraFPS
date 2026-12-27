# Official Team Naming

Status: agreed project naming and source-code mapping.

## Public match team names

- **GARUDA** — Blue team, five players.
- **RAJAWALI** — Red team, five players.

These names replace the old public labels "Tim Aparat" and "Tim Kelompok Lawan" in match-facing team identity. Do not display the legacy labels in player-facing UI, room rosters, scoreboard, match results, or tournament brackets.

## Compatibility

The C# enum `GameTeam` keeps the numeric values stable:

- `Garuda = 0`
- `Rajawali = 1`

Legacy enum aliases remain temporarily so older prototype scripts and serialized values can continue to resolve. New code must use `GameTeam.Garuda` and `GameTeam.Rajawali`.

## 5v5 roster rule

A full match contains ten unique player accounts: five Garuda and five Rajawali. The current `NusantaraTeamAssignment` class is only a deterministic local helper. It sorts IDs and creates a 5/5 assignment; it is not an authoritative server, does not synchronize gameplay, and must not be trusted as the final competitive assignment until server-side roster authority is implemented.

## Character/scenario data

`FactionType` is retained as a separate legacy scenario-character category for now. It is not the public name of either match team. Future character selection and scenario design must not rename the two official teams or expose the old side labels.

## Verification status

The enum, team identity default, and roster helper source files have been updated on the feature branch. Unity compilation, EditMode tests, Android build, and online 5v5 gameplay have not been run or verified.
