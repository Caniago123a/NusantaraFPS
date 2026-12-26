using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Supplies a short-lived access token for the currently signed-in player.
    /// Implementations must obtain tokens from the configured identity provider;
    /// callers must never treat a client-supplied player ID as authentication.
    /// </summary>
    public interface IPlayerAccessTokenProvider
    {
        /// <summary>
        /// Returns a short-lived access token, or null/empty when no valid
        /// authenticated session is available. Never return refresh tokens
        /// or long-lived credentials from this interface.
        /// </summary>
        Task<string> GetAccessTokenAsync(CancellationToken cancellationToken);
    }
}
