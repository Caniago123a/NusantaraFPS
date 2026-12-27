using System;
using System.Collections.Generic;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Combined read-only profile payload for the player profile screen.
    /// All nested records and recent awards must be supplied by the trusted
    /// backend. This class validates consistency; it does not calculate or
    /// grant competitive results.
    /// </summary>
    [Serializable]
    public sealed class PlayerProfileSummary
    {
        public PlayerProfile profile;
        public PlayerCareerStatistics career;
        public PlayerTournamentProfile currentSeasonTournament;
        public CompetitiveSeason currentSeason;
        public List<PlayerAchievementHistoryEntry> recentAchievements =
            new List<PlayerAchievementHistoryEntry>();

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (profile == null || career == null)
            {
                errorCode = "profile_summary_required_data_missing";
                return false;
            }

            if (string.IsNullOrWhiteSpace(profile.playerId) ||
                !string.Equals(profile.playerId, career.playerId, StringComparison.Ordinal))
            {
                errorCode = "profile_summary_player_id_mismatch";
                return false;
            }

            if (!PlayerDisplayNameValidator.TryValidate(profile.displayName, out _) ||
                !profile.HasValidStatistics() ||
                !career.TryValidate(out _))
            {
                errorCode = "profile_summary_profile_invalid";
                return false;
            }

            if (profile.matchesPlayed != career.matchesPlayed ||
                profile.wins != career.wins ||
                profile.losses != career.losses ||
                profile.eliminations != career.eliminations ||
                profile.deaths != career.deaths)
            {
                errorCode = "profile_summary_statistics_mismatch";
                return false;
            }

            if (currentSeasonTournament != null)
            {
                if (!currentSeasonTournament.TryValidate(out _) ||
                    !string.Equals(profile.playerId, currentSeasonTournament.playerId, StringComparison.Ordinal))
                {
                    errorCode = "profile_summary_tournament_profile_invalid";
                    return false;
                }

                if (currentSeason != null &&
                    !string.Equals(currentSeason.seasonId, currentSeasonTournament.seasonId, StringComparison.Ordinal))
                {
                    errorCode = "profile_summary_season_mismatch";
                    return false;
                }
            }

            if (currentSeason != null && !currentSeason.TryValidate(out _))
            {
                errorCode = "profile_summary_season_invalid";
                return false;
            }

            if (recentAchievements == null || recentAchievements.Count > 10)
            {
                errorCode = "profile_summary_achievement_count_invalid";
                return false;
            }

            for (int i = 0; i < recentAchievements.Count; i++)
            {
                PlayerAchievementHistoryEntry achievement = recentAchievements[i];
                if (achievement == null ||
                    !achievement.TryValidate(out _) ||
                    !string.Equals(profile.playerId, achievement.playerId, StringComparison.Ordinal))
                {
                    errorCode = "profile_summary_achievement_invalid";
                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(
                        recentAchievements[j].recordId,
                        achievement.recordId,
                        StringComparison.Ordinal))
                    {
                        errorCode = "profile_summary_duplicate_achievement";
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
