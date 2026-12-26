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
| Kode | Kode join dibuat oleh layanan Lobby |
| Password | Opsional; 8–64 karakter sesuai batas layanan |
| Map | Dipilih host sebelum pertandingan |
| Mode awal | Team Deathmatch |
| Mulai pertandingan | Host memulai setelah syarat pemain terpenuhi |
| Tim | Penyeimbangan otomatis; host dapat mengacak ulang sebelum pertandingan |

Password harus diproses melalui API layanan, tidak ditulis ke log, tidak disimpan sebagai teks biasa di perangkat, dan tidak ditampilkan kepada anggota room. Kode room bukan pengganti password.

## Alur Quick Match

1. Inisialisasi Unity Gaming Services dan autentikasi pemain.
2. Pemain memilih Quick Match.
3. Matchmaker mengumpulkan pemain sesuai mode, platform, dan region/kualitas koneksi.
4. Setelah 10 pemain terkumpul, sistem membagi pemain menjadi dua tim berisi lima.
5. Sistem mengalokasikan server pertandingan yang sesuai.
6. Klien bergabung ke sesi dan menerima status pertandingan.
7. Jika antrean belum penuh atau gagal, tampilkan status yang jelas dan izinkan batal/coba lagi.

## Alur Create Room dan Join Room

### Create Room
1. Pemain memilih Public atau Private.
2. Pemain mengatur nama room, map, dan password opsional.
3. Validasi password: kosong jika tidak digunakan; jika digunakan, panjang 8–64 karakter.
4. Buat Lobby dengan kapasitas 10, visibilitas yang dipilih, dan metadata mode/map.
5. Tampilkan kode room kepada host.
6. Host mengundang teman dengan kode; password dibagikan secara terpisah.
7. Host memulai sesi setelah siap.

### Join Room
1. Pemain memasukkan kode room.
2. Jika room meminta password, pemain memasukkan password.
3. Layanan memvalidasi password; klien tidak boleh melakukan validasi lokal sebagai sumber kebenaran.
4. Jika room penuh, terkunci, atau password salah, tampilkan pesan yang aman dan mudah dipahami.
5. Setelah bergabung, tampilkan daftar pemain dan status kesiapan.

## Arsitektur teknis yang direkomendasikan

- **Unity Multiplayer Services SDK** (com.unity.services.multiplayer) untuk sesi, Lobby, Relay, dan Matchmaker.
- **Netcode for GameObjects + Unity Transport** sebagai kandidat lapisan sinkronisasi GameObject; paket dan versinya perlu dipilih serta diuji bersama versi editor Unity 6.3 LTS.
- **Dedicated authoritative server untuk mode kompetitif publik**. Jangan mempercayai klien/host pemain sebagai sumber kebenaran untuk damage, skor, posisi, anti-cheat, atau hasil pertandingan.
- **Relay** dapat membantu konektivitas dan menyembunyikan alamat IP antar-klien, tetapi Relay sendiri bukan dedicated authoritative game server.
- Hosting server, deployment region, biaya, observability, dan kebijakan anti-cheat harus diputuskan sebelum Quick Match publik diaktifkan.

## Catatan keamanan dan operasional

- Validasi semua aksi penting di server: tembakan/hit, damage, eliminasi, skor, timer, tim, dan hasil pertandingan.
- Terapkan rate limit, reconnect policy, timeout, dan penanganan disconnect.
- Jangan pernah menanam service-account secret atau server secret di aplikasi Android.
- Minimalkan data pribadi pemain; gunakan identitas game yang sesuai dan kebijakan privasi yang jelas.
- Siapkan pelaporan pemain, moderasi nama/chat, dan perlindungan terhadap griefing.
- Jangan menjanjikan matchmaking global berlatensi rendah sebelum pengujian region dan kapasitas server.

## Tahapan implementasi

1. **Fondasi paket dan konfigurasi** — menambahkan Multiplayer Services SDK ke manifest.
2. **Sesi/Lobby** — autentikasi, create public/private room, kode join, password, daftar pemain, leave/lock.
3. **Networking gameplay** — integrasi Netcode, spawn networked player, movement, weapon, health, respawn, scoreboard.
4. **Quick Match** — antrean 10 pemain, team balancing, QoS/region selection, alokasi dedicated server.
5. **Hardening** — server authority, reconnect, anti-cheat, load test, privacy/security review.
6. **Android QA** — uji perangkat nyata, jaringan seluler/Wi-Fi, latensi, reconnect, baterai, dan performa.

## Status saat ini

- Rancangan kebutuhan 5v5, Quick Match, Create Room, Join Room, room privat, kode, dan password telah ditetapkan.
- Multiplayer Services SDK 2.6.0 ditambahkan ke manifest sebagai dependensi awal untuk Unity Editor 6000.3 / Unity 6.3.
- **Belum ada implementasi koneksi online yang berfungsi.** Lobby, autentikasi, password, Matchmaker, Relay, Netcode, dedicated server, UI online, dan backend belum dikonfigurasi atau diuji.
- Penambahan package manifest belum diverifikasi oleh Unity Package Manager atau Unity Editor. Kompatibilitas dan dependency resolution harus diuji sebelum dianggap siap.
- Tidak ada APK atau build Android online yang dibuat.