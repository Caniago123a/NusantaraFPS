using System;
using System.Collections.Generic;

namespace NusantaraFPS.Economy
{
    public enum NusantaraStoreCategory
    {
        WeaponSkin = 0,
        CharacterOutfit = 1,
        Headgear = 2,
        Backpack = 3,
        Gloves = 4,
        Footwear = 5,
        Emote = 6,
        PlayerBanner = 7
    }

    /// <summary>
    /// Display/catalog entry. The server remains authoritative for price,
    /// availability, ownership, and purchase completion.
    /// </summary>
    [Serializable]
    public sealed class NusantaraStoreItem
    {
        public string itemId;
        public string displayName;
        public NusantaraStoreCategory category;
        public long diamondPrice;
        public bool isAvailable;
        public string cosmeticAssetId;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (!IsIdentifier(itemId) || !IsIdentifier(cosmeticAssetId))
            {
                errorCode = "store_item_identifier_invalid";
                return false;
            }

            if (string.IsNullOrWhiteSpace(displayName) || displayName.Length > 64)
            {
                errorCode = "store_item_name_invalid";
                return false;
            }

            if (diamondPrice <= 0)
            {
                errorCode = "store_item_price_invalid";
                return false;
            }

            if (!Enum.IsDefined(typeof(NusantaraStoreCategory), category))
            {
                errorCode = "store_item_category_invalid";
                return false;
            }

            return true;
        }

        private static bool IsIdentifier(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 80)
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ||
                      (c >= '0' && c <= '9') || c == '_' || c == '-'))
                    return false;
            }

            return true;
        }
    }

    [Serializable]
    public sealed class NusantaraStoreCatalogSnapshot
    {
        public string revision;
        public List<NusantaraStoreItem> items = new List<NusantaraStoreItem>();

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (items == null || items.Count > 1000)
            {
                errorCode = "store_catalog_items_invalid";
                return false;
            }

            for (int i = 0; i < items.Count; i++)
            {
                NusantaraStoreItem item = items[i];
                if (item == null || !item.TryValidate(out _))
                {
                    errorCode = "store_catalog_item_invalid";
                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(items[j].itemId, item.itemId, StringComparison.Ordinal))
                    {
                        errorCode = "store_catalog_duplicate_item";
                        return false;
                    }
                }
            }

            return true;
        }
    }

    [Serializable]
    public sealed class NusantaraStorePurchaseRequest
    {
        public string requestId;
        public string itemId;
    }

    [Serializable]
    public sealed class NusantaraStorePurchaseResult
    {
        public bool accepted;
        public string transactionId;
        public string errorCode;
        public long remainingDiamondBalance;
        public NusantaraPlayerInventorySnapshot updatedInventory;
    }
}
