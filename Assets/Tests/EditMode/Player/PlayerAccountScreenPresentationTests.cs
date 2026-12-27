using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerAccountScreenPresentationTests
    {
        private static PlayerProfileSummary ValidSummary()
        {
            var profile = new PlayerProfile
            {
                playerId = "internal-player-id-must-not-display",
                displayName = "NusaFPS",
                matchesPlayed = 12,
                wins = 7,
                losses = 4,
                eliminations = 30,
                deaths = 14
            };
            var career = new PlayerCareerStatistics
            {
                playerId = "internal-player-id-must-not-display",
                matchesPlayed = 12,
                wins = 7,
                losses = 4,
                draws = 1,
                eliminations = 30,
                deaths = 14,
                assists = 9
            };
            return new PlayerProfileSummary { profile = profile, career = career };
        }

        [Test]
        public void GuestSnapshot_ShowsAccountSafetyPromptAndProfile()
        {
            var snapshot = PlayerAccountScreenSnapshot.FromProfile(
                ValidSummary(),
                new PlayerAccountLinkState(PlayerAccountLinkStatus.GuestUnlinked));

            PlayerAccountScreenPresentation view =
                PlayerAccountScreenPresentation.FromSnapshot(snapshot);

            StringAssert.Contains("Akun tamu belum ditautkan", view.SecurityText);
            StringAssert.Contains("Amankan akun", view.SecurityText);
            StringAssert.Contains("NusaFPS", view.ProfileText);
        }

        [Test]
        public void LinkedSnapshot_ShowsProviderWithoutInternalPlayerId()
        {
            var snapshot = PlayerAccountScreenSnapshot.FromProfile(
                ValidSummary(),
                new PlayerAccountLinkState(PlayerAccountLinkStatus.Linked, "Google"));

            PlayerAccountScreenPresentation view =
                PlayerAccountScreenPresentation.FromSnapshot(snapshot);

            StringAssert.Contains("Google", view.SecurityText);
            StringAssert.Contains("NusaFPS", view.ProfileText);
            StringAssert.DoesNotContain("internal-player-id-must-not-display", view.ProfileText);
        }

        [Test]
        public void ServiceUnavailableSnapshot_NeverClaimsGuestAccount()
        {
            var snapshot = PlayerAccountScreenSnapshot.Failure(
                PlayerAccountScreenStatus.ServiceUnavailable);

            PlayerAccountScreenPresentation view =
                PlayerAccountScreenPresentation.FromSnapshot(snapshot);

            StringAssert.Contains("belum terverifikasi", view.SecurityText);
            StringAssert.DoesNotContain("Akun tamu", view.SecurityText);
        }

        [Test]
        public void AuthenticationRequired_HidesProfileDetails()
        {
            var snapshot = PlayerAccountScreenSnapshot.Failure(
                PlayerAccountScreenStatus.AuthenticationRequired);

            PlayerAccountScreenPresentation view =
                PlayerAccountScreenPresentation.FromSnapshot(snapshot);

            StringAssert.Contains("Sesi masuk diperlukan", view.StatusText);
            StringAssert.DoesNotContain("NusaFPS", view.ProfileText);
        }

        [Test]
        public void NullSnapshot_ReturnsSafeUnavailableText()
        {
            PlayerAccountScreenPresentation view =
                PlayerAccountScreenPresentation.FromSnapshot(null);

            StringAssert.Contains("belum tersedia", view.StatusText);
            StringAssert.Contains("belum tersedia", view.ProfileText);
        }
    }
}
