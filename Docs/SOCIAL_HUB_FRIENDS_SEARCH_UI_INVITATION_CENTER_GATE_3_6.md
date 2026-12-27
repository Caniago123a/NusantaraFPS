# NusantaraFPS — Gate 3.6: Social Hub, Friends List, Player Search UI & Invitation Center

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** RANCANGAN UX, UI STATE & INTEGRATION CONTRACT — bukan UI/backend runtime.

## 1. Tujuan dan ruang lingkup

Gate ini merancang satu Social Hub sebagai pintu masuk fitur sosial:
- Friends List;
- Player Search;
- Incoming/Outgoing Friend Requests;
- Party Invitations;
- Social Notifications/Inbox entry point;
- profile preview dan tindakan yang diizinkan.

Social Hub adalah presentation/orchestration layer. Ia tidak memiliki friendship, presence, block, notification, party atau account state. Semua data berasal dari domain authority masing-masing dan setiap mutasi divalidasi ulang server-side.

## 2. Struktur navigasi konseptual

Bagian utama yang dapat diakses dari Lobby:
1. **Friends** — daftar teman yang boleh ditampilkan.
2. **Search Players** — pencarian berdasarkan exact public ID/username dan mode lain hanya jika policy Gate 3.5 mengizinkan.
3. **Requests** — incoming dan outgoing friend requests.
4. **Invitations** — undangan party yang masih berlaku.
5. **Inbox** — pintu ke notifikasi sistem/sosial; notifikasi bukan authority.

Tab, urutan, badge unread, shortcut dan layout akhir perlu divalidasi pada layar Android kecil. Tidak menetapkan jumlah slot teman, ukuran halaman, batas hasil atau limit undangan di Gate ini.

## 3. Friends List UI contract

Setiap row hanya boleh menampilkan allowlisted fields Gate 3.4, misalnya avatar catalog reference, username/display name dan presence bila visibility diizinkan.
- Presence label dapat berupa online/offline atau status lain hanya jika Presence Authority dan privacy policy mendukungnya.
- Jangan tampilkan last-seen, current activity, map, match, party atau lokasi tanpa persetujuan kebijakan tersendiri.
- Friend row menyediakan profile preview dan tindakan yang sesuai current relationship, privacy, block dan restriction state.
- Sort order (online-first, alphabetical, recent interaction) belum diputuskan; jika kelak ada, sorting tidak boleh mengungkap presence privat.
- Pagination/virtualization diperlukan untuk daftar besar; cursor server-owned dan terikat principal/revision.

## 4. Player Search UI contract

- Search input memakai query normalization yang sama dengan Gate 3.4/3.5.
- Search submit/cancel, loading, empty, error, retry dan rate-limited states harus jelas.
- Hasil hanya profil discoverable dan allowlisted; exact ID tidak melewati privacy/block.
- Search results tidak boleh menampilkan alasan kenapa profil tidak ditemukan/terlihat.
- Jangan menyimpan hasil lama sebagai sumber otoritas. Saat membuka profile atau menekan Add Friend, lakukan revalidation server-side.
- Debounce dapat menjadi optimasi UI, tetapi bukan pengganti rate limiting server.
- Tidak membuat bulk search, contact import, arbitrary invite by external URL atau fuzzy search sebelum policy disetujui.

## 5. Friend Requests UI contract

Incoming request menampilkan pengirim yang boleh dilihat dan tindakan Accept/Decline hanya bila server mengizinkan. Outgoing request dapat menampilkan status dan Cancel bila masih valid.
- Tombol disable/loading mencegah double-tap UX; server idempotency tetap wajib.
- UI harus menangani request yang sudah berubah di perangkat lain: refresh canonical state dan tampilkan hasil tanpa menghidupkan request.
- Duplicate/crossed requests mengikuti Social Authority canonical transition; client tidak menentukan pemenang race.
- Block, privacy change, restriction, expiry atau account deletion dapat membuat tindakan tidak tersedia; UI tidak mengungkap alasan sensitif.
- Empty state dan error tidak boleh menyiratkan bahwa target memblokir pengguna.

## 6. Party Invitation Center

- Invitation card hanya berasal dari Party Authority atau Inbox event yang sudah diverifikasi; push notification bukan sumber state.
- Detail yang ditampilkan dibatasi pada metadata yang disetujui: inviter display profile, party label/mode bila diizinkan, expiry/status yang diperlukan.
- Jangan menampilkan private room code, access token, internal account ID, member contact atau data privat.
- Accept/Decline harus memanggil Party Authority dan revalidate recipient, inviter authority, expiry, block/privacy, capacity, sanction, party lifecycle serta current membership.
- Accept invitation bukan auto-join chat/voice, bukan auto-queue, dan bukan jaminan masuk match. Masing-masing domain melakukan authorization sendiri.
- Undangan yang expired/revoked/consumed/blocked tidak boleh hidup kembali akibat retry, notification tap, reconnect atau stale cache.
- Party invitation expiry, capacity, invitation limits dan party policy tetap mengikuti Gate 2.4; tidak ada angka baru ditetapkan di sini.

## 7. State, cache dan sinkronisasi lintas perangkat

Setiap panel harus memiliki state eksplisit:
- initial/loading;
- loaded/empty;
- refreshing;
- action pending;
- recoverable error/offline;
- unauthorized/session expired;
- rate limited;
- stale/revision conflict.

Rules:
- Server response adalah canonical; local optimistic state hanya sementara dan harus rollback/reconcile bila server menolak.
- Gunakan revision/ETag atau cursor contract jika disediakan domain service.
- Jangan menampilkan presence stale seolah real-time; tampilkan unknown/unavailable bila freshness tidak terjamin.
- Privacy, block, friendship, invitation, session revocation dan moderation changes harus menginvalidasi cache yang relevan.
- Reconnect harus fetch/reconcile state terbaru; jangan replay mutasi non-idempotent.
- Badge/unread count berasal dari Inbox/Notification Authority, bukan hitungan lokal event yang mungkin duplikat.

## 8. Accessibility, mobile UX dan safety

- Kontrol utama dapat dijangkau dengan satu tangan dan memiliki touch target yang memadai; ukuran final perlu diuji pada perangkat Android target.
- Teks status tidak hanya dibedakan lewat warna; gunakan label/icon yang jelas dan aksesibilitas.
- Loading/error/empty state menyediakan pesan singkat dan tindakan pemulihan yang sesuai.
- Confirmation diperlukan untuk tindakan destruktif yang disetujui policy; jangan menambah konfirmasi berulang pada aksi ringan.
- Hindari menampilkan PII, alasan block/report, detail moderation atau informasi keamanan pada toast, push preview, screenshot/debug log.
- Jangan meminta microphone permission dari Social Hub; voice permission hanya saat pemain memulai fitur voice sesuai Gate 2.3.
- Tidak boleh ada tombol palsu/dekoratif: semua kontrol yang ditampilkan harus punya kontrak aksi dan error state.

## 9. Kontrak integrasi antar layanan

- Profile/Search Gate 3.4/3.5: public profile projection, discoverability, normalized search, profile preview.
- Social Authority Gate 2.1: friends, requests, presence, block, report.
- Party Authority Gate 2.4: party invitation lifecycle dan membership.
- Inbox Gate 2.0: notification list, unread state dan deep-link routing; notifikasi tidak mengeksekusi mutasi.
- Chat/Voice Gate 2.2/2.3: akses hanya melalui channel authorization terpisah.
- Identity Gate 3.3: verified session dan principal; session expiry mengunci mutasi dan memicu re-auth.
- Matchmaking Gate 2.5: queue hanya setelah Party/Matchmaking Authority memvalidasi party/ticket.
- UI tidak boleh menulis friendship, presence, block, party membership, match roster, notification delivery atau wallet/reward state secara lokal.

## 10. Telemetry dan privasi

Telemetry hanya mengukur agregat UX yang diperlukan: load latency, error class, retry, action outcome dan crash. Hindari query pencarian mentah, username/public ID, message content, invitation secret, private room code, contact info dan token. Event analytics tidak menjadi sumber kebenaran dan harus mengikuti retention/privacy policy.

## 11. Skenario penerimaan — belum dijalankan

- [ ] Social Hub membuka panel Friends/Search/Requests/Invitations/Inbox sesuai session state.
- [ ] Semua panel memiliki loading, empty, error, retry, offline, unauthorized dan rate-limited states.
- [ ] Friend rows hanya menampilkan allowlisted profile dan presence yang boleh terlihat.
- [ ] Search results mematuhi Gate 3.4/3.5 privacy, normalization, block dan rate limit.
- [ ] Add/Accept/Decline/Cancel friend request memanggil Social Authority; double tap/retry tidak menggandakan state.
- [ ] Cross-device changes direkonsiliasi dan stale action tidak menghidupkan state lama.
- [ ] Party invitation berasal dari canonical Party/Inbox state; push tap tidak menerima/join otomatis.
- [ ] Accept/Decline invitation revalidate semua policy dan tidak memberi akses chat/voice/queue secara otomatis.
- [ ] Expired/revoked/consumed invitation tidak dapat digunakan ulang.
- [ ] Cache/badges/presence diinvalidasi atau ditandai stale setelah perubahan policy/state.
- [ ] Tidak ada PII, private room code, token, moderation evidence atau block reason di UI/log/telemetry.
- [ ] Touch controls, readability, accessibility dan layout diuji pada berbagai resolusi Android.
- [ ] Session expiry/revocation menghentikan mutasi dan mengarahkan re-auth.
- [ ] Semua UI action memiliki loading, success/failure handling dan server reconciliation.
- [ ] Unity compile, Play Mode, Android device, multi-device integration dan accessibility tests benar-benar dijalankan sebelum release.

## 12. Keputusan terbuka

Final navigation/tab order, visual design, friend sorting, page size, search debounce, badge rules, presence freshness, invitation card fields, empty/error copy, accessibility target, offline behavior, analytics retention, server API contract, Android minimum/device matrix dan localization belum diputuskan. Tidak ada batas angka, slot, expiry atau biaya yang diasumsikan.

## 13. Status dan kriteria keluar

Gate 3.6 adalah rancangan UX dan kontrak integrasi. Belum ada Unity UI scene/prefab, navigation controller, search/friends/requests/invitation widgets, backend endpoints, live notifications, cache worker, deployment, automated tests, Unity compilation atau Android validation.

Gate dapat ditutup setelah UX dan accessibility disetujui; API/domain services tersedia; seluruh tindakan terhubung ke authority server; privacy/block/session/cross-device reconciliation diuji; UI diuji pada perangkat Android target; dan acceptance tests lulus.

**Status akhir Gate 3.6:** dokumentasi dan kontrak saja — tidak ada UI/runtime yang diklaim selesai.


## Addendum — Safety Center integration Gate 3.7

Social Hub dapat menautkan Blocked Players, Reporting Center, report receipt/status milik sendiri dan appeal entry bila eligible. Semua data berasal dari Social/Moderation authority; UI tidak menampilkan reporter identity, restricted evidence, moderator notes atau hidden detection signals. Report bukan keputusan bersalah; appeals mengikuti sanction/case authorization. Lihat `Docs/PLAYER_SAFETY_BLOCK_REPORT_MODERATION_APPEAL_GATE_3_7.md`. Tidak ada UI integration yang diimplementasikan.
