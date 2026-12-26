using System;
using System.Collections.Generic;

/// <summary>
/// Applies a previously validated 5v5 team assignment to spawned player objects.
/// Call only with assignments received from the trusted match host/server.
/// This helper does not authenticate players or provide network authority.
/// </summary>
public static class NusantaraTeamRosterApplier
{
    public static bool TryApplyAssignments(
        IReadOnlyDictionary<string, GameTeam> assignments,
        IReadOnlyDictionary<string, TeamIdentity> playerIdentities,
        out string error)
    {
        error = string.Empty;

        if (assignments == null || playerIdentities == null)
        {
            error = "Data assignment atau identitas pemain belum tersedia.";
            return false;
        }

        if (assignments.Count != NusantaraTeamAssignment.MatchPlayerCapacity ||
            playerIdentities.Count != NusantaraTeamAssignment.MatchPlayerCapacity)
        {
            error = "Penerapan tim membutuhkan tepat 10 assignment dan 10 pemain.";
            return false;
        }

        int garudaCount = 0;
        int rajawaliCount = 0;
        var uniquePlayerObjects = new HashSet<TeamIdentity>();

        // Validate every entry before changing any TeamIdentity.
        foreach (KeyValuePair<string, GameTeam> assignment in assignments)
        {
            if (string.IsNullOrWhiteSpace(assignment.Key))
            {
                error = "ID pemain pada assignment tidak boleh kosong.";
                return false;
            }

            if (assignment.Value == GameTeam.Garuda)
                garudaCount++;
            else if (assignment.Value == GameTeam.Rajawali)
                rajawaliCount++;
            else
            {
                error = "Assignment berisi identitas tim yang tidak dikenal.";
                return false;
            }

            if (!playerIdentities.TryGetValue(assignment.Key, out TeamIdentity identity) ||
                identity == null)
            {
                error = "Identitas pemain tidak ditemukan untuk ID: " + assignment.Key;
                return false;
            }

            if (!uniquePlayerObjects.Add(identity))
            {
                error = "Satu objek pemain tidak boleh dipakai untuk beberapa ID akun.";
                return false;
            }
        }

        if (garudaCount != NusantaraTeamAssignment.PlayersPerTeam ||
            rajawaliCount != NusantaraTeamAssignment.PlayersPerTeam)
        {
            error = "Assignment harus berisi tepat 5 Garuda dan 5 Rajawali.";
            return false;
        }

        foreach (KeyValuePair<string, GameTeam> assignment in assignments)
            playerIdentities[assignment.Key].SetTeam(assignment.Value);

        return true;
    }
}
