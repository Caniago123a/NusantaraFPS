using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerAccountOverviewLoadCoordinatorTests
    {
        private sealed class ProfileTransport : IPlayerProfileTransport
        {
            private readonly PlayerProfileSummary summary;
            public int Calls;

            public ProfileTransport(PlayerProfileSummary summary)
            {
                this.summary = summary;
            }

            public Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
                CancellationToken token)
            {
                token.ThrowIfCancellationRequested();
                Calls++;

                if (Calls == 1)
                {
                    var pending = new TaskCompletionSource<PlayerProfileSummary>();
                    token.Register(() => pending.TrySetCanceled());
                    return pending.Task;
                }

                return Task.FromResult(summary);
            }
        }

        private sealed class SecurityTransport : IPlayerAccountSecurityTransport
        {
            public Task<PlayerAccountLinkState> GetMyAccountLinkStateAsync(
                CancellationToken token)
            {
                token.ThrowIfCancellationRequested();
                return Task.FromResult(new PlayerAccountLinkState(
                    PlayerAccountLinkStatus.Linked, "Provider"));
            }
        }

        private static PlayerProfileSummary ValidSummary()
        {
            var profile = new PlayerProfile
            {
                playerId = "player_123",
                displayName = "NusaFPS",
                matchesPlayed = 0,
                wins = 0,
                losses = 0,
                eliminations = 0,
                deaths = 0
            };
            var career = new PlayerCareerStatistics
            {
                playerId = "player_123",
                matchesPlayed = 0,
                wins = 0,
                losses = 0,
                eliminations = 0,
                deaths = 0
            };
            return new PlayerProfileSummary { profile = profile, career = career };
        }

        private static PlayerAccountOverviewLoadCoordinator CreateCoordinator(
            out ProfileTransport profileTransport)
        {
            profileTransport = new ProfileTransport(ValidSummary());
            var service = new PlayerAccountOverviewService(
                new PlayerProfileService(profileTransport),
                new PlayerAccountSecurityService(new SecurityTransport()));
            return new PlayerAccountOverviewLoadCoordinator(service);
        }

        [Test]
        public async Task NewLoad_CancelsPreviousAndReturnsLatestSnapshot()
        {
            ProfileTransport transport;
            using (var coordinator = CreateCoordinator(out transport))
            {
                Task<PlayerAccountScreenSnapshot> first =
                    coordinator.LoadLatestAsync();

                // The first profile request is deliberately pending.
                Assert.AreEqual(1, transport.Calls);

                PlayerAccountScreenSnapshot latest =
                    await coordinator.LoadLatestAsync();

                Assert.AreEqual(PlayerAccountScreenStatus.Ready, latest.Status);
                Assert.AreEqual(2, transport.Calls);
                Assert.ThrowsAsync<OperationCanceledException>(
                    async () => await first);
            }
        }

        [Test]
        public void Dispose_CancelsActiveLoadAndRejectsFutureLoads()
        {
            ProfileTransport transport;
            var coordinator = CreateCoordinator(out transport);
            Task<PlayerAccountScreenSnapshot> pending =
                coordinator.LoadLatestAsync();

            Assert.AreEqual(1, transport.Calls);
            coordinator.Dispose();

            Assert.ThrowsAsync<OperationCanceledException>(
                async () => await pending);
            Assert.ThrowsAsync<ObjectDisposedException>(
                async () => await coordinator.LoadLatestAsync());
        }

        [Test]
        public void Constructor_RejectsMissingService()
        {
            Assert.Throws<ArgumentNullException>(
                () => new PlayerAccountOverviewLoadCoordinator(null));
        }
    }
}
