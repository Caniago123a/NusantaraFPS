# Attribute Bonuses and Weapon Specifications

## Character equipment bonuses
Each individual equipped attribute item may improve its assigned capability by up to 5 percent. The 5 percent limit is per item, not a combined loadout cap. Bonuses from different equipped items that affect the same capability are added together without a shared 5 percent cap.

Example: three different equipped items that each provide +5% movement speed produce +15% movement speed in total. Each item's own bonus must still be between 0 and 5 percent.

Supported capability keys are maximum health, movement speed, sprint duration, reload speed, aim stability, recoil control, and weapon swap speed. The server-authored catalog assigns each item its bonus. A client or store purchase request must never be allowed to invent or modify bonus values.

## Weapon-specific specifications
Every weapon has its own baseline specification:
- Base damage
- Rounds per minute
- Magazine capacity
- Reload duration
- Effective range
- Recoil rating

Values must come from the approved balance sheet for that specific weapon. No universal weapon stat values are invented in this model. A weapon skin does not change the weapon's baseline specification.

Weapon attachments or weapon-specific attribute items may modify only compatible statistics. The maximum improvement is 5 percent per individual attachment/item; bonuses from different equipped items stack and are not subject to a shared 5 percent cap. Magazine capacity and other discrete values require explicit per-weapon rules; percentage math must not create fractional rounds. A weapon cannot receive a bonus to a statistic it does not support.

## Balance and fairness
- Show each item's bonus and the resulting total in the item preview and loadout comparison.
- Apply the same published rules consistently across modes. Competitive balancing can be adjusted later through explicit game rules and playtesting, not by silently changing the per-item cap.
- Server validation is authoritative; client-side values are display-only.
- Never trust client-submitted bonus values or modified weapon specifications.

## Not implemented yet
These files define data contracts and validation only. They do not connect bonuses to the character controller, weapon firing/reload code, Store UI, preview renderer, matchmaking rules, or a backend. Real weapon values still need to be entered into a reviewed game balance catalog. No Unity compile, playtest, or Android build has been run.
