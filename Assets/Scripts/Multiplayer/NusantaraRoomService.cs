using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Multiplayer;
using NusantaraFPS.Player;
using UnityEngine;

/// <summary>
/// Starter service for creating and joining NusantaraFPS 10-player rooms.
/// This manages sessions and Relay setup only; it does not synchronize FPS gameplay.
/// </summary>
public class NusantaraRoomService : MonoBehaviour
{
    public const int RoomCapacity = 10;
    public const int MinimumPasswordLength = 8;
    public const int MaximumPasswordLength = 64;
    private const string SessionType = "nusantarafps-room";

    private ISession activeSession;
    private ISession subscribedSession;
    private Action sessionChangedHandler;
    private Action<string> sessionPlayerJoinedHandler;
    private Action<string> sessionPlayerLeftHandler;
    private Action sessionPlayerPropertiesChangedHandler;
    private Action sessionRemovedHandler;
    private Action sessionDeletedHandler;
    private Action<SessionState> sessionStateChangedHandler;
    // Service-level guard: UI button guards alone cannot protect callers that
    // invoke create/join/leave through another path while an async request waits.
    private bool isRoomOperationInProgress;

    public event Action<string> StatusChanged;
    public event Action<string> RoomCodeReady;
    public event Action<int, int> PlayerCountChanged;

    private void AttachSessionEvents(ISession session)
    {
        if (session == null)
            return;

        if (subscribedSession != null)
            DetachSessionEvents(subscribedSession);

        subscribedSession = session;
        sessionChangedHandler = () => PublishCurrentPlayerCount(session);
        sessionPlayerJoinedHandler = _ => PublishCurrentPlayerCount(session);
        sessionPlayerLeftHandler = _ => PublishCurrentPlayerCount(session);
        sessionPlayerPropertiesChangedHandler = () => PublishCurrentPlayerCount(session);
        sessionRemovedHandler = () => OnSessionRemovedFromLocalPlayer(session);
        sessionDeletedHandler = () => OnSessionDeleted(session);
        sessionStateChangedHandler = state => OnSessionStateChanged(session, state);

        session.Changed += sessionChangedHandler;
        session.PlayerJoined += sessionPlayerJoinedHandler;
        session.PlayerHasLeft += sessionPlayerLeftHandler;
        session.PlayerPropertiesChanged += sessionPlayerPropertiesChangedHandler;
        session.RemovedFromSession += sessionRemovedHandler;
        session.Deleted += sessionDeletedHandler;
        session.StateChanged += sessionStateChangedHandler;
    }

    private void DetachSessionEvents(ISession session)
    {
        if (session == null || !ReferenceEquals(subscribedSession, session))
            return;

        session.Changed -= sessionChangedHandler;
        session.PlayerJoined -= sessionPlayerJoinedHandler;
        session.PlayerHasLeft -= sessionPlayerLeftHandler;
        session.PlayerPropertiesChanged -= sessionPlayerPropertiesChangedHandler;
        session.RemovedFromSession -= sessionRemovedHandler;
        session.Deleted -= sessionDeletedHandler;
        session.StateChanged -= sessionStateChangedHandler;

        subscribedSession = null;
        sessionChangedHandler = null;
        sessionPlayerJoinedHandler = null;
        sessionPlayerLeftHandler = null;
        sessionPlayerPropertiesChangedHandler = null;
        sessionRemovedHandler = null;
        sessionDeletedHandler = null;
        sessionStateChangedHandler = null;
    }

    private void OnSessionRemovedFromLocalPlayer(ISession session)
    {
        if (!ReferenceEquals(activeSession, session)) return;
        ClearActiveSession(session);
        SetStatus("Kamu sudah tidak menjadi anggota room.");
    }

    private void OnSessionDeleted(ISession session)
    {
        if (!ReferenceEquals(activeSession, session)) return;
        ClearActiveSession(session);
        SetStatus("Room sudah ditutup oleh host atau layanan.");
    }

    private void OnSessionStateChanged(ISession session, SessionState state)
    {
        if (!ReferenceEquals(activeSession, session)) return;

        if (state == SessionState.Disconnected || state == SessionState.Deleted)
        {
            ClearActiveSession(session);
            SetStatus(state == SessionState.Deleted
                ? "Room sudah tidak tersedia."
                : "Koneksi ke room terputus.");
        }
        else
        {
            PublishCurrentPlayerCount(session);
        }
    }

    private void PublishCurrentPlayerCount(ISession session)
    {
        if (!ReferenceEquals(activeSession, session)) return;
        PlayerCountChanged?.Invoke(session.PlayerCount, session.MaxPlayers);
    }

    private void ClearActiveSession(ISession session)
    {
        if (session == null || !ReferenceEquals(activeSession, session))
            return;

        DetachSessionEvents(session);
        activeSession = null;
        PlayerCountChanged?.Invoke(0, RoomCapacity);
        RoomCodeReady?.Invoke(string.Empty);
    }

    /// <summary>
    /// Returns the current authenticated Unity session player IDs from the SDK
    /// snapshot. These IDs prove session membership only; they are not silently
    /// promoted to Nusantara's canonical game AccountId without an account backend.
    /// </summary>
    public bool TryGetConnectedSessionPlayerIds(
        out IReadOnlyList<string> playerIds,
        out string error)
    {
        playerIds = Array.Empty<string>();
        error = string.Empty;

        if (activeSession == null)
        {
            error = "Belum bergabung ke room.";
            return false;
        }

        var ids = new List<string>(activeSession.Players.Count);
        var uniqueIds = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
        foreach (IReadOnlyPlayer player in activeSession.Players)
        {
            if (player == null || string.IsNullOrWhiteSpace(player.Id) ||
                !uniqueIds.Add(player.Id))
            {
                error = "Snapshot anggota session memiliki ID kosong atau duplikat.";
                return false;
            }

            ids.Add(player.Id);
        }

        if (ids.Count != activeSession.PlayerCount)
        {
            error = "Snapshot anggota session belum konsisten dengan jumlah pemain SDK.";
            return false;
        }

        playerIds = ids.AsReadOnly();
        return true;
    }

    public bool IsInRoom => activeSession != null;
    public string CurrentRoomCode => activeSession != null ? activeSession.Code : string.Empty;
    public int CurrentPlayerCount => activeSession != null ? activeSession.PlayerCount : 0;
    public int CurrentRoomCapacity => activeSession != null ? activeSession.MaxPlayers : RoomCapacity;
    public bool CurrentRoomIsPrivate => activeSession != null && activeSession.IsPrivate;
    public bool CurrentRoomHasPassword => activeSession != null && activeSession.HasPassword;

    /// <summary>
    /// Performs a local pre-start consistency check between the active Unity
    /// session and a validated 5v5 roster snapshot. This does not prove the
    /// caller is the host, lock the roster, or start/synchronize gameplay.
    /// The authoritative host/server must repeat all checks before starting.
    /// </summary>
    public bool TryValidateCurrentRoomStart(
        NusantaraRoomRosterSnapshot roster,
        out string error)
    {
        error = string.Empty;

        if (activeSession == null)
        {
            error = "Belum bergabung ke room.";
            return false;
        }

        if (activeSession.MaxPlayers != RoomCapacity)
        {
            error = "Kapasitas room tidak sesuai format 5v5.";
            return false;
        }

        if (activeSession.PlayerCount != RoomCapacity)
        {
            error = "Room harus berisi tepat 10 pemain yang terhubung.";
            return false;
        }

        if (roster == null || roster.PlayerCount != activeSession.PlayerCount)
        {
            error = "Jumlah pemain pada roster tidak sesuai dengan jumlah pemain room.";
            return false;
        }

        if (!NusantaraRoomStartReadiness.TryValidate(roster, out error))
            return false;

        if (!TryGetConnectedSessionPlayerIds(out IReadOnlyList<string> connectedIds, out error))
            return false;

        return NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
            roster, connectedIds, out error);
    }

    /// <summary>
    /// Uses the shared player authentication bootstrap so room, profile, and
    /// wallet operations cannot race separate Unity Services sign-in flows.
    /// </summary>
    public async Task InitializeAsync()
    {
        await PlayerAuthenticationBootstrap.Shared.EnsureSignedInAsync();
        SetStatus("Terhubung ke layanan multiplayer.");
    }

    /// <summary>
    /// Create a 10-player room. Password is optional; when supplied it must be 8-64 characters.
    /// The join code is generated by Unity Multiplayer Services.
    /// </summary>
    public async Task CreateRoomAsync(string roomName, bool isPrivate, string password)
    {
        ValidatePassword(password);
        BeginRoomOperation(requireNoActiveRoom: true);

        try
        {
            await InitializeAsync();

            var options = new SessionOptions
            {
                Name = string.IsNullOrWhiteSpace(roomName) ? "NusantaraFPS Room" : roomName.Trim(),
                Type = SessionType,
                MaxPlayers = RoomCapacity,
                IsPrivate = isPrivate,
                Password = string.IsNullOrEmpty(password) ? null : password
            }.WithPlayerMapping().WithRelayNetwork();

            activeSession = await MultiplayerService.Instance.CreateSessionAsync(options);
            AttachSessionEvents(activeSession);
            SetStatus("Room berhasil dibuat. Bagikan kode kepada teman.");
            RoomCodeReady?.Invoke(activeSession.Code);
            PlayerCountChanged?.Invoke(activeSession.PlayerCount, activeSession.MaxPlayers);
        }
        catch (Exception exception)
        {
            ClearActiveSession(activeSession);
            SetStatus("Gagal membuat room: " + exception.Message);
            Debug.LogException(exception);
            throw;
        }
        finally
        {
            EndRoomOperation();
        }
    }

    /// <summary>Join an existing room using its code and optional password.</summary>
    public async Task JoinRoomAsync(string joinCode, string password)
    {
        ValidatePassword(password);

        if (string.IsNullOrWhiteSpace(joinCode))
            throw new ArgumentException("Kode room wajib diisi.", nameof(joinCode));

        BeginRoomOperation(requireNoActiveRoom: true);
        try
        {
            await InitializeAsync();

            var options = new JoinSessionOptions
            {
                Type = SessionType,
                Password = string.IsNullOrEmpty(password) ? null : password
            }.WithPlayerMapping();

            string normalizedCode = joinCode.Trim().Replace(" ", string.Empty).ToUpperInvariant();
            activeSession = await MultiplayerService.Instance.JoinSessionByCodeAsync(normalizedCode, options);
            AttachSessionEvents(activeSession);
            SetStatus("Berhasil bergabung ke room.");
            RoomCodeReady?.Invoke(activeSession.Code);
            PlayerCountChanged?.Invoke(activeSession.PlayerCount, activeSession.MaxPlayers);
        }
        catch (Exception exception)
        {
            ClearActiveSession(activeSession);
            SetStatus("Gagal bergabung. Periksa kode, password, kapasitas room, dan koneksi internet.");
            Debug.LogException(exception);
            throw;
        }
        finally
        {
            EndRoomOperation();
        }
    }

    /// <summary>Leave the current room and release the local session membership.</summary>
    public async Task LeaveRoomAsync()
    {
        if (isRoomOperationInProgress)
            throw new InvalidOperationException("Operasi room lain masih berlangsung.");

        if (activeSession == null)
            return;

        BeginRoomOperation(requireNoActiveRoom: false);
        ISession sessionToLeave = activeSession;

        try
        {
            await sessionToLeave.LeaveAsync();
            ClearActiveSession(sessionToLeave);
            SetStatus("Kamu sudah keluar dari room.");
        }
        catch (Exception exception)
        {
            // Multiplayer Services SDK 2.6 can disconnect/remove the local
            // session even when LeaveAsync throws after a partial failure.
            // Inspect the authoritative local lifecycle state before deciding
            // whether the player can retry with this session reference.
            if (sessionToLeave.State == SessionState.Disconnected ||
                sessionToLeave.State == SessionState.Deleted)
            {
                ClearActiveSession(sessionToLeave);
                SetStatus("Sesi room sudah terputus meskipun proses keluar mengembalikan error.");
            }
            else
            {
                SetStatus("Gagal keluar dari room. Sesi masih aktif; coba lagi. " + exception.Message);
            }

            Debug.LogException(exception);
            throw;
        }
        finally
        {
            EndRoomOperation();
        }
    }

    private void OnDestroy()
    {
        // Do not leave callbacks subscribed to a service component that is gone.
        if (subscribedSession != null)
            DetachSessionEvents(subscribedSession);
    }

    private void BeginRoomOperation(bool requireNoActiveRoom)
    {
        if (isRoomOperationInProgress)
            throw new InvalidOperationException("Operasi room lain masih berlangsung.");

        if (requireNoActiveRoom)
            EnsureNoActiveRoom();

        isRoomOperationInProgress = true;
    }

    private void EndRoomOperation()
    {
        isRoomOperationInProgress = false;
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            return;

        if (password.Length < MinimumPasswordLength || password.Length > MaximumPasswordLength)
        {
            throw new ArgumentException(
                "Password room harus 8 sampai 64 karakter.",
                nameof(password));
        }
    }

    private void EnsureNoActiveRoom()
    {
        if (activeSession != null)
            throw new InvalidOperationException("Keluar dari room saat ini sebelum membuat atau bergabung ke room lain.");
    }

    private void SetStatus(string message)
    {
        StatusChanged?.Invoke(message);
        Debug.Log("[NusantaraFPS Multiplayer] " + message);
    }
}