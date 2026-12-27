using System;
using System.Collections.Generic;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Server-snapshot representation of equipped attribute equipment.
    /// This validates ownership and catalog identity only; it deliberately
    /// does not calculate final gameplay stats until balance formulas are approved.
    /// </summary>
    [Serializable]
    public sealed class NusantaraAttributeEquipmentLoadout
    {
        public List<string> equippedStoreItemIds = new List<string>();

        public bool TryValidate(
            NusantaraPlayerInventorySnapshot inventory,
            NusantaraStoreCatalogSnapshot catalog,
            out string errorCode)
        {
            errorCode = null;
            if (inventory == null || catalog == null ||
                !inventory.TryValidate(out _) || !catalog.TryValidate(out _) ||
                equippedStoreItemIds == null || equippedStoreItemIds.Count > 5)
            {
                errorCode = "attribute_loadout_source_or_collection_invalid";
                return false;
            }

            var usedCategories = new HashSet<NusantaraStoreCategory>();
            var usedItemIds = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < equippedStoreItemIds.Count; i++)
            {
                string itemId = equippedStoreItemIds[i];
                if (string.IsNullOrWhiteSpace(itemId) || itemId.Length > 80 ||
                    !usedItemIds.Add(itemId))
                {
                    errorCode = "attribute_loadout_item_id_invalid_or_duplicate";
                    return false;
                }

                if (!inventory.OwnsStoreItem(itemId))
                {
                    errorCode = "attribute_loadout_item_not_owned";
                    return false;
                }

                NusantaraStoreItem match = null;
                for (int j = 0; j < catalog.items.Count; j++)
                {
                    NusantaraStoreItem candidate = catalog.items[j];
                    if (!string.Equals(candidate.itemId, itemId, StringComparison.Ordinal))
                        continue;

                    match = candidate;
                    break;
                }

                if (match == null || !match.isAvailable ||
                    match.itemType != NusantaraStoreItemType.AttributeEquipment ||
                    !CanEquipAttributeCategory(match.category) ||
                    match.attributeBonuses == null || match.attributeBonuses.Count == 0 ||
                    !usedCategories.Add(match.category))
                {
                    errorCode = "attribute_loadout_catalog_item_invalid_or_slot_conflict";
                    return false;
                }

                for (int j = 0; j < match.attributeBonuses.Count; j++)
                {
                    NusantaraAttributeBonus bonus = match.attributeBonuses[j];
                    if (bonus == null || !bonus.TryValidate(out _) ||
                        !string.Equals(bonus.sourceItemId, match.itemId, StringComparison.Ordinal))
                    {
                        errorCode = "attribute_loadout_bonus_invalid";
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool CanEquipAttributeCategory(NusantaraStoreCategory category)
        {
            return category == NusantaraStoreCategory.CharacterOutfit ||
                   category == NusantaraStoreCategory.Headgear ||
                   category == NusantaraStoreCategory.Backpack ||
                   category == NusantaraStoreCategory.Gloves ||
                   category == NusantaraStoreCategory.Footwear;
        }
    }
}
