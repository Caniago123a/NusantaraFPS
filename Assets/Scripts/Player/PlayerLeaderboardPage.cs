using System;
using System.Collections.Generic;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// One bounded page of server-owned leaderboard rows.
    /// The cursor is opaque and must only be returned to the backend unchanged.
    /// </summary>
    [Serializable]
    public sealed class PlayerLeaderboardPage
    {
        public const int MaximumEntries = 50;

        public string seasonId;
        public List<PlayerLeaderboardEntry> entries = new List<PlayerLeaderboardEntry>();
        public string nextCursor;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (!HasValidIdentifier(seasonId))
            {
                errorCode = "leaderboard_page_season_invalid";
                return false;
            }

            if (entries == null || entries.Count > MaximumEntries)
            {
                errorCode = "leaderboard_page_entry_count_invalid";
                return false;
            }

            if (nextCursor != null && string.IsNullOrEmpty(nextCursor))
            {
                errorCode = "leaderboard_page_cursor_invalid";
                return false;
            }

            int previousRank = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                PlayerLeaderboardEntry entry = entries[i];
                if (entry == null || !entry.TryValidate(out _) ||
                    !string.Equals(seasonId, entry.seasonId, StringComparison.Ordinal))
                {
                    errorCode = "leaderboard_page_entry_invalid";
                    return false;
                }

                if (entry.rank < previousRank)
                {
                    errorCode = "leaderboard_page_order_invalid";
                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(entries[j].playerId, entry.playerId, StringComparison.Ordinal))
                    {
                        errorCode = "leaderboard_page_duplicate_player";
                        return false;
                    }
                }

                previousRank = entry.rank;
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