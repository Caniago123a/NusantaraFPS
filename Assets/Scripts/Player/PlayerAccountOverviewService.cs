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

            await Task.WhenAll(profileTask, securityTask);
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
    }
}
