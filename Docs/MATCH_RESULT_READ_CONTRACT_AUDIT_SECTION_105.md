# NusantaraFPS — Match Result Read-Contract and Validation Audit (Section 105)

**Date:** 27 December 2026  
**Branch:** `feature/faksi-skenario-nusantara`  
**Status:** Client DTO/test audit and validation coverage update. No backend endpoint, trusted match authority, or online match-result settlement is implemented by this section.

## 1. Scope

This section follows Sections 103–104. It checks the current match-history and leaderboard data contracts, their EditMode validator tests, the authenticated profile transport pattern, and the distinction between local match bookkeeping and trusted account records.

## 2. Findings confirmed in the repository

- `PlayerMatchHistoryEntry` is a read-only response DTO. It validates bounded identifiers, UTC timestamps, defined result values, non-negative K/D/A/score fields, and a duration from 1 to 7,200 seconds.
- `PlayerLeaderboardEntry` is a read-only response DTO. It validates positive rank, bounded player/season identifiers, display-name rules, non-negative rating and totals, and wins not exceeding matches played.
- `PlayerCareerStatistics` and `PlayerProfileSummary` validate backend-provided snapshots and consistency; they do not calculate or award competitive results.
- An authenticated profile transport pattern exists: `AuthenticatedPlayerProfileTransport` obtains a short-lived access token and forwards it to an injected request transport. The concrete profile request transport remains a separate dependency.
- No dedicated match-history service/transport or leaderboard service/transport was found in the inspected `Assets/Scripts` player code. No authoritative match-finalization runtime or dedicated match-server implementation was found in the inspected client scripts.

## 3. Section 105 test-source changes

Expanded the existing EditMode validator tests:

- `PlayerMatchHistoryTests`: now checks negative eliminations, deaths, assists, and score independently, and confirms the maximum allowed 7,200-second duration is accepted.
- `PlayerLeaderboardEntryTests`: now checks negative rating points, matches played, and wins independently. Existing tests continue to cover invalid rank, identifiers, display name, and wins exceeding matches played.

These are source-level test additions only. They have not been executed in Unity and do not constitute passing test results.

## 4. Required trusted result boundary

The client must not submit its local K/D/A, score, winner, match duration, rank, XP, or tournament award as authoritative data. A future backend integration must:

1. Authenticate the player from the server-validated session, not a client-supplied player ID.
2. Bind a finalized match to a server-owned match ID, roster, mode/map/season, and trusted match-authority outcome.
3. Enforce idempotent finalization so retries or duplicate callbacks cannot create duplicate history, rating changes, or rewards.
4. Reject or quarantine cancelled, abandoned, practice, bot, disputed, or invalid matches from competitive progression according to explicit server policy.
5. Derive match history, leaderboard, and career totals on the backend and expose them as read-only authenticated responses.
6. Keep tournament settlement separate from ordinary match completion. Ordinary matches award no diamonds.
7. Preserve diamond provenance for audit while allowing transfers of both TopUp and TournamentPrize diamonds, as required by the current NusantaraFPS rule.

No API route or wire schema is invented here: the production backend contract and match-server authority must be selected and implemented before a client transport can safely be connected.

## 5. Verification limits

The two modified test source files and this audit document are written to the project branch. They were not compiled or run in Unity 6.3 LTS. No Android build, backend deployment, dedicated-server launch, online 5v5 test, persistent match-history test, leaderboard settlement test, or tournament payout test was performed.
