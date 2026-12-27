using System;
using System.Collections.Generic;
using NUnit.Framework;

public class NusantaraMultiplayerContractTests
{
    private static List<NusantaraRoomParticipant> CreateLockedRoster()
    {
        var roster = new List<NusantaraRoomParticipant>();
        for (int i = 0; i < 5; i++)
        {
            roster.Add(new NusantaraRoomParticipant(
                "account-g-" + i, "participant-g-" + i, "Garuda " + i,
                NusantaraParticipantConnectionState.Connected, true, GameTeam.Garuda));
            roster.Add(new NusantaraRoomParticipant(
                "account-r-" + i, "participant-r-" + i, "Rajawali " + i,
                NusantaraParticipantConnectionState.Connected, true, GameTeam.Rajawali));
        }
        return roster;
    }

    [Test]
    public void Participant_RejectsBlankAccountId()
    {
        Assert.Throws<ArgumentException>(() => new NusantaraRoomParticipant(
            " ", "participant-1", "Player", NusantaraParticipantConnectionState.Connected));
    }

    [Test]
    public void UnlockedRoster_AllowsPartialUnassignedParticipants()
    {
        var roster = new[]
        {
            new NusantaraRoomParticipant("a1", "p1", "One", NusantaraParticipantConnectionState.Connected),
            new NusantaraRoomParticipant("a2", "p2", "Two", NusantaraParticipantConnectionState.Connecting)
        };

        Assert.IsTrue(NusantaraRoomRosterSnapshot.TryCreate(
            "room-1", 1, false, roster, out var snapshot, out var error), error);
        Assert.AreEqual(2, snapshot.PlayerCount);
        Assert.IsFalse(snapshot.IsLocked);
    }

    [Test]
    public void Roster_RejectsDuplicateAccountAndParticipantIds()
    {
        var duplicateAccount = new[]
        {
            new NusantaraRoomParticipant("same", "p1", "One", NusantaraParticipantConnectionState.Connected),
            new NusantaraRoomParticipant("same", "p2", "Two", NusantaraParticipantConnectionState.Connected)
        };
        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 0, false, duplicateAccount, out _, out _));

        var duplicateParticipant = new[]
        {
            new NusantaraRoomParticipant("a1", "same", "One", NusantaraParticipantConnectionState.Connected),
            new NusantaraRoomParticipant("a2", "same", "Two", NusantaraParticipantConnectionState.Connected)
        };
        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 0, false, duplicateParticipant, out _, out _));
    }

    [Test]
    public void LockedRoster_RequiresExactlyTenPlayersAndFivePerTeam()
    {
        var ninePlayers = CreateLockedRoster();
        ninePlayers.RemoveAt(0);
        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 1, true, ninePlayers, out _, out _));

        var wrongSplit = CreateLockedRoster();
        wrongSplit[0] = new NusantaraRoomParticipant(
            "account-g-0", "participant-g-0", "Garuda 0",
            NusantaraParticipantConnectionState.Connected, true, GameTeam.Rajawali);
        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 1, true, wrongSplit, out _, out _));
    }

    [Test]
    public void LockedRoster_RequiresEveryParticipantAssigned()
    {
        var roster = CreateLockedRoster();
        roster[0] = new NusantaraRoomParticipant(
            "account-g-0", "participant-g-0", "Garuda 0",
            NusantaraParticipantConnectionState.Connected);
        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 1, true, roster, out _, out _));
    }

    [Test]
    public void StartReadiness_RequiresAllTenConnected()
    {
        Assert.IsTrue(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 1, true, CreateLockedRoster(), out var readyRoster, out var createError), createError);
        Assert.IsTrue(NusantaraRoomStartReadiness.TryValidate(readyRoster, out var readyError), readyError);

        var disconnected = CreateLockedRoster();
        disconnected[0] = new NusantaraRoomParticipant(
            "account-g-0", "participant-g-0", "Garuda 0",
            NusantaraParticipantConnectionState.Reconnecting, true, GameTeam.Garuda);
        Assert.IsTrue(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 2, true, disconnected, out var disconnectedRoster, out var disconnectedError), disconnectedError);
        Assert.IsFalse(NusantaraRoomStartReadiness.TryValidate(disconnectedRoster, out _));
    }

    [Test]
    public void TeamAssignment_IsDeterministicAndFiveVersusFive()
    {
        var ids = new List<string> { "p10", "p02", "p01", "p03", "p04", "p05", "p06", "p07", "p08", "p09" };
        Assert.IsTrue(NusantaraTeamAssignment.TryCreateBalancedTeams(ids, out var first, out var firstError), firstError);
        ids.Reverse();
        Assert.IsTrue(NusantaraTeamAssignment.TryCreateBalancedTeams(ids, out var second, out var secondError), secondError);

        Assert.AreEqual(10, first.Count);
        Assert.AreEqual(5, CountTeam(first, GameTeam.Garuda));
        Assert.AreEqual(5, CountTeam(first, GameTeam.Rajawali));
        foreach (var pair in first)
            Assert.AreEqual(pair.Value, second[pair.Key]);
    }

    [Test]
    public void TeamAssignment_RejectsDuplicateAndWrongPlayerCount()
    {
        var duplicate = new List<string> { "same", "same", "3", "4", "5", "6", "7", "8", "9", "10" };
        Assert.IsFalse(NusantaraTeamAssignment.TryCreateBalancedTeams(duplicate, out var failed, out _));
        Assert.AreEqual(0, failed.Count);

        Assert.IsFalse(NusantaraTeamAssignment.TryCreateBalancedTeams(
            new[] { "one", "two" }, out _, out _));
    }

    private static int CountTeam(Dictionary<string, GameTeam> assignments, GameTeam team)
    {
        int count = 0;
        foreach (var pair in assignments)
            if (pair.Value == team) count++;
        return count;
    }
}
