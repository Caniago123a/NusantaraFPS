using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerSeasonAwardTests
    {
        private static PlayerSeasonAward CreateValidAward()
        {
            return new PlayerSeasonAward
            {
                awardId = "award_001",
                playerId = "player_001",
                seasonId = "season_001",
                awardType = PlayerSeasonAwardType.Champion,
                awardedAtUtc = "2027-02-01T00:00:00Z"
            };
        }

        [Test]
        public void TryValidate_ValidAward_ReturnsTrue()
        {
            Assert.IsTrue(CreateValidAward().TryValidate(out _));
        }

        [Test]
        public void TryValidate_MissingPlayerId_ReturnsFalse()
        {
            PlayerSeasonAward award = CreateValidAward();
            award.playerId = "";

            Assert.IsFalse(award.TryValidate(out string error));
            Assert.AreEqual("season_award_id_invalid", error);
        }

        [Test]
        public void TryValidate_UnknownAwardType_ReturnsFalse()
        {
            PlayerSeasonAward award = CreateValidAward();
            award.awardType = (PlayerSeasonAwardType)99;

            Assert.IsFalse(award.TryValidate(out string error));
            Assert.AreEqual("season_award_type_invalid", error);
        }

        [Test]
        public void TryValidate_NonUtcAwardDate_ReturnsFalse()
        {
            PlayerSeasonAward award = CreateValidAward();
            award.awardedAtUtc = "2027-02-01T07:00:00+07:00";

            Assert.IsFalse(award.TryValidate(out string error));
            Assert.AreEqual("season_award_date_invalid", error);
        }

        [Test]
        public void TryValidate_InvalidDate_ReturnsFalse()
        {
            PlayerSeasonAward award = CreateValidAward();
            award.awardedAtUtc = "bukan-tanggal";

            Assert.IsFalse(award.TryValidate(out string error));
            Assert.AreEqual("season_award_date_invalid", error);
        }
    }
}
