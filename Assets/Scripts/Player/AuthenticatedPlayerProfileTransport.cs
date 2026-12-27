using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Adds the current session token to profile requests without exposing
    /// token handling to profile UI or domain services.
    /// </summary>
    public sealed class AuthenticatedPlayerProfileTransport : IPlayerProfileTransport
    {
        private readonly IPlayerAccessTokenProvider tokenProvider;
        private readonly IPlayerProfileRequestTransport requestTransport;

        public AuthenticatedPlayerProfileTransport(
            IPlayerAccessTokenProvider tokenProvider,
            IPlayerProfileRequestTransport requestTransport)
        {
            this.tokenProvider = tokenProvider;
            this.requestTransport = requestTransport;
        }

        public async Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (tokenProvider == null || requestTransport == null)
                throw new InvalidOperationException(
                    "Profile authentication dependencies are not configured.");

            string accessToken = await tokenProvider.GetAccessTokenAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(accessToken))
                throw new UnauthorizedAccessException(
                    "A valid signed-in player session is required.");

            return await requestTransport.GetMyProfileSummaryAsync(
                accessToken, cancellationToken);
        }
    }
}
