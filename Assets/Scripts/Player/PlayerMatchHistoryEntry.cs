using System;
using System.Globalization;

namespace NusantaraFPS.Player
{
    public enum MatchResult
    {
        Win = 0,
        Loss = 1,
        Draw = 2,
        Abandoned = 3
    }

    /// <summary>
    /// Read-only match-history data returned by the trusted game backend.
    /// A client must never create or submit authoritative match results.
    /// </summary>
    [Serializable]
    public sealed class PlayerMatchHistoryEntry
    {
        public string matchId;
        public string modeId;
        public string mapId;
        public string seasonId;
        public string playedAtUtc;
        public MatchResult result;
        public int eliminations;
        public int deaths;
        public int assists;
        public int score;
        public int durationSeconds;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (!HasValidId(matchId) || !HasValidId(modeId) ||
                !HasValidId(mapId) || !HasValidId(seasonId))
            {
                errorCode = "match_history_id_invalid";
                return false;
            }

            DateTimeOffset playedAt;
            if (string.IsNullOrWhiteSpace(playedAtUtc) ||
                !DateTimeOffset.TryParse(
                    playedAtUtc,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out playedAt) ||
                playedAt.Offset != TimeSpan.Zero)
            {
                errorCode = "match_history_timestamp_invalid";
                return false;
            }

            if (!Enum.IsDefined(typeof(MatchResult), result))
            {
                errorCode = "match_history_result_invalid";
                return false;
            }

            if (eliminations < 0 || deaths < 0 || assists < 0 || score < 0)
            {
                errorCode = "match_history_statistics_invalid";
                return false;
            }

            if (durationSeconds < 1 || durationSeconds > MaximumDurationSeconds)
            {
                errorCode = "match_history_duration_invalid";
                return false;
            }

            return true;
        }

        public const int MaximumDurationSeconds = 7200;

        private static bool HasValidId(string value)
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
