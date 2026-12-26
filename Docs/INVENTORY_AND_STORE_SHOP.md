# NusantaraFPS Inventory and Store Shop

## Inventory

The player inventory is a server-provided snapshot. It separates:
- Weapon entitlements earned from progression (trial or permanent).
- Permanently owned cosmetic item IDs purchased from the store.

A trial weapon remains a timed entitlement and must not be added to permanent ownership. The inventory display should show weapon name, source tier, trial/permanent status, and expiry for trials. Remaining time is calculated from trusted server time; the device clock is not authoritative.

## Store categories

The first store catalog supports cosmetic-only categories:
1. Weapon skins
2. Character outfits
3. Headgear
4. Backpacks
5. Gloves
6. Footwear
7. Emotes
8. Player banners

These are visual customization items. They must not increase damage, health, armor, movement speed, accuracy, recoil control, or other competitive gameplay statistics. This avoids pay-to-win advantages.

## Store currency and purchase rules

- Store display prices are expressed in diamonds, but the server is authoritative for current price and availability.
- The server verifies the authenticated account, item availability, current diamond balance, and duplicate ownership.
- Purchase request IDs are idempotency keys. A retry returns the original transaction result and must not charge twice.
- A successful purchase deducts diamonds and grants permanent cosmetic ownership in one atomic server transaction.
- A client-side button press is not proof of purchase. Show success only after the server confirms and returns the updated wallet/inventory.
- Store items are not transferable unless a future explicit product rule and backend workflow are designed.
- No cash-out or conversion to real money.

## Inventory and store screen layout

### Inventory
- Tabs: Weapons, Character, Equipment, Emotes, Banners.
- Weapons: show permanent weapons separately from trial weapons, with expiry countdown for trials.
- Character/equipment: show owned cosmetics and an Equip action.
- Empty states: explain how to earn or obtain items without implying the item has already been granted.

### Store
- Category filters matching the catalog categories above.
- Each item card: preview image, item name, diamond price, ownership/availability state.
- Purchase confirmation: item name, exact diamond price, and resulting balance after server confirmation.
- If wallet or store service is unavailable, disable purchasing and show a clear unavailable state.
- Never display invented catalog items or prices as live inventory. Placeholder catalog art and prices must be labeled as previews until the backend publishes a catalog.

## Relationship to progression rewards

- Progression tiers 1–16: random weapon trial entitlement for 72 hours.
- Progression tiers 17–21: random permanent weapon entitlement.
- Store cosmetics are separate from progression weapon rewards.
- The store must not sell the same entitlement as a way to bypass campaign requirements unless a separate explicit design decision is made.

## Implementation status

The accompanying C# files define inventory/catalog DTOs and validation only. They do not create Unity UI, equip cosmetics, contact a backend, debit diamonds, process Google Play Billing, or publish a live store catalog. No live prices or products have been configured. These files have not been compiled or tested in Unity.
