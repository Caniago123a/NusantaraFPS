# NusantaraFPS — Player Profile Wire DTO Boundary Audit (Section 108)

**Date:** 27 December 2026  
**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** CONTRACT AUDIT AND SOURCE TESTS ADDED. No serializer, wire parser, HTTP transport, backend, or runtime wiring is implemented.

## 1. Scope

This section reviews the Section 107 profile API contract against the current Player domain/read models and tests. It does not select a JSON library or silently change the public API schema.

Inspected:
- `Docs/PLAYER_PROFILE_API.md`
- `Docs/PLAYER_PROFILE_BACKEND_INTEGRATION.md`
- `Assets/Scripts/Player/PlayerProfileSummary.cs`
- `PlayerProfile.cs`, `PlayerCareerStatistics.cs`, `PlayerTournamentProfile.cs`
- `PlayerAchievementHistoryEntry.cs`, `CompetitiveSeason.cs`, `PlayerLeaderboardEntry.cs`
- `PlayerProfileService.cs`
- `PlayerProfileSummaryTests.cs`, `PlayerProfileServiceTests.cs`, and existing match-history/leaderboard tests
- Sections 93, 94, 96, 101, 106 and 107 documentation.

## 2. Findings

### A. Domain/read models are not a versioned wire DTO layer

The profile API draft shows a JSON example, while the current service receives `PlayerProfileSummary` and validates its nested domain/read models. No dedicated versioned profile response DTO, explicit wire-to-domain mapper, strict parser, or golden JSON fixture was found in the inspected Player profile path.

Do not deserialize untrusted network JSON directly into domain/UI models as the production contract. Introduce versioned wire DTOs and explicit mapping only after the serializer/parser and exact wire schema have been approved.

### B. DTO validation cannot replace strict parsing

The current `TryValidate` methods validate already-materialized C# values. They cannot prove that a JSON parser rejects:
- unknown properties;
- duplicate JSON object keys;
- missing required fields versus default values;
- null supplied for non-null fields;
- wrong JSON primitive types;
- fractional values supplied for integer fields;
- integer overflow;
- excessive body size, nesting depth, or collection length.

The Section 101 parser decision remains authoritative: do not assume Unity `JsonUtility` provides strict rejection semantics and do not add an unverified JSON package.

### C. Existing model validation coverage

- `PlayerProfileSummary` checks required profile/career records, matching player references, profile/career statistic consistency, optional season/tournament consistency, a maximum of 10 achievements, achievement ownership, and duplicate achievement record IDs.
- `PlayerCareerStatistics`, `PlayerTournamentProfile`, `CompetitiveSeason`, `PlayerAchievementHistoryEntry`, `PlayerLeaderboardEntry`, and `PlayerMatchHistoryEntry` validate their documented identifiers, numeric bounds, timestamps, and enum values where applicable.
- The model validators do not authenticate the response, establish server authority, or prove that the wire parser rejected malformed/unknown input.
- `PlayerProfile.createdAtUtc` and `avatarId` are not independently validated by `PlayerProfile`; any future wire contract must explicitly decide whether these are required, nullable, and bounded before mapping. This section does not invent those rules.
- The leaderboard entry validator checks each row but does not by itself validate a whole paginated response envelope, cursor semantics, duplicate rows, or that every row belongs to the requested season. Those belong in a future approved response contract/collection validator.

## 3. Section 108 source-test change

Updated `Assets/Tests/EditMode/Player/PlayerProfileSummaryTests.cs`:
- Unknown `PlayerSeasonAwardType` numeric value is rejected through summary validation.
- Duplicate achievement record IDs are rejected.
- A null achievement item is rejected.

Commit: `14594f89219f0840bef48500074361ccf234307f`.

These are test sources only. They have not been executed in Unity.

## 4. Required wire contract decisions before implementation

1. Select and verify a strict JSON parser compatible with Unity 6.3 LTS and Android, including licensing and dependency closure.
2. Approve a versioned profile response schema and explicit required/nullable/length/range rules for every field.
3. Approve public-safe `playerId` semantics. Never expose internal `game_account_id`, provider subject, contact details, session secrets, or wallet internals.
4. Define enum wire representation and unknown-enum behavior. Unknown values must fail closed; never silently coerce to a default enum.
5. Define strict handling for unknown fields, duplicate keys, missing/null fields, wrong primitive types, integer overflow, body/depth limits, and bounded achievement counts.
6. Add versioned wire DTOs separate from domain/UI models, explicit mapping, and golden JSON fixtures only after decisions 1–5.
7. Validate the whole profile response and leaderboard page envelope, not only individual nested rows.
8. Run parser tests, Unity EditMode tests, OpenAPI validation, backend authorization tests, staging integration, and Android tests.

## 5. Security and project invariants

- Protected reads use the Nusantara-issued typed game-session credential, never a Unity/provider token fallback.
- Server derives the canonical owner from the verified session; client IDs are not proof of identity.
- Profile/career/season/award/rank data remain server-owned read models.
- Ordinary matches do not grant diamonds.
- Both TopUp and TournamentReward diamonds remain transferable with source provenance retained for audit.
- No API host, issuer, token format, response version, serializer, or backend behavior is invented by this audit.

## 6. Verification boundary

Repository files were fetched and inspected on the target branch. The test source update was committed. No Unity compilation, EditMode test execution, JSON parser behavior test, OpenAPI lint, backend/API request, staging integration, Android build, or device test was performed.

**Outcome:** the DTO/parser gap is now explicitly recorded and the existing domain-validation edge cases have additional test source coverage. Runtime DTO/parser implementation remains blocked on the approved strict-parser and wire-schema decisions.
