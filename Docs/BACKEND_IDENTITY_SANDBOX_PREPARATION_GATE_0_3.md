# NusantaraFPS — Backend Identity Sandbox Preparation (Gate 0.3)

**Tanggal:** 27 Desember 2026  
**Branch:** feature/faksi-skenario-nusantara  
**Status:** persiapan dokumentasi dan repository hygiene; belum membuat cloud project atau menjalankan server.

## 1. Tujuan dan batas

Menyiapkan bahan aman untuk menjalankan Gate 0.2 POC kelak tanpa akun pemain sungguhan, pembayaran, atau layanan berbayar yang tidak disetujui.

Gate 0.3 hanya menyiapkan checklist sandbox dan pemisahan environment, aturan secret management dan repository hygiene, model data mapping identity minimal, synthetic-account fixture plan, serta urutan verifikasi dan bukti yang harus dikumpulkan.

Tidak membuat project provider, database, endpoint, credential, secret, atau migrasi akun. Tidak mengaktifkan wallet atau ekonomi.

## 2. Hasil pemeriksaan repository

- Packages/manifest.json menyatakan com.unity.services.multiplayer versi 2.6.0.
- Dalam tree branch yang diperiksa, Packages/manifest.json ditemukan tetapi Packages/packages-lock.json tidak ditemukan. Versi resolved package dan dependensi transitif belum diverifikasi.
- .gitignore sebelumnya mengabaikan folder Unity build/cache dan IDE, tetapi belum memiliki pola eksplisit untuk environment files, credential files, atau folder secret.
- Ada draft SQL wallet, tetapi file tersebut design-only dan bukan database yang berjalan. POC identity tidak perlu menjalankan schema wallet.

## 3. Environment separation

| Lingkungan | Penggunaan | Data |
|---|---|---|
| Local design | Dokumentasi dan fixture non-rahasia | Data palsu saja |
| Sandbox | POC identity provider/API/database | Synthetic accounts saja |
| Production | Nanti setelah keputusan dan review | Tidak dibuat pada Gate 0.3 |

Aturan:
1. Sandbox dan production memakai project/tenant, credential, database, endpoint, dan namespace terpisah.
2. Jangan memakai UGS Player ID atau akun game pemain nyata sebagai synthetic fixture.
3. Jangan menyalin production database ke sandbox.
4. Tidak boleh ada fallback diam-diam dari sandbox ke production atau sebaliknya.
5. Base URL dan environment harus dikonfigurasi aman; jangan menyisipkan privileged secret ke client.
6. Health endpoint hanya menampilkan status layanan dan environment label non-sensitif, bukan connection string, provider subject, atau konfigurasi rahasia.
7. POC tidak memerlukan billing, wallet table, Google Play, atau payment provider.

## 4. Secret management dan Git hygiene

- Secret hanya disimpan pada secret manager/environment secret milik host backend ketika sandbox benar-benar dibuat.
- Secret tidak boleh berada di Unity assets, Resources, StreamingAssets, ScriptableObject, PlayerPrefs, APK, screenshot, issue, chat, log, atau Git history.
- .env.example hanya boleh memuat nama variable dan placeholder non-rahasia; jangan pernah membuat .env berisi nilai credential di repository.
- Jika secret terlanjur ter-commit: anggap bocor, revoke/rotate dari provider, periksa log penggunaan, lalu bersihkan riwayat sesuai prosedur; menghapus file pada commit baru tidak membatalkan kebocoran.
- Batasi akses secret dengan least privilege dan pisahkan key per environment.
- Jangan meminta pengguna mengirim credential ke ChatGPT. Untuk langkah manual, pengguna hanya perlu mengisi dashboard provider sendiri dan tidak membagikan nilainya.
- .gitignore diperkuat untuk pola .env, direktori secret, service-account/credential JSON, dan private key/certificate container. Ignore rule bukan pengganti secret scanning atau access control.

## 5. Minimal identity mapping model (konseptual)

Tabel game_accounts:
- game_account_id UUID PRIMARY KEY — dibuat backend.
- account_state — enum domain terbatas.
- created_at, updated_at.

Tabel external_identities:
- identity_id UUID PRIMARY KEY.
- provider_key, provider_issuer, provider_subject.
- game_account_id UUID REFERENCES game_accounts.
- created_at, verified_at, revoked_at.
- unique active identity pada kombinasi provider + issuer + subject.

Tabel identity_security_events:
- ID event, internal account ID bila tersedia, event type, actor category, outcome code, timestamp, metadata minimum.
- Tidak menyimpan bearer token, refresh token, password, OTP, raw authorization header, atau secret.

Ketentuan:
- Mapping identity hanya dilakukan oleh trusted backend setelah provider verification.
- Request client tidak dapat memilih game_account_id.
- Konflik unique constraint ditolak secara aman, bukan diselesaikan dengan merge otomatis.
- Data synthetic diberi environment marker dan tidak boleh beririsan dengan production.
- Jangan menambahkan foreign key ke wallet atau membuat wallet pada Gate 0.3.

## 6. Synthetic account fixture plan

Gunakan alias fixture yang tidak memuat PII:
- SYNTH-A: identity uji pertama.
- SYNTH-B: identity uji kedua.
- SYNTH-C: identity uji ketiga untuk konflik/negative test.

Fixture file boleh mencatat alias dan expected outcome saja. Jangan commit token, email, nomor telepon, password, provider subject asli, refresh token, atau credential.

Skenario:
1. SYNTH-A memperoleh satu internal account sandbox.
2. Sign-in ulang SYNTH-A memetakan ke account sandbox yang sama.
3. SYNTH-B memperoleh account berbeda.
4. Dua request SYNTH-A bersamaan tidak menghasilkan dua account.
5. Credential tidak valid tidak menghasilkan account.
6. Provider/environment mismatch ditolak.
7. Konflik identity-to-account ditolak tanpa merge.
8. Provider outage tidak membuat account duplikat.
9. Log tidak mengandung token atau secret.

## 7. Bukti yang wajib dicatat sebelum Gate 0.2 dijalankan

- Provider documentation URL dan tanggal verifikasi.
- Metode resmi server-side verification untuk provider dan versi SDK.
- Project/environment ID non-secret (jangan simpan credential).
- Unity editor version yang benar-benar digunakan dan versi resolved package dari lockfile.
- Region layanan, data residency, latensi uji, billing prerequisite, free quota, overage, pause/suspend, backup, dan export path.
- Bukti hasil tes positif dan negatif dengan redacted logs.
- Konfirmasi sandbox tidak terhubung ke production.
- Daftar secret yang diperlukan berdasarkan nama variable saja, tanpa nilainya.

Tidak boleh menyatakan POC lulus hanya karena project provider berhasil dibuat atau health endpoint merespons.

## 8. Browser/Android-only workflow

Tahap dokumentasi dan pemeriksaan repository dapat dilakukan melalui browser GitHub pada Android. Pembuatan project provider, pengaturan secret, deployment, atau tes server hanya dilakukan jika dashboard dan free-tier terms telah diperiksa serta tidak membutuhkan komitmen biaya yang tidak disetujui.

Jangan meminta pemilik proyek menginstal IDE atau melakukan langkah yang memerlukan komputer sebagai syarat untuk melanjutkan dokumentasi. Unity compilation, Play Mode, Android build, dan runtime test tetap membutuhkan environment Unity yang sesuai; dokumentasi GitHub bukan pengganti tes tersebut.

## 9. Exit criteria Gate 0.3

- [x] Repository secret ignore patterns ditambahkan.
- [x] Sandbox/production separation ditetapkan.
- [x] Identity mapping schema konseptual ditetapkan.
- [x] Synthetic-account fixture plan disiapkan.
- [x] Evidence checklist dan stop conditions dicatat.
- [ ] Provider dan sandbox dipilih/dibuat — menunggu hasil Gate 0.2 dan persetujuan pemilik.
- [ ] Secret dikelola pada host — belum dilakukan.
- [ ] Server/database di-deploy — belum dilakukan.
- [ ] Synthetic-account POC dijalankan — belum dilakukan.
- [ ] Unity/Android runtime integration diuji — belum dilakukan.

Gate 0.3 selesai hanya sebagai persiapan dokumen dan repository. Gate 0.2 belum lulus. Tidak ada provider, cloud project, database, server, credential, akun, wallet, pembayaran, atau data pemain yang dibuat/diubah.
