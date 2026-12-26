using System;
using System.Collections.Generic;

/// <summary>
/// Applies a previously validated 5v5 assignment to local player objects.
/// The caller must obtain assignments from a trusted host/server. This class
/// does not authenticate IDs, create a network session, or provide authority.
/// </summary>
public static class NusantaraTeamIdentityBinder
{
    /// <summary>
    /// Applies exactly ten ID-to-team assignments to matching TeamIdentity
    /// components. All entries are validated before any component is changed.
    /// </summary>
    public static bool TryApply(
        IReadOnlyDictionary<string, GameTeam> assignments,
        IReadOnlyDictionary<string, TeamIdentity> playerIdentities,
        out string error)
    {
        error = string.Empty;

        if (assignments == null || playerIdentities == null)
        {
            error = "Data pembagian tim atau identitas pemain belum tersedia.";
            return false;
        }

        if (assignments.Count != NusantaraTeamAssignment.MatchPlayerCapacity ||
            playerIdentities.Count != NusantaraTeamAssignment.MatchPlayerCapacity)
        {
            error = "Penerapan tim membutuhkan tepat 10 pemain.";
            return false;
        }

        int garudaCount = 0;
        int rajawaliCount = 0;

        foreach (KeyValuePair<string, GameTeam> assignment in assignments)
        {
            if (string.IsNullOrWhiteSpace(assignment.Key))
            {
                error = "ID pemain tidak boleh kosong.";
                return false;
            }

            if (assignment.Value == GameTeam.Garuda)
                garudaCount++;
            else if (assignment.Value == GameTeam.Rajawali)
                rajawaliCount++;
            else
            {
                error = "Pembagian berisi identitas tim yang tidak dikenal.";
                return false;
            }

            if (!playerIdentities.TryGetValue(assignment.Key, out TeamIdentity identity) ||
                identity == null)
            {
                error = "Komponen identitas tidak ditemukan untuk pemain: " + assignment.Key;
                return false;
            }
        }

        if (garudaCount != NusantaraTeamAssignment.PlayersPerTeam ||
            rajawaliCount != NusantaraTeamAssignment.PlayersPerTeam)
        {
            error = "Pembagian tim harus tepat 5 Garuda dan 5 Rajawali.";
            return false;
        }

        foreach (KeyValuePair<string, GameTeam> assignment in assignments)
            playerIdentities[assignment.Key].SetTeam(assignment.Value);

        return true;
    }
}
