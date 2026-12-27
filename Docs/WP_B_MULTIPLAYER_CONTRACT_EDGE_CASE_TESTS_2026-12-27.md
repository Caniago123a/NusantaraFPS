# WP-B Multiplayer Contract Edge-Case Test Expansion — 2026-12-27

## Change
Expanded `Assets/Tests/EditMode/Multiplayer/NusantaraMultiplayerContractTests.cs` from 8 to 13 test methods.

## Newly covered cases
- Negative roster version and blank room ID.
- Null roster input.
- Null participant entry.
- More than 10 roster participants.
- Snapshot copies source input and exposes a read-only participant collection.
- Start readiness rejects null and unlocked snapshots.
- Team assignment rejects null input and blank player IDs, leaving result assignments empty.

## Existing coverage retained
- Participant blank account ID rejection.
- Partial unlocked roster acceptance.
- Duplicate account and participant ID rejection.
- Locked roster exactly ten players and 5/5 split.
- All locked participants must have a team.
- Start readiness requires every participant Connected.
- Deterministic team assignment and 5/5 count.
- Duplicate assignment IDs and wrong player count rejection.

## Validation boundary
- Updated source saved to GitHub and verified by fetching the file.
- Unity 6.3 import/compile: NOT RUN.
- Unity Test Runner discovery: NOT RUN.
- NUnit execution: NOT RUN.
- Android build and live multiplayer: NOT RUN.

These are authored tests, not passing test results.
