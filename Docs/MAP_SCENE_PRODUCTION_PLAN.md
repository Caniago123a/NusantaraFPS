# NusantaraFPS — Rencana Produksi Scene 18 Map

## 1. Sumber data map

Daftar map dan ID teknis berada di `Assets/Scripts/Maps/MapCatalog.cs`. Katalog berisi 18 entri: 13 map utama dan 5 map turnamen. Nama tampilan katalog harus tetap konsisten dengan `Docs/MAP_LOCATION_CATALOG.md`.

`MapSelectionManager` membentuk nama scene dengan pola `Map_` + ID map. Karena itu, setiap scene produksi harus menggunakan nama file tepat seperti tabel berikut agar pemanggilan map dapat menemukannya.

## 2. Daftar nama scene yang direncanakan

| No. | Kategori | ID katalog | Nama scene yang diharapkan |
|---:|---|---|---|
| 1 | Utama | aceh-kota-bersejarah | Map_aceh-kota-bersejarah |
| 2 | Utama | medan-kota-lama | Map_medan-kota-lama |
| 3 | Utama | bukittinggi | Map_bukittinggi |
| 4 | Utama | kuto-besak | Map_kuto-besak |
| 5 | Utama | kota-tua-jakarta | Map_kota-tua-jakarta |
| 6 | Utama | bandung-bersejarah | Map_bandung-bersejarah |
| 7 | Utama | kota-keraton | Map_kota-keraton |
| 8 | Utama | kota-lama-semarang | Map_kota-lama-semarang |
| 9 | Utama | jembatan-merah | Map_jembatan-merah |
| 10 | Utama | desa-tradisional-bali | Map_desa-tradisional-bali |
| 11 | Utama | fort-rotterdam | Map_fort-rotterdam |
| 12 | Utama | kesultanan-ternate | Map_kesultanan-ternate |
| 13 | Utama | pesisir-nusantara-timur | Map_pesisir-nusantara-timur |
| 14 | Turnamen | turnamen-samudra | Map_turnamen-samudra |
| 15 | Turnamen | turnamen-merapi | Map_turnamen-merapi |
| 16 | Turnamen | turnamen-teluk | Map_turnamen-teluk |
| 17 | Turnamen | turnamen-pesisir-selatan | Map_turnamen-pesisir-selatan |
| 18 | Turnamen | turnamen-lereng-semeru | Map_turnamen-lereng-semeru |

Catatan: nama scene di atas adalah target penamaan, bukan bukti file scene sudah dibuat.

## 3. Struktur minimum setiap scene

Setiap scene map yang siap diuji harus memiliki:
- Root lingkungan map dan geometri arena.
- Batas arena yang jelas dan collider yang sesuai.
- Titik spawn GARUDA dan RAJAWALI; masing-masing mendukung lima pemain.
- Titik objektif sesuai mode pertandingan.
- Jalur navigasi dan area aman untuk NPC sipil bila skenario menggunakannya.
- Pencahayaan, audio lingkungan, serta titik kamera pengenalan map.
- Referensi pengaturan kualitas dan optimasi Android.
- Pemeriksaan bahwa tempat ibadah, sekolah, rumah sakit, pemakaman, monumen, memorial, dan warga sipil tidak dijadikan sasaran pertempuran.

## 4. Paket aset per map

Gunakan aset modular yang dapat dipakai ulang agar ukuran proyek dan beban produksi terkendali:
- Paket bangunan modular sesuai wilayah, tanpa mengklaim replika akurat bangunan bersejarah.
- Jalan, gang, trotoar, pagar, vegetasi, batu, dan elemen lanskap.
- Material/tekstur sederhana dengan variasi warna seperlunya.
- Props objektif fiktif seperti radio latihan, peti logistik, penanda zona, dan penghalang.
- Audio ambience regional yang berlisensi atau dibuat sendiri.
- LOD untuk objek jauh, collider sederhana, occlusion/culling yang sesuai, dan light baking bila pipeline mendukung.

Jangan mengunduh atau memakai aset berhak cipta tanpa lisensi. Prioritaskan aset buatan sendiri, aset gratis dengan lisensi yang diperiksa, dan reuse modular.

## 5. Target optimasi Android

- Mulai dengan satu arena kecil untuk validasi performa sebelum memperluas 18 map.
- Gunakan geometri modular dan batasi detail yang tidak terlihat pemain.
- Gunakan tekstur dan material yang hemat memori; hindari terlalu banyak material unik.
- Batasi lampu realtime, transparansi, partikel, dan bayangan bergerak.
- Gunakan LOD/culling jika sesuai; ukur dampaknya pada perangkat Android nyata.
- Sediakan pengaturan kualitas rendah, sedang, dan tinggi hanya setelah profil performa tersedia.
- Ukur FPS, waktu muat, penggunaan memori, suhu, dan stabilitas; jangan menyatakan target tercapai sebelum pengujian perangkat.

## 6. Urutan produksi yang disarankan

1. Audit dan jalankan menu `NusantaraFPS/Build First Prototype Scene` di Unity Editor untuk membuat scene prototipe awal.
2. Pastikan prototipe terbuka, komponen terpasang, kontrol sentuh dan alur match dapat diuji.
3. Pilih satu map utama sebagai vertical slice; buat layout blockout, spawn 5v5, objektif, dan batas arena.
4. Uji navigasi, keterbacaan arena, gameplay, dan performa Android.
5. Jadikan paket modular yang lolos uji sebagai dasar map utama lain.
6. Produksi 12 map utama berikutnya dengan variasi layout dan objektif.
7. Produksi 5 map turnamen setelah standar performa dan kualitas map utama stabil.
8. Masukkan seluruh scene ke Build Settings dan uji pemanggilan melalui `MapSelectionManager`.

## 7. Status repository saat dokumen ini dibuat

- `MapCatalog.cs`: sudah berisi 18 entri katalog.
- `MapSelectionManager.cs`: sudah mencari scene dengan pola `Map_` + ID.
- `Assets/Editor/NusantaraPrototypeSceneBuilder.cs`: menyediakan perintah Editor untuk membuat satu scene prototipe `Prototype_DesaNusantara.unity`; bukan generator 18 map.
- Folder `Assets/Scenes` belum ditemukan di branch pada pemeriksaan repository ini.
- Belum ada bukti bahwa 18 scene bernama sesuai tabel sudah dibuat atau dimasukkan ke Build Settings.
- Belum ada klaim compile Unity, pengujian gameplay, profiling Android, atau APK.

Dokumen ini adalah panduan produksi dan pemeriksaan, bukan implementasi scene 3D.
