# NusantaraFPS — Player Profile, Match Statistics & Leaderboard Integration Gate 1.8

**Status: integration/security contract only. Existing client read models and authenticated transport boundary were audited; no production profile API, match-result consumer, statistics database, leaderboard calculator, or UI is implemented by this gate.**

## 1. Purpose and locked authority rules

This gate connects existing player-facing read models to trusted backend records without replacing the current DTOs.

- Stable internal `game_account_id` is the private ownership key. Public `playerId` is a lookup/display identifier only, never an authentication credential.
- Authenticated session context determines the requesting account. Request bodies cannot choose the caller account.
- Profile, career totals, match history, K/D/A, rating, leaderboard rank, season records, tournament placements and achievements are server-owned read snapshots.
- Only finalized, verified match participant records from trusted Match Authority may affect competitive career/season statistics.
- Local greybox/practice, practice bots, client-submitted results, unverified sessions and incomplete matches do not affect ranked statistics, XP, leaderboard, tournament standings or diamonds.
- Tournament profile totals and placements come from finalized Tournament service records after dispute resolution. Tournament profile records do not directly credit wallet.
- Diamond rewards remain a separate Wallet settlement flow. Both TopUp and tournament prize buckets remain transferable, preserving provenance.

## 2. Existing repository source audit

The following source files were fetched and inspected on `feature/faksi-skenario-nusantara`:
- `PlayerProfile.cs`: public player profile snapshot and basic career counters.
- `PlayerCareerStatistics.cs`: career totals, win/loss/draw, eliminations/deaths/assists and tournament totals.
- `PlayerProfileSummary.cs`: combined profile/career/season/tournament/achievement summary and consistency validation.
- `PlayerMatchHistoryEntry.cs`: match ID, mode/map/season, UTC played time, result, eliminations, deaths, assists, score and duration.
- `PlayerLeaderboardEntry.cs`: rank, public player identity, season, rating points, matches and wins; row validation only.
- `PlayerProfileService.cs`: client profile-summary orchestration and invalid-response handling.
- `AuthenticatedPlayerProfileTransport.cs`: access-token forwarding through provider/request transport abstractions.

These are client-side read models and orchestration, not a deployed server. The token provider and request transport remain abstractions; this audit does not prove a concrete provider adapter, backend token verifier, database, API, trusted event ingestion or leaderboard calculation exists.

## 3. Finalized match event ingestion and exactly-once effects

The Match Authority result pipeline is the only source for competitive match participant results. A finalized result envelope should bind:
- immutable match ID and finalization/event ID;
- ruleset, mode, map, season and match revision;
- immutable locked roster revision and participant internal account references;
- faction/team assignments and verified participant result fields;
- start/end UTC timestamps and duration;
- authoritative result status (Win/Loss/Draw/Abandoned);
- event sequence/revision, provenance and correction reference where applicable.

The backend must verify trusted service identity, match lifecycle, roster membership, unique participant row, team assignment and finalization revision. A player client cannot submit a winner, K/D/A, score, duration, rank, rating or XP.

Processing must be idempotent:
1. Authenticate trusted Match Authority service.
2. Validate envelope, finalization state, roster and participant membership.
3. Insert immutable event/inbox identity with unique constraints.
4. In a transaction update match-history participant rows, career/season aggregate projections and outbox events.
5. Record the applied event/revision so duplicate delivery returns the original processing result.
6. Commit once; failures roll back all aggregate/history effects.
7. Corrections append an audited correction/reversal/rebuild event; preserve original finalized evidence.

Exactly-once business effect is achieved through unique event identities, transactional writes and deduplicated consumers; message delivery itself may be at-least-once.

## 4. Statistics semantics and consistency

- Each eligible finalized match contributes at most once per participant.
- K/D/A in profile/career/history must reconcile to the same accepted participant result records and declared aggregation policy.
- Win/loss/draw counts cannot exceed matches played.
- Abandoned matches remain visible in history. Their competitive aggregate treatment follows an explicit versioned policy; do not silently count as a win/loss/draw.
- Disconnect/forfeit/early termination and invalidated matches require explicit versioned rules.
- Career totals are lifetime aggregates and are never erased by season rollover.
- Season totals are separate and tied to a valid season ID and immutable season revision.
- Tournament wins, podiums, MVPs and titles come from finalized Tournament service records; a diamond award settlement is independently tracked.
- Rebuilds must be deterministic from trusted source events, idempotent and auditable. Do not silently patch aggregate totals.
- Existing DTO validation checks only selected cross-record consistency. Backend invariants and expanded DTO validation must cover assists, draws, tournament totals and season fields as the schema evolves.

No K/D/A bonus scoring, rating points, win-rate rounding, abandoned-match treatment or MMR formula is invented here.

## 5. Match history read model

Each entry represents a finalized participant result or an explicitly classified abandoned record. Backend requirements:
- Unique participant record per (match ID, internal account ID).
- Match IDs and stable mode/map/season IDs are server-generated.
- UTC timestamp, deterministic ordering (timestamp then match ID), immutable page snapshot/version.
- Cursor is opaque, bounded, stable and bound to the requesting account/filter/snapshot; reject tampering and cross-account reuse.
- Page size is bounded server-side; no unbounded history response or offset paging over mutable data.
- Private account identifiers and other players' private fields are not exposed.
- Result corrections create a new audited revision and a clear presentation policy; they do not silently rewrite historical evidence.

## 6. Leaderboard definition, ranking and snapshots

Each board must be explicitly registered and versioned before launch. A board definition includes:
- board ID, metric and scope (career/season/mode/region, if supported);
- season ID and active/closed state where applicable;
- eligible match types and minimum eligibility criteria;
- metric calculation and rating algorithm version, if rating-based;
- deterministic tie-break order;
- refresh cadence and snapshot version;
- moderation/competitive eligibility and appeal policy;
- retention and season-close behavior.

The backend calculates rank, rating, eligibility and ties. The existing `PlayerLeaderboardEntry` is only a row DTO, not an algorithm.

Do not invent universal MMR, rating points, rank tiers, promotion/relegation thresholds, season duration, refresh interval, regional boards or friends-only board. Do not promise live ranking until load/performance behavior is verified. Pages must be tied to one snapshot/version so pagination cannot mix two ranking generations.

Sanctioned/ineligible accounts may be excluded or shown according to published policy without revealing private enforcement details.

## 7. Profile privacy, names and visibility

- Public profile exposes only approved public player tag/display name, avatar reference and selected career/season summaries.
- Never expose email, phone, password, OTP, tokens, provider subject, internal account ID, device ID, IP address, recovery evidence, private moderation notes, wallet ledger or payment identifiers.
- Display-name normalization, uniqueness, reserved names, moderation, profanity handling, rate limits and rename cooldown are backend policy.
- Profile visibility (public/friends/private), friend relationships, block behavior and search discoverability must be decided before public endpoints launch.
- Public player ID is not authorization. Private/self endpoints derive identity from verified session.
- Account deletion, data export and retention rules require privacy/legal review and a documented retention schedule.

## 8. Proposed read/API boundaries (not deployed)

- `GET /v1/me/profile-summary`: authenticated player's combined private/self summary.
- `GET /v1/players/{publicPlayerId}/profile`: approved public profile subject to visibility policy.
- `GET /v1/me/matches?cursor=...`: authenticated player's history page.
- `GET /v1/leaderboards/{boardId}?cursor=...`: public/eligible board snapshot page.
- `GET /v1/seasons/{seasonId}/players/{publicPlayerId}`: approved season summary.

These routes are proposals only. All require verified identity, internal account resolution, response versioning, bounded payloads, authorization and privacy filtering. No client write endpoint may submit career totals, match outcomes, rank, rating, tournament placement or rewards.

## 9. Reconciliation, operations and observability

- Periodically rebuild/compare career and season projections from immutable accepted events.
- Reconcile match participant rows with career totals, season totals and history; reconcile tournament records separately.
- Monitor duplicate/replayed events, invalid service identity, roster mismatch, stale finalization, aggregate drift, cursor abuse, leaderboard computation lag and suspicious account activity.
- Use outbox for downstream progression/achievement/leaderboard updates; consumers deduplicate by immutable event ID and revision.
- Protect internal account IDs and sensitive evidence in logs; no tokens or credentials.
- Corrections and admin interventions require actor, reason, evidence reference, timestamp and audit trail; high-impact changes use separation of duties.
- Backups, restore drills, data retention, incident response and privacy requests are launch requirements.

## 10. Acceptance tests — NOT RUN

- [ ] Client cannot read another player's private profile by changing publicPlayerId/account ID.
- [ ] Public profile/leaderboard/history never exposes internal account ID, provider subject, tokens, device/IP, recovery evidence, wallet ledger or payment IDs.
- [ ] Unauthenticated, expired, revoked and wrong-environment sessions are rejected by trusted API.
- [ ] Client-submitted match result, K/D/A, score, duration, rank, rating, XP or career total is ignored/rejected.
- [ ] Local practice and bots never affect ranked stats, XP, leaderboard, tournament standings or diamonds.
- [ ] Untrusted service, wrong match finalization, roster mismatch and nonparticipant records are rejected.
- [ ] Duplicate/concurrent finalization delivery changes each participant aggregate/history once.
- [ ] Same event ID with altered payload conflicts; replay/out-of-order events are safely handled.
- [ ] Transaction failure leaves no partial history, career, season or outbox update.
- [ ] K/D/A and win/loss/draw aggregates reconcile to accepted participant records.
- [ ] Abandoned/forfeit/disconnect outcomes follow a published policy and do not create contradictory totals.
- [ ] Season rollover never erases career history; closed season snapshots remain reproducible.
- [ ] Corrections preserve original evidence and append audited revision.
- [ ] History cursor is opaque, bounded, account-bound, stable and snapshot-consistent.
- [ ] Leaderboard uses approved board definition, algorithm version, deterministic tie-break and one snapshot per page sequence.
- [ ] Tournament totals require finalized tournament result and completed dispute flow.
- [ ] Tournament placement/MVP does not itself mint diamonds; Wallet settlement is separate and idempotent.
- [ ] Display-name uniqueness/moderation/rate limits and visibility/block policy are enforced server-side.
- [ ] Account linking/recovery preserves same internal account and all career/history/season ownership.
- [ ] Reconciliation detects projection drift and audit records all corrections.
- [ ] Load, pagination, privacy, security and outage tests pass before public launch.
- [ ] Unity compile, Play Mode, Android UI/device tests and online integration tests pass before release.

All tests require synthetic accounts and controlled non-production data. No real-money transactions are required.

## 11. Open decisions and release blockers

- Approved public profile fields, visibility and friends/block policy.
- Display-name normalization, reserved words, rename policy and moderation workflow.
- Exact K/D/A and abandoned/forfeit/disconnect competitive semantics.
- Board metrics, eligibility, rating/MMR formula, tie-break order and refresh cadence.
- Season duration, close/freeze process and retention.
- Privacy/data deletion/export/retention requirements.
- Backend provider, schema, event consumer, outbox and operational ownership.
- Load/performance targets and abuse thresholds.

No rating formula, thresholds, season calendar, rank tier or privacy default is invented by this gate.

## 12. Verified status

- [x] Existing profile, career, summary, match history, leaderboard DTOs and profile service/transport source fetched and inspected.
- [x] Existing profile contract, match integrity, session lifecycle and progression XP boundaries reviewed.
- [x] Match finalization ingestion, idempotent aggregate updates, history cursor, leaderboard snapshot, privacy and reconciliation contract documented.
- [x] Master Bible, existing profile contract and acceptance checklist updated.
- [ ] Concrete identity verifier/provider adapter and profile APIs implemented — not done.
- [ ] Match Authority result ingestion/finalization service and database implemented — not done.
- [ ] Career/season aggregation, leaderboard calculator and cursor snapshot storage implemented — not done.
- [ ] Profile visibility, name moderation, privacy and support workflows implemented — not done.
- [ ] Synthetic security/replay/concurrency/reconciliation/load tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests — not run.

**Gate 1.8 is a profile/statistics/leaderboard integration contract only. No production statistics or leaderboard service is claimed.**


## Addendum — Profile discovery and privacy boundary Gate 3.4

Profile discovery harus mengonsumsi canonical privacy dan block state Gate 2.1. Public profile hanya mengembalikan allowlisted fields; block mengalahkan discovery dan interaksi tanpa mengungkap status block atau reporter. Username/public ID bukan credential. Lihat `Docs/PLAYER_PROFILE_PUBLIC_ID_USERNAME_AVATAR_PRIVACY_GATE_3_4.md`. Tidak ada discovery/profile runtime yang dibuat.


## Addendum — Engagement statistics source boundary Gate 3.9

Mission engagement analytics must not become authoritative match statistics or leaderboard input. Only finalized trusted Match Authority results update competitive profile/statistics; daily check-in, mission claims and notification clicks do not modify K/D/A, rank, win/loss or leaderboard values. Lihat `Docs/PLAYER_RETENTION_DAILY_LOGIN_DAILY_WEEKLY_MISSIONS_ENGAGEMENT_GATE_3_9.md`. Tidak ada profile/leaderboard runtime change.


## Addendum — Achievement career and season projection boundary Gate 4.0

Achievement milestone boleh membaca accepted finalized participant records dan career/season projection, tetapi tidak boleh menulis balik atau menjadi sumber statistik kompetitif. K/D/A, win/loss/draw, rating, rank dan leaderboard tetap hanya dihitung dari Gate 1.8 trusted Match Authority records. Career achievements bertahan lintas season; season achievements terikat season ID/revision. Tournament/campaign achievements memakai final records dari domain masing-masing. Public achievement summary wajib mengikuti Gate 3.4 visibility/privacy dan Gate 2.1 block rules. Lihat `Docs/PLAYER_ACHIEVEMENT_CAREER_MILESTONES_TITLES_BADGES_TROPHIES_GATE_4_0.md`. Tidak ada profile/leaderboard runtime change.


## Addendum — Progression rank and career-history boundary Gate 4.2

Profile boleh menampilkan ringkasan tier/progression yang diizinkan Gate 3.4, memakai read model Progression Authority. Rank progression 21 tier bukan MMR, rating atau leaderboard placement. Gate 1.8 tetap satu-satunya sumber agregasi statistik kompetitif dan leaderboard dari finalized trusted Match Authority records. Career history progression tidak boleh menulis balik K/D/A, win/loss, rating, MMR atau standings. Lihat `Docs/PLAYER_LEVEL_XP_PROGRESSION_RANK_DISPLAY_CAREER_HISTORY_GATE_4_2.md`. Tidak ada profile/leaderboard runtime change.


## Addendum — Career timeline, match history and season archive Gate 4.3

Gate 4.3 menggunakan Gate 1.8 sebagai satu-satunya sumber trusted career/season competitive aggregates. Hanya finalized participant records dari Match Authority yang eligible. Career timeline merujuk source events, tidak menulis balik statistik. Lifetime career dan immutable season snapshots dipisahkan; disputed/unfinalized/voided results tidak dihitung sebagai final. Performance overview tidak boleh menambahkan MMR/rating/grade atau metrik yang belum disetujui. Public response tetap mengikuti Gate 3.4 privacy dan Gate 2.1 block rules. Lihat `Docs/PLAYER_CAREER_TIMELINE_MATCH_HISTORY_SEASON_RECORDS_PERFORMANCE_OVERVIEW_GATE_4_3.md`. Tidak ada API, database, UI atau runtime baru.


## Addendum — Global, regional and season leaderboard boundary Gate 4.4

Gate 4.4 memakai finalized trusted Match Authority participant records sebagai satu-satunya input kompetitif. Leaderboard Authority dan Season Authority hanya memproyeksikan data berdasarkan ranking policy versioned yang harus disetujui; Gate 1.8 tidak mengarang rating formula atau tie-break. Global, regional, season, career summary dan tournament standings memiliki scope terpisah. Progression 21 tier/XP bukan MMR atau leaderboard rank. Public rows mengikuti Gate 3.4 privacy dan Social Authority policy. Lihat `Docs/PLAYER_LEADERBOARD_GLOBAL_REGIONAL_COMPETITIVE_SEASONS_GATE_4_4.md`. Tidak ada leaderboard runtime/API baru.


## Addendum — Competitive MMR source and separation Gate 4.5

Gate 1.8 hanya menyediakan finalized trusted participant records sebagai sumber competitive outcome. Rating Authority mengonsumsi hasil tersebut secara idempotent dengan policy version dan result revision; Gate 1.8 tidak menetapkan MMR formula atau mengubah career aggregates. MMR, leaderboard placement, progression XP/tier dan tournament standings tetap terpisah. Lihat `Docs/COMPETITIVE_MATCHMAKING_MMR_SKILL_RATING_FAIRNESS_GATE_4_5.md`. Tidak ada rating service runtime.


## Addendum — Ranked-only finalized results and placement eligibility Gate 4.6

Gate 1.8 hanya menyediakan finalized trusted Match Authority records. Gate 4.6 menambahkan playlist eligibility context: hanya hasil dari playlist ranked yang diaktifkan policy dapat diteruskan ke Rating Authority untuk placement/MMR. Practice, bot, incomplete, voided, disputed/unverified dan client-submitted outcomes bukan hasil ranked confirmed. Career aggregates tidak diubah oleh division transition. Lihat `Docs/RANKED_MODE_COMPETITIVE_PLAYLIST_PLACEMENT_PROMOTION_DEMOTION_GATE_4_6.md`. Tidak ada ranked statistics runtime.
