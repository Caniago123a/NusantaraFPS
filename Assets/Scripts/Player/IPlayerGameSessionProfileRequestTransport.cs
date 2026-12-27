using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Protected own-profile read using a typed Nusantara game-session
    /// credential. Implementations must use an approved HTTPS API contract,
    /// derive the owner from the session, and never accept a client owner ID.
    /// </summary>
    public interface IPlayerGameSessionProfileRequestTransport
    {
        Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
            PlayerGameSessionCredential credential,
            CancellationToken cancellationToken);
    }
}
