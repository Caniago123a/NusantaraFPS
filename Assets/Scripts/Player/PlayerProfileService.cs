using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    public enum PlayerProfileLoadStatus
    {
        Success = 0,
        NotConfigured = 1,
        EmptyResponse = 2,
        InvalidResponse = 3,
        Unauthorized = 4
    }

    /// <summary>
    /// Result of loading a profile summary. Invalid or missing server data
    /// is never exposed as a successful profile.
    /// </summary>
    public sealed class PlayerProfileLoadResult
    {
        public PlayerProfileLoadStatus Status { get; private set; }
        public PlayerProfileSummary Summary { get; private set; }
        public string ErrorCode { get; private set; }

        private PlayerProfileLoadResult(
            PlayerProfileLoadStatus status,
            PlayerProfileSummary summary,
            string errorCode)
        {
            Status = status;
            Summary = summary;
            ErrorCode = errorCode;
        }

        public static PlayerProfileLoadResult Success(PlayerProfileSummary summary)
        {
            return new PlayerProfileLoadResult(
                PlayerProfileLoadStatus.Success, summary, null);
        }

        public static PlayerProfileLoadResult Failure(
            PlayerProfileLoadStatus status,
            string errorCode)
        {
            return new PlayerProfileLoadResult(status, null, errorCode);
        }
    }

    /// <summary>
    /// Client-side orchestration for loading the signed-in player's profile.
    /// It validates backend responses but does not authenticate users,
    /// persist data, or provide a concrete network implementation.
    /// </summary>
    public sealed class PlayerProfileService
    {
        private readonly IPlayerProfileTransport transport;

        public PlayerProfileService(IPlayerProfileTransport transport)
        {
            this.transport = transport;
        }

        public async Task<PlayerProfileLoadResult> LoadMyProfileAsync(
            CancellationToken cancellationToken)
        {
            if (transport == null)
            {
                return PlayerProfileLoadResult.Failure(
                    PlayerProfileLoadStatus.NotConfigured,
                    "profile_transport_not_configured");
            }

            cancellationToken.ThrowIfCancellationRequested();

            PlayerProfileSummary summary;
            try
            {
                summary = await transport.GetMyProfileSummaryAsync(cancellationToken);
            }
            catch (UnauthorizedAccessException)
            {
                return PlayerProfileLoadResult.Failure(
                    PlayerProfileLoadStatus.Unauthorized,
                    "profile_authentication_required");
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (summary == null)
            {
                return PlayerProfileLoadResult.Failure(
                    PlayerProfileLoadStatus.EmptyResponse,
                    "profile_response_empty");
            }

            if (!summary.TryValidate(out string errorCode))
            {
                return PlayerProfileLoadResult.Failure(
                    PlayerProfileLoadStatus.InvalidResponse,
                    errorCode ?? "profile_response_invalid");
            }

            return PlayerProfileLoadResult.Success(summary);
        }
    }
}
