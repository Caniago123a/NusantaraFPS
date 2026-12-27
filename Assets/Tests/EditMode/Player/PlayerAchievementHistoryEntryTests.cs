using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerAchievementHistoryEntryTests
    {
        private static PlayerAchievementHistoryEntry CreateValidEntry()
        {
            return new PlayerAchievementHistoryEntry
            {
                recordId = "history_001",
                playerId = "player_001",
                seasonId = "season_001",
                seasonDisplayName = "Season Perdana",
                awardType = PlayerSeasonAwardType.Champion,
                eventName = "Nusantara Championship",
                awardedAtUtc = "2027-02-01T00:00:00Z"
            };
        }

        [Test]
        public void TryValidate_ValidEntry_ReturnsTrue()
        {
            Assert.IsTrue(CreateValidEntry().TryValidate(out _));
        }

        [Test]
        public void TryValidate_MissingRecordId_ReturnsFalse()
        {
            PlayerAchievementHistoryEntry entry = CreateValidEntry();
            entry.recordId = "";

            Assert.IsFalse(entry.TryValidate(out string error));
            Assert.AreEqual("achievement_history_id_invalid", error);
        }

        [Test]
        public void TryValidate_UnknownAwardType_ReturnsFalse()
        {
            PlayerAchievementHistoryEntry entry = CreateValidEntry();
            entry.awardType = (PlayerSeasonAwardType)99;

            Assert.IsFalse(entry.TryValidate(out string error));
            Assert.AreEqual("achievement_history_award_type_invalid", error);
        }

        [Test]
        public void TryValidate_MissingEventName_ReturnsFalse()
        {
            PlayerAchievementHistoryEntry entry = CreateValidEntry();
            entry.eventName = "";

            Assert.IsFalse(entry.TryValidate(out string error));
            Assert.AreEqual("achievement_history_event_name_invalid", error);
        }

        [Test]
        public void TryValidate_NonUtcDate_ReturnsFalse()
        {
            PlayerAchievementHistoryEntry entry = CreateValidEntry();
            entry.awardedAtUtc = "2027-02-01T07:00:00+07:00";

            Assert.IsFalse(entry.TryValidate(out string error));
            Assert.AreEqual("achievement_history_date_invalid", error);
        }
    }
}
