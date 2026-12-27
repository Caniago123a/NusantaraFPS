using NUnit.Framework;
using UnityEngine;

namespace NusantaraFPS.Player.Tests
{
    public sealed class CombatInterfaceLookupTests
    {
        private GameObject firstManagerObject;
        private GameObject secondManagerObject;

        [TearDown]
        public void TearDown()
        {
            if (firstManagerObject != null)
                Object.DestroyImmediate(firstManagerObject);
            if (secondManagerObject != null)
                Object.DestroyImmediate(secondManagerObject);
        }

        [Test]
        public void FindFirst_ReturnsNullWhenNoMatchManagerExists()
        {
            Assert.IsNull(CombatInterfaceLookup.FindFirst<ICombatMatchState>());
        }

        [Test]
        public void FindFirst_ReturnsTheOnlyMatchManager()
        {
            firstManagerObject = new GameObject("Unique Combat Match Manager");
            TeamDeathmatchManager manager = firstManagerObject.AddComponent<TeamDeathmatchManager>();

            Assert.AreSame(manager, CombatInterfaceLookup.FindFirst<ICombatMatchState>());
        }

        [Test]
        public void FindFirst_FailsClosedWhenMultipleMatchManagersExist()
        {
            firstManagerObject = new GameObject("First Combat Match Manager");
            secondManagerObject = new GameObject("Second Combat Match Manager");
            firstManagerObject.AddComponent<TeamDeathmatchManager>();
            secondManagerObject.AddComponent<TeamDeathmatchManager>();

            Assert.IsNull(CombatInterfaceLookup.FindFirst<ICombatMatchState>());
        }
    }
}
