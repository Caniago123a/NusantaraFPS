using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Validating client orchestration for the canonical account-based wallet
    /// API. This class never mutates balances and does not implement networking.
    /// </summary>
    public sealed class DiamondWalletV1Service
    {
        private readonly IDiamondWalletV1Transport transport;

        public DiamondWalletV1Service(IDiamondWalletV1Transport transport)
        {
            this.transport = transport ??
                throw new ArgumentNullException(nameof(transport));
        }

        public async Task<DiamondWalletV1Snapshot> LoadWalletAsync(
            CancellationToken cancellationToken)
        {
            DiamondWalletV1Snapshot snapshot =
                await transport.GetWalletAsync(cancellationToken)
                    .ConfigureAwait(false);

            if (snapshot == null || !snapshot.TryValidate(out _))
                throw new InvalidOperationException(
                    "Wallet v1 transport returned an invalid snapshot.");

            return snapshot;
        }

        /// <summary>
        /// Submits the exact request object. If network outcome is unknown,
        /// callers must retry this same requestId and payload; never mint a new
        /// idempotency key for a retry of the same intended transfer.
        /// A well-formed business rejection is returned, not thrown.
        /// </summary>
        public async Task<DiamondTransferV1Result> TransferAsync(
            DiamondTransferV1Request request,
            CancellationToken cancellationToken)
        {
            if (request == null || !request.TryValidate(out _))
                throw new ArgumentException(
                    "Wallet v1 transfer request is invalid.", nameof(request));

            DiamondTransferV1Result result =
                await transport.TransferAsync(request, cancellationToken)
                    .ConfigureAwait(false);

            if (result == null || !result.TryValidate(out _))
                throw new InvalidOperationException(
                    "Wallet v1 transport returned an invalid transfer result.");

            return result;
        }
    }
}
