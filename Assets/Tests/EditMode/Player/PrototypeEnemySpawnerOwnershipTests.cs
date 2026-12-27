using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PrototypeEnemySpawnerOwnershipTests
    {
        private GameObject spawnerObject;
        private Component spawner;
        private readonly List<GameObject> combatants = new List<GameObject>();
        private Type identityType;
        private Type markerType;
        private Type enemyChaseType;

        [SetUp]
        public void SetUp()
        {
            identityType = Type.GetType("TeamIdentity, NusantaraFPS.Combat");
            markerType = Type.GetType("PrototypeBotMarker, NusantaraFPS.Match");
            enemyChaseType = Type.GetType("EnemyChase, NusantaraFPS.Combat");
            Assert.IsNotNull(identityType);
            Assert.IsNotNull(markerType);
            Assert.IsNotNull(enemyChaseType);

            spawnerObject = new GameObject("Practice Spawner Ownership Test");
            spawner = spawnerObject.AddComponent(Type.GetType("PrototypeEnemySpawner, NusantaraFPS.Match"));
            Assert.IsNotNull(spawner);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject combatant in combatants)
            {
                if (combatant != null)
                    UnityEngine.Object.DestroyImmediate(combatant);
            }
            combatants.Clear();
            if (spawnerObject != null)
                UnityEngine.Object.DestroyImmediate(spawnerObject);
        }

        [Test]
        public void CountAlivePracticeBots_IncludesMarkedRajawaliBot()
        {
            CreateCombatant("Marked Rajawali Bot", "Rajawali", true);
            Assert.AreEqual(1, CountBots());
        }

        [Test]
        public void CountAlivePracticeBots_ExcludesUnmarkedRajawaliCombatant()
        {
            CreateCombatant("Unmarked Rajawali Combatant", "Rajawali", false);
            Assert.AreEqual(0, CountBots());
        }

        [Test]
        public void CountAlivePracticeBots_ExcludesMarkedGarudaCombatant()
        {
            CreateCombatant("Marked Garuda Combatant", "Garuda", true);
            Assert.AreEqual(0, CountBots());
        }

        [Test]
        public void CountAlivePracticeBots_DoesNotCountMarkerWithoutEnemyChase()
        {
            GameObject obj = new GameObject("Marker Without AI");
            combatants.Add(obj);
            obj.AddComponent(markerType);
            Component identity = obj.AddComponent(identityType);
            SetTeam(identity, "Rajawali");
            Assert.AreEqual(0, CountBots());
        }

        private void CreateCombatant(string objectName, string team, bool markedBot)
        {
            GameObject obj = new GameObject(objectName);
            combatants.Add(obj);
            Component identity = obj.AddComponent(identityType);
            SetTeam(identity, team);
            if (markedBot)
                obj.AddComponent(markerType);
            obj.AddComponent(enemyChaseType);
        }

        private void SetTeam(Component identity, string team)
        {
            Type gameTeamType = Type.GetType("GameTeam, NusantaraFPS.Contracts");
            identityType.GetMethod("SetTeam").Invoke(
                identity, new[] { Enum.Parse(gameTeamType, team) });
        }

        private int CountBots()
        {
            return (int)spawner.GetType().GetMethod(
                "CountAlivePracticeBots", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(spawner, null);
        }
    }
}
