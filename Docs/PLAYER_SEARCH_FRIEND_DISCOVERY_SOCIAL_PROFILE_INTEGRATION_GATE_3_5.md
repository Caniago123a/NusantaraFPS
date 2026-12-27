# NusantaraFPS — Gate 3.5: Player Search, Friend Discovery & Social Profile Integration

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** RANCANGAN / KONTRAK — bukan implementasi social backend atau UI produksi.

## 1. Tujuan dan otoritas

Gate ini menghubungkan pencarian pemain dan penemuan teman dengan profil Gate 3.4 serta social graph Gate 2.1. Satu sumber kebenaran tetap dipertahankan:
- Identity mengautentikasi sesi dan menentukan principal internal `game_account_id`.
- Profile mengelola public ID, username, display name, avatar catalog reference dan privacy preferences.
- Search/Discovery hanya menemukan kandidat yang boleh terlihat; tidak membuat friendship.
- Social/Relationship Authority tetap menjadi satu-satunya pemilik friendship state, request lifecycle, block dan report.
- Party/Match/Chat/Voice memeriksa state otoritatifnya sendiri; hasil pencarian atau friendship bukan izin masuk room, party, match atau channel.

Public player ID dan username bukan credential, bukan otorisasi, dan bukan owner key.

## 2. Pencarian pemain

Mode pencarian yang dapat dipertimbangkan:
- exact public player ID;
- exact username;
- prefix username bila kebijakan privasi dan anti-scraping mengizinkan.

Fuzzy search, pencarian massal, pencarian berdasarkan kontak, import address book dan pencarian lintas platform tidak diasumsikan tersedia. Fitur tersebut memerlukan persetujuan privasi, legal, keamanan dan biaya terpisah.

Search harus:
- mengembalikan hanya profil yang discoverable menurut privacy settings terbaru;
- menerapkan block state dua arah sesuai aturan Gate 2.1 tanpa mengungkap siapa memblokir siapa;
- tidak mengembalikan provider subject, email, nomor telepon, internal account ID, session/device data atau bukti moderasi;
- membatasi hasil dan request rate di server; cursor harus opaque, singkat masa berlaku dan terikat pada query/principal/policy revision;
- menormalisasi query dengan pipeline yang sama seperti username Gate 3.4;
- mencegah enumeration, scraping, timing oracle, brute force dan variasi error yang mengungkap keberadaan akun;
- tidak memperlakukan client cache sebagai otoritas privacy/block state.

Exact lookup berdasarkan public ID tidak boleh melewati pilihan discoverability atau block. Respons untuk tidak ditemukan, tidak discoverable, diblokir, atau tidak dapat dilihat harus dirancang agar tidak membocorkan alasan sensitif.

## 3. Friend discovery dan request lifecycle

- Hasil pencarian hanya menyediakan tindakan yang diizinkan server, misalnya melihat profil publik atau meminta pertemanan.
- Friend request dibuat oleh server dari principal sesi aktif; pengirim tidak boleh mengirim account ID miliknya sebagai otoritas.
- Penerima ditentukan server dari target public ID/username yang telah di-resolve dan lolos policy.
- Sebelum create, accept, decline, cancel atau remove, server memeriksa friendship state, block, privacy, account restriction dan request policy terkini.
- Duplicate request, crossed requests, retry, replay dan race harus menghasilkan transisi canonical tunggal serta respons idempoten.
- Request yang sudah dicabut/ditolak/kedaluwarsa tidak boleh hidup kembali karena retry, reconnect, unblock atau replay.
- Block segera mengalahkan request dan friendship interaction sesuai Gate 2.1; unblock tidak otomatis memulihkan friendship/request lama.
- Notifikasi hanya menyampaikan adanya event sosial yang diizinkan; tidak memuat data sensitif atau menjadi bukti otorisasi.
- Friend suggestions berbasis mutual friends, contacts, location, activity atau graph ranking belum disetujui; jangan membuat rekomendasi tersebut sebelum dasar privasi dan aturan opt-in ditetapkan.

Friendship state transitions, request expiry, friend capacity, cooldown, pending-request limits, mutual-request resolution, remove/unfriend semantics dan visibility rules tetap mengikuti keputusan produk Gate 2.1; Gate ini tidak menetapkan angka baru.

## 4. Profil sosial dan presence

- Kartu hasil pencarian dan friend list hanya menampilkan allowlisted profile fields Gate 3.4.
- Presence hanya ditampilkan bila pemain mengizinkan dan Social Presence Authority menyatakan status terkini. Client heartbeat atau cache tidak boleh menciptakan status online.
- Last-seen, current activity, game mode, map, party membership dan match participation tidak ditampilkan secara default tanpa keputusan privacy khusus.
- Faksi GARUDA/RAJAWALI adalah assignment pertandingan, bukan label permanen profil atau friendship.
- Statistik dan match history mengikuti Gate 1.8 serta visibility settings; search/friend service tidak menghitung atau mengubah statistik.
- Status block, report, sanction internal, recovery/security status dan alasan moderation tidak pernah ditampilkan pada profile card.
- Deep links ke profil harus di-resolve ulang dan diotorisasi saat dibuka; cached search result bukan izin akses.

## 5. API boundary konseptual

Rute berikut usulan kontrak, bukan endpoint aktif:
- `GET /v1/players/search?q=...` — pencarian terbatas dengan cursor opaque.
- `GET /v1/players/{public_player_id}/social-summary` — proyeksi sosial yang diizinkan.
- `POST /v1/me/friend-requests` — membuat request ke target yang di-resolve server.
- `GET /v1/me/friend-requests/incoming` dan `/outgoing` — daftar request milik principal.
- `POST /v1/me/friend-requests/{request_ref}/accept`
- `POST /v1/me/friend-requests/{request_ref}/decline`
- `POST /v1/me/friend-requests/{request_ref}/cancel`
- `GET /v1/me/friends` — daftar relasi canonical dengan pagination.
- `DELETE /v1/me/friends/{friend_ref}` — remove/unfriend sesuai policy.

Semua endpoint privat mengambil principal dari verified game session. Target reference harus opaque dan server-resolved. Mutasi memakai idempotency key, authorization per object, rate limits, audit, schema validation dan optimistic revision/concurrency control. Jangan menerima account ID bebas dari client sebagai target authority; gunakan public identifier lalu resolve dan authorize server-side.

## 6. Keamanan, privasi dan anti-abuse

- Enforce discoverability, friend-request permissions, block dan restriction saat query serta kembali saat mutasi; keputusan harus memakai policy revision terbaru.
- Batasi search per akun/session dan sinyal abuse; angka threshold tetap terbuka sampai baseline dan abuse testing tersedia.
- Gunakan pagination/cursor yang tidak dapat diprediksi atau dimanipulasi untuk membaca graph pemain lain.
- Hindari perbedaan pesan/error yang mengungkap apakah target ada, privat, suspended atau memblokir pemohon.
- Jangan mengembalikan daftar teman orang lain kecuali visibilitasnya secara eksplisit diizinkan.
- Audit perubahan request/friendship dan tindakan abuse tanpa menyimpan query sensitif atau PII berlebihan.
- Rate limit tidak boleh menjadi satu-satunya pertahanan; perlu deteksi pola scraping, account farming, spam request dan coordinated harassment.
- Report adalah sinyal untuk moderation, bukan bukti otomatis atau ban otomatis. Appeal dan human review mengikuti Gate 2.1/2.9.
- Account deletion, privacy change, block, suspension dan session revocation harus menginvalidasi cache dan token/cursor yang relevan.

## 7. Integrasi lintas gate

- Gate 3.3 Identity: principal selalu berasal dari sesi server-terverifikasi.
- Gate 3.4 Profile: public ID/username normalization, allowlist, discoverability dan privacy preferences.
- Gate 2.1 Social: canonical friendship, presence, block dan report.
- Gate 2.4 Party: undangan party tetap melalui Party Authority; friendship bukan keanggotaan party.
- Gate 2.2/2.3 Chat/Voice: friend relation tidak otomatis memberi akses channel; block dan channel authorization selalu diperiksa.
- Gate 2.0 Inbox/Notification: notifikasi sosial bukan authority dan tidak memuat konten privat.
- Gate 1.8 Stats: hanya trusted finalized match aggregates.
- Identity/Profile/Social/Party/Chat/Match services tetap memisahkan ownership dan API scopes.

## 8. Skenario penerimaan — belum dijalankan

- Search hanya mengembalikan discoverable profile dan allowlisted fields.
- Exact public ID dan username tidak melewati privacy atau block.
- Search tidak membocorkan account existence, provider identity, email/phone, internal account ID atau moderation state.
- Username normalization identik dengan Gate 3.4 untuk Unicode, case dan confusables.
- Cursor tidak dapat dipakai lintas akun/query/policy revision atau dimanipulasi untuk scraping.
- Block oleh salah satu pihak mencegah discovery/interaksi sesuai policy tanpa mengungkap status block.
- Friend request hanya dibuat atas principal sesi aktif dan target server-resolved.
- Duplicate, crossed, replayed dan concurrent requests menghasilkan satu canonical state.
- Accept/decline/cancel/remove memeriksa authorization, current state, block dan privacy.
- Unblock tidak menghidupkan request/friendship yang sebelumnya dicabut.
- User A tidak dapat membaca/mengubah request atau friend list milik User B.
- Friend relation tidak memberi akses otomatis ke party, private room, match, chat atau voice.
- Presence/statistics/history hanya terlihat sesuai privacy settings dan sumber otoritatif.
- Cache invalidation berjalan saat privacy, block, friendship, restriction dan account status berubah.
- Search/request abuse, rate limits, audit, idempotency, concurrency, pagination dan outage/retry diuji.
- Semua tes tetap NOT RUN sampai dijalankan di backend staging dan client Android terintegrasi.

## 9. Keputusan terbuka

Search mode (exact/prefix), discoverability default, friend request permission/default, friend capacity, request expiry, pending limits, cooldown, crossed-request behavior, unfriend semantics, mutual-friend visibility, presence/last-seen detail, suggestion algorithm, abuse thresholds, cursor TTL, retention, moderation SLA, provider/backend, privacy/legal basis dan biaya belum diputuskan. Jangan mengarang angka atau default.

## 10. Status dan kriteria keluar

Gate 3.5 adalah kontrak desain. Belum ada search endpoint/index, friend discovery service, social graph database, request API, anti-scraping runtime, cache invalidation worker, UI, deployment, security tests, Unity compilation atau Android validation.

Gate dapat ditutup setelah policy produk disetujui; Search/Discovery dan Social Authority diimplementasikan dengan authorization server-side; block/privacy enforcement dan concurrency/idempotency lulus pengujian; abuse monitoring serta appeal tersedia; integrasi notification/party/chat/voice tervalidasi; dan Android client diuji lintas perangkat.

**Status akhir Gate 3.5:** dokumentasi dan kontrak saja — tidak ada fitur runtime yang diklaim selesai.


## Addendum — Social Hub presentation Gate 3.6

Gate 3.6 menempatkan Search/Discovery Gate 3.5 sebagai sumber kandidat untuk UI Social Hub. UI tidak memiliki authority atas discoverability, friendship, block, presence atau profile; setiap action membuka ulang state canonical dan divalidasi server-side. Search results dan cache bukan authorization. Lihat `Docs/SOCIAL_HUB_FRIENDS_SEARCH_UI_INVITATION_CENTER_GATE_3_6.md`. Tidak ada Search UI/runtime yang diimplementasikan.


## Addendum — Tournament roster and guild discovery boundary Gate 5.1

Player search, friendship and public profile discovery may help users find teammates but do not prove guild/team membership, captain role, consent or tournament eligibility. Tournament Authority must resolve team membership and explicit participant acceptance through trusted integration. Public player ID remains non-authenticating. See `Docs/TOURNAMENT_REGISTRATION_TEAM_GUILD_ROSTER_CAPTAIN_AUTHORITY_CHECKIN_GATE_5_1.md`.
