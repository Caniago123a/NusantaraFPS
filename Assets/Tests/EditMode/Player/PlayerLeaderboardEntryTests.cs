using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerLeaderboardEntryTests
    {
        private static PlayerLeaderboardEntry CreateValidEntry()
        {
            return new PlayerLeaderboardEntry
            {
                rank = 1,
                playerId = "player_001",
                displayName = "NusaFPS",
                seasonId = "season_01",
                ratingPoints = 1250,
                matchesPlayed = 20,
                wins = 14
            };
        }

        [Test]
        public void ValidServerLeaderboardRow_PassesValidation()
        {
            Assert.IsTrue(CreateValidEntry().TryValidate(out var error));
            Assert.IsNull(error);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void InvalidRank_IsRejected(int rank)
        {
            var entry = CreateValidEntry();
            entry.rank = rank;

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("leaderboard_rank_invalid", error);
        }

        [Test]
        public void InvalidPlayerOrSeasonId_IsRejected()
        {
            var entry = CreateValidEntry();
            entry.playerId = "player id";

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("leaderboard_id_invalid", error);
        }

        [Test]
        public void InvalidDisplayName_IsRejected()
        {
            var entry = CreateValidEntry();
            entry.displayName = "bad name";

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("leaderboard_display_name_invalid", error);
        }

        [TestCase("ratingPoints")]
        [TestCase("matchesPlayed")]
        [TestCase("wins")]
        public void NegativeLeaderboardStatistics_AreRejected(string field)
        {
            var entry = CreateValidEntry();
            switch (field)
            {
                case "ratingPoints": entry.ratingPoints = -1; break;
                case "matchesPlayed": entry.matchesPlayed = -1; break;
                case "wins": entry.wins = -1; break;
            }

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("leaderboard_statistics_invalid", error);
        }

        [Test]
        public void WinsCannotExceedMatchesPlayed()
        {
            var entry = CreateValidEntry();
            entry.matchesPlayed = 5;
            entry.wins = 6;

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("leaderboard_statistics_invalid", error);
        }
    }
}
