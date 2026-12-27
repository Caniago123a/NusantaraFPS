using System;
using System.Collections.Generic;

/// <summary>
/// Local validation gate for whether a locked room roster is ready to start.
/// The trusted host/server must call equivalent validation authoritatively.
/// This class does not start a match or verify network connectivity itself.
/// </summary>
public static class NusantaraRoomStartReadiness
{
    public static bool TryValidate(
        NusantaraRoomRosterSnapshot roster,
        out string error)
    {
        error = string.Empty;

        if (roster == null)
        {
            error = "Data roster room belum tersedia.";
            return false;
        }

        if (!roster.IsLocked)
        {
            error = "Pertandingan belum dapat dimulai sebelum roster dikunci.";
            return false;
        }

        if (roster.PlayerCount != NusantaraRoomRosterSnapshot.MaximumPlayers)
        {
            error = "Pertandingan 5v5 membutuhkan tepat 10 pemain.";
            return false;
        }

        if (roster.GarudaCount != NusantaraRoomRosterSnapshot.PlayersPerTeam ||
            roster.RajawaliCount != NusantaraRoomRosterSnapshot.PlayersPerTeam)
        {
            error = "Roster harus berisi tepat 5 Garuda dan 5 Rajawali.";
            return false;
        }

        for (int i = 0; i < roster.Participants.Count; i++)
        {
            NusantaraRoomParticipant participant = roster.Participants[i];

            if (participant == null || !participant.HasTeamAssignment)
            {
                error = "Semua pemain harus memiliki penetapan tim.";
                return false;
            }

            if (participant.ConnectionState != NusantaraParticipantConnectionState.Connected)
            {
                error = "Semua pemain harus berstatus terhubung sebelum pertandingan dimulai.";
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Requires a fully start-ready locked 5v5 roster and an exact set match
    /// between ParticipantId values and the currently connected session IDs.
    /// ParticipantId must come from trusted session membership, never client text.
    /// </summary>
    public static bool TryValidateConnectedParticipants(
        NusantaraRoomRosterSnapshot roster,
        IReadOnlyCollection<string> connectedParticipantIds,
        out string error)
    {
        error = string.Empty;

        // Keep this public entry point safe when called independently. Previously
        // callers could compare IDs successfully for an unlocked or disconnected
        // roster by bypassing TryValidate().
        if (!TryValidate(roster, out error))
            return false;

        if (connectedParticipantIds == null)
        {
            error = "Snapshot anggota session belum tersedia.";
            return false;
        }

        var connectedIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (string participantId in connectedParticipantIds)
        {
            if (string.IsNullOrWhiteSpace(participantId) || !connectedIds.Add(participantId))
            {
                error = "Snapshot anggota session memiliki ID kosong atau duplikat.";
                return false;
            }
        }

        if (connectedIds.Count != roster.PlayerCount)
        {
            error = "Jumlah ID peserta roster tidak sama dengan anggota session.";
            return false;
        }

        for (int i = 0; i < roster.Participants.Count; i++)
        {
            NusantaraRoomParticipant participant = roster.Participants[i];
            if (participant == null || !connectedIds.Contains(participant.ParticipantId))
            {
                error = "Roster berisi peserta yang bukan anggota session aktif.";
                return false;
            }
        }

        return true;
    }
}
