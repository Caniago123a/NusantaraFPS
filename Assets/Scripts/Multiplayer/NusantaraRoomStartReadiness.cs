/// <summary>
/// Local validation gate for whether a locked room roster is ready to start.
/// The trusted host/server must call equivalent validation authoritatively.
/// This class does not start a match or verify network connectivity itself.
/// </summary>
public static class NusantaraRoomStartReadiness
{
    /// <summary>
    /// A match is ready only when the snapshot is locked, contains exactly
    /// ten assigned participants in a 5/5 split, and every participant is
    /// currently reported as Connected.
    /// </summary>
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
}
