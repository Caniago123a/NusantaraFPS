using System;
using System.Threading;
using System.Threading.Tasks;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Binds wallet v1 requests to the currently authenticated player session.
    /// It obtains a short-lived credential for each operation and never accepts
    /// caller-supplied sender identity.
    /// </summary>
    public sealed class AuthenticatedDiamondWalletV1Transport : IDiamondWalletV1Transport
    {
        private readonly IPlayerAccessTokenProvider tokenProvider;
        private readonly IDiamondWalletV1RequestTransport requestTransport;

        public AuthenticatedDiamondWalletV1Transport(
            IPlayerAccessTokenProvider tokenProvider,
            IDiamondWalletV1RequestTransport requestTransport)
        {
            this.tokenProvider = tokenProvider;
            this.requestTransport = requestTransport;
        }

        public async Task<DiamondWalletV1Snapshot> GetWalletAsync(
            CancellationToken cancellationToken)
        {
            string accessToken = await GetRequiredAccessTokenAsync(cancellationToken)
                .ConfigureAwait(false);

            return await requestTransport.GetWalletAsync(
                accessToken, cancellationToken).ConfigureAwait(false);
        }

        public async Task<DiamondTransferV1Result> TransferAsync(
            DiamondTransferV1Request request,
            CancellationToken cancellationToken)
        {
            if (request == null || !request.TryValidate(out _))
                throw new ArgumentException(
                    "Wallet v1 transfer request is invalid.", nameof(request));

            string accessToken = await GetRequiredAccessTokenAsync(cancellationToken)
                .ConfigureAwait(false);

            return await requestTransport.TransferAsync(
                accessToken, request, cancellationToken).ConfigureAwait(false);
        }

        private async Task<string> GetRequiredAccessTokenAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (tokenProvider == null || requestTransport == null)
                throw new InvalidOperationException(
                    "Wallet authentication dependencies are not configured.");

            string accessToken = await tokenProvider.GetAccessTokenAsync(cancellationToken)
                .ConfigureAwait(false);

            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(accessToken))
                throw new UnauthorizedAccessException(
                    "A valid signed-in player session is required.");

            return accessToken;
        }
    }
}
