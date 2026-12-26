using System;
using System.Collections.Generic;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Server-provided inventory snapshot. Weapon entitlements and cosmetic
    /// ownership are separate so a timed trial cannot appear as permanent.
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

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (string.IsNullOrWhiteSpace(playerId) || playerId.Length > 80)
            {
                errorCode = "inventory_player_id_invalid";
                return false;
            }

            if (weaponEntitlements == null || permanentlyOwnedCosmeticIds == null ||
                weaponEntitlements.Count > 500 || permanentlyOwnedCosmeticIds.Count > 500)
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

            for (int i = 0; i < permanentlyOwnedCosmeticIds.Count; i++)
            {
                string cosmeticId = permanentlyOwnedCosmeticIds[i];
                if (string.IsNullOrWhiteSpace(cosmeticId) || cosmeticId.Length > 80)
                {
                    errorCode = "inventory_cosmetic_id_invalid";
                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(permanentlyOwnedCosmeticIds[j], cosmeticId, StringComparison.Ordinal))
                    {
                        errorCode = "inventory_duplicate_cosmetic_id";
                        return false;
                    }
                }
            }

            return true;
        }

        public bool OwnsCosmetic(string cosmeticId)
        {
            if (string.IsNullOrWhiteSpace(cosmeticId) ||
                permanentlyOwnedCosmeticIds == null)
                return false;

            return permanentlyOwnedCosmeticIds.Contains(cosmeticId);
        }
    }
}
