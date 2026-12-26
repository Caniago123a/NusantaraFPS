using System;

namespace NusantaraFPS.Player
{
    public enum PlayerSeasonAwardType
    {
        Champion = 0,
        RunnerUp = 1,
        ThirdPlace = 2,
        MostValuablePlayer = 3
    }

    /// <summary>
    /// Immutable-in-practice award record returned by the trusted backend.
    /// The client may display this record but must not create or grant awards.
    /// </summary>
    [Serializable]
    public sealed class PlayerSeasonAward
    {
        public string awardId;
        public string playerId;
        public string seasonId;
        public PlayerSeasonAwardType awardType;
        public string awardedAtUtc;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (!IsValidIdentifier(awardId) ||
                !IsValidIdentifier(playerId) ||
                !IsValidIdentifier(seasonId))
            {
                errorCode = "season_award_id_invalid";
                return false;
            }

            if (awardType != PlayerSeasonAwardType.Champion &&
                awardType != PlayerSeasonAwardType.RunnerUp &&
                awardType != PlayerSeasonAwardType.ThirdPlace &&
                awardType != PlayerSeasonAwardType.MostValuablePlayer)
            {
                errorCode = "season_award_type_invalid";
                return false;
            }

            DateTime awardedAt;
            if (!TryParseUtc(awardedAtUtc, out awardedAt))
            {
                errorCode = "season_award_date_invalid";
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
