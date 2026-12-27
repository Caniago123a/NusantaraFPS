# NusantaraFPS — Gate 3.2: Account Database Schema, Identity Mapping, Session Persistence & Migration Blueprint

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** RANCANGAN SKEMA DAN MIGRASI — belum menjadi migration yang dijalankan, database aktif, atau backend produksi.

## 1. Tujuan dan batasan

Gate 3.2 merinci penyimpanan identitas internal, relasi provider, sesi, proses linking/recovery, dan migrasi data agar satu pemain tetap memiliki satu identitas internal lintas perangkat.

Prinsip wajib:
- `game_account_id` adalah UUID internal stabil yang dibuat server dan menjadi owner key domain.
- Provider subject adalah identitas login eksternal; bukan primary key domain dan bukan nilai yang boleh dipilih client.
- Public player ID/display name hanya untuk tampilan/pencarian, tidak pernah menjadi credential.
- Android/Unity tidak boleh mengakses database langsung atau mengubah owner, saldo, item, XP, hasil pertandingan, maupun status sesi.
- Wallet, TopUp receipt, tournament reward, store ownership, progression, profile, statistics, social graph dan history harus direlasikan ke `game_account_id`.
- Jangan merge dua akun otomatis ketika identity conflict ditemukan.
- Seluruh diamond dari bucket TopUp maupun tournament reward tetap dapat ditransfer; provenance dipertahankan untuk audit, bukan untuk membatasi transfer.

Gate ini provider-neutral. PostgreSQL adalah bentuk skema konseptual karena blueprint database relasional sudah menjadi kandidat, bukan keputusan vendor final.

## 2. Entitas konseptual

### 2.1 `game_accounts`

Kolom konseptual:
- `game_account_id UUID PRIMARY KEY` — dibuat server.
- `lifecycle_state` — guest, active, restricted, recovery_pending, closed; enum final menunggu policy.
- `created_at`, `updated_at` — UTC.
- `row_version BIGINT` — optimistic concurrency.
- `closed_at NULLABLE` — hanya setelah kebijakan penutupan dan retensi disetujui.

Jangan menaruh password provider, access token, refresh token mentah, purchase token, atau recovery secret pada row akun. State transition harus divalidasi oleh Identity service dan dicatat dalam audit event.

### 2.2 `provider_identities`

Kolom konseptual:
- `provider_identity_id UUID PRIMARY KEY`
- `game_account_id UUID NOT NULL REFERENCES game_accounts`
- `provider_key` dan `provider_subject` — pasangan identitas provider yang sudah diverifikasi server.
- `verified_at`, `linked_at`, `unlinked_at NULLABLE`, `status`, `created_at`, `updated_at`.

Constraint utama: satu pasangan aktif `(provider_key, provider_subject)` hanya boleh terikat ke satu akun. Implementasi dapat memakai unique constraint atau partial unique index sesuai model unlink/history yang dipilih. Pemeriksaan aplikasi saja tidak cukup; constraint database dan transaksi tetap wajib.

Simpan subject minimum yang diperlukan untuk mapping. Jangan simpan provider credential/token mentah. Bila provider mewajibkan identifier sensitif, enkripsi dan batasi akses sesuai hasil security review.

### 2.3 `game_sessions` dan `session_credentials`

Sesi aplikasi dipisahkan dari provider credential:
- `game_sessions`: `session_id UUID`, `game_account_id`, `session_family_id`, `created_at`, `last_used_at`, `expires_at`, `revoked_at`, `revoke_reason`, `session_generation`, dan label perangkat opsional yang diberikan pengguna.
- `session_credentials`: `credential_id UUID`, `session_id`, `credential_hash`, `issued_at`, `expires_at`, `consumed_at`, `revoked_at`, serta `replaced_by_credential_id` untuk lineage rotasi.

Jika refresh credential opaque dipilih, hasil random berentropi tinggi hanya ditampilkan sekali kepada client; database menyimpan hash yang aman, bukan plaintext. Refresh rotation harus atomik: tandai credential lama consumed dan simpan pengganti dalam satu transaksi. Reuse credential lama memicu pencabutan family sesuai kebijakan dan security review. Access token berumur pendek tidak harus disimpan plaintext di database; mekanisme revocation mengikuti format session yang dipilih.

Jangan membuat device fingerprint invasif. Label perangkat bersifat opsional, minim, dan bukan faktor autentikasi.

### 2.4 `account_link_challenges`

Menyimpan challenge linking/upgrade secara aman:
- challenge ID, account ID, provider key, purpose, state/nonce hash, expiry, consumed timestamp, idempotency key, created timestamp.
- Challenge mentah tidak disimpan.
- Callback harus cocok dengan akun, provider, purpose, state/nonce, environment dan masa berlaku.
- Satu challenge hanya dapat dikonsumsi sekali; replay ditolak.

### 2.5 `account_recovery_requests`

Menyimpan metadata minimal recovery:
- request ID, account ID bila sudah dapat ditentukan, metode/factor reference, proof hash/reference, status, created/expiry/completed timestamps, reviewer/service actor dan correlation ID.
- Jangan simpan OTP, recovery code, password, atau bukti rahasia dalam plaintext.
- Respons publik harus mencegah account enumeration.
- Manual support tidak boleh memindahkan akun hanya berdasarkan public ID, display name, screenshot saldo, atau klaim kepemilikan.

Metode recovery, bukti yang diterima, SLA, reviewer workflow dan retensi masih keputusan terbuka.

### 2.6 `account_security_events` dan `account_status_history`

Audit append-only untuk login sukses/gagal, link/unlink, refresh/reuse, revoke, recovery, status change dan security review:
- event ID, account ID nullable bila belum diketahui, event type, outcome, actor/service, occurred_at UTC, correlation ID, reason code, dan metadata allowlist.
- Jangan masukkan token, password, OTP, purchase token, isi chat/voice, atau PII yang tidak diperlukan.
- Akses audit dibatasi, dicatat, dan memiliki retensi yang disetujui.
- Perubahan status akun harus memiliki actor, alasan, dan referensi keputusan; event lama tidak dihapus untuk menyamarkan riwayat.

## 3. Relasi aset dan ekonomi

Semua tabel domain baru harus memakai `game_account_id` sebagai owner internal. Layanan domain tidak boleh mempercayai account ID yang dikirim client; Identity/session middleware menentukan principal server-side.

Catatan kompatibilitas penting:
- Draft `Backend/postgres/002_economy_canonical_ledger_schema.sql` saat ini menggunakan kolom legacy `player_id TEXT` dan `actor_player_id TEXT`.
- Jangan menganggap kolom tersebut sudah sama dengan UUID `game_account_id`, dan jangan menjalankan perubahan destruktif langsung pada migration 002.
- Sebelum backend produksi, buat migration additive terpisah: inventarisasi arti setiap legacy player ID, siapkan mapping terverifikasi ke UUID internal, backfill dengan rekonsiliasi, lalu tambahkan FK/constraint setelah seluruh row terbukti memiliki mapping.
- Ledger, receipt, balance, transfer history, ownership, progression dan tournament history harus mempertahankan riwayat serta idempotency key. Jangan menghapus atau mengganti owner secara massal tanpa rekonsiliasi dan backup yang dapat dipulihkan.
- Kedua bucket diamond tetap transferable, termasuk TopUp dan hadiah turnamen. Sumber transaksi tetap disimpan untuk audit.

## 4. Transaksi, uniqueness dan concurrency

- Pembuatan akun pertama dan provider mapping harus satu transaksi; unique constraint menangani dua login pertama yang bersamaan.
- Linking hanya berhasil jika provider subject belum dimiliki akun lain dan challenge valid.
- Konflik mapping ditolak secara aman; tidak ada auto-merge atau overwrite.
- Session refresh rotation, consume-old/insert-new dan reuse detection harus atomic.
- Account lifecycle transition memakai row version atau conditional update agar request stale tidak menimpa state baru.
- Semua command sensitif memiliki idempotency key dan payload binding; replay dengan payload berbeda ditolak.
- Foreign key dan unique constraints adalah pertahanan terakhir, bukan pengganti validasi service.
- Pilih isolation level berdasarkan pola transaksi dan uji deadlock/retry; jangan mengunci seluruh tabel atau mengandalkan urutan request client.
- API hanya memberi akses melalui service role least-privilege; client tidak menerima kredensial database.

## 5. Migrasi dari identitas lama

Urutan migrasi yang disarankan:
1. Inventarisasi semua sumber ID lama: UGS anonymous player ID, profile, wallet ledger, store, progression, inventory, tournament dan statistik.
2. Tetapkan aturan mapping dan bukti verifikasi untuk tiap sumber. Jangan menyimpulkan dua ID milik orang yang sama hanya dari nama tampilan.
3. Buat tabel internal secara additive dan backup/restore drill sebelum backfill.
4. Buat satu `game_account_id` per identitas lama yang dapat diverifikasi; tandai kasus ambigu sebagai exception untuk review, bukan auto-merge.
5. Backfill relasi domain dalam batch idempotent; catat jumlah source rows, mapped rows, unmatched, duplicate dan conflict.
6. Rekonsiliasi saldo per bucket dengan ledger, receipt, transfer, award dan reversal; total saldo tidak boleh berubah akibat migrasi.
7. Tambahkan FK dan uniqueness setelah orphan/duplicate diselesaikan.
8. Alihkan pembacaan/penulisan melalui backend Identity dan domain service; jangan izinkan client menulis owner.
9. Jalankan canary/staging dengan synthetic accounts, dua perangkat dan concurrency; pantau mismatch sebelum rollout.
10. Pertahankan rollback plan yang tidak menghapus data baru: hentikan cutover, kembalikan routing ke jalur sebelumnya bila aman, lalu rekonsiliasi perubahan sejak checkpoint.

Jangan menganggap setiap UGS anonymous ID otomatis dapat dipulihkan lintas perangkat. Akun guest tanpa faktor/link yang masih dapat dibuktikan harus ditangani sesuai policy recovery yang disetujui.

## 6. Keamanan dan privasi database

- TLS untuk koneksi; encryption at rest dan backup encryption.
- Secrets hanya di secret manager backend, bukan repo, APK, database plaintext, log atau analytics.
- Pisahkan role migration, runtime read/write, read-only analytics dan emergency operations.
- Batasi akses tabel identity/session; audit privileged access.
- Hash credential/challenge dengan algoritma yang sesuai jenis secret; gunakan keyed hashing bila desain token memungkinkan dan lindungi key di secret manager.
- Rate limit login, linking, refresh, recovery dan revoke berdasarkan policy yang diuji; jangan menetapkan angka sebelum threat model dan kapasitas disetujui.
- Minimalkan IP/device metadata dan tetapkan retensi/legal basis sebelum produksi.
- Backup tidak dianggap valid sampai restore membuktikan konsistensi identity mapping, wallet ledger, inventory, progression, tournament dan outbox.

## 7. Rencana pengujian — BELUM DIJALANKAN

- Concurrent first-login pada provider subject sama hanya menghasilkan satu akun/mapping.
- Satu provider subject tidak dapat di-link ke dua akun.
- Challenge expired, salah state/nonce, environment mismatch dan replay ditolak.
- Guest upgrade mempertahankan account ID dan semua aset tepat satu kali.
- Refresh rotation bersamaan menghasilkan satu credential aktif; reuse lama terdeteksi.
- Revoke satu sesi dan seluruh sesi berlaku server-side.
- Recovery tidak mengungkap apakah akun ada dan tidak dapat diambil alih melalui public ID.
- Migrasi idempotent; batch ulang tidak menggandakan data.
- Semua legacy wallet rows terpetakan; rekonsiliasi setiap bucket/ledger tidak berubah.
- FK tidak memiliki orphan; tidak ada duplicate owner mapping.
- Backup restore memulihkan akun dan aset secara konsisten.
- Secret/PII tidak bocor ke logs, traces, crash reports atau push.

Seluruh butir di atas adalah rencana tes. Tidak ada hasil tes yang diklaim.

## 8. Keputusan yang masih terbuka

Provider identity final, PostgreSQL/provider database final, format session/access token, lifetime dan batas sesi, unlink policy, recovery factors, MFA/step-up, perangkat yang ditampilkan, retensi dan penghapusan data, yurisdiksi/legal basis, rate limit, SLA support, serta jadwal migrasi belum disetujui. Gate ini tidak menetapkan angka, vendor, atau kebijakan baru.

## 9. Kriteria keluar Gate 3.2

Gate baru dapat dinyatakan selesai setelah schema migration direview dan dijalankan di staging; uniqueness/FK teruji; provider mapping dan session rotation lulus concurrency/replay tests; legacy ID mapping dan wallet reconciliation terbukti; backup restore berhasil; privacy/security review disetujui; dan rollback plan diuji.

**Status akhir Gate 3.2:** blueprint database dan migrasi. Tidak ada SQL migration baru yang dijalankan, database dibuat/diubah, backend API/session service dideploy, provider dipilih, data pemain dimigrasikan, atau Unity/Android test dilakukan.


## Addendum — Account API, session/device and recovery workflow Gate 3.3

Gate 3.3 mendefinisikan endpoint konseptual untuk provider exchange, session refresh, logout current/all, daftar sesi, revoke per sesi, identity linking/guest upgrade dan account recovery. Semua account principal berasal dari game session yang diverifikasi server; client tidak dapat memilih account ID. Refresh rotation, logout/revoke, link/recovery challenge dan idempotency harus atomic serta replay-safe. Recovery harus mencegah account enumeration dan tidak boleh mengubah kepemilikan aset. Lihat `Docs/ACCOUNT_API_SESSION_DEVICE_RECOVERY_WORKFLOW_GATE_3_3.md`. Tidak ada endpoint atau backend yang diimplementasikan.
