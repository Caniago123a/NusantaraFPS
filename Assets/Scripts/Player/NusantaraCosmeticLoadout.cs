using System;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Cosmetic-only player loadout. Values are cosmeticAssetId values,
    /// not store item IDs. Ownership and category are checked against the
    /// latest server-provided inventory and catalog snapshots.
    /// </summary>
    [Serializable]
    public sealed class NusantaraCosmeticLoadout
    {
        public string characterOutfitAssetId;
        public string headgearAssetId;
        public string backpackAssetId;
        public string glovesAssetId;
        public string footwearAssetId;
        public string weaponSkinAssetId;
        public string emoteAssetId;
        public string playerBannerAssetId;

        public bool TryValidate(
            NusantaraPlayerInventorySnapshot inventory,
            NusantaraStoreCatalogSnapshot catalog,
            out string errorCode)
        {
            errorCode = null;
            if (inventory == null || catalog == null ||
                !inventory.TryValidate(out _) || !catalog.TryValidate(out _))
            {
                errorCode = "cosmetic_loadout_source_invalid";
                return false;
            }

            return ValidateSlot(characterOutfitAssetId, NusantaraStoreCategory.CharacterOutfit, inventory, catalog, out errorCode) &&
                   ValidateSlot(headgearAssetId, NusantaraStoreCategory.Headgear, inventory, catalog, out errorCode) &&
                   ValidateSlot(backpackAssetId, NusantaraStoreCategory.Backpack, inventory, catalog, out errorCode) &&
                   ValidateSlot(glovesAssetId, NusantaraStoreCategory.Gloves, inventory, catalog, out errorCode) &&
                   ValidateSlot(footwearAssetId, NusantaraStoreCategory.Footwear, inventory, catalog, out errorCode) &&
                   ValidateSlot(weaponSkinAssetId, NusantaraStoreCategory.WeaponSkin, inventory, catalog, out errorCode) &&
                   ValidateSlot(emoteAssetId, NusantaraStoreCategory.Emote, inventory, catalog, out errorCode) &&
                   ValidateSlot(playerBannerAssetId, NusantaraStoreCategory.PlayerBanner, inventory, catalog, out errorCode);
        }

        private static bool ValidateSlot(
            string assetId,
            NusantaraStoreCategory expectedCategory,
            NusantaraPlayerInventorySnapshot inventory,
            NusantaraStoreCatalogSnapshot catalog,
            out string errorCode)
        {
            errorCode = null;
            if (string.IsNullOrWhiteSpace(assetId))
                return true;

            if (!inventory.OwnsCosmetic(assetId))
            {
                errorCode = "cosmetic_loadout_item_not_owned";
                return false;
            }

            NusantaraStoreItem match = null;
            for (int i = 0; i < catalog.items.Count; i++)
            {
                NusantaraStoreItem item = catalog.items[i];
                if (!string.Equals(item.cosmeticAssetId, assetId, StringComparison.Ordinal))
                    continue;

                if (match != null)
                {
                    errorCode = "cosmetic_loadout_asset_ambiguous";
                    return false;
                }
                match = item;
            }

            if (match == null || match.category != expectedCategory ||
                match.itemType != NusantaraStoreItemType.Cosmetic || !match.isAvailable)
            {
                errorCode = "cosmetic_loadout_category_type_or_availability_mismatch";
                return false;
            }

            return true;
        }
    }
}
