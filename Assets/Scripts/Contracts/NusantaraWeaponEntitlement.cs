using System;
using System.Globalization;

namespace NusantaraFPS.Player
{
    public enum NusantaraWeaponOwnershipType
    {
        Trial = 0,
        Permanent = 1
    }

    /// <summary>
    /// Server-issued weapon entitlement. A client may display this record but
    /// must never create, extend, or convert an entitlement locally.
    /// </summary>
    [Serializable]
    public sealed class NusantaraWeaponEntitlement
    {
        public string grantId;
        public string playerId;
        public string weaponId;
        public int sourceTier;
        public NusantaraWeaponOwnershipType ownershipType;
        public string grantedAtUtc;
        public string expiresAtUtc;

        public bool IsValid(out string errorCode)
        {
            errorCode = null;

            if (!IsIdentifier(grantId) || !IsIdentifier(playerId) ||
                !IsIdentifier(weaponId))
            {
                errorCode = "weapon_entitlement_identifier_invalid";
                return false;
            }

            NusantaraProgressionTier tier =
                NusantaraProgressionCatalog.GetTier(sourceTier);
            if (tier == null)
            {
                errorCode = "weapon_entitlement_tier_invalid";
                return false;
            }

            DateTime grantedAt;
            if (!TryParseUtc(grantedAtUtc, out grantedAt))
            {
                errorCode = "weapon_entitlement_grant_time_invalid";
                return false;
            }

            DateTime expiresAt;
            if (ownershipType == NusantaraWeaponOwnershipType.Trial)
            {
                if (tier.rewardDuration != NusantaraWeaponRewardDuration.TrialThreeDays ||
                    !TryParseUtc(expiresAtUtc, out expiresAt) ||
                    expiresAt != grantedAt.AddHours(72))
                {
                    errorCode = "weapon_entitlement_trial_expiry_invalid";
                    return false;
                }
            }
            else if (ownershipType == NusantaraWeaponOwnershipType.Permanent)
            {
                if (tier.rewardDuration != NusantaraWeaponRewardDuration.Permanent ||
                    !string.IsNullOrEmpty(expiresAtUtc))
                {
                    errorCode = "weapon_entitlement_permanent_expiry_invalid";
                    return false;
                }
            }
            else
            {
                errorCode = "weapon_entitlement_type_invalid";
                return false;
            }

            return true;
        }

        public bool IsActiveAtUtc(DateTime utcNow)
        {
            if (!IsValid(out _) || utcNow.Kind != DateTimeKind.Utc)
                return false;

            if (ownershipType == NusantaraWeaponOwnershipType.Permanent)
                return true;

            DateTime expiresAt;
            return TryParseUtc(expiresAtUtc, out expiresAt) && utcNow < expiresAt;
        }

        private static bool TryParseUtc(string value, out DateTime parsed)
        {
            parsed = default(DateTime);
            DateTime result;
            if (!DateTime.TryParse(
                    value,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out result) ||
                result.Kind != DateTimeKind.Utc)
                return false;

            parsed = result;
            return true;
        }

        private static bool IsIdentifier(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 80)
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!((c >= 'A' && c <= 'Z') ||
                      (c >= 'a' && c <= 'z') ||
                      (c >= '0' && c <= '9') ||
                      c == '_' || c == '-'))
                    return false;
            }

            return true;
        }
    }
}
