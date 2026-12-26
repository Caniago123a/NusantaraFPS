using System;
using System.Collections.Generic;
using NusantaraFPS.Player;

namespace NusantaraFPS.Economy
{
    public enum NusantaraStoreItemType
    {
        Cosmetic = 0,
        AttributeEquipment = 1
    }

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
        public NusantaraStoreItemType itemType;
        public List<NusantaraAttributeBonus> attributeBonuses = new List<NusantaraAttributeBonus>();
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

            if (!Enum.IsDefined(typeof(NusantaraStoreItemType), itemType))
            {
                errorCode = "store_item_type_invalid";
                return false;
            }

            if (attributeBonuses == null || attributeBonuses.Count > 8)
            {
                errorCode = "store_item_attribute_collection_invalid";
                return false;
            }

            bool categoryCanHaveAttributes =
                category == NusantaraStoreCategory.CharacterOutfit ||
                category == NusantaraStoreCategory.Headgear ||
                category == NusantaraStoreCategory.Backpack ||
                category == NusantaraStoreCategory.Gloves ||
                category == NusantaraStoreCategory.Footwear;

            if (itemType == NusantaraStoreItemType.Cosmetic && attributeBonuses.Count != 0)
            {
                errorCode = "cosmetic_item_cannot_have_attributes";
                return false;
            }

            if (itemType == NusantaraStoreItemType.AttributeEquipment &&
                (!categoryCanHaveAttributes || attributeBonuses.Count == 0))
            {
                errorCode = "attribute_equipment_category_or_effect_invalid";
                return false;
            }

            for (int i = 0; i < attributeBonuses.Count; i++)
            {
                NusantaraAttributeBonus bonus = attributeBonuses[i];
                if (bonus == null || !bonus.TryValidate(out _) ||
                    !string.Equals(bonus.sourceItemId, itemId, StringComparison.Ordinal))
                {
                    errorCode = "store_item_attribute_invalid";
                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (attributeBonuses[j].stat == bonus.stat)
                    {
                        errorCode = "store_item_attribute_stat_duplicate";
                        return false;
                    }
                }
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
