# NusantaraFPS — Ranked Season Rewards, Competitive Milestone Rewards & Reward Distribution Integrity Gate 4.7

**Status: reward policy and authority integration contract only. No reward catalog, reward amounts, season settlement worker, wallet source, live grant or Ranked runtime is claimed.**

## 1. Purpose and authority boundaries

Gate 4.7 defines how future Ranked season rewards and competitive milestone rewards may be calculated, finalized, delivered, audited and corrected.

- Season/Leaderboard Authority owns immutable season standings and finalization state (Gate 4.4).
- Ranked Product/Playlist and Rating Authority own ranked eligibility, rating and division history (Gates 4.5–4.6).
- Match Authority owns trusted finalized competitive match results and corrections.
- Achievement Authority owns achievement/milestone definitions and earned title, badge and trophy entitlements (Gate 4.0).
- Progression Authority owns XP and the existing 21-tier progression.
- Store/Inventory Authority owns catalog items, permanent ownership and item fulfillment (Gate 1.6).
- Wallet Authority alone owns diamond balances, ledger entries, transfers and reversals.
- Notification/Inbox Authority delivers messages only; it cannot grant a reward.
- Support/Moderation Authorities investigate cases and route appeals; they cannot directly edit balances, inventory, rating or match results.

No authority may bypass the owning domain by writing directly to another domain's data.

## 2. Reward categories and eligibility

Possible reward categories, subject to explicit product approval:
- Cosmetic items from an approved catalog.
- Titles, badges and trophies through Achievement Authority.
- XP through Progression Authority.
- Diamonds only after a dedicated approved Wallet reward source and ledger policy exist.
- Non-economic recognition such as archived season placement or profile showcase eligibility.

Each reward definition must have a stable ID, immutable/versioned catalog revision, reward type, eligibility rule, season/playlist scope, fulfillment authority, effective dates and correction policy. This gate does not invent item names, quantities, diamond values, XP values, deadlines or rarity.

Ranked rewards must not be purchased competitive advantage. AttributeEquipment remains subject to Gate 1.7 and cannot affect competitive stats until its formula, balance and server runtime are separately approved. Ranked reward cosmetics are presentation-only.

## 3. Eligible source and final standings

A reward claim can be generated only from an authoritative, finalized source:
- Season rewards: final immutable season snapshot published by Season/Leaderboard Authority after the approved review/dispute period.
- Ranked milestone rewards: Achievement Authority consumes eligible finalized ranked events from Match Authority and the active ranked policy.
- Placement/division milestone: Rating Authority supplies versioned, authoritative state; it cannot be client-declared.
- XP: Progression Authority validates eligible source event and grants according to its own policy.
- Item: Inventory Authority validates catalog availability and entitlement before grant.

Exclude local practice, bots, casual/private rooms, unapproved tournament results, incomplete/voided/unverified matches, client-submitted scores, provisional leaderboard snapshots and disputed season standings. Tournament placement is not a Ranked season placement unless a separately approved cross-mode rule says so.

Season standings must be frozen as an immutable snapshot with season ID, playlist/policy revision, snapshot revision, finalization timestamp and eligible account references. Any post-finalization correction must create an audited superseding snapshot or correction event; do not silently rewrite the original.

## 4. Settlement lifecycle

Proposed lifecycle:
1. **CONFIGURED** — reward catalog and policy version approved and published.
2. **EARNING** — eligible season/milestone source events accumulate under trusted authorities.
3. **REVIEW_PENDING** — season or milestone source awaits required finalization/dispute review.
4. **ELIGIBLE_FINAL** — source authority declares final and provides immutable source revision.
5. **SETTLEMENT_PREPARED** — Reward Orchestrator builds deterministic per-account reward intents.
6. **FULFILLMENT_PENDING** — owning domain receives an idempotent grant request.
7. **FULFILLED** — owning domain returns durable grant receipt.
8. **PARTIALLY_FULFILLED** — one or more reward types succeeded while another is retryable/blocked.
9. **CORRECTION_PENDING / REVERSED** — an authorized source correction triggers compensating action under the owning domain.
10. **CLOSED** — all reward intents are fulfilled or explicitly resolved with an audited terminal reason.

The Reward Orchestrator coordinates intents and receipts only; it is not a wallet, inventory, XP or achievement authority. Notification is sent after durable fulfillment, not before.

## 5. Exactly-once effect, idempotency and concurrency

Distributed delivery is at-least-once; each owning authority must guarantee one logical effect for a stable idempotency key. A recommended deterministic key includes:
- reward program ID and immutable policy revision;
- season ID or milestone event reference;
- internal game account ID;
- reward definition ID and reward instance/version;
- source finalization revision.

The same key with the same payload returns the original receipt. The same key with a different payload is rejected and quarantined for reconciliation. Concurrent workers must not double grant. Persist reward intent, attempt history, owner receipt, timestamps and terminal state. Use transactional outbox/inbox patterns where supported.

Do not use public player ID, username, client device ID or client-supplied recipient as the ownership key. Recipient account identity is resolved server-side from the trusted finalized source.

## 6. Wallet and diamond safety

**No Ranked reward may credit diamonds until Wallet Authority explicitly approves a dedicated source and ledger implementation.**

- Do not reuse TopUp, TournamentPrize, MissionReward or AchievementReward as a substitute for RankedSeasonReward.
- A future RankedSeasonReward source requires source enum, bucket mapping, ledger validation, provenance, transfer behavior, idempotency, correction/reversal, audit and tests approved together.
- Existing global rule remains: all existing diamonds, including Google Play TopUp and tournament prize diamonds, are transferable between players; source provenance remains auditable.
- This new gate does not restrict transferability of existing diamond sources.
- Store spending priority between existing TopUp and tournament reward buckets remains undecided.
- Reward Orchestrator, Achievement, Progression, Store, Support and Notification cannot directly edit wallet balance.
- Refund, season correction or duplicate settlement must use audited compensating ledger entries through Wallet Authority, never direct balance mutation.

No diamond amount, conversion, exchange value or revenue share is defined.

## 7. Inventory, XP and achievement fulfillment

- Cosmetic/store item: Inventory Authority verifies reward catalog revision, item availability and ownership, then grants permanent entitlement idempotently.
- Title/badge/trophy: Achievement Authority validates milestone/season source and owns entitlement; Profile Presentation only reads/equips eligible owned cosmetics under privacy rules.
- XP: Progression Authority alone validates source event and applies approved XP. It does not accept Reward Orchestrator's arbitrary client payload or client-calculated amount.
- AttributeEquipment: no ranked competitive stat bonus is granted/enabled through this flow until Gate 1.7 is approved and implemented.
- If an item is retired or unavailable at settlement, apply only an explicitly approved fallback/compensation policy; do not silently substitute a different item.

Each owning authority returns a receipt containing grant reference, idempotency key, account reference, reward definition revision, source reference and result status, without exposing sensitive internal fields to clients.

## 8. Corrections, disputes, sanctions and appeals

A finalized season or milestone may later be corrected only by its source authority through a versioned, audited correction. The reward process then:
- freezes unresolved reward intents affected by the correction;
- determines whether the reward is pending, already fulfilled or no longer eligible;
- requests compensation/revocation only from the owning authority and only if policy permits;
- preserves original and corrective receipts;
- avoids clawback from unrelated wallet credits or unrelated owned items;
- records authorized reason category, actor/service, source revision and appeal reference.

A moderation risk signal or report alone is not proof and must not automatically confiscate a reward. Consequential sanctions require the established moderation review and appeal process. Support agents cannot manually grant/revoke items, edit diamond balances, decide match winners or rewrite season standings.

## 9. Notifications and player-facing status

Inbox/Notification Authority may inform the player after a durable grant receipt. It must not be treated as proof of ownership or as a grant command. Push payloads should contain minimal non-sensitive information and a deep link that reauthorizes the player.

Player-facing reward history should distinguish pending, fulfilled, partially fulfilled, corrected and unavailable states. Do not display a reward as received before the owning authority confirms it. Avoid revealing internal fraud signals, private reports, hidden rating inputs or another player's account data.

## 10. Proposed service contracts and APIs — not deployed

Possible internal event/contract names:
- `RankedSeasonFinalized`
- `RankedMilestoneFinalized`
- `RewardSettlementRequested`
- `RewardFulfillmentReceiptRecorded`
- `RewardCorrectionRequested`

Possible player read endpoints:
- `GET /v1/me/ranked-rewards`
- `GET /v1/me/ranked-rewards/{reward_ref}`
- `GET /v1/seasons/{season_id}/reward-catalog`

These are proposals only. Client cannot submit a winner, season rank, eligibility, recipient account, reward amount, item grant or wallet credit. Settlement and owner fulfillment are authenticated service-to-service operations. The client only reads status and may acknowledge presentation if a future policy requires it; acknowledgement never changes ownership.

## 11. Audit, observability and reconciliation

Maintain correlated records for source snapshot, policy revision, eligibility evaluation, reward intent, idempotency key, owner request, owner receipt, retry, notification and correction. Logs must redact credentials, payment tokens, private reports and unnecessary PII.

Reconciliation must detect:
- eligible source with no reward intent;
- reward intent without owner receipt;
- duplicate or conflicting owner receipts;
- owner receipt with missing reward status;
- notification sent before fulfillment;
- source correction not propagated to settlement;
- wallet ledger and reward provenance mismatch;
- item/XP grant without matching eligible source.

Reconciliation must not repair balances or inventory by direct edits. It must call the owning authority's audited correction workflow.

## 12. Acceptance checklist — NOT RUN

- [ ] Reward catalog, season eligibility, milestone definitions and policy revisions approved.
- [ ] Season source is immutable, final and beyond approved dispute/review window.
- [ ] Ranked milestone source is trusted and finalized by Match/Rating/Achievement authorities.
- [ ] Practice, bots, casual/private, incomplete, voided, unverified and client-submitted results are excluded.
- [ ] Reward Orchestrator is coordination only and cannot write owner-domain balances/entitlements.
- [ ] Stable idempotency keys and concurrency protections prevent duplicate logical grants.
- [ ] Inventory, Achievement and Progression each validate and fulfill their own reward type.
- [ ] Ranked diamond rewards remain blocked until dedicated Wallet source and ledger policy are approved and implemented.
- [ ] Existing TopUp and tournament reward diamonds remain transferable with provenance audit.
- [ ] Correction, revocation, partial fulfillment, retry and appeal paths are tested.
- [ ] Notification occurs only after durable fulfillment and is not authority.
- [ ] Support cannot edit wallet, inventory, winner, rating or season standings.
- [ ] Audit, reconciliation, privacy, security, abuse and load tests pass.
- [ ] Unity compile, Play Mode, Android build/device and end-to-end ranked reward tests pass before release.

## 13. Open product decisions

Reward catalog and quantities; season and milestone eligibility; finalization/dispute window; reward claim versus automatic delivery; expiry/claim deadline; fallback for unavailable items; revocation/clawback policy; public reward display; dedicated Wallet source and bucket mapping for ranked diamonds; transfer policy for any future new diamond source; provider, retention, SLO, cost and operational ownership. No values are invented.

## 14. Verified status and exit criteria

- [x] Gate 1.5, 1.6, 1.9, 3.8, 4.0, 4.4, 4.5 and 4.6 authority boundaries reviewed.
- [x] Trusted source finalization, settlement lifecycle, idempotency, owner-domain fulfillment, wallet safeguards, correction and notification boundaries documented.
- [ ] Reward catalog, eligibility and season settlement policy approved — pending.
- [ ] Wallet RankedSeasonReward source and ledger policy approved — pending; diamond rewards blocked.
- [ ] Reward Orchestrator and owner-domain fulfillment services implemented — not done.
- [ ] Inventory/achievement/progression grant adapters and receipt reconciliation implemented — not done.
- [ ] Support, dispute, correction, notification and player reward history integrated — not done.
- [ ] Security, idempotency, concurrency, reconciliation, load and end-to-end tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and live ranked reward validation — not run.

**Gate 4.7 is documentation and integration contract only. No reward catalog, diamond reward, settlement worker, live fulfillment or Ranked runtime is claimed.**


## Addendum — Season lifecycle and archive Gate 4.8

Gate 4.7 reward settlement harus memakai final immutable season snapshot dari Season Authority. Calendar/lifecycle, close, dispute, finalization, correction dan archive mengikuti Gate 4.8. Reward Orchestrator tidak boleh memfinalisasi season atau mengubah standings. Settlement/receipt tetap terkait season revision; correction setelah grant menggunakan owning authority. Lihat `Docs/COMPETITIVE_SEASON_CALENDAR_RESET_SOFT_RESET_RANK_DECAY_HISTORICAL_ARCHIVE_GATE_4_8.md`. Tidak ada scheduler/archive runtime.


## Addendum — Ranked-to-tournament integration Gate 5.0

Gate 5.0 may consume only Gate 4.8 finalized season archives, Gate 4.4 leaderboard snapshots, Gate 4.5 rating records and Gate 4.9 valid finalized matches. Tournament qualification, seeding and bracket progression must not feed back into Ranked MMR or standings unless a separately approved policy explicitly defines it. No runtime integration is implemented.


## Addendum — Ranked season awards and Tournament annual awards separation Gate 5.7

Gate 4.7 Ranked Season rewards remain distinct from Tournament Series and annual awards. Tournament Season Authority cannot reuse RankedSeasonReward or invent a diamond source. Each award must route to the owning Inventory/Progression/Wallet authority under its separately approved policy.
