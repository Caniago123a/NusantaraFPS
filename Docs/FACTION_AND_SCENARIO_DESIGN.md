# NusantaraFPS — Sistem Faksi dan Rancangan Skenario

## Tujuan dan batas representasi

Game memakai dua kubu gameplay:
1. **Tim Aparat** — pilihan faksi TNI atau POLRI.
2. **Tim Kelompok Lawan** — pilihan skenario PKI (konteks historis), GAM (konteks historis), KKB (label skenario), atau kelompok pemberontak fiktif.

Nama organisasi/istilah historis dipakai sebagai konteks naratif, bukan dukungan, glorifikasi, atau pernyataan bahwa kelompok-kelompok tersebut identik. Setiap skenario harus diberi latar waktu dan konteks yang jelas. Untuk mode kompetitif modern, utamakan kelompok lawan fiktif agar tidak mengaburkan sejarah atau kondisi saat ini.

Tidak semua faksi lawan harus muncul di semua peta. Satu pertandingan memilih satu skenario dan satu faksi lawan yang sesuai dengan latar skenario. Pemain tidak memilih campuran organisasi yang berbeda dalam satu regu.

## Aturan pemilihan faksi

| Kubu | Pilihan | Catatan desain |
|---|---|---|
| Aparat | TNI | Karakter dan perlengkapan hanya memakai aset berizin dan representasi yang pantas. |
| Aparat | POLRI | Peran dan identitas dibedakan dari TNI melalui seragam/insignia yang telah diverifikasi. |
| Kelompok lawan | PKI historis | Hanya skenario sejarah dengan penanda periode, sumber riset, dan narasi netral; jangan menyamakan dengan kelompok lain. |
| Kelompok lawan | GAM historis | Konteks konflik Aceh sesuai periode sejarah; hindari klaim yang menggeneralisasi masyarakat Aceh. |
| Kelompok lawan | KKB | Gunakan sebagai label konteks skenario yang ditinjau secara editorial; jangan mengaitkan masyarakat Papua secara umum dengan kekerasan. |
| Kelompok lawan | Pemberontak fiktif | Pilihan default untuk pertandingan modern/turnamen dan matchmaking global. |

## Rancangan mode dan objektif

- **Team Deathmatch:** dua kubu, skor eliminasi, batas waktu, respawn.
- **Pengamanan Area:** Tim Aparat mengamankan zona simulasi; Tim Kelompok Lawan berusaha merebut atau mempertahankan objektif sesuai skenario.
- **Evakuasi Warga:** kedua tim memiliki tujuan berbasis objektif; warga sipil adalah NPC yang harus dilindungi dan tidak pernah menjadi sasaran.
- **Penguasaan Titik:** tiga titik objektif netral, rotasi dan skor berbasis waktu.
- **Latihan Bot:** lawan AI fiktif tanpa klaim sejarah.

Tidak ada misi yang meminta pemain menyerang tempat ibadah, sekolah, rumah sakit, pemakaman, monumen, atau warga sipil. Kekerasan terhadap warga sipil bukan objektif permainan.

## Rancangan skenario untuk 13 map utama

| Map | Skenario | Objektif permainan |
|---|---|---|
| Kota Bersejarah Banda Aceh | Patroli Kota Lama | Amankan tiga titik logistik fiktif; semua tempat ibadah berada di luar arena. |
| Kota Lama Medan | Pengamanan Pasar | Kendalikan area pasar fiktif dan buka jalur evakuasi NPC. |
| Benteng Bukittinggi | Pos Perbukitan | Kuasai pos komunikasi rekaan di tiga jalur bukit. |
| Benteng Kuto Besak | Koridor Sungai | Amankan dua dermaga fiktif dan titik suplai netral. |
| Kota Tua Jakarta | Distrik Arsip | Rebut kembali arsip simulasi dan lindungi zona warga. |
| Bandung Bersejarah | Jalur Perkotaan | Kuasai persimpangan dan aktifkan pemancar latihan. |
| Kota Keraton Yogyakarta | Pasar dan Permukiman | Amankan jalur publik; kawasan sakral tidak dapat dimasuki sebagai arena. |
| Kota Lama Semarang | Gudang Pelabuhan | Kendalikan gudang dan terminal kargo fiktif. |
| Jembatan Merah Surabaya | Koridor Jembatan | Pertahankan dua sisi jembatan dan titik suplai. |
| Desa Tradisional Bali | Evakuasi Desa | Kawal NPC menuju zona aman; pura dan area sakral berada di luar arena. |
| Fort Rotterdam Makassar | Zona Benteng Fiktif | Amankan halaman latihan dan pos radio rekaan; situs bersejarah asli diperlakukan hormat. |
| Kesultanan Ternate | Jalur Rempah | Kuasai pos logistik fiktif di lereng dan pesisir. |
| Pesisir Nusantara Timur | Perlindungan Pesisir | Amankan dermaga dan jalur evakuasi; hindari stereotip terhadap masyarakat Papua. |

## Rancangan 5 map turnamen

Semua arena ini fiksi dan hanya mengambil inspirasi lanskap regional. Tidak merekonstruksi lokasi pusat tragedi, memorial, kuburan, atau penderitaan korban.

| Map | Tema | Format turnamen |
|---|---|---|
| Samudra — Pesisir Aceh | Pesisir, gudang, jalur pantai | Penguasaan 3 titik |
| Merapi — Dataran Tinggi Yogyakarta | Lereng, kebun, jalan desa fiktif | Team Deathmatch |
| Teluk — Sulawesi Tengah | Distrik pesisir rekaan | Pengamanan Area |
| Pesisir Selatan — Jawa Barat | Kampung pesisir dan bukit fiktif | Penguasaan 3 titik |
| Lereng Semeru — Jawa Timur | Hutan dan jalur pegunungan rekaan | Team Deathmatch |

## Penerapan teknis

- `GameTeam` mendefinisikan dua kubu: `Aparat` dan `KelompokLawan`.
- Alias `Blue` dan `Red` dipertahankan agar skrip prototipe lama yang masih memakai nama tersebut tidak langsung rusak.
- `FactionType` menyimpan pilihan faksi skenario secara terpisah dari kubu gameplay.
- `TeamIdentity.SetFaction` menyelaraskan faksi dengan kubu yang benar.
- Skor TDM tetap memakai properti lama `BlueScore` dan `RedScore` untuk kompatibilitas; UI dapat mengganti label tampilannya menjadi Tim Aparat dan Tim Kelompok Lawan.

## Status

Ini adalah rancangan konten dan perubahan fondasi kode. Belum membuktikan bahwa seluruh proyek berhasil dikompilasi atau dimainkan. Scene, prefab, model 3D, animasi, navigasi bot, spawn point, balancing, serta pengujian Android masih harus dikerjakan di Unity 6.3 LTS.
