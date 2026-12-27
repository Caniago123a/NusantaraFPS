# NusantaraFPS — Gate 3.0: Account Lifecycle, Player Identity, Registration, Login, Recovery & Cross-Device Security

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** RANCANGAN / KONTRAK — belum merupakan implementasi autentikasi produksi.

## 1. Tujuan dan prinsip identitas

Gate ini menetapkan siklus hidup akun permanen agar pemain dapat berpindah perangkat dan memulihkan akses tanpa kehilangan kepemilikan game. Satu identitas internal stabil, `game_account_id`, menjadi pemilik kanonis profil, progresi, inventaris, statistik, riwayat turnamen, dan wallet.

- Identitas provider eksternal adalah kredensial login, bukan primary key domain.
- Public player ID adalah identitas tampilan/pencarian; bukan bukti autentikasi dan bukan otorisasi.
- Client Android/Unity tidak dipercaya untuk menetapkan pemilik akun, saldo, progres, inventaris, atau sesi.
- Akun anonim/guest boleh menjadi jalur awal hanya jika ada mekanisme upgrade/link yang aman dan status keterbatasannya jelas.
- Jangan menjanjikan akun permanen atau pemulihan lintas perangkat sampai provider, backend verifier, database, dan alur uji tersedia.

## 2. Model akun dan status

Status logis yang diusulkan (nama enum final dapat berubah saat implementasi):
1. **Guest / Anonymous** — akun sementara yang terikat pada identitas provider anonim saat ini.
2. **Link Pending** — proses menghubungkan metode login sedang menunggu verifikasi.
3. **Linked / Active** — minimal satu metode login terverifikasi terikat pada akun internal.
4. **Recovery Pending** — pemulihan sedang diverifikasi; akses sensitif dapat dibatasi sementara.
5. **Restricted** — pembatasan keamanan/moderasi berlaku sesuai keputusan beralasan dan dapat ditinjau.
6. **Closed / Deletion Pending** — permintaan penutupan/penghapusan diproses menurut kebijakan dan kewajiban retensi yang telah ditinjau.

Status tidak boleh ditentukan oleh client. Transisi harus divalidasi server dan dicatat sebagai security event.

## 3. Registrasi, login, dan guest upgrade

- Gunakan SDK dan alur resmi provider yang dipilih; provider belum diputuskan.
- Server memverifikasi token/signature, issuer, audience, expiry, nonce/state bila tersedia, dan environment; jangan percaya klaim identitas dari payload client tanpa verifikasi.
- Token provider dan refresh token tidak boleh ditulis ke log, analytics, crash report, atau disimpan dalam plaintext buatan aplikasi.
- Pendaftaran mengikat provider subject unik ke satu `game_account_id`; constraint database harus mencegah satu external identity memiliki dua pemilik aktif.
- Login mengembalikan sesi aplikasi yang terikat pada akun internal, bukan membiarkan client mengirim account ID pilihan.
- Upgrade guest ke linked account harus mempertahankan account ID dan seluruh aset yang sah.
- Jika identitas yang hendak ditautkan sudah dimiliki akun lain, jangan menggabungkan otomatis dan jangan menimpa data. Hentikan proses, jelaskan konflik secara aman, lalu gunakan alur recovery/assisted review.
- Tidak boleh ada endpoint publik yang menerima account ID lalu memindahkan seluruh aset ke akun tersebut.

## 4. Account linking dan konflik identitas

- Linking memerlukan sesi aktif yang baru saja diverifikasi (step-up) dan bukti kepemilikan provider tujuan.
- Gunakan challenge sekali pakai, berumur terbatas, terikat pada akun pemohon dan operasi tertentu; nilai/masa berlaku konkret ditetapkan setelah threat model dan provider dipilih.
- Callback harus memverifikasi state/nonce dan menolak replay, substitution, issuer/audience mismatch, serta callback dari environment yang salah.
- Satu provider subject hanya boleh terkait ke satu akun internal pada satu waktu.
- Unlink hanya boleh dilakukan jika metode login lain yang cukup untuk pemulihan sudah terverifikasi; jangan mengunci pemain dari akunnya sendiri.
- Perpindahan identitas antar akun memerlukan prosedur dukungan terautentikasi, bukti yang proporsional, pemeriksaan fraud, dan audit; tidak ada merge otomatis.
- Semua perubahan linking membatalkan atau mengevaluasi ulang sesi berisiko sesuai kebijakan sesi.

## 5. Pemulihan akun dan pergantian perangkat

- Recovery harus membuktikan kontrol atas metode identitas yang sebelumnya ditautkan atau metode pemulihan alternatif yang telah disetujui.
- Jangan mengandalkan public player ID, display name, nomor urut, screenshot saldo, atau bukti yang dapat diketahui publik sebagai satu-satunya bukti kepemilikan.
- Jangan mengungkap apakah email/akun tertentu terdaftar melalui respons publik; gunakan respons yang tidak memudahkan enumerasi akun.
- Proses recovery sensitif dapat menerapkan step-up, penundaan keamanan, notifikasi ke kanal lama, dan review manual; nilai ambang/penundaan belum ditetapkan.
- Setelah recovery berhasil, terbitkan sesi baru dan cabut sesi lama/perangkat yang tidak lagi dipercaya sesuai pilihan keamanan.
- Lakukan pemeriksaan konflik sebelum memindahkan provider identity. Jangan pernah membuat akun baru lalu menggabungkan saldo/progres secara otomatis.
- Cross-device restore membaca snapshot server untuk account ID terautentikasi; data lokal hanya cache dan tidak dapat menimpa server.

## 6. Sesi, token, perangkat, dan pencabutan

- Access token berumur pendek; refresh/session credential disimpan melalui fasilitas secure storage platform/provider yang sesuai.
- Rotasi refresh credential, deteksi reuse, revocation, logout satu perangkat, dan logout semua perangkat harus dirancang server-side.
- Sesi memiliki ID acak, account ID internal, waktu dibuat/terakhir digunakan, status, dan metadata perangkat minimal yang diperlukan.
- Jangan menggunakan fingerprint invasif atau mengumpulkan identifier perangkat yang tidak diperlukan.
- Perubahan password/provider, recovery, unlink, dugaan takeover, dan tindakan keamanan penting memicu evaluasi sesi serta notifikasi yang tidak membocorkan data sensitif.
- Logout lokal harus menghapus credential lokal; logout server harus mencabut sesi/refresh chain.
- Jam client tidak menjadi otoritas untuk expiry atau audit; gunakan waktu server.

## 7. Dampak ke wallet dan kepemilikan

- Wallet, ledger, item ownership, XP, campaign completion, dan tournament history terikat ke `game_account_id`, bukan instalasi, perangkat, guest display name, atau public player ID.
- Pergantian perangkat tidak membuat wallet baru dan tidak menggandakan saldo atau item.
- Pemulihan tidak boleh mengkredit ulang TopUp atau hadiah turnamen; receipt/award ID tetap unik dan idempoten.
- Kedua bucket diamond tetap dapat ditransfer: TopUp/Purchased dan TournamentReward/TournamentPrize. Gate ini tidak mengubah keputusan transfer dan tidak menambah pembatasan berdasarkan sumber.
- Provenance tetap dicatat untuk audit. Prioritas pemakaian antar bucket tetap belum diputuskan.
- Semua transfer tetap memakai sender dari sesi terverifikasi, paired ledger atomik, idempotency, dan kontrol fraud Gate 2.9.

## 8. Privasi, dukungan, penutupan akun

- Kumpulkan hanya data yang diperlukan untuk autentikasi, keamanan, dukungan, dan operasi layanan.
- Hindari menyimpan credential provider mentah. Redaksi token, recovery code, dan data sensitif dari log/traces.
- Kebijakan ekspor data, koreksi data, penutupan/penghapusan akun, retensi ledger/transaksi, sengketa, dan kewajiban hukum memerlukan tinjauan yurisdiksi serta kebijakan platform sebelum rilis.
- Penutupan akun tidak boleh diam-diam menghapus catatan transaksi yang wajib dipertahankan; pisahkan penghapusan data pribadi yang tidak diperlukan dari retensi audit yang sah.
- Dukungan tidak boleh meminta password, OTP, recovery code, atau token penuh.
- Tindakan staf harus least-privilege, berbatas waktu, beralasan, dan diaudit.

## 9. API boundary konseptual

Rute berikut hanya contoh kontrak, bukan endpoint yang telah dibuat:
- `POST /v1/auth/session` — tukar bukti provider yang diverifikasi menjadi sesi aplikasi.
- `POST /v1/auth/link/start` dan `POST /v1/auth/link/complete` — linking challenge.
- `POST /v1/auth/recovery/start` dan `POST /v1/auth/recovery/complete` — recovery terverifikasi.
- `GET /v1/me` — identitas internal dan status akun dari sesi.
- `GET /v1/me/sessions` — daftar sesi milik akun yang sedang terautentikasi.
- `POST /v1/me/sessions/revoke` — pencabutan sesi dengan otorisasi yang sesuai.
- `POST /v1/auth/logout` — logout/revocation.

Semua endpoint privat memperoleh account ID dari token/sesi yang diverifikasi, bukan dari body/query client. Mutasi sensitif memakai idempotency, schema validation, rate limit, audit, dan respons aman.

## 10. Skenario uji wajib — belum dijalankan

- Guest upgrade mempertahankan account ID, wallet, inventaris, dan progres tepat satu kali.
- Login provider yang sama pada perangkat kedua memulihkan akun yang sama.
- Provider subject yang sama tidak dapat ditautkan ke dua akun.
- Linking ke identitas yang sudah terpakai ditolak tanpa merge/overwrite.
- Callback palsu, state/nonce salah, token expired, audience/issuer salah, replay dan environment mismatch ditolak.
- Recovery tidak dapat diselesaikan hanya dengan public ID/display name.
- Recovery sukses mencabut sesi yang dipilih dan tidak menggandakan aset.
- Refresh rotation, reuse detection, logout lokal, logout satu perangkat dan logout semua perangkat.
- Credential/token tidak muncul di log, telemetry, crash report atau push.
- Account enumeration dan recovery abuse diuji dengan respons generik serta rate limiting.
- Wallet, TopUp receipt, tournament award, inventory dan progression tetap konsisten setelah pergantian perangkat.
- Race condition pada linking/recovery tidak menghasilkan dua pemilik identitas.
- Restricted/closed account mengikuti policy dan tidak melewati kontrol melalui sesi lama.

## 11. Keputusan terbuka

Provider login, metode pemulihan, metode step-up/MFA, masa sesi, batas perangkat, notifikasi keamanan, kebijakan unlink, dukungan manual, kebijakan penutupan/retensi, SLA recovery, dan aturan data yurisdiksi belum diputuskan. Jangan mengarang angka, biaya, provider, atau jaminan recovery.

## 12. Status implementasi

Gate 3.0 adalah desain dan kontrak. Tidak ada provider identity baru, registrasi permanen, linking/recovery endpoint, session manager produksi, database migration, UI login, push security alert, deployment, test, Unity compilation, atau Android validation yang diklaim selesai.

**Kriteria keluar Gate 3.0:** provider dan threat model disetujui; token verifier serta account mapping diuji; guest upgrade dan cross-device recovery lulus; linking conflict/replay diuji; session revoke/rotation berjalan; aset server tetap konsisten; privacy/legal review dan runbook dukungan disetujui.

## Addendum — Provider token verification and game session Gate 3.1

Gate 3.1 memisahkan provider credential, internal account mapping dan game session. Backend wajib memverifikasi token melalui mekanisme resmi provider dan menegakkan uniqueness `(provider_key, provider_subject)` secara atomik. Client tidak boleh memilih account ID atau menerbitkan sesi. Guest upgrade harus mempertahankan account ID/aset; konflik linking tidak boleh memicu merge otomatis. Refresh rotation, reuse detection, logout dan revocation wajib server-side. Provider, token format, verifier mechanism, lifetime, session limits dan biaya tetap terbuka. Lihat `Docs/AUTH_PROVIDER_TOKEN_VERIFICATION_SECURE_SESSION_GATE_3_1.md`. Tidak ada verifier/session runtime yang diklaim aktif.


## Addendum — Account persistence and legacy identity migration Gate 3.2

Gate 3.2 memperjelas penyimpanan `game_account_id` internal, provider mapping unik, session/refresh credential hash, linking/recovery challenge, serta audit status akun. Migrasi identitas lama harus additive dan idempotent; kasus ambiguous tidak boleh auto-merge. Wallet dan seluruh aset harus direkonsiliasi sebelum FK account UUID diberlakukan. Legacy economy migration 002 masih menggunakan `player_id TEXT`; tidak boleh diasumsikan sudah menjadi internal UUID. Lihat `Docs/ACCOUNT_DATABASE_SCHEMA_IDENTITY_MAPPING_SESSION_PERSISTENCE_MIGRATION_GATE_3_2.md`. Belum ada database migration atau pemindahan data.


## Addendum — Account API, session/device controls and recovery Gate 3.3

Gate 3.3 merinci login exchange, refresh, logout satu/semua sesi, pengelolaan perangkat, linking, guest upgrade dan recovery. Recovery tidak boleh mengandalkan public ID atau screenshot dan tidak boleh mengubah wallet/inventory/progression. Session revocation dan challenge sekali pakai wajib server-side, atomic dan diaudit. Lihat `Docs/ACCOUNT_API_SESSION_DEVICE_RECOVERY_WORKFLOW_GATE_3_3.md`. Belum ada login/recovery endpoint atau UI produksi.

## Addendum — Profile identity separation Gate 3.4

Gate 3.4 memperjelas pemisahan internal `game_account_id`, public player ID, username dan display name. Public ID/username tidak boleh menjadi credential atau recovery proof. Profil publik memakai allowlist; provider subject, kontak, session/recovery dan payment data tetap privat. Privacy settings dan block state ditegakkan server-side; avatar upload bebas tetap nonaktif sampai pipeline moderasi dan privacy disetujui. Lihat `Docs/PLAYER_PROFILE_PUBLIC_ID_USERNAME_AVATAR_PRIVACY_GATE_3_4.md`. Belum ada profile API/UI/backend produksi.
