# NusantaraFPS — Identity Adapter & Backend Proof of Concept (Gate 0.2)

**Tanggal:** 27 Desember 2026  
**Branch:** `feature/faksi-skenario-nusantara`  
**Status:** spesifikasi POC; tidak memilih provider, tidak menambah SDK, dan tidak mengubah akun pemain.

## 1. Tujuan

Membuktikan bahwa satu sesi identity provider yang diverifikasi server dapat dipetakan ke satu internal `game_account_id`, lalu digunakan secara konsisten oleh endpoint profil dan kelak wallet, progression, inventory, tournament, dan room admission.

POC membandingkan dua jalur yang sudah masuk shortlist:
- **A — PlayFab:** evaluasi layanan identity/backend game PlayFab dengan synthetic accounts.
- **B — UGS Authentication + relational backend:** pertahankan UGS sebagai identity awal, lalu verifikasi identity di trusted API dan simpan mapping pada database relasional.

UGS-only client-side state tidak memenuhi syarat untuk wallet transfer atau paid economy. POC ini tidak menggunakan uang, diamond sungguhan, akun produksi, atau migrasi pemain.

## 2. Batas dan prinsip keamanan

- Gunakan hanya project sandbox dan synthetic identities yang dibuat khusus untuk pengujian.
- Jangan meminta atau menyalin token, password, refresh token, email, nomor telepon, atau credential pemain ke chat, Git, log, atau dokumen.
- Jangan pernah menaruh database password, service-role key, PlayFab secret, signing key, atau privileged server credential di APK atau Unity assets.
- Jangan menerima `playerId`, `game_account_id`, sender ID, atau account owner dari request body sebagai bukti autentikasi.
- Backend memverifikasi token melalui mekanisme resmi provider; client tidak memverifikasi signature sendiri dan tidak menganggap token sekadar string/JWT yang boleh dipercaya setelah decode.
- Simpan provider identity sebagai pasangan namespace/issuer + subject yang diverifikasi. Jangan menyamakan provider subject dengan internal account ID.
- POC tidak boleh menjalankan account linking, unlinking, wallet mutation, TopUp, transfer diamond, tournament reward, atau produksi.
- Jika provider tidak mendukung verifikasi server-side yang resmi dan terdokumentasi untuk konfigurasi yang diuji, kandidat gagal Gate 0.2 sampai ada metode yang dapat diverifikasi.

## 3. Kontrak identitas lintas provider

### Data konseptual

- `provider_key`: nama provider yang dinormalisasi, misalnya `ugs` atau `playfab`.
- `issuer`: issuer/tenant/environment yang diverifikasi, bila provider mendefinisikannya.
- `subject`: identifier pemilik token yang diambil dari token/provider response setelah validasi tepercaya.
- `game_account_id`: UUID internal yang dibuat backend, stabil lintas sesi/perangkat setelah akun tertaut.
- `identity_status`: `guest_unlinked`, `linked`, `restricted`, atau `recovery_review` sebagai status domain backend; status UI client bukan otoritas.
- `environment`: sandbox/test/production yang dipisahkan secara eksplisit.

### Invariants wajib

1. Unique constraint pada pasangan provider + issuer + subject yang aktif.
2. Satu provider identity aktif hanya dapat menunjuk ke satu internal account.
3. Satu internal account dapat memiliki lebih dari satu provider identity hanya melalui proses link yang terautentikasi, eksplisit, dan diaudit.
4. `game_account_id` dibuat server-side; tidak berubah karena refresh token, reinstall, pergantian perangkat, atau perubahan display name.
5. Identity yang tidak dikenal tidak boleh otomatis mengambil alih akun lama berdasarkan nama, email yang belum diverifikasi, display name, atau public player tag.
6. Konflik link ditolak dengan respons aman dan tidak melakukan merge otomatis.
7. Environment sandbox tidak boleh berbagi database, key, atau namespace identity dengan production.

## 4. Alur POC

1. Buat dua atau lebih synthetic accounts melalui metode resmi provider pada project sandbox.
2. Client memperoleh sesi melalui SDK resmi; tidak menampilkan atau mencatat token.
3. Client meminta endpoint uji `GET /poc/v1/me/identity` dengan access credential sesuai mekanisme resmi provider.
4. Trusted API memvalidasi token/credential menggunakan mekanisme server-side provider yang didokumentasikan: signature/issuer/audience/expiry bila relevan, status sesi, dan project/environment binding.
5. API mengambil subject dari hasil verifikasi, bukan dari request body.
6. API mencari pasangan provider/issuer/subject.
7. Jika identity sudah terdaftar, API mengembalikan internal account ID sandbox yang sama.
8. Jika identity baru, POC boleh membuat synthetic internal account hanya dalam sandbox dan mencatat alasan/hasilnya. Ini bukan kebijakan auto-provision production.
9. API mengembalikan respons minimal: opaque test account reference, status link, dan environment. Jangan mengembalikan raw provider subject kecuali fixture debug lokal yang terisolasi.
10. Ulangi dari sesi/perangkat uji kedua sesuai kemampuan provider. Pastikan mapping konsisten hanya setelah metode sign-in/link yang benar.

### Endpoint POC minimal

- `GET /poc/v1/me/identity`: hanya membaca identitas pemanggil yang sudah diverifikasi.
- `GET /poc/v1/health`: health check tanpa data pribadi.
- Endpoint linking, recovery, wallet, transfer, billing, tournament, dan admin tidak dibuat dalam POC ini.

Semua endpoint hanya sandbox, HTTPS, rate-limited, dan tidak dapat diakses dengan credential production.

## 5. Matriks uji wajib

| Kasus | Hasil yang diharapkan |
|---|---|
| Token/credential valid dari sandbox yang benar | Diterima; mapping account sandbox konsisten |
| Credential kosong atau tidak ada | 401; tidak membuat account |
| Credential kedaluwarsa/revoked | Ditolak; tidak membuat account |
| Signature/issuer/audience/environment salah, bila berlaku | Ditolak |
| Credential provider lain | Ditolak |
| Subject dikirim palsu dalam request body | Diabaikan; server memakai subject hasil verifikasi |
| Identity sama dipakai dua request bersamaan | Tepat satu mapping aktif |
| Identity sama diklaim untuk dua internal account | Konflik ditolak; tidak ada merge |
| Identity baru pada sandbox | Provisioning sandbox hanya sesuai aturan POC |
| Provider/API tidak tersedia | Gagal aman; tidak membuat identity/account duplikat |
| Timeout lalu retry GET | Tidak mengubah mapping atau membuat akun baru |
| Log dan error | Tidak memuat token, secret, atau PII yang tidak perlu |
| Akun production dipakai pada sandbox | Ditolak karena pemisahan environment |

Untuk UGS, metode verifikasi server harus mengikuti dokumentasi Authentication yang resmi untuk versi layanan/SDK yang dipilih. Jangan mengasumsikan access token Unity dapat diverifikasi dengan decode JWT generik atau endpoint yang belum dikonfirmasi.

## 6. Kriteria perbandingan kandidat

Skor POC harus berdasarkan bukti, bukan klaim vendor.

- Unity 6.3 LTS dan Android SDK compatibility yang benar-benar terverifikasi.
- Mekanisme server-side token/session verification yang resmi.
- Stabilitas subject dan pemulihan akun lintas perangkat.
- Dukungan guest-to-linked tanpa menggandakan internal account.
- Kontrol unik dan transaksi database untuk kebutuhan wallet di fase berikutnya.
- Pemisahan sandbox/production dan pengelolaan secret.
- Ketersediaan region Asia/Indonesia, latency yang diukur, dan lokasi data.
- Batas gratis, kebutuhan kartu/billing, overage, biaya minimum bulanan, backup, pause/suspend, dan biaya keluar/migrasi.
- Beban operasional yang realistis untuk proyek dengan dana sangat terbatas.
- Jalur keluar yang memungkinkan export identity mapping dan data domain.

Kandidat tidak boleh dinyatakan menang bila biaya, persyaratan billing, region, atau recovery belum diverifikasi.

## 7. Stop conditions

Hentikan POC kandidat jika:
- Tidak ada cara resmi untuk memverifikasi credential di server.
- Provider identity tidak stabil atau tidak dapat dipetakan dengan aman.
- Secret privileged perlu ditanam di client.
- Sandbox tidak dapat dipisahkan dari production.
- Biaya wajib, region, atau batas usage tidak jelas.
- Migrasi akan berisiko memutus identity UGS yang sudah ada.
- Ada kebutuhan membuat pembayaran atau memasukkan akun pemain nyata untuk membuktikan konsep.

## 8. Deliverables dan urutan kerja

1. Catat versi Unity dan package yang benar-benar terpasang dari manifest + lockfile; manifest saja belum membuktikan resolved package.
2. Verifikasi dokumentasi resmi dan metode token validation untuk masing-masing kandidat.
3. Siapkan test matrix dan synthetic account inventory tanpa credential rahasia di repo.
4. Jalankan POC server-side hanya setelah lingkungan sandbox dan secret storage tersedia.
5. Bandingkan hasil, biaya, region, recovery, dan operasional.
6. Ajukan Architecture Decision Record untuk persetujuan pemilik proyek sebelum provider dipilih.
7. Setelah disetujui, rencanakan migrasi tanpa mengubah atau menghapus identity lama; lakukan dry-run sebelum data pemain disentuh.

## 9. Status

**Selesai pada tahap ini:** kontrak POC, invariants, endpoint konseptual, matriks uji, stop conditions, dan kriteria pembanding terdokumentasi.

**Belum dilakukan:** provider selection, project sandbox creation, SDK addition, server implementation, token verification, database deployment, account linking/recovery, real device testing, Unity compilation, Play Mode, Android build, payment, migration, dan production deployment.

Gate 0.2 tidak dianggap lulus sampai POC benar-benar dijalankan dengan synthetic accounts dan bukti hasilnya dicatat. Tidak ada akun atau saldo pemain yang berubah.
