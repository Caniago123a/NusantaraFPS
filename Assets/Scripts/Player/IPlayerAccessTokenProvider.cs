using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Supplies the short-lived Unity Authentication ID/access token for the currently signed-in player. For the UGS adapter, this is the SDK's current `AuthenticationService.AccessToken` value (the UGS-issued JWT used as a bearer credential), not the long-lived session token and not a Google/Apple provider token.
    /// Implementations must obtain tokens from the configured identity provider;
    /// callers must never treat a client-supplied player ID as authentication.
    /// </summary>
    public interface IPlayerAccessTokenProvider
    {
        /// <summary>
        /// Returns the current short-lived UGS ID/access token, or null/empty when no valid
        /// authenticated session is available. Never return refresh tokens
        /// or long-lived credentials from this interface.
        /// </summary>
        Task<string> GetAccessTokenAsync(CancellationToken cancellationToken);
    }
}
