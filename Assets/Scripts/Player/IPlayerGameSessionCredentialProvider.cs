using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Supplies a Nusantara-issued game-session credential for protected
    /// Nusantara APIs. This is deliberately separate from
    /// IPlayerAccessTokenProvider, which supplies the Unity Authentication
    /// provider credential for the provider-verification/exchange boundary.
    /// </summary>
    public interface IPlayerGameSessionCredentialProvider
    {
        /// <summary>
        /// Returns the current game-session credential, or null when no
        /// authenticated Nusantara session is available. Implementations must
        /// use approved secure session storage/refresh behavior and must never
        /// return a Unity provider token or long-lived provider refresh secret.
        /// </summary>
        Task<PlayerGameSessionCredential> GetCredentialAsync(
            CancellationToken cancellationToken);
    }
}
