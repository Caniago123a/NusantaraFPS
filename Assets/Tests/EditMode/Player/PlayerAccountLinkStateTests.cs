using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerAccountLinkStateTests
    {
        [Test]
        public void GuestUnlinked_ShowsRecoveryWarning()
        {
            var state = new PlayerAccountLinkState(
                PlayerAccountLinkStatus.GuestUnlinked);

            Assert.IsFalse(state.IsLinked);
            Assert.IsTrue(state.ShouldShowGuestRecoveryWarning);
            Assert.IsFalse(state.RequiresSupport);
        }

        [Test]
        public void Linked_RequiresProviderDisplayName()
        {
            Assert.Throws<System.ArgumentException>(() =>
                new PlayerAccountLinkState(PlayerAccountLinkStatus.Linked));

            var state = new PlayerAccountLinkState(
                PlayerAccountLinkStatus.Linked, "Google");

            Assert.IsTrue(state.IsLinked);
            Assert.AreEqual("Google", state.ProviderDisplayName);
        }

        [TestCase(PlayerAccountLinkStatus.ProviderConflict)]
        [TestCase(PlayerAccountLinkStatus.RecoveryRequired)]
        public void ConflictOrRecoveryRequired_RequestsSupport(
            PlayerAccountLinkStatus status)
        {
            var state = new PlayerAccountLinkState(status);

            Assert.IsTrue(state.RequiresSupport);
            Assert.IsFalse(state.IsLinked);
        }

        [Test]
        public void UnknownStatus_IsRejected()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() =>
                new PlayerAccountLinkState((PlayerAccountLinkStatus)999));
        }

        [Test]
        public void ProviderDisplayName_IsTrimmed()
        {
            var state = new PlayerAccountLinkState(
                PlayerAccountLinkStatus.Linked, "  Google  ");

            Assert.AreEqual("Google", state.ProviderDisplayName);
        }
    }
}
