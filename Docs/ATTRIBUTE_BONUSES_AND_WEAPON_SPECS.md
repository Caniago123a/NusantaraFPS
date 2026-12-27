# Attribute Bonuses and Weapon Specifications

## Equipment attribute rules

A store entry must be explicitly classified as either:
- **Cosmetic**: appearance only; it has no gameplay attribute bonus.
- **AttributeEquipment**: equipment with one or more explicitly assigned gameplay attributes in the approved catalog.

The item's visual category (outfit, headgear, backpack, gloves, or footwear) does not by itself determine its gameplay effect. The catalog author must assign each effect deliberately. Do not assume, for example, that every shoe increases movement speed or every backpack increases capacity. No final item-to-stat mapping is pre-approved by this data contract.

Supported character capability keys are maximum health, movement speed, sprint duration, reload speed, aim stability, recoil control, and weapon swap speed. An item may define multiple different attributes, but it may not repeat the same attribute twice.

The maximum bonus is **5 percent per attribute on each individual item**. Bonuses from different equipped items stack only when they affect the same supported attribute. There is no combined 5 percent loadout cap. For example, two separate items each assigned +5% movement speed produce +10% movement speed; an unrelated reload-speed bonus does not increase movement speed.

The server-authored catalog assigns the item type, attribute keys, and bonus values. A client or purchase request must never invent or modify them. Cosmetic-only entries must have an empty attribute list.

## Weapon-specific specifications

Every weapon has its own baseline specification:
- Base damage
- Rounds per minute
- Magazine capacity
- Reload duration
- Effective range
- Recoil rating

Values must come from the approved balance sheet for that specific weapon. No universal weapon stat values are invented in this model. A weapon skin does not change the weapon's baseline specification.

Weapon attachments or weapon-specific attribute items may modify only compatible statistics. The maximum improvement is 5 percent per individual attachment/item and per assigned statistic; bonuses from different equipped items stack on the same compatible statistic without a shared 5 percent cap. Magazine capacity and other discrete values require explicit per-weapon rules; percentage math must not create fractional rounds. A weapon cannot receive a bonus to a statistic it does not support.

## Balance and fairness

- Show each item's assigned effects and the resulting total for each attribute in the item preview and loadout comparison.
- Apply the same published rules consistently across modes. Competitive balancing can be adjusted later through explicit game rules and playtesting, not by silently changing the per-item cap.
- Server validation is authoritative; client-side values are display-only.
- Never trust client-submitted bonus values or modified weapon specifications.

## Not implemented yet

These files define data contracts and validation only. They do not connect bonuses to the character controller, weapon firing/reload code, Store UI, preview renderer, matchmaking rules, or a backend. The final mapping of individual products to attributes, their values, and real weapon values still needs an approved balance catalog. No Unity compile, playtest, or Android build has been run.


## Runtime integration boundary — Gate 1.7

The existing attribute bonus and loadout code resolves catalog-authored percentage contributions only. It does not apply gameplay formulas to character or weapon controllers. Runtime activation requires a trusted match-locked equipment snapshot, approved per-stat baseline/formula/rounding/safety limits, and one authoritative calculator shared by health, movement, sprint and weapon systems. Respawn/reconnect/scene reload must not cumulatively apply bonuses. Positive percentages do not imply the same mathematical direction for every stat (for example, a reload-duration reduction needs an explicit rule). AttributeEquipment remains disabled for competitive gameplay until balance and fairness policy are approved.

Technical collection limits in current DTOs (500 equipped IDs, 64 aggregate bonus records, 8 effects per item and 1,000 catalog entries) are not product slot rules; align approved maxima and reject oversized requests early.

No Unity compile, Play Mode, runtime controller integration or Android tests are claimed.


## Match-locked authoritative combat boundary — Section 119

- Attribute/loadout DTO validation is not server authority. Match Authority must re-check canonical account ownership, catalog revision, entitlement state and slot compatibility before locking the match snapshot.
- Weapon baseline stats, ammo, reload, fire cadence, hit evaluation, damage and combat outcomes are server-owned. Client raycasts, serialized damage/fire-rate values, hit markers and local health changes are prototype/presentation only.
- The locked snapshot is immutable for the active match, including reconnect and respawn. Apply approved stat calculations once; never cumulatively reapply bonuses.
- Preserve 5% per attribute per individual item and existing compatibility rules. Cosmetics contribute zero gameplay effect. Formula direction, rounding, bounds and discrete-stat handling require explicit approval before runtime integration.
- See Section 119 audit and acceptance matrix. No runtime calculator, server, replication or network test is implemented by this documentation.
