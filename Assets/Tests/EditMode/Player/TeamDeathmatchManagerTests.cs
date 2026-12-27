using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;

namespace NusantaraFPS.Player.Tests
{
    public sealed class TeamDeathmatchManagerTests
    {
        private Type managerType;
        private Type identityType;
        private GameObject managerObject;
        private GameObject garudaObject;
        private GameObject rajawaliObject;
        private Component manager;
        private Component garuda;
        private Component rajawali;

        [SetUp]
        public void SetUp()
        {
            managerType = Type.GetType("TeamDeathmatchManager, NusantaraFPS.Match");
            identityType = Type.GetType("TeamIdentity, NusantaraFPS.Combat");
            Assert.IsNotNull(managerType, "TeamDeathmatchManager type was not found.");
            Assert.IsNotNull(identityType, "TeamIdentity type was not found.");

            managerObject = new GameObject("TDM Test Manager");
            manager = managerObject.AddComponent(managerType);
            garudaObject = new GameObject("Garuda Test Player");
            rajawaliObject = new GameObject("Rajawali Test Player");
            garuda = garudaObject.AddComponent(identityType);
            rajawali = rajawaliObject.AddComponent(identityType);

            identityType.GetMethod("SetTeam").Invoke(garuda, new[] { Enum.Parse(typeof(GameTeam), "Garuda") });
            identityType.GetMethod("SetTeam").Invoke(rajawali, new[] { Enum.Parse(typeof(GameTeam), "Rajawali") });
            Invoke("BeginMatch");
        }

        [TearDown]
        public void TearDown()
        {
            if (managerObject != null) UnityEngine.Object.DestroyImmediate(managerObject);
            if (garudaObject != null) UnityEngine.Object.DestroyImmediate(garudaObject);
            if (rajawaliObject != null) UnityEngine.Object.DestroyImmediate(rajawaliObject);
        }

        [Test]
        public void DuplicateElimination_OnlyCountsOncePerLife()
        {
            Eliminate(garuda, rajawali);
            Eliminate(garuda, rajawali);

            Assert.AreEqual(1, GetStat(rajawali, "deaths"));
            Assert.AreEqual(1, GetStat(garuda, "kills"));
            Assert.AreEqual(1, GetProperty("GarudaScore"));
        }

        [Test]
        public void Respawn_AllowsExactlyOneNewElimination()
        {
            Eliminate(garuda, rajawali);
            Invoke("RegisterPlayerRespawned", rajawali);
            Eliminate(garuda, rajawali);
            Eliminate(garuda, rajawali);

            Assert.AreEqual(2, GetStat(rajawali, "deaths"));
            Assert.AreEqual(2, GetStat(garuda, "kills"));
            Assert.AreEqual(2, GetProperty("GarudaScore"));
        }

        [Test]
        public void LegacyEliminationEntryPoint_UsesSameStatsAndScorePath()
        {
            Invoke("RegisterElimination", garuda, rajawali);

            Assert.AreEqual(1, GetStat(rajawali, "deaths"));
            Assert.AreEqual(1, GetStat(garuda, "kills"));
            Assert.AreEqual(1, GetProperty("GarudaScore"));
        }

        [Test]
        public void SameTeamElimination_DoesNotAwardKillOrTeamScore()
        {
            Invoke("RegisterPlayerElimination", garuda, CreateSameTeamPlayer());

            Assert.AreEqual(0, GetStat(garuda, "kills"));
            Assert.AreEqual(0, GetProperty("GarudaScore"));
        }

        [Test]
        public void BeginMatch_ResetsScoreAndLifeDeduplication()
        {
            Eliminate(garuda, rajawali);
            Invoke("BeginMatch");
            Eliminate(garuda, rajawali);

            Assert.AreEqual(1, GetProperty("GarudaScore"));
            Assert.AreEqual(1, GetStat(rajawali, "deaths"));
            Assert.AreEqual(1, GetStat(garuda, "kills"));
        }

        [Test]
        public void ScoreLimit_FinishesMatch()
        {
            managerType.GetField("scoreLimit", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(manager, 1);
            Eliminate(garuda, rajawali);

            Assert.IsTrue((bool)managerType.GetProperty("IsFinished").GetValue(manager));
            Assert.IsFalse((bool)managerType.GetProperty("IsRunning").GetValue(manager));
        }


        [Test]
        public void AssistCredit_RecentTeammateDamageCountsOnce()
        {
            Component assistant = CreateSameTeamPlayer();
            Invoke("RegisterPlayerDamage", assistant, rajawali);
            Eliminate(garuda, rajawali);
            Eliminate(garuda, rajawali);

            Assert.AreEqual(1, GetStat(assistant, "assists"));
            Assert.AreEqual(1, GetStat(garuda, "kills"));
            Assert.AreEqual(1, GetStat(rajawali, "deaths"));
        }

        [Test]
        public void NullAttacker_RecordsDeathWithoutKillOrScore()
        {
            Eliminate(null, rajawali);

            Assert.AreEqual(1, GetStat(rajawali, "deaths"));
            Assert.AreEqual(0, GetStat(garuda, "kills"));
            Assert.AreEqual(0, GetProperty("GarudaScore"));
        }

        [Test]
        public void FinishedMatch_RejectsLaterElimination()
        {
            Invoke("FinishMatch");
            Eliminate(garuda, rajawali);

            Assert.AreEqual(0, GetStat(rajawali, "deaths"));
            Assert.AreEqual(0, GetStat(garuda, "kills"));
            Assert.AreEqual(0, GetProperty("GarudaScore"));
        }

        [Test]
        public void TimerExpiry_EndsTiedMatchAsDraw()
        {
            int reportedWinner = int.MaxValue;
            UnityEvent<GameTeam> ended =
                (UnityEvent<GameTeam>)managerType.GetProperty("OnMatchEnded").GetValue(manager);
            ended.AddListener(winner => reportedWinner = (int)winner);

            managerType.GetField("<TimeRemaining>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic).SetValue(manager, 0f);
            Invoke("Update");

            Assert.IsTrue((bool)managerType.GetProperty("IsFinished").GetValue(manager));
            Assert.IsFalse((bool)managerType.GetProperty("IsRunning").GetValue(manager));
            Assert.AreEqual(-1, reportedWinner, "A tied score at timer expiry must be reported as a draw.");
        }

        private Component CreateSameTeamPlayer()
        {
            GameObject sameTeamObject = new GameObject("Same Team Test Player");
            sameTeamObject.transform.SetParent(managerObject.transform);
            Component sameTeam = sameTeamObject.AddComponent(identityType);
            identityType.GetMethod("SetTeam").Invoke(
                sameTeam, new[] { Enum.Parse(typeof(GameTeam), "Garuda") });
            return sameTeam;
        }

        private void Eliminate(Component attacker, Component victim)
        {
            Invoke("RegisterPlayerElimination", attacker, victim);
        }

        private void Invoke(string methodName, params object[] args)
        {
            managerType.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Invoke(manager, args);
        }

        private int GetProperty(string propertyName)
        {
            return (int)managerType.GetProperty(propertyName).GetValue(manager);
        }

        private int GetStat(Component player, string fieldName)
        {
            object stats = managerType.GetMethod("GetPlayerStats").Invoke(manager, new object[] { player });
            return (int)stats.GetType().GetField(fieldName).GetValue(stats);
        }
    }
}
