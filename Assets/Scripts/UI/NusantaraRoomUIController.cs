using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Connects the room service to a simple mobile-friendly Unity UI.
/// Assign the fields in the Inspector; this script does not generate a Canvas.
/// </summary>
public class NusantaraRoomUIController : MonoBehaviour
{
    [Header("Service")]
    [SerializeField] private NusantaraRoomService roomService;

    [Header("Create room")]
    [SerializeField] private TMP_InputField roomNameInput;
    [SerializeField] private TMP_InputField createPasswordInput;
    [SerializeField] private Toggle privateRoomToggle;
    [SerializeField] private Button createRoomButton;

    [Header("Join room")]
    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private TMP_InputField joinPasswordInput;
    [SerializeField] private Button joinRoomButton;

    [Header("Room status")]
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text roomCodeText;
    [SerializeField] private TMP_Text playerCountText;
    [SerializeField] private Button leaveRoomButton;

    private bool isBusy;

    private void Awake()
    {
        if (roomService == null)
            roomService = FindObjectOfType<NusantaraRoomService>();

        if (roomCodeText != null)
            roomCodeText.text = "Kode room: -";

        if (playerCountText != null)
            playerCountText.text = "Pemain: 0/10";

        if (leaveRoomButton != null)
            leaveRoomButton.interactable = false;

        SetStatus(roomService == null
            ? "Room service belum dipasang di scene."
            : "Siap. Buat room baru atau masukkan kode room.");
    }

    private void OnEnable()
    {
        if (createRoomButton != null)
            createRoomButton.onClick.AddListener(OnCreateRoomClicked);
        if (joinRoomButton != null)
            joinRoomButton.onClick.AddListener(OnJoinRoomClicked);
        if (leaveRoomButton != null)
            leaveRoomButton.onClick.AddListener(OnLeaveRoomClicked);

        if (roomService != null)
        {
            roomService.StatusChanged += SetStatus;
            roomService.RoomCodeReady += UpdateRoomCode;
            roomService.PlayerCountChanged += UpdatePlayerCount;

            // Rehydrate the visible room state when this UI is enabled after
            // the service has already created or joined a session.
            UpdateRoomCode(roomService.CurrentRoomCode);
            UpdatePlayerCount(roomService.CurrentPlayerCount, roomService.CurrentRoomCapacity);
        }
    }

    private void OnDisable()
    {
        if (createRoomButton != null)
            createRoomButton.onClick.RemoveListener(OnCreateRoomClicked);
        if (joinRoomButton != null)
            joinRoomButton.onClick.RemoveListener(OnJoinRoomClicked);
        if (leaveRoomButton != null)
            leaveRoomButton.onClick.RemoveListener(OnLeaveRoomClicked);

        if (roomService != null)
        {
            roomService.StatusChanged -= SetStatus;
            roomService.RoomCodeReady -= UpdateRoomCode;
            roomService.PlayerCountChanged -= UpdatePlayerCount;
        }
    }

    private async void OnCreateRoomClicked()
    {
        if (roomService == null)
        {
            SetStatus("Room service belum dipasang di scene.");
            return;
        }

        string roomName = roomNameInput != null ? roomNameInput.text : string.Empty;
        string password = createPasswordInput != null ? createPasswordInput.text : string.Empty;
        bool isPrivate = privateRoomToggle != null && privateRoomToggle.isOn;

        await RunBusyOperation(async () =>
        {
            await roomService.CreateRoomAsync(roomName, isPrivate, password);
            if (leaveRoomButton != null)
                leaveRoomButton.interactable = true;
        });
    }

    private async void OnJoinRoomClicked()
    {
        if (roomService == null)
        {
            SetStatus("Room service belum dipasang di scene.");
            return;
        }

        string joinCode = joinCodeInput != null ? joinCodeInput.text : string.Empty;
        string password = joinPasswordInput != null ? joinPasswordInput.text : string.Empty;

        await RunBusyOperation(async () =>
        {
            await roomService.JoinRoomAsync(joinCode, password);
            if (leaveRoomButton != null)
                leaveRoomButton.interactable = true;
        });
    }

    private async void OnLeaveRoomClicked()
    {
        if (roomService == null)
            return;

        await RunBusyOperation(async () =>
        {
            await roomService.LeaveRoomAsync();
            if (leaveRoomButton != null)
                leaveRoomButton.interactable = false;
            UpdateRoomCode(string.Empty);
            UpdatePlayerCount(0, NusantaraRoomService.RoomCapacity);
        });
    }

    private async Task RunBusyOperation(Func<Task> operation)
    {
        if (isBusy)
            return;

        isBusy = true;
        SetButtonsInteractable(false);
        try
        {
            await operation();
        }
        catch (Exception exception)
        {
            SetStatus("Operasi room gagal. Periksa koneksi dan konfigurasi Unity Services.");
            Debug.LogException(exception);
        }
        finally
        {
            isBusy = false;
            SetButtonsInteractable(true);

            if (leaveRoomButton != null)
                leaveRoomButton.interactable = roomService != null && roomService.IsInRoom;
        }
    }

    private void SetButtonsInteractable(bool value)
    {
        if (createRoomButton != null)
            createRoomButton.interactable = value;
        if (joinRoomButton != null)
            joinRoomButton.interactable = value;
        if (leaveRoomButton != null)
            leaveRoomButton.interactable = value && roomService != null && roomService.IsInRoom;
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }

    private void UpdateRoomCode(string code)
    {
        if (roomCodeText != null)
            roomCodeText.text = string.IsNullOrEmpty(code) ? "Kode room: -" : "Kode room: " + code;
    }

    private void UpdatePlayerCount(int current, int maximum)
    {
        if (playerCountText != null)
            playerCountText.text = "Pemain: " + current + "/" + maximum;

        if (leaveRoomButton != null && !isBusy)
            leaveRoomButton.interactable = roomService != null && roomService.IsInRoom;
    }
}
