using System;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Baseline gameplay specification for one weapon. Values must come
    /// from the approved game weapon design, not from cosmetic store items.
    /// </summary>
    [Serializable]
    public sealed class NusantaraWeaponSpecification
    {
        public string weaponId;
        public float baseDamage;
        public float roundsPerMinute;
        public int magazineCapacity;
        public float reloadSeconds;
        public float effectiveRangeMeters;
        public float recoilRating;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (string.IsNullOrWhiteSpace(weaponId) || weaponId.Length > 80)
            {
                errorCode = "weapon_spec_id_invalid";
                return false;
            }

            if (!IsPositiveFinite(baseDamage) || !IsPositiveFinite(roundsPerMinute) ||
                magazineCapacity <= 0 || magazineCapacity > 500 ||
                !IsPositiveFinite(reloadSeconds) || !IsPositiveFinite(effectiveRangeMeters) ||
                !IsPositiveFinite(recoilRating))
            {
                errorCode = "weapon_spec_values_invalid";
                return false;
            }

            return true;
        }

        private static bool IsPositiveFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value) && value > 0f;
        }
    }
}
