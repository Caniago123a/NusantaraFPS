using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerCareerStatisticsTests
    {
        private static PlayerCareerStatistics CreateValidStatistics()
        {
            return new PlayerCareerStatistics
            {
                playerId = "player_001",
                matchesPlayed = 20,
                wins = 12,
                losses = 6,
                draws = 2,
                eliminations = 85,
                deaths = 40,
                assists = 31,
                tournamentsPlayed = 4,
                tournamentTitles = 1,
                runnerUpFinishes = 1,
                thirdPlaceFinishes = 1,
                mvpAwards = 2,
                bestTournamentPlacement = 1
            };
        }

        [Test]
        public void TryValidate_ValidStatistics_ReturnsTrue()
        {
            Assert.IsTrue(CreateValidStatistics().TryValidate(out _));
        }

        [Test]
        public void TryValidate_NegativeCareerValue_ReturnsFalse()
        {
            PlayerCareerStatistics stats = CreateValidStatistics();
            stats.eliminations = -1;

            Assert.IsFalse(stats.TryValidate(out string error));
            Assert.AreEqual("career_statistics_negative", error);
        }

        [Test]
        public void TryValidate_ResultsExceedMatches_ReturnsFalse()
        {
            PlayerCareerStatistics stats = CreateValidStatistics();
            stats.draws = 3;

            Assert.IsFalse(stats.TryValidate(out string error));
            Assert.AreEqual("career_match_results_inconsistent", error);
        }

        [Test]
        public void TryValidate_TitlesExceedTournaments_ReturnsFalse()
        {
            PlayerCareerStatistics stats = CreateValidStatistics();
            stats.tournamentTitles = 5;

            Assert.IsFalse(stats.TryValidate(out string error));
            Assert.AreEqual("career_tournament_results_inconsistent", error);
        }

        [Test]
        public void TryValidate_InvalidBestPlacement_ReturnsFalse()
        {
            PlayerCareerStatistics stats = CreateValidStatistics();
            stats.bestTournamentPlacement = 4;

            Assert.IsFalse(stats.TryValidate(out string error));
            Assert.AreEqual("career_best_placement_invalid", error);
        }

        [Test]
        public void WinRatePercent_UsesWinsOverAllMatches()
        {
            Assert.AreEqual(60f, CreateValidStatistics().WinRatePercent, 0.001f);
        }

        [Test]
        public void WinRatePercent_NoMatches_ReturnsZero()
        {
            PlayerCareerStatistics stats = CreateValidStatistics();
            stats.matchesPlayed = 0;
            stats.wins = 0;
            stats.losses = 0;
            stats.draws = 0;

            Assert.AreEqual(0f, stats.WinRatePercent);
        }
    }
}
