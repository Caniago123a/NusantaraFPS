using System;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Career totals returned by the trusted backend. This is a display
    /// snapshot, not a client-writable source of truth.
    /// </summary>
    [Serializable]
    public sealed class PlayerCareerStatistics
    {
        public string playerId;
        public int matchesPlayed;
        public int wins;
        public int losses;
        public int draws;
        public int eliminations;
        public int deaths;
        public int assists;
        public int tournamentsPlayed;
        public int tournamentTitles;
        public int runnerUpFinishes;
        public int thirdPlaceFinishes;
        public int mvpAwards;
        public int bestTournamentPlacement;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (!IsValidIdentifier(playerId))
            {
                errorCode = "career_player_id_invalid";
                return false;
            }

            if (matchesPlayed < 0 || wins < 0 || losses < 0 || draws < 0 ||
                eliminations < 0 || deaths < 0 || assists < 0 ||
                tournamentsPlayed < 0 || tournamentTitles < 0 ||
                runnerUpFinishes < 0 || thirdPlaceFinishes < 0 ||
                mvpAwards < 0 || bestTournamentPlacement < 0)
            {
                errorCode = "career_statistics_negative";
                return false;
            }

            long recordedResults = (long)wins + losses + draws;
            if (recordedResults > matchesPlayed)
            {
                errorCode = "career_match_results_inconsistent";
                return false;
            }

            if (tournamentTitles > tournamentsPlayed ||
                runnerUpFinishes > tournamentsPlayed ||
                thirdPlaceFinishes > tournamentsPlayed ||
                mvpAwards > tournamentsPlayed)
            {
                errorCode = "career_tournament_results_inconsistent";
                return false;
            }

            if ((tournamentsPlayed == 0 && bestTournamentPlacement != 0) ||
                (tournamentsPlayed > 0 &&
                 (bestTournamentPlacement < 1 || bestTournamentPlacement > 3)))
            {
                errorCode = "career_best_placement_invalid";
                return false;
            }

            return true;
        }

        public float WinRatePercent
        {
            get
            {
                if (!TryValidate(out _) || matchesPlayed == 0)
                    return 0f;

                return (float)wins / matchesPlayed * 100f;
            }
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
