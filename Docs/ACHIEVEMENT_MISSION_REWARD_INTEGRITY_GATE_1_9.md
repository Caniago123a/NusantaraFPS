# NusantaraFPS — Achievement, Mission & Reward Integrity Integration Gate 1.9

**Status: design/security contract only. This gate defines trusted progress evaluation, achievement unlocks, mission cycles and idempotent reward claims. It does not claim a mission backend, reward service, live UI or deployment.**

## 1. Purpose and authority

Mission and achievement progress is a server-owned projection of verified game events. A player client may display definitions, progress and claim status, and may request a claim; it cannot declare completion, choose reward amounts, mint XP/diamonds/items, or unlock entitlements.

- Authenticated session resolves the internal `game_account_id`; public player IDs are never proof of ownership.
- Only trusted server services may publish eligible events: finalized Match Authority results, finalized Campaign route completion, finalized Tournament records, or other explicitly approved authoritative sources.
- Local practice, greybox scenes, bots, debug tools, client telemetry and client-submitted counters do not satisfy competitive mission/achievement conditions.
- Event consumers validate provenance, actor/account, event type, source revision, match/campaign/tournament lifecycle, eligibility and policy version.
- Progress, unlocks and claims are idempotent, auditable and revisioned.
- Reward delivery is performed by the authoritative service for the reward's domain; the mission system does not bypass Wallet, Store, Progression or Entitlement authorities.

## 2. Existing project rules and constraints

- The repository already has a 21-tier progression catalog and a progression XP backend contract. XP sources/amounts, cumulative tier thresholds and five commendation conditions remain unapproved. Gate 1.9 must not invent them.
- Campaign completion requires the TNI, Polri and Pemberontak routes. A campaign achievement can only rely on trusted finalized route completion records, not a client boolean or local save.
- Local practice/bots do not grant XP or ranked statistics.
- Store permanent ownership, cosmetic asset IDs and weapon entitlements remain separate ownership domains.
- Both TopUp and tournament reward diamond balances are transferable and retain provenance. Ordinary matches do not award diamonds.
- Current wallet contract defines TopUp, TournamentPrize, StorePurchase and PlayerTransfer ledger sources. It does not define a MissionReward credit source. Therefore mission/achievement definitions must not issue diamonds until a new explicit product decision and compatible Wallet ledger/API contract are approved. No direct wallet balance mutation is permitted.
- Tournament placement/MVP achievements require finalized Tournament service records after the dispute process. A leaderboard position or client-selected MVP cannot award them.

## 3. Mission and achievement definition catalogue

Definitions are trusted, versioned catalog records, not hardcoded client authority. Each definition should identify:
- stable definition ID, revision and active/retired state;
- kind: one-time achievement, repeatable mission, daily mission, weekly mission, campaign milestone, tournament achievement or other approved type;
- localized presentation metadata and visibility;
- authoritative event types and source services;
- eligibility predicate and progress aggregation semantics;
- cycle/scope ID where applicable, UTC start/end and reset policy;
- completion threshold and whether progress is cumulative, distinct-event, ordered or snapshot-based;
- prerequisite IDs and dependency graph version;
- reward bundle ID and reward policy revision;
- claim policy, expiry and audit metadata.

The catalogue must reject duplicate IDs/revisions, invalid dependencies, cycles in prerequisite graphs, unsupported event sources, negative/overflow thresholds, expired definitions and unknown reward types.

Daily/weekly reset timezone, cycle duration, refresh timing, mission count, objectives, thresholds, reroll policy, expiry/grace period and reward amounts are product decisions still open. Do not assume local device time or invent values.

## 4. Trusted progress event pipeline

Every accepted event must carry:
- immutable event ID and schema version;
- trusted issuer/service identity and provenance;
- internal account reference resolved by service, never client-supplied ownership;
- event type, source object ID and source revision;
- occurred-at and accepted-at UTC timestamps;
- authoritative finalized status and applicable policy/ruleset revision;
- deduplication key and correction/reversal reference where relevant.

Processing:
1. Authenticate the issuing service and validate its allowed event types.
2. Verify source lifecycle and finalization, account participation/ownership and relevant roster/route/tournament revision.
3. Insert the event into an inbox with unique event identity and source deduplication key.
4. Evaluate active definition revisions deterministically.
5. Update progress and unlock state transactionally, recording the definition/policy revision used.
6. Emit reward eligibility/unlock events through a transactional outbox.
7. Deduplicate retries and out-of-order delivery; do not double-count one source event.
8. Corrections append compensating progress records and audited recalculation; preserve original evidence.

A finalized match may contribute only once per eligible participant and objective. A tournament achievement must reference the finalized tournament result. Campaign route progress must be backed by a trusted campaign completion record. The client cannot forge the source event by replaying a UI request.

## 5. Progress and cycle semantics

- Progress is stored per internal account, definition ID/revision and cycle/scope ID.
- One-time achievements cannot unlock twice. Repeatable missions require a distinct cycle/instance ID and policy.
- Progress cannot exceed defined bounds unless the objective explicitly uses an unbounded cumulative counter.
- Distinct-event objectives track unique source IDs; ordered objectives track server-validated sequence/state.
- Daily/weekly progress is evaluated against server UTC and the published cycle definition, not device clock.
- A reset creates a new cycle snapshot; it does not erase career achievements or audit history.
- Definition edits are versioned. Existing progress is not silently reinterpreted under a changed predicate; migration requires an explicit versioned policy.
- Suspicious, invalidated or reversed source events are handled by a documented correction policy. Claimed rewards are not silently erased; any recovery/reversal must be supported by the reward domain and an auditable compensating action.

## 6. Reward catalogue, issuance and claim lifecycle

A reward bundle references only approved, versioned reward definitions. It may describe XP, permanent store item ownership, cosmetic entitlement, weapon entitlement, profile cosmetic or other approved non-currency grants, but each reward must be fulfilled by its owning authority.

- XP: Progression service alone applies a verified XP ledger event. No XP amounts or tier thresholds are approved by this gate.
- Store items: Store/Inventory authority grants permanent ownership with idempotent fulfillment; no client-created ownership.
- Weapon entitlements: Entitlement authority validates source and duration; mission client cannot create or extend entitlements.
- Cosmetics: inventory ownership is checked before equipping; asset IDs are not ownership proof.
- Diamonds: blocked by default for mission/achievement rewards under the current wallet contract. Do not add a client credit path or reuse TournamentPrize source. Reconsider only after explicit product approval, ledger-source migration and fraud/refund design.
- Real-money or paid rewards are out of scope; no paid mission or paid entry fee is enabled.

Claim lifecycle: `locked -> eligible -> claim_pending -> granted`, with explicit `expired` or `rejected` outcomes where policy permits. A claim request contains only definition/instance ID, expected revision and idempotency key. Server derives player identity and reward contents from trusted state. The grant operation and claim receipt must be atomic within the owning reward domain or coordinated by a durable idempotent workflow. Duplicate claims return the original receipt; concurrent claims cannot duplicate grants. A client timeout is not evidence of failure; it must query claim status before retrying with a new key.

Automatic grants may skip the user claim step but still require the same idempotency, receipt and audit controls.

## 7. Abuse prevention and moderation

- Rate-limit event ingestion, progress reads, claim requests and rerolls.
- Enforce service-to-service authentication and narrow issuer permissions.
- Reject unknown event types, client-authored progress, stale revisions, duplicate event payload conflicts and impossible source relationships.
- Detect event bursts, repeated claims, account farming, collusion and abnormal mission completion patterns using server evidence; do not sanction solely from unverified client telemetry.
- Sanctions, disputes and appeals follow moderation policy. Keep private enforcement evidence out of public profile and mission responses.
- Admin corrections require actor, reason, evidence reference, timestamp and audit record; high-impact reward changes require separation of duties.

## 8. Proposed API boundaries — not deployed

Illustrative read/request contracts only:
- `GET /v1/me/missions?cycle=...` — current mission definitions/progress for authenticated player.
- `GET /v1/me/achievements?cursor=...` — unlocked/visible achievements.
- `GET /v1/rewards/{claimId}` — authenticated claim receipt/status.
- `POST /v1/me/missions/{instanceId}/claim` — claim request with idempotency key and expected revision.
- Internal service-only event ingestion endpoints for Match Authority, Campaign Authority and Tournament Authority.

No public endpoint accepts arbitrary progress, completion flags, reward payloads, XP values, diamond amounts, item ownership or another account ID. All endpoints require verified session or service identity, bounded responses, versioning and authorization.

## 9. Persistence, reconciliation and observability

Suggested logical records: definition revisions, cycle instances, trusted event inbox, account progress projection, unlock records, claim intents, reward receipts, outbox events and append-only audit/correction records.

- Unique constraints enforce event deduplication, one-time unlocks and claim idempotency.
- Progress and unlock changes commit transactionally with outbox events.
- Reward receipts reference the owning authority's grant/ledger ID; no duplicate local shadow balance.
- Periodically rebuild progress from accepted source events and compare projections.
- Monitor duplicate/replayed events, failed claims, grant latency, stale cycles, invalid issuer, source mismatch, progress drift and outbox backlog.
- Preserve evidence and privacy controls; never log access/refresh tokens or unnecessary personal data.
- Backup/restore, retention, account deletion/export and incident response require explicit operational/privacy policy.

## 10. Acceptance tests — NOT RUN

- [ ] Client cannot submit progress, completion, objective counters, XP, diamonds, item IDs or reward amounts.
- [ ] Practice/greybox/bots/debug/local save never satisfy competitive missions or grant competitive rewards.
- [ ] Unauthenticated or expired player sessions cannot read private progress or claim rewards.
- [ ] Untrusted service issuer, unsupported event type, unfinalized match/campaign/tournament and nonparticipant events are rejected.
- [ ] Duplicate event delivery increments progress once; same event ID with changed payload conflicts.
- [ ] Concurrent event processing and out-of-order delivery produce deterministic progress.
- [ ] Daily/weekly cycle boundaries use server UTC and versioned cycle definitions, not device time.
- [ ] Definition changes do not silently reset or reinterpret existing progress.
- [ ] Prerequisite cycles, duplicate IDs, invalid thresholds and unknown reward types are rejected.
- [ ] One-time achievement and concurrent claim cannot grant twice.
- [ ] Claim retry after timeout returns the same receipt; client cannot change reward contents.
- [ ] XP grants pass only through Progression authority and approved XP policy.
- [ ] Store/cosmetic/weapon entitlement grants pass through their owning authority and preserve ownership separation.
- [ ] Mission/achievement cannot credit diamonds under current wallet source rules.
- [ ] Tournament achievement requires finalized tournament record after dispute; placement does not itself credit diamonds.
- [ ] Reversal/correction preserves original evidence and uses audited compensating action.
- [ ] Account recovery preserves progress, unlocks and claim receipts.
- [ ] Moderation, rate limits, replay, farming, concurrency, reconciliation, outage and restore tests pass before launch.
- [ ] Unity compile, Play Mode, Android UI/device and online integration tests pass before release.

All tests require synthetic accounts and controlled non-production data. No real-money transactions are required.

## 11. Open product/security decisions

- Daily/weekly cycle timezone, duration, reset time, grace and expiry.
- Mission/achievement catalogue, objective definitions, prerequisites and reroll rules.
- XP amounts, sources, thresholds and commendation conditions (already pending in progression contract).
- Approved reward types, amounts, claim/auto-grant policy and duplicate item compensation.
- Whether any mission reward may ever include diamonds; requires separate wallet design and approval.
- Campaign achievement catalogue and tournament achievement/MVP criteria.
- Display/privacy rules, moderation, appeal and data retention.
- Backend provider, service identities, schema, deployment and operational ownership.

No numeric rewards, thresholds, schedule, mission count or diamond credit policy is invented here.

## 12. Verified status

- [x] Existing progression XP contract, profile/leaderboard Gate 1.8, master project and acceptance checklist reviewed.
- [x] Trusted event, progress/cycle, achievement, claim, reward-domain and abuse boundaries specified.
- [x] Existing campaign three-route completion requirement, no practice XP, diamond provenance/transfer rules and wallet source restrictions preserved.
- [ ] Mission/achievement catalog and UI implemented — not done.
- [ ] Trusted event consumer, progress database, claim workflow and reward adapters implemented — not done.
- [ ] Progression/Store/Entitlement integrations implemented — not done.
- [ ] Wallet mission-reward source approved or implemented — not done; mission diamond credit remains blocked.
- [ ] Synthetic security, replay, concurrency, abuse, reconciliation and restore tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests — not run.

**Gate 1.9 is an achievement/mission/reward integrity contract only. No live mission system, reward service or production deployment is claimed.**


## Addendum — Notification delivery boundary Gate 2.0

Mission/achievement progress and claim receipts may emit notification events only after the Mission/owning reward authority commits the corresponding state. A notification or push click is presentation only: it cannot complete a mission, claim a reward, mint XP, credit diamonds or create item ownership. Mission/achievement diamond credit remains blocked under the current Wallet source contract. Inbox/outbox and delivery retries must not repeat the reward-domain transaction. See `Docs/PLAYER_NOTIFICATION_INBOX_REWARD_DELIVERY_GATE_2_0.md`. No notification worker or live delivery is implemented.


## Addendum — Daily and weekly engagement Gate 3.9

Gate 3.9 memperluas mission contract ke daily check-in, daily missions dan weekly missions. Assignment terikat internal account, server cycle dan immutable catalog version; progress hanya dari trusted source events; client/practice/bot results tidak boleh menghasilkan competitive rewards. Claim idempotent dan reward dikirim oleh owning authority. Mission/achievement diamond credit tetap blocked sampai Wallet menyediakan source resmi MissionReward; jangan gunakan TournamentPrize/TopUp sebagai workaround. Baseline UTC cycle Gate 1.9 tetap berlaku sampai reset timezone/boundary disetujui. Lihat `Docs/PLAYER_RETENTION_DAILY_LOGIN_DAILY_WEEKLY_MISSIONS_ENGAGEMENT_GATE_3_9.md`. Tidak ada mission runtime baru.


## Addendum — Career achievement, title and trophy integrity Gate 4.0

Gate 4.0 menetapkan achievement sebagai projection dari trusted events, bukan input client. Hanya Match Authority finalized result, Campaign Authority completion, Tournament Authority finalized records, Progression Authority transitions dan source domain yang secara eksplisit diizinkan dapat menambah progress. Catalog/version, event deduplication, unlock, claim dan reward fulfillment harus immutable/auditable dan idempotent. Career milestones tidak direset oleh season; season achievements terikat immutable season revision. Title/badge/trophy adalah cosmetic entitlement, bukan combat stat atau bukti settlement. XP/item tetap melalui owning authority. Achievement/mission diamond tetap blocked sampai Wallet source resmi disetujui dan diimplementasikan; jangan reuse TournamentPrize/TopUp. Lihat `Docs/PLAYER_ACHIEVEMENT_CAREER_MILESTONES_TITLES_BADGES_TROPHIES_GATE_4_0.md`. Tidak ada achievement runtime baru.


## Addendum — Ranked milestone diamond reward remains blocked Gate 4.7

Gate 1.9 mission/achievement diamond reward tetap blocked sampai Wallet menambahkan source resmi masing-masing. Gate 4.7 juga tidak boleh memakai TournamentPrize atau TopUp sebagai pengganti RankedSeasonReward. Setiap source baru memerlukan enum, bucket, ledger validation, provenance, transfer behavior, idempotency, correction dan audit approval. Aturan transfer untuk TopUp dan tournament prize yang sudah ada tetap tidak berubah. Lihat `Docs/RANKED_SEASON_COMPETITIVE_MILESTONE_REWARDS_DISTRIBUTION_INTEGRITY_GATE_4_7.md`.
