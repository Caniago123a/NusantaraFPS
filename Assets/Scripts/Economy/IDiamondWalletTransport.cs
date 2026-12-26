using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Boundary between game UI/gameplay code and an authenticated wallet API.
    /// This interface intentionally has no concrete implementation yet because
    /// the NusantaraFPS wallet backend and its production URL do not exist.
    /// </summary>
    public interface IDiamondWalletTransport
    {
        /// <summary>
        /// Loads the authoritative wallet snapshot for the currently
        /// authenticated player. Implementations must attach a valid session
        /// credential and must not accept a player ID from the caller.
        /// </summary>
        Task<DiamondWalletSnapshot> GetWalletAsync(
            CancellationToken cancellationToken);

        /// <summary>
        /// Submits one transfer request. The implementation must send the
        /// request ID unchanged as an idempotency key and attach the current
        /// authenticated session. The backend derives the sender identity
        /// from that session, not from request data.
        /// </summary>
        Task<DiamondTransferResult> TransferAsync(
            DiamondTransferRequest request,
            CancellationToken cancellationToken);
    }
}
