using System;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Single composition point for the read-only account overview.
    /// Both authenticated transports share the same token provider instance.
    /// Concrete request transports remain supplied by the app/backend integration.
    /// </summary>
    public static class PlayerAccountOverviewComposition
    {
        public static PlayerAccountOverviewService Create(
            IPlayerAccessTokenProvider tokenProvider,
            IPlayerProfileRequestTransport profileRequestTransport,
            IPlayerAccountSecurityRequestTransport securityRequestTransport)
        {
            if (tokenProvider == null)
                throw new ArgumentNullException(nameof(tokenProvider));
            if (profileRequestTransport == null)
                throw new ArgumentNullException(nameof(profileRequestTransport));
            if (securityRequestTransport == null)
                throw new ArgumentNullException(nameof(securityRequestTransport));

            var profileTransport = new AuthenticatedPlayerProfileTransport(
                tokenProvider, profileRequestTransport);
            var securityTransport = new AuthenticatedPlayerAccountSecurityTransport(
                tokenProvider, securityRequestTransport);

            return new PlayerAccountOverviewService(
                new PlayerProfileService(profileTransport),
                new PlayerAccountSecurityService(securityTransport));
        }
    }
}
