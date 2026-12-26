# Cosmetic Loadout and Equip Validation

## Purpose
The cosmetic loadout stores the player's selected appearance items. It is separate from weapon entitlements and does not grant combat advantages.

## Slots
- Character outfit
- Headgear
- Backpack
- Gloves
- Footwear
- Weapon skin
- Emote
- Player banner

Each slot stores a `cosmeticAssetId`, not a store `itemId`. Empty values mean the default appearance for that slot.

## Validation
`NusantaraCosmeticLoadout.TryValidate` checks:
1. Inventory and catalog snapshots pass their own validation.
2. Every selected asset is listed in permanently owned cosmetic IDs.
3. Every selected asset exists in the catalog.
4. The catalog category matches the slot.
5. An asset ID must resolve to only one catalog entry.

A failed check rejects the complete loadout snapshot. The server must repeat these checks before saving or applying a loadout; client validation is not a security boundary.

## Store and gameplay policy
Cosmetics remain visual-only. Outfit, headgear, backpack, gloves, footwear, weapon skins, emotes, and banners must not change damage, health, armor, movement speed, accuracy, recoil, reload time, hitbox size, or other competitive stats.

## Not implemented yet
This commit adds a data/validation model only. It does not create a store screen, character preview, 3D avatar renderer, equip buttons, persistence, network endpoint, or server authorization. Those require Unity scene/UI wiring and a trusted backend. No Unity build or device test has been run.
