# NusantaraFPS — Player Leaderboard, Global Ranking, Regional Ranking & Competitive Seasons Gate 4.4

**Status: ranking product, data-integrity and read-model contract only. No rating formula, season calendar, leaderboard service, regional placement engine, UI or production runtime is claimed.**

## 1. Purpose and authority boundaries

Gate 4.4 defines a safe design for global and regional player leaderboards and competitive season records. It builds on Gate 1.8 trusted statistics and Gate 4.3 career/season read models; it does not create a new source of match truth.

- Match Authority finalizes match outcomes and participant records.
- Statistics/Leaderboard Authority validates eligible finalized records, applies an explicitly approved versioned ranking policy, and publishes leaderboard snapshots.
- Season Authority owns season lifecycle, eligibility windows, season snapshot revisions and finalization.
- Profile Authority controls public profile visibility and display fields under Gate 3.4.
- Social Authority block/privacy rules apply to discovery and profile interactions.
- Progression Authority owns the 21-tier XP progression. Those 21 tiers are not MMR, rating, global rank or regional leaderboard placement.
- Tournament Authority owns tournament standings and placements; tournament placement is not automatically a global leaderboard score.
- Career timeline is a read-only composition and cannot set ranking points, rating or placement.

No provider or production service is selected by this contract.

## 2. Leaderboard types and separation

Potential leaderboard views:
- **Global competitive leaderboard:** one policy-defined ranking population across eligible accounts.
- **Regional competitive leaderboard:** ranking within a region only after region definition, assignment/selection, privacy and anti-manipulation policy are approved.
- **Season leaderboard:** ranking within one immutable season ID and policy/catalog revision.
- **Career summary:** lifetime verified statistics from Gate 1.8; not necessarily a ranked ordering.
- **Tournament leaderboard:** isolated tournament bracket/standings owned by Tournament Authority.

These views must not be conflated. A player's progression tier, campaign completion, achievement count, cosmetics, store purchases, diamond balance, friend count or social popularity cannot be used as competitive rating inputs unless a separately approved public product policy explicitly defines a non-competitive board. Paid purchases and cosmetic ownership must never buy competitive rank.

## 3. Eligible source records and player eligibility

Only finalized, verified participant records from Match Authority may contribute to competitive leaderboard calculations. Each record must be linked to:
- A valid authenticated account and participant identity resolved by server.
- A match created and finalized through the authoritative match lifecycle.
- A locked roster and valid faction assignment.
- A supported competitive playlist and approved season window.
- A trusted dedicated-server event stream and validated final result.
- A unique source match/result revision with idempotent ingestion.

Exclude practice, greybox, tutorial, bot-only, incomplete, voided, unverified, replayed, disputed and invalidated records from confirmed competitive ranking. If a result is under review, its treatment must follow an approved status policy; never silently count it as a confirmed win or loss.

Eligibility requirements such as minimum completed matches, account age, placement matches, inactivity, disconnects, forfeits, party queue, sanctions and new-player provisional state remain open. Do not invent minimum counts, rating floors, grace periods or qualification thresholds.

A sanctioned or restricted account may be hidden or excluded only under an approved moderation/competition policy with audit and appeal. A risk signal alone is not proof and must not silently alter the player's result.

## 4. Ranking formula and metric policy — deliberately unapproved

This gate does not select or invent:
- Elo, Glicko, TrueSkill, MMR or any other rating system.
- Win/loss points, performance score, K/D weighting, objective weighting or team contribution formula.
- Rating uncertainty, volatility, placement adjustments, streak bonuses, decay or inactivity penalties.
- Minimum matches, qualification thresholds, provisional state or leaderboard cutoffs.
- Tie-break order, rounding, display precision, rank bands or promotion/demotion rules.
- Season rewards or prize distribution.

Before implementation, product must approve one versioned ranking policy with definitions, test vectors, edge cases and migration rules. The policy must be reproducible from trusted source records, robust to party/team outcome and avoid rewarding farming, stat padding or intentional losses. If policy uses individual performance, every input and anti-abuse control must be explicit and validated by server; client scoreboards are not input authority.

A leaderboard must not be displayed as an authoritative competitive ranking until the policy and its data pipeline are approved and verified. Until then, show only approved career statistics or a clearly labeled unavailable/not yet active state.

## 5. Global and regional scope

Global board population and supported competitive modes require product approval. Global rank is computed only within the selected policy population and snapshot revision.

Regional ranking requires a canonical region model:
- Define whether region is player-selected, account-configured or based on an explicitly approved competition assignment. Do not infer or publish precise geolocation.
- Define the region list, boundaries, eligibility, change cooldown, season lock and treatment for players who change region.
- Region must not be a client-controlled per-match field or a way to enter multiple boards simultaneously.
- Avoid revealing a player's precise location; public display should expose only an approved coarse region label.
- If region cannot be validated or player has not opted into regional visibility, omit the regional board entry rather than guessing.

No region list, automatic assignment, geolocation rule, change interval or public display default is set by Gate 4.4.

## 6. Competitive season lifecycle and snapshots

A season should be modeled as a versioned lifecycle owned by Season Authority, with explicit states such as planned, scheduled, active, closing, under review, finalized and archived. Exact state transitions and timestamps require product approval.

At minimum, a season record should bind:
- Immutable season ID and season configuration revision.
- Ranking policy version and eligible playlist population.
- Approved start/end timestamps and timezone convention.
- Snapshot revision, calculation watermark and finalization state.
- Correction/dispute references and publication status.
- Any approved reward catalog reference, separate from ranking calculation.

A finalized season snapshot is immutable. Corrections create a new audited revision or superseding publication; they do not silently rewrite history. Lifetime career statistics remain separate and are not reset by season rollover. Gate 4.2 progression tier and XP are not automatically reset with a competitive season.

Season dates, duration, timezone, overlap policy, placement period, rating carryover/reset, inactivity decay, finalization delay, dispute window and retention are open decisions. No dates or duration are invented.

## 7. Leaderboard read model and proposed API

A future public read model may return:
- Board type (global/regional/season) and scope identifier.
- Season ID when applicable.
- Ranking policy version and snapshot revision.
- Opaque stable player reference/public player ID only when visibility permits.
- Display name/avatar fields from Profile Authority's public allowlist.
- Published rank/score/rating only if those concepts and values are approved.
- Coarse region label only for regional board and only when public policy allows.
- Snapshot timestamp, freshness state and opaque cursor.

Proposed, not deployed:
- `GET /v1/leaderboards/global?season_id=...`
- `GET /v1/leaderboards/regions/{region_id}?season_id=...`
- `GET /v1/leaderboards/me?board=...&season_id=...`
- `GET /v1/seasons`
- `GET /v1/seasons/{season_id}`

The API must not accept a client-provided score, rank, rating, match result, eligibility flag or arbitrary player account ID. It must return only a published server-calculated snapshot. Pagination cursors are opaque, stable, bounded and bound to board scope, snapshot revision and policy visibility. A board page must not mix entries from different revisions.

## 8. Privacy, discoverability and player controls

Leaderboard visibility is separate from general profile discoverability and must be explicitly defined by Profile Authority. Public player ID and username remain lookup/display identifiers, never credentials.

- Public board entries expose only allowlisted display fields.
- Hidden profile/statistics settings must apply to board rows, search results, direct profile links, caches and derived aggregates consistently.
- Block/privacy rules apply to social interactions and profile views; board visibility behavior under block requires a defined policy and must not reveal block status.
- Do not expose internal account IDs, precise location, private match details, roster, party, device/session, chat/voice, payment, recovery, anti-cheat evidence or moderation reports.
- If a player opts out or becomes ineligible, removal/update behavior must be consistent across cached snapshots and public API.
- Profile name/avatar changes must not alter score or rank and must follow existing moderation/cosmetic ownership rules.

Opt-out defaults, public leaderboard consent, hidden account policy, age/region restrictions, display name fallback and cache invalidation SLA remain open.

## 9. Integrity, anti-cheat and fraud controls

- Ingest only authenticated Match Authority finalized result events.
- Deduplicate by source event and match/result revision; reject conflicting replay and stale revision.
- Verify participant roster, account binding, playlist, season eligibility, result finalization and policy version.
- Detect boosting, collusion, smurfing, win trading, queue manipulation, intentional feeding, account sharing and regional manipulation as risk signals.
- Risk scores are investigation signals, not automatic proof. Do not impose irreversible sanctions or confiscate earned rank solely from one signal.
- Corrections/reversals require source evidence, authorized actor, reason, timestamp, policy revision, audit and appeal path.
- Recalculate affected boards deterministically from authoritative inputs; never accept a client-supplied replacement score.
- Leaderboard publication failure cannot mutate match result, XP, wallet, inventory, achievement or tournament settlement.

Anti-cheat thresholds, review staffing, appeal SLA and evidence retention are not defined here.

## 10. Ranking consistency, cache and operations

Board snapshots should be generated against a known source watermark and policy revision. Each page reads from the same snapshot. Recalculation, correction, season close and publication are idempotent and auditable.

The service must expose freshness/staleness clearly; it must not label an old snapshot as live. If a trusted source or calculation fails, preserve the last valid published snapshot with stale status or mark the board unavailable according to an approved policy. Do not partially publish mixed revisions.

Monitor ingestion lag, rejected/duplicate events, recalculation duration, snapshot age, pagination consistency, regional distribution anomalies, cache invalidation and public API abuse without exposing hidden anti-cheat thresholds.

## 11. Acceptance checklist — NOT RUN

- [ ] Ranking authority and season authority are separate from Match Authority and client UI.
- [ ] Only finalized trusted eligible match participant records contribute to competitive ranking.
- [ ] Practice, bot, incomplete, voided, unverified, disputed and replayed records are excluded according to approved status policy.
- [ ] A versioned ranking formula, test vectors and tie-break policy are approved before calculation.
- [ ] Progression 21-tier rank, XP, purchases, cosmetics and social popularity do not silently influence competitive ranking.
- [ ] Global, regional, season, career and tournament boards have separate scope and definitions.
- [ ] Regional assignment and public region label obey approved privacy policy; no precise location is exposed.
- [ ] Season lifecycle, immutable snapshots, correction revisions and rollover behavior are tested.
- [ ] All pages in a board use one snapshot and policy revision with stable pagination.
- [ ] Public rows enforce profile privacy, discoverability and block rules without revealing block status.
- [ ] Client cannot submit score, rating, rank, result or eligibility.
- [ ] Anti-cheat signals trigger review safeguards, not automatic irreversible sanctions.
- [ ] Recalculation is deterministic, idempotent and reconciles to trusted source records.
- [ ] Stale/unavailable state is explicit and no mixed snapshot is published.
- [ ] Security, privacy, replay, concurrency, abuse, cache and load tests pass.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests pass before release.

## 12. Open product decisions

Ranking system/formula; metrics and weights; tie-breaks; qualification rules; playlists; global population; region model and supported regions; season calendar/timezone/duration; placement/carryover/reset/decay; public visibility and opt-out; snapshot refresh and retention; correction/dispute workflow; reward policy; API limits; provider, SLO, budget and operational ownership. No numeric policy or provider is invented.

## 13. Verified status and exit criteria

- [x] Existing Gate 1.8, Gate 4.2 and Gate 4.3 authority boundaries reviewed.
- [x] Global/regional/season board separation, eligibility safeguards, privacy, anti-abuse, snapshot and API contracts documented.
- [ ] Ranking formula, tie-break and eligibility policy approved — pending.
- [ ] Season calendar, region model and visibility defaults approved — pending.
- [ ] Trusted ingestion, ranking calculator, season authority and database implemented — not done.
- [ ] Leaderboard APIs, snapshot publisher, cursor storage and cache invalidation implemented — not done.
- [ ] Android global/regional/season leaderboard UI implemented — not done.
- [ ] Security, anti-abuse, deterministic recalculation, privacy and load tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests — not run.

**Gate 4.4 is documentation and integration contract only. No live leaderboard, rating engine, regional ranking or competitive season runtime is claimed.**


## Addendum — Leaderboard versus matchmaking MMR Gate 4.5

Gate 4.4 leaderboard position adalah urutan dalam published snapshot, bukan input feedback untuk MMR. Rating Authority menghitung skill estimate dari eligible finalized match records sesuai policy tersendiri. Leaderboard hanya boleh menampilkan rating jika display policy disetujui; rank, MMR, progression 21 tier dan tournament placement tidak disamakan. Season carryover/reset harus diselaraskan melalui keputusan eksplisit Gate 4.4/4.5. Lihat `Docs/COMPETITIVE_MATCHMAKING_MMR_SKILL_RATING_FAIRNESS_GATE_4_5.md`. Tidak ada rating/leaderboard runtime.


## Addendum — Ranked division versus leaderboard placement Gate 4.6

Ranked division merupakan display band opsional dari policy Gate 4.5/4.6, sedangkan leaderboard position adalah urutan dalam snapshot Gate 4.4. Keduanya tidak saling menentukan. Ranked season finalization/carryover harus diselaraskan dengan Season Authority; reward tidak boleh diterbitkan sebelum standings final dan owning authority memvalidasi fulfillment. Lihat `Docs/RANKED_MODE_COMPETITIVE_PLAYLIST_PLACEMENT_PROMOTION_DEMOTION_GATE_4_6.md`. Tidak ada leaderboard/ranked runtime.


## Addendum — Immutable leaderboard snapshot as season reward source Gate 4.7

Season reward hanya boleh dihitung dari immutable finalized snapshot yang melewati review/dispute policy. Provisional/current leaderboard tidak eligible. Post-finalization correction menghasilkan superseding snapshot/correction event, bukan silent rewrite; Reward Orchestrator dan owner authorities harus idempotently reconcile. Lihat `Docs/RANKED_SEASON_COMPETITIVE_MILESTONE_REWARDS_DISTRIBUTION_INTEGRITY_GATE_4_7.md`. Tidak ada season settlement runtime.


## Addendum — Season final standings and historical archive Gate 4.8

Leaderboard Authority menerbitkan final immutable snapshot setelah trusted result/dispute review selesai. Provisional standings bukan arsip final; koreksi harus membuat superseding revision dengan audit trail. Lifetime career dan season records tetap terpisah. Lihat `Docs/COMPETITIVE_SEASON_CALENDAR_RESET_SOFT_RESET_RANK_DECAY_HISTORICAL_ARCHIVE_GATE_4_8.md`. Tidak ada archive runtime.


## Addendum — Ranked leaderboard and Tournament Series separation Gate 5.7

Ranked global/regional/season leaderboards remain based on their approved ranked policy. Tournament Series standings are a separate domain based on finalized Tournament Authority placements and a separate versioned scoring policy. Neither system may infer or overwrite the other's rank.
