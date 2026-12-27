using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Authenticates account-security status reads with the current short-lived
    /// player access token. This adapter contains no URL or HTTP implementation.
    /// </summary>
    public sealed class AuthenticatedPlayerAccountSecurityTransport :
        IPlayerAccountSecurityTransport
    {
        private readonly IPlayerAccessTokenProvider tokenProvider;
        private readonly IPlayerAccountSecurityRequestTransport requestTransport;

        public AuthenticatedPlayerAccountSecurityTransport(
            IPlayerAccessTokenProvider tokenProvider,
            IPlayerAccountSecurityRequestTransport requestTransport)
        {
            this.tokenProvider = tokenProvider;
            this.requestTransport = requestTransport;
        }

        public async Task<PlayerAccountLinkState> GetMyAccountLinkStateAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (tokenProvider == null || requestTransport == null)
                throw new InvalidOperationException(
                    "Account security authentication dependencies are not configured.");

            string accessToken =
                await tokenProvider.GetAccessTokenAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(accessToken))
                throw new UnauthorizedAccessException(
                    "A valid signed-in player session is required.");

            return await requestTransport.GetMyAccountLinkStateAsync(
                accessToken, cancellationToken);
        }
    }
}
