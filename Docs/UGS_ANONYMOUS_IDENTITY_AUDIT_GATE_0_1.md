# NusantaraFPS — Audit UGS Anonymous Identity dan Room Session (Gate 0.1)

**Tanggal audit:** 27 Desember 2026  
**Branch:** `feature/faksi-skenario-nusantara`  
**Status:** audit source selesai untuk file yang tercantum; belum ada provider permanen yang dipilih.

## 1. Ruang lingkup dan bukti source

Audit membaca:
- `Packages/manifest.json`
- `Assets/Scripts/Multiplayer/NusantaraRoomService.cs`
- `Assets/Scripts/Player/IPlayerAccessTokenProvider.cs`
- `Assets/Scripts/Player/AuthenticatedPlayerProfileTransport.cs`
- `Assets/Scripts/Player/PlayerAccountLinkState.cs`
- `Docs/ROOM_ACCOUNT_IDENTITY_INTEGRATION.md`
- `Docs/ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md`
- `Docs/BACKEND_ARCHITECTURE_BLUEPRINT.md`

Package manifest menyatakan `com.unity.services.multiplayer` versi `2.6.0`. Source room memakai namespace Unity Authentication, Unity Services Core, dan Unity Services Multiplayer.

## 2. Temuan implementasi saat ini

1. `NusantaraRoomService.InitializeAsync()` menggunakan `AuthenticationService.Instance.SignInAnonymouslyAsync()` bila sesi belum signed-in.
2. `CreateRoomAsync` dan `JoinRoomAsync` memanggil inisialisasi tersebut sebelum membuat/bergabung ke sesi.
3. Room memiliki kapasitas tetap 10 pemain, tipe sesi `nusantarafps-room`, public/private, join code, dan password opsional 8–64 karakter.
4. `LeaveRoomAsync` melepas membership sesi lokal.
5. `TryValidateCurrentRoomStart` hanya pemeriksaan lokal terhadap jumlah pemain dan roster. Komentar/source secara eksplisit tidak mengklaim host authorization, roster lock, atau sinkronisasi gameplay.
6. Interface `IPlayerAccessTokenProvider` dan wrapper `AuthenticatedPlayerProfileTransport` sudah menyediakan batas abstraksi token untuk permintaan profil. Namun audit tree branch tidak menemukan implementasi konkret token provider yang menghubungkan interface tersebut ke Unity Authentication.
7. `PlayerAccountLinkState` adalah snapshot tampilan UI, bukan bukti autentikasi atau otorisasi.
8. Tidak ditemukan implementasi provider login/link/recovery permanen pada file source yang diaudit. Dokumen lifecycle menyatakan provider, endpoint, UI, dan recovery belum diimplementasikan.

## 3. Risiko dan batas yang harus dijaga

- Anonymous sign-in tidak boleh dianggap sebagai akun permanen yang pasti dapat dipulihkan setelah uninstall, clear data, atau kehilangan perangkat.
- Unity Player ID/session identity tidak boleh langsung dijadikan `game_account_id` permanen tanpa mapping backend dan proses linking/recovery.
- Room code, nama tampilan, roster lokal, dan ID yang dikirim client tidak membuktikan kepemilikan akun.
- Tidak ada implementasi server-side roster authority, membership-to-account mapping, atau idempotent match-start operation yang diverifikasi.
- Relay/session setup bukan bukti bahwa posisi, tembakan, damage, health, respawn, skor, dan hasil match sudah direplikasi atau diotorisasi server.
- Tidak ada bukti bahwa access token saat ini benar-benar dipasang pada request profile melalui implementasi konkret `IPlayerAccessTokenProvider`.

## 4. Catatan urutan inisialisasi yang perlu diuji

Di source saat ini, `AuthenticationService.Instance.IsSignedIn` diperiksa sebelum `UnityServices.InitializeAsync()`. Audit source saja belum membuktikan bahwa pola ini gagal pada versi SDK yang dipakai, tetapi urutan ini perlu diuji pada Unity 6.3 + package lock aktual. Sebelum mengubahnya, reproduksi harus memeriksa kondisi cold start, sesi tersimpan, dan kegagalan inisialisasi. Jangan menganggap perubahan urutan aman tanpa compile dan device test.

## 5. Keputusan Gate 0.1

- Fondasi room UGS dipertahankan untuk prototype; jangan hapus atau migrasikan identity yang ada secara diam-diam.
- Belum memilih PlayFab, Supabase, Firebase, atau UGS sebagai backend produksi.
- Jangan membuat akun backend baru secara otomatis setiap kali anonymous sign-in menghasilkan identity berbeda.
- Internal `game_account_id` harus dibuat dan dimiliki backend setelah token diverifikasi; provider subject hanya menjadi external identity yang ditautkan.
- Sebelum paid balance, diamond transfer, pembelian, tournament entry bernilai, atau reward kompetitif diaktifkan, wajib ada linking/recovery dan tes kontinuitas akun pada perangkat kedua serta skenario reinstall.
- Gate berikutnya adalah menulis proof-of-concept yang tidak menyentuh akun nyata: kontrak adapter identity, skenario token verification, pemetaan satu identity ke satu internal account, dan matriks uji PlayFab vs UGS + relational backend.
- POC harus menggunakan synthetic accounts, tidak membutuhkan pembayaran, dan tidak boleh menyalin/migrasikan saldo atau akun pemain.

## 6. Acceptance tests yang harus disiapkan

1. Cold start dengan UGS belum diinisialisasi.
2. Cold start dengan sesi anonim tersimpan.
3. Anonymous sign-in gagal karena offline lalu retry.
4. Satu sesi room dibuat, di-join, dan ditinggalkan tanpa membuat akun permanen baru.
5. Token provider konkret mengembalikan access token singkat atau gagal secara aman ketika tidak signed-in.
6. Request profil menolak token kosong/kedaluwarsa dan backend memetakan token valid ke internal account.
7. Login/link dari perangkat kedua mengarah ke internal account yang sama setelah linking selesai.
8. Reinstall guest tanpa recovery method memberi peringatan kehilangan akses; tidak menjanjikan pemulihan.
9. Dua provider identity yang sama tidak dapat ditautkan ke dua akun internal.
10. Kegagalan provider atau backend tidak membuat wallet kedua atau memindahkan provenance.

## 7. Status pekerjaan

**Selesai:** inspeksi source branch dan dokumentasi; temuan dan risiko dicatat.  
**Belum dilakukan:** perubahan source, pemilihan provider, implementasi login/link/recovery, token verification server-side, backend, database, Unity compile, Play Mode, tes dua perangkat, reinstall test, latency test, deployment, dan APK.

Tidak ada akun atau data pemain yang diubah dalam audit ini.
