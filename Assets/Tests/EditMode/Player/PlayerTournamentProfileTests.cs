using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerTournamentProfileTests
    {
        private static PlayerTournamentProfile CreateValidProfile()
        {
            return new PlayerTournamentProfile
            {
                playerId = "player_01",
                displayName = "Pemain01",
                seasonId = "season_01",
                tournamentRatingPoints = 1200,
                tournamentsPlayed = 5,
                tournamentWins = 2,
                podiumFinishes = 3,
                mvpAwards = 1,
                bestPlacement = 1
            };
        }

        [Test]
        public void TryValidate_ValidProfile_ReturnsTrue()
        {
            Assert.IsTrue(CreateValidProfile().TryValidate(out _));
        }

        [Test]
        public void TryValidate_MissingSeason_ReturnsFalse()
        {
            PlayerTournamentProfile profile = CreateValidProfile();
            profile.seasonId = "";

            Assert.IsFalse(profile.TryValidate(out string error));
            Assert.AreEqual("tournament_profile_id_invalid", error);
        }

        [Test]
        public void TryValidate_NegativePoints_ReturnsFalse()
        {
            PlayerTournamentProfile profile = CreateValidProfile();
            profile.tournamentRatingPoints = -1;

            Assert.IsFalse(profile.TryValidate(out string error));
            Assert.AreEqual("tournament_profile_statistics_negative", error);
        }

        [Test]
        public void TryValidate_WinsAbovePlayed_ReturnsFalse()
        {
            PlayerTournamentProfile profile = CreateValidProfile();
            profile.tournamentWins = 6;

            Assert.IsFalse(profile.TryValidate(out string error));
            Assert.AreEqual("tournament_profile_statistics_inconsistent", error);
        }

        [Test]
        public void TryValidate_NoEventsWithBestPlacement_ReturnsFalse()
        {
            PlayerTournamentProfile profile = CreateValidProfile();
            profile.tournamentsPlayed = 0;
            profile.tournamentWins = 0;
            profile.podiumFinishes = 0;
            profile.mvpAwards = 0;
            profile.bestPlacement = 1;

            Assert.IsFalse(profile.TryValidate(out string error));
            Assert.AreEqual("tournament_profile_best_placement_invalid", error);
        }

        [Test]
        public void TryValidate_PlayedEventsWithoutPlacement_ReturnsFalse()
        {
            PlayerTournamentProfile profile = CreateValidProfile();
            profile.bestPlacement = 0;

            Assert.IsFalse(profile.TryValidate(out string error));
            Assert.AreEqual("tournament_profile_best_placement_invalid", error);
        }
    }
}
