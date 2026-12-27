# NusantaraFPS — Profile and Leaderboard Integration Boundary Audit (Section 112)

**Date:** 27 December 2026  
**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** DOMAIN BOUNDARY AUDIT AND API DRAFT CLARIFICATION. No integration transport or backend is implemented.

## 1. Inspected sources

- `Assets/Scripts/Player/PlayerProfile.cs`
- `Assets/Scripts/Player/PlayerProfileSummary.cs`
- `Assets/Scripts/Player/PlayerLeaderboardEntry.cs`
- `Assets/Scripts/Player/PlayerLeaderboardPage.cs`
- `Assets/Tests/EditMode/Player/PlayerProfileSummaryTests.cs`
- `Assets/Tests/EditMode/Player/PlayerLeaderboardPageTests.cs`
- `Docs/PLAYER_PROFILE_API.md`

## 2. Findings

1. `PlayerProfileSummary` validates that the profile and career public player references match and that overlapping career/profile counters agree. It separately validates season/tournament and achievement ownership relationships.
2. `PlayerLeaderboardEntry` is a season-scoped row. Its `matchesPlayed`, `wins`, and `ratingPoints` describe leaderboard/season data; they must not be silently equated with lifetime career totals.
3. `PlayerLeaderboardPage` validates one page, including its season and row consistency. It does not prove that the page and a profile response were produced from the same backend snapshot.
4. The inspected code has no leaderboard/profile integration service, transport, versioned shared wire envelope, or backend snapshot identifier. Do not fabricate one or infer synchronized freshness from matching `playerId` values.
5. Profile self-read is scoped to the authenticated session. Leaderboard rows are public-safe references. A client-supplied player reference is never proof of account ownership.

## 3. Required integration contract

- Preserve separate semantic scopes: profile/career totals, current-season profile, tournament-season profile, and leaderboard row values.
- A UI may display a leaderboard row beside public profile information only after resolving it through an explicitly approved public-safe player reference and an authorized read contract. It must not send internal account IDs or provider subjects.
- Never use the leaderboard row to overwrite profile/career counters, or use lifetime profile totals to reconstruct a season rank.
- Matching public `playerId` values establish a display-level reference only; they do not prove identical snapshot time, freshness, ownership, or authorization.
- If a future feature requires atomic consistency across profile and leaderboard, the backend must explicitly define a shared snapshot/version or a dedicated aggregate response. Until then, the UI must tolerate independently refreshed read models and avoid claiming they are atomic.
- Server remains authoritative for identity, rank, rating, career totals, season totals, and awards. Client-side validation is defensive only.
- Protected requests continue to require the Nusantara-issued game-session credential. Provider tokens are not fallback credentials.

## 4. Acceptance tests required before integration

1. Profile/career public player reference mismatch is rejected.
2. Leaderboard page/row season mismatch is rejected.
3. Career totals are not substituted for season leaderboard values.
4. Matching public references do not imply snapshot equality or account ownership.
5. No DTO or request accepts internal `game_account_id` or provider subject as a public join key.
6. Independent refresh/failure of profile and leaderboard does not mutate the other read model.
7. If an atomic aggregate is later approved, backend tests prove its snapshot/version consistency and client tests reject mismatched versions.

Existing tests cover parts of items 1 and 2; the remaining cases require a future integration design and must not be represented as executed tests.

## 5. Explicit non-decisions

No new endpoint, aggregate DTO, snapshot ID/version format, public player lookup endpoint, cache TTL, freshness guarantee, serializer, HTTP transport, or backend has been selected. These require approval and a verified backend contract first.

## 6. Verification boundary

This section is an audit and documentation update. It does not implement live profile/leaderboard integration. Unity compilation, EditMode execution, parser validation, OpenAPI linting, backend integration tests, staging, Android build, and device verification have not been performed.

**Outcome:** profile, career, season, and leaderboard data scopes are explicitly separated. No atomic consistency or live integration is claimed.
