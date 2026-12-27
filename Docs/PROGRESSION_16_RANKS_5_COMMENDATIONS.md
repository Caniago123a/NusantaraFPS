# NusantaraFPS — 16 Pangkat dan 5 Tingkat Penghargaan

## Keputusan desain

- Jalur progresi terdiri dari **16 tingkat pangkat** (tier 1–16), lalu **5 tingkat penghargaan** (tier 17–21).
- Setiap kenaikan tingkat 1–16 memberikan satu senjata acak dengan masa trial tepat **3 x 24 jam** sejak hadiah diklaim server.
- Setelah tingkat pangkat 16 diselesaikan, pemain membuka lima tingkat penghargaan. Setiap tingkat penghargaan memberikan satu senjata acak **permanen**.
- Senjata acak dipilih dari pool hadiah yang memenuhi syarat. Pemain tidak boleh menerima duplikat sebagai hadiah permanen; backend harus memilih item lain atau memberi kompensasi yang ditentukan kebijakan.
- Hadiah hanya dicatat setelah backend memvalidasi progres dan menyimpan transaksi hadiah secara idempoten. Klien tidak boleh menentukan hasil undian, waktu kedaluwarsa, atau status permanen.
- Ketiga alur campaign harus selesai: **TNI, Polri, dan pemberontak**. Ceritanya saling terhubung dan penyelesaian seluruh jalur menjadi prasyarat klaim progresi. Penyelesaian satu jalur saja tidak cukup.
- Progres campaign, tingkat, dan riwayat hadiah harus tersimpan pada akun server agar tidak hilang saat ganti perangkat.

## Katalog 21 tingkat

| Nomor | Jenis | Nama tampilan | Hadiah |
|---:|---|---|---|
| 1 | Pangkat | Rekrut | Senjata acak, trial 3 hari |
| 2 | Pangkat | Prajurit Muda | Senjata acak, trial 3 hari |
| 3 | Pangkat | Prajurit | Senjata acak, trial 3 hari |
| 4 | Pangkat | Prajurit Kepala | Senjata acak, trial 3 hari |
| 5 | Pangkat | Kopral | Senjata acak, trial 3 hari |
| 6 | Pangkat | Sersan | Senjata acak, trial 3 hari |
| 7 | Pangkat | Sersan Kepala | Senjata acak, trial 3 hari |
| 8 | Pangkat | Sersan Mayor | Senjata acak, trial 3 hari |
| 9 | Pangkat | Letnan | Senjata acak, trial 3 hari |
| 10 | Pangkat | Letnan Satu | Senjata acak, trial 3 hari |
| 11 | Pangkat | Kapten | Senjata acak, trial 3 hari |
| 12 | Pangkat | Mayor | Senjata acak, trial 3 hari |
| 13 | Pangkat | Letnan Kolonel | Senjata acak, trial 3 hari |
| 14 | Pangkat | Kolonel | Senjata acak, trial 3 hari |
| 15 | Pangkat | Perwira Tinggi | Senjata acak, trial 3 hari |
| 16 | Pangkat | Puncak Pangkat | Senjata acak, trial 3 hari |
| 17 | Penghargaan | Penghargaan I | Senjata acak permanen |
| 18 | Penghargaan | Penghargaan II | Senjata acak permanen |
| 19 | Penghargaan | Penghargaan III | Senjata acak permanen |
| 20 | Penghargaan | Penghargaan IV | Senjata acak permanen |
| 21 | Penghargaan | Penghargaan V | Senjata acak permanen |

## Alur campaign yang saling terhubung

Campaign dirancang sebagai tiga perspektif terhadap rangkaian peristiwa fiktif yang sama:

1. **Jalur TNI:** fokus pada koordinasi, pengamanan wilayah simulasi, perlindungan warga, dan penyelesaian objektif.
2. **Jalur Polri:** fokus pada investigasi, perlindungan warga, pengumpulan bukti fiktif, dan penegakan keamanan.
3. **Jalur pemberontak:** menyajikan perspektif naratif kelompok fiktif, konflik internal, konsekuensi keputusan, dan jalan menuju penyelesaian konflik.

Ketiga jalur saling membuka konteks cerita. Misi akhir setiap jalur memberi potongan informasi yang diperlukan untuk memahami dan menuntaskan satu bab penutup bersama. Narasi tidak mengglorifikasi kekerasan, tidak menjadikan warga sipil sasaran, dan tidak menyamakan masyarakat atau identitas daerah dengan kelompok bersenjata. Nama kelompok historis hanya digunakan secara kontekstual dan ditinjau secara editorial; untuk alur kompetitif modern, lawan fiktif lebih aman.

## Aturan progresi dan hadiah

1. Server mencatat status penyelesaian tiap campaign.
2. Pemain baru dapat mengklaim tingkat pertama setelah ketiga campaign selesai.
3. Tingkat dibuka berurutan; tidak boleh melompati tingkat.
4. Tier 1–16 menghasilkan entitlement trial yang kedaluwarsa 72 jam setelah waktu klaim server.
5. Setelah tier 16 tercapai, tier penghargaan 17–21 terbuka satu per satu melalui syarat pencapaian tambahan yang ditetapkan server (misalnya tantangan campaign lanjutan/objektif), bukan pembelian.
6. Tier 17–21 memberikan entitlement permanen yang tidak kedaluwarsa.
7. Hadiah harus punya ID transaksi unik, tier sumber, weapon ID, waktu klaim, waktu kedaluwarsa bila trial, dan status grant.
8. Jika permintaan klaim diulang karena koneksi terputus, server mengembalikan hasil transaksi yang sama dan tidak mengundi senjata kedua kali.

## Catatan penting sebelum implementasi penuh

- Nama di katalog adalah **nama progresi game**, bukan klaim bahwa satu pangkat gabungan ini merupakan urutan resmi TNI dan Polri. Kedua institusi memiliki struktur kepangkatan masing-masing. Label perlu ditinjau agar tidak menimbulkan kesan kesetaraan pangkat resmi.
- Daftar senjata dan pool acak belum ditetapkan dalam dokumen ini. Senjata harus mengikuti lisensi/aset yang sah dan kebijakan rating usia.
- File C# yang menyertai dokumen ini hanya menyediakan katalog tier dan snapshot prasyarat campaign. Belum ada UI, sistem XP, penyimpanan backend, randomizer server, timer trial, inventory grant, atau integrasi campaign.
- Belum dikompilasi atau diuji di Unity. Tidak ada APK atau fitur live yang diklaim selesai.


## Addendum — Progression UI and career history Gate 4.2

Nama dan urutan 21 tier pada dokumen ini tetap menjadi katalog canonical. Gate 4.2 hanya menetapkan cara menampilkan rank/progression dan membaca riwayat karier; tidak menambah numeric player level, MMR ladder, XP threshold, syarat commendation atau reset season. UI wajib menggunakan data authoritative server dan tidak menebak progress ketika threshold belum disetujui. Lihat `Docs/PLAYER_LEVEL_XP_PROGRESSION_RANK_DISPLAY_CAREER_HISTORY_GATE_4_2.md`. Belum ada UI/backend/runtime.
