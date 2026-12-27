namespace NusantaraFPS.Player
{
    /// <summary>
    /// UI-facing account-link state. This is display state only and is never
    /// proof of authentication or authorization; the backend remains authoritative.
    /// </summary>
    public enum PlayerAccountLinkStatus
    {
        GuestUnlinked = 0,
        Linking = 1,
        Linked = 2,
        ProviderConflict = 3,
        RecoveryRequired = 4,
        ServiceUnavailable = 5
    }

    /// <summary>
    /// Small validated snapshot used by account and recovery screens.
    /// Do not use this client-side value to authorize wallet or tournament actions.
    /// </summary>
    public sealed class PlayerAccountLinkState
    {
        public PlayerAccountLinkStatus Status { get; }
        public string ProviderDisplayName { get; }

        public bool IsLinked => Status == PlayerAccountLinkStatus.Linked;

        public bool ShouldShowGuestRecoveryWarning =>
            Status == PlayerAccountLinkStatus.GuestUnlinked;

        public bool RequiresSupport =>
            Status == PlayerAccountLinkStatus.ProviderConflict ||
            Status == PlayerAccountLinkStatus.RecoveryRequired;

        public PlayerAccountLinkState(
            PlayerAccountLinkStatus status,
            string providerDisplayName = null)
        {
            if (!IsKnownStatus(status))
                throw new System.ArgumentOutOfRangeException(nameof(status));

            if (status == PlayerAccountLinkStatus.Linked &&
                string.IsNullOrWhiteSpace(providerDisplayName))
                throw new System.ArgumentException(
                    "A linked account must identify its provider for display.",
                    nameof(providerDisplayName));

            Status = status;
            ProviderDisplayName = string.IsNullOrWhiteSpace(providerDisplayName)
                ? null
                : providerDisplayName.Trim();
        }

        private static bool IsKnownStatus(PlayerAccountLinkStatus status)
        {
            return status == PlayerAccountLinkStatus.GuestUnlinked ||
                   status == PlayerAccountLinkStatus.Linking ||
                   status == PlayerAccountLinkStatus.Linked ||
                   status == PlayerAccountLinkStatus.ProviderConflict ||
                   status == PlayerAccountLinkStatus.RecoveryRequired ||
                   status == PlayerAccountLinkStatus.ServiceUnavailable;
        }
    }
}
