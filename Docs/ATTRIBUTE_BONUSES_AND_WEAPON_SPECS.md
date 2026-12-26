# Attribute Bonuses and Weapon Specifications

## Character equipment bonuses
Equipped attributes may improve one supported character capability by up to 5 percent per attribute. Supported capability keys are maximum health, movement speed, sprint duration, reload speed, aim stability, recoil control, and weapon swap speed.

Each item bonus is server-authored and must be between 0 and 5 percent. Bonuses that affect the same capability are capped at 5 percent combined across the entire loadout. This prevents equipping several items with the same bonus from multiplying the advantage.

The bonus model is separate from cosmetic ownership and visual loadout data. A store purchase must never be allowed to submit or choose its own bonus values. The trusted catalog/server assigns and validates bonuses.

## Weapon-specific specifications
Every weapon has its own baseline specification:
- Base damage
- Rounds per minute
- Magazine capacity
- Reload duration
- Effective range
- Recoil rating

The values must be authored from the game's approved weapon balance sheet for that specific weapon. No universal weapon stat values are invented in this model. A weapon skin does not change the weapon's baseline specification.

Weapon attachments or weapon-specific attributes may modify only compatible statistics, with a maximum 5 percent improvement per attribute and a 5 percent combined cap per statistic. Magazine capacity and other discrete values require explicit per-weapon rules; percentage math must not create fractional rounds.

## Balance and fairness
- Bonuses must be visible in the item preview and loadout comparison.
- Ranked/competitive modes may use normalized stats or disable attribute bonuses if playtesting shows a pay-to-win advantage.
- Server validation is authoritative; client-side values are display-only.
- Never trust client-submitted bonus values or modified weapon specifications.

## Not implemented yet
These files define data contracts and validation only. They do not connect bonuses to the character controller, weapon firing/reload code, Store UI, preview renderer, matchmaking rules, or a backend. Real weapon values still need to be entered into a reviewed game balance catalog. No Unity compile, playtest, or Android build has been run.
