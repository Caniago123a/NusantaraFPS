using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class CompetitiveSeasonTests
    {
        private static CompetitiveSeason CreateValidSeason()
        {
            return new CompetitiveSeason
            {
                seasonId = "season_01",
                displayName = "Season Perdana",
                startsAtUtc = "2027-01-01T00:00:00Z",
                endsAtUtc = "2027-02-01T00:00:00Z",
                status = CompetitiveSeasonStatus.Scheduled
            };
        }

        [Test]
        public void TryValidate_ValidSeason_ReturnsTrue()
        {
            Assert.IsTrue(CreateValidSeason().TryValidate(out _));
        }

        [Test]
        public void TryValidate_EndBeforeStart_ReturnsFalse()
        {
            CompetitiveSeason season = CreateValidSeason();
            season.endsAtUtc = "2026-12-01T00:00:00Z";

            Assert.IsFalse(season.TryValidate(out string error));
            Assert.AreEqual("season_period_invalid", error);
        }

        [Test]
        public void TryValidate_NonUtcDate_ReturnsFalse()
        {
            CompetitiveSeason season = CreateValidSeason();
            season.startsAtUtc = "2027-01-01T07:00:00+07:00";

            Assert.IsFalse(season.TryValidate(out string error));
            Assert.AreEqual("season_period_invalid", error);
        }

        [Test]
        public void TryValidate_InvalidStatus_ReturnsFalse()
        {
            CompetitiveSeason season = CreateValidSeason();
            season.status = (CompetitiveSeasonStatus)99;

            Assert.IsFalse(season.TryValidate(out string error));
            Assert.AreEqual("season_status_invalid", error);
        }

        [Test]
        public void TryValidate_MissingSeasonId_ReturnsFalse()
        {
            CompetitiveSeason season = CreateValidSeason();
            season.seasonId = "";

            Assert.IsFalse(season.TryValidate(out string error));
            Assert.AreEqual("season_id_invalid", error);
        }
    }
}
