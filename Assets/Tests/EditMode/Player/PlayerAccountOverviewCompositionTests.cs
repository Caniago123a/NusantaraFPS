using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerAccountOverviewCompositionTests
    {
        private sealed class FakeTokenProvider : IPlayerAccessTokenProvider
        {
            public int Calls;
            public string Token = "shared-short-lived-token";

            public Task<string> GetAccessTokenAsync(CancellationToken token)
            {
                token.ThrowIfCancellationRequested();
                Calls++;
                return Task.FromResult(Token);
            }
        }

        private sealed class ProfileRequest : IPlayerProfileRequestTransport
        {
            public string ReceivedToken;

            public Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
                string accessToken, CancellationToken token)
            {
                ReceivedToken = accessToken;
                return Task.FromResult(ValidSummary());
            }
        }

        private sealed class SecurityRequest : IPlayerAccountSecurityRequestTransport
        {
            public string ReceivedToken;

            public Task<PlayerAccountLinkState> GetMyAccountLinkStateAsync(
                string accessToken, CancellationToken token)
            {
                ReceivedToken = accessToken;
                return Task.FromResult(new PlayerAccountLinkState(
                    PlayerAccountLinkStatus.Linked, "Provider"));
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

        [Test]
        public async Task Create_UsesOneTokenProviderForBothAccountReads()
        {
            var tokens = new FakeTokenProvider();
            var profile = new ProfileRequest();
            var security = new SecurityRequest();
            var service = PlayerAccountOverviewComposition.Create(
                tokens, profile, security);

            var snapshot = await service.LoadAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountScreenStatus.Ready, snapshot.Status);
            Assert.AreEqual("shared-short-lived-token", profile.ReceivedToken);
            Assert.AreEqual("shared-short-lived-token", security.ReceivedToken);
            Assert.AreEqual(2, tokens.Calls);
        }

        [Test]
        public void Create_RejectsMissingTokenProvider()
        {
            Assert.Throws<ArgumentNullException>(() =>
                PlayerAccountOverviewComposition.Create(
                    null, new ProfileRequest(), new SecurityRequest()));
        }

        [Test]
        public void Create_RejectsMissingProfileRequestTransport()
        {
            Assert.Throws<ArgumentNullException>(() =>
                PlayerAccountOverviewComposition.Create(
                    new FakeTokenProvider(), null, new SecurityRequest()));
        }

        [Test]
        public void Create_RejectsMissingSecurityRequestTransport()
        {
            Assert.Throws<ArgumentNullException>(() =>
                PlayerAccountOverviewComposition.Create(
                    new FakeTokenProvider(), new ProfileRequest(), null));
        }
    }
}
