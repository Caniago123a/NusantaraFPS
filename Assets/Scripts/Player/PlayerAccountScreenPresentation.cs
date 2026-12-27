namespace NusantaraFPS.Player
{
    /// <summary>
    /// Safe, localized display text for the read-only account overview.
    /// Never exposes internal player IDs, provider subjects, tokens, or errors.
    /// </summary>
    public sealed class PlayerAccountScreenPresentation
    {
        public string StatusText { get; }
        public string SecurityText { get; }
        public string ProfileText { get; }

        private PlayerAccountScreenPresentation(
            string statusText, string securityText, string profileText)
        {
            StatusText = statusText;
            SecurityText = securityText;
            ProfileText = profileText;
        }

        public static PlayerAccountScreenPresentation FromSnapshot(
            PlayerAccountScreenSnapshot snapshot)
        {
            if (snapshot == null)
                return new PlayerAccountScreenPresentation(
                    "Data akun belum tersedia.",
                    "Status keamanan belum dapat diperiksa.",
                    "Profil belum tersedia.");

            switch (snapshot.Status)
            {
                case PlayerAccountScreenStatus.Loading:
                    return new PlayerAccountScreenPresentation(
                        "Memuat akun...",
                        "Memeriksa keamanan akun...",
                        "Mengambil profil pemain...");

                case PlayerAccountScreenStatus.AuthenticationRequired:
                    return new PlayerAccountScreenPresentation(
                        "Sesi masuk diperlukan.",
                        "Masuk kembali untuk memeriksa keamanan akun.",
                        "Profil disembunyikan sampai autentikasi berhasil.");

                case PlayerAccountScreenStatus.ServiceUnavailable:
                    return new PlayerAccountScreenPresentation(
                        "Layanan akun sementara tidak tersedia.",
                        "Status keamanan belum terverifikasi. Ini bukan berarti akun tamu.",
                        "Coba muat ulang saat layanan tersedia.");

                case PlayerAccountScreenStatus.ProfileUnavailable:
                    return new PlayerAccountScreenPresentation(
                        "Profil pemain belum dapat dimuat.",
                        "Status akun tidak digunakan untuk mengizinkan transaksi.",
                        "Data profil tidak tersedia atau tidak valid.");

                case PlayerAccountScreenStatus.GuestNeedsLinking:
                    return new PlayerAccountScreenPresentation(
                        "Profil pemain",
                        "Akun tamu belum ditautkan. Amankan akun sebelum progres atau pembelian penting.",
                        FormatProfile(snapshot));

                case PlayerAccountScreenStatus.Ready:
                    return new PlayerAccountScreenPresentation(
                        "Profil pemain",
                        FormatSecurity(snapshot.AccountLink),
                        FormatProfile(snapshot));

                default:
                    return new PlayerAccountScreenPresentation(
                        "Status akun tidak dikenali.",
                        "Status keamanan tidak dapat ditampilkan.",
                        "Profil belum tersedia.");
            }
        }

        private static string FormatSecurity(PlayerAccountLinkState link)
        {
            if (link == null)
                return "Status keamanan belum tersedia.";

            switch (link.Status)
            {
                case PlayerAccountLinkStatus.Linked:
                    return "Akun tertaut melalui " + link.ProviderDisplayName + ".";
                case PlayerAccountLinkStatus.GuestUnlinked:
                    return "Akun tamu belum ditautkan.";
                case PlayerAccountLinkStatus.Linking:
                    return "Proses penautan akun sedang berlangsung.";
                case PlayerAccountLinkStatus.ProviderConflict:
                    return "Metode akun bermasalah. Hubungi dukungan resmi.";
                case PlayerAccountLinkStatus.RecoveryRequired:
                    return "Akun memerlukan pemeriksaan pemulihan melalui dukungan resmi.";
                case PlayerAccountLinkStatus.ServiceUnavailable:
                    return "Status keamanan belum dapat diverifikasi.";
                default:
                    return "Status keamanan tidak dikenali.";
            }
        }

        private static string FormatProfile(PlayerAccountScreenSnapshot snapshot)
        {
            if (snapshot.ProfileSummary == null ||
                snapshot.ProfileSummary.profile == null ||
                snapshot.ProfileSummary.career == null)
                return "Data profil belum tersedia.";

            PlayerProfile profile = snapshot.ProfileSummary.profile;
            PlayerCareerStatistics career = snapshot.ProfileSummary.career;
            return profile.displayName +
                "\nPertandingan: " + career.matchesPlayed +
                "   Menang: " + career.wins +
                "   Kalah: " + career.losses +
                "\nEliminasi: " + career.eliminations +
                "   Kematian: " + career.deaths +
                "   Assist: " + career.assists;
        }
    }
}
