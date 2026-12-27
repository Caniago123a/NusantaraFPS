# Player Profile, Career Statistics, Leaderboard, and Match History Contract

**Status:** provider-agnostic design contract; aligned to the existing player read models. This document does not claim a production backend or working UI.

## 1. Purpose and source of truth

This contract connects the existing profile, career statistics, match-history, leaderboard, tournament, season, and achievement read models without replacing them.

- The trusted backend owns account-to-player mapping and all authoritative competitive records.
- The stable internal `game_account_id` defined by `ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md` is the ownership key for profile, career records, match history, season records, and awards.
- Existing client-facing `playerId` values are public/player-facing identifiers. They are not authentication credentials and must never be accepted as proof of account ownership.
- The authenticated request context determines which account is requesting private/self data. A request body must not be able to select another account as the caller.
- Client models are read snapshots. Client-side edits, counters, match results, rank, rating, and awards are never authoritative.

## 2. Existing repository models (do not duplicate)

The following C# models already exist under `Assets/Scripts/Player/`:

- `PlayerProfile`: public profile fields and basic career counters.
- `PlayerCareerStatistics`: career totals, win rate, and tournament totals.
- `PlayerProfileSummary`: combined profile, career, current season/tournament summary, and recent achievements; validates cross-record consistency.
- `PlayerMatchHistoryEntry`: match identifiers, mode/map/season, UTC timestamp, result, eliminations, deaths, assists, score, and duration.
- `PlayerLeaderboardEntry`: server-returned rank, public player identity, season, rating points, matches, and wins.
- `PlayerTournamentProfile`, `CompetitiveSeason`, `PlayerAchievementHistoryEntry`, and `PlayerSeasonAward`: tournament and season read models.
- `PlayerProfileService`, `IPlayerProfileTransport`, and `AuthenticatedPlayerProfileTransport`: client-side profile-summary loading and access-token forwarding boundaries.

This contract extends the rules around those models; it does not require parallel replacement classes. Existing fields may need a later versioned migration if a concrete backend requires additional metadata.

## 3. Public profile and privacy boundary

Public profile data may include the approved player tag/display name, avatar identifier, account creation date (or a privacy-safe presentation), and selected public career/season summaries.

Never expose through public profile, leaderboard, or match history:
- email address, phone number, password, OTP, access/refresh token, provider subject, internal `game_account_id`, device identifier, IP address, or support/recovery evidence;
- private moderation or security notes;
- wallet ledger details or payment transaction identifiers.

The backend must enforce display-name uniqueness, normalization, moderation, reserved-name policy, and rate limits. The existing client validator is only immediate UI feedback. Profile visibility and friend-only/private visibility policy remain a product decision and must be defined before public profile endpoints are released.

## 4. Career statistics

Career totals are accumulated only from finalized, verified match/tournament records accepted by the trusted backend. The client must never submit replacement totals.

Existing career fields include matches played, wins, losses, draws, eliminations, deaths, assists, tournaments played, tournament titles, runner-up finishes, third-place finishes, MVP awards, and best tournament placement.

Rules:
- A finalized match contributes at most once to each participant's career totals.
- Win/loss/draw counts must not exceed matches played. Abandoned matches are represented in match history; their effect on competitive totals must follow a separately versioned game policy. Do not silently count abandoned matches as wins or losses.
- Career and season statistics are separate aggregates. A season reset must never erase career history.
- Tournament placements and MVP awards come only from a finalized tournament result/award workflow.
- Rebuilds or corrections must be auditable and idempotent; preserve the original result and correction record rather than silently rewriting history.
- The existing profile summary currently checks consistency for shared fields (matches, wins, losses, eliminations, deaths). If a backend adds assists or other mirrored fields to the summary, update the DTO and validation together.

No rating formula, MMR algorithm, or competitive eligibility threshold is approved by this contract.

## 5. Match history

Each history entry is a read-only view of a finalized match participant record. The existing `PlayerMatchHistoryEntry` fields are the baseline: matchId, modeId, mapId, seasonId, playedAtUtc, result, eliminations, deaths, assists, score, and durationSeconds.

Backend requirements:
- Generate an immutable match identifier and store a unique participant result per (match, internal account).
- Accept final results only from the trusted match authority/result pipeline, never directly from a player client.
- Validate match membership, roster snapshot, team assignment, match lifecycle, and result provenance before finalizing.
- Use UTC timestamps and stable catalog IDs for mode/map/season.
- Make result finalization idempotent. Repeated delivery of the same result must not duplicate stats, rewards, or history.
- Corrections, disputes, disconnect/forfeit outcomes, and anti-cheat reversals require explicit audited workflows and policy. Their exact competitive treatment remains undecided.
- Paginate history using an opaque stable cursor; sort newest-first by finalized/played timestamp with a deterministic match ID tie-breaker. Do not rely on client offset pagination for mutable records.

Match history may show the player's own per-match statistics and approved public match metadata. It must not reveal other players' private account data.

## 6. Leaderboards

A leaderboard request must specify a defined board and scope, for example a named season/rating board or a career metric board. Do not combine unrelated metrics into one unexplained universal rank.

- Rank, rating points, eligibility, and tie resolution are calculated by the trusted backend.
- The board definition must publish its metric, scope, season/period, eligibility rules, update cadence, and deterministic tie-break sequence before launch.
- The existing `PlayerLeaderboardEntry` is a row model, not a ranking algorithm.
- Season boards must reference a valid season ID. Completed season results and awards remain historical snapshots.
- Use bounded page sizes and opaque cursors or versioned snapshots so page navigation does not silently mix ranking versions.
- Filter suspicious, sanctioned, or ineligible accounts according to a documented moderation/competitive policy; do not disclose private enforcement details.
- Do not invent a rating formula or promise live/global ranking until the server implementation and load behavior are verified.

The precise leaderboard metrics, tie-break order, refresh frequency, and friends-only board are not yet approved.

## 7. Seasons, tournaments, and awards

Season metadata, tournament profiles, achievement history, and season awards remain separate read models associated with the same internal account. A season closing process must freeze its final leaderboard and awards, retain historic results, and prevent later seasons from mutating prior snapshots.

Tournament entry fees, prize diamonds, wallet credits, and tournament results must be separate operations. A leaderboard position alone must never directly mint diamonds. Any prize credit must reference a verified, finalized tournament award and use the wallet's server-side idempotency and ledger rules.

## 8. Suggested backend read contract (not deployed endpoints)

The following are illustrative routes only; they are not active URLs:

- `GET /v1/me/profile-summary` — authenticated account's combined profile summary.
- `GET /v1/players/{publicPlayerId}/profile` — approved public profile view, subject to visibility policy.
- `GET /v1/me/matches?cursor=...` — authenticated account's paginated match history.
- `GET /v1/leaderboards/{boardId}?cursor=...` — a defined leaderboard snapshot/page.
- `GET /v1/seasons/{seasonId}/players/{publicPlayerId}` — approved season/tournament summary.

All routes require backend token verification and internal account resolution. Public player IDs are lookup keys only, never authorization proof. Responses should be versioned, bounded, validated, and avoid exposing internal IDs or provider credentials.

## 9. Acceptance tests before production

1. A player cannot read or edit another player's private profile by changing a request ID.
2. Public profile responses contain no provider subject, internal account ID, tokens, device IDs, or wallet ledger data.
3. Invalid display names, duplicate names, and moderated names are rejected by the backend.
4. A client-submitted match result or career total is ignored/rejected.
5. Duplicate finalized-result delivery updates statistics and rewards exactly once.
6. A match result cannot be attached to an account that was not in the authoritative match roster.
7. Abandoned/forfeit/disconnect cases follow the published policy and do not create contradictory totals.
8. Career totals remain unchanged by a season rollover; closed season rankings remain reproducible.
9. Leaderboard pages remain tied to a single snapshot/cursor and have deterministic tie resolution.
10. Tournament awards and diamond credits are idempotent and independently auditable.
11. Account linking/recovery resolves the same internal account and preserves profile, history, season awards, progression, and wallet ownership.
12. Privacy visibility and account deletion/retention behavior are documented and tested before public release.

## 10. Implementation status and next gates

**Verified in repository:** the client-side C# read models and profile-summary orchestration listed in section 2 exist on the working branch. The profile transport forwards a short-lived access token through an interface boundary and rejects missing authentication.

**Not verified / not implemented:** concrete identity provider adapter, production token verification, profile database, profile/match/leaderboard endpoints, authoritative match-result ingestion, pagination backend, rating calculation, moderation workflow, public profile UI, match-history UI, leaderboard UI, season finalization, deployment, Unity compilation, and Android device tests.

Next implementation should be incremental and should reuse the existing models. First select and validate the backend/authentication architecture; then implement authenticated read endpoints and tests. Do not add client-side fake leaderboard ranks or fabricate match history to make screens appear populated.


## Addendum — Match integrity Gate 0.8

See `Docs/MATCH_INTEGRITY_ANTI_CHEAT_SECURITY_GATE_0_8.md` for the trusted match lifecycle, immutable roster version, 5v5 team assignment, server-side combat validation, event ledger, idempotent finalization, anti-cheat review, dispute handling, and tournament/economy boundaries.

Career statistics, K/D/A, match history, XP, leaderboard, and tournament standings must derive only from finalized trusted match events. Local practice and bots are excluded. A match result does not directly mint diamonds; a unique finalized tournament award is required for prize credit. Both diamond provenance buckets remain transferable.

No trusted match authority, authoritative combat simulation, event ingestion/finalization service, anti-cheat runtime, or tournament settlement is implemented by this addendum.


## Addendum — Tournament profile and career record integrity Gate 0.9

Tournament profile totals, placements, tournament titles, runner-up/third-place records, and MVP history may update only from a finalized tournament record produced by the trusted tournament service. The service must reference verified finalized match results, locked tournament roster/bracket revisions, and a completed dispute process. Repeated award/finalization events are idempotent. Corrections append audited correction records and must not silently rewrite prior history.

A tournament placement or MVP record is not itself a wallet credit. Diamond prizes require a separate unique finalized award instruction and wallet settlement on the TournamentPrize bucket. Client-submitted placements, MVP choices, or prize amounts are never authoritative.


## Addendum — Profile, match statistics and leaderboard integration Gate 1.8

See `Docs/PLAYER_PROFILE_MATCH_STATS_LEADERBOARD_INTEGRATION_GATE_1_8.md`.

- Existing profile/career/summary/match-history/leaderboard DTOs and profile service/transport were fetched and inspected. They remain client read models, not backend authority.
- Only trusted finalized Match Authority participant records may update K/D/A, career/season totals and match history. Local practice/bots and client-reported results are excluded.
- Finalization and aggregate effects are idempotent through immutable event IDs, unique participant records, transactional updates and deduplicated outbox consumers.
- Career and season aggregates are separate. Abandoned/forfeit/disconnect semantics require explicit versioned policy; no rating/MMR formula is invented.
- Leaderboards require approved board definitions, metric/eligibility, algorithm version, deterministic tie-breaks and immutable page snapshots/cursors.
- Public profile and leaderboard must not expose internal account IDs, provider subject, tokens, device/IP, recovery evidence or wallet/payment data.
- Tournament profile records require finalized tournament results after dispute resolution; wallet prize settlement remains separate.
- Gate 1.8 is design only. No APIs, database, trusted event pipeline, leaderboard calculator, UI or tests are implemented.


## Addendum — Notification and inbox privacy Gate 2.0

Player inbox is a private, account-scoped read model. Notification IDs and public player IDs are not authorization credentials. Inbox reads, read receipts, dismissal and device-token operations require a verified session resolved to the internal account. Push payloads contain only minimal opaque routing metadata; sensitive profile, wallet, purchase, recovery or private match data must be fetched from its owning authorized domain. Notifications do not modify profile, match statistics, rank, wallet, inventory or mission progress. See `Docs/PLAYER_NOTIFICATION_INBOX_REWARD_DELIVERY_GATE_2_0.md`. No inbox API, push provider or UI is implemented by this addendum.
