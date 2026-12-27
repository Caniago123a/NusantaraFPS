# NusantaraFPS Inventory and Store Shop

## Inventory

The player inventory is a server-provided snapshot. It separates:
- Weapon entitlements earned from progression (trial or permanent).
- Permanently owned store item IDs.

A trial weapon remains a timed entitlement and must not be added to permanent ownership. The inventory display should show weapon name, source tier, trial/permanent status, and expiry for trials. Remaining time is calculated from trusted server time; the device clock is not authoritative.

## Store categories

The store catalog supports:
1. Weapon skins
2. Character outfits
3. Headgear
4. Backpacks
5. Gloves
6. Footwear
7. Emotes
8. Player banners

Every catalog entry must declare its item type:
- **Cosmetic**: visual-only. It cannot change health, movement, reload, aim, recoil, weapon handling, or other gameplay statistics.
- **AttributeEquipment**: may carry only the explicit attribute effects assigned to that item in the server-authored catalog.

The visual category alone never implies an attribute. For example, footwear does not automatically grant movement speed and a backpack does not automatically grant capacity. The exact mapping and values must be deliberately approved in the item catalog. Weapon skins, emotes, and banners remain cosmetic-only in this contract.

## Attribute limits

- Maximum **5% per attribute on each individual item**.
- Multiple different attributes may be assigned to one item, each with its own per-item 5% limit.
- Two or more equipped items may stack when they affect the same compatible attribute; there is no combined 5% loadout cap.
- Effects on different attributes are calculated separately and never mixed together.
- An item cannot list the same attribute more than once.
- Cosmetic items must have no gameplay attribute effects.
- Store clients display catalog effects but cannot submit or change them during purchase.

## Store currency and purchase rules

- Store display prices are expressed in diamonds, but the server is authoritative for current price and availability.
- The server verifies the authenticated account, item availability, current diamond balance, and duplicate ownership.
- Purchase request IDs are idempotency keys. A retry returns the original transaction result and must not charge twice.
- A successful purchase deducts diamonds and grants permanent ownership in one atomic server transaction.
- A client-side button press is not proof of purchase. Show success only after the server confirms and returns the updated wallet/inventory.
- Store items are not transferable unless a future explicit product rule and backend workflow are designed.
- No cash-out or conversion to real money.

## Inventory and store screen layout

### Inventory
- Tabs: Weapons, Character, Equipment, Emotes, Banners.
- Weapons: show permanent weapons separately from trial weapons, with expiry countdown for trials.
- Character/equipment: show owned cosmetics and attribute equipment, their assigned effects, and an Equip action.
- Empty states: explain how to earn or obtain items without implying the item has already been granted.

### Store
- Category filters matching the catalog categories above.
- Each item card: preview image, item name, item type, exact assigned effects (if any), diamond price, ownership/availability state.
- Purchase confirmation: item name, item type, exact assigned effects, exact diamond price, and resulting balance after server confirmation.
- If wallet or store service is unavailable, disable purchasing and show a clear unavailable state.
- Never display invented catalog items or prices as live inventory. Placeholder catalog art and prices must be labeled as previews until the backend publishes a catalog.

## Relationship to progression rewards

- Progression tiers 1–16: random weapon trial entitlement for 72 hours.
- Progression tiers 17–21: random permanent weapon entitlement.
- Store items are separate from progression weapon rewards.
- The store must not sell the same entitlement as a way to bypass campaign requirements unless a separate explicit design decision is made.

## Implementation status

The accompanying C# files define inventory/catalog DTOs and validation only. They do not create Unity UI, equip attribute equipment, contact a backend, debit diamonds, process Google Play Billing, or publish a live store catalog. No live prices or products have been configured. These files have not been compiled or tested in Unity.


## Permanent ownership and equipment loadout validation

The inventory snapshot separates:
- `permanentlyOwnedCosmeticIds`: owned cosmetic asset IDs used by the cosmetic-only loadout.
- `permanentlyOwnedStoreItemIds`: owned permanent store catalog item IDs, including attribute equipment.
- `weaponEntitlements`: weapon grants with their own trial/permanent entitlement rules.

These identifiers are not interchangeable. A cosmetic asset ID must not be treated as proof of owning an attribute-equipment catalog item. A trial weapon must not be inserted into either permanent store ownership list.

The client-side `NusantaraAttributeEquipmentLoadout` contract validates that each equipped catalog item is permanently owned, available, classified as AttributeEquipment, belongs to an allowed equipment category, has valid server-authored bonuses, and does not conflict with another item in the same category. It validates a snapshot; it does not replace backend ownership checks or implement the final stat formula.

The cosmetic loadout now rejects catalog entries that are not Cosmetic, are unavailable, or do not match the expected category.

**Migration requirement:** the backend inventory response must publish the new `permanentlyOwnedStoreItemIds` collection and a compatible schema/revision. Existing backend payloads and purchase-result snapshots must be migrated before this client contract can be used in production. Missing ownership data must fail closed; it must never imply ownership.

## Current source additions

- `Assets/Scripts/Player/NusantaraPlayerInventorySnapshot.cs`: separate permanent store item ownership from cosmetic asset ownership.
- `Assets/Scripts/Player/NusantaraAttributeEquipmentLoadout.cs`: validates equipped attribute equipment against inventory and catalog snapshots.
- `Assets/Scripts/Player/NusantaraCosmeticLoadout.cs`: enforces cosmetic type, category, and availability for cosmetic slots.

These source changes have not been compiled or tested in Unity. Backend schema migration, server equip endpoint, runtime stat application, UI, and Android tests remain outstanding.


## Purchase DTO validation foundation

- `NusantaraStorePurchaseRequest.TryValidate` accepts only a bounded request ID and item ID. The client request contains no account ID, price, diamond balance, ownership flag, or attribute values.
- `NusantaraStorePurchaseResult.TryValidate` checks response shape: a successful result must include a transaction ID, nonnegative remaining balance, no error code, and a structurally valid updated inventory snapshot. A rejected result must include an error code.
- These checks validate data shape only. They do not authenticate a server, prove payment, debit a wallet, grant ownership, or prevent replay by themselves.
- The trusted backend must still authenticate the account from session context, load the live catalog and wallet, verify availability and duplicate ownership, enforce request idempotency, and commit wallet deduction plus permanent ownership atomically.
- A caller must not grant an item or display purchase success until an authenticated store service returns a valid accepted result.


## Diamond wallet buckets and transaction history

- The wallet snapshot keeps `purchasedDiamondBalance` and `tournamentPrizeDiamondBalance` as separate nonnegative balances. A combined display total may be calculated only when the sum does not overflow; the separate source balances must remain available to the trusted service.
- Diamonds obtained through TopUp are credited to the Purchased bucket and **are transferable** to another player.
- Diamonds awarded by an official tournament are credited to the TournamentPrize bucket. This bucket is transferable too; it is not the exclusive source for transfers.
- A player-to-player diamond transfer may use diamonds from either Purchased or TournamentPrize balance. The backend must preserve each diamond's original provenance while atomically debiting the sender and crediting the recipient. It must validate sender, recipient, amount, limits, and idempotency; a client request is never proof of transfer.
- Store purchase ledger entries are debits. Which bucket is consumed first when buying an item is intentionally **not decided**; the backend must not silently assume a spending priority until the product rule is approved.
- Ledger entries carry a unique transaction ID, UTC timestamp, bucket, source, direction, positive amount, and counterparty ID for player-to-player transfers. The client validates response shape and duplicate IDs but treats the authenticated backend as the source of truth.
- These DTOs do not implement a wallet database, Google Play Billing verification, top-up fulfillment, transfer UI, fraud controls, rate limits, or live transaction endpoints. Never award diamonds from a client-submitted match result or local practice match.


## Player-to-player diamond transfer request/response contract

- New client-intent DTO: `NusantaraDiamondTransferRequest`. It contains only a request ID, recipient public player ID, source/provenance bucket, and positive amount.
- The request deliberately contains no sender ID, account ID, wallet balance, transaction ID, or authority flags. The backend must resolve the sender from the authenticated session.
- Either `Purchased` or `TournamentPrize` may be selected. Both are transferable; the bucket only preserves the diamond's origin for audit.
- `NusantaraDiamondTransferResult` validates response shape. An accepted response requires a transaction ID and a valid updated sender wallet; a rejected response requires an error code. This DTO does not prove that the service is trusted or that a transfer occurred.
- The backend must validate recipient existence/status, self-transfer policy, amount and available balance in the selected bucket, transfer limits, fraud/risk controls, idempotency, and atomic sender-debit/recipient-credit with provenance preserved. The precise limits and any fees remain product decisions, not client constants.
- No transfer endpoint, database transaction, anti-fraud service, UI, or live player-to-player transfer is implemented by these DTOs.
