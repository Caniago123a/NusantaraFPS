# NusantaraFPS — Player Level, XP Progression UI, Rank Display & Career History Gate 4.2

**Status: product/read-model/integration contract only. No XP policy values, progression backend, rank UI, career-history service or runtime implementation is claimed.**

## 1. Purpose and locked progression model

Gate 4.2 defines how a player reads progression, current rank, XP progress and career history. Progression Authority remains the sole authority for XP, tier advancement, reward eligibility and progression corrections.

The existing `NusantaraProgressionCatalog` is reused exactly: 21 sequential tiers, comprising 16 progression-rank tiers followed by 5 commendation tiers. This gate does not add, rename, reorder or merge tiers.

The existing displayed tier names remain:
1. Rekrut
2. Prajurit Muda
3. Prajurit
4. Prajurit Kepala
5. Kopral
6. Sersan
7. Sersan Kepala
8. Sersan Mayor
9. Letnan
10. Letnan Satu
11. Kapten
12. Mayor
13. Letnan Kolonel
14. Kolonel
15. Perwira Tinggi
16. Puncak Pangkat
17. Penghargaan I
18. Penghargaan II
19. Penghargaan III
20. Penghargaan IV
21. Penghargaan V

The terms "Player Level", "XP progress" and "rank/tier" must not silently become separate progression tracks. The current canonical progression is the 21-tier catalog. A distinct numeric account level, seasonal competitive rank, MMR division or rating ladder would require a separate product decision and separately versioned contract; it is not created by this gate.

## 2. XP authority and eligible sources

XP can be posted only by Progression Authority after validating trusted source events:
- Match results finalized by Match Authority, with verified participant membership, locked roster, match lifecycle and result provenance.
- Campaign chapter/route completion recorded by the trusted campaign progression service, including the existing TNI, Polri and Pemberontak route completion prerequisites where applicable.
- Other future XP sources only after they are explicitly approved, versioned and integrated through a trusted service contract.

Reject client-supplied XP, client clocks, local save edits, screenshots, client-reported kills/score/winner, practice/greybox sessions, bots, incomplete or invalid matches, replayed events and unverified campaign completion. Daily/weekly missions may request an XP reward only through Progression Authority and a verified claim; the mission UI or notification cannot credit XP.

The 21-tier catalog and sequential unlock rules remain controlling. Existing campaign prerequisite and weapon-entitlement rules remain unchanged: do not award a tier or weapon entitlement from a client-side progress bar.

## 3. Numeric policy intentionally remains unapproved

This gate does not invent:
- XP per kill, assist, win, loss, objective, match or campaign activity.
- Cumulative XP thresholds for any of the 21 tiers.
- Progress multipliers, boosts, bonuses, decay, caps or catch-up rules.
- Commendation conditions, additional tier requirements or reward pool weights.
- Rank reset, seasonal rollover, demotion, decay, prestige or placement rules.
- Numeric account level separate from the existing 21-tier progression.

These values require explicit product approval and a versioned server policy before implementation. Until then the UI must display the authoritative tier and XP totals returned by the service, and must not fabricate a percentage-to-next-tier from unknown thresholds.

## 4. Progression read model and UI contract

A future authenticated self-progression read model should return, at minimum:
- Stable internal account association resolved from the authenticated session, not a client-selected account ID.
- Progression catalog ID and immutable catalog version.
- Current tier ID, display name and tier category.
- Server-authoritative lifetime/current progression XP totals as defined by the approved policy.
- Next tier reference and remaining XP only when the server has an approved threshold; otherwise mark the next-tier progress as unavailable.
- Progression revision, server update time and synchronization state.
- Eligibility/claim state for tier rewards, separated from the tier display itself.

The client UI is a read-only projection. It may show current tier, earned history and a progress bar only when numerator and denominator are both supplied by the same authoritative catalog/policy revision. It must handle unknown/retired catalog versions, missing next tier, stale cache, offline state, pending synchronization and server correction without guessing or overwriting server values.

Proposed, not deployed:
- `GET /v1/me/progression` — authenticated player's current progression snapshot.
- `GET /v1/me/progression/history?cursor=...` — paginated immutable career progression events.
- `GET /v1/players/{public_player_id}/progression-summary` — privacy-filtered public rank summary, if allowed by Gate 3.4.

No public route may expose private XP ledger details, reward transaction identifiers, internal account IDs, campaign privacy state or moderation/account data. Public summary must obey Gate 3.4 profile visibility and Gate 2.1 block rules.

## 5. Career progression history

Career history is an append-only projection of accepted server progression events, such as tier reached, reward claim fulfilled, approved correction and catalog/policy migration. Each record should carry stable event identity, event type, tier/catalog/policy version, server timestamp, source-domain reference, revision and safe display metadata.

- Client cannot create, edit, delete, reorder or backdate career records.
- Retries and duplicate source events are idempotent.
- Corrections append a compensating/correction event with reason and audit metadata; they do not erase the original record.
- Career history persists across devices and ordinary season changes.
- If a separate seasonal progression is later approved, it must be separately identified and must not silently reset lifetime career progression.
- Campaign route history and match history remain owned by their respective trusted domains; progression history may reference them but cannot rewrite their source records.
- Reward fulfillment history is not proof that an item remains owned after a legitimate revocation/refund; current ownership remains Inventory/Entitlement Authority data.

## 6. Rank, leaderboard and achievement boundaries

The 21-tier progression rank is not automatically a competitive rating/MMR/leaderboard placement. Gate 1.8 remains authoritative for competitive statistics and leaderboard calculations from finalized trusted Match Authority records only.

Achievement milestones and trophies under Gate 4.0 may read accepted progression events, but cannot award XP, set rank or mutate progression. Progression may expose a verified tier-up event to Achievement, Inbox and Profile read models through an authenticated event/outbox contract after commit. Notifications and profile cosmetics are presentation only.

The five commendation tiers remain part of the existing progression catalog; they are not assumed to be seasonal ranks, tournament placements or a second MMR ladder.

## 7. Reward and economy separation

Existing tier reward rules remain governed by the existing progression and weapon entitlement contracts. Reward eligibility, claim state and actual fulfillment are distinct states; only the owning authority grants the reward. The client must not choose a random weapon, set a trial expiry, mint permanent entitlement or infer a successful grant from an animation.

XP rewards flow only through Progression Authority. Item/weapon entitlements flow through the relevant Inventory/Entitlement Authority. Diamond rewards from missions/achievements remain blocked until Wallet explicitly approves and implements a dedicated source, ledger, transfer, provenance and correction policy. Do not reuse TopUp or TournamentPrize as a workaround.

Global diamond rules are unchanged: all TopUp and tournament-reward diamonds remain transferable between players with provenance preserved for audit. This gate does not decide wallet spending priority.

## 8. Consistency, security and operations

Progression writes must be authenticated service-to-service, schema-validated, idempotent and transactionally recorded with an immutable source-event identity. Enforce unique event consumption, policy/catalog versioning, concurrency control, audit history and transactional outbox delivery. Rebuildable read projections must reconcile to the authoritative XP ledger and accepted source events.

Do not log credentials, tokens, payment data, private recovery information or unnecessary personal data. Account recovery/cross-device login preserves progression and career history under the stable internal account identity. A client cache is never an authority and must refresh after revision conflict or account switch.

## 9. Android UI, accessibility and localization

The future UI should remain legible on small Android screens and low-end devices: clear current tier, meaningful progress only when thresholds are known, concise next-tier state, readable career timeline, loading/error/offline states, accessible labels and localized strings. Avoid excessive animation, blocking overlays and expensive asset loading. A tier-up animation is shown only after a committed server progression revision; replaying a notification must not repeat a reward grant.

## 10. Acceptance checklist — NOT RUN

- [ ] The 21-tier catalog and all display names match the existing canonical catalog.
- [ ] No separate numeric player-level or MMR ladder is silently introduced.
- [ ] XP is accepted only from approved trusted source events.
- [ ] Practice, bots, incomplete matches, client claims and replayed events cannot grant competitive XP.
- [ ] Campaign prerequisites and sequential tier progression remain enforced server-side.
- [ ] UI displays only server-authoritative XP/tier/catalog revisions.
- [ ] Progress bar is hidden/unavailable when approved thresholds are absent.
- [ ] Career history is append-only, idempotent, auditable and cross-device persistent.
- [ ] Corrections preserve original history and use audited compensating events.
- [ ] Public progression summary obeys profile privacy and block policy.
- [ ] Progression does not mutate MMR, leaderboard, K/D/A or tournament standings.
- [ ] Reward grant is performed exactly once by its owning authority.
- [ ] Mission/achievement diamond rewards remain blocked pending Wallet source approval.
- [ ] Android small-screen, accessibility, localization, offline/cache and revision-conflict tests pass.
- [ ] Backend security, concurrency, replay, restore and reconciliation tests pass.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests pass before release.

## 11. Open product decisions

XP source weights/amounts; cumulative tier thresholds; commendation conditions; numeric player-level decision; seasonal progression policy; rank reset/demotion/decay; reward pool and duplicate compensation; UI layout; career history retention/pagination; public rank visibility; provider, budget, SLO and operational ownership. No numerical values or provider decisions are invented.

## 12. Verified status and exit criteria

- [x] Existing 21-tier catalog and current authority boundaries reviewed and preserved.
- [x] Read-model, UI, career-history, privacy, security and acceptance contracts documented.
- [ ] XP numeric policy and all tier thresholds approved — pending.
- [ ] Progression backend, XP ledger, trusted event consumer and APIs implemented — not done.
- [ ] Rank/progression UI and career history UI implemented — not done.
- [ ] Reward fulfillment integration and Android accessibility validation implemented — not done.
- [ ] Security, replay, concurrency, restore and reconciliation tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests — not run.

**Gate 4.2 is documentation and integration contract only. No live XP progression UI, career history service or rank runtime is claimed.**


## Addendum — Cross-domain career timeline boundary Gate 4.3

Progression history dari Gate 4.2 dapat ditampilkan sebagai satu kategori timeline melalui referensi event Progression Authority yang sudah committed. Career timeline tidak boleh mengubah XP, tier, reward claim atau menghapus event progression. Lifetime progression history tetap terpisah dari season match statistics; season rollover tidak mereset career progression. Lihat `Docs/PLAYER_CAREER_TIMELINE_MATCH_HISTORY_SEASON_RECORDS_PERFORMANCE_OVERVIEW_GATE_4_3.md`. Tidak ada timeline service atau UI runtime.


## Addendum — Progression tier versus competitive leaderboard Gate 4.4

Katalog 21 tier dan XP Progression Authority tetap terpisah dari competitive rating/MMR/global/regional/season placement. Tier-up, commendation, campaign completion dan progression reward tidak menjadi leaderboard score tanpa keputusan produk terpisah. Competitive board hanya menggunakan eligible finalized trusted match records dari Gate 1.8. Season rollover tidak otomatis mereset progression career. Lihat `Docs/PLAYER_LEADERBOARD_GLOBAL_REGIONAL_COMPETITIVE_SEASONS_GATE_4_4.md`. Tidak ada progression/leaderboard runtime change.


## Addendum — XP progression remains independent of MMR Gate 4.5

Progression Authority tetap satu-satunya pemilik XP dan katalog 21 tier. MMR/skill rating Gate 4.5 tidak menaikkan/menurunkan tier, tidak memberi XP dan tidak mengubah career progression. Season reset/carryover untuk rating tidak otomatis mereset XP atau progression history. Lihat `Docs/COMPETITIVE_MATCHMAKING_MMR_SKILL_RATING_FAIRNESS_GATE_4_5.md`. Tidak ada progression runtime change.


## Addendum — Ranked division is not XP progression tier Gate 4.6

Ranked division/promotion/demotion Gate 4.6 sepenuhnya terpisah dari katalog 21 tier XP. Placement, MMR changes dan competitive season reset tidak menaikkan, menurunkan atau menghapus progression tier/XP. Progression history lifetime tetap dimiliki Progression Authority. Lihat `Docs/RANKED_MODE_COMPETITIVE_PLAYLIST_PLACEMENT_PROMOTION_DEMOTION_GATE_4_6.md`. Tidak ada XP runtime change.


## Addendum — XP progression is not season-reset state Gate 4.8

Existing 21-tier career progression dan lifetime XP tidak di-reset oleh Ranked season rollover, soft reset, division change atau rank decay. Progression Authority tetap memvalidasi XP dari trusted sources; season-scoped competitive rating terpisah. Lihat `Docs/COMPETITIVE_SEASON_CALENDAR_RESET_SOFT_RESET_RANK_DECAY_HISTORICAL_ARCHIVE_GATE_4_8.md`. Tidak ada progression runtime change.
