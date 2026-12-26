# NusantaraFPS — Kontrak API Roster Room Authoritative 5v5

**Status:** spesifikasi provider-agnostic; belum ada endpoint, server, database, atau otoritas host yang berjalan. Dokumen ini melengkapi `ROOM_ACCOUNT_IDENTITY_INTEGRATION.md` dan tidak mengubah keputusan produk dalam Master Project.

## Tujuan dan batas

Menetapkan kontrak aman untuk membentuk roster 10 pemain, mengunci komposisi 5 GARUDA / 5 RAJAWALI, dan mengizinkan satu keputusan mulai pertandingan. Unity Multiplayer Services 2.6.0 saat ini hanya menjadi fondasi sesi/Relay; keberadaan sesi bukan bukti roster authoritative.

Klien Android tidak boleh menjadi sumber kebenaran untuk identitas akun, daftar anggota room, status koneksi, pembagian tim, status lock, atau hasil start.

## Model otoritas

- Semua operasi terlindungi memerlukan token autentikasi yang diverifikasi server sesuai dokumentasi provider terpilih. Jangan menerima `accountId`, `isHost`, `team`, atau status koneksi dari body sebagai bukti.
- Backend memetakan subject token terverifikasi ke internal account ID dan participant ID sesi.
- Peran pemilik room/host ditetapkan dan disimpan server saat room dibuat. Mengetahui join code atau menjadi klien pembuat request tidak otomatis memberi hak host.
- Server mengambil membership dan status koneksi dari sumber sesi/transport tepercaya, bukan dari daftar yang dikirim klien.
- Penetapan tim dilakukan server, disimpan, dan tidak dapat ditimpa klien. Hasil harus tepat lima GARUDA dan lima RAJAWALI.
- Secret provider, database, dan signing key hanya berada di server.

## Siklus hidup room

Status yang diusulkan:
1. `FORMING`: anggota dapat masuk/keluar; roster belum dikunci.
2. `LOCKED`: snapshot versi tertentu telah dikunci atomik setelah semua pemeriksaan lulus.
3. `STARTED`: server mengeluarkan satu keputusan start untuk versi lock tersebut.
4. `CANCELLED`: room dibatalkan atau gagal memenuhi aturan.

Aturan:
- Maksimum 10 anggota; match 5v5 hanya dapat dikunci pada tepat 10 akun unik.
- Tepat 5 GARUDA dan 5 RAJAWALI; tidak ada status tim kosong.
- Semua 10 participant harus terhubung menurut sumber tepercaya pada saat lock.
- Lock mengikat `roomId`, `rosterVersion`, sepuluh participant, dan pembagian tim.
- Setiap perubahan membership/koneksi sebelum start menaikkan versi roster dan membatalkan lock lama.
- Start hanya menerima versi lock terkini. Permintaan ulang dengan idempotency key dan payload sama mengembalikan hasil yang sama; key sama dengan payload berbeda ditolak.
- Dua permintaan lock/start bersamaan harus diserialisasi di server/database agar hanya satu versi dapat dikunci dan hanya satu match dapat dimulai.
- Jangan memutuskan kebijakan reconnect setelah match dimulai melalui dokumen ini; kebijakan grace period, pengganti pemain, dan pause perlu keputusan produk/anti-cheat terpisah.

## Kontrak endpoint yang diusulkan

Semua endpoint di bawah masih rancangan, bukan URL aktif.

### 1. Baca roster
`GET /v1/rooms/{roomId}/roster`

Server mengembalikan snapshot yang telah disusun server:
- `roomId`
- `roomState`
- `rosterVersion`
- `isLocked`
- `participants[]`: public player tag/display name/avatar yang sudah disetujui, participant ID, team, dan status koneksi terproyeksi.
- Jangan kembalikan token provider, email privat, internal wallet ID, atau secret.

### 2. Minta penguncian roster
`POST /v1/rooms/{roomId}/lock`

Header wajib: bearer token terverifikasi dan `Idempotency-Key`.

Body:
```json
{
  "expectedRosterVersion": 12
}
```

Server:
- Memastikan pemanggil adalah room owner/host yang tercatat server.
- Mengambil membership aktual dari sumber tepercaya.
- Memastikan tepat 10 akun dan participant unik serta seluruhnya connected.
- Menetapkan/memastikan komposisi tepat 5 GARUDA dan 5 RAJAWALI.
- Melakukan compare-and-swap terhadap `expectedRosterVersion` dalam transaksi atomik.
- Menyimpan lock snapshot immutable dan mengembalikan versi terkunci.
- Menolak versi usang dengan konflik; klien harus membaca ulang roster.

### 3. Minta mulai pertandingan
`POST /v1/rooms/{roomId}/start`

Header wajib: bearer token terverifikasi dan `Idempotency-Key`.

Body:
```json
{
  "lockedRosterVersion": 13
}
```

Server:
- Memastikan pemanggil berwenang.
- Memastikan room masih `LOCKED`, versi cocok, semua sepuluh participant masih eligible/connected, dan belum pernah dimulai.
- Mengubah status menjadi `STARTED` dan membuat satu match ID dalam transaksi atomik.
- Mengembalikan keputusan server dan match ID; klien hanya mengikuti keputusan tersebut.
- Menolak start bila ada disconnect/perubahan roster setelah lock.

## Error contract

Gunakan kode stabil, jangan mengandalkan teks pesan:
- `UNAUTHENTICATED`: token tidak ada/tidak valid/kedaluwarsa.
- `FORBIDDEN`: pemanggil bukan room owner/host yang sah.
- `ROOM_NOT_FOUND`: room tidak ditemukan atau tidak dapat diakses.
- `ROSTER_INCOMPLETE`: jumlah participant bukan 10.
- `DUPLICATE_ACCOUNT`: satu akun muncul lebih dari sekali.
- `PLAYER_NOT_CONNECTED`: satu atau lebih participant tidak connected.
- `TEAM_SPLIT_INVALID`: bukan tepat 5/5.
- `ROSTER_VERSION_CONFLICT`: snapshot klien sudah usang.
- `ROOM_STATE_INVALID`: transisi state tidak diizinkan.
- `IDEMPOTENCY_CONFLICT`: key yang sama digunakan dengan payload berbeda.
- `SERVICE_UNAVAILABLE`: sumber membership/authority tidak dapat diverifikasi; gagal tertutup, jangan mulai match.

## Data dan transaksi minimum

Skema fisik mengikuti provider/database yang dipilih. Secara logis, simpan:
- `rooms`: room ID, owner account, state, current roster version, locked version, match ID.
- `room_participants`: room ID, participant ID, internal account ID, team, trusted connection state, joined/left timestamps.
- `room_roster_locks`: room ID, roster version, snapshot hash/data, locked timestamp, authority actor.
- `room_commands`: idempotency key, actor, command type, canonical payload hash, result reference.

Constraint/aturan:
- Unique (room ID, participant ID) untuk participant aktif.
- Unique (room ID, internal account ID) untuk satu akun aktif per room.
- Unique (room ID, roster version) pada lock.
- Unique idempotency key dalam ruang lingkup actor/command yang ditetapkan.
- Perubahan membership, versi roster, lock, dan start harus menggunakan transaksi/serialisasi yang mencegah race condition.
- Audit log tidak menyimpan bearer token/password; simpan actor internal, action, waktu, versi, dan hasil.

## Tes penerimaan sebelum integrasi Unity

- 9 pemain: lock ditolak.
- 11 pemain: admission ditolak.
- 10 pemain tetapi 4/6: lock ditolak.
- Akun duplikat: lock ditolak.
- Satu participant Connecting/Reconnecting/Disconnected: lock ditolak.
- Request dengan versi roster usang: konflik, tidak ada lock.
- Pemanggil bukan host server: forbidden.
- Dua lock bersamaan: paling banyak satu lock valid.
- Disconnect sesudah lock tetapi sebelum start: lock invalid, start ditolak.
- Retry start dengan idempotency key dan payload sama: satu match ID yang sama.
- Key sama dengan payload berbeda: ditolak.
- Sumber membership gagal: sistem gagal tertutup, tidak ada start.

## Dependensi yang belum diputuskan

Sebelum membuat endpoint nyata, proyek masih harus memilih dan menguji:
1. Provider autentikasi permanen dan cara verifikasi token server-side.
2. Model server authoritative yang cocok dengan target Unity 6.3 LTS dan biaya sangat terbatas.
3. Sumber membership/koneksi tepercaya yang dapat dihubungkan ke Unity Multiplayer/transport.
4. Database transaksional, backup, audit, monitoring, dan batas biaya.

Jangan memasukkan secret, membuat akun berbayar, mengaktifkan billing, atau memproses diamond/pembelian nyata untuk menyelesaikan dokumen ini. Jangan membuat implementasi tiruan yang mengaku authoritative.

## Status verifikasi

Dokumen kontrak ini dapat diverifikasi sebagai file di branch GitHub. Belum ada endpoint aktif, database, server deployment, integrasi Unity, compile, atau pengujian perangkat.

## Lampiran: rancangan database dan transaksi

Skema logis dan contoh SQL ilustratif PostgreSQL (belum dieksekusi) berada di `Docs/ROOM_ROSTER_DATABASE_SCHEMA.md`. Dokumen tersebut merinci tabel rooms, participants, roster locks, idempotent commands, matches; constraint membership aktif; transaksi join/leave/reconnect; prosedur lock/start; dan acceptance test concurrency.

Database/provider belum dipilih. Status koneksi harus diverifikasi ulang melalui sumber sesi/transport tepercaya pada lock dan start, bukan dipercaya dari kolom database atau request klien. Kebijakan pembagian tim berbasis rating dan host transfer tetap belum diputuskan. Tidak ada backend atau database yang dibuat/deploy pada tahap ini.
