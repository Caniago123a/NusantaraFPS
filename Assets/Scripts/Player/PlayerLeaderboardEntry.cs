using System;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// One leaderboard row returned by the trusted backend.
    /// Rank and rating are server-calculated; clients must not assign them.
    /// </summary>
    [Serializable]
    public sealed class PlayerLeaderboardEntry
    {
        public int rank;
        public string playerId;
        public string displayName;
        public string seasonId;
        public int ratingPoints;
        public int matchesPlayed;
        public int wins;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (rank < 1)
            {
                errorCode = "leaderboard_rank_invalid";
                return false;
            }

            if (!HasValidIdentifier(playerId) || !HasValidIdentifier(seasonId))
            {
                errorCode = "leaderboard_id_invalid";
                return false;
            }

            if (!PlayerDisplayNameValidator.TryValidate(displayName, out _))
            {
                errorCode = "leaderboard_display_name_invalid";
                return false;
            }

            if (ratingPoints < 0 || matchesPlayed < 0 || wins < 0 ||
                wins > matchesPlayed)
            {
                errorCode = "leaderboard_statistics_invalid";
                return false;
            }

            return true;
        }

        private static bool HasValidIdentifier(string value)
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
