using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

/// <summary>
/// Connection state shown for a participant in a room roster.
/// This is presentation data; the trusted session/server layer owns transitions.
/// </summary>
public enum NusantaraParticipantConnectionState
{
    Connecting = 0,
    Connected = 1,
    Reconnecting = 2,
    Disconnected = 3,
    Removed = 4
}

/// <summary>
/// Immutable room participant data. AccountId is the stable internal account key;
/// ParticipantId is scoped to one room/session. DisplayName is presentation only.
/// </summary>
public sealed class NusantaraRoomParticipant
{
    public string AccountId { get; }
    public string ParticipantId { get; }
    public string DisplayName { get; }
    public GameTeam Team { get; }
    public bool HasTeamAssignment { get; }
    public NusantaraParticipantConnectionState ConnectionState { get; }

    public NusantaraRoomParticipant(
        string accountId,
        string participantId,
        string displayName,
        NusantaraParticipantConnectionState connectionState,
        bool hasTeamAssignment = false,
        GameTeam team = GameTeam.Garuda)
    {
        if (string.IsNullOrWhiteSpace(accountId))
            throw new ArgumentException("Account ID wajib diisi.", nameof(accountId));
        if (string.IsNullOrWhiteSpace(participantId))
            throw new ArgumentException("Participant ID wajib diisi.", nameof(participantId));
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Nama tampilan wajib diisi.", nameof(displayName));
        if (!Enum.IsDefined(typeof(NusantaraParticipantConnectionState), connectionState))
            throw new ArgumentOutOfRangeException(nameof(connectionState));
        if (hasTeamAssignment &&
            team != GameTeam.Garuda && team != GameTeam.Rajawali)
            throw new ArgumentOutOfRangeException(nameof(team));

        AccountId = accountId.Trim();
        ParticipantId = participantId.Trim();
        DisplayName = displayName.Trim();
        ConnectionState = connectionState;
        HasTeamAssignment = hasTeamAssignment;
        Team = team;
    }
}

/// <summary>
/// Immutable validated snapshot of a room roster. It can validate data received
/// from a trusted service, but cannot authenticate players or make assignments.
/// </summary>
public sealed class NusantaraRoomRosterSnapshot
{
    public const int MaximumPlayers = 10;
    public const int PlayersPerTeam = 5;

    private readonly ReadOnlyCollection<NusantaraRoomParticipant> participants;

    public string RoomId { get; }
    public long Version { get; }
    public bool IsLocked { get; }
    public IReadOnlyList<NusantaraRoomParticipant> Participants => participants;
    public int PlayerCount => participants.Count;
    public int GarudaCount { get; }
    public int RajawaliCount { get; }

    private NusantaraRoomRosterSnapshot(
        string roomId,
        long version,
        bool isLocked,
        List<NusantaraRoomParticipant> roster,
        int garudaCount,
        int rajawaliCount)
    {
        RoomId = roomId;
        Version = version;
        IsLocked = isLocked;
        participants = roster.AsReadOnly();
        GarudaCount = garudaCount;
        RajawaliCount = rajawaliCount;
    }

    /// <summary>
    /// Validates and copies a roster snapshot. Before lock, team assignments may
    /// be absent or partial. Once locked, exactly ten active participants and a
    /// five/five Garuda/Rajawali split are required.
    /// </summary>
    public static bool TryCreate(
        string roomId,
        long version,
        bool isLocked,
        IEnumerable<NusantaraRoomParticipant> roster,
        out NusantaraRoomRosterSnapshot snapshot,
        out string error)
    {
        snapshot = null;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(roomId))
        {
            error = "ID room wajib diisi.";
            return false;
        }

        if (version < 0)
        {
            error = "Versi roster tidak boleh negatif.";
            return false;
        }

        if (roster == null)
        {
            error = "Daftar pemain belum tersedia.";
            return false;
        }

        var copy = new List<NusantaraRoomParticipant>();
        var accountIds = new HashSet<string>(StringComparer.Ordinal);
        var participantIds = new HashSet<string>(StringComparer.Ordinal);
        int garuda = 0;
        int rajawali = 0;

        foreach (NusantaraRoomParticipant participant in roster)
        {
            if (participant == null)
            {
                error = "Roster tidak boleh berisi pemain kosong.";
                return false;
            }

            if (copy.Count >= MaximumPlayers)
            {
                error = "Room maksimal berisi 10 pemain.";
                return false;
            }

            if (!accountIds.Add(participant.AccountId))
            {
                error = "Akun pemain duplikat dalam room.";
                return false;
            }

            if (!participantIds.Add(participant.ParticipantId))
            {
                error = "ID peserta duplikat dalam room.";
                return false;
            }

            if (participant.HasTeamAssignment)
            {
                if (participant.Team == GameTeam.Garuda)
                    garuda++;
                else if (participant.Team == GameTeam.Rajawali)
                    rajawali++;
            }

            copy.Add(participant);
        }

        if (isLocked)
        {
            if (copy.Count != MaximumPlayers)
            {
                error = "Roster terkunci membutuhkan tepat 10 pemain.";
                return false;
            }

            if (garuda != PlayersPerTeam || rajawali != PlayersPerTeam)
            {
                error = "Roster terkunci harus berisi 5 Garuda dan 5 Rajawali.";
                return false;
            }

            foreach (NusantaraRoomParticipant participant in copy)
            {
                if (!participant.HasTeamAssignment)
                {
                    error = "Semua pemain harus memiliki tim sebelum roster dikunci.";
                    return false;
                }
            }
        }

        snapshot = new NusantaraRoomRosterSnapshot(
            roomId.Trim(), version, isLocked, copy, garuda, rajawali);
        return true;
    }
}
