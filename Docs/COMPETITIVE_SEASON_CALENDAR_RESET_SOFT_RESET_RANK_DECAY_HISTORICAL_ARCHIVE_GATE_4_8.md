# NusantaraFPS — Competitive Season Calendar, Season Reset, Soft Reset, Rank Decay & Historical Season Archive Gate 4.8

**Status: season lifecycle and historical archive policy contract only. No season calendar, reset formula, rank decay, live season scheduler, leaderboard runtime or ranked deployment is claimed.**

## 1. Purpose and authority boundaries

Gate 4.8 defines a safe lifecycle for competitive seasons: announcement, activation, close, finalization, reward settlement, archival and next-season initialization.

- Season Authority owns season definitions, lifecycle, calendar revision and immutable season snapshots.
- Rating Authority owns MMR/rating state, provisional state and any approved recalibration.
- Leaderboard Authority owns standings, ranking snapshots and historical leaderboard reads.
- Match Authority owns trusted finalized match records and corrections.
- Ranked Playlist/Matchmaking Authority enforces the active season and playlist eligibility at queue admission and roster lock.
- Reward Orchestrator coordinates rewards under Gate 4.7; each owning domain fulfills its own reward.
- Progression Authority owns lifetime XP and the existing 21-tier progression.
- Profile/History read models expose only privacy-approved archived data.

No client clock, local storage, client-selected season ID or client-submitted rank can determine season state or reset.

## 2. Season calendar and versioned schedule

Each season definition should contain:
- immutable `season_id` and human-readable display label;
- playlist and eligible region scope, if region policy is approved;
- planned start/end timestamps in UTC;
- schedule revision and publication timestamp;
- ruleset, rating-policy, leaderboard-policy and reward-catalog revisions;
- lifecycle state and authoritative transition timestamps;
- maintenance, pause, extension and cancellation policy references.

The season calendar is published by Season Authority and served from server time. Client display may localize timestamps, but timezone conversion never changes authoritative boundaries.

No season duration, start date, reset hour, region partition or calendar is invented in this gate. UTC is the storage/coordination baseline; player-facing local display and region-specific schedules remain product decisions. Schedule changes must be versioned, announced where feasible and audited; never silently rewrite an already finalized season.

## 3. Lifecycle state machine

Proposed states:
1. **DRAFT** — internal configuration, not visible as active competition.
2. **ANNOUNCED** — published schedule and versioned policy, queue not yet active.
3. **ACTIVE** — eligible ranked playlist accepts new tickets.
4. **CLOSING** — no new ranked tickets; existing matches follow explicit close policy.
5. **REVIEW_PENDING** — source results, disputes, outages and corrections are reconciled.
6. **FINALIZED** — immutable final standings snapshot and source revision are committed.
7. **REWARD_SETTLEMENT** — Gate 4.7 reward intents and owner receipts are reconciled.
8. **ARCHIVED** — historical season is read-only except audited superseding correction metadata.
9. **CANCELLED** — season did not produce a competitive final standing; cancellation reason and player communication are audited.

Transitions are server-authorized, idempotent and audited. A failed worker retry cannot reopen a finalized season or create a second snapshot. No new season becomes ranked-active until its configuration and Rating/Leaderboard/Reward policy revisions are valid.

## 4. Season close and in-flight matches

At the close boundary:
- Matchmaking stops issuing tickets for the closing season.
- Match Authority decides whether already allocated or active matches complete under the season's locked ruleset, are invalidated, or follow an explicitly approved grace policy.
- A match carries immutable season ID and ruleset/policy revision from authoritative allocation/roster lock; it cannot migrate into another season mid-match.
- Client disconnect, server crash, reconnect, remake, outage and late result delivery follow approved Match Authority policies.
- Incomplete, voided, unverified or disputed results do not enter final standings.
- Finalization waits for required trusted result ingestion and dispute/review controls.

No grace duration, late-match cutoff, forfeit rule or outage extension is invented.

## 5. Season finalization and immutable archive

Finalization must atomically establish a durable season snapshot containing:
- season ID, schedule revision and policy/catalog revisions;
- finalization timestamp and snapshot revision;
- eligible ranked account references and final standings fields approved by Gate 4.4;
- rating/division state references as of the approved finalization point;
- source match/result revision references and exclusion/correction metadata;
- reward settlement reference and state, without embedding sensitive wallet credentials.

Snapshot contents are immutable. A later verified correction creates a new superseding snapshot/correction record with actor/source, reason category, prior revision, new revision and audit trail. It must not silently overwrite the original archive or erase prior receipts.

Archived records remain read-only for ordinary client and staff operations. Retention, legal deletion, privacy export and public visibility must follow separately approved policy; archive immutability does not override applicable privacy/legal obligations.

## 6. Rating reset, soft reset and placement

A season boundary does not automatically imply a rating reset. Rating Authority must publish a versioned policy specifying:
- whether rating carries over unchanged, recalibrates or enters a provisional/placement state;
- eligible population and treatment of inactive, new and returning accounts;
- any uncertainty/confidence handling and team/party effects;
- relationship between hidden MMR, displayed rating, division and leaderboard rank;
- how policy version is pinned to new-season matches and how corrections are replayed safely.

**Soft reset is not defined by this gate.** No formula, percentage, starting value, floor, ceiling, placement count or division mapping is invented. A reset must not rewrite historical ratings or old season standings; it creates a new season-scoped rating state linked to the prior state and policy revision.

Progression XP and the 21-tier career progression are separate and are not reset by ranked season rollover.

## 7. Rank decay and inactivity

Rank decay is **not enabled or assumed**. If considered later, a separate approved policy must define:
- which rating/division populations are affected;
- qualifying inactivity evidence from server-side activity, not client clock;
- grace periods, notices, maximum decay, floors and recovery;
- exemptions for new/provisional accounts, outages, accessibility or approved leave;
- appeal, correction and audit process;
- whether decay changes only current-season display state or rating state.

Decay must never alter finalized historical season standings, finalized match results, career XP, permanent inventory, wallet balances or earned tournament awards. Do not use decay as an automatic fraud sanction. No inactivity threshold or decay amount is invented.

## 8. Next-season initialization and continuity

Opening a new season creates new season-scoped records and policy references; it does not clone mutable state blindly. The initialization process must:
- preserve stable internal `game_account_id` and account security state;
- preserve lifetime match history, career XP and the 21-tier progression;
- preserve permanent inventory, earned cosmetics, titles, badges and trophies;
- preserve wallet balances and ledger provenance without reset or migration through season logic;
- initialize rating/division according to approved Rating Authority policy;
- create a new leaderboard snapshot namespace and season history reference;
- ensure old season rewards are settled or explicitly tracked as pending under Gate 4.7;
- reject stale tickets and results bound to a prior season where policy requires.

No player asset, diamond, XP, achievement or lifetime career record may be cleared by a season reset.

## 9. Historical season archive and player presentation

Player-facing history may show approved fields such as season label, final rank/division, approved rating snapshot, finalized match summary, eligible milestone/reward status and source revision references.

- Lifetime career and season-specific records remain distinct.
- Public profile fields obey Gate 3.4 privacy settings and Social Authority block rules.
- A hidden/private profile must not leak through archive search, pagination, cache, notifications or metadata.
- Unfinalized, provisional, voided or disputed values must be labeled accurately and not presented as final.
- Archive display does not grant ownership of an item; Gate 4.7 receipts and owner-domain entitlements remain authoritative.
- No new rating, percentile, grade or performance formula is created here.

## 10. Rewards and settlement relationship

Gate 4.7 governs season reward eligibility and fulfillment. Season Authority provides final snapshot; Reward Orchestrator prepares deterministic intents; Inventory, Achievement, Progression and Wallet fulfill only their own types.

- No reward is issued from a provisional or mutable leaderboard.
- Settlement status remains attached to the archived season.
- A correction after settlement follows source correction plus owner-domain compensating workflow; no direct wallet or inventory edits.
- Ranked diamond rewards remain blocked until Wallet explicitly approves a dedicated `RankedSeasonReward` source and ledger policy.
- Existing TopUp and tournament reward diamonds remain transferable with provenance audit; this gate does not alter transfer rules.
- Store-spending priority between existing diamond buckets remains undecided.

## 11. Proposed APIs/events — not deployed

Possible read endpoints:
- `GET /v1/seasons`
- `GET /v1/seasons/{season_id}`
- `GET /v1/seasons/{season_id}/standings`
- `GET /v1/me/seasons`
- `GET /v1/me/seasons/{season_id}/history`
- `GET /v1/players/{public_player_id}/seasons` (privacy-filtered)

Possible internal events:
- `SeasonAnnounced`
- `SeasonActivated`
- `SeasonClosingStarted`
- `SeasonReviewStarted`
- `SeasonFinalized`
- `SeasonSnapshotSuperseded`
- `SeasonArchived`
- `NextSeasonInitialized`

Client cannot activate/close/finalize seasons, set boundaries, reset rating, decay rank, write standings or select a snapshot revision. Administrative commands require authenticated role, approval, idempotency and audit. These names/routes are proposals, not deployed APIs.

## 12. Failure handling, observability and reconciliation

Track season ID, schedule revision, state transition, source snapshot, rating-policy revision, leaderboard revision, reward settlement reference and correlation ID. Redact credentials and unnecessary personal data.

Reconciliation must detect:
- ranked match/ticket bound to wrong season or policy revision;
- match result arriving after cutoff without an approved late-result path;
- season finalized while required source/dispute checks remain unresolved;
- duplicate or missing final snapshot;
- rating state initialized with wrong policy revision;
- prior season assets or lifetime progression altered by reset;
- reward settlement not reconciled with Gate 4.7 receipts;
- archived record changed without superseding correction metadata.

Recovery must use the owning authority's audited workflow. Do not repair historical results by direct database edits.

## 13. Acceptance checklist — NOT RUN

- [ ] Season calendar, timezone display, start/end, maintenance and extension policy approved.
- [ ] Lifecycle transitions are server-authorized, idempotent and audited.
- [ ] In-flight match close behavior and outage/late-result policies approved.
- [ ] Finalization waits for trusted results and required dispute/review controls.
- [ ] Immutable snapshot and superseding correction workflow implemented.
- [ ] Soft reset/carryover/placement policy versioned and approved by Rating Authority.
- [ ] Rank decay remains disabled unless separately approved and tested.
- [ ] Lifetime XP, 21 tiers, wallet, inventory, achievements and career history survive rollover.
- [ ] New season rating/leaderboard state is isolated from prior season.
- [ ] Gate 4.7 rewards settle only from final snapshot and owner receipts.
- [ ] Archive privacy, pagination, retention and correction behavior tested.
- [ ] Failure injection, idempotency, concurrency, reconciliation and security tests pass.
- [ ] Unity compile, Play Mode, Android build/device and real ranked season lifecycle tests pass before release.

## 14. Open decisions

Season length/calendar, start/end time, timezone presentation, regional calendars, announcement lead time, close grace and late-result rules, season cancellation, rating carryover/soft-reset formula, placement behavior, rank decay enablement/thresholds/exemptions, archive retention, public visibility, reward settlement window, dispute period, provider/SLO/cost and operational ownership. No values are invented.

## 15. Verified status and exit criteria

- [x] Gate 4.4–4.7 season, rating, ranked and reward boundaries reviewed.
- [x] Calendar, lifecycle, close, finalization, immutable archive, reset, decay and continuity contracts documented.
- [ ] Calendar and rating reset policies approved — pending.
- [ ] Season Authority, scheduler, snapshot/archive storage and APIs implemented — not done.
- [ ] Rating carryover/soft-reset/decay engine implemented — not done.
- [ ] Reward settlement and historical archive UI integrated — not done.
- [ ] Security, privacy, failure, concurrency and reconciliation tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and online season lifecycle validation — not run.

**Gate 4.8 is documentation and integration contract only. No live season calendar, reset, rank decay, archive service, leaderboard runtime or ranked deployment is claimed.**


## Addendum — Season close and ranked match integrity Gate 4.9

Season closing/finalization must reconcile disconnect, reconnect, server crash, invalid event stream and disputed match outcomes under Gate 4.9 before the immutable final snapshot is committed. Invalid/unfinalized matches cannot affect final standings or Gate 4.7 rewards. Lihat `Docs/RANKED_MATCH_INTEGRITY_DISCONNECT_PENALTIES_RECONNECT_AFK_FAIR_PLAY_GATE_4_9.md`. Tidak ada season integrity runtime.


## Addendum — Ranked season source and tournament qualification Gate 5.0

Tournament qualification may consume only a finalized immutable ranked-season snapshot and published policy revision. It does not convert Ranked standings into a tournament result or authorize a Tournament reward. Tournament Authority remains the only owner of bracket/finalization/award intent. See `Docs/RANKED_TOURNAMENT_QUALIFICATION_SEEDING_CHAMPIONSHIP_INTEGRATION_GATE_5_0.md`. No qualification or seeding runtime exists.


## Addendum — Ranked season calendar and Tournament Season separation Gate 5.7

Ranked season reset/archive rules do not define Tournament Season calendar, event cadence or Championship Series scoring. Tournament Season Authority owns its own server-time calendar, lifecycle and archive revisions. No Ranked MMR reset or XP progression change follows from a tournament series rollover.
