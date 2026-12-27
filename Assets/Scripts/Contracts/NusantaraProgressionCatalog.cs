using System;

namespace NusantaraFPS.Player
{
    public enum NusantaraProgressionTierType
    {
        Rank = 0,
        Commendation = 1
    }

    public enum NusantaraWeaponRewardDuration
    {
        TrialThreeDays = 0,
        Permanent = 1
    }

    /// <summary>
    /// Static progression tier definition. Weapon selection and reward grants
    /// must be performed and persisted by a trusted backend.
    /// </summary>
    [Serializable]
    public sealed class NusantaraProgressionTier
    {
        public int tierNumber;
        public string tierId;
        public string displayName;
        public NusantaraProgressionTierType tierType;
        public NusantaraWeaponRewardDuration rewardDuration;

        public NusantaraProgressionTier(
            int tierNumber,
            string tierId,
            string displayName,
            NusantaraProgressionTierType tierType,
            NusantaraWeaponRewardDuration rewardDuration)
        {
            this.tierNumber = tierNumber;
            this.tierId = tierId;
            this.displayName = displayName;
            this.tierType = tierType;
            this.rewardDuration = rewardDuration;
        }
    }

    /// <summary>
    /// Campaign completion snapshot. Each of the three connected story routes
    /// is required before rank progression rewards can be claimed.
    /// Values must be issued by the trusted backend.
    /// </summary>
    [Serializable]
    public sealed class NusantaraCampaignCompletion
    {
        public bool tniCampaignCompleted;
        public bool polriCampaignCompleted;
        public bool pemberontakCampaignCompleted;

        public bool AllRoutesCompleted
        {
            get
            {
                return tniCampaignCompleted &&
                       polriCampaignCompleted &&
                       pemberontakCampaignCompleted;
            }
        }
    }

    public static class NusantaraProgressionCatalog
    {
        public const int RankTierCount = 16;
        public const int CommendationTierCount = 5;
        public const int TotalTierCount = RankTierCount + CommendationTierCount;

        private static readonly NusantaraProgressionTier[] Tiers =
        {
            new NusantaraProgressionTier(1, "rank_01", "Rekrut", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(2, "rank_02", "Prajurit Muda", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(3, "rank_03", "Prajurit", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(4, "rank_04", "Prajurit Kepala", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(5, "rank_05", "Kopral", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(6, "rank_06", "Sersan", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(7, "rank_07", "Sersan Kepala", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(8, "rank_08", "Sersan Mayor", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(9, "rank_09", "Letnan", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(10, "rank_10", "Letnan Satu", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(11, "rank_11", "Kapten", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(12, "rank_12", "Mayor", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(13, "rank_13", "Letnan Kolonel", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(14, "rank_14", "Kolonel", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(15, "rank_15", "Perwira Tinggi", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(16, "rank_16", "Puncak Pangkat", NusantaraProgressionTierType.Rank, NusantaraWeaponRewardDuration.TrialThreeDays),
            new NusantaraProgressionTier(17, "award_01", "Penghargaan I", NusantaraProgressionTierType.Commendation, NusantaraWeaponRewardDuration.Permanent),
            new NusantaraProgressionTier(18, "award_02", "Penghargaan II", NusantaraProgressionTierType.Commendation, NusantaraWeaponRewardDuration.Permanent),
            new NusantaraProgressionTier(19, "award_03", "Penghargaan III", NusantaraProgressionTierType.Commendation, NusantaraWeaponRewardDuration.Permanent),
            new NusantaraProgressionTier(20, "award_04", "Penghargaan IV", NusantaraProgressionTierType.Commendation, NusantaraWeaponRewardDuration.Permanent),
            new NusantaraProgressionTier(21, "award_05", "Penghargaan V", NusantaraProgressionTierType.Commendation, NusantaraWeaponRewardDuration.Permanent)
        };

        public static NusantaraProgressionTier GetTier(int tierNumber)
        {
            if (tierNumber < 1 || tierNumber > TotalTierCount)
                return null;

            return Tiers[tierNumber - 1];
        }

        public static bool CanUnlockTier(
            int tierNumber,
            int currentTier,
            NusantaraCampaignCompletion campaign)
        {
            if (campaign == null || !campaign.AllRoutesCompleted)
                return false;

            if (tierNumber < 1 || tierNumber > TotalTierCount)
                return false;

            if (tierNumber == 1)
                return currentTier == 0;

            return currentTier == tierNumber - 1;
        }
    }
}
