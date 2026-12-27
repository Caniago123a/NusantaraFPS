# NusantaraFPS — Leaderboard Page Validation (Section 110)

**Date:** 27 December 2026  
**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** CLIENT DOMAIN PAGE VALIDATOR, SOURCE TESTS, AND API DRAFT CLARIFICATION ADDED. No HTTP transport, parser, backend, or live leaderboard is implemented.

## 1. Audit finding

The inspected Player assembly contained `PlayerLeaderboardEntry` and row-level validation, but no leaderboard page/envelope model, page-level validator, leaderboard service, or leaderboard request transport. A row validator alone cannot verify cross-row season consistency, duplicate players, rank ordering, page size, or cursor envelope rules.

## 2. Implementation

Added `Assets/Scripts/Player/PlayerLeaderboardPage.cs`:
- Holds the page `seasonId`, bounded `entries`, and nullable `nextCursor`.
- Caps entries at 50, matching the API draft's recommended maximum page limit.
- Rejects missing/invalid page season identifiers and null entry collections.
- Rejects null/invalid rows and rows whose season differs from the page season.
- Rejects duplicate public player references within one page.
- Requires non-decreasing rank order while allowing equal ranks for ties.
- Allows a null cursor; rejects an empty cursor. A non-empty cursor is opaque and is never decoded or modified.

The validator does not prove cursor authenticity, cross-page uniqueness, global rank stability, or backend authorization. Those remain server/API responsibilities.

## 3. Tests

Added `Assets/Tests/EditMode/Player/PlayerLeaderboardPageTests.cs`:
1. Valid page accepted.
2. Null entry collection rejected.
3. More than 50 entries rejected.
4. Foreign-season row rejected.
5. Duplicate player reference rejected.
6. Descending rank order rejected.
7. Empty cursor rejected and null cursor accepted.
8. Equal ranks accepted for ties.

Test source commit: `fa8addacbfa5548e82c7464742454a0786f35e27`.

## 4. API draft clarification

Updated `Docs/PLAYER_PROFILE_API.md` to state:
- maximum 50 entries per page; empty page allowed;
- each row season matches the requested/page season;
- no duplicate player within a page;
- non-decreasing ranks, with equal ranks allowed for ties;
- next cursor is null or a non-empty opaque backend value and must be passed back unchanged.

The backend must still define stable tie-break ordering across pages and enforce cursor integrity, expiry, query binding, and authorization. The client must never treat a cursor as a credential.

## 5. Security invariants

- Protected reads continue to require the Nusantara-issued game-session credential.
- The backend derives account identity from the verified session.
- Public player references are not internal account IDs or provider subjects.
- Rank and rating remain server-calculated.
- Client page validation is defensive consistency checking only, not proof that rows are authentic or authoritative.
- Economy rules remain unchanged: TopUp and TournamentReward diamonds are transferable with source provenance retained; ordinary matches do not grant diamonds.

## 6. Verification boundary

The source files and API draft update were committed to `feature/faksi-skenario-nusantara` and fetched back for verification. Unity compilation, EditMode test execution, parser behavior, OpenAPI validation, backend pagination, cross-page tests, staging, Android build, and device verification have not been performed.

**Outcome:** the client now has a bounded page-level consistency validator and source test coverage. No live leaderboard feature is claimed.
