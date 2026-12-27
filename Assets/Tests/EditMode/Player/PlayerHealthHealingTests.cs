using NUnit.Framework;
using UnityEngine;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerHealthHealingTests
    {
        private GameObject playerObject;
        private PlayerHealth health;

        [SetUp]
        public void SetUp()
        {
            playerObject = new GameObject("Player Health Healing Test");
            health = playerObject.AddComponent<PlayerHealth>();
        }

        [TearDown]
        public void TearDown()
        {
            if (playerObject != null)
                Object.DestroyImmediate(playerObject);
        }

        [Test]
        public void RestoreHealth_WithVeryLargeAmount_ClampsWithoutIntegerOverflow()
        {
            health.TakeDamage(50);
            Assert.AreEqual(50, health.CurrentHealth);

            health.RestoreHealth(int.MaxValue);

            Assert.AreEqual(100, health.CurrentHealth);
        }

        [Test]
        public void RestoreHealth_WithNonPositiveAmount_DoesNotChangeHealth()
        {
            health.TakeDamage(50);
            health.RestoreHealth(0);
            health.RestoreHealth(-10);

            Assert.AreEqual(50, health.CurrentHealth);
        }
    }
}
