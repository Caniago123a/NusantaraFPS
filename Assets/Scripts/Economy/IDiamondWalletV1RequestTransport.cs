using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Low-level wallet API request boundary. The caller supplies a short-lived
    /// bearer token obtained from the active authentication session. Concrete
    /// implementations must use HTTPS, redact credentials, and never accept a
    /// sender/account ID from the client.
    /// </summary>
    public interface IDiamondWalletV1RequestTransport
    {
        Task<DiamondWalletV1Snapshot> GetWalletAsync(
            string accessToken,
            CancellationToken cancellationToken);

        Task<DiamondTransferV1Result> TransferAsync(
            string accessToken,
            DiamondTransferV1Request request,
            CancellationToken cancellationToken);
    }
}
