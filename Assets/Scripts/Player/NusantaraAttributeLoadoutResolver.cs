using System.Collections.Generic;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Builds a validated aggregate of catalog-authored bonuses from the
    /// currently equipped, owned attribute equipment snapshot.
    /// This returns percentage contributions only. It intentionally does not
    /// apply baseline, rounding, additive/multiplicative formulas, or gameplay
    /// controller changes until those balance rules are approved.
    /// </summary>
    public static class NusantaraAttributeLoadoutResolver
    {
        public static bool TryResolve(
            NusantaraAttributeEquipmentLoadout loadout,
            NusantaraPlayerInventorySnapshot inventory,
            NusantaraStoreCatalogSnapshot catalog,
            out NusantaraAttributeBonusSet resolvedBonuses,
            out string errorCode)
        {
            resolvedBonuses = null;
            errorCode = null;

            if (loadout == null ||
                !loadout.TryValidate(inventory, catalog, out errorCode))
            {
                if (string.IsNullOrEmpty(errorCode))
                    errorCode = "attribute_loadout_invalid";
                return false;
            }

            var aggregate = new NusantaraAttributeBonusSet();
            aggregate.bonuses = new List<NusantaraAttributeBonus>();

            for (int i = 0; i < loadout.equippedStoreItemIds.Count; i++)
            {
                string equippedItemId = loadout.equippedStoreItemIds[i];
                NusantaraStoreItem item = FindItem(catalog, equippedItemId);
                if (item == null)
                {
                    errorCode = "attribute_loadout_catalog_item_missing";
                    return false;
                }

                for (int j = 0; j < item.attributeBonuses.Count; j++)
                {
                    NusantaraAttributeBonus source = item.attributeBonuses[j];
                    aggregate.bonuses.Add(new NusantaraAttributeBonus
                    {
                        sourceItemId = source.sourceItemId,
                        stat = source.stat,
                        bonusPercent = source.bonusPercent
                    });
                }
            }

            if (!aggregate.TryValidate(out errorCode))
            {
                resolvedBonuses = null;
                return false;
            }

            resolvedBonuses = aggregate;
            return true;
        }

        private static NusantaraStoreItem FindItem(
            NusantaraStoreCatalogSnapshot catalog,
            string itemId)
        {
            if (catalog == null || catalog.items == null)
                return null;

            for (int i = 0; i < catalog.items.Count; i++)
            {
                NusantaraStoreItem item = catalog.items[i];
                if (item != null && item.itemId == itemId)
                    return item;
            }

            return null;
        }
    }
}
