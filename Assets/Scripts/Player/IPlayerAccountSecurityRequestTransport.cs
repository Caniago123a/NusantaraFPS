using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Sends a read-only account security request using the supplied short-lived
    /// UGS access token. A concrete implementation must use HTTPS and must not
    /// accept a caller-supplied account/player ID.
    /// </summary>
    public interface IPlayerAccountSecurityRequestTransport
    {
        Task<PlayerAccountLinkState> GetMyAccountLinkStateAsync(
            string accessToken,
            CancellationToken cancellationToken);
    }
}
