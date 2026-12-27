# NusantaraFPS — Gate 3.3: Account API Contract, Session & Device Management, Secure Recovery Workflow

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** RANCANGAN API DAN ALUR KEAMANAN — belum ada endpoint/backend yang diimplementasikan atau dideploy.

## 1. Tujuan dan batasan

Gate 3.3 mengubah keputusan Gate 3.0–3.2 menjadi kontrak API provider-neutral. Semua endpoint di sini adalah rancangan nama dan perilaku, bukan endpoint yang sudah tersedia.

Identity service bertanggung jawab untuk:
- memverifikasi bukti provider melalui verifier resmi yang sudah dipilih;
- menentukan `game_account_id` dari mapping internal;
- menerbitkan, memperbarui, dan mencabut game session;
- mengelola daftar sesi/perangkat;
- mengelola linking/upgrade dan recovery dengan challenge sekali pakai;
- menerapkan account lifecycle/restriction dan audit.

Client hanya mengirim intent dan menampilkan hasil. Client tidak pernah memilih account owner, menyatakan provider subject valid, mengubah session status, atau mengubah aset.

## 2. Konvensi API

- Prefix konseptual: `/v1`; transport HTTPS wajib.
- Semua endpoint sensitif membutuhkan autentikasi sesuai tahapnya dan server-side authorization.
- Request mutasi membawa `Idempotency-Key` unik sesuai scope operasi. Key dan hash payload diikat server; key sama dengan payload berbeda ditolak.
- `X-Correlation-ID` boleh dikirim untuk tracing, tetapi server tetap membuat ID valid jika tidak tersedia. Jangan percaya header ini sebagai identitas.
- Error memakai bentuk generik `code`, `message`, `correlation_id`; jangan mengungkap apakah account/provider subject tertentu terdaftar.
- Response tidak mengembalikan provider access/refresh token. Hanya game-session credential yang memang diperlukan client, sesuai format final.
- Masa berlaku access/refresh, batas perangkat, rate limit dan retry window belum ditetapkan.
- Semua timestamp UTC ISO-8601. Account ID selalu berasal dari principal/session server, bukan request body.

## 3. Auth exchange dan session lifecycle

### 3.1 Exchange provider proof

**Proposed:** `POST /v1/auth/exchange`

Request konseptual:
- provider key;
- provider proof/token hasil SDK resmi;
- nonce/state atau PKCE verifier bila diwajibkan flow provider;
- environment/client build identifier yang tidak dianggap credential.

Server:
1. Memvalidasi request dan rate limit.
2. Memverifikasi proof ke provider secara resmi; memeriksa issuer/audience/subject/expiry/nonce/environment sesuai provider.
3. Resolve provider mapping ke internal account atau membuat guest account hanya melalui aturan yang disetujui.
4. Memeriksa lifecycle state dan security restrictions.
5. Membuat session family dan credential dengan penyimpanan hash sesuai Gate 3.2.
6. Mengembalikan internal public-safe profile summary dan game-session credential.

Tidak ada endpoint client untuk mengirim `game_account_id` sebagai pemilik sesi. Provider proof yang pending/invalid tidak boleh menghasilkan session atau grant aset.

### 3.2 Refresh session

**Proposed:** `POST /v1/auth/refresh`

- Menerima refresh credential dan metadata idempotency yang tidak mengandung secret tambahan.
- Server mencari hash credential, memeriksa expiry/revocation/family/account state, lalu melakukan rotation atomik.
- Credential lama langsung tidak berlaku setelah sukses; replay/reuse menjalankan policy family revocation dan security event.
- Dua refresh paralel tidak boleh menghasilkan dua credential aktif.
- Respons refresh tidak memuat provider token.
- Bila hasil refresh hilang di jaringan, client mengikuti mekanisme retry/idempotency yang aman; jangan mengirim ulang credential lama tanpa kontrak server yang mendukungnya.

### 3.3 Logout

**Proposed:**
- `POST /v1/auth/logout` — revoke sesi saat ini.
- `POST /v1/auth/logout-all` — revoke seluruh sesi account principal; wajib step-up/re-auth sesuai risk policy.
- Kedua operasi idempotent dan server-side. Logout lokal juga menghapus credential lokal dengan aman, tetapi penghapusan lokal saja bukan revocation server.
- Setelah revoke, refresh dan endpoint protected harus menolak sesi tersebut. Access token yang masih berlaku harus tunduk pada strategi revocation/session generation yang dipilih.

## 4. Session/device management

**Proposed:** `GET /v1/me/sessions`

Mengembalikan sesi milik principal saat ini saja, dengan field minimum:
- opaque session reference;
- label perangkat yang diberikan pengguna atau tipe client umum;
- created/last active/expiry timestamp bila kebijakan mengizinkan;
- current-session indicator;
- status revoked/active.

Jangan menampilkan raw credential, token, fingerprint invasif, atau IP lengkap secara default.

**Proposed:** `DELETE /v1/me/sessions/{session_id}`

- Hanya pemilik akun yang terautentikasi dapat mencabut sesi target.
- Session ID bukan bearer credential; setiap akses diverifikasi terhadap account principal.
- Cabut sesi target dan seluruh refresh credentials terkait secara atomik.
- Tidak boleh mencabut sesi akun lain melalui ID tebakan.
- Operasi mencabut sesi saat ini harus mengembalikan respons yang memungkinkan client menghapus local credential dan kembali ke layar login.

Batas jumlah perangkat, daftar metadata, notifikasi keamanan, dan apakah sesi current boleh dicabut dari endpoint ini tetap policy terbuka.

## 5. Account linking dan guest upgrade

**Proposed:**
- `POST /v1/me/identities/link/start`
- `POST /v1/me/identities/link/complete`
- `GET /v1/me/identities`
- `POST /v1/me/identities/{identity_ref}/unlink` hanya setelah unlink policy, minimum recovery factor, dan step-up disetujui.

Alur:
1. User yang sudah memiliki game session meminta link.
2. Server membuat challenge terikat pada account principal, provider, purpose, expiry dan nonce/state.
3. Client menjalankan provider authorization flow.
4. Server memverifikasi callback/proof dari provider.
5. Transaksi database memastikan provider subject belum terikat ke akun lain, challenge belum dipakai, dan account state mengizinkan.
6. Identity baru ditautkan ke account ID yang sama; semua wallet/inventory/progression tetap pada account itu.

Jika subject sudah dimiliki akun lain, operasi ditolak. Jangan merge, transfer, overwrite, atau memindahkan aset otomatis. Sediakan jalur recovery/manual review yang aman, bukan bypass.

Guest upgrade harus mempertahankan internal account ID dan seluruh aset tepat satu kali. Jangan membuat akun kedua hanya karena client mengulang exchange.

## 6. Secure account recovery

Recovery adalah proses pembuktian kontrol identitas, bukan pencarian akun melalui username.

**Proposed:**
- `POST /v1/account-recovery/requests` — memulai permintaan dengan faktor yang didukung provider/policy.
- `POST /v1/account-recovery/requests/{request_ref}/verify` — mengirim bukti challenge melalui kanal yang telah diverifikasi.
- `GET /v1/account-recovery/requests/{request_ref}` — status terbatas untuk pemohon yang memiliki proof valid.

Prinsip:
- Respons awal generik agar tidak mengungkap apakah akun terdaftar.
- Request ID bukan bukti kepemilikan.
- Challenge berumur terbatas, sekali pakai, diikat ke purpose/account/provider dan dilindungi rate limit.
- OTP/recovery secret tidak disimpan plaintext atau ditulis ke log.
- Recovery yang selesai harus menerbitkan sesi baru sesuai policy, mencabut sesi yang terdampak, dan membuat security event.
- Recovery tidak mengubah account owner, saldo, inventory, progression atau riwayat.
- Public player ID, display name, bukti transfer uang, screenshot, atau klaim sosial bukan faktor autentikasi yang cukup.
- Manual support membutuhkan prosedur terpisah, bukti yang disetujui, reviewer berwenang, dual control untuk tindakan berisiko, dan audit.
- Factor recovery, MFA/step-up, cooldown, notification, SLA, support staffing, dan legal/privacy notice belum diputuskan.

## 7. Authorization dan account state

Semua endpoint membaca principal dari game session yang sudah diverifikasi. Account state diperiksa pada setiap operasi sensitif:
- guest/active mengikuti kemampuan yang disetujui;
- restricted dapat menolak operasi tertentu berdasarkan policy;
- recovery_pending dapat membatasi perubahan sensitif;
- closed tidak boleh memperoleh sesi baru kecuali proses pemulihan/retention legal secara eksplisit mengizinkan.

Status dan sanksi bukan keputusan client. Identity tidak mengambil alih otoritas Wallet, Store, Progression, Match, Tournament, atau Moderation.

## 8. Error dan abuse handling

Kategori error internal yang disarankan: `INVALID_PROVIDER_PROOF`, `SESSION_EXPIRED`, `SESSION_REVOKED`, `REFRESH_REUSE_DETECTED`, `LINK_CONFLICT`, `CHALLENGE_EXPIRED`, `CHALLENGE_REPLAYED`, `ACCOUNT_RESTRICTED`, `RECOVERY_UNAVAILABLE`, `RATE_LIMITED`, `IDEMPOTENCY_CONFLICT`.

Pesan publik harus disaring agar tidak membocorkan account existence, provider subject, faktor recovery, session credential, atau sinyal deteksi fraud. Log internal menggunakan correlation ID dan reason code, bukan credential.

Abuse control harus mencakup login brute force, credential stuffing, refresh replay, session fixation, challenge guessing, link hijack, account enumeration, recovery spam, device session theft, idempotency replay, dan race condition. Nilai rate limit dan threshold ditentukan setelah threat model, provider, biaya dan pengujian; tidak dibuat-buat di Gate ini.

## 9. Client integration contract (Android/Unity)

- Simpan game credential hanya di secure storage yang tersedia dan sesuai platform; jangan di PlayerPrefs/plaintext.
- Jangan log request/response auth, header Authorization, provider proof, refresh credential, challenge secret atau recovery proof.
- Saat app kembali dari background, jangan otomatis menganggap session valid; refresh/reauth sesuai server contract.
- Tangani clock skew/network timeout tanpa menganggap logout/recovery sukses sebelum server mengonfirmasi.
- Jika sesi dicabut/expired, hentikan request protected, bersihkan local credential, dan tampilkan alur login.
- UI recovery harus menjelaskan bahwa proses membutuhkan faktor verifikasi resmi; jangan menjanjikan akun dapat dipulihkan hanya dari nama pemain.
- Jangan mengirim provider token ke analytics, crash report, push payload atau chat.
- Tidak ada client direct database access.

## 10. Acceptance tests — NOT RUN

- Exchange menolak invalid/expired/wrong audience/wrong issuer/wrong nonce/wrong environment proof.
- Provider outage/timeout tidak membuat account mapping atau session parsial.
- Concurrent first exchange menghasilkan satu account dan satu mapping.
- Refresh rotation atomik; paralel refresh dan reuse credential lama aman.
- Logout current, logout all, dan revoke satu device membuat sesi tidak dapat dipakai.
- User A tidak dapat melihat atau mencabut sesi User B.
- Session list tidak membocorkan credential atau metadata perangkat sensitif.
- Link challenge terikat account/purpose/provider, sekali pakai, expiry dan replay-safe.
- Identity conflict tidak memicu auto-merge atau perpindahan aset.
- Guest upgrade mempertahankan account ID dan aset tepat satu kali.
- Recovery response tidak mengungkap account existence; request ID saja tidak dapat menyelesaikan recovery.
- Recovery sukses mencabut sesi yang ditentukan, mengaudit tindakan, dan tidak mengubah wallet/inventory/progression.
- Restricted/closed account tidak melewati policy dengan sesi lama.
- Idempotency, rate limit, brute force, enumeration, timeout, retry dan concurrency diuji.
- Secret tidak muncul pada logs, traces, analytics, crash reports, push atau source.
- Semua tes dilakukan dengan synthetic identities dan sandbox; belum dijalankan.

## 11. Keputusan terbuka

Provider dan metode login final, format game access/refresh credential, session lifetime, jumlah sesi/perangkat, metadata device yang terlihat, refresh retry contract, logout-all step-up, recovery factors, MFA, unlink policy, recovery SLA, notification policy, rate limits, retensi, privacy/legal review, dan provider cost belum diputuskan. Tidak ada angka atau vendor yang diasumsikan.

## 12. Kriteria keluar Gate 3.3

Gate dapat ditutup setelah provider/verifier dipilih; endpoint contract diimplementasikan server-side; session/device/recovery workflows lulus security, replay, race dan abuse tests; dua perangkat berhasil login ke account yang sama; revoke/recovery konsisten; secret redaction teruji; privacy/legal policy disetujui; dan Unity Android client terintegrasi serta diuji pada perangkat.

**Status akhir Gate 3.3:** kontrak API dan workflow. Tidak ada endpoint, backend, provider, UI login/recovery, secure storage integration, deployment, Unity compilation, atau Android test yang diklaim selesai.


## Addendum — Player profile and privacy Gate 3.4

Gate 3.4 menetapkan profile read/write sebagai proyeksi server-owned yang dipisahkan dari internal account identity. Public ID dan username tidak pernah menjadi credential atau owner key. Public profile menggunakan allowlist; privacy settings dan block state wajib ditegakkan server-side. Avatar bebas-upload tetap nonaktif sebelum moderasi, storage, privacy dan biaya disetujui. Statistics hanya dibaca dari trusted Match Authority aggregates. Lihat `Docs/PLAYER_PROFILE_PUBLIC_ID_USERNAME_AVATAR_PRIVACY_GATE_3_4.md`. Tidak ada profile API, database, UI atau deployment yang diklaim aktif.


## Addendum — Support Center account recovery boundary Gate 3.8

Support Center dapat membantu navigasi dan status recovery, tetapi Identity Authority tetap satu-satunya pemilik identity mapping, linking, session dan recovery challenge. Agent tidak boleh menetapkan game_account_id/provider subject berdasarkan public ID, screenshot atau klaim. Recovery mengikuti authenticated secure workflow, anti-enumeration, audit dan revalidation Gate 3.0–3.3. Lihat `Docs/PLAYER_SUPPORT_CUSTOMER_SERVICE_ACCOUNT_APPEALS_DISPUTE_RESOLUTION_GATE_3_8.md`. Tidak ada recovery/support runtime baru.
