using System;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Public player profile snapshot. Values must be loaded from a trusted
    /// backend; client-side edits are cosmetic drafts until server-accepted.
    /// </summary>
    [Serializable]
    public sealed class PlayerProfile
    {
        public string playerId;
        public string displayName;
        public string avatarId;
        public int matchesPlayed;
        public int wins;
        public int losses;
        public int eliminations;
        public int deaths;
        public string createdAtUtc;

        public bool HasValidStatistics()
        {
            if (matchesPlayed < 0 || wins < 0 || losses < 0 ||
                eliminations < 0 || deaths < 0)
                return false;

            return wins <= matchesPlayed &&
                   losses <= matchesPlayed &&
                   (long)wins + losses <= matchesPlayed;
        }

        public float WinRatePercent
        {
            get
            {
                if (!HasValidStatistics() || matchesPlayed == 0)
                    return 0f;

                return (float)wins / matchesPlayed * 100f;
            }
        }
    }

    /// <summary>
    /// Basic display-name validation for immediate UI feedback only.
    /// The backend must enforce uniqueness, moderation, and rate limits.
    /// </summary>
    public static class PlayerDisplayNameValidator
    {
        public const int MinimumLength = 3;
        public const int MaximumLength = 16;

        public static bool TryValidate(string displayName, out string errorCode)
        {
            errorCode = null;

            if (string.IsNullOrWhiteSpace(displayName))
            {
                errorCode = "display_name_missing";
                return false;
            }

            string normalized = displayName.Trim();
            if (normalized.Length < MinimumLength ||
                normalized.Length > MaximumLength)
            {
                errorCode = "display_name_length_invalid";
                return false;
            }

            for (int i = 0; i < normalized.Length; i++)
            {
                char character = normalized[i];
                bool allowed =
                    (character >= 'A' && character <= 'Z') ||
                    (character >= 'a' && character <= 'z') ||
                    (character >= '0' && character <= '9') ||
                    character == '_';

                if (!allowed)
                {
                    errorCode = "display_name_characters_invalid";
                    return false;
                }
            }

            return true;
        }
    }
}
