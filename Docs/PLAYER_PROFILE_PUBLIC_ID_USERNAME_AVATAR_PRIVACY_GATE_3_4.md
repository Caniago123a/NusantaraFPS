# NusantaraFPS — Gate 3.4: Player Profile, Public Player ID, Username, Avatar & Privacy Settings

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** RANCANGAN / KONTRAK — bukan implementasi backend atau UI produksi.

## 1. Tujuan dan batas otoritas

Gate ini menetapkan kontrak profil pemain yang aman untuk pencarian, tampilan sosial dan privasi. Identitas berikut wajib dipisahkan:
- `game_account_id`: UUID internal stabil, dibuat/dikelola server, menjadi owner canonical seluruh aset dan data domain.
- `public_player_id`: identifier publik yang opaque dan unik untuk menemukan/merujuk profil; bukan credential, bukan rahasia, dan bukan otorisasi.
- `username`: handle pemain untuk pencarian/tampilan. Tidak boleh dipakai sebagai bukti login atau pemilik aset.
- `display_name`: label tampilan yang dapat berbeda dari username jika kebijakan produk kelak mengizinkan.

Provider subject, email, nomor telepon, session ID dan credential tidak boleh menjadi public player ID atau ditampilkan di profil publik. Client tidak boleh memilih atau mengubah `game_account_id`.

## 2. Public player ID dan username

- Public ID diterbitkan server dengan uniqueness constraint dan entropi yang memadai; tidak boleh berurutan atau membocorkan jumlah akun.
- Kebijakan apakah public ID immutable atau dapat dirotasi, serta dampak rotasi pada tautan lama, laporan dan riwayat, masih terbuka.
- Username uniqueness scope (global atau scoped), panjang, karakter, Unicode normalization, case folding, confusable characters, reserved words, profanity, impersonation, rename cooldown/fee dan riwayat nama belum diputuskan.
- Implementasi harus menggunakan satu canonical normalization pipeline sebelum availability check dan penyimpanan; operasi serentak wajib aman terhadap race condition.
- Availability check tidak boleh menjadi sarana enumerasi akun atau mengungkap pemilik username.
- Nama yang melanggar aturan dapat ditolak atau ditinjau melalui kebijakan moderasi yang transparan dan dapat diaudit.
- Jangan mengarang batas karakter, biaya, cooldown, atau aturan uniqueness sebelum keputusan produk disetujui.

## 3. Profil dan avatar

- Profil publik hanya memuat field yang secara eksplisit disetujui, misalnya public player ID, username/display name, avatar catalog ID dan ringkasan aman yang dipilih pemain.
- GARUDA/RAJAWALI adalah faksi pertandingan yang ditetapkan Match Authority, bukan identitas permanen akun atau atribut profil default.
- Statistik, K/D/A, match history, ranking, musim dan pencapaian hanya berasal dari sumber tepercaya Gate 1.8; client tidak dapat mengirim nilai statistik untuk ditulis.
- Avatar awal sebaiknya memakai asset katalog yang dikendalikan proyek. Avatar upload bebas tetap nonaktif sampai pipeline scanning, moderasi, penyimpanan, penghapusan, privasi, biaya dan hak penggunaan disetujui.
- Jangan menerima arbitrary remote URL dari client sebagai avatar; gunakan catalog asset ID atau media reference yang diterbitkan server.
- Perubahan avatar harus divalidasi terhadap katalog, kepemilikan/izin asset dan status moderasi.

## 4. Data publik, privat dan privasi

Data privat yang tidak boleh muncul pada endpoint profil publik meliputi provider subject, email/nomor telepon, recovery factors/challenges, session/device credentials, purchase token, informasi pembayaran, internal account ID, bukti laporan dan catatan moderasi rahasia.

Privacy settings dirancang sebagai preferensi server-owned yang dapat mencakup:
- discoverability melalui public ID/username;
- siapa yang dapat mengirim friend request;
- visibilitas online presence;
- visibilitas profil;
- visibilitas match history/statistics;
- interaksi sosial yang terkait dengan Gate 2.1.

Pilihan, granularitas, default, dan perilaku untuk akun baru belum ditetapkan. Sampai disetujui, jangan mengasumsikan profil/statistik terbuka untuk publik. Terapkan deny-by-default pada field atau interaksi yang belum memiliki kebijakan jelas, tanpa menghalangi fungsi inti yang memang harus tersedia.

Block state dari Gate 2.1 harus mengalahkan discovery, friend request, invitation, DM/chat/voice dan akses sosial lain sesuai kebijakan. Jangan mengungkap kepada pihak yang diblokir bahwa mereka telah diblokir, alasan block, atau identitas pelapor. Unblock tidak otomatis memulihkan friendship/invitation yang telah dicabut.

## 5. API boundary konseptual

Rute berikut adalah proposal kontrak, bukan endpoint yang sudah dibuat:
- `GET /v1/players/{public_player_id}` — hanya proyeksi profil publik yang diizinkan.
- `GET /v1/me/profile` — profil pemilik sesi terverifikasi.
- `PATCH /v1/me/profile` — mutasi field profil yang diizinkan; tidak menerima owner ID.
- `GET /v1/me/privacy` dan `PATCH /v1/me/privacy` — baca/perbarui preferensi privasi akun sendiri.
- `POST /v1/me/username/availability` — pemeriksaan nama yang tidak membocorkan account existence.
- `POST /v1/me/username/change` — perubahan nama idempoten setelah aturan produk disetujui.

Semua endpoint privat mengambil principal dari game session yang diverifikasi server. Server memvalidasi schema, normalisasi, uniqueness, moderation status, rate limit, idempotency, audit dan revision/ETag untuk mencegah lost update. Public endpoint hanya mengembalikan DTO allowlist; jangan serialisasi entity database secara langsung. Cache publik harus memiliki invalidation/versioning saat profil atau privacy settings berubah.

## 6. Integrasi lintas gate

- Gate 3.0–3.3 tetap menjadi otoritas identitas, provider mapping, sesi, linking dan recovery.
- Gate 1.8 tetap menjadi otoritas match statistics, career aggregates, match history dan leaderboard; profil hanya membaca proyeksi yang disetujui.
- Gate 2.1 tetap menjadi otoritas friendship, presence, block dan report. Profil tidak boleh membuat relasi sosial sendiri.
- Gate 2.2/2.3 tetap mengatur chat dan voice authorization; profil publik bukan izin untuk bergabung ke channel.
- Wallet, store, progression, tournament dan inventory tetap terikat ke internal `game_account_id`; username/public ID tidak pernah menjadi owner key.
- Kedua bucket diamond tetap dapat ditransfer; Gate 3.4 tidak mengubah aturan transfer atau provenance.

## 7. Moderasi, audit dan perlindungan pemain

- Username, display name dan avatar catalog selection harus memiliki jalur report/review serta tindakan proporsional.
- Automated detection adalah sinyal, bukan bukti tunggal untuk permanent ban atau penyitaan aset.
- Catat perubahan username/avatar/privacy dengan actor internal, timestamp server, reason/policy version dan before/after reference yang tidak menyimpan data sensitif berlebihan.
- Batasi percobaan username, pencarian dan perubahan profil untuk mencegah scraping, impersonation, harassment dan enumeration.
- Sediakan mekanisme koreksi/appeal untuk keputusan moderasi sesuai Gate 2.1/2.9.
- Retensi riwayat nama, log moderasi, data profil dan permintaan penghapusan memerlukan privacy/legal review.

## 8. Skenario penerimaan — belum dijalankan

- Public ID unik, opaque, tidak berurutan dan tidak dapat digunakan untuk login/otorisasi.
- Client tidak dapat memilih account ID atau mengubah profil akun lain.
- Username canonicalization konsisten untuk Unicode/case/normalization dan collision.
- Dua perubahan username bersamaan tidak dapat memperoleh nama yang sama.
- Reserved/prohibited/impersonating names ditolak atau masuk review sesuai policy.
- Availability/search tidak membocorkan email, provider identity atau account existence.
- Public profile hanya mengembalikan allowlisted fields; private fields tidak bocor melalui error, cache, analytics atau logs.
- Privacy settings diterapkan konsisten pada profile, discovery, presence, friends dan history.
- Block mengalahkan discovery/invitation/chat/voice; unblock tidak menghidupkan relasi yang dicabut.
- Avatar hanya menerima catalog ID yang sah; URL arbitrer dan asset tidak diizinkan ditolak.
- Perubahan profil/privacy menginvalidasi cache dan konsisten lintas perangkat.
- Statistik hanya dapat berasal dari finalized trusted Match Authority aggregates.
- Rate limit, enumeration, scraping, replay, idempotency, concurrency dan audit diuji.
- Data deletion/export/retention dan appeal mengikuti kebijakan yang telah disetujui.
- Seluruh tes tetap NOT RUN sampai dijalankan pada backend staging dan client terintegrasi.

## 9. Keputusan terbuka

Public ID rotation, username uniqueness scope/format/normalization, display name policy, rename limits/cooldown/fee, reserved-name policy, avatar catalog dan upload policy, privacy fields/defaults, profile visibility, statistics/history visibility, search rate limits, retention, deletion/export, moderation SLA, appeal, provider/backend, serta legal/jurisdiction review belum diputuskan. Tidak ada angka, default publik, vendor atau biaya yang diasumsikan.

## 10. Status dan kriteria keluar

Gate 3.4 adalah kontrak desain. Belum ada profile API/database, username reservation service, public ID issuer, avatar upload/storage/moderation pipeline, privacy UI, moderation console, cache service, deployment, security tests, Unity compilation atau Android validation.

Gate dapat ditutup setelah keputusan produk dan privacy/legal disetujui; schema/constraints dan endpoint diimplementasikan; profile allowlist/privacy/block enforcement lulus security dan concurrency tests; trusted statistics read model terintegrasi; moderation/appeal dan data lifecycle tersedia; serta Android client diuji lintas perangkat.

**Status akhir Gate 3.4:** dokumentasi dan kontrak saja — tidak ada fitur runtime yang diklaim selesai.


## Addendum — Search and friend discovery Gate 3.5

Gate 3.5 menggunakan public ID/username Gate 3.4 hanya sebagai lookup key, bukan credential atau authorization. Search hanya mengembalikan allowlisted profile yang discoverable setelah privacy dan block enforcement. Normalisasi query harus identik dengan username normalization; hasil cache/cursor tidak menjadi otoritas. Friend request dan friendship state dimiliki Social Authority Gate 2.1, bukan Profile service. Lihat `Docs/PLAYER_SEARCH_FRIEND_DISCOVERY_SOCIAL_PROFILE_INTEGRATION_GATE_3_5.md`. Tidak ada search/profile discovery runtime yang diimplementasikan.


## Addendum — Support identity disclosure boundary Gate 3.8

Public Player ID/username dapat membantu routing ticket, tetapi bukan credential, proof of ownership atau recovery factor. Support UI dan agent views hanya menampilkan allowlisted profile data sesuai role; private identity/contact/recovery/session/payment fields tetap restricted. Lihat `Docs/PLAYER_SUPPORT_CUSTOMER_SERVICE_ACCOUNT_APPEALS_DISPUTE_RESOLUTION_GATE_3_8.md`. Tidak ada support/profile runtime.


## Addendum — Profile customization and avatar ownership Gate 4.1

Gate 4.1 memperjelas bahwa avatar catalog, frame, nameplate, banner dan profile presentation tidak mengubah identitas/authentication. Avatar upload/arbitrary URL tetap disabled sampai moderation, privacy, copyright, storage dan cost policy disetujui. Equipped cosmetic harus berasal dari authoritative catalog dan ownership Inventory/Achievement yang tervalidasi; profile service tidak dapat mint entitlement. Public/friend views wajib mematuhi per-field privacy dan block enforcement. Lihat `Docs/PLAYER_PROFILE_CUSTOMIZATION_AVATAR_NAMEPLATE_FRAMES_SHOWCASE_GATE_4_1.md`. Tidak ada profile customization runtime.
