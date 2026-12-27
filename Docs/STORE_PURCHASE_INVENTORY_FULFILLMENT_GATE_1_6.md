# NusantaraFPS — Store Purchase & Inventory Fulfillment Integration Gate 1.6

**Status: provider-neutral backend transaction and inventory fulfillment design only.** No live catalog, purchase endpoint, database procedure, inventory grant worker, store UI, or real diamond purchase has been implemented or tested.

## 1. Locked product rules

- Store categories: WeaponSkin, CharacterOutfit, Headgear, Backpack, Gloves, Footwear, Emote, PlayerBanner.
- Each catalog entry declares Cosmetic or AttributeEquipment. Cosmetic is visual-only. AttributeEquipment is restricted to approved Outfit, Headgear, Backpack, Gloves or Footwear categories.
- Weapon skins, emotes and banners remain cosmetic-only under current contract.
- A visual category does not automatically imply an attribute.
- Each individual item may grant at most 5% per supported attribute. Different equipped items may stack compatible attributes; there is no combined 5% loadout cap.
- Store ownership is permanent and separate from trial/permanent progression weapon entitlements and cosmetic asset IDs.
- Store items are non-transferable under current product rules.
- Store purchase deducts diamonds and grants permanent ownership as one atomic/recoverable backend operation.
- Both `top_up` and `tournament_reward` diamond buckets remain transferable. Store spending priority between buckets is **not decided**; no client-side priority or silent default may be introduced.
- No cash-out or conversion to money.

## 2. Authority boundaries

**Catalog service**
- Publishes signed/authenticated server catalog snapshots with revision, item ID, item type/category, availability, exact diamond price, approved attribute effects and asset references.
- Owns product activation/deactivation and price revisions.
- Client preview data is never authoritative.

**Identity service**
- Authenticates the session and derives internal player/account identity.
- The client cannot select the wallet owner or claim ownership.

**Store/Economy service**
- Resolves current catalog revision, item availability, server price, duplicate ownership, wallet balance and approved spend-bucket policy.
- Performs one idempotent atomic purchase transaction.
- Cannot trust client price, item effects, balance, ownership, item type or account ID.

**Inventory service**
- Exposes server-confirmed permanent ownership and inventory revision.
- Grants ownership only from a committed store transaction or another explicitly trusted reward source.
- Does not treat client UI state, asset IDs or local cache as ownership proof.

**Loadout/gameplay authority**
- Accepts equip requests only for owned, available, compatible items.
- Revalidates catalog and inventory on server. Client-side loadout resolver is display/consistency logic, not competitive authority.

## 3. Purchase request and catalog resolution

Client purchase intent contains only:
- bounded unique request/idempotency key;
- catalog item ID;
- optional expected catalog revision for stale-preview detection.

It must not contain account ID, price, diamond amount, wallet balance, spend bucket authority, ownership flag, bonus values, inventory contents, transaction ID, or grant flags.

On receipt, the backend:
1. Authenticates the session and derives the internal player ID.
2. Loads the active catalog entry and authoritative revision.
3. Rejects unknown, unavailable, expired, disabled, incompatible or stale items according to the published catalog policy.
4. Resolves exact price and approved item attributes from server catalog.
5. Checks permanent ownership and duplicate grants.
6. Applies only the explicitly approved spend-bucket selection policy. Until that policy is approved, purchases that require ambiguous bucket selection remain unavailable; do not silently spend TopUp first or tournament rewards first.
7. Validates sufficient balance in the selected bucket.
8. Computes a canonical payload hash for idempotency.

A changed item, revision, price, or request payload under the same idempotency key is a conflict, not a new purchase.

## 4. Atomic purchase and permanent ownership grant

The trusted backend transaction must bind these operations into one atomic commit or a rigorously recoverable transaction/outbox workflow:

1. Create or retrieve the idempotency transaction envelope.
2. Lock the player's selected wallet bucket and relevant inventory/ownership record in deterministic order.
3. Revalidate current price, availability, catalog revision, balance and duplicate ownership under lock.
4. Insert the store order with item ID, catalog revision, server-resolved price, spend bucket and transaction reference.
5. Append exactly one positive-amount debit ledger posting for the selected bucket with source `store_purchase`.
6. Update the matching wallet balance projection and revision.
7. Create permanent store ownership exactly once, tied to the committed order/transaction.
8. Advance transaction/order status to posted/fulfilled.
9. Insert a versioned outbox event in the same transaction.
10. Commit and only then return a successful purchase receipt plus updated wallet and inventory snapshots.

If any step fails, the economic transaction must roll back completely. If the system uses asynchronous fulfillment, the order remains visibly pending and cannot claim the item is owned until a deduplicated grant worker confirms the grant. The worker must use the original transaction/order ID as its idempotency reference.

No success screen, equip action or bonus activation is allowed before confirmed ownership.

## 5. Idempotency, concurrency and failure recovery

- Same authenticated player + operation + request key + same canonical payload returns the original outcome.
- Same key with different payload returns conflict.
- Simultaneous purchase requests for the same item cannot create duplicate ownership or double debit.
- Concurrent purchases competing for one balance cannot overspend.
- Duplicate ownership must be handled by a clear server rejection; no duplicate purchase compensation or duplicate item grant is invented.
- Timeout means outcome unknown. Client queries order status or retries with the same key; it must not create a fresh key automatically.
- Crash before commit leaves no debit/grant. Crash after commit returns the same durable receipt on retry.
- Outbox delivery is at-least-once; inventory consumers deduplicate by event/order/transaction ID.
- Reconciliation compares posted store debits, orders, permanent ownership grants and balance projections.
- A ledger posting is never edited or deleted. Refunds/reversals use compensating entries and a separate approved policy.

## 6. Inventory and catalog contract

The server inventory snapshot must preserve separate collections:
- `permanentlyOwnedCosmeticIds`;
- `permanentlyOwnedStoreItemIds` for permanent store catalog ownership, including AttributeEquipment;
- `weaponEntitlements` for progression grants with trial/permanent rules.

These ID families are not interchangeable. Missing ownership data fails closed. A trial weapon cannot be inserted into permanent store ownership.

Each store item ownership record should retain at least the internal player, catalog item ID, granting transaction/order reference, grant source, grant time and relevant catalog revision. The public client snapshot exposes only the fields needed for display/equip, not internal finance or security data.

Catalog updates do not rewrite historical purchase price or ownership provenance. An item made unavailable after purchase remains an owned historical entitlement, but equip/continued use follows an explicit revocation policy; do not silently delete ownership.

## 7. Attribute and fairness controls

- Server catalog defines whether an item is Cosmetic or AttributeEquipment.
- Cosmetic items must have an empty attribute effect list.
- AttributeEquipment is limited to the allowed categories and supported stats: MaxHealth, MovementSpeed, SprintDuration, ReloadSpeed, AimStability, RecoilControl and SwapSpeed.
- Each item/stat effect is bounded to 0–5%; duplicate same stat within one item is rejected.
- Compatible effects from different equipped items may stack without a combined 5% cap.
- The client cannot submit or alter bonus values.
- The final formula, additive/multiplicative stacking, rounding, baselines, total safety caps and slot conflict policy remain unapproved. Until approved and implemented server-side, attribute equipment must not affect competitive gameplay. Cosmetic purchases may proceed only if the store's other required controls are live.
- Preview totals are informational and must not be shown as active gameplay stats before server confirmation.

## 8. Refunds, corrections and unavailable items

- Refund/chargeback behavior for diamond-funded store purchases is a product decision requiring explicit policy.
- If an item has already been equipped or used, the system must not silently erase history or create a negative wallet balance.
- Any refund or entitlement revocation uses an audited compensating transaction and explicit ownership state transition.
- If diamonds from a purchase were sourced from either transferable bucket, preserve the original spend-bucket provenance in the ledger.
- Do not claw back unrelated player balances or transfer recipients without a separately approved and reviewed policy.
- Service outage must not result in a client-side optimistic grant. Display pending/unavailable and allow status recovery.

## 9. Proposed API boundaries (not deployed)

- `GET /v1/store/catalog`: authenticated/public catalog snapshot with revision and availability.
- `GET /v1/me/inventory`: authenticated server-derived inventory snapshot and revision.
- `POST /v1/store/purchases`: authenticated purchase intent; account and price are server-derived.
- `GET /v1/store/purchases/{orderId}`: authenticated status lookup restricted to the owner.
- `POST /v1/me/loadout/equip` and `POST /v1/me/loadout/unequip`: authenticated intent only; backend validates ownership, slot rules and catalog revision.

These are proposed boundaries, not existing endpoints. No generic client endpoint may credit a wallet, create ownership, or submit attribute effects.

## 10. Acceptance tests — NOT RUN

- [ ] Client cannot choose account ID, price, amount, spend bucket, ownership, item type or bonus effects.
- [ ] Catalog revision, availability and exact price are resolved server-side.
- [ ] Unknown, disabled, unavailable and stale catalog item requests fail safely.
- [ ] Unapproved spend-bucket priority does not silently default; purchase remains blocked until approved.
- [ ] Insufficient balance does not debit or grant.
- [ ] Purchase debit, order, ownership grant, balance projection, posted status and outbox commit atomically.
- [ ] Failure injection at each transaction step leaves no partial economic state.
- [ ] Same request/payload retry returns original receipt and does not double debit/grant.
- [ ] Same idempotency key with changed payload conflicts.
- [ ] Concurrent same-item purchase creates one permanent ownership grant.
- [ ] Concurrent purchases cannot overspend wallet bucket.
- [ ] Timeout/lost response is resolved by status lookup or same-key retry.
- [ ] Duplicate outbox delivery does not duplicate inventory ownership.
- [ ] Inventory response keeps cosmetic asset IDs, permanent store IDs and weapon entitlements separate.
- [ ] Missing ownership snapshot fails closed.
- [ ] Trial entitlement never becomes permanent store ownership.
- [ ] Cosmetic with gameplay bonus and unsupported AttributeEquipment category are rejected.
- [ ] Per-item effect above 5%, negative, duplicate, NaN/Infinity or unsupported stat is rejected.
- [ ] Compatible bonuses from different equipped items can stack; no invented combined 5% cap.
- [ ] Attribute equipment cannot affect competitive stats before formula/balance and server runtime approval.
- [ ] Equip request requires server-confirmed ownership and valid catalog revision.
- [ ] Refund/reversal preserves original ledger and has approved policy.
- [ ] Reconciliation detects order/ledger/ownership/balance mismatch.
- [ ] Unity compile, Play Mode, Android UI, backend integration and device tests are run before release.

All tests must use synthetic accounts and sandbox balances. No real-money TopUp or live purchase is required for this gate.

## 11. Open product and implementation decisions

- Which transferable wallet bucket is spent first, or whether user selection is offered.
- Final catalog products, IDs, prices, bundles, art and availability schedule.
- Whether/how attribute equipment affects competitive gameplay after balancing.
- Additive/multiplicative formula, rounding, baseline, total safety caps and slot conflicts.
- Duplicate ownership presentation/compensation policy.
- Refund, chargeback, revocation and recovery policy.
- Backend provider, database constraints/procedures, API authentication and outbox worker.
- Catalog/inventory schema migration and version compatibility.

Do not invent prices, items, balance formulas, slot rules, or spending priority.

## 12. Verified status

- [x] Existing store, purchase DTO, inventory snapshot, loadout and attribute contracts reviewed.
- [x] Existing economy schema draft and atomic transaction/idempotency requirements reviewed.
- [x] Purchase authority, atomic debit/grant, inventory ownership, retry, reconciliation and fairness design documented.
- [x] Master Bible and acceptance checklist updated.
- [ ] Store catalog API and live catalog implemented — not done.
- [ ] Purchase/status API and authenticated backend implemented — not done.
- [ ] Atomic store transaction and inventory ownership persistence implemented — not done.
- [ ] Outbox/grant worker and reconciliation implemented — not done.
- [ ] Spend-bucket policy and refund policy approved — not done.
- [ ] Attribute balance formula and competitive runtime approved/implemented — not done.
- [ ] Backend/security/concurrency/failure tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device tests — not run.
- [ ] Live store purchase enabled — not done.

**Gate 1.6 is a store purchase and inventory fulfillment design contract only. No live store transaction or item grant is being claimed.**


## Addendum — Customer Support store dispute boundary Gate 3.8

Support dapat membuka reconciliation case untuk missing item/order mismatch, tetapi Store Authority tetap memverifikasi order/price/idempotency dan Inventory Authority tetap pemilik entitlement. Agent tidak boleh grant/revoke item atau mengedit ownership secara lokal. Refund/revoke mengikuti approved policy dan audited compensating flow. Lihat `Docs/PLAYER_SUPPORT_CUSTOMER_SERVICE_ACCOUNT_APPEALS_DISPUTE_RESOLUTION_GATE_3_8.md`. Tidak ada store support runtime.


## Addendum — Profile cosmetic presentation boundary Gate 4.1

Store/Inventory Authority tetap satu-satunya sumber store cosmetic ownership. Profile Presentation hanya dapat equip item setelah server memverifikasi confirmed fulfillment, current ownership, catalog state dan slot compatibility. Pending payment, screenshot, client cache atau local asset ID tidak memberikan ownership. Refund/revocation mengikuti owning authority audited correction flow; profile layer tidak dapat grant/revoke item. Existing store items remain non-transferable. Lihat `Docs/PLAYER_PROFILE_CUSTOMIZATION_AVATAR_NAMEPLATE_FRAMES_SHOWCASE_GATE_4_1.md`. Tidak ada store/profile runtime integration.


## Addendum — Ranked reward item fulfillment Gate 4.7

Inventory Authority tetap satu-satunya pemilik item catalog, permanent ownership dan item grant/revoke. Ranked Season Reward Orchestrator hanya mengirim idempotent intent; Inventory memeriksa catalog revision, availability dan ownership serta mengembalikan durable receipt. Item yang retired/unavailable memerlukan fallback policy eksplisit; tidak boleh silent substitution. AttributeEquipment tidak boleh memberi competitive stat advantage melalui reward ini sebelum Gate 1.7 disetujui/diimplementasikan. Lihat `Docs/RANKED_SEASON_COMPETITIVE_MILESTONE_REWARDS_DISTRIBUTION_INTEGRITY_GATE_4_7.md`. Tidak ada inventory reward runtime.


## Addendum — Store/TopUp and tournament monetization separation Gate 5.8

Store purchases and Google Play TopUp remain separate from tournament sponsorship, advertising and event registration. No external sponsor payment or tournament fee may masquerade as a Google Play purchase or grant TopUp diamonds. Payment verification, refunds and chargebacks follow their owning provider/Wallet contracts; no client callback can fulfill a purchase.
