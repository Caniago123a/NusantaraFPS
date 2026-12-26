# NusantaraFPS — Rancangan Database Roster Room 5v5

**Status:** rancangan logis provider-agnostic. Contoh SQL memakai PostgreSQL sebagai ilustrasi saja; database/provider belum dipilih, dibuat, atau di-deploy. Dokumen ini melengkapi `AUTHORITATIVE_ROOM_ROSTER_API.md` dan tidak mengubah keputusan Master Project.

## 1. Tujuan dan batas

Menyediakan model penyimpanan konsisten untuk room publik/private, keanggotaan, roster GARUDA/RAJAWALI, lock snapshot, dan perintah idempoten. Target match tetap 10 akun unik: tepat 5 GARUDA (Biru) dan 5 RAJAWALI (Merah).

Database bukan sumber kebenaran tunggal untuk status koneksi real-time. Server harus memeriksa sumber sesi/transport tepercaya pada saat lock dan start. Jika status koneksi tidak dapat dipastikan atau terlalu lama, operasi gagal tertutup.

Belum termasuk: implementasi provider, autentikasi permanen, billing, wallet/diamond, matchmaking produksi, anti-cheat, atau kebijakan reconnect setelah match dimulai.

## 2. Entitas dan relasi logis

### rooms
- `room_id`: ID unik room.
- `owner_account_id`: internal account ID pemilik yang ditetapkan server.
- `visibility`: `PUBLIC` atau `PRIVATE`.
- `state`: `FORMING`, `LOCKED`, `STARTED`, atau `CANCELLED`.
- `max_players`: selalu 10 untuk format 5v5 ini.
- `roster_version`: bilangan monotonik, bertambah setiap ada perubahan roster relevan.
- `locked_roster_version`: versi snapshot terkunci, nullable.
- `match_id`: ID match yang dibuat server, nullable sebelum start.
- timestamps pembuatan/perubahan.

### room_participants
- `participant_id`: ID peserta sesi.
- `room_id`: relasi ke room.
- `account_id`: internal account ID dari token yang diverifikasi server.
- `team`: `GARUDA` atau `RAJAWALI`, ditetapkan server; nullable saat belum ditetapkan.
- `membership_state`: `ACTIVE` atau `LEFT`.
- `connection_state`: proyeksi status koneksi dari transport tepercaya, bukan input klien.
- `connection_observed_at`: waktu observasi status terakhir.
- `joined_at`, `left_at`, `updated_at`.

Satu akun hanya boleh mempunyai satu membership aktif dalam room yang sama. Reconnect sebelum start harus mengikat kembali akun terautentikasi ke membership yang sama, bukan membuat akun/peserta duplikat.

### room_roster_locks
- `room_id`, `roster_version`: kunci unik snapshot.
- `snapshot_json`: daftar immutable sepuluh participant ID, account ID internal, dan team pada saat lock.
- `snapshot_hash`: hash kanonis untuk audit/integrity.
- `locked_by_account_id`, `locked_at`.
- Lock lama tidak boleh dianggap berlaku setelah versi roster berubah.

### room_commands
- `command_id`, `room_id`, `actor_account_id`, `command_type`.
- `idempotency_key`, `canonical_payload_hash`, `result_reference`, `result_status`, timestamps.
- Key dan ruang lingkup unik ditetapkan konsisten, misalnya (room_id, actor_account_id, command_type, idempotency_key).
- Retry dengan key dan hash payload sama mengembalikan hasil tersimpan; key sama dengan payload berbeda ditolak.

### matches
- `match_id`: ID unik hasil start server.
- `room_id`: satu match per room untuk lifecycle ini.
- `locked_roster_version`: versi roster yang menjadi dasar match.
- `created_at`, `started_at`.
- Constraint unik pada `room_id` mencegah dua match dibuat dari satu room.

## 3. Constraint wajib

1. `rooms.max_players = 10` untuk room 5v5.
2. Participant aktif unik berdasarkan (room_id, account_id) dan (room_id, participant_id).
3. Team hanya GARUDA/RAJAWALI atau null sebelum ditetapkan.
4. Satu lock untuk satu (room_id, roster_version).
5. Satu match maksimum per room.
6. Idempotency key unik dalam scope yang ditetapkan.
7. Foreign key menjaga relasi room, participant, lock, command, dan match.
8. Penghitungan tepat 5/5 harus divalidasi di transaksi server; constraint baris biasa saja tidak cukup untuk menjamin agregat 5/5.

## 4. Aturan transaksi

### A. Join / leave / reconnect sebelum start

Dalam satu transaksi:
1. Kunci baris room untuk serialisasi perubahan roster.
2. Pastikan room masih `FORMING` (atau status lain yang secara eksplisit mengizinkan perubahan; untuk desain awal, perubahan setelah LOCKED membatalkan lock dan kembali ke FORMING).
3. Verifikasi token dan internal account ID di lapisan server.
4. Terapkan join/leave/reconnect tanpa membuat membership aktif duplikat.
5. Tambah `roster_version` satu kali untuk perubahan roster yang berhasil.
6. Hapus/invalidasi referensi lock aktif dan kosongkan `locked_roster_version`.
7. Commit; jika salah satu langkah gagal, rollback seluruh perubahan.

Reconnect sebelum start mengembalikan akun yang sama ke participant membership yang sudah ada. Jangan percaya account ID atau participant ID yang dikirim klien tanpa pemetaan server.

### B. Lock roster

Dalam satu transaksi yang diserialisasi:
1. Kunci room row; pastikan state `FORMING` dan `expectedRosterVersion` sama dengan versi terbaru.
2. Ambil daftar participant aktif dari database.
3. Minta/validasi snapshot koneksi segar dari layanan sesi/transport tepercaya; jika gagal atau observasinya kedaluwarsa, tolak lock.
4. Pastikan tepat 10 account ID unik dan 10 participant ID unik.
5. Server menetapkan atau memverifikasi tepat 5 GARUDA dan 5 RAJAWALI. Nilai team dari klien diabaikan.
6. Simpan snapshot immutable beserta hash untuk versi tersebut.
7. Set state `LOCKED` dan `locked_roster_version` ke versi yang sama.
8. Simpan hasil command idempoten dan commit.

Jika jumlah, identitas, koneksi, atau komposisi tidak valid, tidak boleh ada lock parsial.

### C. Start match

Dalam satu transaksi:
1. Kunci room row dan validasi pemanggil sesuai hak host yang disimpan server.
2. Pastikan state `LOCKED`, versi lock sama dengan versi roster sekarang, dan match belum dibuat.
3. Validasi ulang eligibility dan status koneksi terkini dari sumber tepercaya. Jika ada disconnect atau status tidak dapat diverifikasi, tolak start dan invalidasi lock.
4. Pastikan snapshot terkunci tetap berisi 10 akun unik dengan komposisi 5/5.
5. Buat satu `match_id`, insert match dengan unique room ID, ubah state menjadi `STARTED`.
6. Simpan hasil idempotency command dan commit.

Dua permintaan start bersamaan harus diserialisasi; constraint unik match per room menjadi lapisan pertahanan tambahan. Retry sah dengan key/payload sama mengembalikan match ID yang sama.

## 5. Pembagian tim

- Server merupakan satu-satunya otoritas penetapan tim.
- Hasil harus tepat 5 GARUDA dan 5 RAJAWALI.
- Helper deterministik yang ada di klien hanya boleh dipakai untuk preview/UI; tidak boleh dipercaya sebagai hasil authoritative.
- Kebijakan pengacakan atau penyeimbangan berdasarkan rating belum diputuskan di Master Project. Jangan menambahkan algoritma rating atau mengubah hasil berdasarkan data klien tanpa keputusan produk terpisah.
- Setelah lock, perubahan tim hanya mungkin melalui invalidasi dan proses lock ulang sebelum match dimulai.

## 6. Reconnect dan perubahan roster

- Sebelum start: autentikasi ulang akun yang sama, rebind ke membership yang sama, naikkan roster version, invalidasi lock lama, lalu host perlu lock ulang.
- Akun berbeda tidak boleh mengambil alih participant ID milik pemain lain.
- Setelah STARTED: perilaku reconnect, grace period, pause, pengganti pemain, dan penalti disconnect belum ditentukan. Jangan mengasumsikan perubahan roster diperbolehkan.
- Host transfer belum ditentukan; hanya server boleh mengubah owner/host setelah kebijakan eksplisit ditetapkan.

## 7. Contoh SQL ilustratif (PostgreSQL, belum dieksekusi)

Berikut hanya kerangka untuk diskusi implementasi. Ini bukan migrasi siap produksi dan perlu disesuaikan dengan provider, versi database, strategi account ID, serta kebijakan retensi.

```sql
CREATE TABLE rooms (
  room_id TEXT PRIMARY KEY,
  owner_account_id TEXT NOT NULL,
  visibility TEXT NOT NULL CHECK (visibility IN ('PUBLIC', 'PRIVATE')),
  state TEXT NOT NULL CHECK (state IN ('FORMING', 'LOCKED', 'STARTED', 'CANCELLED')),
  max_players SMALLINT NOT NULL DEFAULT 10 CHECK (max_players = 10),
  roster_version BIGINT NOT NULL DEFAULT 1 CHECK (roster_version > 0),
  locked_roster_version BIGINT NULL,
  match_id TEXT NULL,
  created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
  updated_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE room_participants (
  participant_id TEXT PRIMARY KEY,
  room_id TEXT NOT NULL REFERENCES rooms(room_id),
  account_id TEXT NOT NULL,
  team TEXT NULL CHECK (team IS NULL OR team IN ('GARUDA', 'RAJAWALI')),
  membership_state TEXT NOT NULL CHECK (membership_state IN ('ACTIVE', 'LEFT')),
  connection_state TEXT NOT NULL,
  connection_observed_at TIMESTAMPTZ NULL,
  joined_at TIMESTAMPTZ NOT NULL DEFAULT now(),
  left_at TIMESTAMPTZ NULL,
  updated_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE UNIQUE INDEX uq_room_active_account
  ON room_participants(room_id, account_id)
  WHERE membership_state = 'ACTIVE';

CREATE UNIQUE INDEX uq_room_active_participant
  ON room_participants(room_id, participant_id)
  WHERE membership_state = 'ACTIVE';

CREATE TABLE room_roster_locks (
  room_id TEXT NOT NULL REFERENCES rooms(room_id),
  roster_version BIGINT NOT NULL,
  snapshot_json JSONB NOT NULL,
  snapshot_hash TEXT NOT NULL,
  locked_by_account_id TEXT NOT NULL,
  locked_at TIMESTAMPTZ NOT NULL DEFAULT now(),
  PRIMARY KEY (room_id, roster_version)
);

CREATE TABLE room_commands (
  command_id TEXT PRIMARY KEY,
  room_id TEXT NOT NULL REFERENCES rooms(room_id),
  actor_account_id TEXT NOT NULL,
  command_type TEXT NOT NULL,
  idempotency_key TEXT NOT NULL,
  canonical_payload_hash TEXT NOT NULL,
  result_reference TEXT NULL,
  result_status TEXT NOT NULL,
  created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
  UNIQUE (room_id, actor_account_id, command_type, idempotency_key)
);

CREATE TABLE matches (
  match_id TEXT PRIMARY KEY,
  room_id TEXT NOT NULL UNIQUE REFERENCES rooms(room_id),
  locked_roster_version BIGINT NOT NULL,
  created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
  started_at TIMESTAMPTZ NOT NULL
);
```

Catatan SQL:
- Constraint agregat 10 peserta dan 5/5 harus diperiksa oleh transaksi/layanan server; trigger/constraint tambahan mungkin diperlukan setelah rancangan provider dipilih.
- `rooms.match_id` perlu foreign key yang ditambahkan setelah tabel `matches` tersedia atau dihilangkan bila relasi satu arah sudah cukup.
- Jangan menganggap kolom `connection_state` sebagai bukti real-time; selalu validasi dengan sumber sesi tepercaya.
- `snapshot_json` harus dibuat server dari data terverifikasi, bukan disalin dari request klien.
- Tambahkan indeks query, retensi audit, enkripsi, backup, migrasi, dan kontrol akses sebelum produksi.

## 8. Acceptance test database/transaksi

- Dua join akun sama secara bersamaan: hanya satu membership aktif.
- Join saat lock berjalan: diserialisasi; versi lama tidak dapat terkunci diam-diam.
- Leave/disconnect sebelum start: versi bertambah dan lock lama tidak berlaku.
- Reconnect akun sama: membership dipakai kembali, bukan duplikasi.
- 9 peserta / 11 peserta: lock ditolak.
- Komposisi 4/6 atau team kosong: lock ditolak.
- Dua lock pada versi sama: paling banyak satu hasil lock valid.
- Start dengan versi lama: ditolak.
- Disconnect di antara lock dan start: start ditolak.
- Dua start bersamaan: satu match dibuat.
- Retry key/payload sama: hasil sama; key sama/payload berbeda: konflik.
- Database/transport tidak tersedia: gagal tertutup, tidak ada match.

## 9. Keamanan, biaya, dan status

- Verifikasi token, role host, account mapping, serta membership dilakukan server-side.
- Jangan simpan bearer token, password, atau signing secret di database audit maupun klien.
- Terapkan least privilege, TLS, secret manager, backup/restore test, rate limit, monitoring, dan audit.
- Database gratis bukan jaminan biaya nol: periksa batas compute, storage, egress, koneksi, backup, dan kebijakan overage sebelum memilih provider.
- Jangan mengaktifkan billing atau memasukkan data pembayaran/diamond nyata untuk tahap ini.
- Belum ada database/provider dipilih, SQL dijalankan, server dibuat, endpoint di-deploy, atau tes concurrency dilakukan. File ini hanya spesifikasi di repository.
