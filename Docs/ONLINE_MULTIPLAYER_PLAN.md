# NusantaraFPS — Rancangan Online Multiplayer 5v5

## Sasaran produk

NusantaraFPS ditargetkan mendukung pertandingan FPS Android 5 lawan 5 (maksimal 10 pemain per pertandingan), dengan dua jalur masuk:

1. **Quick Match** — pemain masuk antrean publik; sistem mengumpulkan 10 pemain, membagi dua tim secara seimbang, memilih region dengan kualitas koneksi yang layak, lalu menghubungkan mereka ke sesi pertandingan.
2. **Create Room / Join Room** — pemain membuat room publik atau privat. Room privat dapat dilindungi password; teman bergabung menggunakan kode room dan password jika diaktifkan.

## Spesifikasi room

| Properti | Ketentuan |
|---|---|
| Kapasitas | Maksimal 10 pemain |
| Tim | 5 pemain Aparat vs 5 pemain Kelompok Lawan |
| Visibilitas | Public atau Private |
| Kode | Kode join dibuat oleh layanan Multiplayer Sessions |
| Password | Opsional; 8–64 karakter |
| Map | Dipilih host sebelum pertandingan (belum diimplementasikan) |
| Mode awal | Team Deathmatch (belum diimplementasikan secara online) |

Password diproses oleh layanan Unity, tidak ditulis ke log, tidak disimpan sebagai teks biasa oleh komponen room ini, dan tidak ditampilkan kepada anggota room. Kode room bukan pengganti password.

## Implementasi kode yang tersedia

File `Assets/Scripts/Multiplayer/NusantaraRoomService.cs` menyediakan fondasi C# untuk:
- Inisialisasi Unity Gaming Services dan anonymous sign-in.
- Membuat session berkapasitas 10 pemain dengan koneksi Relay.
- Mengatur room Public/Private dan password opsional 8–64 karakter.
- Membagikan join code yang dibuat oleh Unity.
- Bergabung memakai kode room dan password.
- Keluar dari room dan mengirim status melalui C# events.

Komponen ini adalah service layer. UI tombol/form belum dibuat dan komponen belum diuji di Unity Editor. Kapasitas 10 pemain tidak otomatis membagi pemain menjadi dua tim 5v5; team balancing perlu ditambahkan di tahap gameplay/server.

## Alur Quick Match (belum diimplementasikan)

1. Pemain memilih Quick Match.
2. Matchmaker mengumpulkan pemain sesuai mode, platform, dan region/kualitas koneksi.
3. Setelah 10 pemain terkumpul, sistem membagi pemain menjadi dua tim berisi lima.
4. Sistem mengalokasikan server pertandingan yang sesuai.
5. Klien bergabung ke sesi dan menerima status pertandingan.

## Arsitektur teknis yang direkomendasikan

- **Unity Multiplayer Services SDK** (`com.unity.services.multiplayer`) untuk sesi, Lobby, Relay, dan Matchmaker.
- **Netcode for GameObjects + Unity Transport** sebagai kandidat lapisan sinkronisasi GameObject; paket dan versinya perlu dipilih serta diuji bersama Unity 6.3 LTS.
- **Dedicated authoritative server untuk mode kompetitif publik**. Jangan mempercayai klien/host pemain sebagai sumber kebenaran untuk damage, skor, posisi, anti-cheat, atau hasil pertandingan.
- **Relay** membantu konektivitas klien, tetapi bukan dedicated authoritative game server dan bukan pengganti sinkronisasi gameplay melalui Netcode.

## Tahapan implementasi

1. **Fondasi paket dan konfigurasi** — selesai sebagai perubahan manifest awal; belum diverifikasi di Unity.
2. **Sesi/Lobby** — fondasi service code untuk create public/private room, kode join, password, dan leave telah ditambahkan; UI, daftar pemain real-time, host lock/start, serta pengujian masih diperlukan.
3. **Networking gameplay** — integrasi Netcode, spawn networked player, movement, weapon, health, respawn, scoreboard.
4. **Quick Match** — antrean 10 pemain, team balancing, QoS/region selection, alokasi dedicated server.
5. **Hardening** — server authority, reconnect, anti-cheat, load test, privacy/security review.
6. **Android QA** — uji perangkat nyata, jaringan seluler/Wi-Fi, latensi, reconnect, baterai, dan performa.

## Catatan keamanan

- Validasi semua aksi penting di server: tembakan/hit, damage, eliminasi, skor, timer, tim, dan hasil pertandingan.
- Terapkan rate limit, reconnect policy, timeout, dan penanganan disconnect.
- Jangan pernah menanam service-account secret atau server secret di aplikasi Android.
- Minimalkan data pribadi pemain; gunakan identitas game yang sesuai dan kebijakan privasi yang jelas.

## Status saat ini

- Fondasi `NusantaraRoomService` telah ditambahkan di branch pengembangan.
- **Belum ada implementasi koneksi online yang telah diuji.** Keberhasilan compile, package resolution, autentikasi, pembuatan room, join dengan password, dan Relay harus diuji pada Unity Editor 6.3.
- Lobby/session belum menyinkronkan gameplay FPS. Netcode, prefab pemain networked, authoritative server, UI room, Quick Match, dan build Android online belum dibuat atau diuji.
- Tidak ada APK atau build Android online yang dibuat.