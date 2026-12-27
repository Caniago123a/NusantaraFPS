using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Loads the signed-in player's profile and authoritative account security
    /// status into one presentation snapshot. This is read-only orchestration.
    /// </summary>
    public sealed class PlayerAccountOverviewService
    {
        private readonly PlayerProfileService profileService;
        private readonly PlayerAccountSecurityService securityService;

        public PlayerAccountOverviewService(
            PlayerProfileService profileService,
            PlayerAccountSecurityService securityService)
        {
            this.profileService = profileService;
            this.securityService = securityService;
        }

        public async Task<PlayerAccountScreenSnapshot> LoadAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (profileService == null || securityService == null)
                return PlayerAccountScreenSnapshot.Failure(
                    PlayerAccountScreenStatus.ServiceUnavailable);

            Task<PlayerProfileLoadResult> profileTask =
                profileService.LoadMyProfileAsync(cancellationToken);
            Task<PlayerAccountSecurityLoadResult> securityTask =
                securityService.LoadMyAccountLinkStateAsync(cancellationToken);

            try
            {
                await Task.WhenAll(profileTask, securityTask);
            }
            catch
            {
                // Preserve caller cancellation; never turn it into a guest state.
                cancellationToken.ThrowIfCancellationRequested();

                if (ContainsUnauthorized(profileTask) ||
                    ContainsUnauthorized(securityTask))
                    return PlayerAccountScreenSnapshot.Failure(
                        PlayerAccountScreenStatus.AuthenticationRequired);

                // An unexpected account-security fault must fail closed.
                if (HasUnexpectedFault(securityTask))
                    return PlayerAccountScreenSnapshot.Failure(
                        PlayerAccountScreenStatus.ServiceUnavailable);

                if (HasUnexpectedFault(profileTask))
                    return PlayerAccountScreenSnapshot.Failure(
                        PlayerAccountScreenStatus.ProfileUnavailable);

                return PlayerAccountScreenSnapshot.Failure(
                    PlayerAccountScreenStatus.ServiceUnavailable);
            }

            cancellationToken.ThrowIfCancellationRequested();

            PlayerProfileLoadResult profile = await profileTask;
            PlayerAccountSecurityLoadResult security = await securityTask;

            if (profile.Status == PlayerProfileLoadStatus.Unauthorized ||
                security.Status == PlayerAccountSecurityLoadStatus.Unauthorized)
                return PlayerAccountScreenSnapshot.Failure(
                    PlayerAccountScreenStatus.AuthenticationRequired);

            if (security.Status == PlayerAccountSecurityLoadStatus.ServiceUnavailable ||
                security.Status == PlayerAccountSecurityLoadStatus.NotConfigured ||
                security.Status == PlayerAccountSecurityLoadStatus.EmptyResponse)
                return PlayerAccountScreenSnapshot.Failure(
                    PlayerAccountScreenStatus.ServiceUnavailable);

            if (profile.Status != PlayerProfileLoadStatus.Success ||
                security.Status != PlayerAccountSecurityLoadStatus.Success)
                return PlayerAccountScreenSnapshot.Failure(
                    PlayerAccountScreenStatus.ProfileUnavailable);

            return PlayerAccountScreenSnapshot.FromProfile(
                profile.Summary, security.AccountLink);
        }

        private static bool ContainsUnauthorized(Task task)
        {
            if (task == null || !task.IsFaulted || task.Exception == null)
                return false;

            foreach (Exception exception in task.Exception.Flatten().InnerExceptions)
            {
                if (exception is UnauthorizedAccessException)
                    return true;
            }

            return false;
        }

        private static bool HasUnexpectedFault(Task task)
        {
            return task != null && task.IsFaulted;
        }
    }
}
