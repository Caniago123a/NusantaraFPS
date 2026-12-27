using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PrototypeEnemySpawnerLifecycleTests
    {
        private GameObject managerObject;
        private GameObject spawnerObject;
        private Component manager;
        private Component spawner;
        private Type managerType;
        private Type spawnerType;
        private Type markerType;

        [SetUp]
        public void SetUp()
        {
            managerType = Type.GetType("TeamDeathmatchManager, NusantaraFPS.Match");
            spawnerType = Type.GetType("PrototypeEnemySpawner, NusantaraFPS.Match");
            markerType = Type.GetType("PrototypeBotMarker, NusantaraFPS.Match");
            Assert.IsNotNull(managerType);
            Assert.IsNotNull(spawnerType);
            Assert.IsNotNull(markerType);

            managerObject = new GameObject("Spawner Lifecycle Manager");
            manager = managerObject.AddComponent(managerType);
            Invoke(manager, "BeginMatch");

            spawnerObject = new GameObject("Spawner Lifecycle Subject");
            spawner = spawnerObject.AddComponent(spawnerType);
            SetField(spawner, "enemyCount", 2);
            SetField(spawner, "respawnDelay", 0.5f);
            Invoke(spawner, "Start");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>())
            {
                if (obj != null && obj.GetComponent(markerType) != null)
                    UnityEngine.Object.DestroyImmediate(obj);
            }
            if (spawnerObject != null) UnityEngine.Object.DestroyImmediate(spawnerObject);
            if (managerObject != null) UnityEngine.Object.DestroyImmediate(managerObject);
        }

        [Test]
        public void Update_WaitsUntilManagerBeginsMatchBeforeInitialWave()
        {
            Invoke(manager, "FinishMatch");
            Invoke(spawner, "Update");
            Assert.AreEqual(0, CountMarkedBots());

            Invoke(manager, "BeginMatch");
            Invoke(spawner, "Update");
            Assert.AreEqual(2, CountMarkedBots());
        }

        [Test]
        public void Update_SpawnsInitialWaveOnlyOnce()
        {
            Invoke(spawner, "Update");
            Assert.AreEqual(2, CountMarkedBots());

            Invoke(spawner, "Update");
            Assert.AreEqual(2, CountMarkedBots());
        }

        [Test]
        public void Update_ReplacesEliminatedBotAfterRespawnCheck()
        {
            Invoke(spawner, "Update");
            Assert.AreEqual(2, CountMarkedBots());

            DestroyOneMarkedBot();
            SetField(spawner, "nextRespawnCheck", 0f);
            Invoke(spawner, "Update");

            Assert.AreEqual(2, CountMarkedBots());
        }

        [Test]
        public void Update_DoesNotSpawnOrReplaceBotsAfterMatchFinished()
        {
            Invoke(spawner, "Update");
            Assert.AreEqual(2, CountMarkedBots());

            Invoke(manager, "FinishMatch");
            DestroyOneMarkedBot();
            SetField(spawner, "nextRespawnCheck", 0f);
            Invoke(spawner, "Update");

            Assert.AreEqual(1, CountMarkedBots());
        }

        private int CountMarkedBots()
        {
            int count = 0;
            foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>())
            {
                if (obj != null && obj.GetComponent(markerType) != null)
                    count++;
            }
            return count;
        }

        private void DestroyOneMarkedBot()
        {
            foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>())
            {
                if (obj != null && obj.GetComponent(markerType) != null)
                {
                    UnityEngine.Object.DestroyImmediate(obj);
                    return;
                }
            }
            Assert.Fail("Expected a marked practice bot to destroy.");
        }

        private static void SetField(Component target, string fieldName, object value)
        {
            target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(target, value);
        }

        private static void Invoke(Component target, string method)
        {
            target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Invoke(target, null);
        }
    }
}
