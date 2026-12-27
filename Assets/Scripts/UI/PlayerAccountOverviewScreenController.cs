using System;
using System.Threading;
using System.Threading.Tasks;
using NusantaraFPS.Player;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mobile-friendly view adapter for the read-only account overview.
/// A future composition root must call Configure with an approved service;
/// no backend endpoint or account identity is created by this component.
/// </summary>
public sealed class PlayerAccountOverviewScreenController : MonoBehaviour
{
    [Header("Account overview UI")]
    [SerializeField] private Text statusText;
    [SerializeField] private Text securityText;
    [SerializeField] private Text profileText;
    [SerializeField] private Button refreshButton;

    private PlayerAccountOverviewService service;
    private PlayerAccountOverviewLoadCoordinator coordinator;
    private bool isRefreshing;
    private bool isConfigured;

    /// <summary>
    /// Injects the already-composed read-only service. Safe to call from
    /// a scene composition root after its approved request transports exist.
    /// </summary>
    public void Configure(PlayerAccountOverviewService overviewService)
    {
        if (overviewService == null)
            throw new ArgumentNullException(nameof(overviewService));

        service = overviewService;
        isConfigured = true;

        if (isActiveAndEnabled)
        {
            isRefreshing = false;
            ReplaceCoordinator();
            _ = RefreshAsync();
        }
    }

    private void OnEnable()
    {
        if (refreshButton != null)
            refreshButton.onClick.AddListener(OnRefreshClicked);

        if (isConfigured)
        {
            ReplaceCoordinator();
            _ = RefreshAsync();
        }
        else
        {
            RenderMessage(
                "Layar akun belum dikonfigurasi.",
                "Layanan akun belum dihubungkan oleh komposisi aplikasi.",
                "Tidak ada data profil yang ditampilkan.");
        }
    }

    private void OnDisable()
    {
        if (refreshButton != null)
            refreshButton.onClick.RemoveListener(OnRefreshClicked);

        if (coordinator != null)
        {
            coordinator.Dispose();
            coordinator = null;
        }

        isRefreshing = false;
        SetRefreshInteractable(false);
    }

    private void OnRefreshClicked()
    {
        _ = RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        if (!isConfigured || service == null || !isActiveAndEnabled)
            return;

        if (coordinator == null)
            ReplaceCoordinator();

        if (isRefreshing)
            return;

        isRefreshing = true;
        SetRefreshInteractable(false);
        RenderMessage(
            "Memuat akun...",
            "Memeriksa status keamanan akun...",
            "Mengambil profil pemain...");

        PlayerAccountOverviewLoadCoordinator activeCoordinator = coordinator;
        try
        {
            PlayerAccountScreenSnapshot snapshot =
                await activeCoordinator.LoadLatestAsync(CancellationToken.None);

            if (this == null || !isActiveAndEnabled ||
                !ReferenceEquals(coordinator, activeCoordinator))
                return;

            PlayerAccountScreenPresentation presentation =
                PlayerAccountScreenPresentation.FromSnapshot(snapshot);
            RenderMessage(
                presentation.StatusText,
                presentation.SecurityText,
                presentation.ProfileText);
        }
        catch (OperationCanceledException)
        {
            // Screen was disabled or this load was superseded.
        }
        catch (Exception exception)
        {
            if (this != null && isActiveAndEnabled &&
                ReferenceEquals(coordinator, activeCoordinator))
            {
                RenderMessage(
                    "Terjadi kendala saat memuat akun.",
                    "Status keamanan belum dapat diverifikasi.",
                    "Silakan coba lagi nanti.");
                Debug.LogException(exception, this);
            }
        }
        finally
        {
            if (this != null && ReferenceEquals(coordinator, activeCoordinator))
            {
                isRefreshing = false;
                SetRefreshInteractable(isActiveAndEnabled && isConfigured);
            }
        }
    }

    private void ReplaceCoordinator()
    {
        if (coordinator != null)
            coordinator.Dispose();

        coordinator = new PlayerAccountOverviewLoadCoordinator(service);
    }

    private void RenderMessage(string status, string security, string profile)
    {
        if (statusText != null)
            statusText.text = status;
        if (securityText != null)
            securityText.text = security;
        if (profileText != null)
            profileText.text = profile;
    }

    private void SetRefreshInteractable(bool value)
    {
        if (refreshButton != null)
            refreshButton.interactable = value;
    }
}
