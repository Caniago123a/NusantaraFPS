using System.Collections.Generic;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerProfileSummaryTests
    {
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

        [Test]
        public void TryValidate_ValidSummary_ReturnsTrue()
        {
            Assert.IsTrue(CreateValidSummary().TryValidate(out _));
        }

        [Test]
        public void TryValidate_PlayerIdsDoNotMatch_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            summary.career.playerId = "different_player";

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_player_id_mismatch", error);
        }

        [Test]
        public void TryValidate_StatisticsDoNotMatch_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            summary.career.wins = 5;

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_statistics_mismatch", error);
        }

        [Test]
        public void TryValidate_MoreThanTenAchievements_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            summary.recentAchievements = new List<PlayerAchievementHistoryEntry>();
            for (int i = 0; i < 11; i++)
                summary.recentAchievements.Add(CreateAchievement("award_" + i));

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_achievement_count_invalid", error);
        }

        [Test]
        public void TryValidate_AchievementBelongsToAnotherPlayer_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            PlayerAchievementHistoryEntry achievement = CreateAchievement("award_1");
            achievement.playerId = "someone_else";
            summary.recentAchievements.Add(achievement);

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_achievement_invalid", error);
        }


        [Test]
        public void TryValidate_UnknownAchievementAwardEnum_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            PlayerAchievementHistoryEntry achievement = CreateAchievement("award_unknown");
            achievement.awardType = (PlayerSeasonAwardType)99;
            summary.recentAchievements.Add(achievement);

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_achievement_invalid", error);
        }

        [Test]
        public void TryValidate_DuplicateAchievementRecordId_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            summary.recentAchievements.Add(CreateAchievement("award_duplicate"));
            summary.recentAchievements.Add(CreateAchievement("award_duplicate"));

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_duplicate_achievement", error);
        }

        [Test]
        public void TryValidate_NullAchievementEntry_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            summary.recentAchievements.Add(null);

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_achievement_invalid", error);
        }


        [Test]
        public void TryValidate_UnknownSeasonStatus_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            summary.currentSeason = new CompetitiveSeason
            {
                seasonId = "season_01",
                displayName = "Season Perdana",
                startsAtUtc = "2027-01-01T00:00:00Z",
                endsAtUtc = "2027-02-01T00:00:00Z",
                status = (CompetitiveSeasonStatus)99
            };

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_season_invalid", error);
        }

        [Test]
        public void TryValidate_TournamentProfileBelongsToAnotherPlayer_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            summary.currentSeasonTournament = new PlayerTournamentProfile
            {
                playerId = "someone_else",
                displayName = "PemainLain",
                seasonId = "season_01",
                tournamentRatingPoints = 100,
                tournamentsPlayed = 1,
                tournamentWins = 0,
                podiumFinishes = 0,
                mvpAwards = 0,
                bestPlacement = 4
            };

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_tournament_profile_invalid", error);
        }

        [Test]
        public void TryValidate_CurrentSeasonDoesNotMatchTournamentProfile_ReturnsFalse()
        {
            PlayerProfileSummary summary = CreateValidSummary();
            summary.currentSeason = new CompetitiveSeason
            {
                seasonId = "season_02",
                displayName = "Season Kedua",
                startsAtUtc = "2027-01-01T00:00:00Z",
                endsAtUtc = "2027-02-01T00:00:00Z",
                status = CompetitiveSeasonStatus.Active
            };
            summary.currentSeasonTournament = new PlayerTournamentProfile
            {
                playerId = "player_001",
                displayName = "Pemain01",
                seasonId = "season_01",
                tournamentRatingPoints = 100,
                tournamentsPlayed = 1,
                tournamentWins = 0,
                podiumFinishes = 0,
                mvpAwards = 0,
                bestPlacement = 4
            };

            Assert.IsFalse(summary.TryValidate(out string error));
            Assert.AreEqual("profile_summary_season_mismatch", error);
        }

        private static PlayerAchievementHistoryEntry CreateAchievement(string recordId)
        {
            return new PlayerAchievementHistoryEntry
            {
                recordId = recordId,
                playerId = "player_001",
                seasonId = "season_01",
                seasonDisplayName = "Season Perdana",
                awardType = PlayerSeasonAwardType.Champion,
                eventName = "Turnamen Nusantara",
                awardedAtUtc = "2027-02-01T00:00:00Z"
            };
        }
    }
}
