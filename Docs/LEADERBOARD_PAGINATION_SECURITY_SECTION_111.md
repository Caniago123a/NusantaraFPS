# NusantaraFPS — Leaderboard Pagination Consistency and Cursor Security (Section 111)

**Date:** 27 December 2026  
**Repository:** Caniago123a/NusantaraFPS  
**Branch:** feature/faksi-skenario-nusantara  
**Target:** Unity 6.3 LTS / Android  
**Status:** BACKEND CONTRACT REQUIREMENTS DOCUMENTED. No cursor implementation, transport, backend, or live pagination is present.

## 1. Scope and audit boundary

Section 110 added a client-side page validator. That validator can inspect one received page, but it cannot establish cursor authenticity, cursor expiry, query binding, snapshot consistency, or uniqueness across separate requests. The repository still has no verified leaderboard request transport or authoritative leaderboard backend in this path.

## 2. Required backend guarantees

The API draft now requires the backend to:
- Bind a cursor to the authenticated access context, season, effective limit, sort/tie-break policy, and supported filters.
- Validate cursor integrity and reject malformed, modified, expired, replay-incompatible, or query-mismatched cursors safely.
- Re-check the Nusantara game-session credential on every protected page request; cursor is never a credential.
- Explicitly select snapshot-consistent or best-effort pagination and accurately document the behavior when leaderboard data changes between requests.
- If snapshot consistency is selected, bind traversal to a stable snapshot/version and maintain stable ordering for its lifetime.
- If best-effort consistency is selected, document possible row movement and the required restart behavior.
- Define cross-page duplicate behavior, cursor lifetime, traversal/rate limits, season-closure behavior, and expired-snapshot responses.

No specific cursor encoding, cryptographic format, snapshot storage technology, lifetime, endpoint, or error code has been invented in this section.

## 3. Client boundary

The client must preserve opaque cursors unchanged, never parse or synthesize them, never use them as authorization, and follow documented restart behavior. The existing page validator remains page-local. A future traversal coordinator may detect repeated public player references for diagnostics, but must not silently rewrite server ranks, hide authoritative rows, or fabricate continuation state.

## 4. Acceptance tests required before release

Backend integration tests must cover:
1. Cursor bound to the correct season, limit, ordering, and filters.
2. Modified and malformed cursors rejected without leaking internals.
3. Expired cursor and unavailable snapshot return documented outcomes.
4. Missing/expired/revoked game-session is rejected even with an otherwise valid cursor.
5. Concurrent rating/membership changes follow the documented consistency model.
6. Stable tie-break ordering is maintained for the lifetime promised by that model.
7. Cross-page duplicate behavior matches the published guarantee.
8. Season closure and traversal/rate limits behave as documented.

## 5. Verification boundary

Docs/PLAYER_PROFILE_API.md and this report are documentation-only changes. No C# runtime, JSON parser, cursor codec, HTTP transport, database, backend, staging environment, or live endpoint was added. Unity compilation, EditMode execution, backend integration tests, OpenAPI linting, Android build, and device verification have not been performed.

**Outcome:** pagination consistency and cursor security are now explicit backend release requirements. No live leaderboard or secure cursor implementation is claimed.
