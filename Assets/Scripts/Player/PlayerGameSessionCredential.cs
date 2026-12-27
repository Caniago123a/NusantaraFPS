using System;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Opaque client-side carrier for a Nusantara-issued game-session credential.
    /// This is not a Unity Authentication provider token. Never log, serialize,
    /// persist in plaintext, or display this value.
    /// </summary>
    public sealed class PlayerGameSessionCredential
    {
        /// <summary>
        /// Secret bearer value for an approved protected Nusantara API transport.
        /// Callers must keep it in memory only and redact it from diagnostics.
        /// </summary>
        public string Value { get; }

        public PlayerGameSessionCredential(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "A non-empty Nusantara game-session credential is required.",
                    nameof(value));

            Value = value;
        }

        public override string ToString()
        {
            return "[REDACTED GAME SESSION CREDENTIAL]";
        }
    }
}
