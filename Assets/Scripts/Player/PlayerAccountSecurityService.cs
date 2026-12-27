using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Read-only authenticated transport for the current account's security
    /// status. Implementations must resolve the account from the verified
    /// server session, never from a client-supplied account/player ID.
    /// </summary>
    public interface IPlayerAccountSecurityTransport
    {
        Task<PlayerAccountLinkState> GetMyAccountLinkStateAsync(
            CancellationToken cancellationToken);
    }

    /// <summary>
    /// Transport-level failure that indicates the account-security service
    /// could not provide an authoritative status. Must not include tokens.
    /// </summary>
    public sealed class PlayerAccountSecurityUnavailableException : Exception
    {
        public PlayerAccountSecurityUnavailableException(string message)
            : base(message)
        {
        }

        public PlayerAccountSecurityUnavailableException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public enum PlayerAccountSecurityLoadStatus
    {
        Success = 0,
        NotConfigured = 1,
        EmptyResponse = 2,
        Unauthorized = 3,
        ServiceUnavailable = 4
    }

    /// <summary>
    /// Result of reading the authoritative account-link status.
    /// Client display state is never authorization for protected operations.
    /// </summary>
    public sealed class PlayerAccountSecurityLoadResult
    {
        public PlayerAccountSecurityLoadStatus Status { get; }
        public PlayerAccountLinkState AccountLink { get; }
        public string ErrorCode { get; }

        private PlayerAccountSecurityLoadResult(
            PlayerAccountSecurityLoadStatus status,
            PlayerAccountLinkState accountLink,
            string errorCode)
        {
            Status = status;
            AccountLink = accountLink;
            ErrorCode = errorCode;
        }

        public static PlayerAccountSecurityLoadResult Success(PlayerAccountLinkState state)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state));

            return new PlayerAccountSecurityLoadResult(
                PlayerAccountSecurityLoadStatus.Success, state, null);
        }

        public static PlayerAccountSecurityLoadResult Failure(
            PlayerAccountSecurityLoadStatus status,
            string errorCode)
        {
            if (status == PlayerAccountSecurityLoadStatus.Success ||
                !Enum.IsDefined(typeof(PlayerAccountSecurityLoadStatus), status))
                throw new ArgumentOutOfRangeException(nameof(status));

            if (string.IsNullOrWhiteSpace(errorCode))
                throw new ArgumentException("A stable error code is required.", nameof(errorCode));

            return new PlayerAccountSecurityLoadResult(status, null, errorCode);
        }
    }

    /// <summary>
    /// Orchestrates a read-only account security status request. It does not
    /// link/unlink identities, recover accounts, or authorize economy actions.
    /// </summary>
    public sealed class PlayerAccountSecurityService
    {
        private readonly IPlayerAccountSecurityTransport transport;

        public PlayerAccountSecurityService(IPlayerAccountSecurityTransport transport)
        {
            this.transport = transport;
        }

        public async Task<PlayerAccountSecurityLoadResult> LoadMyAccountLinkStateAsync(
            CancellationToken cancellationToken)
        {
            if (transport == null)
                return PlayerAccountSecurityLoadResult.Failure(
                    PlayerAccountSecurityLoadStatus.NotConfigured,
                    "account_security_transport_not_configured");

            cancellationToken.ThrowIfCancellationRequested();

            PlayerAccountLinkState state;
            try
            {
                state = await transport.GetMyAccountLinkStateAsync(cancellationToken);
            }
            catch (UnauthorizedAccessException)
            {
                return PlayerAccountSecurityLoadResult.Failure(
                    PlayerAccountSecurityLoadStatus.Unauthorized,
                    "account_security_authentication_required");
            }
            catch (PlayerAccountSecurityUnavailableException)
            {
                return PlayerAccountSecurityLoadResult.Failure(
                    PlayerAccountSecurityLoadStatus.ServiceUnavailable,
                    "account_security_service_unavailable");
            }
            catch (TimeoutException)
            {
                return PlayerAccountSecurityLoadResult.Failure(
                    PlayerAccountSecurityLoadStatus.ServiceUnavailable,
                    "account_security_service_timeout");
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (state == null)
                return PlayerAccountSecurityLoadResult.Failure(
                    PlayerAccountSecurityLoadStatus.EmptyResponse,
                    "account_security_response_empty");

            return PlayerAccountSecurityLoadResult.Success(state);
        }
    }
}
