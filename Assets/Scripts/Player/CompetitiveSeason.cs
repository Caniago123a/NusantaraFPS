using System;

namespace NusantaraFPS.Player
{
    public enum CompetitiveSeasonStatus
    {
        Scheduled = 0,
        Active = 1,
        Completed = 2
    }

    /// <summary>
    /// Read-only season metadata supplied by the trusted backend.
    /// Dates use ISO 8601 UTC strings. The backend owns transitions and awards.
    /// </summary>
    [Serializable]
    public sealed class CompetitiveSeason
    {
        public string seasonId;
        public string displayName;
        public string startsAtUtc;
        public string endsAtUtc;
        public CompetitiveSeasonStatus status;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (!IsValidIdentifier(seasonId))
            {
                errorCode = "season_id_invalid";
                return false;
            }

            if (string.IsNullOrWhiteSpace(displayName) ||
                displayName.Trim().Length < 3 ||
                displayName.Trim().Length > 40)
            {
                errorCode = "season_display_name_invalid";
                return false;
            }

            DateTime start;
            DateTime end;
            if (!TryParseUtc(startsAtUtc, out start) ||
                !TryParseUtc(endsAtUtc, out end) ||
                end <= start)
            {
                errorCode = "season_period_invalid";
                return false;
            }

            if (status != CompetitiveSeasonStatus.Scheduled &&
                status != CompetitiveSeasonStatus.Active &&
                status != CompetitiveSeasonStatus.Completed)
            {
                errorCode = "season_status_invalid";
                return false;
            }

            return true;
        }

        private static bool TryParseUtc(string value, out DateTime result)
        {
            result = default(DateTime);
            if (string.IsNullOrWhiteSpace(value))
                return false;

            if (!DateTime.TryParse(
                value,
                null,
                System.Globalization.DateTimeStyles.RoundtripKind,
                out result))
                return false;

            return result.Kind == DateTimeKind.Utc;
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
