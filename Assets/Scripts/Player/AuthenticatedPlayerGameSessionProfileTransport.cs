using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Authenticates own-profile reads with a Nusantara-issued game-session
    /// credential. This adapter never accepts a Unity provider access token
    /// and contains no endpoint, HTTP, serialization, or secure-storage logic.
    /// </summary>
    public sealed class AuthenticatedPlayerGameSessionProfileTransport :
        IPlayerProfileTransport
    {
        private readonly IPlayerGameSessionCredentialProvider credentialProvider;
        private readonly IPlayerGameSessionProfileRequestTransport requestTransport;

        public AuthenticatedPlayerGameSessionProfileTransport(
            IPlayerGameSessionCredentialProvider credentialProvider,
            IPlayerGameSessionProfileRequestTransport requestTransport)
        {
            this.credentialProvider = credentialProvider;
            this.requestTransport = requestTransport;
        }

        public async Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (credentialProvider == null || requestTransport == null)
                throw new InvalidOperationException(
                    "Game-session profile authentication dependencies are not configured.");

            PlayerGameSessionCredential credential =
                await credentialProvider.GetCredentialAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            if (credential == null)
                throw new UnauthorizedAccessException(
                    "A valid Nusantara game session is required.");

            return await requestTransport.GetMyProfileSummaryAsync(
                credential, cancellationToken);
        }
    }
}
