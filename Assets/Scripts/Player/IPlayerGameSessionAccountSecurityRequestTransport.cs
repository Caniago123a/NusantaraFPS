using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Protected own-account-security read using a typed Nusantara game-session
    /// credential. Implementations must use an approved HTTPS API contract,
    /// derive the owner from the session, and never accept a client owner ID.
    /// </summary>
    public interface IPlayerGameSessionAccountSecurityRequestTransport
    {
        Task<PlayerAccountLinkState> GetMyAccountLinkStateAsync(
            PlayerGameSessionCredential credential,
            CancellationToken cancellationToken);
    }
}
