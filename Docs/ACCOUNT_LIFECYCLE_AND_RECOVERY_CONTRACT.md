# NusantaraFPS — Kontrak Siklus Hidup Akun, Linking, dan Recovery

**Status:** rancangan provider-agnostic. Bukan implementasi login/recovery. Identity provider, metode pemulihan, dan backend belum dipilih atau di-deploy. Dokumen ini melengkapi `PLAYER_ACCOUNT_AND_AUTHENTICATION_PLAN.md`, `ACCOUNT_RECOVERY_AND_LINKING_FLOW.md`, dan `PLAYER_IDENTITY_CONTRACT.md`.

## 1. Tujuan dan aturan yang tidak boleh dilanggar

1. Satu pemain memiliki satu internal `game_account_id` yang stabil.
2. Authentication subject dari provider bukan public player tag dan bukan wallet ID.
3. Menghubungkan identitas baru harus mempertahankan `game_account_id`, profil, progres campaign, entitlement senjata, statistik, histori, dan wallet yang sudah dimiliki.
4. Identitas provider yang sama tidak boleh ditautkan ke dua akun game.
5. Login dari perangkat baru harus menemukan akun yang sudah ada; jangan membuat akun/wallet baru bila identitas sudah terhubung.
6. Nama tampilan, player tag, screenshot, atau klaim kepemilikan tanpa bukti provider tidak cukup untuk mengambil alih akun.
7. Jangan meminta atau menyimpan password provider, OTP, recovery code, refresh token, atau bearer token dalam tiket dukungan maupun log.
8. Semua perubahan identitas dan hak akses dilakukan server-side, diaudit, dan idempoten.

## 2. Model data konseptual

### game_accounts
- `game_account_id`: ID internal permanen, dibuat server.
- `account_state`: ACTIVE, RESTRICTED, RECOVERY_REVIEW, atau DELETION_PENDING.
- `created_at`, `updated_at`.
- Jangan pernah memakai display name sebagai primary key.

### external_identities
- `identity_id`: ID internal.
- `provider_key`: nama provider yang dipilih setelah evaluasi.
- `provider_issuer`: issuer tervalidasi.
- `provider_subject`: subject stabil dari token yang sudah diverifikasi.
- `game_account_id`: akun internal yang memiliki identity.
- `verified_at`, `linked_at`, `revoked_at`.
- Unique constraint pada pasangan provider/issuer/subject yang aktif agar satu identity tidak mengarah ke dua akun.

### account_security_events
- `event_id`, `game_account_id`, `event_type`, `actor_type`, `created_at`, `result`, `risk_reason`.
- Simpan metadata minimum untuk audit; jangan simpan token, password, OTP, atau recovery secret.

### recovery_cases
- `case_id`, `game_account_id` bila sudah diketahui, `case_state`, `opened_at`, `reviewed_at`, `closed_at`, `decision_code`.
- Bukti pendukung disimpan terpisah dengan akses terbatas dan retensi yang ditetapkan.
- Jangan menyimpan salinan dokumen identitas kecuali benar-benar diperlukan, dasar hukumnya jelas, dan kontrol akses/retensinya sudah disetujui.

## 3. Alur akun baru / guest

1. Pada peluncuran pertama, provider yang dipilih boleh menerbitkan identitas guest/anonymous sementara.
2. Backend memverifikasi token sesuai dokumentasi provider dan membuat satu `game_account_id`.
3. Semua profil, progres, dan wallet (bila kelak dibuat) mengacu pada ID internal ini.
4. UI memberi peringatan bahwa guest-only mungkin tidak bisa dipulihkan setelah data aplikasi dihapus atau perangkat diganti.
5. Tampilkan ajakan mengamankan akun sebelum pembelian, transfer diamond, hadiah turnamen bernilai, atau progres kompetitif penting diaktifkan.
6. Jangan menyebut guest aman dipulihkan kecuali provider dan pengujian end-to-end membuktikannya.

## 4. Alur linking yang aman

1. Pemain sudah masuk ke akun game yang hendak diamankan.
2. Server membuat challenge linking acak, singkat masa berlakunya, sekali pakai, dan mengikatnya ke `game_account_id` serta sesi yang sedang terautentikasi.
3. Klien memulai autentikasi melalui SDK resmi provider yang dipilih.
4. Klien mengirim bukti/credential hasil provider ke backend melalui jalur TLS.
5. Backend memverifikasi signature, issuer, audience, expiry, nonce/state dan ketentuan khusus provider.
6. Dalam transaksi, backend memastikan provider identity belum terhubung ke akun lain, challenge belum dipakai/kedaluwarsa, dan akun asal masih memenuhi syarat.
7. Backend menyimpan link pada akun yang sama dan menulis security event.
8. Klien mengambil ulang status keamanan akun dari backend.

Jika identity sudah dimiliki akun lain: tolak linking otomatis, jangan pindahkan identity, jangan gabungkan akun, dan jangan memindahkan wallet. Arahkan ke proses dukungan/review.

## 5. Login pada perangkat baru

1. Pemain memilih metode yang sebelumnya ditautkan.
2. SDK provider melakukan autentikasi.
3. Backend memverifikasi credential/token dan mengambil pasangan provider/issuer/subject.
4. Backend mencari external identity aktif dan mengembalikan internal `game_account_id` yang sama.
5. Klien memuat ulang profil, progres, dan wallet snapshot dari server.
6. Jika identity tidak dikenal, jangan menganggapnya sebagai akun lama dan jangan menampilkan profil milik orang lain. Ikuti alur akun baru/guest secara eksplisit dan beri peringatan yang jelas.
7. Bila identity terhubung ke akun RESTRICTED atau RECOVERY_REVIEW, batasi operasi sensitif sesuai keputusan backend.

## 6. Recovery ketika metode utama hilang

- Tidak ada bypass hanya berdasarkan player tag, nama tampilan, screenshot, atau pengetahuan tentang item.
- Sediakan proses dukungan yang menjelaskan data minimum yang diperlukan untuk menilai klaim.
- Verifikasi harus menggunakan bukti kepemilikan yang ditetapkan setelah kajian keamanan dan privasi; jangan mengarang prosedur verifikasi berbasis bukti yang mudah dipalsukan.
- Perubahan identity link pada akun yang memiliki pembelian atau diamond transfer harus mendapat pemeriksaan tambahan.
- Selama review, backend dapat membatasi transfer, top-up, hadiah, dan perubahan identity untuk melindungi pemilik sah.
- Keputusan recovery harus diaudit; notifikasi keamanan dikirim ke kanal lama/baru bila provider dan kebijakan privasi memungkinkan.
- Jangan pernah meminta password, OTP, refresh token, atau bearer token melalui chat/dukungan.
- Jika bukti tidak cukup, tolak pemulihan dengan penjelasan aman; jangan mengambil alih akun orang lain.

## 7. Pencegahan pengambilalihan dan duplikasi

- Unique constraint provider/issuer/subject aktif.
- Challenge linking acak, sekali pakai, pendek masa berlaku, terikat pada akun dan sesi.
- Rate limit untuk login, link, unlink, dan recovery.
- Step-up authentication sebelum unlink metode terakhir atau mengubah metode pemulihan.
- Jangan izinkan unlink metode pemulihan terakhir jika akun tidak memiliki metode aman lain, kecuali proses recovery yang disetujui.
- Deteksi percobaan linking berulang, pergantian identitas berisiko, dan recovery yang tidak biasa.
- Jangan mengekspos apakah suatu email/nomor tertentu terdaftar; gunakan respons yang tidak membocorkan akun.
- Session revocation dan notifikasi perangkat setelah perubahan keamanan penting.
- Internal account ID ditetapkan server dan tidak bisa diubah oleh klien.

## 8. Dampak ke wallet, progres, dan reward

- Wallet owner adalah `game_account_id` internal, bukan provider subject dan bukan device ID.
- Linking/recovery tidak membuat wallet baru, tidak memindahkan saldo, dan tidak mengubah provenance TopUp/TournamentReward.
- Saldo TopUp dan TournamentReward tetap terpisah sebagaimana keputusan Master Project.
- Purchase receipt tetap diverifikasi server-side dan dicatat pada akun internal yang benar.
- Progres 16 tingkat pangkat, 5 tingkat penghargaan, trial 72 jam, serta hadiah permanen tetap terikat pada akun internal yang sama.
- Jangan mengaktifkan top-up, transfer diamond, paid tournament entry, atau reward bernilai sebelum linking/recovery dan token validation lulus tes end-to-end.

## 9. Kontrak endpoint konseptual (belum aktif)

Nama dan bentuk berikut adalah rancangan; sesuaikan setelah provider dipilih.

- `POST /v1/account/identity-link-challenges`: meminta challenge untuk akun terautentikasi.
- `POST /v1/account/identities/link`: menukar bukti provider yang sudah diverifikasi untuk menghubungkan identity ke akun saat ini.
- `GET /v1/account/security`: membaca status guest/linked identity secara aman tanpa mengungkap subject sensitif.
- `POST /v1/account/identities/unlink`: melepas identity dengan step-up auth dan pemeriksaan agar akun tidak terkunci.
- `POST /v1/account/recovery-cases`: membuka permintaan review melalui proses dukungan yang ditentukan.
- `GET /v1/account/recovery-cases/{caseId}`: membaca status kasus setelah pemohon terverifikasi.

Semua operasi mutasi perlu autentikasi, otorisasi, rate limit, idempotency yang sesuai, audit, dan respons error yang tidak membocorkan apakah identitas orang lain terdaftar.

## 10. Status UI yang perlu dirancang

- Akun tamu — belum diamankan.
- Menghubungkan metode pemulihan.
- Link berhasil.
- Autentikasi provider dibatalkan.
- Metode sudah terhubung ke akun lain — perlu dukungan.
- Jaringan/layanan tidak tersedia.
- Akun sedang ditinjau.
- Pemulihan disetujui/ditolak.
- Login berhasil di perangkat baru.
- Akun dibatasi demi keamanan.

## 11. Acceptance test sebelum rilis

- Guest dapat dibuat satu kali dan semua data mengarah ke satu internal account ID.
- Linking identity baru mempertahankan account ID dan semua relasi data.
- Identity yang sudah dipakai akun lain ditolak tanpa merge.
- Dua request linking bersamaan tidak membuat duplicate link.
- Challenge expired/used/wrong-account ditolak.
- Token salah issuer/audience/signature/expiry ditolak.
- Login di perangkat kedua memuat akun dan wallet yang sama.
- Reinstall tanpa metode pemulihan menunjukkan keterbatasan guest secara jujur; tidak menjanjikan recovery.
- Recovery tanpa bukti cukup ditolak dan tidak mengubah identity link.
- Unlink metode terakhir ditolak kecuali ada jalur aman yang telah disetujui.
- Perubahan keamanan dicatat tanpa token/secret di log.
- Pembatasan akun mencegah transfer/top-up sensitif sesuai kebijakan server.
- Tidak ada wallet ganda atau perubahan provenance setelah linking/recovery.

## 12. Keputusan yang masih terbuka

Sebelum implementasi, pilih setelah verifikasi dokumentasi Unity 6.3 LTS, dukungan Android, biaya, dan kemampuan server-side:
- Identity provider dan metode linking yang didukung.
- Apakah guest account dapat di-upgrade/link oleh provider tersebut.
- Cara token server-side diverifikasi.
- Kanal notifikasi dan dukungan recovery.
- Kebijakan unlink, account deletion, retensi data, dan proses banding.
- Persyaratan hukum/privasi Indonesia dan Google Play.

Jangan memilih provider hanya karena gratis sementara. Periksa batas penggunaan, biaya setelah melewati kuota, kebutuhan kartu, egress, email/SMS, penyimpanan, dan risiko lock-in.

## 13. Status implementasi

Belum ada provider dipilih, endpoint dibuat, login/link/recovery UI, email/SMS delivery, backend token validation, atau pengujian reinstall/perangkat kedua. Dokumen ini hanya kontrak desain di repository. Jangan menyebut akun NusantaraFPS sudah bisa dipulihkan sebelum tes end-to-end pada perangkat nyata.


## Addendum — Gate 0.6 operational security policy

The detailed state machine, one-time linking challenge, device-change login, unlink protection, recovery case workflow, support evidence boundaries, notification/privacy rules, economy isolation, and acceptance matrix are defined in `Docs/ACCOUNT_LINKING_RECOVERY_SECURITY_GATE_0_6.md`.

Important release rule: do not enable real-money TopUp, player-to-player diamond transfers, paid tournament entry, valuable prize claims, or identity rebind/unlink until server-side token verification, linking/recovery, authorization, abuse controls, and end-to-end tests have passed. Both Purchased/TopUp and TournamentPrize diamond buckets remain separately auditable and transferable under the approved Master Project rule; account recovery must not move or reclassify balances.

This remains design-only. No provider-specific linking adapter, UI, endpoint, database, support operation, or runtime test exists.

## 10. Client read-only account security status seam

- `IPlayerAccountSecurityTransport` exposes only the current authenticated account's account-link status. It must derive account ownership from the verified server session and must not accept a client-supplied account/player ID.
- `PlayerAccountSecurityService` maps valid guest/linked display snapshots, unauthorized responses, empty responses, explicit service-unavailable failures, and timeouts into distinct outcomes.
- An unavailable/empty/unauthorized response is never converted into `GuestUnlinked`. This prevents the UI from falsely telling a player their account is unsecured when the server did not provide an authoritative answer.
- The seam is read-only. It does not implement provider linking, unlinking, recovery, or wallet authorization. No endpoint path or wire JSON shape is invented; a concrete transport must wait for the selected backend API contract.

## 11. Combined account overview orchestration

- `PlayerAccountOverviewService` loads the authenticated player's profile summary and authoritative account-link status concurrently, then creates the existing immutable `PlayerAccountScreenSnapshot`.
- The UI receives a guest recovery prompt only when the security service explicitly returns `GuestUnlinked`. Missing configuration, empty response, unauthorized session, timeout, or service outage never becomes a guest state.
- Profile and security failures remain distinct: authentication-required, service-unavailable, or profile-unavailable. No local player ID is accepted as an identity selector.
- This service only prepares presentation data. It does not perform identity linking, account recovery, wallet operations, or authorization decisions.

## 12. Authenticated client request boundary

- `IPlayerAccountSecurityRequestTransport` is the lower-level request seam and receives only the short-lived access token plus cancellation. Its concrete implementation must use HTTPS and must not accept an account/player ID from the client.
- `AuthenticatedPlayerAccountSecurityTransport` obtains the current token from the shared token-provider abstraction, rejects missing/blank tokens before any request, and forwards cancellation.
- The adapter does not define an endpoint, HTTP method, JSON schema, retry policy, or server response parser. Those remain blocked on an approved backend API contract.
- The adapter does not cache account-link state or infer guest status from network errors. The higher-level service remains responsible for mapping transport outcomes.


## 13. Combined account overview fault isolation (Section 89)

- The account overview starts profile and account-security reads concurrently, but an unexpected exception from either dependency must not escape as an unhandled UI flow or be mistaken for a successful guest state.
- Unexpected account-security transport faults fail closed as `ServiceUnavailable`; unexpected profile faults become `ProfileUnavailable`.
- An unauthorized exception from either read maps to `AuthenticationRequired`. Caller-requested cancellation remains cancellation and is never converted into a normal failure snapshot.
- No exception message, credential, token, provider subject, or account identifier is exposed in the presentation snapshot.
- These mappings are presentation safety behavior only. The server remains authoritative for account identity and protected operations.
- Added source tests for unexpected security faults, unexpected profile faults, and unauthorized exceptions during combined loading.
- Verification boundary: source committed and read-back only. Unity compilation and EditMode execution have not been performed; no backend endpoint or live service is implied.


## 14. Shared account overview composition (Section 90)

- `PlayerAccountOverviewComposition.Create` is the single composition point for the read-only profile + account-security overview.
- The same `IPlayerAccessTokenProvider` instance is injected into both authenticated transport decorators. Each read obtains its own current short-lived token; tokens are not cached by this composition layer.
- The composition requires non-null token provider, profile request transport, and account-security request transport. Missing dependencies fail immediately with an argument error rather than creating a partially configured account screen.
- Concrete request transports remain supplied by a future approved backend integration. This composition layer does not define URL, HTTP method, serialization format, retries, or server identity rules.
- Added source tests for both requests using the shared token provider and for each missing dependency.
- Verification boundary: GitHub source read-back only. Unity compilation and EditMode execution remain unverified; no live API or backend is connected.


## 15. Account overview load lifecycle coordinator (Section 91)

- `PlayerAccountOverviewLoadCoordinator` owns only the lifetime of read-only account overview requests for one screen/session; it does not own authentication or protected-operation authorization.
- Starting a newer load cancels the coordinator's previous load. Caller cancellation is linked to the active request, and disposing the coordinator cancels the active request and rejects future loads.
- A result is returned only if its request is still the active generation when the service completes. This prevents a slow, superseded response from being presented as the latest screen state, even if a future transport fails to observe cancellation promptly.
- Cancellation remains cancellation; it is not converted to a guest state, service success, or an ordinary failure snapshot.
- The coordinator accepts the already-composed `PlayerAccountOverviewService`; it does not invent backend transports, endpoint URLs, UI objects, or scene references.
- Added EditMode source tests for superseding loads, disposal, and missing dependencies.
- Verification boundary: GitHub source write/read-back only. Unity compilation, EditMode execution, scene/UI wiring, backend/API integration, and Android runtime remain unverified.


## 16. Read-only account overview screen adapter (Section 92)

- Added `PlayerAccountScreenPresentation` to map immutable account snapshots into Indonesian UI text for loading, ready, guest-unlinked, authentication-required, profile-unavailable, and service-unavailable states.
- Presentation text does not expose internal player IDs, provider subjects, access tokens, or raw transport exception details. A service outage is explicitly described as an unverified security status, never as a guest account.
- Added `PlayerAccountOverviewScreenController` as a Unity UI view adapter. It accepts an already-composed `PlayerAccountOverviewService` through `Configure`, uses the lifecycle coordinator for refresh, cancels work when disabled, and supports a serialized refresh button and text fields.
- The controller does not construct request transports, select an identity provider, create a scene/prefab, or perform account linking/recovery. A scene composition root and approved backend request transports are still required before the screen can load live data.
- Added source tests for guest prompting, linked-provider display, service-outage fail-closed messaging, authentication-required profile hiding, and null snapshots.
- Verification boundary: GitHub source write/read-back only. Unity compilation, EditMode execution, Inspector wiring, scene integration, backend/API integration, and Android device behavior remain unverified.


## 17. Account overview API and session credential boundary (Section 93)

- The Unity Authentication provider credential and the Nusantara game-session credential are separate credential stages. The provider credential proves the provider principal at the approved exchange boundary; under Gate 3.1, protected profile/security APIs use the Nusantara game session after server verification, account mapping, and lifecycle checks.
- Existing client token-provider and authenticated profile/security adapters currently pass an untyped string and do not encode this distinction. They must not be connected to protected endpoints until the accepted credential type is explicitly approved. Do not reinterpret a UGS token as a game-session token.
- Proposed own-account reads are `GET /v1/me/profile` (Gate 3.4 profile allowlist) and `GET /v1/me/security` (minimal account-link/recovery display state). These are proposed semantics only, not implemented endpoints.
- Both endpoints derive the canonical owner from the verified game session and accept no client-selected `game_account_id`, Account ID, Unity Player ID, or sender identity.
- `PlayerProfile.playerId` remains an ambiguous legacy/domain field until its wire mapping is approved. It must never expose internal `game_account_id` or provider subject. Public Player ID, username, display name, and internal account owner are distinct concepts.
- Profile/career statistics must be allowlisted and sourced from trusted Match/Tournament authorities. Account-security outage, empty response, malformed status, or unauthorized state must never be represented as guest-unlinked.
- Wallet SQL owner-key reconciliation remains a separate additive migration design. Legacy TEXT player-ID values must be proven and mapped to the canonical UUID; no blind cast, destructive rename, or edit to applied migration is permitted.
- Full source audit and acceptance checklist: `Docs/ACCOUNT_OVERVIEW_API_SESSION_BOUNDARY_SECTION_93.md`.
- No backend, API, OpenAPI, transport, serializer, verifier, credential storage, or database migration was implemented. Unity, backend, EditMode, and Android integration tests remain unrun.


## 18. Typed game-session credential boundary (Section 94)

- `IPlayerAccessTokenProvider` remains the Unity Authentication provider access-token contract. It must not be treated as a Nusantara game-session credential.
- Added `PlayerGameSessionCredential` and `IPlayerGameSessionCredentialProvider` as distinct typed contracts for the credential issued by the Nusantara backend after provider verification and account mapping.
- Added typed protected own-profile and own-account-security request interfaces accepting `PlayerGameSessionCredential`, not an untyped provider token string. These interfaces accept no caller-supplied owner ID.
- `PlayerGameSessionCredential.ToString()` is redacted. The actual Value remains sensitive and must never be logged, displayed, serialized to ordinary DTOs, or persisted in plaintext.
- No concrete provider, session exchange, secure storage, refresh/revocation, backend endpoint, or HTTP transport exists yet. Existing account composition is intentionally not wired to the new interfaces until those dependencies and schemas are approved.
- Source test file: `Assets/Tests/EditMode/Player/PlayerGameSessionCredentialTests.cs`. Tests have not been executed in Unity.
- Full design and limitations: `Docs/GAME_SESSION_CREDENTIAL_TYPED_CONTRACT_SECTION_94.md`.


## 19. Wire DTO and account status mapping readiness (Section 95)

- The legacy `PlayerProfile.playerId` field has no approved wire meaning. It must not be assumed to be `public_player_id`, username, internal `game_account_id`, or provider subject. Public ID, username, display name, and canonical private owner identity remain distinct.
- The existing ASCII 3–16 `PlayerDisplayNameValidator` is only legacy client-side display-name feedback; it is not the canonical username policy. Gate 3.4's Unicode normalization, uniqueness scope, confusable/reserved-name rules, moderation, and rename policy remain open.
- `PlayerProfileSummary.TryValidate` enforces domain consistency but does not define or validate a network schema and does not make the client authoritative for competitive statistics. Future wire DTOs must be separate and mapped only from approved allowlists and trusted Match/Tournament projections.
- UI `PlayerAccountLinkStatus` is not equivalent to Gate 0.6's server security state machine. A reviewed explicit mapper is required; unknown/malformed status must fail closed and never become guest-unlinked.
- DTOs, strict deserialization, and status mapping must wait for versioned OpenAPI approval covering exact property names, nullability, identifier semantics, security status vocabulary, errors, versioning, and accepted game-session credential behavior.
- Full audit and implementation gate: `Docs/ACCOUNT_WIRE_DTO_STATUS_MAPPING_SECTION_95.md`. No wire DTO, serializer, endpoint, or transport was implemented in Section 95; Unity/backend/staging/Android tests remain unrun.


## 20. Cross-module API authentication and identity exposure audit (Section 96)

- Wallet OpenAPI currently describes generic Bearer/JWT authentication but does not identify whether the token is a Unity Authentication provider credential or a Nusantara game-session credential. Under the current architecture, protected Wallet APIs use the approved Nusantara game-session credential; UGS provider credentials remain limited to the approved exchange boundary.
- WalletSnapshot currently requires `accountId`, described as a stable Nusantara Account ID. Since canonical `game_account_id UUID` is an internal owner key, its client exposure must be justified or removed before release. A public-safe opaque reference, if needed, must be distinct and non-authoritative.
- Wallet transfer `recipientAccountId` semantics must be reconciled with public Player ID/recipient lookup and private canonical owner identity. The client must not select sender identity.
- Gate 3.3 proposes `code/message/correlation_id`, while Wallet OpenAPI currently uses `errorCode/message`. A shared versioned error convention is required before implementation.
- Full audit: `Docs/CROSS_MODULE_API_AUTH_IDENTITY_EXPOSURE_AUDIT_SECTION_96.md`. Wallet OpenAPI was intentionally not edited pending cross-module decisions. No runtime API/backend integration is claimed.
