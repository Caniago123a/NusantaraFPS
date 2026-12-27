using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerProfileServiceTests
    {
        private sealed class FakeTransport : IPlayerProfileTransport
        {
            public PlayerProfileSummary Response;
            public int Calls;

            public Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
                CancellationToken cancellationToken)
            {
                Calls++;
                return Task.FromResult(Response);
            }
        }

        [Test]
        public async Task LoadMyProfileAsync_NoTransport_ReturnsNotConfigured()
        {
            PlayerProfileService service = new PlayerProfileService(null);

            PlayerProfileLoadResult result =
                await service.LoadMyProfileAsync(CancellationToken.None);

            Assert.AreEqual(PlayerProfileLoadStatus.NotConfigured, result.Status);
            Assert.IsNull(result.Summary);
        }

        [Test]
        public async Task LoadMyProfileAsync_ValidResponse_ReturnsSummary()
        {
            FakeTransport transport = new FakeTransport
            {
                Response = CreateValidSummary()
            };
            PlayerProfileService service = new PlayerProfileService(transport);

            PlayerProfileLoadResult result =
                await service.LoadMyProfileAsync(CancellationToken.None);

            Assert.AreEqual(PlayerProfileLoadStatus.Success, result.Status);
            Assert.IsNotNull(result.Summary);
            Assert.AreEqual(1, transport.Calls);
        }

        [Test]
        public async Task LoadMyProfileAsync_NullResponse_ReturnsEmptyResponse()
        {
            FakeTransport transport = new FakeTransport { Response = null };
            PlayerProfileService service = new PlayerProfileService(transport);

            PlayerProfileLoadResult result =
                await service.LoadMyProfileAsync(CancellationToken.None);

            Assert.AreEqual(PlayerProfileLoadStatus.EmptyResponse, result.Status);
            Assert.IsNull(result.Summary);
        }

        [Test]
        public async Task LoadMyProfileAsync_InvalidResponse_IsNotExposed()
        {
            PlayerProfileSummary invalid = CreateValidSummary();
            invalid.career.wins = 2;
            FakeTransport transport = new FakeTransport { Response = invalid };
            PlayerProfileService service = new PlayerProfileService(transport);

            PlayerProfileLoadResult result =
                await service.LoadMyProfileAsync(CancellationToken.None);

            Assert.AreEqual(PlayerProfileLoadStatus.InvalidResponse, result.Status);
            Assert.IsNull(result.Summary);
            Assert.AreEqual("profile_summary_statistics_mismatch", result.ErrorCode);
        }

        [Test]
        public void LoadMyProfileAsync_CancelledToken_ThrowsCancellation()
        {
            FakeTransport transport = new FakeTransport
            {
                Response = CreateValidSummary()
            };
            PlayerProfileService service = new PlayerProfileService(transport);
            CancellationTokenSource source = new CancellationTokenSource();
            source.Cancel();

            Assert.ThrowsAsync<System.OperationCanceledException>(
                async () => await service.LoadMyProfileAsync(source.Token));
            Assert.AreEqual(0, transport.Calls);
            source.Dispose();
        }

        private static PlayerProfileSummary CreateValidSummary()
        {
            PlayerProfile profile = new PlayerProfile
            {
                playerId = "player_001",
                displayName = "Pemain01",
                avatarId = "avatar_default",
                matchesPlayed = 10,
                wins = 6,
                losses = 3,
                eliminations = 30,
                deaths = 15,
                createdAtUtc = "2027-01-01T00:00:00Z"
            };

            PlayerCareerStatistics career = new PlayerCareerStatistics
            {
                playerId = "player_001",
                matchesPlayed = 10,
                wins = 6,
                losses = 3,
                draws = 1,
                eliminations = 30,
                deaths = 15,
                assists = 12,
                tournamentsPlayed = 0,
                tournamentTitles = 0,
                runnerUpFinishes = 0,
                thirdPlaceFinishes = 0,
                mvpAwards = 0,
                bestTournamentPlacement = 0
            };

            return new PlayerProfileSummary
            {
                profile = profile,
                career = career,
                recentAchievements = new List<PlayerAchievementHistoryEntry>()
            };
        }
    }
}
