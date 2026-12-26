using System;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// A historical competitive achievement earned by a player in a season.
    /// Records are supplied by the trusted backend and are display-only on
    /// the client; the client must never create or modify earned awards.
    /// </summary>
    [Serializable]
    public sealed class PlayerAchievementHistoryEntry
    {
        public string recordId;
        public string playerId;
        public string seasonId;
        public string seasonDisplayName;
        public PlayerSeasonAwardType awardType;
        public string eventName;
        public string awardedAtUtc;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (!IsValidIdentifier(recordId) ||
                !IsValidIdentifier(playerId) ||
                !IsValidIdentifier(seasonId))
            {
                errorCode = "achievement_history_id_invalid";
                return false;
            }

            if (string.IsNullOrWhiteSpace(seasonDisplayName) ||
                seasonDisplayName.Trim().Length > 40)
            {
                errorCode = "achievement_history_season_name_invalid";
                return false;
            }

            if (string.IsNullOrWhiteSpace(eventName) ||
                eventName.Trim().Length > 80)
            {
                errorCode = "achievement_history_event_name_invalid";
                return false;
            }

            if (awardType != PlayerSeasonAwardType.Champion &&
                awardType != PlayerSeasonAwardType.RunnerUp &&
                awardType != PlayerSeasonAwardType.ThirdPlace &&
                awardType != PlayerSeasonAwardType.MostValuablePlayer)
            {
                errorCode = "achievement_history_award_type_invalid";
                return false;
            }

            DateTime awardedAt;
            if (!TryParseUtc(awardedAtUtc, out awardedAt))
            {
                errorCode = "achievement_history_date_invalid";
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
