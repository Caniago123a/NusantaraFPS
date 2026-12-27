using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Authenticated HTTP boundary for canonical wallet API v1.
    /// Implementations must obtain the credential from the active auth session,
    /// never accept a sender/account ID from callers, and preserve requestId as
    /// the backend idempotency key. No concrete endpoint is configured here.
    /// </summary>
    public interface IDiamondWalletV1Transport
    {
        Task<DiamondWalletV1Snapshot> GetWalletAsync(
            CancellationToken cancellationToken);

        Task<DiamondTransferV1Result> TransferAsync(
            DiamondTransferV1Request request,
            CancellationToken cancellationToken);
    }
}
