using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Authenticated transport boundary for loading the current player's
    /// profile summary. A concrete backend adapter is intentionally not
    /// included until the production identity and API are selected.
    /// </summary>
    public interface IPlayerProfileTransport
    {
        /// <summary>
        /// Loads the profile belonging to the authenticated session.
        /// Implementations must derive player identity from the session,
        /// never from a caller-supplied player ID.
        /// </summary>
        Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
            CancellationToken cancellationToken);
    }
}
