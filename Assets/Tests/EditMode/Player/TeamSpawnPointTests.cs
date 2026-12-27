using System;
using NUnit.Framework;
using UnityEngine;

namespace NusantaraFPS.Player.Tests
{
    public sealed class TeamSpawnPointTests
    {
        private GameObject spawnObject;
        private TeamSpawnPoint spawnPoint;

        [SetUp]
        public void SetUp()
        {
            spawnObject = new GameObject("Team Spawn Point Test");
            spawnPoint = spawnObject.AddComponent<TeamSpawnPoint>();
        }

        [TearDown]
        public void TearDown()
        {
            if (spawnObject != null)
                UnityEngine.Object.DestroyImmediate(spawnObject);
        }

        [TestCase(GameTeam.Garuda)]
        [TestCase(GameTeam.Rajawali)]
        public void SetTeam_AcceptsOfficialTeams(GameTeam team)
        {
            Assert.DoesNotThrow(() => spawnPoint.SetTeam(team));
            Assert.AreEqual(team, spawnPoint.Team);
        }

        [Test]
        public void SetTeam_RejectsUnknownTeamValue()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => spawnPoint.SetTeam((GameTeam)999));
        }
    }
}
