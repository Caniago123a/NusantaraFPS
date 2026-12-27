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


    [Test]
    public void Roster_RejectsNullInputNegativeVersionAndInvalidRoomId()
    {
        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            "room", -1, false, new NusantaraRoomParticipant[0], out _, out _));
        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            " ", 0, false, new NusantaraRoomParticipant[0], out _, out _));
        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 0, false, null, out _, out _));
    }

    [Test]
    public void Roster_RejectsNullParticipantAndMoreThanTenPlayers()
    {
        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 0, false, new NusantaraRoomParticipant[] { null }, out _, out _));

        var tooMany = new List<NusantaraRoomParticipant>();
        for (int i = 0; i < 11; i++)
            tooMany.Add(new NusantaraRoomParticipant(
                "account-" + i, "participant-" + i, "Player " + i,
                NusantaraParticipantConnectionState.Connected));

        Assert.IsFalse(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 0, false, tooMany, out _, out _));
    }

    [Test]
    public void Snapshot_CopiesInputAndExposesReadOnlyParticipants()
    {
        var source = new List<NusantaraRoomParticipant>
        {
            new NusantaraRoomParticipant("a1", "p1", "One", NusantaraParticipantConnectionState.Connected)
        };
        Assert.IsTrue(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 4, false, source, out var snapshot, out var error), error);

        source.Add(new NusantaraRoomParticipant(
            "a2", "p2", "Two", NusantaraParticipantConnectionState.Connected));
        Assert.AreEqual(1, snapshot.PlayerCount);

        var readOnly = snapshot.Participants as IList<NusantaraRoomParticipant>;
        Assert.IsNotNull(readOnly);
        Assert.Throws<NotSupportedException>(() => readOnly.Add(
            new NusantaraRoomParticipant("a3", "p3", "Three", NusantaraParticipantConnectionState.Connected)));
    }

    [Test]
    public void StartReadiness_RejectsNullAndUnlockedRoster()
    {
        Assert.IsFalse(NusantaraRoomStartReadiness.TryValidate(null, out _));
        Assert.IsTrue(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 1, false, CreateLockedRoster(), out var unlocked, out var error), error);
        Assert.IsFalse(NusantaraRoomStartReadiness.TryValidate(unlocked, out _));
    }

    [Test]
    public void ConnectedParticipants_RequiresReadyLockedRosterAndExactMembership()
    {
        var roster = CreateLockedRoster();
        Assert.IsTrue(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 3, true, roster, out var snapshot, out var createError), createError);

        var connectedIds = new List<string>();
        foreach (var participant in roster)
            connectedIds.Add(participant.ParticipantId);

        Assert.IsTrue(NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
            snapshot, connectedIds, out var validError), validError);

        var duplicateIds = new List<string>(connectedIds);
        duplicateIds[0] = duplicateIds[1];
        Assert.IsFalse(NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
            snapshot, duplicateIds, out _));

        var missingId = new List<string>(connectedIds);
        missingId.RemoveAt(0);
        Assert.IsFalse(NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
            snapshot, missingId, out _));

        Assert.IsTrue(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 4, false, roster, out var unlockedSnapshot, out var unlockedError), unlockedError);
        Assert.IsFalse(NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
            unlockedSnapshot, connectedIds, out _));

        var disconnectedRoster = CreateLockedRoster();
        disconnectedRoster[0] = new NusantaraRoomParticipant(
            "account-g-0", "participant-g-0", "Garuda 0",
            NusantaraParticipantConnectionState.Reconnecting, true, GameTeam.Garuda);
        Assert.IsTrue(NusantaraRoomRosterSnapshot.TryCreate(
            "room", 5, true, disconnectedRoster, out var disconnectedSnapshot, out var disconnectedError), disconnectedError);
        var disconnectedIds = new List<string>();
        foreach (var participant in disconnectedRoster)
            disconnectedIds.Add(participant.ParticipantId);
        Assert.IsFalse(NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
            disconnectedSnapshot, disconnectedIds, out _));
    }

    [Test]
    public void TeamAssignment_RejectsNullAndBlankPlayerIds()
    {
        Assert.IsFalse(NusantaraTeamAssignment.TryCreateBalancedTeams(
            null, out var nullResult, out _));
        Assert.AreEqual(0, nullResult.Count);

        var blankId = new List<string> { " ", "2", "3", "4", "5", "6", "7", "8", "9", "10" };
        Assert.IsFalse(NusantaraTeamAssignment.TryCreateBalancedTeams(
            blankId, out var blankResult, out _));
        Assert.AreEqual(0, blankResult.Count);
    }


    [Test]
    public void TeamAssignment_TrimsPlayerIdsBeforeCreatingAssignments()
    {
        var ids = new List<string>
        {
            " p01 ", "p02", "p03", "p04", "p05",
            "p06", "p07", "p08", "p09", "p10 "
        };

        Assert.IsTrue(NusantaraTeamAssignment.TryCreateBalancedTeams(
            ids, out var assignments, out var error), error);
        Assert.IsTrue(assignments.ContainsKey("p01"));
        Assert.IsTrue(assignments.ContainsKey("p10"));
        Assert.IsFalse(assignments.ContainsKey(" p01 "));
    }

    [Test]
    public void TeamAssignment_RejectsIdsThatDuplicateAfterTrimming()
    {
        var ids = new List<string>
        {
            "player-1", " player-1 ", "p03", "p04", "p05",
            "p06", "p07", "p08", "p09", "p10"
        };

        Assert.IsFalse(NusantaraTeamAssignment.TryCreateBalancedTeams(
            ids, out var assignments, out _));
        Assert.AreEqual(0, assignments.Count);
    }

    private static void CreateIdentityBindingFixture(
        out NusantaraRoomRosterSnapshot roster,
        out List<NusantaraSessionMemberIdentity> sessionMembers,
        out Dictionary<string, GameTeam> assignments,
        out List<string> spawnedAccounts)
    {
        var participants = CreateLockedRoster();
        Assert.IsTrue(NusantaraRoomRosterSnapshot.TryCreate(
            "identity-room", 7, true, participants, out roster, out var error), error);

        sessionMembers = new List<NusantaraSessionMemberIdentity>();
        assignments = new Dictionary<string, GameTeam>(StringComparer.Ordinal);
        spawnedAccounts = new List<string>();
        foreach (var participant in roster.Participants)
        {
            sessionMembers.Add(new NusantaraSessionMemberIdentity(
                participant.AccountId, participant.ParticipantId));
            assignments.Add(participant.AccountId, participant.Team);
            spawnedAccounts.Add(participant.AccountId);
        }
    }

    [Test]
    public void IdentityBinding_AcceptsExactTrustedSessionRosterAssignmentsAndSpawnedPlayers()
    {
        CreateIdentityBindingFixture(out var roster, out var members, out var assignments, out var spawned);
        Assert.IsTrue(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out var error), error);
    }

    [Test]
    public void IdentityBinding_RejectsParticipantIdThatDoesNotMatchTrustedSessionMember()
    {
        CreateIdentityBindingFixture(out var roster, out var members, out var assignments, out var spawned);
        members[0] = new NusantaraSessionMemberIdentity("account-g-0", "different-session-participant");
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));
    }

    [Test]
    public void IdentityBinding_RejectsMissingOrExtraAssignmentAccount()
    {
        CreateIdentityBindingFixture(out var roster, out var members, out var assignments, out var spawned);
        assignments.Remove("account-g-0");
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));

        CreateIdentityBindingFixture(out roster, out members, out assignments, out spawned);
        assignments.Remove("account-g-0");
        assignments.Add("unlisted-account", GameTeam.Garuda);
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));
    }

    [Test]
    public void IdentityBinding_RejectsAssignmentTeamThatDiffersFromLockedRoster()
    {
        CreateIdentityBindingFixture(out var roster, out var members, out var assignments, out var spawned);
        assignments["account-g-0"] = GameTeam.Rajawali;
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));
    }

    [Test]
    public void IdentityBinding_RejectsSpawnedPlayerSetWithMissingOrDuplicateAccount()
    {
        CreateIdentityBindingFixture(out var roster, out var members, out var assignments, out var spawned);
        spawned[0] = "unlisted-account";
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));

        CreateIdentityBindingFixture(out roster, out members, out assignments, out spawned);
        spawned[0] = spawned[1];
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));
    }

    [Test]
    public void IdentityBinding_RejectsNullAndDuplicateTrustedSessionMembers()
    {
        CreateIdentityBindingFixture(out var roster, out var members, out var assignments, out var spawned);
        members[0] = null;
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));

        CreateIdentityBindingFixture(out roster, out members, out assignments, out spawned);
        members[0] = new NusantaraSessionMemberIdentity("account-g-1", "participant-g-0");
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));

        CreateIdentityBindingFixture(out roster, out members, out assignments, out spawned);
        members[0] = new NusantaraSessionMemberIdentity("account-g-0", "participant-g-1");
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));
    }

    [Test]
    public void IdentityBinding_RejectsAssignmentKeysThatAreNotCanonical()
    {
        CreateIdentityBindingFixture(out var roster, out var members, out var assignments, out var spawned);
        assignments.Remove("account-g-0");
        assignments.Add(" account-g-0 ", GameTeam.Garuda);
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));
    }

    [Test]
    public void IdentityBinding_RejectsCaseInsensitiveDictionaryWithNonCanonicalAccountKey()
    {
        CreateIdentityBindingFixture(out var roster, out var members, out var assignments, out var spawned);
        var caseInsensitiveAssignments = new Dictionary<string, GameTeam>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in assignments)
            caseInsensitiveAssignments.Add(
                pair.Key == "account-g-0" ? "ACCOUNT-G-0" : pair.Key,
                pair.Value);

        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, caseInsensitiveAssignments, spawned, out _));
    }

    [Test]
    public void IdentityBinding_NormalizesSpawnedAccountIdsButRejectsBlankIds()
    {
        CreateIdentityBindingFixture(out var roster, out var members, out var assignments, out var spawned);
        spawned[0] = " account-g-0 ";
        Assert.IsTrue(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out var error), error);

        spawned[0] = "   ";
        Assert.IsFalse(NusantaraRoomIdentityBinding.TryValidate(
            roster, members, assignments, spawned, out _));
    }


    [Test]
    public void TrustedIdentityResolution_AcceptsExactSessionToAccountMapping()
    {
        var sessionIds = new[] { "unity-player-a", "unity-player-b" };
        var mapping = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "unity-player-a", "account-a" },
            { "unity-player-b", "account-b" }
        };

        Assert.IsTrue(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            sessionIds, mapping, out var members, out var error), error);
        Assert.AreEqual(2, members.Count);
        Assert.AreEqual("account-a", members[0].AccountId);
        Assert.AreEqual("unity-player-a", members[0].ParticipantId);
    }

    [Test]
    public void TrustedIdentityResolution_RejectsMissingOrExtraMapping()
    {
        var sessionIds = new[] { "unity-a", "unity-b" };
        var missing = new Dictionary<string, string>
        {
            { "unity-a", "account-a" }
        };
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            sessionIds, missing, out _, out _));

        var extra = new Dictionary<string, string>
        {
            { "unity-a", "account-a" },
            { "unity-b", "account-b" },
            { "unity-c", "account-c" }
        };
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            sessionIds, extra, out _, out _));
    }

    [Test]
    public void TrustedIdentityResolution_RejectsDuplicateAccountsAndSessionIds()
    {
        var duplicateAccounts = new Dictionary<string, string>
        {
            { "unity-a", "same-account" },
            { "unity-b", "same-account" }
        };
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            new[] { "unity-a", "unity-b" }, duplicateAccounts, out _, out _));

        var mapping = new Dictionary<string, string>
        {
            { "unity-a", "account-a" }
        };
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            new[] { "unity-a", "unity-a" }, mapping, out _, out _));
    }

    [Test]
    public void TrustedIdentityResolution_RejectsBlankAndNonCanonicalIdentifiers()
    {
        var blankAccount = new Dictionary<string, string>
        {
            { "unity-a", " " }
        };
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            new[] { "unity-a" }, blankAccount, out _, out _));

        var paddedAccount = new Dictionary<string, string>
        {
            { "unity-a", " account-a " }
        };
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            new[] { "unity-a" }, paddedAccount, out _, out _));

        var paddedPlayer = new Dictionary<string, string>
        {
            { "unity-a", "account-a" }
        };
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            new[] { " unity-a " }, paddedPlayer, out _, out _));
    }

    [Test]
    public void TrustedIdentityResolution_RejectsNullOrEmptySnapshots()
    {
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            null, new Dictionary<string, string>(), out _, out _));
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            new string[0], new Dictionary<string, string>(), out _, out _));
        Assert.IsFalse(NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers(
            new[] { "unity-a" }, null, out _, out _));
    }

    private static int CountTeam(Dictionary<string, GameTeam> assignments, GameTeam team)
    {
        int count = 0;
        foreach (var pair in assignments)
            if (pair.Value == team) count++;
        return count;
    }
}
