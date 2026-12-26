using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Sends an authenticated profile request. Implementations must transmit
    /// the supplied short-lived token as a bearer credential over HTTPS.
    /// </summary>
    public interface IPlayerProfileRequestTransport
    {
        Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
            string accessToken,
            CancellationToken cancellationToken);
    }
}
