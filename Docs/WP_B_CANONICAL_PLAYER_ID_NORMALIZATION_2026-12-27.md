# WP-B Canonical Player ID Normalization — 2026-12-27

## Change
`NusantaraTeamAssignment.TryCreateBalancedTeams` now trims every player ID before checking uniqueness, sorting, and writing assignment keys.

## Why
Without canonicalization, identifiers such as `player-1` and ` player-1 ` could be treated as distinct strings by an ordinal comparer. This can lead to inconsistent mapping between a roster source and the spawned-player identity dictionary.

## Behavior
- Blank/whitespace-only IDs are rejected.
- Leading/trailing whitespace is removed from valid IDs.
- Duplicate IDs after trimming are rejected.
- Assignment dictionary keys use the normalized ID.
- Two additional test methods cover normalization and duplicate-after-trim rejection.
- Multiplayer contract test source now contains 15 NUnit test methods.

## Security boundary
This is canonical string validation only. It does not authenticate account IDs, verify their association with active Unity session members, authorize the caller, or provide server authority. The trusted match service must supply and verify the authoritative player-to-session mapping.

## Validation
Source and docs saved to the target branch and fetched for verification. Unity compilation, EditMode execution, Android build, and live online multiplayer remain NOT RUN.
