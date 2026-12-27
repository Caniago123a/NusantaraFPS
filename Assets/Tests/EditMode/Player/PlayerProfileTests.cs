using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerProfileTests
    {
        [TestCase("Ozi_123")]
        [TestCase("NusaFPS9")]
        public void DisplayNameValidator_AcceptsAllowedNames(string name)
        {
            Assert.IsTrue(PlayerDisplayNameValidator.TryValidate(name, out var error));
            Assert.IsNull(error);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("  ")]
        public void DisplayNameValidator_RejectsMissingName(string name)
        {
            Assert.IsFalse(PlayerDisplayNameValidator.TryValidate(name, out var error));
            Assert.AreEqual("display_name_missing", error);
        }

        [TestCase("ab")]
        [TestCase("this_name_is_too_long")]
        public void DisplayNameValidator_RejectsInvalidLength(string name)
        {
            Assert.IsFalse(PlayerDisplayNameValidator.TryValidate(name, out var error));
            Assert.AreEqual("display_name_length_invalid", error);
        }

        [TestCase("bad name")]
        [TestCase("name!")]
        [TestCase("nama-kak")]
        public void DisplayNameValidator_RejectsUnsupportedCharacters(string name)
        {
            Assert.IsFalse(PlayerDisplayNameValidator.TryValidate(name, out var error));
            Assert.AreEqual("display_name_characters_invalid", error);
        }

        [TestCase("NamaDenganSpasi")]
        [TestCase("Nama\tTab")]
        [TestCase("Nama\nBaris")]
        [TestCase("NusantaraFPS_é")]
        [TestCase("NusantaraFPS_日本語")]
        public void DisplayNameValidator_RejectsWhitespaceControlsAndNonAscii(string name)
        {
            Assert.IsFalse(PlayerDisplayNameValidator.TryValidate(name, out var error));
            Assert.AreEqual("display_name_characters_invalid", error);
        }

        [TestCase("Abc")]
        [TestCase("1234567890123456")]
        public void DisplayNameValidator_AcceptsLengthBoundaries(string name)
        {
            Assert.IsTrue(PlayerDisplayNameValidator.TryValidate(name, out var error));
            Assert.IsNull(error);
        }

        [Test]
        public void DisplayNameValidator_TrimsOuterWhitespace()
        {
            Assert.IsTrue(PlayerDisplayNameValidator.TryValidate("  NusaFPS  ", out var error));
            Assert.IsNull(error);
        }

        [Test]
        public void Profile_CalculatesWinRateFromServerStatistics()
        {
            var profile = new PlayerProfile
            {
                matchesPlayed = 20,
                wins = 12,
                losses = 8
            };

            Assert.IsTrue(profile.HasValidStatistics());
            Assert.AreEqual(60f, profile.WinRatePercent, 0.001f);
        }

        [Test]
        public void Profile_RejectsImpossibleOrNegativeStatistics()
        {
            var profile = new PlayerProfile
            {
                matchesPlayed = 10,
                wins = 8,
                losses = 5
            };

            Assert.IsFalse(profile.HasValidStatistics());

            profile.losses = 2;
            profile.deaths = -1;
            Assert.IsFalse(profile.HasValidStatistics());
        }

        [Test]
        public void Profile_ZeroMatchesHasZeroWinRate()
        {
            var profile = new PlayerProfile();
            Assert.AreEqual(0f, profile.WinRatePercent);
        }
    }
}
