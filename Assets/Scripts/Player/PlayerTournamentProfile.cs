using System;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Competitive tournament summary returned by the trusted game backend.
    /// This is a read model only: clients must never award points, titles,
    /// placements, or MVP awards themselves.
    /// </summary>
    [Serializable]
    public sealed class PlayerTournamentProfile
    {
        public string playerId;
        public string displayName;
        public string seasonId;
        public int tournamentRatingPoints;
        public int tournamentsPlayed;
        public int tournamentWins;
        public int podiumFinishes;
        public int mvpAwards;
        public int bestPlacement;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (!IsValidIdentifier(playerId) || !IsValidIdentifier(seasonId))
            {
                errorCode = "tournament_profile_id_invalid";
                return false;
            }

            if (!PlayerDisplayNameValidator.TryValidate(displayName, out _))
            {
                errorCode = "tournament_profile_display_name_invalid";
                return false;
            }

            if (tournamentRatingPoints < 0 ||
                tournamentsPlayed < 0 ||
                tournamentWins < 0 ||
                podiumFinishes < 0 ||
                mvpAwards < 0 ||
                bestPlacement < 0)
            {
                errorCode = "tournament_profile_statistics_negative";
                return false;
            }

            if (tournamentWins > tournamentsPlayed ||
                podiumFinishes > tournamentsPlayed ||
                mvpAwards > tournamentsPlayed)
            {
                errorCode = "tournament_profile_statistics_inconsistent";
                return false;
            }

            if ((tournamentsPlayed == 0 && bestPlacement != 0) ||
                (tournamentsPlayed > 0 && bestPlacement == 0))
            {
                errorCode = "tournament_profile_best_placement_invalid";
                return false;
            }

            return true;
        }

        private static bool IsValidIdentifier(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 64)
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                bool allowed =
                    (c >= 'A' && c <= 'Z') ||
                    (c >= 'a' && c <= 'z') ||
                    (c >= '0' && c <= '9') ||
                    c == '_' || c == '-';

                if (!allowed)
                    return false;
            }

            return true;
        }
    }
}
