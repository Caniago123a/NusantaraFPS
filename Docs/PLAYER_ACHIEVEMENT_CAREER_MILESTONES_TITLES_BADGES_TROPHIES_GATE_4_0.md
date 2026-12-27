# NusantaraFPS — Player Achievement, Career Milestones, Titles, Badges & Trophy Collection Gate 4.0

**Status: product, integrity and integration contract only. No live achievement engine, trophy inventory, title equip UI, backend API, reward worker or Unity/Android implementation is claimed.**

## 1. Purpose and authority boundaries

Gate 4.0 defines long-term player achievements and their presentation across player profile, career progression, season records and collection UI. It complements, and does not replace, Gate 1.8 (trusted profile/statistics), Gate 1.9 (achievement/mission reward integrity), Gate 3.4 (profile and privacy), Gate 3.7 (player safety) and Gate 3.9 (daily/weekly engagement).

- Achievement Authority (proposed domain) owns achievement definitions, versioned criteria, progress projections, unlock state and claim state.
- Trusted source domains own facts: Match Authority for finalized match events; Campaign Authority for verified campaign completion; Tournament Authority for finalized tournament records; Progression Authority for rank/tier transitions; other domains may publish only explicitly registered, authenticated events.
- The client may display cached progress and submit an authenticated claim intent where required; it cannot declare an unlock, change progress, set a career milestone, issue a title or grant an item.
- Profile reads approved public achievement summaries only. Internal account IDs, evidence, fraud signals, moderation notes and private progression state remain private.
- Public Player ID and username are lookup/display values, never credentials or ownership keys.

## 2. Achievement catalog and definition lifecycle

Each achievement definition is immutable once assigned to a catalog version. A definition should contain:
- stable achievement ID and catalog version;
- localized display name, description and icon asset reference;
- category (career, combat, teamwork, campaign, tournament, seasonal or collection);
- source event types and authoritative source domain;
- criteria schema and evaluation version;
- eligibility, exclusion and deduplication rules;
- visibility policy (public, friends-only or private only after policy approval);
- reward references, if any, and owning reward authority;
- active, retired or superseded lifecycle state.

Changing criteria creates a new version or an explicitly audited migration. Existing unlocks retain the version and evidence that produced them. Never silently rewrite earned achievements or reset progress during catalog updates.

No achievement count, objective threshold, hidden achievement, icon, category, release schedule or reward value is approved by this contract. Those are product decisions.

## 3. Trusted progress events and eligibility

Achievement progress is computed from authenticated, schema-validated, deduplicated server events. Examples of eligible event families, subject to definition approval:
- finalized Match Authority participant result and verified match actions;
- Campaign Authority completion of a required campaign route;
- finalized Tournament Authority placement or award status;
- Progression Authority rank/tier transition;
- Store/Inventory Authority ownership event only for explicitly approved collection achievements.

Reject client-submitted counters, modified local saves, device clock claims, fabricated match results, untrusted service identities, duplicate event IDs and events for accounts that were not eligible participants.

Local practice, practice bots, incomplete matches, abandoned/invalidated results and untrusted client telemetry do not contribute to competitive achievements or leaderboard/career statistics. If a future non-competitive practice achievement is desired, it must be separately labeled, explicitly approved and must never be used to mint competitive rewards or alter ranked records.

Event processing must be idempotent and order-safe. Store immutable source event ID, source revision, account reference, definition version and evaluation result. Duplicate delivery returns the prior outcome. Same event ID with changed payload is a conflict and security signal. Corrections use audited compensating/re-evaluation events; do not erase source evidence.

## 4. Career milestones and season achievements

Career milestones are lifetime records derived from authoritative source domains. Season achievements are scoped to an immutable season ID and rules/catalog revision.

- Career history survives season rollover and is not reset by season closure.
- Season progress is isolated from lifetime progress; closed-season unlocks remain reproducible.
- A season reset cannot revoke a legitimately earned lifetime achievement.
- Match statistics used by achievement criteria must reconcile with Gate 1.8 accepted finalized participant records.
- Tournament milestones require finalized tournament outcomes and completed dispute handling.
- Campaign milestones require trusted completion records for the exact campaign route/version.
- No achievement unlock may change K/D/A, win/loss, rank, rating, MMR, match outcome or leaderboard position.

Season length, reset date, tie-breakers, milestone thresholds and eligibility cutoffs remain open decisions.

## 5. Titles, badges and trophy collection

Titles, badges and trophies are presentation/collection entitlements, not authentication or gameplay authority.

- A title is a server-issued cosmetic profile label unlocked by a specific achievement or approved event. Equip/unequip requests must validate ownership and visibility policy server-side.
- Badges are server-issued profile presentation assets. The profile may expose only the approved public subset.
- Trophy collection records achievement/tournament/career references and provenance; it cannot create a reward or alter source-domain records.
- A trophy for a tournament placement is not proof of a diamond settlement. Tournament Authority and Wallet remain separate.
- Client asset IDs, local save files and screenshots are never proof of ownership.
- Cosmetic titles/badges/trophies must not grant AttributeEquipment bonuses, combat stats, matchmaking advantage or hidden competitive effects.
- Asset moderation, localization, accessibility, fallback artwork and retired asset handling are release requirements.

Equipped title slot count, badge slot count, trophy display capacity, duplicate display rules, rarity tiers and profile layout are not decided here. Do not invent numerical limits or rarity probabilities.

## 6. Reward issuance and economy safeguards

Achievement unlock and reward delivery are separate, independently auditable states. A reward reference must identify its owning authority:
- XP: Progression Authority only.
- Permanent cosmetic/store item: Store/Inventory Authority or a separately approved reward fulfillment authority.
- Tournament award: Tournament Authority verifies; Wallet performs the actual approved settlement.
- Diamond from missions/achievements: **BLOCKED** until Wallet adds an explicit approved MissionReward/AchievementReward source with ledger schema, idempotent credit, provenance, transfer, correction, fraud and reconciliation rules. Do not reuse TournamentPrize or TopUp as a workaround.

No client or Achievement Authority may directly edit wallet balance, create item ownership or bypass entitlement checks. Reward claim must be idempotent across retries, devices and concurrent requests. Unlock can remain recorded even if fulfillment is pending; UI must distinguish unlocked, claim pending, fulfilled, failed and revoked/corrected states.

Existing global diamond rule remains unchanged: all TopUp and tournament-reward diamonds are transferable between players, with source provenance retained for audit. Any future approved achievement-diamond bucket must have its own explicit policy; this gate does not alter existing transfer rights or invent spending priority.

## 7. Abuse, fairness and player safety

Consider boosting, kill trading, collusion, repeated farming, match abandonment, multi-account abuse, event replay, tournament result manipulation, account takeover and coordinated false reports.

- Risk signals trigger review or eligibility holds under a published policy; a signal alone is not proof.
- No permanent sanction or irreversible reward confiscation solely from an opaque automated score.
- Corrections/revocations require source-domain evidence, reason, actor/service identity, timestamp and audit record, with appeal path where applicable.
- Do not disclose anti-cheat thresholds or private moderation evidence on public profiles.
- Achievement visibility must obey Gate 3.4 privacy and Gate 2.1 block rules.
- No dark patterns, forced daily streaks, deceptive scarcity, paid achievement skips or chance-based loot are introduced by this gate.

Detection thresholds, review staffing, appeal windows and retention periods remain open pending policy and legal review.

## 8. Proposed service/API boundaries (not deployed)

Proposed authenticated reads:
- `GET /v1/me/achievements` — private self progress and unlock state.
- `GET /v1/me/trophies` — owned trophy collection.
- `GET /v1/players/{public_player_id}/achievements` — privacy-filtered public summary.
- `GET /v1/me/profile-cosmetics` — approved equipped title/badges.
- `POST /v1/me/achievements/{achievement_id}/claim` — idempotent claim intent if the reward requires claiming.
- `PUT /v1/me/profile-cosmetics` — server-validated equip/unequip of owned cosmetic entitlements.

These are proposals only. Caller identity comes from verified session context; request body cannot choose account owner. Responses need catalog version, progress revision, bounded pagination and stale-cache semantics. No public write route may submit progress or unlock state.

## 9. Data integrity, privacy and operations

Persist immutable catalog versions, source event identities, progress revisions, unlock records, claim/fulfillment state, reward references, equipped cosmetic references and audit history. Enforce unique constraints for event consumption and reward fulfillment. Use transactional outbox for downstream profile/inbox updates; notification is presentation only and cannot unlock or claim.

Logs must not contain tokens, payment credentials, private account recovery data, unnecessary PII or private moderation evidence. Rebuild projections deterministically from trusted events. Reconciliation must compare achievements with accepted source records, reward-owning service fulfillment and profile read models. Restore procedures must preserve event deduplication and avoid duplicate grants.

## 10. Acceptance checklist — NOT RUN

- [ ] Unauthenticated, expired, revoked or wrong-environment sessions cannot access private achievement state.
- [ ] Client cannot submit progress, unlocks, milestone totals, trophy ownership or reward fulfillment.
- [ ] Only allowlisted trusted service identities and schema-valid source events are accepted.
- [ ] Local practice, bots, invalid matches and unfinalized results cannot unlock competitive achievements.
- [ ] Duplicate, concurrent, replayed, out-of-order and altered-payload events are handled idempotently and safely.
- [ ] Catalog version changes preserve previously earned unlocks and reproducible evidence.
- [ ] Career milestones survive season rollover; season records remain bound to immutable season versions.
- [ ] Match-derived milestones reconcile to Gate 1.8 trusted participant records.
- [ ] Tournament milestones require finalized result and completed dispute process.
- [ ] Equip requests reject unowned, retired, private or incompatible title/badge references.
- [ ] Public profile exposes only approved achievement summaries and respects privacy/block policy.
- [ ] Achievement unlock cannot change combat stats, MMR, rank, K/D/A or leaderboard.
- [ ] XP/item rewards are granted only by their owning authority and exactly once.
- [ ] Diamond reward remains blocked until Wallet source and transfer/provenance contracts are approved and implemented.
- [ ] Notification, deep link and cached UI cannot claim or grant rewards without authenticated server action.
- [ ] Revocation/correction preserves audit history and provides an appeal path where policy requires.
- [ ] Replay, abuse, privacy, concurrency, restore and reconciliation tests pass before release.
- [ ] Unity compile, Play Mode, Android UI/device and online integration tests pass before release.

## 11. Open product decisions

Achievement catalog and categories; objective thresholds; hidden/public rules; season calendar; title/badge/trophy display limits; cosmetic asset pipeline; reward catalog and values; claim windows; retirement/migration policy; public profile visibility; localization; anti-abuse thresholds; appeal/retention rules; backend provider and operational budget. No values or numerical limits are invented.

## 12. Verified status and exit criteria

- [x] Product authority boundaries, trusted event contract, career/season semantics, title/badge/trophy ownership, reward separation, abuse controls and acceptance checklist documented.
- [ ] Achievement Authority backend, database, event consumers and APIs implemented — not done.
- [ ] Catalog/admin tooling, profile UI, title/badge equip and trophy collection UI implemented — not done.
- [ ] XP/item reward fulfillment integration implemented — not done.
- [ ] Wallet MissionReward/AchievementReward source implemented — not done; diamond rewards blocked.
- [ ] Anti-abuse, replay, concurrency, privacy, reconciliation and restore tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests — not run.

**Gate 4.0 is documentation and integration contract only. No live achievement, title, badge, trophy or reward runtime is claimed.**


## Addendum — Title, badge and trophy presentation Gate 4.1

Gate 4.1 menggunakan Gate 4.0 achievement entitlements sebagai sumber sah untuk title, badge dan trophy showcase. Profile Presentation hanya membaca referensi entitlement; equip/unequip tidak membuat unlock baru dan tidak memvalidasi hasil tournament/settlement. Public visibility mengikuti Gate 3.4 privacy; hidden achievements/trophies tidak boleh bocor melalui inventory, asset URL, metadata atau cache. Semua title/badge/trophy cosmetic-only, tanpa combat stats atau AttributeEquipment bonus. Lihat `Docs/PLAYER_PROFILE_CUSTOMIZATION_AVATAR_NAMEPLATE_FRAMES_SHOWCASE_GATE_4_1.md`. Tidak ada profile showcase UI/runtime.


## Addendum — Progression display and tier-up event boundary Gate 4.2

Achievement Authority boleh membaca accepted progression events untuk milestone yang disetujui, tetapi tidak menetapkan XP, membuka tier, mengubah rank atau memberi reward langsung. Tier-up event hanya dipublikasikan setelah Progression Authority commit, melalui event/outbox idempotent; notification dan profile showcase tetap presentation-only. Lihat `Docs/PLAYER_LEVEL_XP_PROGRESSION_RANK_DISPLAY_CAREER_HISTORY_GATE_4_2.md`. Tidak ada achievement/progression runtime change.


## Addendum — Achievement events in player career timeline Gate 4.3

Career timeline boleh menampilkan achievement milestone hanya dari unlock records yang committed oleh Achievement Authority, dengan visibility sesuai Gate 3.4. Timeline tidak membuka achievement, memberi XP/item/diamond, atau membuktikan tournament settlement. Hidden achievements dan trophy data tidak boleh bocor lewat public history, pagination, cache atau metadata. Lihat `Docs/PLAYER_CAREER_TIMELINE_MATCH_HISTORY_SEASON_RECORDS_PERFORMANCE_OVERVIEW_GATE_4_3.md`. Tidak ada achievement/timeline runtime change.


## Addendum — Competitive milestone reward fulfillment Gate 4.7

Achievement Authority tetap pemilik milestone definition dan title/badge/trophy entitlement. Ranked reward intent bukan bukti entitlement; Authority harus memvalidasi trusted finalized source dan catalog revision. XP tetap Progression Authority, cosmetics/items tetap Inventory Authority. Diamond milestone/reward tidak boleh menggunakan TournamentPrize/TopUp sebagai workaround. Lihat `Docs/RANKED_SEASON_COMPETITIVE_MILESTONE_REWARDS_DISTRIBUTION_INTEGRITY_GATE_4_7.md`. Tidak ada grant runtime.


## Addendum — Achievement and trophy continuity across seasons Gate 4.8

Career achievements, earned titles, badges dan trophies tidak dihapus oleh season rollover atau rank decay. Season-specific achievements boleh ditautkan ke immutable season ID/catalog revision; corrections mengikuti Achievement Authority dan audit. Lihat `Docs/COMPETITIVE_SEASON_CALENDAR_RESET_SOFT_RESET_RANK_DECAY_HISTORICAL_ARCHIVE_GATE_4_8.md`. Tidak ada achievement/archive runtime change.


## Addendum — Tournament champion titles and trophy records Gate 5.6

Official championship titles/trophies require finalized Tournament Authority event placement and owning-domain entitlement grant. They are presentation-only, not AttributeEquipment or combat effects. Historical records use stable event-time identity and versioned correction; no unapproved prestige formula or public claim is inferred.
