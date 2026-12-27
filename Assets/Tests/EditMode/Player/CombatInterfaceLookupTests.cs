using NUnit.Framework;
using System;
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
            Assert.IsNull(CombatInterfaceLookup.FindUnique<ICombatMatchState>(Array.Empty<MonoBehaviour>()));
        }

        [Test]
        public void FindFirst_ReturnsTheOnlyMatchManager()
        {
            firstManagerObject = new GameObject("Unique Combat Match Manager");
            TeamDeathmatchManager manager = firstManagerObject.AddComponent<TeamDeathmatchManager>();

            Assert.AreSame(manager, CombatInterfaceLookup.FindUnique<ICombatMatchState>(new MonoBehaviour[] { manager }));
        }

        [Test]
        public void FindFirst_FailsClosedWhenMultipleMatchManagersExist()
        {
            firstManagerObject = new GameObject("First Combat Match Manager");
            secondManagerObject = new GameObject("Second Combat Match Manager");
            firstManagerObject.AddComponent<TeamDeathmatchManager>();
            secondManagerObject.AddComponent<TeamDeathmatchManager>();

            Assert.IsNull(CombatInterfaceLookup.FindUnique<ICombatMatchState>(new MonoBehaviour[] { firstManagerObject.GetComponent<TeamDeathmatchManager>(), secondManagerObject.GetComponent<TeamDeathmatchManager>() }));
        }
    }
}
