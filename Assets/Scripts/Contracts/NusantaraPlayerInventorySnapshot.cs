using System;
using System.Collections.Generic;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Server-provided inventory snapshot. Timed weapon entitlements,
    /// cosmetic asset ownership, and permanent store item ownership remain
    /// separate so trials and equipment cannot be misrepresented.
    /// </summary>
    [Serializable]
    public sealed class NusantaraPlayerInventorySnapshot
    {
        public string playerId;
        public string revision;
        public List<NusantaraWeaponEntitlement> weaponEntitlements =
            new List<NusantaraWeaponEntitlement>();
        public List<string> permanentlyOwnedCosmeticIds =
            new List<string>();
        public List<string> permanentlyOwnedStoreItemIds =
            new List<string>();

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (string.IsNullOrWhiteSpace(playerId) || playerId.Length > 80)
            {
                errorCode = "inventory_player_id_invalid";
                return false;
            }

            if (weaponEntitlements == null || permanentlyOwnedCosmeticIds == null ||
                permanentlyOwnedStoreItemIds == null ||
                weaponEntitlements.Count > 500 || permanentlyOwnedCosmeticIds.Count > 500 ||
                permanentlyOwnedStoreItemIds.Count > 500)
            {
                errorCode = "inventory_collection_invalid";
                return false;
            }

            for (int i = 0; i < weaponEntitlements.Count; i++)
            {
                NusantaraWeaponEntitlement item = weaponEntitlements[i];
                if (item == null || !item.IsValid(out _) ||
                    !string.Equals(item.playerId, playerId, StringComparison.Ordinal))
                {
                    errorCode = "inventory_weapon_entitlement_invalid";
                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(weaponEntitlements[j].grantId, item.grantId, StringComparison.Ordinal))
                    {
                        errorCode = "inventory_duplicate_grant_id";
                        return false;
                    }
                }
            }

            if (!ValidateIdentifiers(permanentlyOwnedCosmeticIds, "inventory_cosmetic_id_invalid",
                    "inventory_duplicate_cosmetic_id", out errorCode))
                return false;

            if (!ValidateIdentifiers(permanentlyOwnedStoreItemIds, "inventory_store_item_id_invalid",
                    "inventory_duplicate_store_item_id", out errorCode))
                return false;

            return true;
        }

        public bool OwnsCosmetic(string cosmeticId)
        {
            return ContainsOrdinal(permanentlyOwnedCosmeticIds, cosmeticId);
        }

        public bool OwnsStoreItem(string itemId)
        {
            return ContainsOrdinal(permanentlyOwnedStoreItemIds, itemId);
        }

        private static bool ValidateIdentifiers(
            List<string> values,
            string invalidCode,
            string duplicateCode,
            out string errorCode)
        {
            errorCode = null;
            for (int i = 0; i < values.Count; i++)
            {
                string value = values[i];
                if (string.IsNullOrWhiteSpace(value) || value.Length > 80)
                {
                    errorCode = invalidCode;
                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(values[j], value, StringComparison.Ordinal))
                    {
                        errorCode = duplicateCode;
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool ContainsOrdinal(List<string> values, string value)
        {
            if (string.IsNullOrWhiteSpace(value) || values == null)
                return false;

            for (int i = 0; i < values.Count; i++)
            {
                if (string.Equals(values[i], value, StringComparison.Ordinal))
                    return true;
            }

            return false;
        }
    }
}