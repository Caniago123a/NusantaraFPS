using System;
using System.Collections.Generic;

namespace NusantaraFPS.Player
{
    public enum NusantaraAttributeStat
    {
        MaxHealth = 0,
        MovementSpeed = 1,
        SprintDuration = 2,
        ReloadSpeed = 3,
        AimStability = 4,
        RecoilControl = 5,
        SwapSpeed = 6
    }

    /// <summary>
    /// One server-authored bonus on one owned equipment item.
    /// Percent is a positive improvement from 0 to 5 inclusive.
    /// </summary>
    [Serializable]
    public sealed class NusantaraAttributeBonus
    {
        public string sourceItemId;
        public NusantaraAttributeStat stat;
        public float bonusPercent;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (string.IsNullOrWhiteSpace(sourceItemId) || sourceItemId.Length > 80)
            {
                errorCode = "attribute_source_item_invalid";
                return false;
            }

            if (!Enum.IsDefined(typeof(NusantaraAttributeStat), stat))
            {
                errorCode = "attribute_stat_invalid";
                return false;
            }

            if (float.IsNaN(bonusPercent) || float.IsInfinity(bonusPercent) ||
                bonusPercent < 0f || bonusPercent > 5f)
            {
                errorCode = "attribute_bonus_out_of_range";
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Combined bonuses for an equipped loadout. Bonuses of the same stat
    /// are capped at 5 percent total to prevent stacking exploits.
    /// </summary>
    [Serializable]
    public sealed class NusantaraAttributeBonusSet
    {
        public List<NusantaraAttributeBonus> bonuses = new List<NusantaraAttributeBonus>();

        public bool TryGetTotalPercent(NusantaraAttributeStat stat, out float totalPercent)
        {
            totalPercent = 0f;
            if (bonuses == null || bonuses.Count > 64 ||
                !Enum.IsDefined(typeof(NusantaraAttributeStat), stat))
                return false;

            for (int i = 0; i < bonuses.Count; i++)
            {
                NusantaraAttributeBonus bonus = bonuses[i];
                if (bonus == null || !bonus.TryValidate(out _))
                    return false;

                if (bonus.stat == stat)
                    totalPercent += bonus.bonusPercent;
            }

            totalPercent = Math.Min(totalPercent, 5f);
            return true;
        }

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (bonuses == null || bonuses.Count > 64)
            {
                errorCode = "attribute_bonus_collection_invalid";
                return false;
            }

            for (int i = 0; i < bonuses.Count; i++)
            {
                NusantaraAttributeBonus current = bonuses[i];
                if (current == null || !current.TryValidate(out _))
                {
                    errorCode = "attribute_bonus_invalid";
                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(bonuses[j].sourceItemId, current.sourceItemId, StringComparison.Ordinal))
                    {
                        errorCode = "attribute_source_item_duplicate";
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
