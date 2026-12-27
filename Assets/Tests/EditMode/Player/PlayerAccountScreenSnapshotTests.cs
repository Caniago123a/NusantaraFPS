using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerAccountScreenSnapshotTests
    {
        private static PlayerProfileSummary CreateValidSummary()
        {
            var profile = new PlayerProfile
            {
                playerId = "player_123",
                displayName = "NusaFPS",
                matchesPlayed = 0,
                wins = 0,
                losses = 0,
                eliminations = 0,
                deaths = 0
            };

            var career = new PlayerCareerStatistics
            {
                playerId = "player_123",
                matchesPlayed = 0,
                wins = 0,
                losses = 0,
                eliminations = 0,
                deaths = 0
            };

            return new PlayerProfileSummary
            {
                profile = profile,
                career = career
            };
        }

        [Test]
        public void Loading_HasNoProfile()
        {
            var snapshot = PlayerAccountScreenSnapshot.Loading();

            Assert.AreEqual(PlayerAccountScreenStatus.Loading, snapshot.Status);
            Assert.IsNull(snapshot.ProfileSummary);
            Assert.IsFalse(snapshot.CanShowProfile);
        }

        [Test]
        public void GuestAccount_ShowsProfileAndSecurityPrompt()
        {
            var snapshot = PlayerAccountScreenSnapshot.FromProfile(
                CreateValidSummary(),
                new PlayerAccountLinkState(PlayerAccountLinkStatus.GuestUnlinked));

            Assert.AreEqual(
                PlayerAccountScreenStatus.GuestNeedsLinking, snapshot.Status);
            Assert.IsTrue(snapshot.CanShowProfile);
            Assert.IsTrue(snapshot.ShouldPromptToSecureAccount);
        }

        [Test]
        public void LinkedAccount_ShowsReadyState()
        {
            var snapshot = PlayerAccountScreenSnapshot.FromProfile(
                CreateValidSummary(),
                new PlayerAccountLinkState(PlayerAccountLinkStatus.Linked, "Google"));

            Assert.AreEqual(PlayerAccountScreenStatus.Ready, snapshot.Status);
            Assert.IsTrue(snapshot.CanShowProfile);
            Assert.IsFalse(snapshot.ShouldPromptToSecureAccount);
        }

        [Test]
        public void InvalidProfile_IsRejected()
        {
            Assert.Throws<System.ArgumentException>(() =>
                PlayerAccountScreenSnapshot.FromProfile(
                    new PlayerProfileSummary(),
                    new PlayerAccountLinkState(PlayerAccountLinkStatus.GuestUnlinked)));
        }

        [TestCase(PlayerAccountScreenStatus.AuthenticationRequired)]
        [TestCase(PlayerAccountScreenStatus.ServiceUnavailable)]
        [TestCase(PlayerAccountScreenStatus.ProfileUnavailable)]
        public void Failure_HidesProfile(PlayerAccountScreenStatus status)
        {
            var snapshot = PlayerAccountScreenSnapshot.Failure(status);

            Assert.AreEqual(status, snapshot.Status);
            Assert.IsNull(snapshot.ProfileSummary);
            Assert.IsFalse(snapshot.CanShowProfile);
        }

        [Test]
        public void Failure_RejectsReadyStatus()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() =>
                PlayerAccountScreenSnapshot.Failure(PlayerAccountScreenStatus.Ready));
        }
    }
}
