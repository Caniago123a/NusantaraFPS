using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerAccountOverviewServiceTests
    {
        private sealed class ProfileTransport : IPlayerProfileTransport
        {
            public PlayerProfileSummary Summary;
            public Exception Error;

            public Task<PlayerProfileSummary> GetMyProfileSummaryAsync(CancellationToken token)
            {
                if (Error != null) throw Error;
                return Task.FromResult(Summary);
            }
        }

        private sealed class SecurityTransport : IPlayerAccountSecurityTransport
        {
            public PlayerAccountLinkState State;
            public Exception Error;

            public Task<PlayerAccountLinkState> GetMyAccountLinkStateAsync(CancellationToken token)
            {
                if (Error != null) throw Error;
                return Task.FromResult(State);
            }
        }

        private static PlayerProfileSummary ValidSummary()
        {
            var profile = new PlayerProfile
            {
                playerId = "player_123", displayName = "NusaFPS",
                matchesPlayed = 0, wins = 0, losses = 0, eliminations = 0, deaths = 0
            };
            var career = new PlayerCareerStatistics
            {
                playerId = "player_123",
                matchesPlayed = 0, wins = 0, losses = 0, eliminations = 0, deaths = 0
            };
            return new PlayerProfileSummary { profile = profile, career = career };
        }

        private static PlayerAccountOverviewService Create(
            PlayerProfileSummary summary,
            PlayerAccountLinkState state,
            Exception profileError = null,
            Exception securityError = null)
        {
            return new PlayerAccountOverviewService(
                new PlayerProfileService(new ProfileTransport
                {
                    Summary = summary, Error = profileError
                }),
                new PlayerAccountSecurityService(new SecurityTransport
                {
                    State = state, Error = securityError
                }));
        }

        [Test]
        public async Task GuestAccount_CombinesProfileAndRecoveryPrompt()
        {
            var snapshot = await Create(
                ValidSummary(),
                new PlayerAccountLinkState(PlayerAccountLinkStatus.GuestUnlinked))
                .LoadAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountScreenStatus.GuestNeedsLinking, snapshot.Status);
            Assert.IsTrue(snapshot.CanShowProfile);
            Assert.IsTrue(snapshot.ShouldPromptToSecureAccount);
            Assert.IsNotNull(snapshot.ProfileSummary);
        }

        [Test]
        public async Task LinkedAccount_CombinesProfileWithoutGuestPrompt()
        {
            var snapshot = await Create(
                ValidSummary(),
                new PlayerAccountLinkState(PlayerAccountLinkStatus.Linked, "Provider"))
                .LoadAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountScreenStatus.Ready, snapshot.Status);
            Assert.IsFalse(snapshot.ShouldPromptToSecureAccount);
        }

        [Test]
        public async Task SecurityServiceFailure_DoesNotShowGuestState()
        {
            var snapshot = await Create(
                ValidSummary(), null,
                securityError: new PlayerAccountSecurityUnavailableException("offline"))
                .LoadAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountScreenStatus.ServiceUnavailable, snapshot.Status);
            Assert.IsNull(snapshot.AccountLink);
            Assert.IsFalse(snapshot.ShouldPromptToSecureAccount);
        }

        [Test]
        public async Task UnauthorizedSecurityStatus_RequiresAuthentication()
        {
            var snapshot = await Create(
                ValidSummary(), null,
                securityError: new UnauthorizedAccessException())
                .LoadAsync(CancellationToken.None);

            Assert.AreEqual(
                PlayerAccountScreenStatus.AuthenticationRequired, snapshot.Status);
        }

        [Test]
        public async Task MissingProfile_DoesNotExposeAccountAsReady()
        {
            var snapshot = await Create(
                null,
                new PlayerAccountLinkState(PlayerAccountLinkStatus.Linked, "Provider"))
                .LoadAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountScreenStatus.ProfileUnavailable, snapshot.Status);
            Assert.IsFalse(snapshot.CanShowProfile);
        }


        [Test]
        public async Task UnexpectedSecurityTransportFault_FailsClosedAsUnavailable()
        {
            var snapshot = await Create(
                ValidSummary(), null,
                securityError: new SystemException("unexpected transport failure"))
                .LoadAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountScreenStatus.ServiceUnavailable, snapshot.Status);
            Assert.IsNull(snapshot.AccountLink);
            Assert.IsFalse(snapshot.ShouldPromptToSecureAccount);
        }

        [Test]
        public async Task UnexpectedProfileTransportFault_DoesNotExposeReadyProfile()
        {
            var snapshot = await Create(
                null,
                new PlayerAccountLinkState(PlayerAccountLinkStatus.Linked, "Provider"),
                profileError: new SystemException("unexpected profile failure"))
                .LoadAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountScreenStatus.ProfileUnavailable, snapshot.Status);
            Assert.IsFalse(snapshot.CanShowProfile);
        }

        [Test]
        public async Task UnauthorizedUnexpectedFault_RequiresAuthentication()
        {
            var snapshot = await Create(
                ValidSummary(),
                new PlayerAccountLinkState(PlayerAccountLinkStatus.GuestUnlinked),
                securityError: new UnauthorizedAccessException())
                .LoadAsync(CancellationToken.None);

            Assert.AreEqual(
                PlayerAccountScreenStatus.AuthenticationRequired, snapshot.Status);
            Assert.IsFalse(snapshot.ShouldPromptToSecureAccount);
        }

        [Test]
        public void MissingDependency_ReturnsUnavailableSnapshot()
        {
            var service = new PlayerAccountOverviewService(null, null);

            Assert.AreEqual(
                PlayerAccountScreenStatus.ServiceUnavailable,
                service.LoadAsync(CancellationToken.None).GetAwaiter().GetResult().Status);
        }

        [Test]
        public void Cancellation_IsPropagated()
        {
            var service = Create(
                ValidSummary(),
                new PlayerAccountLinkState(PlayerAccountLinkStatus.GuestUnlinked));
            using (var source = new CancellationTokenSource())
            {
                source.Cancel();
                Assert.ThrowsAsync<OperationCanceledException>(
                    async () => await service.LoadAsync(source.Token));
            }
        }
    }
}
