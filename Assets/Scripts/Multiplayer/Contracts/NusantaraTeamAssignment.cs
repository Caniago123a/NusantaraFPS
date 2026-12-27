using System;
using System.Collections.Generic;

/// <summary>
/// Deterministic 5v5 roster builder for a full ten-player match.
/// The authoritative host/server must create and publish this roster;
/// clients must not independently decide or overwrite team assignments.
/// </summary>
public static class NusantaraTeamAssignment
{
    public const int PlayersPerTeam = 5;
    public const int MatchPlayerCapacity = PlayersPerTeam * 2;

    /// <summary>
    /// Builds a stable roster from exactly ten unique, non-empty player IDs.
    /// IDs are sorted ordinally so the same input set produces the same result.
    /// The first five IDs become Garuda; the next five become Rajawali.
    /// </summary>
    public static bool TryCreateBalancedTeams(
        IReadOnlyList<string> connectedPlayerIds,
        out Dictionary<string, GameTeam> assignments,
        out string error)
    {
        assignments = new Dictionary<string, GameTeam>(StringComparer.Ordinal);
        error = string.Empty;

        if (connectedPlayerIds == null)
        {
            error = "Daftar pemain belum tersedia.";
            return false;
        }

        if (connectedPlayerIds.Count != MatchPlayerCapacity)
        {
            error = "Pertandingan 5v5 membutuhkan tepat 10 pemain.";
            return false;
        }

        var sortedIds = new List<string>(MatchPlayerCapacity);
        var uniqueIds = new HashSet<string>(StringComparer.Ordinal);

        for (int i = 0; i < connectedPlayerIds.Count; i++)
        {
            string playerId = connectedPlayerIds[i];

            if (string.IsNullOrWhiteSpace(playerId))
            {
                error = "ID pemain tidak boleh kosong.";
                assignments.Clear();
                return false;
            }

            // Normalize before uniqueness checks so whitespace cannot create
            // two distinct keys for the same stable player identifier.
            playerId = playerId.Trim();

            if (!uniqueIds.Add(playerId))
            {
                error = "Daftar pemain mengandung ID duplikat setelah normalisasi.";
                assignments.Clear();
                return false;
            }

            sortedIds.Add(playerId);
        }

        sortedIds.Sort(StringComparer.Ordinal);

        for (int i = 0; i < sortedIds.Count; i++)
        {
            GameTeam team = i < PlayersPerTeam
                ? GameTeam.Garuda
                : GameTeam.Rajawali;

            assignments.Add(sortedIds[i], team);
        }

        return true;
    }
}
