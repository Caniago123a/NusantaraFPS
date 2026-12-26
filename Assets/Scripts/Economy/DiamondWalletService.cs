using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Client-side orchestration for wallet requests.
    /// The transport must authenticate requests and communicate with the
    /// authoritative backend. This service never edits or caches balances.
    /// </summary>
    public sealed class DiamondWalletService
    {
        private readonly IDiamondWalletTransport transport;

        public DiamondWalletService(IDiamondWalletTransport transport)
        {
            this.transport = transport ??
                throw new ArgumentNullException(nameof(transport));
        }

        /// <summary>
        /// Creates a request with a fresh idempotency key. Keep and reuse this
        /// same request if the result is unknown and the caller needs to retry.
        /// Do not create a new request ID for a retry of the same operation.
        /// </summary>
        public static DiamondTransferRequest CreateTransferRequest(
            string recipientPlayerId,
            DiamondBucket sourceBucket,
            long amount)
        {
            var request = new DiamondTransferRequest
            {
                requestId = Guid.NewGuid().ToString("N"),
                recipientPlayerId = recipientPlayerId,
                sourceBucket = sourceBucket,
                amount = amount
            };

            if (!DiamondTransferRequestValidator.TryValidate(
                    request, out var errorCode))
            {
                throw new ArgumentException(
                    "Invalid diamond transfer request: " + errorCode,
                    nameof(recipientPlayerId));
            }

            return request;
        }

        /// <summary>
        /// Loads the server-authoritative wallet for the authenticated player.
        /// A null response is treated as a failed operation, never as zero balance.
        /// </summary>
        public async Task<DiamondWalletSnapshot> LoadWalletAsync(
            CancellationToken cancellationToken)
        {
            var wallet = await transport.GetWalletAsync(cancellationToken)
                .ConfigureAwait(false);

            if (wallet == null)
                throw new InvalidOperationException(
                    "Wallet backend returned an empty wallet response.");

            if (!wallet.TryGetTotalBalance(out _))
                throw new InvalidOperationException(
                    "Wallet backend returned an invalid balance snapshot.");

            return wallet;
        }

        /// <summary>
        /// Submits one transfer to the backend. No optimistic balance changes
        /// or automatic retries are performed. If the outcome is unknown,
        /// the caller must retain and retry the exact same request object/ID.
        /// </summary>
        public async Task<DiamondTransferResult> TransferAsync(
            DiamondTransferRequest request,
            CancellationToken cancellationToken)
        {
            if (!DiamondTransferRequestValidator.TryValidate(
                    request, out var errorCode))
            {
                throw new ArgumentException(
                    "Invalid diamond transfer request: " + errorCode,
                    nameof(request));
            }

            var result = await transport.TransferAsync(
                    request, cancellationToken)
                .ConfigureAwait(false);

            if (result == null)
                throw new InvalidOperationException(
                    "Wallet backend returned an empty transfer response.");

            return result;
        }
    }
}
