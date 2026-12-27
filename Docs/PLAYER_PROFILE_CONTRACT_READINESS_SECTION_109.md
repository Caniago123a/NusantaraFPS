# NusantaraFPS — Player Profile Contract Readiness (Section 109)

**Date:** 27 December 2026  
**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** DOMAIN CONSISTENCY TEST SOURCES AND CONTRACT READINESS RECORD ADDED. No wire DTO/parser/HTTP implementation or backend is added.

## 1. Purpose

Section 109 continues the Section 108 profile boundary audit. It strengthens regression coverage around season and tournament cross-record consistency, and records the exact prerequisites for a future wire DTO implementation. It deliberately does not invent a serializer, version marker, nullability policy, enum encoding, or field limits.

## 2. Source test additions

Updated `Assets/Tests/EditMode/Player/PlayerProfileSummaryTests.cs` in commit `398942bb55e065cd58acceb010ef11478cfdfa7f` with three cases:

1. Unknown `CompetitiveSeasonStatus` numeric value is rejected.
2. Tournament profile owned by a different public player reference is rejected.
3. Current season and tournament profile season IDs that differ are rejected.

Together with Section 108 cases, the test source now covers unknown achievement award enum, duplicate achievement record IDs, null achievement item, unknown season status, foreign tournament profile, and season/tournament mismatch.

These are regression test sources only. They have not been executed in Unity 6.3.

## 3. Contract readiness matrix

| Area | Existing evidence | Decision still required before wire implementation |
|---|---|---|
| Profile response | API example and `PlayerProfileSummary` domain model | Explicit schema version and compatibility policy |
| Identity | Protected endpoint is `/v1/me/profile-summary`; server derives owner from game session | Exact public-safe `playerId` format and whether any owner reference is necessary in nested objects |
| Profile fields | `playerId`, `displayName`, `avatarId`, statistics, `createdAtUtc` exist | Required/null behavior, avatar catalog/reference rules, timestamp bounds and canonical UTC syntax |
| Career fields | Numeric counters and player reference are validated in domain model | Wire integer bounds and whether server guarantees profile/career totals are identical |
| Season | `CompetitiveSeason` validates ID, name, UTC period and enum after materialization | Wire enum representation, unknown-value policy, nullable semantics and timestamp lexical rules |
| Tournament profile | Domain model validates owner, season, display name and counters | Required/nullable semantics and wire enum/number limits |
| Achievements | Domain validator caps list at 10 and checks owner, IDs, date and award enum | Wire list maximum, field lengths, enum representation, and behavior for unknown future award types |
| Parser | No strict profile parser or versioned DTO mapper found in inspected path | Select a Unity 6.3/Android-compatible parser and verify strict behavior, license, package version and transitive dependencies |
| Error response | Shared `code`, `message`, `correlation_id` shape in API draft | Strict parser/error size bounds and behavior for malformed or unknown error codes |
| Leaderboard page | Individual `PlayerLeaderboardEntry` validation exists | Whole-page DTO, season consistency, duplicate row rules, cursor length/opacity and maximum page size |

## 4. Non-negotiable parser behavior

Before a production DTO mapper is connected, parser tests must prove deterministic rejection (or an explicitly documented safe policy) for:
- malformed JSON, trailing garbage, duplicate object keys;
- unknown fields and unsupported schema versions;
- missing required fields and explicit null for non-null fields;
- wrong primitive types, fractional values in integer fields, overflow and invalid numeric ranges;
- unknown enum strings/numbers;
- excessive response bytes, nesting depth, array lengths and string lengths;
- malformed timestamps and non-UTC timestamps where UTC is required;
- malformed error bodies, invalid status/code combinations, and success-shaped data returned with an error HTTP status.

The mapper must construct domain objects only after wire parsing and validation succeeds. The service must never expose partial/default data as a successful profile.

## 5. Security invariants

- Protected profile reads use the Nusantara-issued game-session credential through the typed transport boundary.
- Unity/provider proof remains limited to the approved exchange boundary.
- The backend derives the canonical account principal; client-supplied IDs never prove ownership.
- Public response data must not expose internal `game_account_id`, provider subject, private contact data, session secrets, wallet balance, or moderation-only data.
- Profile, career, season, tournament, and award results remain server-owned read models.
- The client never calculates or grants rank, tournament placement, awards, or economy value.

## 6. Deliberately not implemented

No parser package is selected, no DTO schema version is guessed, no domain model is repurposed as a network DTO, no avatar policy or timestamp lexical format is invented, and no HTTP endpoint/host is deployed. The Section 101 parser/package gate remains unresolved until its exact decision record is confirmed from the repository.

## 7. Verification boundary

The test source update was committed to `feature/faksi-skenario-nusantara`. It has not been compiled or executed in Unity. No parser behavior, package resolution, OpenAPI validation, backend authorization, staging request, Android build, or device test has been performed.

**Outcome:** cross-record profile validation has stronger regression source coverage, and the remaining wire-contract decisions are recorded explicitly. This does not mean online profile functionality is implemented or verified.
