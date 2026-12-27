# NusantaraFPS — XP, Progression, and Reward Backend Contract

**Status:** design contract only. No production endpoint, database migration, XP award, or reward claim is active.

## 1. Purpose and existing decisions

This contract connects verified match/campaign outcomes to the existing progression catalog and weapon entitlement model. It reuses:
- `NusantaraProgressionCatalog` (21 tiers: 16 rank tiers + 5 commendation tiers).
- `NusantaraCampaignCompletion` (TNI, Polri, and Pemberontak completion flags).
- `NusantaraWeaponEntitlement` (72-hour trial or permanent entitlement).
- Existing player profile, career statistics, match-history, and inventory read models.

Product rules retained:
1. All three campaign routes must be completed before tier 1 can be claimed.
2. Tiers 1–16 grant one eligible random weapon trial lasting exactly 72 hours from the server grant time.
3. Tiers 17–21 grant one eligible random permanent weapon each.
4. Tier progression is sequential; no tier may be skipped.
5. Permanent duplicates must be excluded from the reward pool or handled by a separately approved compensation policy.
6. Store purchases and progression rewards are separate systems. Store purchases must not bypass campaign prerequisites.
7. Client clocks, client-submitted match results, local K/D/A, and client-generated XP are never authoritative.

## 2. Authoritative sources

The backend may award progression XP only from accepted, finalized events:
- A match result finalized by the trusted match authority and validated against the locked roster, match lifecycle, participant membership, and result provenance.
- A campaign chapter/route completion signed or recorded by the trusted campaign progression service.

The backend must reject or ignore:
- Results submitted directly by an ordinary game client.
- Practice-bot or local greybox results.
- Duplicate finalization events.
- Events for accounts not present in the authoritative participant snapshot.
- Results from cancelled, invalid, or unresolved matches according to the published match policy.

A finalized match event must be immutable and uniquely identified. Corrections require a separate audited correction event; never silently rewrite a prior award.

## 3. XP policy configuration (intentionally not numerically approved)

No XP amounts, per-tier thresholds, match multipliers, daily caps, or bonus values are approved by the existing project decisions. Do not hardcode invented values.

Before launch, publish a versioned server-side policy containing:
- `policyVersion`
- XP award rules by verified event type and mode
- Whether wins, losses, draws, campaign objectives, and participation each contribute XP
- Anti-farming rules, daily/season caps if any, and suspicious-match exclusions
- The cumulative XP threshold for each tier 1–21
- The five post-rank-16 commendation achievement conditions
- Rounding, rollback, and correction behavior

Thresholds must be strictly increasing. Tier 17–21 must remain locked until tier 16 has been completed and each additional commendation condition is met. The five commendation conditions are a product-design decision still awaiting approval; do not infer them from kills, playtime, or purchases.

A policy revision must not retroactively alter already granted weapon entitlements. If thresholds are changed, define an explicit migration/version policy and preserve an audit trail.

## 4. Suggested backend data records

These are logical records, not a committed database schema:

### Progression state
- internal account ownership key
- current tier number (0–21)
- total progression XP
- campaign completion flags for TNI, Polri, Pemberontak
- current policy version
- last updated UTC timestamp
- optimistic concurrency/version field

### XP ledger
- unique ledger/event ID
- internal account ownership key
- source event ID and source type
- signed XP delta (normally positive; corrections require explicit audited entries)
- policy version
- recorded UTC timestamp
- idempotency key
- reason/metadata safe for support audit

### Reward claim
- unique claim ID
- internal account ownership key
- tier ID and tier number
- selected weapon ID
- ownership type (trial/permanent)
- server grant UTC timestamp
- expiry UTC timestamp for trial only
- idempotency key
- reward-pool/catalog revision

The internal account key must come from the authenticated server context, never from a caller-controlled request field.

## 5. Event processing and idempotency

1. Receive a trusted finalized event from the match/campaign authority.
2. Verify signature/service identity, event status, participant membership, and event provenance.
3. Resolve the internal account from the trusted participant mapping.
4. Check the unique source event and idempotency key.
5. Calculate XP using the active server policy.
6. Append the XP ledger record and update progression state atomically.
7. Recalculate the highest eligible sequential tier without skipping.
8. Return a read snapshot; do not grant a weapon merely because the client displays a newly reached tier.

Repeated delivery of the same source event must not award XP twice. Processing must be safe under retries and concurrent events. Use a database transaction, unique constraints, and optimistic or row-level locking as appropriate.

## 6. Campaign gate and sequential tiers

- Tier 1 eligibility requires all three campaign completion flags to be true in trusted backend state.
- Campaign completion flags cannot be set by a client request alone.
- Tier N requires tier N-1 to be completed/claimed according to the server's defined tier state machine.
- Tier 17 requires tier 16 completion plus the first approved commendation condition.
- Tiers 18–21 each require the previous tier and their own approved condition.
- The backend must return explicit locked reasons, such as missing campaign route, insufficient XP, previous tier incomplete, or commendation condition incomplete.

Do not treat reaching an XP threshold as proof that a reward was claimed.

## 7. Weapon reward claim transaction

A claim request contains only the requested tier ID and an idempotency key. The server:
1. Authenticates the caller and resolves the internal account.
2. Loads authoritative progression/campaign state.
3. Confirms sequential eligibility and that the tier has not already been claimed.
4. Selects a weapon from the server-owned eligible reward pool using a secure server-side random process.
5. Excludes permanently owned duplicates for permanent reward tiers, subject to the approved duplicate policy.
6. Creates the entitlement and records the claim in one atomic transaction.
7. Returns the exact existing result for a retry with the same idempotency key.

For tiers 1–16, `expiresAtUtc = grantedAtUtc + 72 hours`, calculated by the server. For tiers 17–21, expiry must be absent and ownership permanent. The client may display the server record but must not create, extend, convert, or delete entitlements.

## 8. Client read model and UX expectations

The client may display:
- Current tier name and number.
- Current XP and next threshold once a policy is published.
- Three campaign completion states.
- Locked/unlocked/claimed state for each tier.
- Weapon reward preview only when the server provides a valid catalog/pool preview.
- Trial expiry based on trusted server time.
- A clear unavailable/error state when the progression service cannot be reached.

The client must not optimistically show XP, tier unlock, reward ownership, or a successful claim before the backend confirms it. Empty or missing server data must not be replaced with fabricated progress.

## 9. Security and acceptance tests

- A client cannot award itself XP by posting a match result.
- A nonparticipant cannot receive XP from a match.
- Replaying a finalized match event does not duplicate XP or stats.
- Concurrent duplicate event deliveries produce one ledger award.
- A local practice match grants no competitive XP.
- Tier 1 remains locked until all three campaign routes are server-confirmed complete.
- Tiers cannot be skipped or claimed twice.
- A tier reward claim retry returns the same weapon and entitlement.
- Trial expiry is exactly 72 hours after server grant time, independent of device clock/time zone.
- Permanent rewards have no expiry and cannot duplicate a permanent weapon under the approved policy.
- Tier 17–21 remain locked until the five commendation conditions are explicitly approved and satisfied.
- XP policy changes are versioned and auditable.
- Corrections are append-only, idempotent, and do not silently erase history.
- Account recovery preserves progression, XP ledger, and weapon entitlements.

## 10. Implementation status and next decisions

**Existing in repository:** 21-tier catalog, three-route campaign completion snapshot, weapon entitlement validation, player match-history read models, store/inventory contracts, and design documents.

**Not implemented or verified:** XP policy values, tier XP thresholds, commendation conditions, progression backend endpoints, XP ledger/database migration, trusted event consumer, reward randomizer, atomic reward claim service, UI, deployment, Unity compilation, and device tests.

Next product decisions required before numeric XP implementation:
1. Approve the XP sources and amounts for each verified activity.
2. Approve cumulative XP thresholds for tiers 1–21.
3. Approve the five commendation conditions.
4. Approve the duplicate permanent-weapon compensation policy.

Until those decisions and the authoritative backend exist, keep progression and rewards as design contracts only.

## Addendum — Achievement, Mission & Reward Integrity Gate 1.9

See `Docs/ACHIEVEMENT_MISSION_REWARD_INTEGRITY_GATE_1_9.md`.

- Mission/achievement progress must derive only from authenticated trusted source events and finalized eligible activities. Client counters, local practice, bots, greybox/debug activity and local saves are not reward authority.
- XP can only be granted by Progression authority under the existing approved-source policy. XP sources/amounts, tier thresholds and commendation conditions remain pending; Gate 1.9 invents no values.
- Reward claims are server-derived, revision-checked, idempotent and auditable. Store ownership and weapon entitlements are fulfilled only by their respective authorities.
- Current Wallet ledger does not define a MissionReward credit source. Mission/achievement diamond grants remain blocked; do not reuse TournamentPrize or mutate balances directly. TopUp and tournament reward diamonds remain transferable with provenance preserved.
- Daily/weekly cycle schedule, objectives, reward amounts and claim policies remain product decisions.
- Gate 1.9 is design only; no mission catalog, event consumer, claim API, reward adapter, UI, tests or deployment is implemented.


## Addendum — Player Level, Rank Display & Career History Gate 4.2

Lihat `Docs/PLAYER_LEVEL_XP_PROGRESSION_RANK_DISPLAY_CAREER_HISTORY_GATE_4_2.md`. Kontrak XP yang ada tetap mengikat: hanya finalized trusted match/campaign events yang boleh menjadi sumber XP; client, practice, bot dan incomplete match ditolak. Katalog tetap 21 tier, sequential, termasuk prasyarat tiga campaign dan aturan entitlement senjata yang sudah ada. Gate 4.2 tidak menetapkan angka XP atau threshold baru. Progression Authority menyajikan read model versioned; career history append-only dan correction melalui audited compensating event. Belum ada backend, ledger, API, UI atau test runtime.
