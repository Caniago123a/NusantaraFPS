# NusantaraFPS — Gate 3.1: Authentication Provider Integration, Token Verification & Secure Session Blueprint

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** RANCANGAN TEKNIS PROVIDER-NEUTRAL — bukan implementasi autentikasi produksi.

## 1. Tujuan dan ruang lingkup

Gate 3.1 menerjemahkan Gate 3.0 menjadi kontrak integrasi untuk provider identitas, verifikasi token, pemetaan ke `game_account_id`, guest upgrade, dan sesi aplikasi. Tujuannya adalah satu jalur autentikasi yang aman dan dapat diuji sebelum wallet bernilai, TopUp, transfer diamond, inventaris permanen, atau progresi kompetitif diaktifkan.

Kondisi yang tercatat pada Master Project Bible: Unity Gaming Services Authentication anonymous sign-in sudah menjadi prototipe. Itu bukan akun permanen, bukan pemulihan lintas perangkat, dan bukan bukti token backend telah diverifikasi. Jangan menganggap konfigurasi provider atau versi SDK tersedia hanya dari dokumen ini.

## 2. Pemisahan tiga lapis kredensial

1. **Provider credential/token:** bukti bahwa provider mengautentikasi pengguna. Hanya diverifikasi melalui mekanisme resmi provider yang dipilih.
2. **Internal account mapping:** hasil server setelah verifikasi provider, menghubungkan subject provider ke satu `game_account_id`.
3. **Game session:** kredensial sesi aplikasi yang diterbitkan backend NusantaraFPS setelah identitas dan status akun lolos pemeriksaan.

Jangan menyamakan ketiganya. Client tidak boleh mengubah provider subject menjadi account ID sendiri, membuat game session sendiri, atau memakai public player ID sebagai credential.

## 3. Provider evaluation — belum dipilih

Pilihan evaluasi awal:
- **Unity Gaming Services Authentication:** paling dekat dengan prototipe Unity yang ada; perlu verifikasi jalur server-side token validation, account linking, recovery, token lifecycle, harga/kuota, serta dukungan backend yang dipilih.
- **Provider identity eksternal (mis. Google Sign-In melalui integrasi resmi):** dapat menjadi metode login tambahan jika alur token, audience, consent, account linking dan pemulihan didukung serta sesuai kebijakan platform.
- **Backend identity sendiri:** bukan berarti membuat sistem password/OTP dari nol. Hanya dipertimbangkan bila ada kapasitas keamanan, operasional, pemulihan dan audit yang memadai.

Tidak ada provider final pada Gate ini. Evaluasi harus membandingkan dokumentasi resmi terkini, Unity 6.3 compatibility, Android support, server verification method, account linking, recovery, session revocation, data residency, biaya, kuota, vendor lock-in dan jalur migrasi. Jangan menambahkan beberapa provider login sekaligus sebelum satu jalur dasar lulus.

## 4. Authentication exchange — alur konseptual

1. Aplikasi meminta autentikasi melalui SDK resmi provider.
2. Provider mengembalikan bukti autentikasi sesuai SDK dan konfigurasi yang dipilih.
3. Aplikasi mengirim bukti tersebut ke endpoint exchange melalui TLS; token tidak ditulis ke log atau analytics.
4. Backend memverifikasi bukti menggunakan mekanisme resmi provider (server SDK, introspection atau signature/JWKS validation hanya jika provider mendukung pola tersebut).
5. Verifikasi minimal mencakup issuer, audience/project/environment, subject, expiry/not-before, signature atau status token, nonce/state bila alur menggunakannya, serta status akun/provider.
6. Backend memetakan pasangan provider + subject ke satu internal `game_account_id`; tidak menerima account ID dari request client.
7. Backend memeriksa status akun dan menerbitkan game session dengan scope dan expiry sesuai policy.
8. Client menyimpan credential sesi melalui secure storage platform yang sesuai; semua API selanjutnya memakai sesi game, bukan mengirim ulang token provider tanpa kebutuhan.

Jika provider tidak menyediakan verifikasi server yang dapat dipercaya, jangan menganggap decode JWT di client atau menerima subject dari client sebagai pengganti verifikasi.

## 5. Token verification contract

- Tolak token expired, belum berlaku, malformed, signature invalid, issuer/audience salah, environment mismatch, revoked/disabled bila provider mendukung pemeriksaan tersebut, dan subject kosong.
- Jangan menerima token untuk project/staging sebagai token production atau sebaliknya.
- Gunakan waktu server dan toleransi clock skew yang terdokumentasi; nilai toleransi belum ditetapkan.
- Rotasi signing keys mengikuti metadata/key rotation resmi provider. Cache metadata/JWKS hanya bila provider mengizinkan; tangani key ID baru tanpa fallback ke verifikasi lemah.
- Jangan menerima algoritma signature dari header token sebagai keputusan bebas client. Allowlist harus mengikuti kontrak resmi provider.
- Jika provider menggunakan token opaque atau server SDK, ikuti mekanisme itu; jangan memaksakan asumsi JWT/JWKS.
- Simpan hanya identitas minimum dan metadata verifikasi yang dibutuhkan. Jangan simpan access token provider jangka panjang dalam tabel akun.
- Respons error eksternal harus aman dan tidak membocorkan apakah subject tertentu sudah terdaftar.

## 6. Internal identity mapping dan uniqueness

Kunci konseptual: `(provider_key, provider_subject)` unik dan terikat ke satu `game_account_id`.

- Constraint uniqueness ditegakkan database, bukan hanya pemeriksaan aplikasi.
- Pembuatan account mapping harus atomik untuk menghadapi dua login pertama secara bersamaan.
- Jika mapping sudah ada, gunakan account ID yang sama.
- Jika mapping baru, buat account dan mapping dalam transaksi yang sama.
- Jika subject sudah terikat ke akun lain, hentikan linking; jangan merge, pindahkan wallet, atau overwrite data secara otomatis.
- Account ID tidak pernah dipilih atau dikirim sebagai sumber otoritas oleh client.
- Public player ID tetap hanya untuk tampilan dan pencarian yang diotorisasi.

## 7. Guest sign-in dan upgrade

- Guest login dapat dipakai untuk sesi awal/praktik hanya sesuai kemampuan provider saat ini.
- Upgrade guest ke identitas permanen harus mempertahankan `game_account_id`, wallet, inventory, progression, match history dan tournament history.
- Operasi upgrade memakai challenge/idempotency dan uniqueness constraint.
- Jika provider identity tujuan sudah terikat akun lain, proses harus gagal dengan aman dan memberi arahan recovery; jangan menggabungkan dua akun otomatis.
- Reinstall aplikasi atau kehilangan local credential tidak boleh diasumsikan dapat memulihkan anonymous identity. Jelaskan batas ini sebelum pemain menyimpan nilai atau membeli item.
- Jangan membuka TopUp atau transfer bernilai sebelum metode pemulihan akun permanen diuji end-to-end.

## 8. Game session contract

Model konseptual:
- Access credential: umur pendek, scope minimum, dikirim melalui TLS.
- Refresh/session credential: rotasi saat digunakan, disimpan dalam bentuk hash di server jika opaque, dan tidak pernah dicatat plaintext.
- Session record: session ID acak, account ID, created/last-used, expiry, revocation state, credential family/reuse metadata, serta metadata perangkat minimal.
- Refresh rotation harus atomik. Penggunaan ulang credential yang sudah diputar memicu pencabutan credential family/sesi terkait dan security event sesuai policy.
- Logout lokal menghapus credential dari secure storage; logout server mencabut sesi/refresh chain.
- Sediakan revocation per sesi dan semua sesi; tindakan sensitif memerlukan autentikasi ulang/step-up sesuai policy.
- Jangan memakai fingerprint invasif. Device label harus minimal, dapat dipahami pemain, dan tidak menjadi bukti tunggal kecurangan.
- TTL, batas sesi/perangkat, idle timeout, refresh lifetime, dan toleransi clock belum ditetapkan.

Jika backend memilih JWT untuk game access token, signature, issuer, audience, expiry, key rotation, revocation strategy, scope, dan key protection wajib ditetapkan. JWT tidak otomatis dapat dicabut hanya karena client logout; desain harus menangani revocation yang diperlukan. Opaque session token juga dapat dipilih setelah evaluasi.

## 9. Endpoint konseptual

Semua ini hanya kontrak rancangan; tidak ada endpoint yang telah dibuat:
- `POST /v1/auth/exchange` — menerima bukti provider dan mengembalikan game session.
- `POST /v1/auth/refresh` — rotasi refresh/session credential.
- `POST /v1/auth/logout` — mencabut sesi saat ini.
- `GET /v1/me` — account/profile summary dari sesi terverifikasi.
- `GET /v1/me/sessions` — daftar sesi akun sendiri.
- `POST /v1/me/sessions/revoke` — mencabut sesi tertentu milik akun sendiri.
- `POST /v1/auth/link/start` dan `POST /v1/auth/link/complete` — linking melalui challenge terverifikasi.

Endpoint harus memiliki schema validation, bounded body, TLS, rate limiting, idempotency untuk mutasi, correlation ID tanpa credential, safe error, audit event, dan proteksi replay. Tidak ada endpoint client untuk membuat account ID atau mengubah mapping.

## 10. Operasional dan privasi

- Provider secret, signing key, database credential dan service credential hanya berada di secret manager/environment backend; tidak pernah di Unity project, Git atau APK.
- Pisahkan konfigurasi dev/staging/production dan audience/project/provider credentials.
- Redaksi token, OTP, recovery code, Authorization header dan private data pada logs/traces/crash reports.
- Audit event mencatat aksi, account ID internal, session ID, hasil, waktu server dan correlation ID; jangan menyimpan token mentah.
- Batasi akses staf ke mapping identitas; perubahan manual harus punya alasan, approval dan audit.
- Rate limit login, exchange, refresh, linking, recovery dan revoke. Threshold belum ditentukan.
- Data residency, retensi, deletion, privacy notice dan transfer data lintas provider perlu tinjauan hukum/platform sesuai pasar operasi.

## 11. Urutan implementasi yang disarankan setelah provider dipilih

A. Dokumentasikan provider/version, Android SDK compatibility, server verification guide, account-linking semantics, quotas dan biaya.  
B. Buat adapter interface di backend, bukan menanam provider-specific logic di seluruh game.  
C. Implementasikan verifier dan account mapping dengan uniqueness/transaction.  
D. Implementasikan game session issue/refresh/revoke.  
E. Implementasikan guest upgrade/link conflict.  
F. Uji pada staging dengan synthetic identities dan dua perangkat.  
G. Hubungkan Unity client ke endpoint exchange setelah API dan verifier lulus.  
H. Baru lakukan end-to-end recovery dan cross-device wallet/inventory read.

Jangan membuat backend deployment atau mengaktifkan billing hanya untuk menyelesaikan dokumen Gate ini.

## 12. Acceptance tests — NOT RUN

- Token signature/status/issuer/audience/subject/expiry/environment invalid ditolak.
- Provider key rotation dan key ID unknown ditangani aman.
- Provider subject yang sama selalu resolve ke satu account ID.
- Dua request login pertama yang bersamaan tidak membuat dua akun.
- Guest upgrade mempertahankan account ID dan aset tepat satu kali.
- Linking ke subject milik akun lain ditolak tanpa merge/overwrite.
- Refresh rotation atomik; reuse terdeteksi; sesi yang dicabut tidak dapat refresh.
- Logout local dan server punya efek yang sesuai; revoke satu/all sessions teruji.
- Credential tidak muncul di logs, traces, analytics, crash report atau push.
- Dev/staging token tidak diterima di production.
- Rate limits, replay, malformed body, brute-force dan account enumeration diuji.
- Cross-device login memulihkan wallet/inventory/progression yang sama tanpa duplikasi.
- Semua uji memakai synthetic accounts dan sandbox; tidak menggunakan diamond/payment riil.

## 13. Keputusan terbuka

Provider utama dan tambahan, token type, verifier mechanism, game session format, access/refresh lifetime, session/device limits, MFA/step-up, recovery factors, rate limits, region, data retention, biaya, serta jadwal deployment belum diputuskan. Tidak ada angka atau vendor yang ditetapkan oleh Gate ini.

## 14. Status

Gate 3.1 adalah blueprint teknis provider-neutral. Tidak ada provider yang dipilih, verifier, adapter, endpoint, session database, secret manager, Unity login UI, backend deployment, integration test, Unity compilation, atau Android test yang diklaim selesai.

**Kriteria keluar Gate 3.1:** satu provider dipilih dengan bukti dokumentasi dan biaya; server-side verifier tersedia; account mapping unik/atomik; game session lifecycle aman; guest upgrade/link conflict lulus; token/session abuse tests lulus; cross-device account resolution terbukti di staging.


## Addendum — Persistent account schema and identity/session storage Gate 3.2

Gate 3.2 menetapkan rancangan tabel internal untuk account, provider identity mapping, game sessions, hashed refresh credentials, linking challenges, recovery requests dan append-only security events. Provider subject harus unik dan terikat atomik ke satu `game_account_id`; client tidak boleh mengirim owner yang dipercaya. Session credential mentah tidak disimpan; rotation/reuse handling harus transactional. Legacy economy schema migration 002 masih memakai `player_id TEXT`, sehingga pemetaan ke UUID internal memerlukan migration additive dan rekonsiliasi, bukan asumsi atau perubahan destruktif. Provider, database, session lifetime, recovery dan retensi tetap terbuka. Lihat `Docs/ACCOUNT_DATABASE_SCHEMA_IDENTITY_MAPPING_SESSION_PERSISTENCE_MIGRATION_GATE_3_2.md`. Tidak ada migration, database, verifier atau session runtime yang dijalankan.


## Addendum — API contract and secure session/device workflows Gate 3.3

Gate 3.3 menetapkan alur provider exchange, refresh rotation, logout/revocation, session listing, per-device revoke, guest upgrade/linking dan recovery. Provider proof diverifikasi server-side; client tidak memilih account ID. Refresh credential lama harus atomically consumed, replay/reuse ditangani, dan sesi revoked tidak boleh mengakses endpoint protected. Credential tidak dikembalikan pada session listing atau dicatat ke log. Lihat `Docs/ACCOUNT_API_SESSION_DEVICE_RECOVERY_WORKFLOW_GATE_3_3.md`. Ini kontrak saja; verifier/API/session runtime belum aktif.
