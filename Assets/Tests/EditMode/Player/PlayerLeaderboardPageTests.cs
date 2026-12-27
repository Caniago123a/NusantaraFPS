using System.Collections.Generic;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerLeaderboardPageTests
    {
        private static PlayerLeaderboardEntry CreateEntry(
            string playerId, string seasonId, int rank)
        {
            return new PlayerLeaderboardEntry
            {
                rank = rank,
                playerId = playerId,
                displayName = "Pemain01",
                seasonId = seasonId,
                ratingPoints = 1000,
                matchesPlayed = 10,
                wins = 5
            };
        }

        private static PlayerLeaderboardPage CreateValidPage()
        {
            return new PlayerLeaderboardPage
            {
                seasonId = "season_01",
                entries = new List<PlayerLeaderboardEntry>
                {
                    CreateEntry("player_001", "season_01", 1),
                    CreateEntry("player_002", "season_01", 2)
                },
                nextCursor = "opaque-cursor"
            };
        }

        [Test]
        public void ValidPage_PassesValidation()
        {
            Assert.IsTrue(CreateValidPage().TryValidate(out string error));
            Assert.IsNull(error);
        }

        [Test]
        public void NullEntries_AreRejected()
        {
            PlayerLeaderboardPage page = CreateValidPage();
            page.entries = null;

            Assert.IsFalse(page.TryValidate(out string error));
            Assert.AreEqual("leaderboard_page_entry_count_invalid", error);
        }

        [Test]
        public void MoreThanMaximumEntries_AreRejected()
        {
            PlayerLeaderboardPage page = CreateValidPage();
            page.entries.Clear();
            for (int i = 1; i <= PlayerLeaderboardPage.MaximumEntries + 1; i++)
                page.entries.Add(CreateEntry("player_" + i, "season_01", i));

            Assert.IsFalse(page.TryValidate(out string error));
            Assert.AreEqual("leaderboard_page_entry_count_invalid", error);
        }

        [Test]
        public void EntryFromDifferentSeason_IsRejected()
        {
            PlayerLeaderboardPage page = CreateValidPage();
            page.entries[1].seasonId = "season_02";

            Assert.IsFalse(page.TryValidate(out string error));
            Assert.AreEqual("leaderboard_page_entry_invalid", error);
        }

        [Test]
        public void DuplicatePlayer_IsRejected()
        {
            PlayerLeaderboardPage page = CreateValidPage();
            page.entries[1].playerId = page.entries[0].playerId;

            Assert.IsFalse(page.TryValidate(out string error));
            Assert.AreEqual("leaderboard_page_duplicate_player", error);
        }

        [Test]
        public void DescendingRankOrder_IsRejected()
        {
            PlayerLeaderboardPage page = CreateValidPage();
            page.entries[0].rank = 2;
            page.entries[1].rank = 1;

            Assert.IsFalse(page.TryValidate(out string error));
            Assert.AreEqual("leaderboard_page_order_invalid", error);
        }

        [Test]
        public void EmptyCursor_IsRejectedButNullCursorIsAllowed()
        {
            PlayerLeaderboardPage page = CreateValidPage();
            page.nextCursor = string.Empty;

            Assert.IsFalse(page.TryValidate(out string error));
            Assert.AreEqual("leaderboard_page_cursor_invalid", error);

            page.nextCursor = null;
            Assert.IsTrue(page.TryValidate(out error));
        }

        [Test]
        public void EqualRanks_AreAllowedForTies()
        {
            PlayerLeaderboardPage page = CreateValidPage();
            page.entries[1].rank = page.entries[0].rank;

            Assert.IsTrue(page.TryValidate(out string error));
            Assert.IsNull(error);
        }
    }
}