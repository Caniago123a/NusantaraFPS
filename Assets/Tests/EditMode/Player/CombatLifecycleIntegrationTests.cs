using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace NusantaraFPS.Player.Tests
{
    public sealed class CombatLifecycleIntegrationTests
    {
        private GameObject managerObject;
        private GameObject attackerObject;
        private GameObject victimObject;
        private Type managerType;
        private Type identityType;
        private Type playerHealthType;
        private Type targetHealthType;

        [SetUp]
        public void SetUp()
        {
            managerType = Type.GetType("TeamDeathmatchManager, Assembly-CSharp");
            identityType = Type.GetType("TeamIdentity, Assembly-CSharp");
            playerHealthType = Type.GetType("PlayerHealth, Assembly-CSharp");
            targetHealthType = Type.GetType("TargetHealth, Assembly-CSharp");
            Assert.IsNotNull(managerType);
            Assert.IsNotNull(identityType);
            Assert.IsNotNull(playerHealthType);
            Assert.IsNotNull(targetHealthType);

            managerObject = new GameObject("Combat Lifecycle Test Manager");
            managerObject.AddComponent(managerType);
            attackerObject = CreateCombatant("Lifecycle Attacker", "Garuda", false);
            victimObject = CreateCombatant("Lifecycle Victim", "Rajawali", true);
        }

        [TearDown]
        public void TearDown()
        {
            if (managerObject != null) UnityEngine.Object.DestroyImmediate(managerObject);
            if (attackerObject != null) UnityEngine.Object.DestroyImmediate(attackerObject);
            if (victimObject != null) UnityEngine.Object.DestroyImmediate(victimObject);
        }

        [UnityTest]
        public IEnumerator PlayerHealth_DeathRespawnAndSecondLifeStayInOneManagerPath()
        {
            yield return null;
            Invoke(managerObject.GetComponent(managerType), "BeginMatch");

            Component health = victimObject.GetComponent(playerHealthType);
            playerHealthType.GetField("respawnDelay", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(health, 0.01f);

            Invoke(health, "TakeDamage", 100, attackerObject.GetComponent(identityType));
            Assert.IsTrue((bool)playerHealthType.GetProperty("IsDead").GetValue(health));
            Assert.AreEqual(1, GetStat(victimObject.GetComponent(identityType), "deaths"));
            Assert.AreEqual(1, GetStat(attackerObject.GetComponent(identityType), "kills"));
            Assert.AreEqual(1, GetManagerProperty("GarudaScore"));

            yield return new WaitForSeconds(0.05f);
            Assert.IsFalse((bool)playerHealthType.GetProperty("IsDead").GetValue(health));
            Assert.AreEqual(100, (int)playerHealthType.GetProperty("CurrentHealth").GetValue(health));

            Invoke(health, "TakeDamage", 100, attackerObject.GetComponent(identityType));
            Assert.AreEqual(2, GetStat(victimObject.GetComponent(identityType), "deaths"));
            Assert.AreEqual(2, GetStat(attackerObject.GetComponent(identityType), "kills"));
            Assert.AreEqual(2, GetManagerProperty("GarudaScore"));
        }

        [UnityTest]
        public IEnumerator PlayerHealth_FriendlyFireDoesNotChangeHealthOrStats()
        {
            yield return null;
            Invoke(managerObject.GetComponent(managerType), "BeginMatch");

            Component health = attackerObject.GetComponent(playerHealthType);
            Invoke(health, "TakeDamage", 25, attackerObject.GetComponent(identityType));

            Assert.AreEqual(100, (int)playerHealthType.GetProperty("CurrentHealth").GetValue(health));
            Assert.AreEqual(0, GetStat(attackerObject.GetComponent(identityType), "deaths"));
            Assert.AreEqual(0, GetManagerProperty("GarudaScore"));
        }

        [UnityTest]
        public IEnumerator TargetHealth_FriendlyFireRejectedAndEnemyEliminationScoresOnce()
        {
            yield return null;
            Invoke(managerObject.GetComponent(managerType), "BeginMatch");

            Component targetHealth = victimObject.GetComponent(targetHealthType);
            Component attackerIdentity = attackerObject.GetComponent(identityType);
            Component victimIdentity = victimObject.GetComponent(identityType);

            Invoke(targetHealth, "TakeDamage", 25, victimIdentity);
            Assert.AreEqual(0, GetManagerProperty("GarudaScore"));

            Invoke(targetHealth, "TakeDamage", 100, attackerIdentity);
            Assert.AreEqual(1, GetStat(victimIdentity, "deaths"));
            Assert.AreEqual(1, GetStat(attackerIdentity, "kills"));
            Assert.AreEqual(1, GetManagerProperty("GarudaScore"));
            yield return null;
        }

        private GameObject CreateCombatant(string objectName, string team, bool playerHealth)
        {
            GameObject obj = new GameObject(objectName);
            Component identity = obj.AddComponent(identityType);
            Invoke(identity, "SetTeam", Enum.Parse(Type.GetType("GameTeam, Assembly-CSharp"), team));
            if (playerHealth)
            {
                obj.AddComponent<CharacterController>();
                obj.AddComponent(playerHealthType);
                obj.AddComponent(targetHealthType);
            }
            else
            {
                obj.AddComponent(playerHealthType);
            }
            return obj;
        }

        private int GetStat(Component identity, string field)
        {
            object stats = managerType.GetMethod("GetPlayerStats").Invoke(
                managerObject.GetComponent(managerType), new object[] { identity });
            return (int)stats.GetType().GetField(field).GetValue(stats);
        }

        private int GetManagerProperty(string property)
        {
            return (int)managerType.GetProperty(property).GetValue(managerObject.GetComponent(managerType));
        }

        private static void Invoke(Component target, string method, params object[] args)
        {
            target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Invoke(target, args);
        }
    }
}
