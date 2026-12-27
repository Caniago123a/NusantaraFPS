using System;
using System.Collections.Generic;

/// <summary>
/// Trusted session membership identity pair. AccountId is stable across sessions;
/// ParticipantId is scoped to the active session. Values must come from a trusted
/// authentication/session adapter, never from display names or client input.
/// </summary>
public sealed class NusantaraSessionMemberIdentity
{
    public string AccountId { get; }
    public string ParticipantId { get; }

    public NusantaraSessionMemberIdentity(string accountId, string participantId)
    {
        if (string.IsNullOrWhiteSpace(accountId))
            throw new ArgumentException("Account ID wajib diisi.", nameof(accountId));
        if (string.IsNullOrWhiteSpace(participantId))
            throw new ArgumentException("Participant ID wajib diisi.", nameof(participantId));

        AccountId = accountId.Trim();
        ParticipantId = participantId.Trim();
    }
}

/// <summary>
/// Pure consistency gate joining a locked room roster to trusted session members,
/// the authoritative account-keyed team assignment, and spawned player account IDs.
/// This validates supplied data only; it does not authenticate its source or grant
/// server authority. Callers must obtain session members from a trusted adapter.
/// </summary>
public static class NusantaraRoomIdentityBinding
{
    public static bool TryValidate(
        NusantaraRoomRosterSnapshot roster,
        IReadOnlyList<NusantaraSessionMemberIdentity> trustedSessionMembers,
        IReadOnlyDictionary<string, GameTeam> assignmentsByAccountId,
        IReadOnlyCollection<string> spawnedPlayerAccountIds,
        out string error)
    {
        error = string.Empty;

        if (roster == null || !roster.IsLocked ||
            !NusantaraRoomStartReadiness.TryValidate(roster, out error))
        {
            if (string.IsNullOrEmpty(error))
                error = "Roster terkunci dan siap diperlukan.";
            return false;
        }

        int expectedCount = NusantaraRoomRosterSnapshot.MaximumPlayers;
        if (trustedSessionMembers == null || trustedSessionMembers.Count != expectedCount)
        {
            error = "Keanggotaan session tepercaya harus berisi tepat 10 pemain.";
            return false;
        }

        if (assignmentsByAccountId == null || assignmentsByAccountId.Count != expectedCount)
        {
            error = "Assignment harus berisi tepat 10 Account ID.";
            return false;
        }

        if (spawnedPlayerAccountIds == null || spawnedPlayerAccountIds.Count != expectedCount)
        {
            error = "Objek pemain harus memiliki tepat 10 Account ID.";
            return false;
        }

        var sessionByAccount = new Dictionary<string, string>(StringComparer.Ordinal);
        var sessionParticipantIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (NusantaraSessionMemberIdentity member in trustedSessionMembers)
        {
            if (member == null ||
                !sessionByAccount.TryAdd(member.AccountId, member.ParticipantId) ||
                !sessionParticipantIds.Add(member.ParticipantId))
            {
                error = "Keanggotaan session mengandung identitas kosong atau duplikat.";
                return false;
            }
        }

        var rosterAccounts = new HashSet<string>(StringComparer.Ordinal);
        var rosterParticipants = new HashSet<string>(StringComparer.Ordinal);
        foreach (NusantaraRoomParticipant participant in roster.Participants)
        {
            if (participant == null ||
                !rosterAccounts.Add(participant.AccountId) ||
                !rosterParticipants.Add(participant.ParticipantId))
            {
                error = "Roster mengandung identitas akun atau peserta duplikat.";
                return false;
            }

            if (!sessionByAccount.TryGetValue(participant.AccountId, out string sessionParticipantId) ||
                !string.Equals(sessionParticipantId, participant.ParticipantId, StringComparison.Ordinal))
            {
                error = "Identitas roster tidak cocok dengan anggota session tepercaya.";
                return false;
            }

            if (!assignmentsByAccountId.TryGetValue(participant.AccountId, out GameTeam assignedTeam) ||
                assignedTeam != participant.Team)
            {
                error = "Assignment tim tidak cocok dengan Account ID dan tim pada roster.";
                return false;
            }
        }

        if (sessionByAccount.Count != rosterAccounts.Count ||
            sessionParticipantIds.Count != rosterParticipants.Count)
        {
            error = "Keanggotaan session dan roster tidak memiliki himpunan identitas yang sama.";
            return false;
        }

        // Validate assignment keys with ordinal comparison independently of the
        // dictionary's comparer. A caller-supplied case-insensitive dictionary
        // must not make a non-canonical key appear to match a roster AccountId.
        var assignmentAccounts = new HashSet<string>(StringComparer.Ordinal);
        foreach (string accountId in assignmentsByAccountId.Keys)
        {
            if (string.IsNullOrWhiteSpace(accountId) ||
                !assignmentAccounts.Add(accountId) ||
                !rosterAccounts.Contains(accountId))
            {
                error = "Assignment memuat Account ID kosong, duplikat, atau tidak kanonis.";
                return false;
            }
        }

        if (!assignmentAccounts.SetEquals(rosterAccounts))
        {
            error = "Himpunan Account ID assignment tidak cocok persis dengan roster.";
            return false;
        }

        var spawnedAccounts = new HashSet<string>(StringComparer.Ordinal);
        foreach (string accountId in spawnedPlayerAccountIds)
        {
            if (string.IsNullOrWhiteSpace(accountId) ||
                !spawnedAccounts.Add(accountId.Trim()))
            {
                error = "Identitas objek pemain kosong atau duplikat.";
                return false;
            }
        }

        if (!spawnedAccounts.SetEquals(rosterAccounts))
        {
            error = "Objek pemain yang muncul tidak cocok persis dengan Account ID pada roster.";
            return false;
        }

        return true;
    }
}
