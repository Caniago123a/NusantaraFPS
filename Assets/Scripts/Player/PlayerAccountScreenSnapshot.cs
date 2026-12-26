namespace NusantaraFPS.Player
{
    /// <summary>
    /// Presentation-only state for the future "My Account" screen.
    /// It does not perform login, linking, recovery, or backend authorization.
    /// </summary>
    public enum PlayerAccountScreenStatus
    {
        Loading = 0,
        Ready = 1,
        GuestNeedsLinking = 2,
        AuthenticationRequired = 3,
        ServiceUnavailable = 4,
        ProfileUnavailable = 5
    }

    /// <summary>
    /// Immutable screen snapshot assembled from validated profile data and
    /// account-link status. Never use it to authorize protected operations.
    /// </summary>
    public sealed class PlayerAccountScreenSnapshot
    {
        public PlayerAccountScreenStatus Status { get; }
        public PlayerProfileSummary ProfileSummary { get; }
        public PlayerAccountLinkState AccountLink { get; }

        public bool CanShowProfile =>
            Status == PlayerAccountScreenStatus.Ready ||
            Status == PlayerAccountScreenStatus.GuestNeedsLinking;

        public bool ShouldPromptToSecureAccount =>
            Status == PlayerAccountScreenStatus.GuestNeedsLinking;

        private PlayerAccountScreenSnapshot(
            PlayerAccountScreenStatus status,
            PlayerProfileSummary profileSummary,
            PlayerAccountLinkState accountLink)
        {
            Status = status;
            ProfileSummary = profileSummary;
            AccountLink = accountLink;
        }

        public static PlayerAccountScreenSnapshot Loading()
        {
            return new PlayerAccountScreenSnapshot(
                PlayerAccountScreenStatus.Loading, null, null);
        }

        public static PlayerAccountScreenSnapshot FromProfile(
            PlayerProfileSummary summary,
            PlayerAccountLinkState accountLink)
        {
            if (summary == null || !summary.TryValidate(out _))
                throw new System.ArgumentException(
                    "A valid profile summary is required.", nameof(summary));

            if (accountLink == null)
                throw new System.ArgumentNullException(nameof(accountLink));

            PlayerAccountScreenStatus status =
                accountLink.ShouldShowGuestRecoveryWarning
                    ? PlayerAccountScreenStatus.GuestNeedsLinking
                    : PlayerAccountScreenStatus.Ready;

            return new PlayerAccountScreenSnapshot(status, summary, accountLink);
        }

        public static PlayerAccountScreenSnapshot Failure(
            PlayerAccountScreenStatus status)
        {
            if (status != PlayerAccountScreenStatus.AuthenticationRequired &&
                status != PlayerAccountScreenStatus.ServiceUnavailable &&
                status != PlayerAccountScreenStatus.ProfileUnavailable)
                throw new System.ArgumentOutOfRangeException(nameof(status));

            return new PlayerAccountScreenSnapshot(status, null, null);
        }
    }
}
