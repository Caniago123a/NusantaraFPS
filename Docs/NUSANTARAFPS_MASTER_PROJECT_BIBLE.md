# NUSANTARAFPS — MASTER PROJECT BIBLE

> Dokumen induk proyek. Perbarui dokumen ini setiap kali keputusan penting berubah atau pekerjaan baru benar-benar diverifikasi.
> Repository: `Caniago123a/NusantaraFPS`
> Branch kerja: `feature/faksi-skenario-nusantara`
> Engine target: Unity 6.3 LTS
> Platform target: Android

## 1. Tujuan dokumen dan aturan pencatatan

Dokumen ini menyatukan keputusan produk, rancangan sistem, status implementasi, batasan, dan urutan pekerjaan NusantaraFPS agar proyek dapat dilanjutkan tanpa mengulang pembahasan.

Gunakan tiga status berikut:
- **ADA DI REPOSITORY**: file/kode/dokumen ditemukan di branch; ini tidak otomatis berarti fitur berjalan.
- **RANCANGAN / KONTRAK**: spesifikasi atau model data tersedia, tetapi belum terhubung ke sistem produksi.
- **BELUM DIVERIFIKASI / BELUM ADA**: belum ada bukti implementasi, build, pengujian, deployment, atau integrasi yang berfungsi.

Jangan menyebut fitur sudah berfungsi hanya karena ada file C# atau dokumen. Unity harus dibuka, dikompilasi, diuji, dan bila relevan diuji di perangkat sebelum status runtime dapat dinaikkan. Jangan menganggap branch kerja sudah digabung ke `main`.

## 2. Prinsip produk

- NusantaraFPS adalah game FPS Android berlatar inspirasi sejarah dan wilayah Indonesia.
- Pertandingan kompetitif utama menggunakan dua tim fiktif/identitas publik: **GARUDA (Biru)** dan **RAJAWALI (Merah)**.
- Format pertandingan utama yang direncanakan: **5 lawan 5**.
- Sediakan Quick Match dan Private Room sebagai sasaran fitur multiplayer; status produksi keduanya belum terverifikasi.
- Hormati korban dan masyarakat. Jangan menjadikan warga sipil, tempat ibadah, sekolah, rumah sakit, makam, monumen/peringatan korban, atau lokasi pemakaman massal sebagai sasaran permainan.
- Untuk mode kompetitif global, gunakan lawan fiktif bila penggambaran kelompok nyata berisiko menimbulkan glorifikasi, kebencian, atau salah representasi.
- Jangan menambahkan detail taktis dunia nyata atau mengubah sejarah menjadi panduan kekerasan.

## 3. Tim dan mode permainan

### Identitas pertandingan
- Garuda = Biru.
- Rajawali = Merah.
- Kapasitas roster terkunci: 10 pemain, tepat 5 Garuda dan 5 Rajawali.
- Nama lama seperti “Tim Aparat” dan “Tim Kelompok Lawan” bukan label publik pertandingan; gunakan Garuda/Rajawali.

### Skenario cerita
Rancangan kampanye memiliki tiga perspektif/alur yang wajib diselesaikan:
1. Perspektif TNI.
2. Perspektif Polri.
3. Perspektif Pemberontak.

Ketiga alur merupakan perspektif naratif dalam satu konteks cerita fiktif/terolah. Penyelesaian seluruh tiga jalur menjadi prasyarat sistem progresi sesuai keputusan proyek. Jangan menyamakan tiga perspektif kampanye ini dengan dua tim publik pertandingan Garuda/Rajawali.

### Status teknis multiplayer
- Ada layanan room berbasis Unity Gaming Services Multiplayer 2.6.0 untuk autentikasi anonim dan operasi dasar create/join/leave room serta kode/jumlah pemain.
- Ada model roster snapshot dan helper pembagian tim lokal.
- Model roster memvalidasi maksimum 10 pemain dan komposisi 5/5 saat roster dikunci.
- Belum ada bukti authoritative server, Netcode gameplay sync, combat replication, matchmaking Quick Match produksi, sinkronisasi roster server, atau reconnect produksi. Room UI masih memerlukan wiring Inspector.
- Jangan menjanjikan 5v5 online sudah dapat dimainkan sebelum integrasi dan pengujian nyata.

## 4. Katalog map

### Map utama — 13 entri
| ID | Nama tampilan | Wilayah |
|---|---|---|
| `aceh-kota-bersejarah` | Kota Bersejarah Banda Aceh | Aceh |
| `medan-kota-lama` | Kota Lama Medan | Sumatera Utara |
| `bukittinggi` | Benteng Bukittinggi | Sumatera Barat |
| `kuto-besak` | Benteng Kuto Besak | Sumatera Selatan |
| `kota-tua-jakarta` | Kota Tua Jakarta | DKI Jakarta |
| `bandung-bersejarah` | Bandung Bersejarah | Jawa Barat |
| `kota-keraton` | Kota Keraton Yogyakarta | DI Yogyakarta |
| `kota-lama-semarang` | Kota Lama Semarang | Jawa Tengah |
| `jembatan-merah` | Jembatan Merah | Jawa Timur |
| `desa-tradisional-bali` | Desa Tradisional Bali | Bali |
| `fort-rotterdam` | Fort Rotterdam | Sulawesi Selatan |
| `kesultanan-ternate` | Kesultanan Ternate | Maluku Utara |
| `pesisir-nusantara-timur` | Pesisir Nusantara Timur Papua | Papua |

### Map turnamen — 5 entri
| ID | Nama tampilan | Inspirasi wilayah |
|---|---|---|
| `turnamen-samudra` | Samudra | Pesisir Aceh |
| `turnamen-merapi` | Merapi | Dataran tinggi Yogyakarta |
| `turnamen-teluk` | Teluk | Sulawesi Tengah |
| `turnamen-pesisir-selatan` | Pesisir Selatan | Jawa Barat |
| `turnamen-lereng-semeru` | Lereng Semeru | Jawa Timur |

**Penting:** daftar di atas adalah katalog desain, bukan bukti bahwa 18 scene Unity telah dibuat. Nama scene yang diharapkan mengikuti pola `Map_<ID>`. Inspirasi map turnamen tidak boleh merekonstruksi lokasi tragedi, monumen korban, tempat ibadah, makam, atau penderitaan korban. Hubungan historis spesifik untuk tiap map turnamen masih perlu riset dan tinjauan editorial. Untuk Aceh, arena bukan masjid atau tempat ibadah.

### Status map
- `Assets/Scripts/Maps/MapCatalog.cs` memiliki 18 entri katalog.
- `MapSelectionManager.cs` mengharapkan scene bernama `Map_` + ID dan memeriksa apakah scene dapat dimuat.
- `NusantaraPrototypeSceneBuilder.cs` menyediakan menu Editor untuk membangun satu scene prototipe, bukan seluruh 18 map.
- Belum ada bukti 18 scene tersedia atau tercantum seluruhnya di Build Settings.
- `Assets/Editor/NusantaraMapSceneValidator.cs` menyediakan menu `NusantaraFPS/Validate Map Scenes`. Jika asset ScriptableObject `MapCatalog` belum dibuat, validator memakai katalog default dari `MapCatalog.cs`; validator hanya membaca dan melaporkan scene yang hilang/tidak aktif, tidak membuat scene.
- Validator menargetkan 18 entri katalog dan memeriksa keberadaan `Assets/Scenes/Map_<ID>.unity` serta status aktif di Build Settings. Perubahan kode validator sudah diverifikasi di branch, tetapi belum dikompilasi atau dijalankan di Unity.
- Rencana produksi dan checklist map ada di `Docs/MAP_LOCATION_CATALOG.md` dan `Docs/MAP_SCENE_PRODUCTION_PLAN.md`.
- `PrototypeVillageBuilder.cs` diperbaiki agar proses Build menghapus geometri anak yang dibuat builder sebelum membangun ulang dan memakai `System.Random` lokal dengan seed; ini mencegah geometri menumpuk saat build berulang dan tidak mengubah urutan random global Unity. Perubahan sumber diverifikasi di branch, tetapi belum dikompilasi/dijalankan di Unity.
- Tinjauan kode scene prototipe ada di `Docs/PROTOTYPE_SCENE_REVIEW_AND_NEXT_STEPS.md`. Builder membuat satu greybox prototipe; belum ada bukti scene asset telah dibuat. HUD sudah diperbarui agar menampilkan GARUDA/RAJAWALI dan hasil SERI/MENANG dalam bahasa Indonesia. HUD kini juga membuat tombol JUMP/LOMPAT yang memanggil `PlayerMobileController.RequestJump()`; ini baru diverifikasi pada sumber di branch, belum diuji di Unity atau perangkat Android. `TeamDeathmatchManager` menyediakan alias skor Garuda/Rajawali dan menghitung skor berdasarkan identitas resmi. `EnemyChase.cs` kini hanya mencari pemain hidup dari tim lawan; bot tanpa `TeamIdentity`, target tanpa identitas tim, dan rekan satu tim tidak dipilih sebagai target. Perubahan sumber sudah diverifikasi di branch, tetapi belum diuji di Unity.
- `PlayerHealth.TakeDamage(amount, attacker)` kini menolak damage jika identitas tim penyerang dan korban sama, sehingga friendly fire diblokir pada jalur damage ini.
- Rincian integrasi roster 5v5, penerapan `TeamIdentity`, spawn khusus tim, respawn, dan tes penerimaan dicatat di `Docs/TEAM_COMBAT_AND_SPAWN_INTEGRATION.md`. Assignment/roster helper dan perlindungan friendly fire tersedia, tetapi belum terhubung ke server atau alur spawn online.
- `NusantaraTeamRosterApplier.cs` ditambahkan untuk memvalidasi sepuluh assignment, sepuluh objek pemain yang berbeda, dan komposisi 5 Garuda/5 Rajawali sebelum menerapkan `TeamIdentity`. Ini helper lokal; penerapannya tetap harus dipanggil oleh alur tepercaya dari host/server, belum ada sinkronisasi jaringan.
- `NusantaraRoomStartReadiness.TryValidate` ditambahkan sebagai gerbang validasi lokal sebelum pertandingan: roster harus terkunci, tepat 10 pemain, komposisi 5/5, semua pemain memiliki assignment, dan seluruh status koneksi `Connected`. Helper ini tidak memulai match, tidak mengautentikasi koneksi, dan bukan pengganti validasi authoritative host/server.
- `NusantaraRoomService.TryValidateCurrentRoomStart` menggabungkan pemeriksaan kesiapan roster dengan jumlah pemain dan kapasitas sesi Unity aktif. Ini hanya preflight lokal; belum membuktikan pemanggil adalah host, belum mengunci roster di server, dan tidak memulai gameplay.
- Fondasi spawn lokal ditambahkan: `TeamSpawnPoint.cs`, pemilihan acak titik spawn sesuai `TeamIdentity` pada `PlayerHealth`, dan builder scene prototipe membuat lima marker Garuda serta lima marker Rajawali. Pemilihan kini menyaring collider di sekitar titik dan pemain lawan hidup dalam radius 8 meter; bila tidak ada titik aman, sistem kembali ke respawn point lama atau posisi awal. Pemeriksaan line-of-sight, anti-spawn-camping lanjutan, server authority, dan pengujian Unity masih belum selesai.

## 5. Progresi, pangkat, dan hadiah senjata

- Total 21 tingkat: **16 tingkat pangkat** diikuti **5 tingkat penghargaan**.
- Tingkat 1–16: hadiah senjata acak dengan masa trial **3 hari / 72 jam**.
- Tingkat 17–21: hadiah senjata acak **permanen**.
- Semua tiga campaign (TNI, Polri, Pemberontak) harus diselesaikan sebelum tingkat pertama dapat dibuka.
- Tingkat dibuka berurutan; penghargaan dibuka setelah tingkat 16 dengan syarat pencapaian tambahan yang ditentukan server.
- Nama tingkat saat ini merupakan label progresi game, bukan klaim struktur pangkat resmi gabungan TNI/Polri.
- Model entitlement memvalidasi kepemilikan trial 72 jam, waktu UTC, dan kepemilikan permanen tanpa tanggal kedaluwarsa.
- Pemilihan senjata acak, klaim hadiah, inventori, timer server, UI, dan integrasi backend belum terbukti berjalan. Klaim hadiah harus idempoten dan otoritatif di server.

Rujukan: `Assets/Scripts/Player/NusantaraProgressionCatalog.cs`, `Assets/Scripts/Player/NusantaraWeaponEntitlement.cs`, `Docs/PROGRESSION_16_RANKS_5_COMMENDATIONS.md`, `Docs/WEAPON_ENTITLEMENT_AND_TRIAL_EXPIRY.md`.

## 6. Atribut karakter, perlengkapan, dan kosmetik

Aturan yang tidak boleh berubah tanpa persetujuan pengguna:
- Bonus **bukan otomatis kecepatan**. Efek setiap item hanya atribut yang secara eksplisit ditetapkan pada katalog item tersebut.
- Contoh kemungkinan pemetaan (bukan pemetaan final): alas kaki dapat memengaruhi gerak; sarung tangan dapat memengaruhi reload; helm/vest dapat memengaruhi perlindungan; tas dapat memengaruhi kapasitas. Jangan menganggap contoh ini sudah disetujui sebagai isi katalog.
- Batas maksimal **5% untuk setiap atribut pada setiap item**.
- Item berbeda boleh menumpuk jika memengaruhi atribut yang sama dan kompatibel. Tidak ada batas gabungan 5% untuk seluruh item.
- Satu item boleh memberi beberapa jenis bonus berbeda; item yang sama tidak boleh menggandakan bonus untuk stat yang sama.
- Item kosmetik murni tidak otomatis memberi bonus atribut.
- Bonus hanya berlaku pada perlengkapan yang secara eksplisit dikonfigurasi dan kompatibel.

Kode kontrak atribut dan kontrak store telah ditambahkan, tetapi integrasi ke controller pemain, senjata, UI, katalog produksi, dan server belum diverifikasi.

Rujukan: `Assets/Scripts/Player/NusantaraAttributeBonus.cs`, `Assets/Scripts/Economy/NusantaraStoreContracts.cs`, `Docs/ATTRIBUTE_BONUSES_AND_WEAPON_SPECS.md`, `Docs/INVENTORY_AND_STORE_SHOP.md`.

## 7. Store, inventori, dan item

- Store direncanakan menjual item menggunakan diamond.
- Tipe item kontrak: `Cosmetic` dan `AttributeEquipment`.
- Cosmetic tidak boleh mempunyai bonus atribut.
- AttributeEquipment hanya kategori Outfit, Headgear, Backpack, Gloves, atau Footwear dan harus memiliki bonus yang didefinisikan secara eksplisit.
- Setiap bonus harus merujuk ke ID item sumber yang benar dan mematuhi batas 5% per atribut per item.
- Harga diamond, daftar produk final, gambar, UI store, transaksi server, dan pengiriman item belum ditetapkan/terverifikasi.
- Jangan mengarang harga atau menyatakan toko sudah aktif.

## 8. Diamond, top-up, dan transfer

Keputusan ekonomi:
- Ada dua bucket/sumber saldo: **TopUp** dan **TournamentReward**.
- Diamond top-up awalnya masuk ke akun pembeli dan dapat ditransfer setelah diterima.
- Diamond hadiah turnamen dapat ditransfer antarpemain.
- Transfer harus mempertahankan asal: TopUp tetap TopUp dan TournamentReward tetap TournamentReward.
- Match biasa tidak memberi diamond.
- Paket perencanaan: Rp5.000 = 50 diamond; belum dikonfigurasi atau aktif.
- Biaya masuk turnamen yang pernah direncanakan: Rp5.000 per pemain; Guild War Rp25.000 per tim. Ini masih rancangan.
- Pendapatan uang biaya masuk direncanakan menjadi pendapatan owner; hadiah pemenang berupa diamond, bukan pembagian uang tunai.
- Tidak ada cash-out; transfer hanya dalam game.
- QR/QRIS belum aktif.

Status teknis:
- Ada kontrak wallet, service orchestration, interface transport, rancangan API/OpenAPI, skema PostgreSQL, dan rencana keamanan/transaksi.
- Belum ada backend wallet produksi, database ter-deploy, payment provider aktif, atau bukti transaksi nyata.
- Saldo dan transfer harus authoritative di server, menggunakan identitas pengirim dari autentikasi, idempotency key, transaksi atomik, ledger append-only, rate limit, dan audit.
- Jangan mengaktifkan uang sungguhan sebelum review aturan Google Play, hukum/pembayaran Indonesia, keamanan, pencegahan fraud, dan pemulihan akun.

Rujukan utama: `Assets/Scripts/Economy/`, `Docs/DIAMOND_WALLET_BACKEND_API.md`, `Docs/DIAMOND_WALLET_OPENAPI.yaml`, `Docs/DIAMOND_WALLET_UI_FLOW.md`, `Docs/WALLET_BACKEND_SECURITY_TEST_PLAN.md`, `Backend/postgres/`.

## 9. Turnamen dan Guild War

- Mode turnamen dan Guild War adalah sasaran desain.
- Biaya masuk yang disebutkan di atas masih rencana, bukan konfigurasi live.
- Hadiah pemenang berupa diamond; tidak ada cash-out atau pembagian pendapatan tunai.
- Aturan bracket, jadwal, anti-cheat, verifikasi hasil, refund, pembatalan, dan sistem hadiah server perlu spesifikasi dan implementasi lebih lanjut.
- Jangan menjalankan turnamen berbayar sebelum backend dan tinjauan hukum/platform selesai.

## 10. Akun, profil, dan statistik

- Ada model profil pemain, statistik karier, ringkasan profil, riwayat match, leaderboard, profil turnamen, musim kompetitif, penghargaan musim, dan service/interface transport.
- Autentikasi anonim UGS merupakan prototipe saat ini.
- Belum ada bukti akun permanen, account linking, recovery UI, endpoint recovery, atau backend profil produksi.
- Rencana pemulihan akun dan kontrak identitas tersedia di folder Docs.
- Kontrak profil, statistik karier, leaderboard, dan riwayat match tersedia di `Docs/PLAYER_PROFILE_STATS_LEADERBOARD_CONTRACT.md`; kontrak ini menggunakan model C# yang sudah ada dan tidak menggandakannya.
- Pemulihan akun harus dirancang sebelum pembelian uang sungguhan diaktifkan.

## 11. Batasan teknis dan cara bekerja

Kondisi pengerjaan: pemilik proyek hanya memiliki ponsel Android dan dana sangat terbatas. Prioritaskan langkah yang bisa dilakukan lewat ponsel, GitHub, dokumentasi, dan perubahan kecil yang dapat diverifikasi. Jangan mensyaratkan PC berbayar sebagai langkah pertama.

Asisten wajib:
- Memeriksa file dan SHA terbaru sebelum mengubah file yang sudah ada.
- Menggunakan branch `feature/faksi-skenario-nusantara` untuk pekerjaan proyek kecuali pengguna mengubah keputusan.
- Memverifikasi hasil commit dengan mengambil ulang file.
- Menyebutkan path dan tautan file yang benar-benar ada.
- Membedakan file kode, kontrak, dokumentasi, dan fitur runtime.
- Tidak mengklaim Unity compile, test, profiling Android, APK, deployment backend, atau multiplayer online berhasil tanpa bukti langsung.
- Tidak menyatakan perubahan sudah masuk `main` tanpa merge yang diverifikasi.
- Menghindari biaya layanan yang tidak perlu; jelaskan biaya tersembunyi/limit layanan gratis sebelum menyarankan layanan.

## 12. Urutan pekerjaan berikutnya

Prioritas disarankan:
1. Buka proyek di Unity 6.3 LTS, kompilasi, dan selesaikan error terlebih dahulu.
2. Jalankan `NusantaraFPS/Build First Prototype Scene` di Unity Editor; verifikasi scene hasil, Console, dan Build Settings.
3. Uji satu map prototipe: kamera, kontrol sentuh, tombol tembak, bot latihan, damage, respawn, HUD, timer, skor, dan hasil match.
4. Uji tombol JUMP/LOMPAT yang kini sudah ditambahkan di sumber HUD; periksa perilaku sentuh, safe area/notch, dan posisi tombol pada berbagai rasio layar Android.
5. Uji di perangkat Android untuk kontrol, performa, memori, panas, dan kompatibilitas.
6. Setelah satu vertical slice lulus, siapkan modular map kit dan produksi 17 scene lain sesuai katalog.
7. Integrasikan katalog atribut dan store ke UI/inventori dengan data item eksplisit.8. Rancang dan implementasikan server authoritative untuk progresi, hadiah trial/permanen, wallet, transfer, dan inventori.
9. Selesaikan identitas akun dan recovery.
10. Integrasikan multiplayer authoritative 5v5, roster 5/5, reconnect, Quick Match, dan Private Room; lakukan pengujian multi-perangkat nyata.
11. Tinjau legal/platform, anti-cheat, keamanan, monetisasi, dan kesiapan rilis sebelum transaksi uang sungguhan diaktifkan.

## 13. Riwayat perubahan dan pembaruan dokumen

Setiap pembaruan proyek harus menambahkan catatan singkat:
- Tanggal.
- File yang diubah.
- Commit SHA.
- Apa yang benar-benar diverifikasi.
- Apa yang masih belum diuji.

| Tanggal | Catatan |
|---|---|
| 2026-12-27 | Dokumen induk dibuat dari keputusan dan status proyek yang telah dibahas. Isi harus terus diselaraskan dengan repository dan hasil verifikasi terbaru. |

---
**Aturan utama:** bila ada konflik antara dokumen ini dan keputusan terbaru yang dinyatakan langsung oleh pemilik proyek, keputusan terbaru pemilik proyek yang berlaku; perbarui dokumen ini setelahnya.

## 14. Alat validasi scene map (ditambahkan 2026-12-27)

- File: `Assets/Editor/NusantaraMapSceneValidator.cs`.
- Menu Unity Editor: `NusantaraFPS/Validate Map Scenes`.
- Validator mencari asset `MapCatalog`, memeriksa ID kosong/duplikat, memeriksa keberadaan setiap file scene dengan pola `Assets/Scenes/Map_<ID>.unity`, dan memeriksa apakah scene tercantum serta aktif di Build Settings.
- Validator bersifat **read-only**: tidak membuat scene, tidak mengubah Build Settings, dan tidak membuktikan scene dapat dimainkan.
- File sudah dikirim ke branch kerja melalui commit `c4767bc395a7bec84251eb417892f350d40f969f`.
- Belum diverifikasi melalui Unity Editor atau kompilasi C# karena lingkungan proyek belum dijalankan. Penggunaan pertama harus dilakukan saat proyek dibuka di Unity; periksa Console dan hasil dialog.

- Perbaikan tambahan: `NusantaraPrototypeSceneBuilder.cs` sebelumnya mengganti seluruh daftar Build Settings dengan satu scene prototipe. Kini builder hanya menambahkan scene prototipe bila belum terdaftar, sehingga daftar scene lain tidak sengaja terhapus. Perubahan ini sudah dikirim melalui commit `c3dc5af35b705a729a27c6f974d83082dbd40e88`; belum diuji di Unity Editor.


## 15. Validasi kesiapan mulai room 5v5 (ditambahkan 2026-12-27)

- File: `Assets/Scripts/Multiplayer/NusantaraRoomStartReadiness.cs`.
- Menolak roster null/tidak terkunci, jumlah bukan 10, komposisi bukan 5/5, assignment tim yang belum lengkap, serta pemain yang statusnya bukan `Connected` (termasuk Connecting, Reconnecting, Disconnected, Removed).
- Ini hanya helper validasi lokal yang sudah diverifikasi ada di branch; belum dipanggil oleh `NusantaraRoomService`, belum memulai pertandingan, belum memiliki otoritas server, dan belum diuji/ dikompilasi di Unity.
- Commit file: `3f8250c300450c11189866ce9907aaf344db09c0`; blob SHA terverifikasi: `0b3d006198ec05d7f25248aed4a3066171287f06`.


## 16. Pemeriksaan awal room terhadap sesi Unity (ditambahkan 2026-12-27)

- File: `Assets/Scripts/Multiplayer/NusantaraRoomService.cs`.
- Metode `TryValidateCurrentRoomStart` menolak bila tidak ada sesi aktif, kapasitas sesi bukan 10, jumlah pemain sesi bukan 10, jumlah peserta snapshot berbeda dari sesi, atau snapshot gagal validasi kesiapan 5v5.
- Ini pemeriksaan lokal berbasis data sesi yang tersedia pada klien. Belum ada pembuktian host authority, sinkronisasi roster server, operasi lock roster, atau pemanggilan start match. Belum dikompilasi/dijalankan di Unity.


## 17. Kontrak otoritas host dan penguncian roster 5v5 (ditambahkan 2026-12-27)

- Packages/manifest.json mengonfirmasi dependency com.unity.services.multiplayer versi 2.6.0. Ini hanya versi paket; bukan bukti host authority atau API penguncian roster sudah terintegrasi.
- NusantaraRoomService.TryValidateCurrentRoomStart adalah pemeriksaan lokal (preflight) antara sesi Unity aktif dan snapshot roster. Jangan menyimpulkan status host dari pembuat room, kode join, atau objek roster di klien.
- Identitas tim publik harus konsisten: GARUDA (Biru) dan RAJAWALI (Merah), masing-masing tepat lima pemain. Perspektif campaign TNI/Polri/Pemberontak tetap terpisah dari tim kompetitif.
- Sebelum tombol mulai pertandingan dibuat, tentukan model otoritas tepercaya. Otoritas tersebut wajib memverifikasi identitas akun, keanggotaan room dan status koneksi dari sumber tepercaya, menetapkan tim, menerbitkan snapshot dengan versi monotonik, mengunci versi tersebut secara atomik, menolak snapshot usang/akun duplikat/pemain terputus, serta menghasilkan keputusan mulai pertandingan yang idempoten.
- Jika pemain keluar atau terputus sebelum pertandingan dimulai, kesiapan harus dibatalkan dan memerlukan snapshot baru yang valid. Klien tidak boleh mengubah atau mengunci roster sendiri.
- Tidak ada adapter host/server authoritative, operasi roster-lock, pemetaan akun-peserta, atau operasi start-match authoritative yang sudah diverifikasi. Jangan membuat StartMatchAsync palsu yang hanya mengubah status lokal.
- Kontrak rinci: Docs/ROOM_ACCOUNT_IDENTITY_INTEGRATION.md, bagian Host and match-start authority contract. Dokumen tersebut diperbarui agar menggunakan nama tim resmi GARUDA/RAJAWALI.
- Perubahan dokumentasi diverifikasi melalui fetch ulang di branch kerja. Tidak ada kompilasi Unity, deployment server, atau tes Android pada pembaruan ini.

## Riwayat perubahan tambahan

| Tanggal | Catatan |
|---|---|
| 2026-12-27 | Docs/ROOM_ACCOUNT_IDENTITY_INTEGRATION.md diperbarui dengan kontrak host/otoritas dan roster lock 5v5, termasuk versi roster, invalidasi saat disconnect, dan identitas GARUDA/RAJAWALI. Commit verifikasi: 011e0ed6874f3d5759e16f0e1c2884dcc297ef8d. Master Project diperbarui untuk mencatat batas implementasi dan persyaratan berikutnya. |


## 18. Kontrak API roster authoritative 5v5 (ditambahkan 2026-12-27)

- Dokumen baru: `Docs/AUTHORITATIVE_ROOM_ROSTER_API.md`.
- Menentukan rancangan provider-agnostic untuk membaca roster, meminta lock, dan meminta start: `GET /v1/rooms/{roomId}/roster`, `POST /v1/rooms/{roomId}/lock`, dan `POST /v1/rooms/{roomId}/start`. Semua URL tersebut contoh kontrak, bukan endpoint aktif.
- Menetapkan lifecycle `FORMING`, `LOCKED`, `STARTED`, `CANCELLED`; snapshot berversi; lock atomik; idempotency key; pemeriksaan 10 akun unik, 5 GARUDA/5 RAJAWALI, seluruh pemain connected; dan invalidasi lock jika ada perubahan sebelum start.
- Server wajib memverifikasi token, pemetaan akun, hak host, membership, serta status koneksi dari sumber tepercaya. Klien tidak boleh mengirim klaim `isHost`, `team`, atau connection state sebagai bukti.
- Menambahkan error contract, model data logis, serta acceptance test untuk roster tidak lengkap, duplikasi, disconnect, stale version, race condition, dan retry idempoten.
- Provider autentikasi permanen, sumber membership tepercaya, model server authoritative, dan database transaksional masih belum dipilih. Tidak ada endpoint, database, deployment, atau integrasi Unity yang dibuat pada tahap ini.
- File baru dibuat dengan commit `28fd406f0bc989d1e01ff6d72b869908d58d423d`, lalu diverifikasi melalui fetch ulang; blob SHA `9f558fe34e244d69ee55fff62326bcba04e684c7`.
- Master Project diperbarui untuk mencatat kontrak dan statusnya. Tidak ada compile Unity atau tes perangkat pada pembaruan ini.


## 19. Rancangan database roster room 5v5 (ditambahkan 2026-12-27)

- Dokumen baru: `Docs/ROOM_ROSTER_DATABASE_SCHEMA.md`.
- Menetapkan model logis `rooms`, `room_participants`, `room_roster_locks`, `room_commands`, dan `matches`, termasuk keunikan membership aktif, snapshot lock per versi, idempotency key, dan satu match maksimum per room.
- Menjelaskan transaksi join/leave/reconnect sebelum start, lock roster, dan start match dengan serialisasi, versi roster, pemeriksaan 10 akun unik, 5 GARUDA/5 RAJAWALI, serta verifikasi koneksi segar dari sumber sesi/transport tepercaya.
- Reconnect sebelum start harus mengikat kembali akun yang sama ke membership yang sama, menaikkan versi roster, dan membatalkan lock lama. Kebijakan reconnect setelah STARTED dan host transfer belum diputuskan.
- Contoh SQL PostgreSQL hanya ilustrasi; provider/database belum dipilih, SQL belum dijalankan, dan belum ada backend/deployment.
- Dokumen API `Docs/AUTHORITATIVE_ROOM_ROSTER_API.md` ditautkan ke rancangan database tersebut.
- Commit dokumen database: `1a4cc96cfc6a2e2dc74f63b0754aae7f2047a8e0`; blob SHA diverifikasi melalui fetch ulang: `9e956a203f3d832d21dd9cc65a4c24bac3187319`.
- Pembaruan ini hanya dokumentasi di branch kerja; belum ada compile Unity, pengujian concurrency, deployment, atau tes Android.


## 20. Kontrak siklus hidup akun, linking, dan recovery (ditambahkan 2026-12-27)

- Dokumen baru: `Docs/ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md`.
- Menetapkan internal `game_account_id` sebagai identitas stabil yang menjadi pemilik profil, progres campaign, entitlement, histori, dan wallet; provider subject, player tag, dan device ID bukan pengganti ID internal tersebut.
- Linking harus memakai challenge acak, sekali pakai, singkat masa berlaku, dan terikat ke akun/sesi; backend memverifikasi credential provider dan menolak identity yang sudah terhubung ke akun lain tanpa pemindahan atau penggabungan otomatis.
- Login perangkat baru harus menyelesaikan identity provider ke akun game yang sama; jangan membuat wallet kedua. Guest-only tetap berisiko hilang setelah data aplikasi dihapus atau reinstall sampai metode pemulihan benar-benar ditautkan dan diuji.
- Recovery harus melalui review kepemilikan, audit, pembatasan operasi sensitif saat diperlukan, dan tidak boleh meminta password, OTP, refresh token, atau bearer token melalui dukungan.
- Saldo TopUp dan TournamentReward, provenance transfer, progres 21 tingkat, serta hadiah trial 72 jam/permanen harus tetap melekat pada internal account yang sama.
- Endpoint, provider, UI, token verification backend, email/SMS, dan tes reinstall/perangkat kedua belum dibuat. Ini spesifikasi desain saja.
- Dokumen ini dibuat pada commit `6beacd75e4ab6f07cff00c749b4c1be08a96aa70`; blob SHA akan dicatat setelah fetch verifikasi.
- Pembaruan dokumen akun, recovery flow, dan Master Project hanya dokumentasi di branch kerja; belum ada compile Unity, deployment backend, atau tes Android.


## 21. Kontrak profil pemain, statistik, leaderboard, dan riwayat match (ditambahkan 2026-12-27)

- Audit branch menemukan model C# yang sudah ada: `PlayerProfile`, `PlayerCareerStatistics`, `PlayerProfileSummary`, `PlayerMatchHistoryEntry`, `PlayerLeaderboardEntry`, `PlayerTournamentProfile`, `CompetitiveSeason`, `PlayerAchievementHistoryEntry`, dan `PlayerSeasonAward`, beserta `PlayerProfileService` dan transport autentikasi.
- Tidak dibuat ulang model-model tersebut. Dokumen baru `Docs/PLAYER_PROFILE_STATS_LEADERBOARD_CONTRACT.md` menetapkan kontrak kepemilikan berbasis internal `game_account_id`, batas privasi, statistik authoritative server, hasil match idempoten, pagination, leaderboard berbasis definisi board, snapshot musim, dan penerimaan hadiah turnamen.
- Kontrak menegaskan `playerId` publik bukan bukti autentikasi; rank/rating dan hasil match harus berasal dari backend tepercaya. Tidak ada formula rating atau kebijakan tie-break yang ditetapkan tanpa keputusan produk.
- Rute API di dokumen hanya contoh kontrak; belum ada endpoint aktif, database profil, result ingestion, leaderboard backend, UI publik, deployment, atau integrasi produksi.
- File kontrak dibuat pada commit `3477bb0400e3f83b4ffd920462fe58870e52f652`; blob SHA diverifikasi melalui fetch ulang: `b165f0b0727178d8561ff33ca4bd3d21f76db4cc`.
- Pembaruan Master Project ini hanya dokumentasi di branch kerja. Belum ada compile Unity, tes backend, deployment, atau tes Android.


## 22. Penyempurnaan sumber greybox prototipe (ditambahkan 2026-12-27)

- File `Assets/Scripts/World/PrototypeVillageBuilder.cs` diperbaiki agar Build berulang membersihkan geometri anak yang dikelola builder sebelum membuat ulang jalan, rumah, pohon, dan cover.
- Penempatan pohon/cover menggunakan generator acak lokal `System.Random` dengan seed konfigurasi, sehingga tidak mengubah state/urutan `UnityEngine.Random` global yang mungkin dipakai sistem gameplay lain.
- Batas Inspector untuk jumlah pohon dan cover tidak boleh negatif.
- Source blob SHA terverifikasi: `9131b552a01e9dfdd65ff937e351116ca9f2e9cf`; commit: `2d2ae4289beb516074820c9398ead42db23516aa`.
- Dokumen review prototipe diperbarui untuk mencatat perubahan dan batas verifikasi.
- Belum ada compile Unity, eksekusi menu Builder, scene asset yang dihasilkan, playtest, atau pengujian Android. Greybox tetap placeholder dan belum merupakan map final.


## 23. Audit lanjutan scene prototipe dan batas uji lokal (ditambahkan 2026-12-27)

- Audit ulang `Assets/Editor/NusantaraPrototypeSceneBuilder.cs`, `PrototypeEnemySpawner.cs`, `EnemyChase.cs`, `PlayerMobileController.cs`, `MobileHUDBuilder.cs`, `PlayerWeapon.cs`, `TargetHealth.cs`, dan `TeamDeathmatchManager.cs`.
- Builder menyiapkan satu pemain lokal default GARUDA, empat bot latihan RAJAWALI (alias RED), sepuluh marker spawn (5/5), kamera, senjata, HUD, manager TDM, lampu, dan target latihan. Ini hanya setup greybox lokal, bukan 5v5 online atau sepuluh pemain.
- `EnemyChase.cs` memfilter target berdasarkan identitas tim dan hanya mengejar pemain hidup dari tim lawan. `PlayerHealth.TakeDamage(amount, attacker)` menolak friendly fire bila identitas kedua pihak tersedia. Perlindungan ini bersifat lokal; otoritas server dan replikasi belum ada.
- HUD membangun joystick, touch-look, FIRE, dan scoreboard GARUDA/RAJAWALI. Controller memiliki `RequestJump()`, tetapi HUD belum menyediakan tombol lompat; perlu ditambahkan dan diuji.
- `TeamDeathmatchManager` dan bot spawner adalah fondasi latihan lokal, bukan authoritative match result atau multiplayer. Bot tidak menggantikan roster 5 pemain manusia per tim.
- `Docs/PROTOTYPE_SCENE_REVIEW_AND_NEXT_STEPS.md` diperbarui agar klaim lama tentang label BLUE/RED dan filter target yang sudah tidak sesuai kode dihapus. Dokumen juga mencatat urutan verifikasi yang benar dan batasan 1 pemain + 4 bot.
- Commit review: `b6475b82762c58a5fb58e70c54fd6221f39038e5`; blob SHA terverifikasi setelah fetch: `dd2973bb497c57ff4b75ece9a69f6aa62f8fac59`.
- Pembaruan Master Project ini mencatat hasil audit sumber dan mengutamakan compile/scene/playtest satu vertical slice, termasuk jump control dan Android device test.
- Belum ada Unity compile, eksekusi menu scene builder, scene asset terverifikasi, Play Mode, tes perangkat Android, profiling, atau APK. Semua status runtime tetap belum diverifikasi.


## 24. Tombol lompat HUD mobile (ditambahkan 2026-12-27)

- `Assets/Scripts/UI/MobileHUDBuilder.cs` kini membuat tombol `JUMP` berlabel `LOMPAT` di sisi kiri tombol FIRE pada area kanan bawah.
- Tombol menghubungkan `Button.onClick` ke `PlayerMobileController.RequestJump()`; method controller sudah tersedia sebelumnya.
- Perubahan kode commit `63edf9e261e7d9a364f4b179e8e452499117e33e`; blob SHA `4ab684b162cb82f5bd952ea92a8158d5ec1f022d`.
- Dokumen review prototipe ikut diperbarui.
- Verifikasi hanya melalui fetch sumber dari branch kerja. Belum ada kompilasi Unity, Play Mode, uji sentuh, pemeriksaan safe area/notch, uji berbagai rasio layar, atau tes perangkat Android. Tombol belum boleh dinyatakan berfungsi saat runtime.


## 25. Android HUD safe-area container (ditambahkan 2026-12-27)

- File baru: `Assets/Scripts/UI/MobileSafeArea.cs`. Komponen membaca `Screen.safeArea`, mengubah nilai safe area menjadi normalized anchors, dan memperbarui saat safe area atau resolusi layar berubah.
- `MobileHUDBuilder.cs` kini membuat child `Safe Area HUD` di bawah Canvas. Joystick, touch-look, tombol LOMPAT, tombol FIRE, dan scoreboard ditempatkan di dalam container tersebut agar seluruh HUD mengikuti inset/cutout perangkat.
- File metadata Unity `MobileSafeArea.cs.meta` ditambahkan dengan GUID unik.
- Perubahan kode dan metadata tersimpan di branch kerja; source akan diverifikasi ulang melalui fetch. Belum ada kompilasi Unity, eksekusi Editor, uji berbagai rasio layar, uji notch, uji sentuh, atau tes perangkat Android. Perilaku Canvas child anchors dan touch-look harus diperiksa saat pengujian nyata.

### Prioritas HUD yang diperbarui

- Setelah compile dan scene prototipe tersedia, verifikasi safe-area container, posisi joystick/LOOK/LOMPAT/FIRE, serta interaksi sentuh pada beberapa rasio layar dan perangkat Android.
- Jangan menyatakan HUD sudah kompatibel dengan semua perangkat sebelum pengujian fisik.

| Tanggal | Catatan |
|---|---|
| 2026-12-27 | Safe-area HUD: `MobileSafeArea.cs` ditambahkan dan `MobileHUDBuilder.cs` mengelompokkan kontrol di dalam container safe area. Source-level verification saja; Unity dan Android belum diuji. |


## 26. Audit silang scene builder dan jalur combat (ditambahkan 2026-12-27)

- Audit ulang sumber NusantaraPrototypeSceneBuilder.cs, PrototypeVillageBuilder.cs, PlayerHealth.cs, EnemyChase.cs, PlayerWeapon.cs, TargetHealth.cs, TeamIdentity.cs, MobileJoystick.cs, dan MobileLookArea.cs.
- Scene builder menghubungkan kamera ke movement controller dan weapon, serta mengisi referensi player/weapon pada HUD melalui SerializedObject. Builder menyimpan satu scene prototipe dan menambahkan scene ke Build Settings tanpa mengganti daftar scene yang sudah ada.
- PrototypeVillageBuilder.Start() membuat geometri primitive saat runtime. Ini greybox/blockout, bukan map final atau bukti scene sudah dibangun dan diuji.
- Target latihan memakai TargetHealth tanpa TeamIdentity; target dummy tersebut bukan pemain/tim lawan dan tidak dapat membuktikan skor eliminasi tim.
- PlayerWeapon.Fire() saat ini mencari TargetHealth saja. Jangan menyatakan tembakan pemain terhadap bot/pemain sudah tersedia hanya dari script ini. Jalur combat antar-pemain/bot harus ditinjau dan diuji sebagai pekerjaan tersendiri.
- Source diperiksa melalui fetch ulang dari branch kerja. Tidak ada kompilasi Unity, eksekusi builder, Play Mode, tes combat, atau pengujian perangkat Android.
- Prioritas vertikal slice diperjelas: verifikasi builder/greybox dan kontrol, lalu implementasi serta pengujian jalur combat bot/pemain yang konsisten dengan tim GARUDA/RAJAWALI sebelum menyatakan prototipe TDM siap dimainkan.


## 27. Perutean hit senjata dan friendly-fire target (ditambahkan 2026-12-27)

- `Assets/Scripts/Combat/PlayerWeapon.cs` kini memeriksa `PlayerHealth` pada collider/parent terlebih dahulu, mengabaikan hit ke `PlayerHealth` milik penembak sendiri, lalu meneruskan damage beserta `TeamIdentity` penembak. Jika bukan target pemain, senjata tetap mencari `TargetHealth` untuk target latihan.
- `Assets/Scripts/Combat/TargetHealth.cs` kini menolak damage jika identitas penembak dan target tersedia dan berada di tim yang sama. Target latihan netral tanpa `TeamIdentity` tetap dapat menerima damage. Target dengan identitas tim dapat mendaftarkan eliminasi ke manager TDM lokal.
- Source blob `PlayerWeapon.cs`: `1591783517328956500c0fbdb98136ead98ca387`; commit `a14422419f0e896dc4340f063c2c9dda68d53043`.
- Source blob `TargetHealth.cs`: `c6b611cd87a810423e8691ddc6af0b836237f59c`; commit `696e426fbd3799632e898174b34be87f8964f3bb`.
- Perubahan ini menutup celah routing raycast pada objek yang memiliki `PlayerHealth` dan menjaga target latihan netral. Ini belum membuktikan prefab bot memiliki komponen yang sesuai, collider/layer benar, animasi, sinkronisasi jaringan, atau skor authoritative.
- Source sudah di-fetch ulang setelah perubahan. Belum ada compile Unity, Play Mode, uji tembak, atau pengujian Android.


## 28. Pengaman jumlah bot latihan lokal (ditambahkan 2026-12-27)

- `Assets/Scripts/Match/PrototypeEnemySpawner.cs` kini menghitung bot latihan melalui komponen `EnemyChase` dan `TeamIdentity` RAJAWALI, bukan menghitung semua identitas RAJAWALI di scene. Ini menghindari pemain manusia RAJAWALI kelak keliru dihitung sebagai bot bila helper prototipe dipakai tanpa sengaja.
- Jumlah bot dan radius spawn diberi batas runtime minimum; objek capsule diberi nama RAJAWALI Practice Bot.
- Spawner ini tetap hanya untuk greybox lokal, bukan spawner roster online dan bukan pembuat peserta manusia 5v5.
- Source blob terverifikasi: `042c07dc55e06231d790bac71aefd73731200447`; commit `00f12bc4eeaaee2969199fd4ff7a41d4a72b4df2`.
- Belum ada compile Unity, Play Mode, uji respawn bot, atau pengujian Android.


## 29. Pemeriksaan garis pandang serangan bot latihan (ditambahkan 2026-12-27)

- `Assets/Scripts/Combat/EnemyChase.cs` kini memerlukan jalur raycast yang tidak terhalang antara bot dan pemain sebelum bot memberikan damage jarak dekat. Trigger collider diabaikan dan `lineOfSightMask` dapat diatur.
- Gerak mendekati target masih menggunakan gerakan sederhana yang sudah ada; bot belum memiliki NavMesh/pathfinding untuk memutari rintangan kompleks. Konfigurasi layer/collider harus diuji di Unity karena mask yang salah dapat membuat serangan terhalang atau lolos secara tidak tepat.
- Source blob terverifikasi: `853ada16bb9bf352741df827b43088ee15e7df77`; commit `0ba936e373ef31fef05eaf91c5ac266f25a8cde3`.
- Belum ada compile Unity, Play Mode, uji rintangan, atau pengujian Android.

## 30. Pengaturan interval pencarian target bot latihan (ditambahkan 2026-12-27)

- `Assets/Scripts/Combat/EnemyChase.cs` kini memperbarui target lawan terdekat berdasarkan interval Inspector `targetRefreshInterval` (default 0,5 detik), bukan memindai seluruh objek setiap frame ketika tidak ada target. Refresh berkala juga memungkinkan bot mencari target baru setelah target sebelumnya mati dan memilih lawan yang lebih dekat.
- Pencarian masih memakai `GameObject.FindGameObjectsWithTag("Player")`; ini hanya pengaman untuk prototipe kecil, bukan sistem target scalable untuk pertandingan online besar. Tag Player dan komponen tim/health harus tersedia pada root objek pemain.
- Source blob final terverifikasi: `477cf8673bf34328e6b0c5ff54f041fbe2875605`; commit `0710a6daf9c3671e6097b2395141004fbc88bfd8`.
- Belum ada compile Unity, profiling performa, Play Mode, atau tes Android.


## 31. Gerak bot latihan dengan collision controller (ditambahkan 2026-12-27)

- `Assets/Scripts/Match/PrototypeEnemySpawner.cs` kini menonaktifkan CapsuleCollider visual bawaan primitive dan menambahkan `CharacterController` pada bot. `EnemyChase` memakai `CharacterController.Move` jika komponen tersedia, sehingga respons collision Unity dapat membuat bot meluncur di sisi collider alih-alih mengubah transform menembus dinding.
- Ini hanya gerak yang menghormati collision, bukan pathfinding. Bot masih dapat berhenti di depan dinding atau gagal mencari jalan memutari geometri kompleks. Grounding, step offset, layer collider, dan rasa gerak harus diuji di scene Unity.
- Source blob terverifikasi: `608afdc0f88fef6c557bd3f1707d05313d58f9e0`; commit `58721306b082919312e0816c23d7c3c55dd56ef7`.
- Belum ada compile Unity, Play Mode, uji rintangan/tangga, atau tes Android.


## 32. Koreksi grounding dan gravitasi bot latihan (ditambahkan 2026-12-27)

- `PrototypeEnemySpawner.cs` mengatur `CharacterController.center = Vector3.zero` agar kapsul controller sejajar dengan root bot yang ditempatkan satu unit di atas permukaan. Offset `Vector3.up` sebelumnya berisiko menempatkan kapsul controller terlalu tinggi dibanding kapsul visual.
- `EnemyChase.cs` kini menerapkan gravitasi vertikal dan bias ke bawah saat grounded melalui `CharacterController.Move`, termasuk ketika bot sedang berhenti dalam jarak serang. Gerak horizontal berhenti pada jarak serang, tetapi grounding vertikal tetap berjalan.
- Ini memperbaiki konsistensi penempatan/gerak pada tingkat source. Kontak tanah, lereng, step, dan collision tetap harus diuji di Unity; belum ada compile Unity, Play Mode, atau tes Android.
- Source blob terverifikasi: `EnemyChase.cs` `0317cae056eca04424b172fb8c50dfabb9181d91`; `PrototypeEnemySpawner.cs` `81bc75eb5afc39f2d320d4dd773e78a6bd0b08a0`. Commit: `296900d78efe0c2fe8ad21ff5d78fe4db1706bc2` dan `f2b69a2982ef24af45037beb688495a079968ec9`.


## 33. Pengaman akhir pertandingan lokal (ditambahkan 2026-12-27)

- AI latihan `EnemyChase` berhenti memperbarui target, bergerak, dan menyerang ketika `TeamDeathmatchManager` lokal tidak berjalan atau sudah selesai.
- `PlayerWeapon.Fire()` menolak tembakan jika pemilik senjata sudah mati atau pertandingan lokal belum berjalan/sudah selesai.
- `PlayerHealth` tidak melakukan respawn tertunda setelah pertandingan selesai. CharacterController pemain yang tereliminasi tetap nonaktif; layar hasil dan transisi kembali ke lobi masih perlu dibuat.
- Ini hanya pengaman prototipe lokal, bukan otoritas server atau bukti sinkronisasi status pertandingan online. Belum ada compile Unity, pengujian Play Mode, maupun tes Android.
- Source blob terverifikasi: `EnemyChase.cs` `088470deedfac162190cf351ac7166c2fb0b0f85`; `PlayerWeapon.cs` `9bafcc842f0fa3528e90b75d906307bc6e706197`; `PlayerHealth.cs` `4c2e90abef934630e5d431e546e0a4497f2c65bf`.


## 12. First prototype acceptance-test plan (2026-12-27)

- Added `Docs/FIRST_PROTOTYPE_ACCEPTANCE_TESTS.md` as the repeatable verification checklist for the first local greybox vertical slice.
- It covers Unity import/compile, scene-builder output, Build Settings preservation, GARUDA/RAJAWALI HUD and mobile controls, local combat/match-end behavior, team spawn safety, and model-level 5v5 roster checks.
- Current status remains **NOT RUN**. The checklist is a plan, not evidence of Unity compilation, Play Mode, Android testing, automated test execution, or an APK build.
- The first prototype remains one local player plus practice bots; it is not a ten-human-player online match.
- Next implementation milestone: perform the checklist in Unity 6.3 LTS, record actual failures, and fix the first blocking defect before expanding map production.


## Match result overlay source update (2026-12-27)

- `MatchHUD.cs` now listens for the local TDM end event and displays a full-screen result overlay with GARUDA/RAJAWALI winner or draw text and the final score.
- `MobileHUDBuilder.cs` creates the overlay hidden by default and wires it to the scoreboard controller.
- The controller also handles the case where it starts after the manager has already finished, deriving the winner from the final score.
- Source changes were committed and fetched for verification. This is a local UI source update only; Unity compilation, scene execution, visual layout, touch blocking, match-end runtime behavior, and Android device testing remain NOT RUN.


## 34. Statistik individu pertandingan lokal (ditambahkan 2026-12-27)

- `TeamDeathmatchManager.cs` kini menyediakan data statistik sesi per `TeamIdentity`: kill, death, dan assist.
- `PlayerHealth.TakeDamage` mengirim damage lawan yang valid untuk atribusi assist, lalu melaporkan eliminasi pemain ke manager. Friendly fire dan self-hit tetap ditolak sebelum pencatatan damage.
- Kill diberikan kepada penyerang lawan yang menghasilkan eliminasi; death dicatat pada pemain yang tereliminasi. Assist diberikan kepada rekan satu tim penyerang lain yang juga memberi damage dalam jendela waktu default 10 detik. Penyerang terakhir tidak menerima assist untuk eliminasi yang sama.
- Statistik direset pada `BeginMatch()` dan hanya berlaku selama sesi manager lokal. Ini belum merupakan riwayat akun, statistik permanen, anti-cheat, atau statistik online authoritative.
- Target latihan netral `TargetHealth` tidak masuk ke statistik pemain. Pencatatan K/D/A terhubung khusus ke jalur `PlayerHealth`.
- File checklist `Docs/FIRST_PROTOTYPE_ACCEPTANCE_TESTS.md` ditambah skenario kill/death/assist, friendly-fire, jendela assist, reset pertandingan, dan target latihan netral.
- Source dan dokumen disimpan di branch kerja. Perubahan belum dikompilasi atau dijalankan di Unity; belum ada Play Mode, pengujian Android, uji multiplayer, maupun verifikasi statistik pada runtime.
- Tahap berikutnya setelah validasi Unity: tampilkan K/D/A pada scoreboard/layar hasil lokal, lalu rancang penyimpanan riwayat akun dan sinkronisasi statistik hanya melalui backend tepercaya. Jangan memberi XP, koin, diamond, atau hadiah progresi berdasarkan statistik lokal yang belum tervalidasi server.


## 35. Tampilan K/D/A pada HUD dan hasil pertandingan lokal (ditambahkan 2026-12-27)

- `MobileHUDBuilder.cs` menambahkan baris statistik pemain lokal pada panel scoreboard dan baris statistik akhir pada overlay hasil.
- `MatchHUD.cs` mengambil statistik dari `TeamDeathmatchManager.GetPlayerStats()` menggunakan `TeamIdentity` yang ditemukan pada parent player controller. Tampilan menggunakan K (kill), D (death), A (assist).
- Jika identitas pemain lokal tidak ditemukan, manager mengembalikan statistik default nol; identitas pemain lain tidak dipilih sebagai pengganti.
- Panel scoreboard diperbesar untuk menyediakan ruang bagi baris statistik. Posisi visual, keterbacaan pada rasio layar Android, dan interaksi sentuh tetap memerlukan pengujian Unity/perangkat.
- Checklist penerimaan ditambah verifikasi K/D/A saat match berjalan dan pada overlay hasil.
- Source dan dokumen tersimpan di branch kerja dan perlu di-fetch ulang untuk konfirmasi akhir. Belum ada compile Unity, Play Mode, screenshot runtime, uji Android, atau verifikasi visual. Data tetap statistik lokal sesi; belum menjadi riwayat akun/server.
- Tahap berikutnya: rancang kontrak riwayat pertandingan dan XP sebagai data yang dikeluarkan backend tepercaya; jangan memberikan reward berdasarkan hasil lokal yang bisa dimanipulasi.

## 36. Kontrak XP dan progresi backend (ditambahkan 2026-12-27)

- Dokumen baru: `Docs/PROGRESSION_XP_BACKEND_CONTRACT.md`.
- Kontrak ini menghubungkan hasil match/campaign yang sudah difinalisasi otoritas tepercaya ke XP, progresi 21 tingkat, dan klaim hadiah senjata.
- Sumber XP yang diizinkan adalah hasil pertandingan terverifikasi dari match authority dan penyelesaian campaign yang dicatat layanan tepercaya. Hasil greybox lokal, bot latihan, K/D/A lokal, dan hasil yang dikirim klien tidak boleh menghasilkan XP kompetitif.
- XP harus dicatat dalam ledger idempoten; pemrosesan event berulang tidak boleh menggandakan XP, statistik, atau hadiah.
- Hadiah senjata harus diklaim melalui transaksi backend atomik. Trial 72 jam dihitung dari waktu UTC server; hadiah permanen tidak memiliki waktu kedaluwarsa.
- Nilai XP, ambang kumulatif setiap tingkat, aturan bonus/cap, dan lima syarat penghargaan masih belum disetujui. Tidak ada angka atau syarat baru yang dikarang dalam implementasi ini.
- Backend XP, database/ledger, event consumer, reward randomizer, endpoint, UI, deployment, dan integrasi runtime belum tersedia atau belum diverifikasi.
- Referensi katalog 21 tingkat, model entitlement, kontrak profil/riwayat pertandingan, dan kontrak store/inventori diperiksa ulang sebelum dokumen ini ditulis. Tidak ada perubahan kode gameplay pada langkah ini.
- File kontrak dibuat di branch kerja melalui commit `38f478e347453b2d59030286d862df55fa385020`. Bible diperbarui terpisah setelah fetch SHA terbaru.
- Belum ada kompilasi Unity, test backend, deployment, APK, atau uji Android.



## 37. Kontrak loadout dan penerapan atribut (ditambahkan 2026-12-27)

- Dokumen baru: `Docs/LOADOUT_EQUIPMENT_ATTRIBUTE_INTEGRATION_CONTRACT.md`.
- Menetapkan sumber kebenaran backend untuk katalog, inventori, loadout, ownership, dan bonus; client hanya mengirim permintaan equip/unequip dan menampilkan hasil terkonfirmasi.
- Mempertahankan aturan 5% per atribut per item, stacking antar-item yang kompatibel tanpa cap gabungan 5%, cosmetic visual-only, dan daftar atribut yang didukung.
- Menentukan validasi ownership, ketersediaan item, kategori/slot, revision, transaksi atomik, idempotency, dan pencegahan bonus ganda pada respawn/reconnect/scene reload.
- Formula additive/multiplicative, rounding, baseline atribut, batas total keamanan per atribut, dan aturan konflik slot masih memerlukan keputusan produk; tidak ada formula atau harga baru yang dikarang.
- Kontrak ini adalah dokumen desain. Backend inventory/loadout, endpoint equip, penerapan atribut ke controller/senjata, UI inventori/loadout/store, compile Unity, Play Mode, deployment, dan APK belum diverifikasi.
- Dokumen dibuat pada branch kerja melalui commit `34804b4aa1568699c3beb694937aa6834d88c73c`.


## 38. Kepemilikan equipment atribut dan validasi loadout (ditambahkan 2026-12-27)

- `NusantaraPlayerInventorySnapshot.cs` kini memisahkan `permanentlyOwnedCosmeticIds` dari `permanentlyOwnedStoreItemIds`; keduanya tidak dapat saling menggantikan. Weapon entitlement trial/permanen tetap menjadi koleksi tersendiri.
- File baru `NusantaraAttributeEquipmentLoadout.cs` memvalidasi equipment terhadap snapshot inventori dan katalog: item harus dimiliki permanen, tersedia, bertipe AttributeEquipment, berada di kategori Outfit/Headgear/Backpack/Gloves/Footwear, memiliki bonus valid, dan tidak bentrok dengan kategori yang sama.
- `NusantaraCosmeticLoadout.cs` diperketat agar slot kosmetik hanya menerima item bertipe Cosmetic, tersedia, dan sesuai kategori. AttributeEquipment tidak dapat dipasang melalui jalur kosmetik.
- Dokumentasi inventori/store menjelaskan migrasi payload backend untuk field `permanentlyOwnedStoreItemIds`. Backend lama yang belum mengirim field ini belum kompatibel; data kosong/tidak tersedia tidak boleh dianggap sebagai kepemilikan.
- Checklist penerimaan menambah skenario pemisahan ownership, item tidak dimiliki, tipe salah, item tidak tersedia, kategori bentrok, serta batas bonus per item.
- Perubahan source tersimpan di branch kerja: inventory snapshot commit `a4c1cd80eb72abd0b9782f4818262458de6485ca`; attribute loadout commit `5f08d0368cbc3d63557a67930eeb2731878dec4b`; validasi cosmetic loadout commit `5041afdad99c27d6edbf8455ebd79bd8fca7fabd`. Dokumentasi diperbarui pada commit `177e4bd72dc6c23acaf14e6b36d0aed6e81b3d89` dan `8359ec4568225598905eba3baf2889887d8a078e`.
- Ini adalah model dan validasi snapshot sisi client; bukan backend ownership enforcement, equip endpoint, penerapan statistik runtime, atau UI. Belum ada compile Unity, automated tests, Play Mode, Android test, atau APK.


## 39. Resolver terpusat kontribusi atribut loadout (ditambahkan 2026-12-27)

- File baru `Assets/Scripts/Player/NusantaraAttributeLoadoutResolver.cs` mengumpulkan bonus katalog dari item AttributeEquipment yang sedang terpasang, dimiliki permanen, tersedia, dan lolos validasi snapshot.
- Resolver menyalin kontribusi bonus beserta source item ID ke `NusantaraAttributeBonusSet`; bonus dari item berbeda pada stat kompatibel tetap dapat dijumlahkan sebagai kontribusi tanpa cap gabungan 5%.
- Resolver tidak menentukan formula additive/multiplicative, baseline, rounding, batas total gameplay, atau nilai akhir MaxHealth/MovementSpeed/ReloadSpeed dan atribut lain. Keputusan balance tersebut tetap belum disetujui.
- Resolver sisi client hanya pemeriksaan konsistensi snapshot terbaru yang dikonfirmasi server; bukan otoritas kepemilikan atau perhitungan kompetitif. Backend tetap wajib memvalidasi sendiri.
- Kontrak loadout dan checklist acceptance diperbarui untuk mencatat perilaku resolver serta kasus uji agregasi lintas item.
- Commit resolver: `9d2cbd36f014413f10549d5f6326bba8cac271b1`; dokumentasi kontrak: `c8840f510b35127b193e4435fbab35cb92c0b91a`; acceptance tests: `b00e3e0d83949d5b7eeecf3e340fdd289e8b51e2`.
- Belum ada compile Unity, unit test run, Play Mode, backend deployment, atau Android test.


## 40. Koreksi validasi slot equipment agar tidak mengunci aturan yang belum disetujui (ditambahkan 2026-12-27)

- Review terhadap `NusantaraAttributeEquipmentLoadout.cs` menemukan bahwa batas lima item dan larangan dua item dari kategori sama sebelumnya tertanam langsung dalam validator, padahal kontrak produk menyatakan kebijakan jumlah/konflik slot belum diputuskan.
- Validator diperbaiki: batas koleksi teknis menjadi 500 entri untuk perlindungan payload, ID item yang sama tetap ditolak, dan kategori AttributeEquipment yang diizinkan tetap divalidasi. Validator tidak lagi memaksakan satu item per kategori atau menganggap jumlah slot final.
- Keputusan slot, jumlah item, kombinasi outfit, dan konflik kategori tetap harus berasal dari konfigurasi server yang disetujui. Perubahan ini tidak mengubah aturan 5% per atribut per item maupun stacking antar-item.
- Acceptance checklist dan kontrak loadout diselaraskan agar tidak mengklaim aturan slot yang belum disetujui.
- File kode dan dua dokumen berhasil diperbarui di branch kerja. Ini belum membuktikan konfigurasi slot server tersedia atau integrasi runtime berjalan.
- Belum ada kompilasi Unity, automated test run, Play Mode, deployment backend, APK, atau uji perangkat Android.


## 41. Validasi kontrak permintaan dan hasil pembelian Store Shop (ditambahkan 2026-12-27)

- `Assets/Scripts/Economy/NusantaraStoreContracts.cs` memperkuat DTO pembelian: request hanya membawa request ID dan item ID; tidak menerima account ID, harga, saldo, ownership, atau bonus dari client.
- `NusantaraStorePurchaseRequest.TryValidate` memeriksa format dan panjang identifier.
- `NusantaraStorePurchaseResult.TryValidate` memeriksa bentuk respons: hasil sukses memerlukan transaction ID, saldo nonnegatif, tanpa error, dan snapshot inventori yang valid; hasil ditolak memerlukan error code.
- Dokumentasi Store Shop dan acceptance checklist diperbarui untuk membedakan validasi bentuk data dari otoritas transaksi. Idempotency, autentikasi, pemeriksaan saldo, ownership, dan debit/grant atomik tetap wajib dilakukan backend.
- Perubahan tersimpan di branch kerja. Ini bukan implementasi wallet, backend purchase endpoint, Google Play Billing, atau bukti transaksi nyata.
- Belum ada kompilasi Unity, automated test run, Play Mode, backend deployment, APK, atau uji Android.


## 42. Kontrak wallet diamond berbasis sumber dan riwayat transaksi (ditambahkan 2026-12-27)

- File baru `Assets/Scripts/Economy/NusantaraDiamondWalletContracts.cs` menyediakan model snapshot wallet dua bucket: `purchasedDiamondBalance` dan `tournamentPrizeDiamondBalance`, dengan validasi saldo nonnegatif, revision, dan overflow saat menghitung total.
- Ledger transaksi membedakan sumber TopUp, hadiah turnamen, pembelian Store, dan transfer turnamen; arah credit/debit; bucket; jumlah positif; timestamp UTC; serta counterparty untuk transfer. Snapshot riwayat menolak transaction ID duplikat.
- Aturan produk: seluruh diamond dapat ditransfer antarpemain, baik yang berasal dari TopUp (bucket Purchased) maupun hadiah turnamen (bucket TournamentPrize). Kedua bucket dipisahkan untuk provenance/audit, bukan untuk membatasi transfer.
- Transfer dari kedua bucket wajib diproses backend secara atomik: debit pengirim dan kredit penerima dengan provenance sumber tetap tercatat, autentikasi, validasi penerima/jumlah, batas keamanan, dan idempotency. DTO client tidak menjadi otoritas saldo atau bukti transfer.
- Urutan pemakaian bucket saat Store purchase belum diputuskan. Kontrak hanya menandai pembelian sebagai debit; backend tidak boleh mengarang prioritas pemakaian sebelum keputusan produk dibuat.
- Dokumentasi Store Shop dan acceptance checklist diperbarui. Ini adalah kontrak/model data, bukan wallet database, endpoint, Google Play Billing, top-up fulfillment, transfer service/UI, atau anti-fraud production.
- Source dibuat pada commit `24367ebd59f96cdbdf7005ad68c14844ec61d4c2`; dokumentasi Store pada commit `0f22d35019c66f8d5112a8a085aa7e11060ad1db`; acceptance checklist pada commit `09236f12402522bf73714bfb083c4563590fc216`.
- Belum ada compile Unity, automated test run, Play Mode, backend deployment, transaksi Google Play, APK, atau pengujian Android.


## 43. Koreksi aturan transfer diamond — seluruh sumber dapat ditransfer (ditambahkan 2026-12-27)

- Klarifikasi terbaru dari pemilik proyek menegaskan bahwa **semua diamond dapat ditransfer antarpemain**, termasuk diamond hasil TopUp dan diamond hadiah turnamen. Aturan ini selaras dengan keputusan awal pada bagian 8 Master Project Bible.
- Pemisahan bucket `Purchased` dan `TournamentPrize` hanya untuk mencatat asal/provenance dan audit, bukan untuk membatasi kemampuan transfer.
- Validator `NusantaraDiamondTransaction` telah dikoreksi: transaksi `TournamentTransfer` dapat mempertahankan bucket asal Purchased maupun TournamentPrize, selama memiliki counterparty yang valid. Aturan TopUp sebagai credit Purchased dan hadiah turnamen sebagai credit TournamentPrize tetap berlaku.
- Store purchase tetap merupakan debit; prioritas bucket yang digunakan saat pembelian belum diputuskan dan tidak boleh dikarang.
- Dokumentasi Store Shop dan acceptance checklist dikoreksi agar pengujian mencakup transfer dari kedua bucket. Backend tetap wajib mengotorisasi serta memproses debit/kredit secara atomik dan idempoten.
- Source diperbarui pada commit `e76775f8626a29f7ee6b5382eaa5b2976890fbb8`; Store doc pada `d0961425fedcc47ce4ae3cd49879e83db8aff71d`; acceptance checklist pada `e593f9a899b8b4ccd61b0ac90d2ab741423983d6`.
- Perubahan belum dikompilasi atau diuji di Unity; backend transfer, UI, dan transaksi live belum tersedia.

## 44. Kontrak permintaan dan respons transfer diamond antarpemain (ditambahkan 2026-12-27)

- File baru `Assets/Scripts/Economy/NusantaraDiamondTransferContracts.cs` menambahkan DTO request dan result untuk alur transfer diamond.
- Request hanya membawa request ID, public player ID penerima, bucket provenance yang dipilih (Purchased atau TournamentPrize), dan jumlah positif. Sender/account ID, saldo, dan transaction ID tidak dapat ditentukan client; identitas pengirim harus berasal dari sesi autentikasi server.
- Kedua bucket diterima sebagai sumber transfer. Nama sumber ledger diselaraskan menjadi `PlayerTransfer = 3`, dengan alias `TournamentTransfer` untuk kompatibilitas nilai enum lama.
- Result memvalidasi bentuk respons: sukses wajib memiliki transaction ID dan snapshot wallet pengirim yang valid; penolakan wajib memiliki error code. Validasi DTO bukan autentikasi server dan bukan bukti transfer nyata.
- Backend masih wajib memvalidasi penerima, kebijakan transfer ke diri sendiri, saldo bucket terpilih, limit/risk, idempotency, serta debit pengirim dan kredit penerima dalam satu transaksi atomik dengan provenance tetap tercatat.
- Source dan dua dokumen acceptance/Store diperbarui pada branch kerja. Belum ada endpoint, database transaction, anti-fraud production, UI, automated test run, Unity compile, Play Mode, atau tes Android.


## 45. Kontrak layanan backend transfer diamond (ditambahkan 2026-12-27)

- Dokumen baru `Docs/DIAMOND_TRANSFER_BACKEND_SERVICE_CONTRACT.md` menetapkan rancangan provider-agnostic untuk layanan transfer tepercaya.
- Sender wajib ditentukan dari sesi autentikasi terverifikasi dan dipetakan ke internal `game_account_id`; recipient public player ID di-resolve server-side. Client tidak boleh menentukan sender, saldo, biaya, atau hasil transaksi.
- Idempotency disimpan bersama mutasi wallet. Kunci sama dan payload sama mengembalikan hasil lama; kunci sama dengan payload berbeda ditolak.
- Transfer harus menjadi satu transaksi database atomik: debit bucket asal pengirim, kredit bucket provenance yang sama ke penerima, dua ledger entry berpasangan, update revision, dan penyimpanan hasil idempotency. Kegagalan pada langkah mana pun harus rollback seluruh perubahan.
- Proteksi saldo negatif, overflow, concurrency, replay, deadlock, account restriction, rate limit, risk review, TLS, secret management, dan audit ditetapkan sebagai persyaratan backend.
- Aturan self-transfer, limit harian/per transaksi, biaya, retensi ledger/idempotency, provider database/hosting, dan proses dispute masih terbuka; tidak ada angka atau kebijakan yang dikarang.
- Acceptance checklist menambahkan skenario keamanan dan transaksi backend, tetapi seluruhnya berstatus desain/belum dijalankan.
- Dokumen ini bukan backend aktif, database, endpoint, deployment, atau bukti transfer live. Unity compile, Play Mode, dan Android test juga belum dilakukan.


## 46. Blueprint arsitektur backend dan urutan implementasi (ditambahkan 2026-12-27)

- Dokumen baru `Docs/BACKEND_ARCHITECTURE_BLUEPRINT.md` menyatukan batas kepercayaan client/API/backend, domain Identity, Profile, Wallet/Economy, Store/Inventory, Progression, Match Authority, Tournament, Leaderboard/History, Moderation/Risk, persistence, dan background processing.
- Bentuk awal yang diusulkan untuk dievaluasi adalah modular monolith dengan relational database dan worker kecil bila dibutuhkan, untuk menghindari kompleksitas microservices terlalu dini. Ini rekomendasi arsitektur, belum keputusan vendor atau deployment.
- Alur wallet read, transfer, Google Play TopUp, hadiah turnamen, dan finalisasi match/XP ditulis sebagai alur server-authoritative. Semua diamond tetap dapat ditransfer dan provenance Purchased/TournamentPrize dipertahankan.
- Blueprint menegaskan purchase token client bukan bukti pembayaran; receipt harus diverifikasi server-side dan fulfillment idempoten. Hadiah turnamen berasal dari award final tepercaya; XP/statistik kompetitif hanya dari match authority, bukan practice bot atau client.
- Urutan delivery: pemilihan provider/arsitektur; fondasi identity; persistence dan wallet read; mutasi economy; competitive authority; release hardening. Biaya kuota/overage, dukungan Android/Unity 6.3, region, dan migrasi harus diperiksa sebelum vendor dipilih.
- Acceptance checklist menambahkan Gate 0–5 dan skenario release-gate arsitektur. Dokumen ini tidak membuat backend runtime, database, endpoint, Billing, authoritative server, atau deployment.
- Belum ada Unity compile, Play Mode, automated backend test, APK, atau tes perangkat Android.


## 47. Evaluasi provider backend Gate 0 (27 Desember 2026)

- Dokumen baru `Docs/BACKEND_PROVIDER_EVALUATION_2026-12.md` membandingkan UGS, Microsoft PlayFab, Supabase, dan Firebase.
- Temuan penting: Unity Economy tidak menerima pendaftaran project baru sejak 8 September 2026; Unity Multiplay Hosting didepresiasi pada 2026 dan bukan pilihan hosting baru. Relay adalah konektivitas peer/listen-host, bukan dedicated authoritative server.
- UGS tetap relevan karena fondasi anonymous auth/room sudah ada. Cloud Code/Cloud Save dapat dievaluasi, tetapi jaminan transaksi wallet lintas akun belum dibuktikan hanya dengan write lock.
- PlayFab menjadi kandidat proof-of-concept backend game terintegrasi; biaya/region Asia dan migrasi identitas UGS harus diperiksa. Supabase menjadi kandidat database relasional untuk transaksi wallet, tetapi Free dapat pause setelah aktivitas rendah dan Pro tercantum mulai $25/bulan. Firebase Cloud Functions memerlukan Blaze dan billing account.
- Rekomendasi sementara: proof-of-concept tanpa uang sungguhan dan tanpa migrasi akun untuk membandingkan PlayFab dengan UGS + backend relasional. Tidak ada provider dipilih/disambungkan dan tidak ada billing/deployment.
- Gate 0 selesai pada tahap riset saja. Berikutnya audit UGS anonymous sign-in/session dan rencana proof-of-concept. Tidak ada Unity compile, server test, latency test, atau deployment yang diklaim.


## 48. Audit UGS anonymous identity dan room session — Gate 0.1 (27 Desember 2026)

- Audit source branch memeriksa package manifest, `NusantaraRoomService.cs`, token provider abstraction, authenticated profile transport, account-link UI state, dan kontrak identity/room.
- Package manifest menggunakan Unity Multiplayer Services 2.6.0. Room service membuat/join/leave sesi 10 pemain dan memakai anonymous sign-in melalui Unity Authentication.
- `TryValidateCurrentRoomStart` hanya preflight lokal. Tidak ditemukan otoritas server untuk roster lock, pemetaan participant ke internal account, atau keputusan match-start idempoten.
- `IPlayerAccessTokenProvider` dan wrapper authenticated profile transport tersedia sebagai abstraksi, tetapi audit tree tidak menemukan implementasi konkret token provider. `PlayerAccountLinkState` hanya state tampilan, bukan autentikasi.
- Anonymous Unity identity tidak boleh dianggap sebagai akun permanen/recoverable; internal `game_account_id` harus tetap dibuat dan dipetakan oleh backend setelah verifikasi token. Jangan migrasi identity atau membuat wallet baru secara diam-diam.
- Source memeriksa `AuthenticationService.Instance.IsSignedIn` sebelum `UnityServices.InitializeAsync()`. Ini dicatat sebagai urutan yang perlu diuji, bukan bug yang telah terbukti. Perubahan ditunda sampai ada reproduksi/compile/device test.
- Dokumen baru `Docs/UGS_ANONYMOUS_IDENTITY_AUDIT_GATE_0_1.md` mencatat bukti, risiko, keputusan, dan acceptance tests.
- Gate 0.1 selesai pada tahap audit source/dokumentasi. Belum ada perubahan source identity, provider permanen, linking/recovery, token verification backend, database, Unity compile, Play Mode, tes perangkat kedua/reinstall, deployment, atau APK.
- Berikutnya: siapkan POC identity adapter dan token verification dengan synthetic accounts; bandingkan PlayFab dan UGS + backend relasional tanpa menyentuh akun, saldo, atau pembayaran nyata.


## 49. Identity Adapter & Backend POC — Gate 0.2 (27 Desember 2026)

- Dokumen baru `Docs/IDENTITY_ADAPTER_POC_GATE_0_2.md` menetapkan POC perbandingan PlayFab dan UGS Authentication + relational backend dengan synthetic accounts.
- Kontrak memisahkan provider subject dari internal `game_account_id`; account mapping dibuat dan diverifikasi server-side, bukan dari player ID yang dikirim client.
- POC membatasi endpoint pada health check dan identitas pemanggil terverifikasi. Tidak mencakup account linking/recovery produksi, wallet, transfer, TopUp, tournament reward, atau mutasi akun.
- Matriks uji mencakup credential invalid/expired, issuer/audience/environment, spoofing request ID, race pada first sign-in, identity conflict, retry, outage, secret hygiene, dan pemisahan sandbox/production.
- Kandidat dibandingkan berdasarkan kompatibilitas Unity 6.3/Android, verifikasi token resmi, recovery, database/transaction path, region/latency, billing/overage, backup, dan beban operasional.
- Tidak ada provider dipilih, SDK ditambahkan, sandbox dibuat, server/database dideploy, credential diverifikasi, akun dimigrasikan, pembayaran dilakukan, atau Unity/Android test dijalankan.
- Gate 0.2 masih tahap spesifikasi. POC baru dapat dinyatakan lulus setelah synthetic-account test benar-benar dijalankan dan hasilnya dicatat. Persetujuan pemilik proyek tetap diperlukan sebelum provider dipilih atau akun produksi disentuh.


## 50. Backend Identity Sandbox Preparation — Gate 0.3 (27 Desember 2026)

- Dokumen baru Docs/BACKEND_IDENTITY_SANDBOX_PREPARATION_GATE_0_3.md mencatat pemisahan local/sandbox/production, kebijakan secret, model identity mapping, synthetic fixtures, bukti evaluasi provider, dan exit criteria.
- Audit repository menemukan Packages/manifest.json dengan Multiplayer Services 2.6.0, tetapi Packages/packages-lock.json tidak ditemukan pada tree branch yang diperiksa. Versi resolved/transitif belum dapat dipastikan.
- .gitignore diperkuat untuk mengabaikan file environment lokal, direktori secret, credential/service-account JSON, dan private key/certificate containers. Ignore rules bukan pengganti secret scanning dan revocation.
- Gate ini hanya persiapan dokumen dan hygiene repository. Tidak ada provider/sandbox/cloud project, secret, database, endpoint, deployment, pembayaran, atau akun pemain yang dibuat/diubah.
- Gate 0.2 POC tetap belum dijalankan dan belum lulus. Langkah berikutnya adalah verifikasi resmi metode token validation dan kebutuhan biaya/region untuk kandidat, kemudian meminta persetujuan sebelum membuat sandbox.


## 51. Backend Identity Technical Verification — Gate 0.4 (27 Desember 2026)

- Dokumen baru Docs/BACKEND_IDENTITY_TECHNICAL_VERIFICATION_GATE_0_4.md mencatat hasil verifikasi dokumentasi resmi UGS Authentication dan PlayFab.
- UGS ID token adalah JWT. Dokumentasi resmi Unity menyediakan JWKS endpoint dan langkah verifikasi signature serta claim exp, nbf, issuer, dan project_id. Ini membuat UGS Auth + relational backend kandidat POC pertama yang paling kecil gangguannya terhadap source identity existing; bukan keputusan provider final.
- PlayFab menyediakan Server AuthenticateSessionTicket dengan Title Secret Key yang wajib berada di server. Respons dapat memuat PII. Evaluation Mode membatasi 1.000 lifetime unique accounts dan tidak menyediakan Multiplayer Servers; MPS memerlukan usage-based billing.
- UGS anonymous identity tetap tidak portable/pulih jika session token hilang sebelum account ditautkan ke metode recovery.
- Audit tree masih tidak menemukan Packages/packages-lock.json. Versi resolved dependency dan kompatibilitas SDK belum terbukti.
- Gate 0.4 hanya verifikasi dokumentasi. Belum ada verifier, sandbox, provider, backend, database, deployment, synthetic account test, Unity compile, atau Android test.


## 52. UGS ID Token Verifier Contract — Gate 0.5 (27 Desember 2026)

- Dokumen baru Docs/UGS_ID_TOKEN_VERIFIER_CONTRACT_GATE_0_5.md menetapkan batas kepercayaan client/server, verifikasi signature JWT dengan JWKS resmi Unity, cache dan rotasi key, fail-closed saat JWKS tidak tersedia, validasi claims, mapping account transaksional, error categories, abuse controls, dan test matrix.
- Nilai algorithm allowlist, cache TTL, clock skew, serta claim audience tidak ditebak; semuanya harus diverifikasi kembali terhadap token profile resmi dan library terpilih sebelum coding.
- Backend harus menurunkan provider subject dari token yang sudah terverifikasi. Client tidak boleh memilih game_account_id. Identity verifier tidak diberi kewenangan mengubah diamond, wallet, XP, inventory, atau hadiah turnamen.
- Gate 0.5 adalah security contract/design only. Tidak ada verifier, endpoint, sandbox, backend deployment, provider selection final, atau automated tests.
- Implementasi tetap menunggu verifikasi token profile terkini, Unity 6.3 resolved package/API, pilihan runtime/database/hosting, dan tinjauan biaya.


## 53. Account Linking & Recovery Security — Gate 0.6 (27 Desember 2026)

- Dokumen baru Docs/ACCOUNT_LINKING_RECOVERY_SECURITY_GATE_0_6.md merinci state machine keamanan akun, challenge linking sekali pakai, login perangkat baru, unlink dengan step-up authentication, recovery case, batas bukti dukungan, notifikasi, privasi, dan acceptance test.
- Linking wajib mempertahankan game_account_id yang sama serta seluruh profil, campaign, pangkat, inventory, entitlement, statistik, histori, dan kepemilikan wallet. Tidak boleh ada auto-merge atau pemindahan saldo.
- Akun guest tidak boleh dijanjikan dapat dipulihkan lintas perangkat sebelum linking/recovery diuji end-to-end.
- Operasi bernilai (TopUp, transfer diamond, paid tournament, prize claim, identity rebind, dan reward kompetitif) tetap terkunci sampai autentikasi, otorisasi backend, linking/recovery, dan kontrol abuse lulus pengujian.
- Keputusan diamond tetap: bucket Purchased/TopUp dan TournamentPrize disimpan terpisah untuk audit, tetapi keduanya dapat ditransfer antarpemain. Proses recovery tidak mengubah saldo maupun provenance.
- Gate 0.6 hanya security policy dan acceptance design. Belum ada UI, endpoint, database, support operation, backend, synthetic E2E test, Unity compile, atau Android test.


## 54. Player Session Lifecycle Security — Gate 0.7 (27 Desember 2026)

- Dokumen baru `Docs/PLAYER_SESSION_LIFECYCLE_SECURITY_GATE_0_7.md` menetapkan kontrak login, renewal, expiry, logout, revocation, kontrol multi-perangkat, reconnect room/match, logging, dan acceptance tests.
- `game_account_id` tetap menjadi kunci pemilik data. Session ID, Unity Player ID, device record, room participant ID, dan player tag tidak boleh dipertukarkan.
- Logout perangkat dan logout semua perangkat harus menjadi operasi server-authoritative, idempotent, dan tidak menghapus data akun.
- Reconnect harus memulihkan peserta yang sama setelah autentikasi ulang; tidak boleh membuat roster, combatant, statistik, entry turnamen, atau wallet duplikat.
- Session lifecycle tidak berwenang mengubah diamond, XP, inventory, entitlement, atau hasil pertandingan.
- Aturan diamond tetap: Purchased/TopUp dan TournamentPrize dicatat terpisah, tetapi keduanya dapat ditransfer antarpemain.
- Gate 0.7 masih kontrak desain. Belum ada session backend/store/API, global logout, device manager UI, secure credential storage, provider adapter, reconnect authority, atau tes Android.


## 55. Match Integrity & Anti-Cheat Security — Gate 0.8 (27 Desember 2026)

- Dokumen baru `Docs/MATCH_INTEGRITY_ANTI_CHEAT_SECURITY_GATE_0_8.md` menetapkan trust boundary match, state machine pertandingan, roster 5v5, validasi combat, event ledger, finalisasi hasil, deteksi kecurangan, penanganan disconnect/dispute, dan integrasi hadiah turnamen.
- Hanya match authority tepercaya yang boleh menentukan posisi valid, damage, eliminasi, K/D/A, skor, pemenang, waktu pertandingan, dan hasil final.
- Roster wajib berisi 10 akun unik dan tepat 5 GARUDA serta 5 RAJAWALI. Klien tidak boleh memilih tim atau mengunci roster.
- Hasil lokal, greybox, dan bot latihan tidak boleh memberi XP, rank, leaderboard, atau hadiah kompetitif.
- Hasil match final harus idempotent agar pengiriman ulang tidak menggandakan statistik, XP, leaderboard, atau hadiah.
- Match biasa tidak memberi diamond. Hadiah turnamen harus berasal dari award final tepercaya.
- Aturan diamond tetap: Purchased/TopUp dan TournamentPrize dicatat terpisah untuk audit, tetapi keduanya dapat ditransfer antarpemain.
- Gate 0.8 adalah desain dan acceptance contract. Dedicated server, authoritative combat, anti-cheat runtime, settlement turnamen, dan pengujian online belum diimplementasikan.


## 56. Tournament Integrity & Prize Protection — Gate 0.9 (27 Desember 2026)

- Dokumen baru `Docs/TOURNAMENT_INTEGRITY_PRIZE_PROTECTION_GATE_0_9.md` menetapkan lifecycle turnamen, publikasi aturan, eligibility, pendaftaran, roster lock, bracket, hasil, placement, MVP, masa sanggah, sengketa, dan settlement hadiah.
- Turnamen Reguler tetap memiliki rencana biaya Rp5.000 per pemain; Guild War Rp25.000 per guild/tim. Angka tersebut adalah rancangan produk, bukan pembayaran aktif.
- Hadiah podium berupa Diamond Turnamen yang jumlahnya harus diumumkan sebelum pendaftaran. Anggaran hadiah berasal dari alokasi operator, bukan janji pembagian otomatis biaya pendaftaran.
- Hasil turnamen hanya berasal dari match authority Gate 0.8. Tournament service tidak boleh mengubah wallet langsung.
- Hadiah dikirim setelah hasil final dan masa sanggah selesai, menggunakan award ID unik dan idempotency ke wallet pada bucket TournamentPrize.
- Aturan diamond tetap: Purchased/TopUp dan TournamentPrize dicatat terpisah untuk audit, tetapi keduanya dapat ditransfer antarpemain dengan provenance terjaga.
- Paid tournament/entry fee tidak boleh diaktifkan sebelum pemeriksaan tertulis kebijakan Google Play, penyedia pembayaran, dan hukum Indonesia.
- Gate 0.9 masih desain. Backend turnamen, bracket, UI/admin, pembayaran, award settlement, dan tes end-to-end belum ada.


## 57. Backend Economy & Wallet Implementation Blueprint — Gate 1.0 (27 Desember 2026)

- Dokumen baru: `Docs/BACKEND_ECONOMY_WALLET_IMPLEMENTATION_BLUEPRINT_GATE_1_0.md`.
- Audit branch menemukan wallet DTO/service/interface, SQL draft `Backend/postgres/001_wallet_schema.sql`, OpenAPI draft, security test plan, dan Unity client integration plan.
- Temuan penting: SQL 001 saat ini transfer-only; belum memodelkan lengkap TopUp receipt, tournament award, store debit/grant, refund/chargeback reversal, dan admin adjustment.
- Vocabulary bucket lama TopUp/TournamentReward dan kontrak lain Purchased/TournamentPrize harus dipetakan secara canonical sebelum API/DB diimplementasikan.
- Gate 1.0 menetapkan alur server authoritative untuk Google Play receipt verification, transfer, store purchase + inventory grant, tournament prize, ledger immutable, idempotency, reconciliation, outbox, security, dan staged sandbox gates.
- Aturan produk tidak berubah: kedua bucket bisa ditransfer antarpemain dan provenance tetap dipertahankan; match biasa tidak memberi diamond.
- Harga Rp5.000 = 50 diamond, entry fee turnamen, store pricing, spending priority, transfer limits, provider, dan hosting tetap keputusan terbuka; jangan dianggap aktif.
- Status: blueprint dan audit repository saja. Backend/database deployment, migration apply, wallet API, HTTP transport, Google Play Billing, store transaction, tournament award endpoint, sandbox tests, Unity compile, dan Android tests belum dilakukan.


## 58. Database Schema & Ledger Canonicalization — Gate 1.1 (27 Desember 2026)

- Dokumen baru `Docs/DATABASE_SCHEMA_LEDGER_CANONICALIZATION_GATE_1_1.md`.
- SQL draft additive baru `Backend/postgres/002_economy_canonical_ledger_schema.sql`; migration 001 sengaja tidak diubah.
- Vocabulary DB canonical: `top_up` = legacy `TopUp/Purchased`; `tournament_reward` = legacy `TournamentReward/TournamentPrize`. Mapping wajib eksplisit di API boundary.
- Schema draft mengusulkan transaction envelope/idempotency, balance projection, immutable ledger entries, verified purchase registry, tournament award inbox, store orders, dan transactional outbox.
- Ledger operation matrix mencakup TopUp credit, tournament reward credit, transfer same-bucket debit/credit, store debit + inventory grant, refund/chargeback reversal, dan admin adjustment dengan otorisasi khusus.
- Kedua bucket tetap transferable; provenance tidak berubah ketika transfer.
- Migration 002 adalah DDL proposal dan belum dieksekusi, diuji sintaks, direview terhadap provider, atau di-deploy. Tidak ada backend/API/worker yang dibuat.
- Keputusan seperti spending priority, limits/cooldowns, product IDs/harga, refund treatment, dan provider tetap terbuka.


## 59. Wallet Backend Transaction Engine Design — Gate 1.2 (27 Desember 2026)

- Dokumen baru `Docs/WALLET_BACKEND_TRANSACTION_ENGINE_GATE_1_2.md`.
- Menetapkan atomic transfer algorithm, actor-scoped idempotency, canonical payload hash, deterministic row-lock order, overflow checks, full transaction rollback, bounded whole-transaction retry, outbox behavior, dan reconciliation.
- Memisahkan authority: identity mengautentikasi, Billing memverifikasi purchase, Tournament memverifikasi award, Wallet satu-satunya yang mem-posting ledger.
- TopUp dan TournamentReward tetap dua bucket terpisah dan keduanya transferable dengan bucket asal yang sama pada debit/kredit.
- TopUp outage tidak menghasilkan saldo spendable sementara; award turnamen harus final dan dispute selesai; store debit/grant harus atomic atau punya saga/recovery yang terdokumentasi.
- Tidak ada prosedur SQL, backend API, provider adapter, worker, database deployment, atau tes yang dibuat/dijalankan pada Gate 1.2. Semua acceptance concurrency/failure-injection masih NOT RUN.


## 60. Wallet API & Identity Integration Design — Gate 1.3 (27 Desember 2026)

- Dokumen baru `Docs/WALLET_API_IDENTITY_INTEGRATION_GATE_1_3.md`.
- Menetapkan endpoint konseptual `GET /v1/me`, `GET /v1/wallet`, riwayat transaksi terpaginasikan, transfer, dan status transfer.
- Wallet owner selalu diturunkan server dari sesi terverifikasi dan pemetaan provider subject ke internal game account. Client tidak boleh menentukan sender/account ID.
- Token diverifikasi signature, issuer, audience, expiry, project/environment dan status sesi sesuai profil provider resmi yang dipilih; provider belum final dan profil wajib diverifikasi ulang sebelum implementasi.
- Tidak ada endpoint publik untuk mint/credit TopUp atau TournamentReward. TopUp harus diverifikasi Google Play server-side; reward harus berasal dari tournament authority yang terautentikasi dan final.
- Unity nantinya menghubungkan `IPlayerAccessTokenProvider` dan `IDiamondWalletTransport`; keduanya masih abstraksi, belum ada adapter token atau HTTP transport.
- Kedua bucket diamond tetap dapat ditransfer dan provenance dipertahankan. History/cursor dan status transfer dibatasi ke akun yang berhak.
- Gate 1.3 dokumentasi saja: tidak ada backend API, verifier, provider adapter, database live, Unity compile, atau tes integrasi.


## 61. Google Play TopUp Verification & Diamond Fulfillment — Gate 1.4 (27 Desember 2026)

- Dokumen baru `Docs/GOOGLE_PLAY_TOPUP_VERIFICATION_FULFILLMENT_GATE_1_4.md`.
- Desain mengharuskan server memverifikasi purchase token melalui Google Play Developer API sebelum TopUp credit. Client callback, screenshot, order ID, dan klaim client bukan bukti pembayaran.
- Pembelian `PENDING`/canceled/invalid tidak boleh memberi diamond. Diamond pack adalah consumable; konsumsi/acknowledgement dilakukan melalui API resmi yang sesuai setelah fulfillment berhasil, dengan pemeriksaan state dan retry tanpa credit ganda.
- Purchase token menjadi identitas unik fulfillment; order ID saja tidak cukup. Token dilindungi, account binding tidak boleh berpindah otomatis, dan satu token tidak dapat mengkredit dua akun.
- RTDN hanya sinyal untuk mengambil status otoritatif dari Google; voided/refund reconciliation dan compensating ledger workflow wajib.
- Refund/chargeback setelah diamond ditransfer atau dibelanjakan memerlukan kebijakan recovery yang disetujui; tidak boleh menghapus history, membuat saldo negatif diam-diam, atau memotong saldo pemain lain tanpa aturan resmi.
- Kedua bucket diamond tetap transferable dengan provenance dipertahankan.
- Harga, product IDs, jumlah diamond, bundle, dan kebijakan refund/recovery belum ditetapkan.
- Gate 1.4 desain saja: Play Console, Billing Library, service account, backend verifier, RTDN worker, database live, pembelian uji, Unity compile, dan Android tests belum dilakukan.


## 62. Tournament Reward Verification & Diamond Distribution — Gate 1.5 (27 Desember 2026)

- Dokumen baru `Docs/TOURNAMENT_REWARD_VERIFICATION_DISTRIBUTION_GATE_1_5.md`.
- Tournament service hanya boleh mengeluarkan award instruction setelah turnamen FINALIZED, roster/match authority tervalidasi, masa sanggah selesai, dan approval sesuai policy.
- Wallet adalah satu-satunya service yang mengkreditkan diamond. Award harus terautentikasi antarlayanan, idempotent, dan atomik.
- Bucket award wajib `tournament_reward` (legacy TournamentPrize); service turnamen tidak dapat mengkredit `top_up` atau mengubah ledger secara langsung.
- Receipt settlement dikembalikan hanya setelah commit. Timeout/retry memakai award ID dan idempotency key yang sama.
- Sengketa, koreksi hasil, reversal, dan hadiah yang sudah ditransfer/dibelanjakan memerlukan workflow audit dan recovery policy; history tidak dihapus dan saldo tidak dibuat negatif diam-diam.
- Kedua bucket diamond tetap transferable dengan provenance dipertahankan. Match biasa tidak memberi diamond.
- Nominal podium/MVP, masa sanggah, format bukti/signature, dan recovery policy belum ditetapkan.
- Gate 1.5 desain saja: tournament service, award endpoint, signer, database constraints, outbox/inbox worker, tests, Unity/Android integration belum dibuat/dijalankan.


## 63. Store Purchase & Inventory Fulfillment — Gate 1.6 (27 Desember 2026)

- Dokumen baru `Docs/STORE_PURCHASE_INVENTORY_FULFILLMENT_GATE_1_6.md`.
- Store/catalog service adalah sumber kebenaran harga, revision, ketersediaan, tipe item, kategori, dan efek atribut. Client hanya mengirim purchase intent dengan item ID dan idempotency key.
- Purchase memerlukan autentikasi server; account, harga, saldo, bucket, ownership, dan bonus tidak dipercaya dari client.
- Debit diamond, order, permanent ownership grant, balance projection, status posted, dan outbox harus atomic atau memakai workflow recoverable yang tidak menampilkan ownership sebelum grant terkonfirmasi.
- Retry dengan key/payload sama mengembalikan receipt asli; key sama dengan payload berbeda ditolak. Concurrent purchase tidak boleh double debit/grant atau overspend.
- Inventory tetap memisahkan cosmetic asset IDs, permanent store item IDs, dan weapon entitlements (trial/permanent).
- Item store non-transferable sesuai aturan saat ini.
- Kedua bucket diamond tetap transferable. Prioritas spending antara `top_up` dan `tournament_reward` belum diputuskan; pembelian tidak boleh diam-diam memilih bucket sebelum aturan disetujui.
- Batas atribut tetap maksimum 5% per atribut per item; bonus antar-item kompatibel dapat stack tanpa cap gabungan 5%. Formula, rounding, baseline, total cap, dan slot conflicts belum disetujui; attribute equipment belum boleh memengaruhi gameplay kompetitif sebelum server formula disahkan.
- Refund/revocation, item sudah dipakai, serta recovery policy belum diputuskan.
- Gate 1.6 desain saja: catalog/purchase API, database ownership, transaction engine, outbox worker, reconciliation, store UI, live purchase, tests, Unity/Android validation belum dibuat/dijalankan.


## 64. Player Inventory, Loadout & Character Attribute Runtime Integration — Gate 1.7 (27 Desember 2026)

- Dokumen baru `Docs/PLAYER_LOADOUT_ATTRIBUTE_RUNTIME_INTEGRATION_GATE_1_7.md`.
- Audit sumber yang sudah ada: `NusantaraPlayerInventorySnapshot`, `NusantaraCosmeticLoadout`, `NusantaraAttributeEquipmentLoadout`, `NusantaraAttributeBonus`, `NusantaraAttributeLoadoutResolver`, dan `NusantaraStoreContracts`.
- Source tersebut merupakan validasi/resolver sisi client. Belum menjadi backend authority, equip API, match snapshot replication, atau runtime stat application.
- Backend harus mengikat identitas akun terautentikasi dengan inventory/catalog/loadout/balance revisions. Match authority mengunci equipment snapshot immutable pada awal match.
- Equip/unequip adalah intent server-validated, revision-checked, idempotent. Client hanya memperbarui visual setelah konfirmasi.
- Jika formula disetujui nanti, satu trusted runtime calculator menerapkan atribut sekali dan dipakai konsisten oleh health, movement, sprint, dan weapon systems.
- Respawn/reconnect/scene reload/weapon swap tidak boleh menerapkan bonus berulang. Cosmetic dapat ditampilkan setelah ownership dikonfirmasi; AttributeEquipment tetap tidak aktif untuk stat kompetitif sampai formula, balance, runtime authority dan fairness policy disetujui.
- Audit menemukan batas teknis berbeda: 500 equipped IDs, 64 aggregate bonus records, 8 bonus/item, 1.000 catalog entries. Itu bukan jumlah slot produk. Maksimum item/bonus perlu disetujui dan validasi awal diselaraskan.
- Gate 1.7 desain/integration contract saja. Backend, runtime adapter, multiplayer replication, compile, Play Mode, dan Android tests belum dibuat/dijalankan.


## 65. Player Profile, Match Statistics & Leaderboard Integration — Gate 1.8 (27 Desember 2026)

- Dokumen baru `Docs/PLAYER_PROFILE_MATCH_STATS_LEADERBOARD_INTEGRATION_GATE_1_8.md`.
- Audit source membuktikan DTO/read model yang sudah ada: `PlayerProfile`, `PlayerCareerStatistics`, `PlayerProfileSummary`, `PlayerMatchHistoryEntry`, `PlayerLeaderboardEntry`, `PlayerProfileService`, dan `AuthenticatedPlayerProfileTransport`.
- Source tersebut adalah read models dan transport abstraction client. Belum membuktikan provider token adapter, backend verifier/API, database, match result ingestion, atau leaderboard calculator.
- Hanya participant result dari Match Authority yang finalized dan tervalidasi dapat memengaruhi K/D/A, career, season, history, XP, atau leaderboard. Practice lokal/bot dan client-submitted result dikecualikan.
- Event finalization dan aggregate update harus idempotent, transactional, roster-bound, immutable/auditable, dan menggunakan deduplicated outbox.
- Career dan season aggregates terpisah. Kebijakan abandoned/forfeit/disconnect belum ditentukan. Tidak ada formula MMR/rating, rank tier, season duration, atau tie-break yang dikarang.
- Leaderboard harus punya board definition, metric, eligibility, algorithm version, tie-break, snapshot/cursor yang stabil.
- Public profile/history/leaderboard tidak boleh membocorkan internal account ID, provider subject, token, device/IP, recovery evidence, wallet ledger, atau payment identifiers.
- Tournament profile placement/MVP harus berasal dari finalized Tournament service setelah dispute selesai; diamond settlement tetap operasi Wallet terpisah.
- Gate 1.8 dokumentasi saja; backend API, database, event consumer, leaderboard calculator, UI, tests, Unity/Android validation belum dibuat/dijalankan.


## 66. Achievement, Mission & Reward Integrity — Gate 1.9 (27 Desember 2026)

- Dokumen baru `Docs/ACHIEVEMENT_MISSION_REWARD_INTEGRITY_GATE_1_9.md`.
- Misi/achievement hanya menerima event dari authority terpercaya dan aktivitas yang telah finalized. Client counters, latihan lokal, bot, greybox/debug, dan local save bukan sumber reward.
- Progres harian/mingguan memakai waktu UTC server dan definisi cycle berversi. Durasi, timezone, reset, jumlah misi, objective, dan reward belum ditentukan.
- Claim harus server-derived, revision-checked, idempotent, transactional/durable, dan memiliki receipt. Retry tidak boleh menggandakan hadiah.
- XP hanya melalui Progression authority. Sumber/nilai XP, threshold 21 tier, dan lima commendation conditions tetap belum disetujui.
- Item Store, cosmetic, dan weapon entitlement diberikan oleh authority masing-masing, tidak melalui client.
- Wallet saat ini tidak memiliki source MissionReward. Hadiah diamond dari misi/achievement diblokir sampai ada keputusan produk dan desain ledger/API baru. Jangan memakai TournamentPrize sebagai jalan pintas.
- Diamond TopUp dan hadiah turnamen tetap transferable dengan provenance tercatat. Match biasa tetap tidak memberi diamond.
- Gate 1.9 dokumentasi saja; mission catalog, backend consumer, claim API, reward adapter, UI, tests, deployment, Unity/Android validation belum dibuat/dijalankan.


## 67. Player Notification, Inbox & Reward Delivery Integration — Gate 2.0 (27 Desember 2026)

- Dokumen baru `Docs/PLAYER_NOTIFICATION_INBOX_REWARD_DELIVERY_GATE_2_0.md`.
- Notifikasi adalah kanal pemberitahuan, bukan bukti hasil match, pembelian, saldo, klaim misi, atau kepemilikan item. Domain asal tetap menjadi satu-satunya authority.
- Inbox dibuat server untuk akun hasil resolusi sesi terautentikasi; client tidak memilih penerima, membuat notifikasi otoritatif, atau membaca inbox akun lain.
- Event hanya berasal dari service tepercaya; inbox dan delivery outbox harus atomic, idempotent, deduplicated, serta memiliki retry/dead-letter dan audit.
- Push payload dibatasi pada metadata routing non-sensitif. Push token harus terikat instalasi/akun, direvokasi saat logout/account switch, dan tidak diekspos atau dicatat dalam log.
- Klik notifikasi/deep link/read receipt tidak boleh mengkredit diamond, memberi item, XP, statistik atau menyelesaikan misi. Status hadiah harus dibaca ulang dari authority pemilik domain.
- Tournament reward tetap memerlukan award FINALIZED dan Wallet settlement; TopUp tetap memerlukan verifikasi Google Play; Store/XP/mission grants berasal dari authority masing-masing.
- Mission/achievement diamond reward tetap diblokir karena source MissionReward belum disetujui. Diamond TopUp dan tournament reward tetap transferable dengan provenance; match biasa tidak memberi diamond.
- Kategori notifikasi, provider push, retention, quiet hours, consent, dan kebijakan mandatory/optional masih keputusan terbuka.
- Gate 2.0 adalah kontrak desain saja. Database/API, worker, provider adapter, UI inbox, push configuration, tests, deployment, Unity/Android validation belum dibuat/dijalankan.


## 68. Friends, Social Presence, Block & Report Integration — Gate 2.1 (27 Desember 2026)

- Dokumen baru `Docs/FRIENDS_SOCIAL_PRESENCE_BLOCK_REPORT_GATE_2_1.md`.
- Semua operasi sosial memerlukan sesi terverifikasi dan account resolution server; public player ID hanya lookup/display key, bukan bukti otorisasi.
- Friend request dan friendship memakai canonical relationship, state transition transactional, revision check dan deduplication. Limit, cooldown, maximum friends dan discoverability masih keputusan produk.
- Presence berasal dari session/heartbeat dan expiry server; client/device clock tidak berwenang. Visibility states/default belum diputuskan.
- Party/room invitation harus server-authorized, recipient-scoped, expired/replay-safe dan revalidate block, privacy, room capacity serta match/tournament eligibility saat accept.
- Block precedence mengalahkan friendship/invitation; request/invite pending harus invalidated. Unblock tidak otomatis memulihkan friendship atau undangan lama. Efek detail pada chat/voice/history/tournament masih perlu keputusan produk.
- Player report adalah sinyal moderasi, bukan bukti otomatis atau auto-ban. Evidence server-side dibatasi akses, laporan deduplicated, review role-scoped, audit dan appeal policy wajib.
- Gate 2.0 notification hanya menyampaikan status sosial yang diizinkan; notifikasi tidak memberi reward atau membuka data privat.
- Gate 2.1 desain saja. Social API/database, presence service, moderation console, UI, abuse controls, tests, deployment, Unity/Android validation belum dibuat/dijalankan.


## 69. Chat System, Text Moderation & Communication Safety — Gate 2.2 (27 Desember 2026)

- Dokumen baru `Docs/CHAT_SYSTEM_TEXT_MODERATION_COMMUNICATION_SAFETY_GATE_2_2.md`.
- Channel kandidat: DM antarteman, party/room, team GARUDA/RAJAWALI, match, dan system message tepercaya. Urutan peluncuran dan kebijakan DM belum disetujui.
- Sender dan membership ditentukan server dari sesi terverifikasi; client tidak dapat spoof sender, team, moderator, system identity atau channel access.
- Akses team chat hanya dari locked authoritative roster. Client HUD/team label bukan bukti membership.
- Gate 2.1 block/privacy harus ditegakkan server-side pada channel yang disetujui; conversation ID lama/replay/reconnect tidak boleh bypass.
- Moderasi harus menangani spam, harassment, threats, hate, scams, malicious links dan personal-data exposure dengan policy berversi, review dan appeal. Filter kata kunci saja tidak cukup.
- Report merujuk immutable message/evidence server-side; report count bukan bukti otomatis dan tidak memicu irreversible ban otomatis.
- Realtime transport/provider, channel launch order, DM policy, retention, edit/delete, attachment, moderation thresholds dan sanction duration masih terbuka.
- Chat outage tidak boleh memengaruhi match authority, wallet, progression, inventory atau tournament settlement.
- Gate 2.2 desain saja. Chat database/API, realtime transport, UI, moderation service/console, tests, deployment, Unity/Android validation belum dibuat/dijalankan.


## 70. Voice Chat, Audio Safety & Push-to-Talk Integration — Gate 2.3 (27 Desember 2026)

- Dokumen baru `Docs/VOICE_CHAT_AUDIO_SAFETY_PUSH_TO_TALK_GATE_2_3.md`.
- Kandidat voice channel: party/room, private room, team GARUDA/RAJAWALI berdasarkan locked authoritative roster, dan lobby hanya setelah keputusan produk.
- Join/publish/subscribe memerlukan sesi terverifikasi dan credential server-issued yang singkat, channel-scoped, serta dapat direvokasi. Client tidak memilih identitas, tim atau roster.
- Push-to-talk harus berhenti aman saat release, touch cancel, focus loss, app background/interruption, disconnect, channel exit dan match end. Mute lokal bukan pengganti server authorization.
- Android microphone permission diminta secara kontekstual; denial/revocation tidak boleh memblokir gameplay atau text chat.
- Recording, transcription dan voice analysis tetap off secara default; fitur tersebut memerlukan gate consent/privacy/legal tersendiri.
- Gate 2.1 block/report, Gate 2.2 communication moderation, Gate 2.0 notification privacy dan Gate 0.8 match authority menjadi dependency.
- Provider, channel launch order, open-mic/PTT default, retention, audio quality targets, moderation evidence dan biaya masih keputusan terbuka.
- Gate 2.3 desain saja. Voice provider/backend, token broker, Android UI, moderation workflow, tests, deployment, Unity/Android validation belum dibuat/dijalankan.


## 71. Party, Squad & Team Invitation Lifecycle — Gate 2.4 (27 Desember 2026)

- Dokumen baru `Docs/PARTY_SQUAD_TEAM_INVITATION_LIFECYCLE_GATE_2_4.md`.
- Party adalah grouping pra-match, bukan Match Team atau roster GARUDA/RAJAWALI. Party service mengelola membership/leader/invitation; Matchmaking mengelola queue; Match Authority menetapkan roster 5v5 final.
- Membership canonical, revisioned dan transactional; client tidak dapat spoof leader, member list, capacity, ready state atau faction.
- Invitation recipient-scoped, expiring, single-use dan replay-safe; accept revalidates block/privacy Gate 2.1, eligibility, capacity, inviter authority dan lifecycle.
- Queue ticket terikat party membership revision dan idempotency; party mutation/cancel harus direkonsiliasi agar tidak ada ghost ticket/duplicate allocation.
- Match Authority tetap satu-satunya penentu 10 pemain unik dan 5v5 faction roster. Party split/keep-together policy belum diputuskan.
- Capacity, leader succession, invite expiry, queue freeze/cancel, privacy defaults dan matchmaking policy masih keputusan terbuka; jangan mengarang angka atau algoritma.
- Gate 2.4 desain saja. Party service/API, UI, matchmaking/room integration, tests, deployment, Unity/Android validation belum dibuat/dijalankan.


## 72. Matchmaking Queue, Quick Match & Private Room Integration — Gate 2.5 (27 Desember 2026)

- Dokumen baru `Docs/MATCHMAKING_QUICK_MATCH_PRIVATE_ROOM_GATE_2_5.md`.
- Matchmaking Authority mengelola admission, queue ticket, pencarian kandidat dan allocation; Party service tetap memiliki membership; Room Authority memiliki private room; Match Authority tetap mengunci roster pertandingan.
- Queue ticket server-owned, idempotent, terikat akun, playlist dan party membership revision. Cancel adalah request yang harus direkonsiliasi dengan allocation; reconnect membaca ticket yang sama.
- Standard online 5v5 memerlukan tepat 10 pemain unik dan 5 pemain per faksi melalui Match Authority. Tidak boleh mengisi bot secara diam-diam ke playlist 5v5 standar.
- Private room terpisah dari Quick Match; room code bukan otorisasi tunggal. Join/setting/start harus divalidasi Room Authority dan Match Authority.
- MMR, balancing, region/latency, party split, queue timeout, room capacity/code, hosting provider dan bot-fill tetap keputusan terbuka.
- Gate 2.5 desain saja. Queue backend, room service, authoritative hosting, UI, tests, deployment dan Unity/Android validation belum dibuat/dijalankan.


## 73. Dedicated Match Server, Network Architecture & Real-Time Combat Authority — Gate 2.6 (27 Desember 2026)

- Dokumen baru `Docs/DEDICATED_MATCH_SERVER_NETWORK_COMBAT_AUTHORITY_GATE_2_6.md`.
- Server dedicated authoritative menjadi sumber kebenaran untuk simulasi, movement, collision, weapon state, ammo/reload, hit, damage, death, respawn, score dan match clock. Client hanya mengirim intent/input; prediction/interpolation hanya teknik presentasi.
- Matchmaking (Gate 2.5) mengalokasikan kandidat; Match Authority (Gate 0.8) mengunci roster dan finalisasi; Dedicated Match Server menjalankan simulasi real-time. Relay atau peer/listen-host saja bukan dedicated authoritative simulation.
- Input sequence, server time, bounded simulation, server-side hit validation, replication, reconnect dan event ledger harus aman dari replay/tampering.
- Hasil hanya dipercaya setelah server-authenticated event stream divalidasi Match Authority. XP, leaderboard, achievement dan tournament tidak menerima hasil client.
- Equipment snapshot harus tervalidasi server. AttributeEquipment tetap nonaktif untuk competitive stats sampai Gate 1.7 formula, balance, runtime dan fairness disetujui.
- Hosting provider, tick rate, weapon/damage values, lag compensation, latency targets, reconnect grace, cost dan server topology masih keputusan terbuka.
- Gate 2.6 desain arsitektur/keamanan saja. Dedicated server build, provider, real-time transport, combat runtime, deployment, load tests, Unity/Android validation belum dibuat/dijalankan.

## 74. Server Deployment Pipeline, Build Automation & Infrastructure Cost Control — Gate 2.7 (27 Desember 2026)

- Dokumen baru `Docs/SERVER_DEPLOYMENT_PIPELINE_BUILD_AUTOMATION_INFRASTRUCTURE_COST_CONTROL_GATE_2_7.md`.
- Android client dan dedicated match server harus menjadi artifact terpisah dengan build target, versi, checksum/digest, manifest, approval dan rollback masing-masing. Unity 6.3 LTS headless/dedicated support masih harus diverifikasi.
- CI/CD dirancang mencakup validasi source, compile/test, dependency/license/secret scan, SBOM, provenance, artifact registry, staging, smoke/load/security tests, approval produksi, staged rollout dan rollback.
- Dev/staging/prod harus terisolasi; secret tidak boleh masuk repo, client package atau log. Staging tidak boleh memproses pembayaran/top-up atau settlement uang sungguhan.
- Deployment harus drain instance agar tidak menerima match baru, menjaga match aktif sesuai kebijakan, serta merekonsiliasi kegagalan allocation/server tanpa membuat hasil atau hadiah palsu.
- Capacity, autoscaling, provider, region, SLO, RPO/RTO, anggaran, hard cap dan alert threshold belum diputuskan; tidak boleh mengarang angka atau mengaktifkan resource berbayar tanpa persetujuan eksplisit.
- Gate 2.7 desain saja. CI workflow, Android/server build, provider, cloud resource, deployment, billing alert, load test, rollback dan backup restore belum dibuat/dijalankan.

## 75. Server Observability, SRE, Incident Response, Capacity Planning & Disaster Recovery — Gate 2.8 (27 Desember 2026)

- Dokumen baru `Docs/SERVER_OBSERVABILITY_SRE_INCIDENT_RESPONSE_CAPACITY_DISASTER_RECOVERY_GATE_2_8.md`.
- Merancang metrics, structured logs, traces, correlation IDs, pemisahan telemetry client dan bukti server authoritative, redaksi data sensitif serta kontrol akses/retensi.
- SLI/SLO, error budget, alert threshold, response coverage, capacity, region failover, RPO/RTO dan retensi belum ditentukan; harus berdasarkan benchmark, provider dan anggaran yang disetujui.
- Runbook mencakup identitas, dedicated match server, matchmaking, wallet/payment, tournament, database, komunikasi, security dan cost anomaly.
- Backup harus terenkripsi/terisolasi dan restore diuji terhadap ledger diamond, idempotency, inventory, progression, tournament settlement dan outbox sebelum mutasi dibuka kembali.
- Match crash atau event stream tidak valid tidak boleh menghasilkan pemenang/XP/reward palsu. Wallet tidak boleh dikoreksi dari nilai client; koreksi melalui ledger compensating entries yang diaudit.
- Gate 2.8 desain saja. Monitoring, paging, backup, failover, restore drill, on-call, provider, budget dan operational tests belum dibuat/dijalankan.

## 76. Security Operations, Anti-Cheat Monitoring, Fraud Detection & Player Protection — Gate 2.9 (27 Desember 2026)

- Dokumen baru `Docs/SECURITY_OPERATIONS_ANTI_CHEAT_FRAUD_DETECTION_PLAYER_PROTECTION_GATE_2_9.md`.
- Threat model mencakup modified client, protocol/replay abuse, account takeover, payment fraud, diamond transfer abuse, tournament collusion, social abuse, insider dan supply-chain compromise.
- Dedicated server dan Match Authority tetap sumber kebenaran untuk combat/result; Wallet Authority satu-satunya pemilik mutasi saldo; laporan, telemetry client dan anomali statistik adalah sinyal investigasi, bukan bukti otomatis.
- Aturan diamond tetap: seluruh diamond dapat ditransfer, termasuk bucket TopUp/Purchased dan TournamentPrize/TournamentReward. Provenance disimpan untuk audit, bukan untuk membatasi transfer berdasarkan sumber.
- TopUp harus diverifikasi server-side dan idempotent; store debit/ownership atomic; tournament prize hanya setelah roster dan hasil final terpercaya.
- Tidak boleh ada confiscation, permanent ban, tournament disqualification atau sanksi berat otomatis dari satu laporan/model score tanpa review dan jalur banding.
- Threshold anti-cheat/fraud, transfer limit/cooldown/fee, sanction duration, provider, retention dan staffing belum diputuskan; tidak boleh mengarang angka atau kebijakan.
- Gate 2.9 desain saja. Anti-cheat runtime, fraud detector, account protection, moderation console, automated sanctions dan security tests belum dibuat/dijalankan.

## 77. Gate 3.0 — Account Lifecycle

Gate 3.0 menetapkan akun permanen, identitas internal stabil `game_account_id`, guest upgrade, login provider, account linking, recovery lintas perangkat, session rotation/revocation, dan privasi akun. Provider, metode recovery/MFA, masa sesi, kebijakan unlink/retensi, serta aturan dukungan tetap terbuka. Wallet, inventaris, progresi dan riwayat tetap melekat pada account ID server; pergantian perangkat tidak boleh menggandakan aset. Kedua bucket diamond tetap transferable dan provenance tetap dicatat. Lihat `Docs/ACCOUNT_LIFECYCLE_PLAYER_IDENTITY_RECOVERY_CROSS_DEVICE_GATE_3_0.md`. Ini rancangan; tidak ada login permanen, recovery backend, atau validasi Android yang diklaim selesai.

## 78. Authentication Provider Integration, Token Verification & Secure Session — Gate 3.1 (27 Desember 2026)

- Dokumen baru `Docs/AUTH_PROVIDER_TOKEN_VERIFICATION_SECURE_SESSION_GATE_3_1.md`.
- Memisahkan provider credential, internal `game_account_id`, dan game session; provider token wajib diverifikasi di server melalui mekanisme resmi provider.
- UGS anonymous sign-in yang sudah ada tetap hanya prototipe; bukan akun permanen atau recovery lintas perangkat.
- Menetapkan uniqueness mapping `(provider_key, provider_subject)`, guest upgrade conflict-safe, session rotation/revocation, secret separation, environment isolation dan test plan.
- Provider, verifier mechanism, token/session lifetime, limits, recovery factors dan biaya belum diputuskan.
- Gate 3.1 blueprint saja. Tidak ada provider final, verifier, API, session service, deployment, Unity login UI atau integration test yang diklaim selesai.

## 79. Gate 3.2 — Account Database Schema, Identity Mapping, Session Persistence & Migration Blueprint (27 Desember 2026)

- Dokumen baru: `Docs/ACCOUNT_DATABASE_SCHEMA_IDENTITY_MAPPING_SESSION_PERSISTENCE_MIGRATION_GATE_3_2.md`.
- Menetapkan rancangan konseptual `game_accounts`, `provider_identities`, `game_sessions`, `session_credentials`, linking challenge, recovery request, security event dan status history.
- `game_account_id` UUID internal stabil menjadi owner canonical lintas perangkat; provider subject bukan primary key domain dan public player ID bukan credential.
- Identity mapping unik/atomik; linking conflict tidak auto-merge; refresh credential disimpan sebagai hash dan rotation harus atomic/replay-safe.
- Semua wallet, store, inventory, progression, profile, statistics dan tournament history harus dipetakan ke internal account ID. Draft migration 002 masih memakai legacy `player_id TEXT`; diperlukan additive migration dan rekonsiliasi sebelum FK UUID dipasang. Migration 002 tidak diubah/dijalankan.
- Kedua bucket diamond tetap transferable; provenance disimpan untuk audit.
- Migrasi harus additive, idempotent, terukur, menjaga ledger/receipt/history, serta memiliki backup, restore dan rollback.
- Database/provider, session policy, recovery factors, retensi, legal basis dan rate limits belum diputuskan.
- Gate 3.2 blueprint saja: tidak ada migration dijalankan, database/backend dibuat, data dimigrasikan, deployment atau Unity/Android test.

## 80. Gate 3.3 — Account API Contract, Session & Device Management, Secure Recovery Workflow (27 Desember 2026)

- Dokumen baru: `Docs/ACCOUNT_API_SESSION_DEVICE_RECOVERY_WORKFLOW_GATE_3_3.md`.
- Mendefinisikan kontrak konseptual auth exchange, refresh, logout current/all, daftar sesi, revoke per perangkat, linking/guest upgrade, dan secure recovery.
- Account principal selalu ditentukan server dari session; client tidak dapat memilih `game_account_id` atau mengubah owner aset.
- Refresh rotation, revoke, challenge linking/recovery dan idempotency harus atomic, replay-safe dan diaudit.
- Session/device list hanya menampilkan metadata minimum; tidak mengungkap credential atau fingerprint invasif.
- Recovery tidak boleh mengungkap account existence atau mengandalkan public ID/screenshot; proses tidak mengubah wallet, inventory, progression atau history.
- Provider, session lifetime/device limits, recovery factors, MFA, unlink, rate limits, retention dan SLA masih terbuka.
- Gate 3.3 kontrak saja. Endpoint, backend, UI, provider, deployment dan Unity/Android test belum tersedia/terverifikasi.


## 81. Gate 3.4 — Player Profile, Public Player ID, Username, Avatar & Privacy Settings (27 Desember 2026)

- Dokumen baru: `Docs/PLAYER_PROFILE_PUBLIC_ID_USERNAME_AVATAR_PRIVACY_GATE_3_4.md`.
- Memisahkan `game_account_id` internal, `public_player_id` publik, username dan display name. Public ID/username bukan credential, bukan otorisasi, dan bukan owner key aset.
- Public ID diterbitkan server, opaque dan unik; kebijakan rotasi masih terbuka. Username uniqueness scope, normalisasi Unicode/case, panjang, reserved names, rename cooldown/fee dan moderasi belum diputuskan.
- Profil publik memakai allowlist; provider identity, kontak, recovery/session, payment token dan bukti moderasi tetap privat.
- Avatar katalog menjadi jalur awal; upload bebas dan URL arbitrer tidak diizinkan sebelum pipeline moderasi/privasi/biaya disetujui.
- Privacy settings untuk discovery, friend request, presence, profile dan history harus server-owned; default dan granularitas masih terbuka. Block Gate 2.1 tetap mengalahkan discovery/interaksi dan tidak membocorkan status block.
- Statistik hanya dibaca dari Gate 1.8/Match Authority; faksi GARUDA/RAJAWALI tetap assignment match, bukan identitas permanen akun.
- Gate 3.4 kontrak saja. Tidak ada API/database/username service/avatar pipeline/privacy UI/moderation console/deployment atau Unity/Android test.


## 82. Gate 3.5 — Player Search, Friend Discovery & Social Profile Integration (27 Desember 2026)

- Dokumen baru: `Docs/PLAYER_SEARCH_FRIEND_DISCOVERY_SOCIAL_PROFILE_INTEGRATION_GATE_3_5.md`.
- Search/Discovery hanya menemukan profil yang boleh terlihat; tidak membuat friendship dan tidak memberi akses ke party, match, room, chat atau voice.
- Identity menentukan principal dari sesi server-terverifikasi; public player ID/username bukan credential atau owner key.
- Search exact ID/username dan prefix search hanya kandidat; mode final, discoverability default, pagination/cursor dan rate limits masih terbuka.
- Social Authority Gate 2.1 tetap satu-satunya pemilik friendship, request lifecycle, presence, block dan report. Block/privacy diperiksa saat pencarian dan kembali saat mutasi; tidak membocorkan status block.
- Friend requests wajib idempotent, replay-safe, concurrency-safe, dan tidak hidup kembali setelah dibatalkan/ditolak/kedaluwarsa/unblock.
- Friend relation tidak memberi akses otomatis ke party/chat/voice/match. Presence dan statistik hanya ditampilkan sesuai privacy settings dan sumber otoritatif.
- Gate 3.5 kontrak saja. Belum ada search index/API, social backend, database, UI, anti-scraping runtime, deployment atau Unity/Android test.


## 83. Gate 3.6 — Social Hub, Friends List, Player Search UI & Invitation Center (27 Desember 2026)

- Dokumen baru: `Docs/SOCIAL_HUB_FRIENDS_SEARCH_UI_INVITATION_CENTER_GATE_3_6.md`.
- Social Hub dirancang sebagai presentation/orchestration layer dengan panel Friends, Search Players, Requests, Party Invitations dan Inbox; bukan pemilik state sosial.
- Friends List hanya menampilkan allowlisted profile dan presence yang diizinkan; last-seen/activity/map/party tidak diasumsikan terbuka.
- Search dan friend request mengikuti Gate 3.4/3.5; mutasi tetap divalidasi Social Authority dan tidak boleh menghidupkan state lama setelah retry/unblock.
- Invitation Center memakai state canonical Party Authority/Inbox; notification/push bukan otorisasi dan tidak menerima/join otomatis. Accept invitation tidak otomatis memberi akses chat/voice/queue/match.
- UI wajib punya loading/empty/error/offline/unauthorized/rate-limit/stale states, cross-device reconciliation, privacy-safe telemetry dan mobile accessibility.
- Gate 3.6 kontrak UX/integrasi saja. Belum ada Unity UI scene/prefab, endpoint, backend, notification runtime, deployment atau Unity/Android validation.


## 84. Gate 3.7 — Player Safety, Blocking, Reporting, Moderation & Appeals (27 Desember 2026)

- Dokumen baru: `Docs/PLAYER_SAFETY_BLOCK_REPORT_MODERATION_APPEAL_GATE_3_7.md`.
- Block list dan efek interaksi tetap dimiliki Social Authority; unblock tidak memulihkan friendship/request/invitation yang dicabut dan tidak mengubah roster match aktif secara diam-diam.
- Report adalah sinyal untuk triage, bukan bukti bersalah. Tidak ada permanent sanction otomatis hanya berdasarkan jumlah laporan.
- Evidence harus memiliki provenance, minimisasi data, access control, retention/legal policy dan audit. Voice recording/transcription tetap off by default sesuai Gate 2.3.
- Moderation lifecycle, role separation, least privilege, safe notifications, proportional enforcement dan appeal review dirancang; angka ambang/durasi/SLA tidak ditetapkan tanpa keputusan produk/legal.
- Gate 3.7 kontrak policy/UX/service saja. Belum ada block/report UI, moderation console/backend, evidence store, sanctions runtime, appeal service, deployment atau Unity/Android validation.


## 85. Gate 3.8 — Player Support Center, Customer Service, Account Appeals & Dispute Resolution (27 Desember 2026)

- Dokumen baru: `Docs/PLAYER_SUPPORT_CUSTOMER_SERVICE_ACCOUNT_APPEALS_DISPUTE_RESOLUTION_GATE_3_8.md`.
- Support Center mencakup akses akun/recovery, Google Play TopUp/missing diamond, store item, hadiah turnamen, bug/crash, ticket status dan eskalasi.
- Support adalah case-management layer, bukan authority Identity, Wallet, Store, Inventory, Match/Tournament atau Moderation. Agent tidak boleh mengedit saldo, grant item, menetapkan hasil atau mengubah pemilik akun secara langsung.
- TopUp diverifikasi server-side; pending purchase tidak diberi diamond. Refund/chargeback melalui payment verification dan compensating ledger. Kedua bucket diamond tetap transferable; provenance audit dipertahankan; spending priority belum diputuskan.
- Store ownership dan tournament reward tetap melalui owning authority. Support tidak bisa membuat fulfillment/award manual.
- Ticket, attachment, diagnostic consent, agent RBAC, audit, privacy, SLA dan retention dirancang; keputusan produk/legal/operasional tetap terbuka.
- Gate 3.8 dokumentasi dan kontrak saja. Belum ada Support UI/backend/agent console/attachment service, payment verifier, refund tooling, deployment atau Unity/Android validation.


## 86. Gate 3.9 — Player Retention, Daily Login, Daily Missions, Weekly Missions & Engagement System (27 Desember 2026)

- Dokumen baru: `Docs/PLAYER_RETENTION_DAILY_LOGIN_DAILY_WEEKLY_MISSIONS_ENGAGEMENT_GATE_3_9.md`.
- Daily check-in dan mission assignment/progress/claim harus server-owned, cycle-bound, versioned dan idempotent; device clock, client progress dan practice/bot outcomes tidak menjadi sumber reward kompetitif.
- Daily/weekly cycle menggunakan server time; UTC baseline Gate 1.9 dipertahankan sampai timezone/reset policy diputuskan. Tidak ada reset hour, streak, jumlah misi, target atau reward amount yang diasumsikan.
- XP hanya melalui Progression Authority; item melalui Store/Inventory Authority. Notification tidak mengubah progress/claim.
- Mission/achievement diamond reward tetap BLOCKED sampai Wallet menyediakan MissionReward source resmi dan seluruh policy/ledger/transfer/provenance/correction flow disetujui serta diimplementasikan. Jangan memakai TournamentPrize/TopUp sebagai workaround.
- Aturan global diamond tidak berubah: semua diamond termasuk TopUp dan hadiah turnamen tetap transferable; provenance audit dipertahankan. Mission restriction bukan pembatasan transfer sumber diamond yang sudah ada.
- Gate 3.9 dokumentasi/kontrak saja. Belum ada mission runtime, UI, backend, claim API, reward worker, Wallet MissionReward, deployment atau Unity/Android validation.


## 87. Gate 4.0 — Player Achievement, Career Milestones, Titles, Badges & Trophy Collection (27 Desember 2026)

- Dokumen: `Docs/PLAYER_ACHIEVEMENT_CAREER_MILESTONES_TITLES_BADGES_TROPHIES_GATE_4_0.md`.
- Achievement Authority (domain usulan) memiliki katalog berversi, progress, unlock dan claim; fakta tetap berasal dari Match/Campaign/Tournament/Progression dan layanan tepercaya terkait.
- Hanya event server terautentikasi dan tervalidasi yang dapat menambah progress. Practice, bot, hasil match tidak final, klaim client dan event replay tidak menghasilkan competitive achievement.
- Career milestone bertahan melewati season rollover; season achievement terikat season/catalog version yang immutable. Tidak ada perubahan K/D/A, rank, MMR, win/loss atau leaderboard akibat unlock.
- Title, badge dan trophy adalah entitlement kosmetik/presentasi; kepemilikan/equip divalidasi server. Tidak memberi bonus combat atau AttributeEquipment.
- XP melalui Progression Authority; item melalui Store/Inventory Authority. Diamond dari achievement/misi tetap BLOCKED sampai Wallet memiliki source resmi dan kontrak ledger/transfer/provenance/correction yang disetujui. Jangan memakai TournamentPrize/TopUp sebagai workaround.
- Aturan global diamond tidak berubah: semua diamond TopUp dan hadiah turnamen tetap transferable dengan provenance audit; spending priority tetap belum diputuskan.
- Gate 4.0 dokumentasi/kontrak saja. Belum ada backend, achievement engine, catalog admin, UI, title equip, trophy collection, reward worker, deployment atau Unity/Android validation.


## 88. Gate 4.1 — Player Profile Customization, Avatar Collection, Nameplates, Frames & Profile Showcase (27 Desember 2026)

- Dokumen: `Docs/PLAYER_PROFILE_CUSTOMIZATION_AVATAR_NAMEPLATE_FRAMES_SHOWCASE_GATE_4_1.md`.
- Kandidat tampilan kosmetik: avatar katalog, profile frame, nameplate, title, badge, trophy showcase dan banner (banner menunggu keputusan pipeline aset).
- Inventory Authority memiliki store cosmetic ownership; Achievement Authority memiliki earned title/badge/trophy; Profile Authority mengatur presentation dan privacy. Profile Presentation hanya orkestrasi/read model, bukan sumber kepemilikan.
- Equip/unequip wajib authenticated, server-validated, idempotent, revision-safe dan audited. Screenshot, local cache, arbitrary URL/file path dan client asset ID bukan bukti ownership.
- Public/friend view mengikuti Gate 3.4 privacy dan Social Authority block rules. Private inventory, moderation, account/recovery/session/payment data tidak boleh bocor.
- Semua kosmetik profil presentation-only: tidak mengubah combat stat, hitbox, visibility, matchmaking, MMR atau reward. AttributeEquipment competitive bonus tetap disabled sesuai Gate 1.7.
- Gate 4.1 dokumentasi/kontrak saja. Belum ada catalog aset, asset pipeline/CDN, backend/API, profile UI, moderation scanner, deployment atau Unity/Android validation.


## 89. Gate 4.2 — Player Level, XP Progression UI, Rank Display & Career History (27 Desember 2026)

- Dokumen: `Docs/PLAYER_LEVEL_XP_PROGRESSION_RANK_DISPLAY_CAREER_HISTORY_GATE_4_2.md`.
- Menggunakan katalog `NusantaraProgressionCatalog` yang sudah ada: 21 tier berurutan (16 tier pangkat + 5 tier penghargaan); tidak menambah atau mengganti nama tier.
- Istilah Player Level tidak otomatis menjadi jalur level numerik baru atau MMR. Jalur terpisah memerlukan keputusan produk dan kontrak tersendiri.
- XP hanya berasal dari event terpercaya yang telah difinalisasi Match Authority atau layanan campaign tepercaya. Practice/bot, hasil client, match belum selesai dan replay tidak memberi XP kompetitif.
- UI hanya membaca tier, XP, catalog/policy revision dan threshold yang disediakan server. Progress bar tidak boleh menebak threshold yang belum disetujui.
- Career history bersifat append-only, idempotent dan dapat diaudit; koreksi memakai event kompensasi, bukan menghapus sejarah.
- Gate 1.8 tetap menguasai statistik kompetitif/leaderboard; Gate 4.0 achievement tidak dapat mengubah XP/rank.
- Nilai XP, threshold 21 tier, syarat commendation, reset/season, demotion, reward pool dan kompensasi duplikat tetap belum diputuskan.
- Gate 4.2 dokumentasi/kontrak saja. Belum ada backend XP, API, UI, career history service, Unity compile, Android build atau test.


## 90. Gate 4.3 — Player Career Timeline, Match History, Season Records & Performance Overview (27 Desember 2026)

- Dokumen: `Docs/PLAYER_CAREER_TIMELINE_MATCH_HISTORY_SEASON_RECORDS_PERFORMANCE_OVERVIEW_GATE_4_3.md`.
- Career Timeline hanya menggabungkan read model dari domain pemilik; tidak menjadi sumber baru untuk hasil match, XP, tournament, achievement atau wallet.
- Competitive match history hanya memuat participant records dari Match Authority yang sudah finalized. Practice, bot, incomplete, voided dan hasil client tidak masuk statistik kompetitif.
- Match history, career lifetime, season snapshots dan progression history dipisahkan. Season snapshot harus immutable/versioned; rollover tidak menghapus career history.
- Performance overview hanya boleh memakai metrik yang sudah disetujui Gate 1.8 dan bersumber dari finalized trusted records. Tidak menambahkan MMR, rating, grade, percentile atau formula baru.
- Public summary mengikuti Gate 3.4 privacy dan Gate 2.1 block rules; detail private, roster, chat/voice, anti-cheat dan session tidak boleh bocor.
- Calendar season, retention, metrik publik, visibility dan pagination policy masih terbuka; tidak ada nilai yang dikarang.
- Gate 4.3 dokumentasi/kontrak saja. Belum ada API, database projection, UI, backend, deployment, Unity compile atau Android validation.


## 91. Gate 4.4 — Player Leaderboard, Global Ranking, Regional Ranking & Competitive Seasons (27 Desember 2026)

- Dokumen: `Docs/PLAYER_LEADERBOARD_GLOBAL_REGIONAL_COMPETITIVE_SEASONS_GATE_4_4.md`.
- Gate 1.8 tetap menjadi dasar trusted statistics; leaderboard hanya menghitung finalized verified participant records dari Match Authority.
- Global, regional, season, career summary dan tournament leaderboard dipisahkan; tournament placement bukan otomatis global score.
- Katalog progression 21 tier dan XP Gate 4.2 bukan MMR/rating/leaderboard placement. Pembelian, kosmetik, diamond dan popularitas sosial tidak memberi competitive rank.
- Formula ranking, rating system, metric weights, tie-break, qualification, season calendar, region assignment, reset/carryover dan reward policy belum disetujui; tidak ada angka/rumus dikarang.
- Regional board tidak boleh mengungkap lokasi presisi; region model, visibility dan opt-out menunggu keputusan.
- Season snapshot harus versioned dan immutable; koreksi melalui revision/superseding publication, career lifetime tetap terpisah.
- Anti-cheat signal adalah sinyal investigasi, bukan bukti otomatis untuk sanksi permanen.
- Gate 4.4 dokumentasi/kontrak saja. Belum ada rating engine, leaderboard backend/API/UI, season service, deployment atau Unity/Android validation.


## 92. Gate 4.5 — Competitive Matchmaking Rating (MMR), Skill Rating & Matchmaking Fairness (27 Desember 2026)

- Dokumen: `Docs/COMPETITIVE_MATCHMAKING_MMR_SKILL_RATING_FAIRNESS_GATE_4_5.md`.
- Rating Authority terpisah dari Matchmaking, Match, Progression dan Leaderboard Authority.
- MMR hanya diperbarui dari hasil competitive match yang finalized dan diverifikasi Match Authority; practice, bot, incomplete, void, replay dan client-submitted result dikecualikan.
- Ranked 5v5 tetap tepat 10 akun unik manusia, 5 GARUDA dan 5 RAJAWALI; Match Authority mengunci roster.
- MMR/skill estimate, leaderboard position, dan 21 tier XP adalah konsep berbeda. Tournament, casual, private room tidak otomatis memengaruhi MMR.
- Formula, parameter, team-balance objective, party aggregation/splitting, placement, region/latency, disconnect, season carryover/reset dan public rating masih terbuka.
- Risk signals bukan bukti otomatis untuk sanksi permanen atau confiscation rating.
- Gate 4.5 dokumentasi/kontrak saja. Belum ada rating engine, matchmaking runtime, team balancer, ranked UI, deployment atau Unity/Android validation.


## 93. Gate 4.6 — Ranked Mode, Competitive Playlist, Placement Matches & Promotion/Demotion (27 Desember 2026)

- Dokumen: `Docs/RANKED_MODE_COMPETITIVE_PLAYLIST_PLACEMENT_PROMOTION_DEMOTION_GATE_4_6.md`.
- Ranked playlist dipisahkan dari casual Quick Match, private room, campaign, practice dan tournament; hanya playlist ranked resmi yang dapat memicu rating Ranked.
- Eligibility diperiksa server-side dan divalidasi ulang sebelum allocation serta roster lock.
- Placement/provisional state, division, promosi/demosi dan perlindungan batas rank harus mengikuti policy versioned; jumlah placement, nama division, threshold dan penalti belum diputuskan.
- MMR Gate 4.5, leaderboard Gate 4.4 dan 21 tier XP tetap tiga sistem terpisah.
- Standard 5v5 wajib 10 pemain manusia unik, 5 GARUDA dan 5 RAJAWALI; Match Authority mengunci roster, tanpa silent bot fill.
- Disconnect, outage, reconnect, forfeit, remake, season reset/carryover dan reward butuh policy resmi.
- Gate 4.6 dokumentasi/kontrak saja. Belum ada Ranked runtime, placement engine, promotion/demotion service, UI, deployment atau Unity/Android validation.


## 94. Gate 4.7 — Ranked Season Rewards, Competitive Milestone Rewards & Reward Distribution Integrity (27 Desember 2026)

- Dokumen: `Docs/RANKED_SEASON_COMPETITIVE_MILESTONE_REWARDS_DISTRIBUTION_INTEGRITY_GATE_4_7.md`.
- Season reward hanya berasal dari immutable finalized season snapshot setelah review/dispute window yang disetujui; milestone hanya dari trusted finalized event.
- Reward Orchestrator hanya mengoordinasikan intent dan receipt. Wallet, Inventory, Achievement dan Progression masing-masing tetap satu-satunya authority untuk fulfillment domain-nya.
- Idempotency key, durable receipt, retry, partial fulfillment, correction dan reconciliation harus mencegah efek grant ganda.
- Diamond reward Ranked tetap diblokir sampai Wallet menyetujui source khusus `RankedSeasonReward`, bucket mapping, ledger, provenance, transfer dan correction policy. Jangan reuse TopUp, TournamentPrize, MissionReward atau AchievementReward.
- Aturan global yang sudah berlaku tidak berubah: semua diamond TopUp dan hadiah turnamen tetap dapat ditransfer antarpemain dengan provenance audit. Prioritas belanja bucket masih belum diputuskan.
- No reward amount, item quantity, claim deadline, fallback atau clawback policy invented.
- Gate 4.7 dokumentasi/kontrak saja; belum ada catalog, settlement worker, reward grant runtime, Wallet source, deployment atau Unity/Android validation.


## 95. Gate 4.8 — Competitive Season Calendar, Season Reset, Soft Reset, Rank Decay & Historical Season Archive (27 Desember 2026)

- Dokumen: `Docs/COMPETITIVE_SEASON_CALENDAR_RESET_SOFT_RESET_RANK_DECAY_HISTORICAL_ARCHIVE_GATE_4_8.md`.
- Season Authority mengelola kalender, lifecycle, transisi dan immutable final snapshot; client clock tidak menentukan batas season.
- Lifecycle mencakup DRAFT, ANNOUNCED, ACTIVE, CLOSING, REVIEW_PENDING, FINALIZED, REWARD_SETTLEMENT, ARCHIVED dan CANCELLED.
- Match yang sudah dialokasikan tetap terikat season/ruleset revision; close, grace, outage dan late-result policy masih perlu keputusan resmi.
- Final snapshot bersifat immutable; koreksi membuat superseding revision dan audit, bukan silent rewrite.
- Soft reset/carryover/placement formula belum diputuskan. Rank decay tidak aktif dan tidak diasumsikan.
- Lifetime XP, 21 progression tiers, wallet, inventory, achievements, career history dan reward receipts tidak boleh dihapus saat season rollover.
- Gate 4.7 mengatur reward; ranked diamond reward tetap diblokir sampai Wallet source khusus disetujui. Aturan transfer diamond TopUp dan tournament prize tetap berlaku.
- Gate 4.8 dokumentasi/kontrak saja; belum ada scheduler, Season Authority, rating reset engine, archive service, deployment atau Unity/Android validation.


## 96. Gate 4.9 — Ranked Match Integrity, Disconnect Penalties, Reconnect Protection, AFK Detection & Competitive Fair Play (27 Desember 2026)

- Dokumen: `Docs/RANKED_MATCH_INTEGRITY_DISCONNECT_PENALTIES_RECONNECT_AFK_FAIR_PLAY_GATE_4_9.md`.
- Match Authority dan Dedicated Match Server memegang roster, koneksi yang teramati, simulasi, hasil dan validitas match; client tidak dapat menentukan winner, loss, AFK atau penalty.
- Disconnect adalah observasi, bukan bukti niat. Network loss, device sleep, app termination, session expiry dan server failure harus dibedakan dari deliberate leave dengan bukti yang memadai.
- Reconnect wajib mengautentikasi account yang sama, match/roster slot yang sama, memakai credential scoped dan replay-safe, lalu memulihkan state dari server authoritative.
- AFK detector adalah risk signal; tidak boleh menganggap no-kill, low-score, defensive play, camping atau kalah sebagai AFK. Threshold/timer/penalty belum ditentukan.
- Penalty, remake, void, loss dan rating consequence hanya mengikuti Match Authority finalized outcome serta policy versioned; report tunggal bukan bukti dan permanent sanction perlu moderation review/appeal.
- Match invalid tidak boleh menghasilkan MMR, leaderboard, XP, achievement, tournament atau reward update. Tidak ada silent bot substitution pada Ranked 5v5.
- Gate 4.9 dokumentasi/kontrak saja; belum ada AFK detector, reconnect service, penalty engine, enforcement runtime, deployment atau Unity/Android validation.


## 94. Ranked-to-Tournament Qualification, Tournament Seeding & Championship Integration — Gate 5.0 (27 Desember 2026)

- Dokumen: `Docs/RANKED_TOURNAMENT_QUALIFICATION_SEEDING_CHAMPIONSHIP_INTEGRATION_GATE_5_0.md`.
- Ranked qualification hanya membaca immutable finalized season snapshot dan policy revision yang diumumkan sebelum qualification window; live leaderboard yang berubah-ubah bukan dasar final.
- Individual qualification dan team qualification dipisahkan. Party/friendship tidak otomatis menjadi tournament team atau memberi hak registrasi; public player ID/username bukan credential.
- Tournament Authority memegang registration, roster lock, seeding, bracket, disputes, finalization dan awards. Seed/bracket harus versioned, deterministic atau auditable draw; perubahan membuat revision dan audit.
- Hasil tournament hanya dari Match Authority finalized trusted result; screenshot/client scoreboard bukan result authority. Incomplete, invalid, disputed atau server-crash match tidak otomatis menghasilkan winner.
- Gate 1.5 tetap mengatur tournament prize. Ranked reward Gate 4.7 adalah source/program berbeda; jangan memakai tournament_reward/top_up sebagai pengganti RankedSeasonReward. Semua TopUp dan tournament reward diamonds tetap transferable dengan provenance.
- Gate 5.0 dokumentasi/kontrak saja; belum ada qualification API, registration service, seeding engine, bracket backend, admin console, deployment, Unity/Android test atau championship live.


## 95. Tournament Registration, Team/Guild Roster, Captain Authority & Check-in — Gate 5.1 (27 Desember 2026)

- Dokumen: `Docs/TOURNAMENT_REGISTRATION_TEAM_GUILD_ROSTER_CAPTAIN_AUTHORITY_CHECKIN_GATE_5_1.md`.
- Tournament Authority owns registration, event-scoped captain permissions, roster revisions, reserves/substitutions, check-in and immutable roster lock. Guild membership, party membership or friendship does not automatically register a team.
- Every player must explicitly accept their event slot; captain cannot impersonate consent, take over accounts, change match results or grant rewards. Captain permissions are limited, audited and scoped per event.
- Invitations are recipient-bound, expiring, single-use and replay-safe. Check-in uses server UTC; notification, screenshot and client clock are not proof. Grace periods, roster size, reserve count, expiry and substitution limits remain open.
- Roster changes create revisions. After lock, changes only through published, authorized and audited substitution workflow. Match Authority independently validates active lineup; standard 5v5 remains 10 unique humans, 5 GARUDA and 5 RAJAWALI.
- Support cannot edit roster/results/rewards; Wallet and Tournament reward boundaries remain unchanged. Gate 5.1 documentation only; no registration/guild/check-in runtime or Unity/Android validation.


## 96. Tournament Bracket, Scheduling, Arena Assignment, Lobby & Match Flow — Gate 5.2 (27 Desember 2026)

- Dokumen: `Docs/TOURNAMENT_BRACKET_MATCH_SCHEDULING_ARENA_ASSIGNMENT_LOBBY_MATCH_FLOW_GATE_5_2.md`.
- Tournament Authority owns versioned bracket, schedule, arena assignment, lobby admission, readiness, tournament state and advancement. Matchmaking/Allocation provisions capacity; dedicated server executes; Match Authority validates and finalizes results.
- Bracket format, tie-breaks, schedule windows, map selection/veto, lobby/spectator permissions, hosting provider, grace period, remake/forfeit rules remain open; no values invented.
- Lobby admission requires authenticated short-lived match/roster/revision-scoped authorization. Party, friendship or room code is not admission. Notifications cannot check in, ready, join or mutate bracket.
- Standard 5v5 starts only with 10 unique humans, five GARUDA and five RAJAWALI. No silent bot fill. Incomplete, disputed, crashed or invalid matches cannot advance automatically.
- Bracket advancement is atomic, idempotent and bound to exact revision; corrections preserve history. Gate 5.2 documentation only; no bracket/scheduler/lobby/server allocation runtime or Unity/Android validation.


## 97. Tournament Spectator, Live Viewing, Observer Camera, Scoreboard & Broadcast — Gate 5.3 (27 Desember 2026)

- Dokumen: `Docs/TOURNAMENT_SPECTATOR_LIVE_VIEWING_OBSERVER_CAMERA_SCOREBOARD_BROADCAST_GATE_5_3.md`.
- Spectator access hanya aktif bila kebijakan event mengizinkan; akses authenticated, scoped, short-lived, revocable, read-only dan diaudit. Friendship, party, guild, captain atau room code bukan otorisasi menonton.
- Spectator data plane terpisah dari input/control channel pemain. Public live feed wajib mengikuti delay atau proteksi anti-collusion yang disetujui; durasi tidak ditentukan di gate ini.
- Observer camera tidak boleh membuka hidden state/fog-of-war atau memberi tactical advantage. Scoreboard hanya memakai proyeksi data server yang diizinkan; hasil final hanya dari Match Authority.
- Recording, VOD, voice capture, transcription, spectator chat dan broadcast provider nonaktif sampai persetujuan kebijakan, privasi, consent, hak cipta dan biaya.
- Viewer/broadcast failure tidak boleh memengaruhi dedicated match server atau bracket. Fail closed jika akses/privasi tidak pasti.
- Gate 5.3 dokumentasi saja; tidak ada spectator feed, camera, scoreboard runtime, streaming atau validasi Unity/Android.


## 98. Tournament Administration, Organizer Dashboard, Referee Tools, Dispute Review & Event Operations — Gate 5.4 (27 Desember 2026)

- Dokumen: `Docs/TOURNAMENT_ADMIN_ORGANIZER_DASHBOARD_REFEREE_DISPUTE_EVENT_OPERATIONS_GATE_5_4.md`.
- Dashboard adalah orchestration/read model, bukan authority. Tournament Authority owns event/bracket/roster/schedule/dispute transitions; Match Authority finalizes trusted result; Wallet/Inventory/Progression/Moderation/Identity retain their own authorities.
- Candidate staff roles: Event Owner, Organizer, Referee, Dispute Reviewer, Read-only Auditor, Support Agent, Platform Security/Operations. All roles server-resolved, event/action scoped, revocable and audited; no shared admin accounts.
- Referee evidence/recommendation cannot overwrite Match Authority results. Disputes require case, provenance, independent review, reasoned decision and appeal policy. High-risk operations require revision checks, audit and dual approval where designated.
- Admin/support cannot directly edit diamond balances, grant inventory/XP, impersonate player consent, change account ownership, fabricate winners or bypass locked roster workflow.
- Tournament rewards remain Gate 1.5/Wallet authority; all TopUp and tournament reward diamonds remain transferable with provenance audit. No new reward source or paid tournament operation created.
- Gate 5.4 documentation only; no admin console, RBAC backend, dispute service, evidence store, audit runtime or Unity/Android validation.


## 99. Tournament Anti-Cheat Enforcement, Match Integrity Review, Fraud Detection & Competitive Security — Gate 5.5 (27 Desember 2026)

- Dokumen: `Docs/TOURNAMENT_ANTI_CHEAT_MATCH_INTEGRITY_FRAUD_DETECTION_COMPETITIVE_SECURITY_GATE_5_5.md`.
- Memperluas Gate 2.9 dengan perlindungan turnamen lintas Identity, roster, dedicated server, Match Authority, bracket, dispute dan reward settlement.
- Dedicated Match Server dan Match Authority tetap satu-satunya otoritas simulasi/hasil; client score, screenshot, report atau risk score tidak dapat memfinalisasi hasil.
- Detection signals bukan bukti final. Review mempertimbangkan latency, packet loss, perangkat, aksesibilitas dan gameplay sah; tidak ada permanent auto-ban dari satu sinyal/laporan.
- Investigasi berbasis case, provenance, least privilege, conflict check, human review, keputusan beralasan dan appeal. Tournament disposition terpisah dari platform sanctions Moderation Authority.
- Wallet tetap satu-satunya otoritas diamond. Semua diamond TopUp dan tournament reward tetap transferable dengan provenance audit; Gate 5.5 tidak mengubah aturan transfer atau spending priority.
- Gate 5.5 dokumentasi/kontrak keamanan saja; tidak ada anti-cheat runtime, fraud engine, detection model, enforcement automation atau Unity/Android validation.


## 100. Tournament Championship Finals, Grand Final Ceremony, MVP Selection, Champion Records & Hall of Fame — Gate 5.6 (27 Desember 2026)

- Dokumen: `Docs/TOURNAMENT_CHAMPIONSHIP_GRAND_FINAL_MVP_CHAMPION_RECORDS_HALL_OF_FAME_GATE_5_6.md`.
- Grand Final hanya dapat difinalisasi dari bracket revision yang sah, roster/event policy revision yang terkunci, dan hasil Match Authority yang trusted serta seluruh integrity/dispute hold terselesaikan.
- Tournament Authority menerbitkan champion dan placement snapshot; Match Authority tetap pemilik hasil match. Crash, invalid stream, match incomplete atau dispute unresolved tidak menghasilkan juara otomatis.
- MVP terpisah dari juara tim dan hanya menggunakan finalized trusted event records serta metode/metric policy berversi. Formula, bobot, voting, tie-break dan kriteria belum diputuskan.
- Ceremony dan Hall of Fame adalah read-only presentation/archive. Catatan historis menyimpan event-time team/roster identity dan correction revision; tidak diam-diam menulis ulang sejarah.
- Reward mengikuti Inventory, Progression dan Gate 1.5 Wallet authority. Semua diamond TopUp dan tournament reward tetap transferable dengan provenance audit; tidak ada sumber/bucket diamond baru dibuat.
- Gate 5.6 dokumentasi desain saja; tidak ada backend final championship, MVP engine, ceremony UI, Hall of Fame runtime, reward worker atau Unity/Android validation.


## 101. Tournament Season Management, Multi-Event Calendar, Championship Series & Annual Awards — Gate 5.7 (27 Desember 2026)

- Dokumen: `Docs/TOURNAMENT_SEASON_MANAGEMENT_MULTI_EVENT_CALENDAR_CHAMPIONSHIP_SERIES_ANNUAL_AWARDS_GATE_5_7.md`.
- Tournament Season Authority mengelola season/series, kalender, event membership, scoring policy revision dan final series snapshot; Tournament Authority tetap mengelola setiap event, roster, bracket dan final placement.
- Kalender memakai server UTC dan timezone tampilan yang ditetapkan eksplisit; device clock/location tidak menjadi sumber otoritas.
- Championship Series standings hanya memakai finalized trusted event placements dan scoring policy berversi, deterministik serta dapat direproduksi. Nilai poin, bobot, tie-break, drop-event dan kalender belum diputuskan.
- Annual awards membutuhkan kategori, bukti, metode pemilihan, konflik kepentingan dan appeal policy yang disetujui; tidak ada kategori/formula/nominal hadiah yang diciptakan.
- Ranked MMR/leaderboard dan 21-tier XP progression tetap terpisah. Semua diamond TopUp dan tournament reward tetap transferable dengan provenance audit; Gate 5.7 tidak membuat sumber diamond baru.
- Dokumentasi saja; tidak ada season scheduler, series calculator, annual awards engine, UI/backend atau Unity/Android validation.


## 102. Tournament Monetization, Sponsorship, Advertising, Prize Pool Funding & Financial Transparency — Gate 5.8 (27 Desember 2026)

- Dokumen: `Docs/TOURNAMENT_MONETIZATION_SPONSORSHIP_ADVERTISING_PRIZE_POOL_FUNDING_FINANCIAL_TRANSPARENCY_GATE_5_8.md`.
- Sponsorship, advertising, usulan biaya pendaftaran, pendanaan hadiah, biaya operasional, dan Diamond Wallet dipisahkan sebagai kategori/ledger berbeda.
- Hadiah tidak boleh diumumkan sebagai guaranteed sebelum dana yang diwajibkan terkonfirmasi, syarat dipublikasikan, dan kewajiban payout/custody direview.
- Sponsor tidak memiliki kewenangan atas hasil pertandingan, MVP, seeding, moderasi atau akses data privat pemain. Iklan harus berlabel, privacy-reviewed dan tidak mengganggu gameplay.
- Usulan lama Reguler Rp5.000/pemain dan Guild War Rp25.000/tim tetap proposal nonaktif; tidak ada checkout atau penagihan.
- Paid tournament menunggu legal/tax/platform/payment-provider/security/accounting dan owner approval. Gate 5.8 tidak menyatakan kesimpulan hukum.
- Finance ledger terpisah dari player Diamond Wallet. Semua diamond TopUp dan tournament reward tetap transferable dengan provenance audit; tidak ada sumber diamond baru.
- Dokumentasi saja; tidak ada sponsor/ad integration, paid entry, finance ledger, escrow, payout provider, deployment atau Unity/Android validation.


## Gate 5.9 — Tournament Player Registration Portal, Team Dashboard, Tournament Pass & Participant Experience

- Dokumen: `Docs/TOURNAMENT_PLAYER_REGISTRATION_PORTAL_TEAM_DASHBOARD_TOURNAMENT_PASS_PARTICIPANT_EXPERIENCE_GATE_5_9.md`.
- Portal adalah pengalaman peserta Android-first dan read/orchestration layer; bukan otoritas identitas, roster, match, tournament, wallet, inventory, finance atau moderation.
- Event directory hanya menampilkan event published/discoverable dan field publik yang disetujui. Rules acknowledgement terikat ke revisi yang tepat.
- Registrasi memerlukan autentikasi dan validasi server; setiap peserta menerima slotnya sendiri. Captain tidak boleh menyetujui atas nama peserta lain.
- Team dashboard membaca roster revision, invitation, consent, check-in, schedule dan match state dari Tournament Authority. Guild, party, friendship atau public profile tidak otomatis menjadi keanggotaan turnamen.
- Tournament Pass adalah ringkasan status peserta, bukan battle pass berbayar atau bukti admission. Screenshot, QR, cache lokal dan pass ID tidak mengizinkan masuk lobby; admission tetap memerlukan authorization server yang singkat dan terikat account/event/match/roster revision.
- Check-in memakai waktu server UTC dan aturan event. Standard 5v5 tetap sepuluh akun manusia unik, lima GARUDA dan lima RAJAWALI, tanpa bot substitution diam-diam.
- Hasil hanya final setelah Match Authority memvalidasi trusted server stream dan Tournament Authority mengunci revisi hasil. Portal, notifikasi atau claim button tidak dapat membuat hadiah.
- Gate 5.8 tetap mengendalikan fee, sponsor, iklan dan transparansi; tidak ada paid pass, biaya masuk, iklan atau pembayaran yang diaktifkan oleh Gate 5.9. Google Play Billing tidak diasumsikan cocok untuk entry fee atau payout.
- Diamond tetap mengikuti Wallet Authority/Gate 1.5; tidak ada sumber diamond baru. Semua diamond TopUp dan hadiah turnamen tetap transferable dengan provenance audit.
- Status: dokumentasi dan kontrak integrasi saja. Tidak ada portal, dashboard, pass UI, backend registrasi/check-in, API, payment/ad integration, Unity/Android build atau live tournament yang diklaim.


## Gate 5.10 — Tournament Event Communication, Announcements, Participant Notifications & Team Coordination

- Dokumen: `Docs/TOURNAMENT_EVENT_COMMUNICATION_ANNOUNCEMENTS_PARTICIPANT_NOTIFICATIONS_TEAM_COORDINATION_GATE_5_10.md`.
- Komunikasi turnamen adalah lapisan informasi/orchestration; bukan otoritas registration, consent, check-in, roster, lobby, match result, sanction, award, payment atau payout.
- Official event feed berasal dari Tournament/Tournament Season Authority; setiap notice memiliki sumber, revisi, timestamp server, audience dan deep link aman. Koreksi membuat superseding notice, bukan menghapus histori.
- Inbox mengikuti Gate 2.0 durable inbox/outbox; push best-effort, minimal, privat, dapat gagal/terlambat dan tidak menjadi sumber kebenaran.
- Read/open/acknowledge tidak berarti menyetujui aturan, check-in, menerima undangan, masuk lobby, mengajukan sengketa atau mengklaim hadiah.
- Team notices harus terikat event roster revision. Party, guild atau friendship tidak otomatis memberi akses chat tim turnamen. Gate 2.2/2.3 tetap mengatur chat/voice dan authorization masing-masing.
- Deep link hanya navigasi; server wajib autentikasi ulang dan memeriksa audience, event, roster, policy revision serta eligibility. Link tidak otomatis melakukan aksi privileged.
- Tidak boleh mengirim diamond, XP, item, atau mengubah roster/bracket/result melalui notifikasi. Semua reward tetap di domain pemiliknya.
- Status: dokumentasi saja; tidak ada announcement service, push provider, inbox UI, team chat, API, Unity/Android build, deployment atau komunikasi turnamen live.


## Gate 5.11 — Tournament Player Onboarding, Tutorial, Rules Education & First-Time Participant Experience

- Dokumen: `Docs/TOURNAMENT_PLAYER_ONBOARDING_TUTORIAL_RULES_EDUCATION_FIRST_TIME_PARTICIPANT_EXPERIENCE_GATE_5_11.md`.
- Onboarding Android-first mengajarkan alur event, keamanan akun, rules revision, registrasi, consent roster, batas captain, check-in, lobby, fair play, hasil dan dispute.
- Tutorial completion tidak menggantikan identitas, eligibility, persetujuan rules, penerimaan slot roster, check-in, admission, atau klaim reward.
- Setiap pemain menerima slotnya sendiri; captain tidak boleh mengatasnamakan peserta lain. Public Player ID, screenshot, Tournament Pass, push notification dan room code bukan bukti identitas/admission/check-in.
- Status dan perubahan event berasal dari Tournament Authority; hasil final dari Match Authority; sanction dari Moderation Authority; support tidak dapat mengubah hasil, roster, wallet atau identity ownership.
- Tutorial tidak membuka reward, XP, MMR, leaderboard, qualification atau diamond. Semua reward mengikuti owning authority; tidak ada sumber diamond baru.
- Progress edukasi diminimalkan, versioned dan terikat akun terautentikasi. Offline tutorial boleh dibaca, tetapi critical tournament mutations harus online dan divalidasi server.
- Status: dokumentasi/kontrak saja; tidak ada tutorial UI, CMS, API, Unity/Android build, deployment atau pengujian live.


## Gate 5.12 — Tournament Mobile UX, Accessibility, Performance & Low-Bandwidth Optimization

- Dokumen: `Docs/TOURNAMENT_MOBILE_UX_ACCESSIBILITY_PERFORMANCE_LOW_BANDWIDTH_OPTIMIZATION_GATE_5_12.md`.
- Desain Android-first untuk event discovery, registration, team dashboard, Tournament Pass, inbox, onboarding, check-in dan match status; layout responsif, aksesibilitas, teks-first dan progressive loading.
- Cache aman hanya untuk data yang disetujui, terikat akun dan revision/freshness; logout/account switch membersihkan private cache. Cache, screenshot, QR, push, local clock dan Tournament Pass tidak pernah menjadi otoritas.
- Offline hanya read-only untuk konten aman. Consent, registration, check-in, lobby admission, dispute dan reward memerlukan server-authorized mutation. Timeout harus direkonsiliasi idempotently; UI tidak boleh mengklaim sukses tanpa konfirmasi.
- Data Saver, pagination, lazy media, bounded retry, backoff, lifecycle cancellation dan pengurangan polling dirancang untuk jaringan tidak stabil dan hemat baterai.
- Accessibility mencakup screen reader, scalable text, contrast, reduced motion, touch ergonomics dan status non-color-only. Target touch 48dp dan performa adalah proposal untuk validasi, bukan klaim hasil.
- Device matrix, performance budgets, cache TTL, payload caps, SLO, OS support dan release thresholds tetap menunggu benchmark dan persetujuan.
- Status: dokumentasi saja; tidak ada Unity UI, APK, profiler, benchmark, network simulation, accessibility audit, optimization patch atau Android device validation.


## Gate 5.13 — Tournament Quality Assurance, End-to-End Testing, Release Certification & Production Readiness

- Dokumen: `Docs/TOURNAMENT_QUALITY_ASSURANCE_END_TO_END_TESTING_RELEASE_CERTIFICATION_PRODUCTION_READINESS_GATE_5_13.md`.
- Menetapkan QA berlapis: static/source, unit/property, contract/integration, end-to-end, adversarial/security, Android device/accessibility, performance/load, resilience, backup/restore dan rollback.
- Test wajib terikat requirement, source commit, artifact digest, environment, fixture version, timestamp dan bukti. Skip/blocked/unexecuted bukan pass.
- QA/staging menggunakan akun, event dan ledger sintetis; tidak boleh melakukan transaksi uang nyata atau mutasi wallet produksi. Environment dan secret harus terisolasi.
- Validasi 5v5 tepat 10 manusia unik, 5 GARUDA/5 RAJAWALI; invalid/incomplete/disputed match tidak otomatis memfinalisasi hasil atau memajukan bracket.
- Tournament reward diuji melalui Gate 1.5 Wallet Authority secara idempotent; seluruh diamond TopUp dan hadiah turnamen tetap transferable dengan provenance audit. Tidak ada sumber/reward baru.
- Release dossier mengikat source/artifact/config/schema yang persis diuji; memerlukan hasil test, security/privacy review, backup/restore, rollback, monitoring dan persetujuan manusia sesuai peran.
- Release gates berstatus HOLD bila bukti hilang/gagal. Commit GitHub atau dokumen saja tidak berarti siap produksi.
- Status: dokumen QA/governance saja; tidak ada test suite, build Android/server, test report, pentest, load test, restore drill, certification, CI/CD atau production release yang diklaim.


## Gate 5.14 — Tournament Launch Strategy, Soft Launch, Beta Testing, Player Feedback & Controlled Rollout

- Dokumen: `Docs/TOURNAMENT_LAUNCH_STRATEGY_SOFT_LAUNCH_BETA_PLAYER_FEEDBACK_CONTROLLED_ROLLOUT_GATE_5_14.md`.
- Tahapan launch: internal readiness review, private technical alpha, closed opt-in beta, limited production availability, gradual expansion dan general availability. Setiap tahap punya entry/exit criteria dan approval terpisah.
- Internal alpha menggunakan environment dan data sintetis; tidak ada pembayaran nyata, hadiah produksi atau mutasi wallet produksi.
- Beta memerlukan disclosure, opt-in, dukungan support/moderasi, incident owner, feedback triage, privasi dan stop switch. Ukuran cohort, wilayah, durasi dan tanggal tidak ditentukan tanpa bukti, kapasitas dan anggaran.
- Feature flags wajib server-owned, environment-scoped, auditable dan reversible; kill switch tidak boleh merusak match aktif, bracket, ledger atau audit history.
- Feedback bukan bukti untuk menentukan hasil match, sanction atau reward. Jangan meminta password, OTP, token, recovery secret, private chat/voice atau data pribadi berlebihan.
- Monetisasi, paid entry, prize payout, paid Tournament Pass, ads dan sponsorship tidak diaktifkan oleh Gate ini; Gate 5.8 legal/platform/payment approval tetap prasyarat.
- Semua diamond TopUp dan hadiah turnamen tetap transferable dengan provenance audit. Tidak ada sumber diamond baru atau pembatasan transfer berdasarkan sumber.
- Status: dokumen launch governance saja; tidak ada beta, cohort, feature flag service, feedback API, analytics dashboard, production launch atau rollout yang diklaim.


## Gate 5.15 — Tournament Post-Launch Operations, Live Event Monitoring, Community Growth & Continuous Improvement

- Dokumen: `Docs/TOURNAMENT_POST_LAUNCH_OPERATIONS_LIVE_EVENT_MONITORING_COMMUNITY_GROWTH_CONTINUOUS_IMPROVEMENT_GATE_5_15.md`.
- Menetapkan lifecycle operasional pra-event, live event watch, penutupan/settlement, dan post-event closeout. Kesiapan harus berbasis bukti; dependency kritis yang belum terpenuhi berarti HOLD.
- Operations adalah lapisan koordinasi, bukan otoritas pengganti. Match Authority tetap menentukan hasil, Tournament Authority mengelola event/bracket, Wallet satu-satunya ledger diamond, dan Moderation Authority menangani sanksi/appeal.
- Monitoring memakai sinyal agregat yang meminimalkan data pribadi; telemetry klien, laporan komunitas dan unggahan sosial bukan bukti hasil atau pelanggaran.
- Incident pause/recovery harus menjaga match aktif bila aman, bracket/history, idempotency dan ledger. Ketidakpastian integritas menahan advancement/settlement, bukan menebak pemenang.
- Community growth harus transparan, aman, tidak pay-to-win, tanpa promosi menyesatkan atau pengeluaran/provider berbayar tanpa persetujuan dan batas biaya.
- Feedback ditriage, direproduksi di environment uji, dirutekan ke domain owner dan dirilis melalui Gate 5.13/5.14. Feedback tidak memberi reward atau mengubah hasil/sanksi.
- Semua diamond TopUp dan hadiah turnamen tetap transferable dengan provenance audit. Tidak ada sumber diamond baru, pembayaran hadiah, paid entry, iklan atau monetisasi baru.
- Status: dokumen operating model saja; tidak ada live event, dashboard, on-call, community program, API operasional atau production rollout yang diklaim.


## Gate 5.16 — Tournament Business Continuity, Long-Term Sustainability, Governance & Project Risk Management

- Dokumen: `Docs/TOURNAMENT_BUSINESS_CONTINUITY_LONG_TERM_SUSTAINABILITY_GOVERNANCE_PROJECT_RISK_MANAGEMENT_GATE_5_16.md`.
- Menetapkan prinsip tata kelola, hak keputusan, pemisahan tugas untuk tindakan berisiko tinggi, succession maintainer, continuity package, inventaris provider, dan strategi exit vendor.
- Biaya layanan, anggaran, kontrak, staffing, promosi dan infrastruktur berbayar memerlukan persetujuan eksplisit serta batas biaya yang terjangkau. Tidak ada provider, legal entity, anggaran atau pendanaan yang diasumsikan.
- Risk register mencatat pemilik, dampak, kontrol, mitigasi, residual risk dan kondisi stop; dokumen saja tidak menghilangkan risiko.
- Business continuity meliputi maintainer tidak tersedia, outage vendor, lonjakan biaya, korupsi data, kompromi akun, wallet mismatch, server match outage, serta pause/handover/shutdown yang menjaga riwayat dan hak pemain.
- Fiat accounting, sponsor/prize funding dan ledger diamond tetap terpisah. Semua diamond TopUp dan hadiah turnamen tetap transferable dengan provenance audit; tidak ada sumber baru atau pembatasan transfer berdasarkan sumber.
- Status: governance design saja; tidak ada legal entity, budget, kontrak, staffing, continuity drill, provider migration atau produksi yang diklaim.


## Gate 5.17 — Product Roadmap, Development Milestones & Implementation Execution Plan

- Dokumen: `Docs/NUSANTARAFPS_PRODUCT_ROADMAP_DEVELOPMENT_MILESTONES_FEATURE_PRIORITIZATION_IMPLEMENTATION_EXECUTION_PLAN_GATE_5_17.md`.
- Mengubah rancangan Master Project menjadi roadmap berbasis dependensi dan bukti: audit repositori, build/test reproducible, validasi Android, identitas/backend, server match authoritative, matchmaking, Wallet/pembayaran, turnamen, QA, rollout dan operasi.
- Prioritas P0: audit sumber, kemampuan build/test, keamanan identitas, integritas match authoritative, Wallet/payment verification dan perlindungan data. P1: pengalaman inti Android, matchmaking, profil/inventory dan dukungan. P2: ekspansi turnamen, spectator/voice, monetisasi dan pertumbuhan komunitas.
- Semua pekerjaan diberi status Designed, In repository, Built, Tested, Deployed atau Released berdasarkan bukti. Dokumen/commit tidak membuktikan fitur berjalan.
- Kebijakan HP Android dan dana terbatas dipertahankan: pekerjaan repositori dapat dilakukan via GitHub mobile, tetapi kompilasi Unity, APK, server load test dan QA perangkat memerlukan toolchain sesuai. Tidak ada biaya berbayar diasumsikan disetujui.
- Tidak ada tanggal, anggaran, staffing, kapasitas, SLA atau estimasi yang direka. Urutan kerja adalah dependensi, bukan janji kalender.
- Semua diamond TopUp dan hadiah turnamen tetap transferable dengan provenance audit. Mission/Achievement/Ranked diamond tetap diblokir sampai Wallet menyetujui sumber resmi. AttributeEquipment kompetitif tetap nonaktif sampai Gate 1.7 disetujui.
- Status: roadmap dan kontrol eksekusi saja; tidak ada implementasi, build, test, deployment, beta atau release baru yang diklaim.


## WP-A Repository Source Baseline Audit — Gate 5.17

- Audit: `Docs/REPOSITORY_SOURCE_BASELINE_AUDIT_WP_A_GATE_5_17.md`.
- Snapshot branch `feature/faksi-skenario-nusantara`, Git tree commit `b2320f273648bd0e2e1a8504f576c563ec1c72c9`, complete tree (not truncated), 194 files: 79 Assets, 3 Backend, 108 Docs, 1 Packages manifest, 1 ProjectSettings file, README and .gitignore.
- Terdapat 73 file C#, 15 sumber tes EditMode dan 2 test assembly definitions. Keberadaan tes tidak berarti tes telah dijalankan.
- Unity version `6000.3.0f1`; Multiplayer Services package `2.6.0`, Test Framework `1.4.5`, UGUI `2.0.0`. Package resolution belum diuji di Unity Editor.
- Tidak ada scene `.unity`, prefab atau material yang dilacak pada snapshot ini. Prototype scene builder dapat membuat greybox scene dari Unity Editor, tetapi scene hasil generate belum ada di Git tree. Build Settings asset juga belum ada di snapshot.
- Room service menggunakan anonymous authentication dan UGS Multiplayer/Relay untuk session; bukan authoritative dedicated server atau sinkronisasi combat FPS.
- Wallet client service belum memiliki implementasi transport konkret. Dua file SQL wallet adalah draft dan belum dieksekusi/deploy.
- WP-A inventaris source selesai untuk snapshot ini. Import/compile Unity, test runner, build APK dan uji Android tetap BLOCKED sampai tersedia toolchain yang sesuai. Tidak ada hasil runtime/build yang diklaim.


## WP-B — Build & Validation Preflight

- Audit preflight: `Docs/BUILD_VALIDATION_PREFLIGHT_WP_B_GATE_5_17.md`.
- Ditemukan konfigurasi `Assets/Scripts/Player/NusantaraFPS.Player.asmdef` menggunakan `noEngineReferences: true`, padahal script PlayerMobileController memakai UnityEngine. Diubah menjadi `false` pada commit `8511701510b5ccd1fcffbf0f2e9509d6c8fffeec`.
- Ini koreksi konfigurasi berdasarkan inspeksi source; belum diverifikasi oleh Unity compile. Package Manager resolution, assembly compile, test runner, scene generation, Play Mode dan APK masih pending.
- `ProjectSettings/EditorBuildSettings.asset` tidak ada di snapshot; builder prototype akan membuat scene dan menambahkannya ke Build Settings saat dijalankan di Unity Editor. Belum dijalankan.
- Acceptance evidence: editor revision, package resolution, compile log, EditMode report, generated scene, Play Mode checklist, Android artifact digest dan device test. Tanpa bukti tersebut status tetap pending.

## 20. WP-B follow-up — static assembly review

The follow-up source inspection confirms the current assembly-reference intent:
- Player production assembly enables Unity Engine references because player controller source uses UnityEngine APIs.
- Economy production assembly retains `noEngineReferences: true` because inspected Economy contracts/services use System/.NET APIs and no UnityEngine dependency was found.
- Economy and Player EditMode test assemblies remain Editor-only, constrained by `UNITY_INCLUDE_TESTS`, and reference `TestAssemblies` plus their matching production assembly.

No further assembly configuration change was made. These are repository source observations only. Unity compilation, test discovery/execution, scene generation, Play Mode and Android validation remain unverified.

## 21. WP-B blocker — assembly dependency cycle

A deeper source-level review identified a dependency cycle between NusantaraFPS.Player and NusantaraFPS.Economy:
- Economy store contracts consume Player attribute and inventory snapshot types.
- Player loadout/resolver source consumes Economy store catalog/item types.
- The current Economy asmdef has no Player reference; adding references in only one direction would not resolve the reverse dependency safely.

This is recorded as a source-level blocker, not as a compiler result. Before Unity validation, the affected types need a coherent one-directional assembly ownership model (either a single owning assembly or a small shared contracts assembly), with all source/test references updated together. No unsafe one-line asmdef change was made. WP-B remains in source preflight with this refactor open; Unity compilation and tests remain unverified.

## 22. WP-B source refactor — shared Contracts assembly

The source-level Player/Economy dependency cycle has been refactored by adding `Assets/Scripts/Contracts/NusantaraFPS.Contracts.asmdef` and moving these types into the Contracts assembly without changing their namespaces: progression catalog, weapon entitlement, attribute bonus and player inventory snapshot. Economy references Contracts; Player references Economy and Contracts; Player EditMode tests reference Player, Economy and Contracts. Intended graph: Player → Economy → Contracts, plus Player → Contracts.

The refactor is committed to the project branch, but has not been verified by Unity compilation or test execution. Package resolution, compilation, EditMode, scene generation, Play Mode and Android validation remain pending.

## 23. WP-B post-refactor verification note

A post-refactor source inspection rechecked the Economy store contract, Player loadout/resolver/cosmetic files, the relocated Contracts types, and the Economy test sources. The intended dependency graph is one-way: Player → Economy → Contracts, and Player → Contracts; Contracts has no assembly references. Economy's remaining `using NusantaraFPS.Player` is a namespace import for types now owned by Contracts, not a need for a Player assembly reference. No additional asmdef changes were made.

The Git tree has no tracked scenes or prefabs and does not include `.meta` files for the relocated scripts, so Unity serialized references/GUID import behavior remain unverified. Static review is not Unity compilation or test evidence. Unity package resolution, compilation, EditMode execution, scene generation, Play Mode and Android validation remain pending.

## 24. WP-B package/test readiness note

Static package review: Unity Editor target is 6000.3.0f1; Multiplayer Services 2.6.0 is listed by Unity as released for 6000.3. Test Framework is pinned as 1.4.5 in `Packages/manifest.json`, but is a Unity 6.3 core package distributed with the Editor; the resolved version is unknown because `Packages/packages-lock.json` is not tracked. Do not alter this version based on guesswork; resolve packages in the actual target Editor first.

Both test assemblies are Editor-only and constrained by `UNITY_INCLUDE_TESTS`, with `TestAssemblies` enabled. Sampled tests are NUnit-based and do not use UnityEngine directly. This does not establish that Unity discovers or passes them. The tracked repository has no package lock, CI workflow, scenes, or prefabs. Package resolution, compilation, EditMode execution, prototype scene generation, Play Mode, and Android device/build validation remain pending. No build/test success is claimed.

## 25. WP-B Android and prototype scene preflight

Static review confirms the prototype builder is a single local practice-scene generator, while the map validator only checks 18 catalog scene paths and Build Settings. Neither has been run. No tracked Unity scenes/prefabs, `EditorBuildSettings.asset`, `ProjectSettings.asset`, custom Android manifest, Gradle template, keystore, APK or AAB were present in the audited tree. The only tracked ProjectSettings file is `ProjectVersion.txt`. Unity may generate defaults; Android module and SDK/NDK/JDK availability are unknown until inspected in Editor.

Mobile HUD source is runtime-generated, but no visual, touch, safe-area, performance, or physical-device validation has occurred. Detailed checklist: `Docs/ANDROID_BUILD_SETTINGS_AND_PROTOTYPE_SCENE_PREFLIGHT_WP_B_GATE_5_17.md`. Do not claim scene generation, Unity compilation, test pass, APK, or online 5v5 readiness without actual evidence.

## 26. WP-B combat prototype source audit

The local practice stack has a bot spawner/AI, center-screen raycast weapon, player and target health, team identity/spawn markers, TDM timer/score, K/D/A/assist HUD, and mobile touch handlers. It remains a local prototype, not online/server-authoritative gameplay. Static review found and corrected a bot-scoring path issue: team-identified target damage now records assist contributions, and eliminations route through the local player K/D/A/assist + team-score method. Commit `f0bf360de637e325e04e108ea1e8f39c5bfa6f3c`. Unity compile, EditMode, Play Mode, and Android tests remain unrun; do not treat the source correction as runtime-verified.

## 27. WP-B respawn and combat lifecycle audit

Static review checked friendly-fire rejection, death guards, respawn delay/team spawn safety/match-end suppression, practice-bot replacement, AI stop conditions and local match HUD event lifecycle. Corrected `PlayerHealth.RestoreHealth` so healing cannot put health outside the valid range when serialized max health is invalid, and dead players/non-positive heals are ignored. Commit `9328e37f376929ec46da6a911f0972ac1537d5f8`. No Unity compilation or runtime/device tests have been performed; online/server-authoritative behavior remains unimplemented.


## 28. WP-B follow-up — Shared Contracts assembly and GUID stability audit (2026-12-27)

- Audit document: `Docs/SHARED_CONTRACTS_ASSEMBLY_GUID_STABILITY_AUDIT_WP_B_FOLLOWUP.md`.
- Re-fetched the three assembly definitions from the work branch. The declared graph is Player → Economy → Contracts, plus Player → Contracts; Contracts has no references. Player enables Unity Engine references; Economy and Contracts disable them. This is a static configuration observation, not a Unity compile result.
- GitHub Contents API returned 404 for the four moved scripts' expected `.meta` paths under both the new Contracts folder and the old Player folder. This means no tracked metadata file was found at those queried paths; it does not establish the state of any local Unity-generated files.
- Do not invent replacement GUIDs remotely. Unity import, serialized-reference inspection, missing-script/Console review, and any metadata remediation must happen in the actual Unity project with a backup.
- Status remains source audit only. Package resolution, Unity compilation, EditMode tests, scene generation, Play Mode, Android build and device tests are NOT RUN.


## 29. WP-B follow-up — local combat source audit (2026-12-27)

- Audit document: `Docs/LOCAL_COMBAT_SOURCE_AUDIT_WP_B_FOLLOWUP.md`.
- Re-fetched and reviewed the prototype scene builder, PlayerHealth, PlayerMobileController, PlayerWeapon, EnemyChase, TargetHealth, TeamIdentity, PrototypeEnemySpawner, TeamDeathmatchManager, and MobileHUDBuilder from the working branch.
- The source contains a local practice loop: one GARUDA player, four RAJAWALI practice bots, touch movement/look/FIRE/LOMPAT HUD, raycast hit routing, local health/death/respawn, local TDM score/timer/KDA/assists, and a match-result overlay.
- This is not ten connected human players or online 5v5. It has no verified authoritative host/server, replicated movement, server-owned damage/scoring/respawn, production matchmaking, or reconnect.
- Source risks still requiring Unity/device checks: bot line-of-sight mask and collider arrangement; CharacterController obstacle behavior (no NavMesh pathfinding); spawn overlap/radius safety (no LOS/anti-camping/server authority); generated HUD touch ownership, safe area and scaling; and runtime behavior of death/respawn/match-end lifecycle.
- The editor builder creates one local prototype scene and a neutral practice target. The neutral target is damageable but does not represent an enemy combatant or award team score. The generated scene and Build Settings entry are not confirmed until the Editor builder is actually run.
- No code behavior is promoted to runtime-ready based on this audit. Package resolution, Unity compilation, EditMode tests, Editor scene generation, Play Mode, Android build/device testing, backend deployment and online multiplayer testing remain NOT RUN.
- Next gate remains actual Unity 6.3 LTS import/compile and local prototype acceptance checks. Keep the owner's Android-only/low-budget constraint; do not imply a Unity build can be performed from GitHub alone.


## 30. WP-B repository configuration inventory audit (2026-12-27)

- Audit document: `Docs/WP_B_REPOSITORY_CONFIGURATION_INVENTORY_AUDIT_2026-12-27.md`.
- Re-inspected the complete Git tree at commit `afe80df34304a6e543973d06804b4ad473a0d06a` (220 entries; not truncated). Unity target is `6000.3.0f1`; `Packages/manifest.json` exists but `packages-lock.json` does not.
- Only `ProjectSettings/ProjectVersion.txt` is tracked under ProjectSettings. No tracked `.unity` scenes or `.prefab` assets exist; `Assets/Scenes` and `Assets/Prefabs` are absent. Only two `.meta` files are tracked, both unrelated UI metadata. `.github/workflows` is absent in this snapshot.
- Re-fetched the Contracts, Economy, Player and both EditMode test asmdefs. Their declared references and test constraints match the previously documented intended configuration. This remains static inspection, not a Unity compile/test result.
- Decision: do not fabricate package lock, ProjectSettings, Build Settings, scenes, prefabs, GUIDs or Android artifacts from GitHub alone. Keep Unity-dependent acceptance blocked until Unity 6000.3.0f1 can import/compile the project.
- Package resolution, Unity compilation, EditMode execution, scene generation, Play Mode, Android build/device tests, backend deployment and online 5v5 remain NOT RUN.


## 31. WP-B follow-up — multiplayer room and 5v5 source audit (2026-12-27)

- Audit document: `Docs/MULTIPLAYER_ROOM_AND_5V5_SOURCE_AUDIT_WP_B_2026-12-27.md`.
- Re-fetched and reviewed the room session service, immutable roster snapshot, start-readiness validator, deterministic team assignment, roster applier, mobile room UI, package manifest and matchmaking/authoritative roster contracts.
- Existing source supports a Unity Multiplayer Services session/Relay starter with 10-player capacity, public/private setting, optional 8–64 character password, join code, anonymous sign-in and leave. This is not synchronized FPS gameplay.
- Local roster contracts enforce unique account/participant IDs, max 10, locked 5 GARUDA / 5 RAJAWALI, and all-connected readiness. The local pre-start check does not prove host authority, lock the live roster, or start gameplay.
- The current room UI is a basic create/join/status/code/count/leave surface. It does not yet provide live authoritative roster, faction/ready UI or Quick Match queue. The inspected service emits count snapshots after create/join/leave; no live membership update subscription was found in the inspected source.
- Team assignment is deterministic by ordinal account ID, not skill/MMR balanced. Do not invent a rating algorithm or fairness policy.
- No multiplayer-specific EditMode test assembly/source was found in the inspected tree. The package manifest declares Multiplayer Services 2.6.0 but does not directly declare Netcode for GameObjects; network gameplay package resolution/integration must be verified in Unity.
- Quick Match runtime, authoritative room API/database, server-owned lock/start, dedicated authoritative combat, reconnect handling, live roster feed and replicated movement/combat remain unimplemented or unverified.
- Next safe sequence: add pure roster/session contract tests; implement trusted identity and room authority; add live roster/readiness UI; select/verify network gameplay stack; then authoritative server combat and only afterward Quick Match allocation. Keep all Unity compile/service/device claims pending actual test evidence.
- Status: source audit complete; Unity compile, multiplayer tests, live session tests, two-device tests, dedicated server and online 5v5 NOT RUN.


## 32. WP-B follow-up — multiplayer testability and assembly boundary (2026-12-27)

- Audit document: `Docs/WP_B_MULTIPLAYER_TESTABILITY_ASSEMBLY_BOUNDARY_AUDIT_2026-12-27.md`.
- Confirmed the repository has Contracts, Economy and Player production asmdefs and Economy/Player EditMode test asmdefs, but no dedicated Multiplayer asmdef.
- Multiplayer source under `Assets/Scripts/Multiplayer/` currently belongs to Unity's predefined assembly because no asmdef exists there. A new conventional test asmdef cannot directly reference predefined `Assembly-CSharp`.
- Multiplayer contracts depend on `GameTeam` from Combat; the roster applier additionally depends on `TeamIdentity : MonoBehaviour` from Combat. Adding a Multiplayer asmdef in isolation would therefore risk invalid assembly dependency direction.
- Decision: do not add a speculative Multiplayer test asmdef or claim tests exist. First establish the production assembly boundary, preserve enum numeric values/legacy aliases, then add executable EditMode tests for roster validation, locked 5/5 readiness, deterministic assignment and safe roster application.
- Unity compile, test discovery and test execution remain NOT RUN.


## 33. WP-B follow-up — shared GameTeam contract extraction (2026-12-27)

- Moved the shared `GameTeam` enum from `Assets/Scripts/Combat/GameTeam.cs` to `Assets/Scripts/Contracts/GameTeam.cs`, placing it inside the existing `NusantaraFPS.Contracts` assembly.
- Preserved explicit numeric values: `Garuda = 0`, `Rajawali = 1`; preserved legacy aliases `Aparat`, `KelompokLawan`, `Blue`, and `Red` with the same numeric mapping.
- Removed the former Combat enum source file after creating the Contracts source file. Existing scripts can continue referencing the global `GameTeam` type because the Contracts asmdef is auto-referenced by predefined Unity assemblies.
- This is a source-level dependency preparation only. It has NOT been compiled or validated in Unity 6.3; serialized asset compatibility and all script references remain pending Editor verification.
- Next: isolate pure multiplayer contract files from Unity Services/session and `TeamIdentity` adapters, then create the dedicated multiplayer runtime/test assembly boundary without introducing a reference from an asmdef assembly back to predefined `Assembly-CSharp`.


## 34. WP-B follow-up — isolated multiplayer contracts and EditMode test source (2026-12-27)

- Moved the pure C# room roster snapshot, room start readiness, and deterministic team assignment sources into `Assets/Scripts/Multiplayer/Contracts/`.
- Added `NusantaraFPS.Multiplayer.Contracts.asmdef`, referencing `NusantaraFPS.Contracts` and disabling engine references. The session service and `TeamIdentity` roster applier remain outside this assembly because they depend on Unity Services/Combat runtime types.
- Added `Assets/Tests/EditMode/Multiplayer/NusantaraFPS.Multiplayer.Contracts.Tests.asmdef`, referencing Contracts and Multiplayer.Contracts with Unity TestAssemblies enabled.
- Added `NusantaraMultiplayerContractTests.cs` with source tests for participant validation, partial unlocked rosters, duplicate identities, locked 10-player 5/5 rules, complete team assignment, all-connected readiness, deterministic assignment, and invalid assignment input.
- The test suite is source-only at this point. Unity Editor import, C# compilation, test discovery and NUnit execution are all NOT RUN. Do not interpret added test source as passing tests.


## 35. WP-B follow-up — multiplayer contract edge-case test coverage (2026-12-27)

- Expanded `NusantaraMultiplayerContractTests.cs` from 8 to 13 NUnit test methods.
- Added edge-case source coverage for negative roster versions, blank room IDs, null roster input, null participants, roster over-capacity, defensive snapshot copying/read-only participant collection, null/unlocked readiness, and null/blank team-assignment IDs.
- Existing coverage remains for duplicate IDs, locked 10-player 5/5 requirements, all-connected readiness, deterministic team assignment, and invalid player counts.
- This improves intended test coverage only. Unity import/compile, EditMode discovery and NUnit execution remain NOT RUN; no test is claimed to pass.


## 36. WP-B follow-up — TeamIdentity enum input guards (2026-12-27)

- Audited `TeamIdentity`, `FactionType`, and `NusantaraTeamRosterApplier`.
- `NusantaraTeamRosterApplier` validates ten assignments, ten identity entries, recognized team values, five players per team, present identity mappings, and distinct Unity player objects before applying any team changes.
- Hardened `TeamIdentity.SetTeam` to reject values other than Garuda/Rajawali and `SetFaction` to reject undefined `FactionType` values. This prevents invalid enum values from being silently stored or mapped to Rajawali.
- Existing aliases in `GameTeam` remain numerically compatible and resolve to Garuda/Rajawali.
- Security boundary remains unchanged: public local setters and the applier do NOT authenticate users, establish server authority, or prevent a modified client from changing its local state. Only a trusted authoritative match service may decide and publish assignments.
- No Unity compilation, Play Mode, EditMode execution, Android build, or live multiplayer test was performed.


## 37. WP-B follow-up — canonical player ID normalization for team assignment (2026-12-27)

- `NusantaraTeamAssignment.TryCreateBalancedTeams` now trims each player ID before uniqueness checks, sorting, and assignment dictionary creation.
- IDs that differ only by leading/trailing whitespace are rejected as duplicates after normalization; blank/whitespace-only IDs remain invalid.
- Added two EditMode test methods for canonical trimmed assignment keys and duplicate-after-trim rejection. The contract test source now contains 15 test methods.
- This closes an identifier canonicalization gap in the local assignment helper. It does not establish account authentication, bind IDs to authenticated Unity session members, or create server authority.
- Unity import/compile, EditMode discovery/execution, Android build, and online multiplayer remain NOT RUN.


## 38. WP-B follow-up — room-to-player identity binding audit (2026-12-27)

- Audit document: `Docs/WP_B_ROOM_TO_PLAYER_IDENTITY_BINDING_AUDIT_2026-12-27.md`.
- Re-inspected the room service pre-start check, immutable room roster, readiness validator, deterministic assignment helper, roster applier, and TeamIdentity.
- Confirmed local checks cover roster shape, unique account/participant IDs, ten-player 5/5 assignment, all-connected readiness, non-null TeamIdentity mappings, and distinct spawned player objects.
- Identified an integration gap: `TryValidateCurrentRoomStart` compares room and roster counts but does not compare the roster's actual account/participant membership set with authenticated members of the active Unity session.
- The roster applier's string-keyed dictionaries do not formally identify whether keys are account IDs or session participant IDs, nor does the method bind those keys to the trusted room snapshot.
- Decision: before connecting the applier to live session data, define a canonical authenticated account-ID key, retain session participant IDs separately, and require exact set equality among trusted session membership, locked roster, assignment map, and spawned player identities. Display names must never be used as identity keys.
- This is an audit and design gate, not a security fix or deployed backend. No identity-binding implementation, host authorization, backend authority, or live membership verification was added.
- Unity import/compile, NUnit discovery/execution, Play Mode, Android build, and live multiplayer tests remain NOT RUN.


## 39. WP-B follow-up — pure room identity-binding contract (2026-12-27)

- Added `Assets/Scripts/Multiplayer/Contracts/NusantaraRoomIdentityBinding.cs` to keep identity-set validation inside the pure Multiplayer.Contracts assembly.
- Added an immutable session identity pair model separating stable AccountId from session-scoped ParticipantId.
- The binding validator requires a locked/ready ten-player roster; exact unique AccountId/ParticipantId pairs from trusted session membership; exact account-keyed team assignments matching the roster; and an exact, unique spawned-player AccountId set.
- Added five NUnit test methods covering valid exact binding, participant-ID mismatch, missing/extra assignment account, assignment-team mismatch, and missing/duplicate spawned-player identity. The test source now contains 20 methods.
- Security boundary: the validator only checks consistency of supplied values. The future caller must source session membership from a verified trusted Unity session/backend adapter. No client-provided values become trusted merely by passing this validator.
- The existing room service and roster applier have NOT yet been wired to this contract. No authentication, host authorization, authoritative backend, or online gameplay was implemented.
- Source changes and documentation are recorded in `Docs/WP_B_PURE_ROOM_IDENTITY_BINDING_CONTRACT_2026-12-27.md`. Unity import/compile, NUnit discovery/execution, runtime integration, Android build, and two-device multiplayer tests remain NOT RUN.


## 40. WP-B follow-up — identity-binding edge-case review (2026-12-27)

- Audit document: `Docs/WP_B_IDENTITY_BINDING_EDGE_CASE_REVIEW_2026-12-27.md`.
- Extended `NusantaraMultiplayerContractTests.cs` with three test methods: reject null/duplicate trusted session identities (AccountId and ParticipantId), reject non-canonical padded assignment keys, and verify spawned AccountId trimming while rejecting blank IDs.
- Re-fetched the updated test source and counted 23 `[Test]` attributes. This is source coverage only, not a test-pass claim.
- Static review confirms the binding contract requires exact AccountId-to-ParticipantId pairs, canonical account-keyed assignments, and an exact spawned-player AccountId set. Spawned IDs are normalized by trimming; assignment dictionary keys remain strict canonical keys.
- `Dictionary.TryAdd` compatibility with the target Unity 6.3 API profile is expected but remains unverified until Editor import/compile.
- Integration gap remains: `NusantaraRoomService` does not yet provide a verified trusted AccountId/ParticipantId membership adapter, and `NusantaraTeamRosterApplier` is not wired to the binding contract. Do not treat client-supplied membership as trusted.
- Unity import/compile, NUnit discovery/execution, runtime session integration, Android build/device testing, backend deployment, and online 5v5 remain NOT RUN / NOT IMPLEMENTED.


## 41. WP-B follow-up — ordinal assignment identity-key enforcement (2026-12-27)

- Audit document: `Docs/WP_B_ORDINAL_IDENTITY_KEY_ENFORCEMENT_2026-12-27.md`.
- Hardened `NusantaraRoomIdentityBinding.TryValidate`: assignment dictionary keys are now independently checked using ordinal comparison and must exactly equal the locked roster AccountId set. Blank, padded, unexpected, or differently-cased keys are rejected even if a caller supplies a case-insensitive dictionary comparer.
- Added a test method that supplies a case-insensitive assignment dictionary with a differently-cased key and expects rejection.
- Re-fetched the committed test source and confirmed 24 `[Test]` attributes. This is source count only; no test pass is claimed.
- The room service still lacks a verified trusted AccountId-to-ParticipantId adapter, and the roster applier is not yet wired to the identity-binding contract. This source-level hardening does not authenticate clients or establish host/server authority.
- Unity import/compile, NUnit discovery/execution, runtime integration, backend deployment, Android build/device testing, and online 5v5 remain NOT RUN / NOT IMPLEMENTED.


## 42. WP-B follow-up — trusted session identity source audit (2026-12-27)

- Audit document: `Docs/WP_B_TRUSTED_SESSION_IDENTITY_SOURCE_AUDIT_2026-12-27.md`.
- Re-fetched and inspected `NusantaraRoomService`, `NusantaraRoomIdentityBinding`, roster/readiness contracts, `NusantaraTeamRosterApplier`, room UI, and package manifest.
- Confirmed `NusantaraRoomService` signs in anonymously and retains an `ISession`, but does not enumerate session members or map them to roster AccountIds. Its pre-start validation checks capacity/count/readiness only.
- Official Unity Multiplayer Services documentation defines a session Player ID as the Unity Authentication Player ID and lists `Players` as service-managed session membership. It does not justify inventing a separate session-scoped participant ID. The official docs also distinguish member `ISession`, host-only `IHostSession`, and server-level `IServerSession`; session events can be unreliable/out of order.
- Decision: keep Nusantara's internal `AccountId` separate unless the project explicitly adopts Unity Authentication Player ID as its canonical account key. A trusted account service/mapping is required before the existing AccountId-to-ParticipantId binding can be wired. Never use display names or client-submitted identity lists as trusted membership.
- Exact C# session-player member fields and compatibility with resolved Multiplayer Services 2.6.0 remain to be confirmed inside Unity 6.3; repository package lock/source and Editor compilation were unavailable. No guessed adapter was added.
- This section changed documentation only. No Unity compile, NUnit execution, live session test, backend deployment, Android build, or online 5v5 test was performed.
- Next gate: inspect the resolved 2.6.0 package API in Unity, decide the trusted Unity Player ID ↔ Nusantara AccountId mapping, then implement and test a session-membership adapter plus authoritative host/server checks.


## 43. WP-B follow-up — account identity mapping contract (2026-12-27)

- Contract document: `Docs/WP_B_ACCOUNT_IDENTITY_MAPPING_CONTRACT_2026-12-27.md`.
- Confirmed from official Unity documentation that Unity Authentication Player ID is the authenticated player identifier and that Multiplayer Services session Player ID is that same Unity Authentication Player ID; the session `Players` collection is service-managed.
- Defined explicit identity semantics for the existing pure room contract: `ParticipantId` represents the Unity Player ID in the current session; `AccountId` represents a separate stable Nusantara Account ID issued/owned by a trusted Nusantara backend.
- Defined the required trusted mapping direction as UnityPlayerId → NusantaraAccountId. Backend must verify Unity-issued credentials and derive the Player ID from verified claims; it must not trust a client-supplied Player ID/Account ID pair.
- Defined the join/membership validation flow, account-linking/recovery requirements, backend uniqueness/audit constraints, fail-closed behavior, and acceptance criteria for a future adapter.
- No runtime source was changed. No deployed Nusantara identity backend, token verification endpoint, session membership adapter, Unity package resolution/compile, NUnit execution, live session test, Android build, or online 5v5 was performed.
- Next gate: resolve Multiplayer Services 2.6.0 in Unity 6.3 and verify the exact `ISession.Players` API; then implement a read-only membership adapter and backend mapping only against verified SDK/API behavior.


## 44. WP-B follow-up — session membership adapter design (2026-12-27)

- Design document: `Docs/WP_B_SESSION_MEMBERSHIP_ADAPTER_DESIGN_2026-12-27.md`.
- Re-inspected the current room service, identity-binding contract, roster/readiness contracts, and package manifest (Multiplayer Services 2.6.0).
- Confirmed Unity's SDK-managed session Players collection represents current members and is updated as players join/leave. Player lifecycle events include joined, leaving, left, properties changed, and removed-from-session.
- Confirmed SDK updates its local ISession state before firing events, but event delivery may be unreliable or out of order. The designed adapter therefore treats events as invalidation signals and reconciles from the latest current-membership snapshot.
- Defined a future read-only NusantaraSessionMembershipAdapter boundary: read SDK player IDs, resolve them through the trusted backend to Nusantara Account IDs, create immutable AccountId/ParticipantId records, and fail closed on missing/duplicate/unmapped identities.
- Clarified Multiplayer Services 2.6.0 WithPlayerMapping maps NGO client IDs to session player IDs only; it is not Nusantara Account ID mapping. Current manifest does not directly declare Netcode for GameObjects, so no NGO-specific option was enabled.
- Runtime implementation remains gated on resolving package 2.6.0 in Unity 6.3 and verifying concrete player/event API signatures. No runtime source changed; no backend endpoint deployed, Unity compile, NUnit execution, live session test, Android build, or online 5v5 test was performed.
- Next gate: verify exact SDK API in Unity, implement read-only membership adapter and pure reconciliation tests, then add trusted backend batch identity resolution.


## 45. WP-B follow-up — backend batch identity resolution contract (2026-12-27)

- Contract document: `Docs/WP_B_BACKEND_BATCH_IDENTITY_RESOLUTION_CONTRACT_2026-12-27.md`.
- Defined the minimum secure backend contract for mapping Unity Authentication Player IDs to stable Nusantara Account IDs. Existing semantics remain ParticipantId = Unity Player ID and AccountId = Nusantara Account ID.
- Critical trust-boundary decision: a player's Unity idToken proves only the token owner's identity. The public client endpoint is self-resolution only (`POST /v1/me/account)); it accepts a bearer idToken and derives Player ID from verified claims, never from a request-body identifier.
- Defined a separate server-to-server batch endpoint (`POST /internal/v1/rooms/{roomId}/identity-resolution`) for a trusted room/match authority. An ordinary player token cannot authorize this endpoint. A client-submitted list of ten IDs is not a trusted membership snapshot.
- Documented Unity idToken verification requirements: JWKS signature validation, expected signing algorithm/key ID, exp/nbf, issuer validation when present, configured project/environment scope, and deriving the principal from verified claims. Unity docs describe project_id and iss as optional claims; actual token shape for the configured project/environment must be confirmed before production.
- Defined suggested persistence constraints, atomic/idempotent mapping creation, audit requirements for linking/recovery, rate limits, replay/stale-snapshot protection, fail-closed errors, and acceptance tests.
- The exact server-side authority that obtains the current Unity session member list remains unresolved and must be verified against the chosen Multiplayer Services architecture. Client-side room membership alone cannot authorize a production batch resolution.
- Documentation only: no backend source, SQL migration, hosting provider, database, endpoint, credentials, or secrets were created/configured. No Unity compile, NUnit/backend tests, deployment, live session, Android build, or online 5v5 test was performed.
- Next gate: audit existing Backend/ wallet/account artifacts and align this contract without creating a duplicate account system; then select a low-cost hosting/runtime only after cost, secret management, and authority requirements are understood.

- Audit addendum: existing `Docs/DIAMOND_WALLET_BACKEND_API.md` already derives sender identity from a verified token, but its conceptual `player_id` columns do not yet say whether they mean Unity Player ID or Nusantara Account ID. Decision for future durable game data: Nusantara Account ID is the canonical owner key for wallet, ledger, profile, and progression; Unity Player ID remains an authentication identity mapped to that account. Update the wallet schema contract before implementation so transfer recipients and wallet ownership resolve to Account IDs. No wallet schema/source was changed.


## 46. WP-B follow-up — backend wallet/account schema audit (2026-12-27)

- Audit report: `Docs/WP_B_BACKEND_WALLET_ACCOUNT_SCHEMA_AUDIT_2026-12-27.md`.
- Audited the wallet backend draft, OpenAPI draft, Unity wallet DTO, room identity-binding contract, package manifest, and Section 45 identity-resolution contract on `feature/faksi-skenario-nusantara`.
- Probed `Backend/README.md`, `Backend/schema.sql`, `Backend/migrations/001_initial_schema.sql`, and `Backend/openapi.yaml`; all returned 404. This establishes those expected paths are absent, not that every possible backend artifact has been exhaustively enumerated.
- Confirmed wallet API/OpenAPI are drafts only; OpenAPI server remains `example.invalid`; no production endpoint is configured.
- Found a naming mismatch: the wallet draft used `playerId` / `recipientPlayerId` while identity decisions distinguish Unity Player ID (authentication principal / room ParticipantId) from stable Nusantara Account ID.
- Decision: canonical durable owner key for wallet, ledger, transfer sender, and transfer recipient is Nusantara Account ID. Unity Player ID remains in the dedicated identity mapping and is not a wallet owner key.
- Updated `Docs/DIAMOND_WALLET_BACKEND_API.md` to use `accountId`, `recipientAccountId`, and `account_id` terminology, and documented the DTO migration gate.
- Updated `Docs/DIAMOND_WALLET_OPENAPI.yaml` to use `accountId` and `recipientAccountId`, with an explicit identity distinction note.
- The C# DTO source still exposes legacy serialized field names `playerId` and `recipientPlayerId`. These were intentionally not renamed until all references, serializers, UI bindings, tests, and compatibility implications are audited and compiled together.
- No backend source, SQL migration, database/provider, production endpoint, secret, or payment integration was created. No Unity compile, NUnit/backend test, deployment, live session, Android build, or online 5v5 test was performed.
- Next gate: audit every C# reference to legacy wallet DTO fields, design safe recipient lookup by Nusantara Account ID, then perform a coordinated DTO/wire migration and provider-specific schema design after backend selection.


## 47. WP-B follow-up — wallet DTO identity reference audit (2026-12-27)

- Audit report: `Docs/WP_B_WALLET_DTO_REFERENCE_AUDIT_2026-12-27.md`.
- Reviewed wallet source and tests: `DiamondWalletContracts.cs`, `DiamondWalletService.cs`, `IDiamondWalletTransport.cs`, `NusantaraDiamondTransferContracts.cs`, `NusantaraDiamondWalletContracts.cs`, wallet EditMode tests, Economy asmdefs, plus store and weapon contract files.
- Found two parallel wallet DTO families:
  - `DiamondWalletContracts.cs`: `playerId`, `recipientPlayerId`, and `TopUp` / `TournamentReward`.
  - `NusantaraDiamondTransferContracts.cs` / `NusantaraDiamondWalletContracts.cs`: `recipientPlayerId`, `counterpartyPlayerId`, no owner Account ID on wallet snapshot, and `Purchased` / `TournamentPrize`.
- The two bucket vocabularies represent similar business origins but are distinct serialized enum names. They must be mapped explicitly at a versioned boundary, not assumed interchangeable because their integer values align.
- Confirmed transfer request DTOs omit sender identity, which remains required: backend derives sender from verified authentication and clients must never submit senderAccountId.
- Reaffirmed canonical durable identity: Nusantara Account ID for wallet owner, ledger owner, transfer destination, and counterparty; Unity Player ID remains authentication identity / room ParticipantId.
- Recommended canonical wire names: `accountId`, `recipientAccountId`, `counterpartyAccountId`; no client-supplied sender field. Both TopUp and TournamentReward diamond buckets remain transferable with source provenance preserved; ordinary matches do not grant diamonds.
- C# source migration intentionally deferred because DTOs are public serializable fields and a breaking rename can affect serializers, UI, tests, and external transports. Need complete reference inventory, one canonical DTO family, versioned rollout/compatibility decision, and coordinated test/compile.
- Recursive repository tree enumerated 82 tracked C# files. A full-content scan of all 82 could not complete within the connected GitHub tool-call limit; report does not claim a repository-wide exhaustive reference scan. Reviewed wallet-related source/test files were fetched in full.
- No C# source, tests, scene, prefab, serialized asset, or package manifest changed. No Unity compile, NUnit run, serializer compatibility test, backend test, or Android build was performed.
- Next gate: Section 48 consolidates the duplicate wallet contract families into one versioned canonical DTO contract after full reference inventory, then updates C# and tests atomically.


## 48. WP-B follow-up — canonical wallet DTO consolidation design (2026-12-27)

- Design report: `Docs/WP_B_CANONICAL_WALLET_DTO_CONSOLIDATION_DESIGN_2026-12-27.md`.
- Re-inspected complete current-branch contents of the two wallet DTO families, the wallet service and transport interface, store contracts, wallet EditMode tests, and Section 47 report.
- Confirmed the active `DiamondWalletService` / `IDiamondWalletTransport` implementation is coupled to the general `DiamondWalletSnapshot`, `DiamondTransferRequest`, and `DiamondTransferResult` family. The Nusantara-branded transfer and history contracts form a second independent family; they are not interchangeable.
- Confirmed two bucket vocabularies exist: `TopUp/TournamentReward` and `Purchased/TournamentPrize`. Their integer values do not establish wire compatibility. Explicit versioned mapping is required.
- The current branch recursive Git tree was enumerated with `truncated=false` and lists 82 C# paths. GitHub code search is indexed against the default branch, so empty search results cannot establish that this feature branch has no references. The full content scan remains incomplete.
- Canonical identity semantics reaffirmed: `accountId` is durable Nusantara wallet owner; `recipientAccountId` is transfer destination; `counterpartyAccountId` is optional ledger counterparty. No client-supplied sender field; backend derives sender from verified authentication.
- Canonical economy semantics reaffirmed: `TopUp` and `TournamentReward` both remain transferable; original source bucket/provenance is retained in debit and credit ledger postings; ordinary matches grant no diamonds.
- Defined target responsibilities for one wallet snapshot, one transfer request/result, one ledger entry shape, and one transaction history shape. Avoid parallel public DTO families and avoid conflating wire DTOs with UI view models.
- Defined migration gates: full branch-specific C# and serializer/UI/backend reference inventory; legacy payload provenance and compatibility decision; explicit wire version; atomic DTO/service/transport/UI/test/OpenAPI migration; new tests; Unity 6.3 compile and EditMode execution.
- No runtime C# or test source changed. No serialized assets, scenes, prefabs, package manifest, database, backend, endpoint, payment integration, or production config changed. No Unity compile, NUnit run, serializer test, backend test/deployment, Android build, or online 5v5 test was performed.
- Next gate: Section 49 completes the branch-specific reference inventory in deterministic batches and prepares an exact atomic source migration. If the full inventory cannot be completed, defer runtime renames rather than claiming safety.


## 49. WP-B follow-up — branch-specific wallet C# reference inventory (2026-12-27)

- Inventory report: `Docs/WP_B_WALLET_CSHARP_REFERENCE_INVENTORY_2026-12-27.md`.
- Read the current feature branch recursive Git tree; GitHub returned `truncated=false`. The correct count is **75 tracked C# files**. This supersedes the earlier Section 47 estimate of 82 files.
- Fetched and scanned all 75 tracked C# file contents in deterministic batches for wallet DTO names, legacy recipient/counterparty fields, and account/player identity field names.
- Identified seven direct wallet DTO C# consumers: `DiamondWalletContracts.cs`, `DiamondWalletService.cs`, `IDiamondWalletTransport.cs`, `NusantaraDiamondTransferContracts.cs`, `NusantaraDiamondWalletContracts.cs`, `DiamondWalletContractsTests.cs`, and `DiamondWalletServiceTests.cs`.
- Confirmed the active wallet service and transport are coupled to the general `DiamondWallet*` DTO family. The Nusantara-branded family is not wired into the inspected service/transport, but remains public source and needs an explicit deprecation/versioned-adapter decision after external and non-C# references are checked.
- Other `playerId` fields exist in profile, progression, inventory, achievement, leaderboard, season, and entitlement contracts. These are not wallet DTO fields and must not be globally renamed. Their semantics require a separate identity-contract review.
- Reaffirmed wallet identity vocabulary: `accountId`, `recipientAccountId`, `counterpartyAccountId`; sender is backend-derived from verified authentication. Both TopUp and TournamentReward remain transferable, with source provenance retained; ordinary matches grant no diamonds.
- Explicitly corrected prior file-count estimate: Section 47 mentioned 82 C# files, while the current branch recursive tree is complete and enumerates 75. This correction is recorded in the report.
- No C# source, tests, serialized assets, scenes, prefabs, package manifest, backend, database, or endpoint changed. No Unity compile, NUnit run, serializer compatibility test, backend deployment, Android build, or online 5v5 test was performed.
- Inventory is complete for the 75 tracked C# files in this observed branch tree; external consumers, untracked local files, and non-C# serialized payloads remain outside this scan.
- Next gate: Section 50 inspects exact DTO serialization and API/OpenAPI compatibility, then prepares one atomic migration for confirmed direct consumers. Do not rename unrelated profile/progression `playerId` fields.


## 50. WP-B follow-up — wallet DTO serialization and wire-compatibility audit (2026-12-27)

- Audit report: `Docs/WP_B_WALLET_DTO_SERIALIZATION_WIRE_COMPATIBILITY_AUDIT_2026-12-27.md`.
- Inspected the active general wallet DTOs, Nusantara-branded duplicate DTOs, wallet service, transport interface, both wallet EditMode test files, package manifest, wallet API markdown, and OpenAPI draft.
- Confirmed wallet DTO classes use `[Serializable]` and public fields, but this annotation alone does not define the HTTP JSON serializer, naming policy, enum representation, null/missing behavior, or wire-version negotiation.
- Confirmed `DiamondWalletService` delegates to `IDiamondWalletTransport`; the interface has no concrete HTTP implementation, JSON serialization, endpoint, authentication-header implementation, or wire-version negotiation.
- Wallet EditMode tests use a fake transport and do not test JSON round-trips or OpenAPI compatibility. The manifest does not directly declare a JSON serializer package; this is not proof that no serializer is available elsewhere or transitively.
- Confirmed the API markdown and OpenAPI are draft-only; OpenAPI still points to `wallet-api.example.invalid`. No production wallet endpoint is established.
- Found documentation mismatches to resolve before implementation: OpenAPI requires `accountId` on each wallet snapshot, while nested sample snapshots in the markdown omit it; OpenAPI models only accepted transfer results, while C# and markdown also describe rejection/error results.
- Decision: do not rename public C# DTO fields yet. Keep canonical wallet identity as Nusantara Account ID (`accountId`, `recipientAccountId`, `counterpartyAccountId`), with sender derived only from verified backend authentication. Never accept a client-supplied sender identity.
- Preserve economy rules: both TopUp and TournamentReward diamonds are transferable, source bucket provenance must remain unchanged through debit/credit, and ordinary matches grant no diamonds.
- Before runtime migration, choose and pin the transport serializer and wire version; define enum encoding, field naming, null/unknown-field handling, int64 handling, error mapping, and idempotency behavior. Select one canonical DTO family or retain the second only behind an explicit versioned adapter.
- No C# source/tests, serializer, backend, endpoint, database, or payment integration changed or was created. No JSON round-trip, OpenAPI validation, Unity 6.3 compile, NUnit run, backend deployment, Android build, or online 5v5 test was performed.
- Section 50 completes the focused wallet serialization/transport audit only. It does not complete wallet implementation; runtime renaming remains gated on an actual transport, serializer, versioned contract, and trusted backend.
- Next gate: reconcile the API markdown and OpenAPI draft, decide stable string bucket values and response/error envelopes, then design a versioned transport contract before implementing the backend or client serializer.


## 51. WP-B follow-up — wallet wire contract v1 alignment (2026-12-27)

- Alignment report: `Docs/WP_B_WALLET_WIRE_CONTRACT_V1_ALIGNMENT_2026-12-27.md`.
- Updated `Docs/DIAMOND_WALLET_BACKEND_API.md` and `Docs/DIAMOND_WALLET_OPENAPI.yaml` to align the proposed v1 wallet wire contract.
- Defined `/v1` as the URL version, JSON UTF-8/`application/json`, case-sensitive camelCase fields, explicit string bucket values `TopUp` and `TournamentReward`, int64 integer balances/amounts, required-field validation, and rejection of unknown properties.
- Required `Idempotency-Key` header to equal body `requestId`; retries must preserve the exact key and payload.
- Wallet snapshots carry server-derived Nusantara `accountId`. The transfer success response contains `accepted: true`, `transactionId`, and `senderWallet` only.
- Removed recipient wallet balance disclosure from the proposed transfer response. The recipient retrieves their own balance through authenticated `GET /v1/wallet`.
- Documented non-2xx error envelope/status mapping for malformed requests, authentication, idempotency conflicts, business-rule rejection, rate limits, and temporary outages.
- Reaffirmed sender identity is derived from verified authentication and mapped to Nusantara Account ID; no sender ID is client-controlled.
- Economy rules remain: TopUp and TournamentReward are both transferable, bucket provenance is preserved exactly across debit/credit, and ordinary matches grant no diamonds.
- Compatibility gate: current C# DTOs still include legacy `recipientPlayerId` and `recipientWallet`; no C# runtime migration occurred. The future migration must update DTOs, transport, serializer, UI, tests, and contract together.
- Re-fetched the modified Markdown and OpenAPI files after commit and verified the transfer response no longer exposes `recipientWallet`. No OpenAPI validator, serializer tests, Unity compile, NUnit execution, backend deployment, Android build, or online 5v5 test was performed.
- No backend, database, production endpoint, credentials, payment integration, or runtime C# source was created/changed.
- Section 51 aligns documentation only; wallet transfer is not implemented or launched.
- Next gate: define canonical C# DTO migration mapping and golden JSON payload fixtures for v1, then implement only after a trusted backend and serializer choice are available.


## 52. WP-B follow-up — canonical wallet DTO v1 migration map (2026-12-27)

- Migration map: `Docs/WP_B_CANONICAL_WALLET_DTO_V1_MIGRATION_MAP_2026-12-27.md`.
- Re-fetched and inspected all seven direct wallet C# files identified by Section 49: general wallet DTOs, wallet service, transport interface, duplicate Nusantara DTO files, and both wallet EditMode test files.
- Confirmed the active `DiamondWalletService` and `IDiamondWalletTransport` use the general `DiamondWallet*` DTO family; the separate Nusantara-branded DTO family is not wired into this service/transport in the inspected branch.
- Mapped legacy wallet identity fields to canonical v1 names: snapshot/ledger owner `playerId` → `accountId`; transfer recipient `recipientPlayerId` → `recipientAccountId`; optional ledger counterparty → `counterpartyAccountId`. These names must carry stable Nusantara Account IDs, never raw Unity Player IDs.
- Mapped transfer result to the Section 51 response contract: success only (`accepted: true`, `transactionId`, `senderWallet`); no `recipientWallet` disclosure. Non-2xx error envelopes are handled separately by the transport.
- Defined explicit string bucket mapping only: `TopUp` ↔ `TopUp`, `TournamentReward` ↔ `TournamentReward`; duplicate-family names `Purchased` and `TournamentPrize` require a deliberate adapter and must not be equated by enum integer values.
- Bounded the active migration to seven direct C# consumer files. The two Nusantara-branded files must be explicitly deprecated or retained behind a tested adapter after non-C#/external consumer review. Unrelated profile/progression `playerId` fields must not be globally renamed.
- Listed JSON golden-payload, header/body idempotency, error mapping, account identity, source-bucket provenance, null/unknown-field, and Unity test requirements.
- No C# source or tests changed. No serializer selected, JSON tests, OpenAPI validator, Unity compile, NUnit run, backend deployment, Android build, or online 5v5 test was performed.
- Section 52 completes the design-level field mapping only. Runtime migration remains blocked until serializer choice and duplicate DTO consumer status are resolved.
- Next gate: inspect non-C# references and repository asset/fixture formats for the duplicate DTO family, then choose an explicit serializer implementation/version before the atomic C# migration.


## 53. WP-B follow-up — wallet non-C# reference and schema identity audit (2026-12-27)

- Audit report: `Docs/WP_B_WALLET_NON_CSHARP_SCHEMA_IDENTITY_AUDIT_2026-12-27.md`.
- Performed a focused audit of wallet/economy documentation and both PostgreSQL SQL drafts, in addition to the Section 49 tracked C# inventory. This was not an exhaustive scan of every non-C# file or external consumer.
- Found and corrected stale transfer service contract wire names: request recipient is now `recipientAccountId`; source bucket is `sourceBucket`; canonical v1 strings are `TopUp` and `TournamentReward`. Sender remains derived from verified authentication.
- Updated the tournament/economy ledger documentation to use `accountId` and optional `counterpartyAccountId`, and clarified `recipientAccountId` for transfer intent.
- Confirmed SQL draft storage buckets `top_up` and `tournament_reward` align semantically with the v1 buckets. However, SQL draft columns still use legacy `player_id` naming. Both SQL drafts now explicitly state that these columns must represent stable internal Nusantara Account IDs, never Unity Authentication Player IDs.
- No SQL DDL or schema behavior was changed. Any future column rename must be a reviewed additive migration before deployment; never edit an already-applied migration in place.
- Other design documents use legacy aliases `Purchased` / `TournamentPrize`; these require explicit adapters to `TopUp` / `TournamentReward`, not enum integer assumptions.
- Preserved product rules: both TopUp and TournamentReward are transferable, transfer provenance stays in the same bucket, ordinary matches grant no diamonds, and transfer responses do not disclose recipient balances.
- No C# runtime source, tests, SQL DDL, JSON fixtures, serializer, endpoint, backend, or database was implemented. No SQL test, OpenAPI validation, Unity compile, NUnit run, backend deployment, Android build, or online 5v5 test was performed.
- Section 53 completes a focused documentation/schema identity audit only; it does not prove a complete non-C# repository or external-consumer sweep.
- Next gate: finish non-C# asset/config consumer inventory and design an additive SQL identity-column migration for review; then select the serializer and proceed with the coordinated C# v1 migration.


## 54. WP-B follow-up — wallet database AccountId migration design (2026-12-27)

- Migration design: `Docs/WP_B_WALLET_ACCOUNT_ID_DATABASE_MIGRATION_DESIGN_2026-12-27.md`.
- Inspected both PostgreSQL schema drafts and the transfer transaction specification. Both schema files identify themselves as design-only and not deployed; no provider, server version, live database, or applied migration registry is known.
- Defined canonical database identity semantics: wallet owner, sender, recipient, ledger owner, and economy actor columns must represent stable Nusantara Account IDs. Unity Authentication Player ID is only an authentication principal and must not be used as a wallet owner key.
- Recorded exact rename inventory for migration 001: `wallet_balances.player_id` → `account_id`; `wallet_transfers.sender_player_id` → `sender_account_id`; `wallet_transfers.recipient_player_id` → `recipient_account_id`; `wallet_ledger.player_id` → `account_id`.
- Recorded exact rename inventory for migration 002: `economy_transactions.actor_player_id` → `actor_account_id`; `economy_wallet_balances.player_id` → `account_id`; `economy_ledger_entries.player_id` → `account_id`; `verified_store_purchases.player_id` → `account_id`; `verified_tournament_awards.player_id` → `account_id`; `economy_store_orders.player_id` → `account_id`.
- Defined two mutually exclusive deployment paths: amend baseline drafts only if confirmed never applied, or preserve applied migrations and create a new numbered additive migration after backup, catalog preflight, identity proof, and dependency inventory.
- Added explicit stop conditions for mixed/unknown identity namespaces, old/new column conflicts, partial migrations, schema drift, and untested backup restoration.
- Defined data-preservation checks for wallet rows, per-bucket balances, revisions, transfer idempotency, ledger debit/credit pairs, Google Play purchase references, tournament award references, and whole-economy reconciliation.
- Rollback is conditional; a simple column rename reversal is not automatically safe after new-version writes. Never drop columns or infer AccountId mappings from client values.
- No executable SQL migration 003 was created; no database provider/version selected; no database connection, migration, SQL test, backend, C# source, Unity build, or Android build occurred.
- Section 54 is a design/runbook only and does not authorize database migration.
- Next gate: finish non-C# dependency discovery and select database provider/PostgreSQL version; then author and test executable migration plus rollback against a disposable database before production consideration.


## 55. WP-B follow-up — wallet SQL dependency and atomic transaction audit (2026-12-27)

- Audit report: `Docs/WP_B_WALLET_SQL_DEPENDENCY_ATOMIC_TRANSACTION_AUDIT_2026-12-27.md`.
- Audited all tracked `Backend/` artifacts and focused wallet/economy contracts. The recursive feature-branch tree contained 228 tracked paths and was not truncated; the tracked Backend directory contains the two PostgreSQL SQL drafts and the transfer transaction specification.
- Inspected migration 001 tables, primary/unique keys, checks, declared ledger-to-transfer FK, and sender/recipient/ledger indexes. Confirmed there is no FK from wallet owner, sender, recipient, or ledger owner to a canonical account registry.
- Inspected migration 002 transaction, balance, ledger, purchase, award, store-order, and outbox tables; uniqueness/check constraints; transaction FKs; and actor/ledger/source-reference/outbox indexes. Confirmed actor and account-owner identities are not FK-validated against an account registry.
- Neither SQL draft declares triggers, stored procedures, views, RLS policies, or database grants/roles. DDL alone does not enforce balanced debit/credit totals, same-bucket transfer pairing, or complete idempotent replay semantics.
- Critical architecture finding: migration 001's `wallet_transfers/wallet_balances/wallet_ledger` and migration 002's `economy_transactions/economy_wallet_balances/economy_ledger_entries/economy_outbox` are separate transaction models with no declared bridge. Activating both as authoritative writers risks divergent projections and duplicate/conflicting history.
- Implementation planning decision: migration 002's canonical economy transaction envelope, balance projection, ledger, and outbox is the intended architecture for future wallet/economy writes, subject to further review. Migration 001 remains a legacy reference/prototype draft unless a later explicit decision changes this. Do not rewrite any migration that may already have been applied.
- Found stale documentation: Gate 1.2 still uses `player_id` terminology; Gate 1.3 still describes an older incompatible wire shape with `playerId`, `recipientPlayerId`, and `bucket`. These conflict with Section 51 v1's `accountId`, `recipientAccountId`, and `sourceBucket`. Mark/revise those docs before runtime integration; do not implement competing v1 contracts.
- Defined atomic transfer requirements: server-derived AccountId, canonical idempotency, deterministic row locks, overflow-safe balance checks, same-bucket debit/credit, one transaction for projections/ledger/status/outbox, commit-before-success, bounded whole-transaction retries, and ledger reconciliation.
- Preserved economy decisions: TopUp and TournamentReward are both transferable, provenance stays in the same bucket, and ordinary matches grant no diamonds.
- No SQL DDL/migration, backend service, database, trigger, stored procedure, RLS, serializer, C# source, Unity build, or Android build was changed or tested.
- Section 55 is an audit and implementation plan only. No live database catalog or migration history was available; no production migration is authorized.
- Next gate: align Gate 1.2/Gate 1.3 terminology with the approved v1 AccountId contract and record the canonical transaction-model decision before provider-specific migration implementation.


## 56. WP-B follow-up — Gate 1.2 / Gate 1.3 canonical AccountId v1 alignment (2026-12-27)

- Alignment report: `Docs/WP_B_WALLET_ACCOUNTID_V1_GATE_ALIGNMENT_2026-12-27.md`.
- Recorded one intended future transaction architecture: migration 002's `economy_transactions`, `economy_wallet_balances`, `economy_ledger_entries`, and `economy_outbox`. Migration 001's `wallet_transfers/wallet_balances/wallet_ledger` is a legacy reference/prototype draft and must not be activated as a second authoritative writer. Actual deployment state remains unknown.
- Canonical wallet and ledger owner is stable Nusantara Account ID. Persistence terminology is `account_id`, `actor_account_id`, `sender_account_id`, and `recipient_account_id`. Unity Authentication Player ID is only a verified authentication subject resolved through trusted server-side mapping.
- Updated Gate 1.2 to use canonical AccountId persistence and idempotency terminology; deterministic row-lock ordering is by `account_id`, and idempotency scope is `(actor_account_id, operation, idempotency_key)`.
- Updated Gate 1.3 to explicitly supersede its older incompatible draft wire shape. API v1 wallet fields are `accountId`, `topUpBalance`, `tournamentRewardBalance`, and `revision`.
- API v1 transfer request fields are `requestId`, `recipientAccountId`, `sourceBucket`, and `amount`; `Idempotency-Key` must exactly equal `requestId`.
- Wire bucket values are exact case-sensitive strings `TopUp` and `TournamentReward`; numeric enum values and legacy `bucket` aliases are not accepted.
- `recipientAccountId` is a stable Nusantara Account ID resolved through the approved server-side public-account lookup flow. Client does not supply sender identity.
- Successful transfer returns sender wallet only and never discloses recipient wallet balance. Proposed transfer-status endpoint remains outside current approved OpenAPI surface pending a reviewed API change.
- Preserved product rules: both TopUp and TournamentReward diamonds transferable, source bucket preserved on debit/credit, and ordinary matches award no diamonds.
- Updated Gate 1.2 and Gate 1.3 are design contracts only. No SQL migration, database, API server, token verifier, serializer, C# DTO, Unity runtime, or Android client was changed or tested.
- No OpenAPI validation, PostgreSQL test, Unity compile, NUnit, Play Mode, Android build, or online 5v5 test was performed. Wallet transfer and live economy are not active.
- Section 56 resolves documentation terminology conflicts and records the intended future architecture; it does not authorize live transactions.
- Next gate: inspect the remaining C# wallet DTO and serializer references, then prepare a coordinated, versioned client DTO migration plan without changing runtime fields until serializer and compatibility requirements are established.


## 57. WP-B follow-up — canonical wallet DTO runtime dependency audit (2026-12-27)

- Audit report: `Docs/WP_B_CANONICAL_WALLET_DTO_RUNTIME_DEPENDENCY_AUDIT_2026-12-27.md`.
- Re-fetched and inspected the seven known direct wallet C# files from Section 49: general wallet DTOs, service, transport interface, duplicate Nusantara DTOs, and both wallet EditMode test files.
- Confirmed the active `DiamondWalletService` and `IDiamondWalletTransport` still use the general `DiamondWallet*` family. The duplicate Nusantara-branded DTO family is not wired into the inspected service/transport.
- Confirmed legacy fields remain in source: general snapshot/ledger `playerId`, transfer `recipientPlayerId`, result `recipientWallet`; duplicate family transfer `recipientPlayerId` and ledger `counterpartyPlayerId`. No runtime DTO migration occurred.
- The transport interface has no concrete HTTP implementation, serializer, endpoint, authentication-header implementation, or wire-version negotiation. No serializer selection is evidenced by the inspected files.
- Existing wallet tests cover validation, balance arithmetic, service orchestration, and fake transport behavior. They do not test JSON round-trips, golden v1 payloads, HTTP idempotency headers, OpenAPI compatibility, or real backend integration.
- Reaffirmed approved v1 contract: stable Nusantara Account ID fields `accountId`, `recipientAccountId`, `counterpartyAccountId`; request fields `requestId`, `recipientAccountId`, `sourceBucket`, `amount`; exact string buckets `TopUp` and `TournamentReward`; `Idempotency-Key` equals `requestId`; sender is backend-derived; successful response exposes sender wallet only and never recipient wallet.
- The general DTO family remains the active migration starting point because the service/transport depend on it. Do not silently wire the duplicate DTO family into the service. Classify all repository and serialized-asset references before retiring it or retaining it behind an explicit adapter.
- Future implementation must coordinate DTOs, service validation/factory, transport, serializer mapping, UI consumers, and tests. Prefer explicit wire mapping rather than assuming public-field serializer defaults. Preserve int64, required/null/unknown-field behavior, error mapping, idempotency, AccountId semantics, and bucket provenance.
- Next gate: search tracked repository files and serialized/config assets for duplicate DTO references, inspect UI/call sites, and verify Unity 6.3 serializer/package availability before choosing a serializer and writing golden JSON fixtures.
- No C# source/tests, UI, assets, package manifest/lock, backend, SQL, database, endpoint, or payment integration changed. No serializer selected, JSON test, OpenAPI validation, Unity compile, NUnit/EditMode run, backend deployment, Android build, device test, or online 5v5 test was performed. Wallet transfer remains unimplemented/unverified.
- Section 57 is a focused source audit only, not an exhaustive external-consumer scan or runtime validation.


## 58. WP-B follow-up — wallet DTO duplicate-reference and UI call-site audit (2026-12-27)

- Audit report: `Docs/WP_B_WALLET_DTO_DUPLICATE_REFERENCE_UI_CALLSITE_AUDIT_2026-12-27.md`.
- Read the complete recursive feature-branch Git tree: 231 tracked paths; GitHub reported `truncated=false`. The content review itself was focused and must not be described as a full content scan of every tracked file.
- Re-fetched the known wallet DTO/service/transport/test files and confirmed the active path remains `DiamondWalletService` → `IDiamondWalletTransport` → general `DiamondWallet*` DTOs.
- Confirmed active service method names still use legacy `recipientPlayerId` in `CreateTransferRequest`, with `LoadWalletAsync` and `TransferAsync`; transport methods remain `GetWalletAsync` and `TransferAsync`.
- Inspected `MobileHUDBuilder.cs` and `NusantaraRoomUIController.cs`; neither contains wallet DTO references or direct wallet service calls. No direct wallet UI integration was established in these inspected files; this does not prove there are no call sites elsewhere.
- Confirmed the duplicate `NusantaraDiamond*` family remains unreferenced by the inspected service/transport and retains legacy `recipientPlayerId`, `counterpartyPlayerId`, `Purchased`, and `TournamentPrize` names. Do not delete/deprecate it until a complete tracked-source, serialized-asset, documentation, and external-consumer review is complete.
- Representative non-wallet profile/progression contracts still use `playerId` (PlayerProfile, PlayerTournamentProfile, PlayerLeaderboardEntry, PlayerAchievementHistoryEntry, PlayerCareerStatistics, PlayerSeasonAward). Do not globally rename these unrelated domain fields during wallet migration.
- Existing wallet tests use fake transport and do not establish JSON serialization, HTTP behavior, v1 compatibility, or UI integration.
- Safe migration decision: preserve current runtime signatures until serializer and transport are selected; keep the general DTO family as migration baseline; limit identity changes to wallet-owned fields; coordinate DTO/service/transport/UI/tests atomically when implementation is authorized.
- Next gate: perform a bounded full tracked-text reference sweep for exact duplicate DTO type names and wallet service methods, inspect matching serialized/config assets, and then decide whether duplicate DTOs are deprecated, adapted, or retained.
- No C# source/tests, UI, assets, assembly definitions, package manifest/lock, backend, SQL, database, or API changed. No DTO renamed/deleted, serializer selected, Unity compile, NUnit/EditMode run, JSON test, OpenAPI validation, backend deployment, Android build, device test, or online 5v5 test was performed.
- Section 58 is a focused audit, not proof of absence of uninspected references or operational wallet transfer.


## 59. WP-B follow-up — wallet repository reference classification and API v1 terminology alignment (2026-12-27)

- Audit report: `Docs/WP_B_WALLET_REPOSITORY_REFERENCE_CLASSIFICATION_2026-12-27.md`.
- Read the complete recursive feature-branch Git tree: 232 tracked paths; `truncated=false`. The content review was targeted, not a full content scan of every tracked path. Default-branch GitHub code search was not treated as evidence of feature-branch completeness.
- Reconfirmed the active general `DiamondWallet*` family is used by `DiamondWalletService` / `IDiamondWalletTransport`; its DTOs still expose legacy `playerId`, `recipientPlayerId`, and `DiamondTransferResult.recipientWallet`.
- Reconfirmed the separate `NusantaraDiamond*` family remains in tracked source, uses legacy `recipientPlayerId` / `counterpartyPlayerId` and `Purchased` / `TournamentPrize` enum labels, and is not referenced by the inspected active service/transport. No deletion or deprecation decision was made.
- Inspected `MobileHUDBuilder.cs` and `NusantaraRoomUIController.cs`; neither contains direct wallet service/DTO calls. This is not a complete UI call-site census.
- Found `Docs/INVENTORY_AND_STORE_SHOP.md` still described the duplicate Nusantara request DTO and legacy Purchased/TournamentPrize labels as current transfer contract. Updated it to align with API v1: `requestId`, `recipientAccountId`, `sourceBucket`, `amount`; exact bucket strings `TopUp` / `TournamentReward`; backend-resolved public handle; sender derived from authentication; sender-wallet-only success response; explicit adapter required for legacy bucket labels.
- Reaffirmed that stable Nusantara Account ID is the wallet owner/recipient key; Unity Authentication Player ID is only a verified authentication subject; do not globally rename unrelated profile/progression `playerId` fields.
- Reaffirmed both TopUp and TournamentReward diamonds are transferable with provenance preserved; ordinary matches grant no diamonds.
- Next gate: complete a manageable batched census of every tracked C# source and serialized Unity/config asset for exact wallet type/method/field references, classify each result, then verify serializer/package resolution in Unity 6.3 before any runtime migration.
- Only the Inventory/Store design document and Section 59 report/Bible documentation were changed. No C# source/tests, UI, Unity assets, asmdefs, package manifest/lock, backend, SQL, database, endpoint, or serializer changed. No JSON test, OpenAPI validation, Unity compile, NUnit/EditMode run, backend deployment, Android build/device test, or online 5v5 test was performed.
- Section 59 is a bounded reference classification and documentation correction, not proof of a complete repository-wide consumer census or operational wallet transfer.


## 60. WP-B follow-up — full tracked C# wallet reference and serialized-asset census (2026-12-27)

- Audit report: `Docs/WP_B_FULL_TRACKED_CSHARP_WALLET_REFERENCE_CENSUS_2026-12-27.md`.
- Re-read complete recursive branch tree at Section 60 start: 233 tracked blobs, `truncated=false`. Retrieved and scanned all 75 tracked C# files in batches; retrieved all 7 asmdefs and all tracked non-C# serialized/config candidates (2 meta, 1 YAML, 1 JSON, 1 TXT).
- Wallet-specific C# references remain confined to seven files: `DiamondWalletContracts.cs`, `DiamondWalletService.cs`, `IDiamondWalletTransport.cs`, `NusantaraDiamondTransferContracts.cs`, `NusantaraDiamondWalletContracts.cs`, `DiamondWalletContractsTests.cs`, and `DiamondWalletServiceTests.cs`.
- Active service/transport still use the general DTO family, including `playerId`, `recipientPlayerId`, and the legacy `recipientWallet` success field. Duplicate `NusantaraDiamond*` DTOs remain in source but were not referenced by the scanned active service/transport.
- Other `playerId` references are in separate profile, achievement, career, leaderboard, season, tournament, inventory, entitlement and multiplayer local-variable contexts. Do not globally rename them to `accountId`; preserve each domain's identity semantics pending its own review.
- Tracked extension census: 75 C#, 7 asmdef, 2 meta, 1 YAML, 1 JSON, 1 TXT, 143 Markdown, 2 SQL. No tracked Unity scene, prefab, ScriptableObject asset, controller, material or animation file was present. No serialized scene/prefab reference to legacy wallet DTO fields was found in the tracked tree.
- `Packages/manifest.json` declares Multiplayer Services 2.6.0 but no direct JSON serializer package. The 7 asmdefs contain no concrete wallet HTTP transport or serializer declaration. This does not rule out transitive packages; verify actual resolved dependencies in Unity 6.3.
- Recommended next migration boundary: verify the resolved serializer, add API v1 golden JSON fixtures, then migrate active general DTO/service/transport/tests atomically. Explicitly decide whether duplicate Nusantara DTOs are removed or retained as versioned adapters. Do not silently map legacy enum integer values.
- Canonical rules reaffirmed: AccountId is wallet owner/recipient key; Unity Authentication Player ID is a verified auth subject only; sender derived server-side; API v1 bucket strings are `TopUp` / `TournamentReward`; both sources transferable with provenance preserved; ordinary matches grant no diamonds; successful transfer must not disclose recipient balance.
- Only this report and Bible entry were added. No runtime source/tests, UI, Unity assets, asmdefs, manifest/lock, SQL, backend, DB, endpoint, or serializer changed. No JSON/OpenAPI/Unity/NUnit/Android/backend/multiplayer tests or builds were run.
- The census is complete for the 75 tracked C# files and identified tracked serialized/config candidates at the audited branch head, but does not cover all Markdown/SQL content, local untracked files, external consumers, or deployed services. Wallet transfer is not operational.


## 61. WP-B follow-up — wallet JSON serializer selection and API v1 serialization preparation (2026-12-27)

- Audit/design report: `Docs/WP_B_WALLET_JSON_SERIALIZER_API_V1_PREPARATION_2026-12-27.md`.
- Re-verified `Packages/manifest.json`: no direct JSON serializer dependency; no tracked `packages-lock.json`. Economy asmdef has `noEngineReferences: true` and no serializer reference; the wallet transport remains an interface only.
- Compared Unity `JsonUtility` with Unity's official Newtonsoft Json package. Unity documents `JsonUtility.ToJson` as serializing public fields through Unity serialization rules; this does not establish the strict API v1 wire behavior required by the wallet.
- Selected candidate for future API v1 transport: official Unity package `com.unity.nuget.newtonsoft-json` version `3.0.2` (package documentation identifies Newtonsoft.Json 13.0.1). This is a design candidate only, not an installed/resolved dependency. Do not add package or asmdef references until Unity 6.3 Package Manager resolution, assembly reference name and Android IL2CPP/AOT behavior are verified in an actual Editor.
- Proposed policy: exact camelCase; reject unknown fields; separately validate required/missing/null/type/range fields; use string `sourceBucket` values exactly `TopUp` / `TournamentReward`; reject numeric enum values; use signed int64; `TypeNameHandling.None`; UTC ISO-8601 timestamps; request `requestId` exactly matches `Idempotency-Key`; success returns sender wallet only; errors use separate non-2xx envelope.
- Important distinction: Json.NET `MissingMemberHandling.Error` rejects unmapped/extra JSON properties; it does not by itself guarantee required properties are present or non-null. Explicit validation remains mandatory.
- Proposed dedicated wire DTO boundary: `WalletSnapshotV1Dto`, `TransferRequestV1Dto`, `TransferSuccessV1Dto`, and `ApiErrorV1Dto`. Use a string bucket at the wire boundary, map to domain enum only after exact validation. Do not serialize current legacy domain DTOs directly.
- Keep the seven-file coordinated C# migration boundary; defer field renames until serializer package resolution and v1 golden tests are possible. Decide whether duplicate `NusantaraDiamond*` DTOs are removed or retained behind a tested adapter. Do not globally rename unrelated `playerId` fields.
- Required tests include golden JSON, camelCase, exact string buckets, required/null/type/range checks, unknown-property rejection, no sender/recipient-balance leakage, int64 boundaries, idempotency header/body equality and retry reuse, HTTP error mapping, OpenAPI validation, Unity 6.3 EditMode, and Android IL2CPP/AOT.
- Only this report and Bible entry were added. No package, manifest, lock, asmdef, C# source/tests, OpenAPI, backend, database, asset, or serializer code changed. No Unity compile, NUnit/EditMode test, OpenAPI validation, Android build, backend deployment, or live transfer was performed.
- The serializer is a selected candidate for future implementation, not a verified dependency. Wallet transfer remains non-operational.


## 62. WP-B — API v1 golden JSON fixture and contract-test specification (2026-12-27)

- Report: `Docs/WP_B_WALLET_API_V1_GOLDEN_JSON_CONTRACT_TEST_SPEC_2026-12-27.md`.
- Re-fetched API markdown, OpenAPI 3.1 draft, active wallet contracts/service/transport and current wallet EditMode tests.
- Confirmed existing C# tests cover domain validation, balance arithmetic and fake-transport service orchestration only. They do not test JSON serialization/deserialization, API wire DTOs, idempotency header construction, HTTP error mapping or OpenAPI conformance.
- Confirmed OpenAPI models HTTP 200 transfer success only (`accepted: true`) and uses a separate `Error` schema for non-2xx responses. Do not invent HTTP 200 `accepted: false` business rejections.
- The report defines target golden examples for wallet snapshot, TopUp transfer request, TournamentReward transfer request, sender-only transfer success, insufficient-balance error and temporary-unavailability error. It also defines negative cases for missing/null/unknown/wrong-case/wrong-type fields, enum numeric tokens, int64 boundaries, extra recipient wallet data, and idempotency header/body mismatch.
- Defined test groups: exact serialization, strict deserialization, HTTP status/error mapping, bucket provenance/account identity, and OpenAPI fixture validation.
- Proposed future fixture/test locations under `Assets/Tests/Fixtures/WalletApiV1/` and `Assets/Tests/EditMode/WalletApiV1/`. These are design targets only; no executable fixture files or test code were added because the serializer is not yet installed/resolved and v1 wire DTOs do not yet exist.
- Reaffirmed identity and economy rules: recipient key is Nusantara Account ID, sender is derived server-side from verified auth, both TopUp and TournamentReward are transferable with provenance preserved, ordinary matches do not grant diamonds, and success responses must not disclose recipient balances.
- Noted documentation drift to reconcile during a later API docs update: OpenAPI Error enum is the canonical enumerated set, while the backend markdown's example list is not exhaustive. The report does not silently alter either contract file.
- Only this report and Bible entry were added. No JSON fixture, C# source/test, serializer code, OpenAPI/API markdown, manifest, asmdef, package lock, backend, database or UI was changed. No JSON/OpenAPI validation, Unity compilation, NUnit/EditMode tests, Android build, backend deployment or live transfer was performed.
- This section is a specification, not evidence of working serialization or wallet transfer. Wallet transfer remains non-operational.


## 63. WP-B — wallet API v1 error-code and HTTP-status reconciliation (2026-12-27)

- Report: `Docs/WP_B_WALLET_API_V1_ERROR_HTTP_MAPPING_RECONCILIATION_2026-12-27.md`.
- Updated `Docs/DIAMOND_WALLET_BACKEND_API.md` and `Docs/DIAMOND_WALLET_OPENAPI.yaml` to align the stable error vocabulary and HTTP semantics.
- Canonical mapping: 400 `malformed_request` / `idempotency_key_mismatch`; 401 `unauthorized`; 409 `request_id_reused_with_different_payload`; 422 `recipient_not_found`, `recipient_unavailable`, `self_transfer_not_allowed`, `insufficient_balance`, `transfer_limit_exceeded`, `transfer_cooldown_active`, `account_restricted`; 429 `rate_limited`; 503 `transfer_temporarily_unavailable`.
- Optional error `message` is limited to 256 characters and display-only. Do not expose stack traces, secrets, internal implementation details or sensitive account data.
- GET wallet documents only 401, 429 and 503 as relevant error statuses. Transfer-specific business rejections are not GET errors.
- HTTP 409 is reserved for same-sender request ID reuse with a different payload. An identical completed request replays its original success as HTTP 200 without a second debit. HTTP 429 is request rate limiting; transfer business limits are HTTP 422 `transfer_limit_exceeded`.
- No generic conflict code was invented. API remains a draft and the placeholder server URL remains non-production.
- Re-fetched both modified API documents and verified the complete 13-code list matches the OpenAPI Error enum, and the 409 description matches the idempotency rule. This was a textual consistency check only; no OpenAPI parser/validator or runtime test was run.
- Added the Section 63 report and this Bible entry. No C# source/tests, JSON fixtures, serializer package, manifest, asmdef, package lock, backend, database, endpoint, payment integration, UI or assets changed. No Unity compile, EditMode test, Android/IL2CPP build, backend deployment or live transfer was performed.
- Wallet API and diamond transfer remain non-operational. Next gate is a retry/error state-machine specification for timeout/unknown outcomes, replayed success, business rejection, cancellation and malformed responses, before any transport implementation.


## 64. WP-B — wallet API v1 retry and transaction outcome state machine (2026-12-27)

- Report: `Docs/WP_B_WALLET_API_V1_RETRY_TRANSACTION_STATE_MACHINE_2026-12-27.md`.
- Re-fetched current API markdown/OpenAPI, Sections 62/63 reports, and active wallet service/contracts/transport.
- Current `DiamondWalletService.TransferAsync` delegates one attempt, performs no automatic retry or optimistic debit, and expects caller to retain the same request on unknown outcome. `IDiamondWalletTransport` remains interface-only. Current mutable domain DTOs and `recipientPlayerId` do not match API v1 wire DTOs; future transport must freeze an immutable AccountId-based request snapshot.
- Defined states: `Draft`, `Ready`, `Submitting`, `OutcomeUnknown`, `Succeeded`, `Rejected`, and `CancelledBeforeSend`. Cancellation after dispatch, timeout, connection loss, malformed/truncated HTTP 200, and ambiguous 5xx are unknown outcomes, not confirmed failures.
- Confirmed success requires valid HTTP 200, `accepted == true`, transaction ID, and validated sender wallet. Only server-provided sender balance can update the display; no optimistic debit.
- Valid known 400/401/409/422 errors are classified as rejected for that immutable request. 429/503 are retryable responses but should remain unresolved unless backend explicitly guarantees no commit; honor Retry-After and use bounded backoff/manual retry.
- Every retry must preserve authenticated sender context, requestId, Idempotency-Key, recipientAccountId, sourceBucket and amount. Never create a fresh ID after timeout, mutate payload under an existing ID, or auto-create a replacement after 409.
- App lifecycle section requires pending operation recovery without storing bearer tokens. Persistence is not implemented. Backend prerequisites include atomic idempotency+ledger commit, key scope/retention, concurrent duplicate behavior, 429/503 commit semantics, and a secure reconciliation/status path for expired retention.
- UI rules block duplicate submissions while submitting/unknown, clearly communicate uncertain outcome, and keep recipient wallet private. Both TopUp and TournamentReward remain transferable with provenance; ordinary matches grant no diamonds.
- Added the Section 64 report and Bible entry only. No C# source/DTO/transport/UI, tests/fixtures, serializer package, manifest, asmdef, API/OpenAPI, backend or database changed. No Unity compilation, EditMode test, Android build, deployment or live transfer performed.
- Wallet transfer remains non-operational. Next gate: define backend idempotency retention and in-progress duplicate semantics, plus a secure transaction reconciliation contract, before implementation.


## 65. WP-B — idempotency retention and transaction reconciliation contract (2026-12-27)

- Report: `Docs/WP_B_WALLET_IDEMPOTENCY_RETENTION_RECONCILIATION_CONTRACT_2026-12-27.md`.
- Re-fetched API markdown/OpenAPI and Sections 63/64. Confirmed current API does not define idempotency retention, concurrent in-progress duplicate behavior, a status lookup resource, or expired-key semantics.
- Defined sender-scoped idempotency record keyed by authenticated stable Nusantara Account ID + request ID, with canonical payload fingerprint, processing/final state, transaction reference, timestamps and replay data/reference.
- Required one atomic database commit for sender debit, recipient credit, both provenance-preserving ledger postings, transfer record and final idempotency outcome. Same-payload concurrent duplicates must never execute twice; changed payload remains HTTP 409.
- Explicitly did not invent a numeric retention period. Owner/security/legal decisions are required for client recovery window, replay response retention, minimal tombstone/audit retention and deletion policy. Replay-cache expiry must never make an old request ID reusable.
- Proposed (not published or implemented) authenticated sender-scoped reconciliation resource `GET /v1/wallet/transfers/{requestId}` with `processing`, `succeeded`, and `rejected` states. No balance snapshots; unknown and non-owned IDs must have indistinguishable not-found behavior. Route and exact expired/not-found semantics need approval before adding to OpenAPI.
- Client handling for unknown outcomes: retain original request; reconcile; retry original POST only with same key/payload when authoritative not-found within approved recovery window; otherwise keep unresolved and route to support. Never automatically create a replacement transfer.
- Defined concurrent duplicate, worker-crash, privacy, security and acceptance-test requirements. TopUp and TournamentReward remain transferable with provenance preserved; ordinary matches grant no diamonds.
- Only this report and Bible entry were added. No API markdown/OpenAPI, code, schema/migration, endpoint, test, fixture, UI or backend changed. No concurrency/API/OpenAPI tests, Unity compile/EditMode test, Android build, deployment or live transfer performed.
- Reconciliation endpoint is a proposal only; wallet transfer remains non-operational. Next gate: obtain owner-approved retention/recovery values and decide v1 additive route vs v2 before modifying the API contract or implementation.


## 66. WP-B — wallet backend database atomicity and ledger integrity design (2026-12-27)

- Report: `Docs/WP_B_WALLET_DATABASE_ATOMICITY_LEDGER_INTEGRITY_DESIGN_2026-12-27.md`.
- Re-fetched migration 001, migration 002, Section 55 SQL audit, Section 65 idempotency/reconciliation contract, API docs and Bible.
- Reaffirmed migration 002 (`economy_transactions`, `economy_wallet_balances`, `economy_ledger_entries`, `economy_outbox`) as the intended single canonical economy write architecture, subject to review. Migration 001 remains legacy reference/prototype; never run two independent authoritative wallet engines or dual-write them. Deployment state of both migrations remains unknown.
- Ledger history is authoritative; wallet balances are projections. All owner/actor identifiers must ultimately be stable Nusantara Account IDs; Unity Player ID is only a verified authentication principal.
- Specified one atomic transaction boundary covering sender-scoped idempotency, account/policy checks, deterministic wallet row locks, checked arithmetic, transaction envelope, exactly two equal same-bucket debit/credit postings, balance projections/revisions, posted status and outbox event. Any failure rolls back all writes; success is returned only after commit.
- Defined cross-row ledger invariants, concurrency/deadlock/overflow handling, append-only history, transactional outbox deduplication, projection reconciliation and controlled repair. Existing DDL's local CHECK/unique/FK constraints do not alone enforce balanced multi-row transfers or canonical account ownership; a reviewed procedure/service plus deferred validation or equivalent is required.
- Retention values remain unapproved. No idempotency tombstone expiry may make an old request ID reusable. TopUp and TournamentReward remain transferable with source bucket unchanged; ordinary matches grant no diamonds.
- Added this design report and Bible entry only. No SQL migration/schema/trigger/procedure/index/role, backend service, API/OpenAPI, C# code, tests, fixtures or UI changed. No PostgreSQL validation/execution, database/concurrency test, backend deployment, Unity compile/EditMode test, Android build or live transfer performed.
- Migration 002 remains design-only; migration 001 remains legacy reference. Next gate: establish migration deployment state and canonical Account registry, then design a tested additive SQL enforcement migration and transaction procedure before any database execution.


## 67. WP-B — canonical account registry and wallet identity migration alignment (2026-12-27)

- Report: `Docs/WP_B_CANONICAL_ACCOUNT_REGISTRY_WALLET_IDENTITY_MIGRATION_ALIGNMENT_2026-12-27.md`.
- Re-fetched wallet SQL migrations 001/002, wallet AccountId migration design, AccountId identity mapping contract, Gate 3.2 account database blueprint and this Bible.
- Reaffirmed one canonical durable account identifier: database semantic key `game_account_id UUID`; product/API name `NusantaraAccountId` / `accountId` refers to that same identifier, not a second registry or UUID. Unity Authentication Player ID remains a verified provider principal mapped server-side; it is never a wallet owner key.
- Existing Gate 3.2 blueprint already defines conceptual `game_accounts` and `provider_identities`. Section 67 aligns wallet ownership to that model and explicitly avoids creating a parallel `nusantara_accounts` identity table.
- Audited migration 002 and found owner fields remain ambiguous `TEXT` columns (`actor_player_id`, multiple `player_id` fields) without canonical account foreign keys. Do not assume these values are UUIDs or Nusantara Account IDs. Migration 001 remains legacy reference only; do not dual-write two wallet engines.
- Defined staged migration gates: determine actual deployment state; verify legacy ID namespace; establish canonical registry/provider mapping; build auditable legacy-ID mapping; quarantine unmatched/conflicting/ambiguous rows; additive backfill; add FK/NOT NULL only after proof; reconcile ledger and balances; test staging, rollback and backup restore before cutover.
- No direct TEXT-to-UUID cast, display-name inference, automatic account merge, destructive rename or invented owner mapping is permitted. No database migration SQL was added.
- Economy rules unchanged: TopUp and TournamentReward remain transferable with source provenance preserved; ordinary matches grant no diamonds.
- Added Section 67 report and this Bible entry only. No SQL schema/migration, database, backend, API, C# source/tests, fixtures, UI or Unity assets changed. No SQL validation/execution, database test, backend deployment, Unity compile/EditMode test, Android build or live transfer was performed.
- Account registry, provider mapping, wallet backend and migration remain design-only. Next gate: review the legacy ID namespace and actual migration deployment state; only then design the smallest additive staging migration and preflight queries.


## 68. WP-B — legacy identity namespace audit and migration preflight (2026-12-27)

- Report: `Docs/WP_B_LEGACY_IDENTITY_NAMESPACE_AUDIT_MIGRATION_PREFLIGHT_2026-12-27.md`.
- Re-inspected wallet SQL drafts 001/002, backend batch identity resolution contract, AccountId mapping contract, Gate 3.2 account database blueprint, wallet AccountId migration design, Section 67 and this Bible.
- Repository-level owner-column inventory: migration 001 has `wallet_balances.player_id`, `wallet_transfers.sender_player_id`, `wallet_transfers.recipient_player_id`, `wallet_ledger.player_id`; migration 002 has `economy_transactions.actor_player_id`, `economy_wallet_balances.player_id`, `economy_ledger_entries.player_id`, `verified_store_purchases.player_id`, `verified_tournament_awards.player_id`, and `economy_store_orders.player_id`.
- Draft comments intend these wallet owner values to be stable Nusantara Account IDs, but no live rows, applied migration registry, deployment inventory or environment access is available to prove that. Actual namespace and deployment state remain UNKNOWN. Never infer UUID/Unity Player ID/Account ID from a string's shape.
- Reaffirmed canonical `game_account_id` and API/product `NusantaraAccountId` / `accountId` are one identifier. Unity Authentication Player ID is a verified provider principal mapped server-side; Multiplayer ParticipantId remains session-level Unity Player ID. Public ID, display name, device ID and room code are not ownership proof.
- Reaffirmed authenticated self-resolution and trusted server-to-server room batch resolution boundaries. A client cannot submit arbitrary identity pairs or trusted room membership. Existing `game_accounts` / `provider_identities` blueprint remains canonical; no parallel registry.
- Added read-only PostgreSQL inspection templates for server/database identity, actual owner columns, constraints and dependency inventory, plus a data profiling plan. Templates are not executed and must be adapted to the confirmed target schema/tool.
- Neither clean-database Path A nor already-applied Path B is selected. Require operator read-only inventory, applied migration checksums, verified namespace evidence, backup-restore rehearsal, complete dependency census and ledger reconciliation before choosing.
- Stop on unknown/mixed/conflicting namespaces, unmapped owners, unknown migration state, schema drift, missing restore proof or ledger mismatch. No rename, cast, merge, destructive change, dual-write or wallet activation under those conditions.
- Economy rules unchanged: TopUp and TournamentReward are both transferable with provenance preserved; ordinary matches award no diamonds.
- Added Section 68 report and this Bible entry only. No live DB query, SQL migration/schema, backend/API/C# code, test, fixture, UI or Unity asset changed. No SQL snippet execution/validation, database test, backend deployment, Unity compile/EditMode test, Android build or live transfer was performed.
- Wallet/account registry remain design-only. Next gate is an authorized operator-provided read-only environment inventory and accountable decision on Path A vs Path B; no executable migration should be authored before that evidence exists.


## 69. WP-B — wallet migration readiness gate and safe cutover decision matrix (2026-12-27)

- Report: `Docs/WP_B_WALLET_MIGRATION_READINESS_SAFE_CUTOVER_MATRIX_2026-12-27.md`.
- Re-fetched Master Bible, Sections 65–68, both wallet SQL drafts and identity/ledger design records.
- Reaffirmed migration 001 is a separate legacy `wallet_*` draft; migration 002 is the planned canonical economy model. Neither file proves actual deployment. Do not activate both or dual-write.
- Both drafts still contain ambiguous TEXT owner columns (`player_id` / `actor_player_id`) and lack canonical account-registry foreign keys. Do not infer stored identity namespace from comments or value shape.
- Defined evidence-based decision paths: clean bootstrap candidate; confirmed canonical migration-002 candidate; legacy-only hold; dual-schema incident hold; unknown-state no-go; ownership-conflict no-go. No path is selected without an authorized environment inventory and accountable database-owner approval.
- Defined mandatory GO gates for migration provenance, canonical identity mapping, ledger/projection reconciliation, atomicity/idempotency, backup restore, least privilege, monitoring, staging failure/concurrency tests and application compatibility.
- Defined cutover governance and rollback/forward-fix policy. After accepted ledger transactions, preserve financial history and prefer reviewed compensating/forward-fix entries; never rewind accepted writes by restoring an old backup without recovery reconciliation.
- Current status is explicitly NO-GO for migration and wallet activation because live environment state, migration checksums, verified namespace, restore evidence and staging results are absent from this work context. This does not assert that no database exists; its state is unknown.
- Economy rules unchanged: TopUp and TournamentReward are both transferable with provenance preserved; ordinary matches award no diamonds.
- Added Section 69 report and this Bible entry only. No SQL/schema/database/backend/API/C# source/tests/fixtures/Unity assets changed or executed. No SQL validation, database test, backend deployment, Unity compile/EditMode test, Android build/device test or live transfer was performed.
- Next gate: obtain an authorized redacted read-only evidence pack and signed Path A / Path B / hold decision. Do not author executable migration SQL until that evidence exists.


## 70. WP-B — wallet security threat model and abuse prevention design (2026-12-27)

- Report: `Docs/WP_B_WALLET_SECURITY_THREAT_MODEL_ABUSE_PREVENTION_2026-12-27.md`.
- Re-fetched and reviewed the existing wallet backend security test plan, wallet API v1 contract, Gate 3.1 provider token verification design, Gate 2.9 security operations design, Section 63 API error mapping and Section 69 migration readiness gates.
- Established trust boundaries: Android client is untrusted; Identity Authority verifies credentials and maps provider principal to canonical `game_account_id`; Wallet Authority alone mutates balances/ledger; Store Authority verifies purchases; Tournament Authority settles finalized awards.
- Threat coverage includes forged client fields, account/session compromise, transfer replay and concurrency, recipient enumeration, mule/circular transfers, purchase-token replay/chargebacks, forged tournament awards, insider misuse and infrastructure/secret compromise.
- Required controls include server-derived sender identity, strict token issuer/audience/environment/expiry verification, TLS, exact request validation, sender-bound idempotency and payload fingerprint, atomic same-bucket debit/credit, append-only ledger, per-account authorization, scoped service credentials, purchase/award verification, secret/log redaction, least privilege and auditable privileged operations.
- Defined server-side rate-limit scopes and candidate policy dimensions. Numeric thresholds, cooldowns, account-age rules, caps and risk thresholds remain UNSET pending economy analysis, privacy review and operational approval; no values were invented.
- Detection signals are investigation leads, not proof. Reports, IP/device correlations or automated scores cannot alone justify permanent bans, confiscation, disqualification or irreversible account closure. Human review, proportional reversible controls, evidence provenance and appeal path are required.
- Reaffirmed all diamond balances are transferable, including TopUp and TournamentReward, with source provenance preserved. Ordinary matches award no diamonds.
- Added Section 70 report and this Bible entry only. No backend, database, rate limiter, fraud detector, admin console, payment verifier, tournament settlement service, C# source/tests, Unity assets or client integration was implemented or tested.
- No production telemetry/data accessed, SQL executed, Unity compile/EditMode test, Android build/device test, backend deployment or live transfer performed.
- Next gate: Wallet Security Acceptance Test Traceability Matrix mapping threats and controls to server-side tests, evidence, owners and release gates. Numeric thresholds remain pending policy approval.


## 71. WP-B — wallet security acceptance test traceability matrix (2026-12-27)

- Report: `Docs/WP_B_WALLET_SECURITY_ACCEPTANCE_TEST_TRACEABILITY_MATRIX_2026-12-27.md`.
- Converted Section 70 threats and the existing backend security test plan into traceable acceptance rows covering identity, authorization, strict API parsing, atomic ledger, concurrency, idempotency, both transferable source buckets, purchase verification, tournament settlement, abuse controls, privileged operations, backups and release governance.
- Each row defines expected test behavior, evidence artifacts, accountable function and release severity. Defined evidence states so documentation, mocks, fake transports and client-only tests cannot be mistaken for server-side PASS.
- Established execution order and a sanitized evidence-record template tied to exact backend commit, environment, migration checksum, test runner and review.
- Explicitly left transfer caps, rate thresholds, cooldowns, account-age rules, risk thresholds and retention periods UNSET pending approved economy/security/privacy/operations policy.
- Reaffirmed canonical account identity and fail-closed migration gates from Sections 67–69. Unknown identity namespace, deployment state, restore evidence or ledger reconciliation remains NO-GO.
- Economy rules unchanged: TopUp and TournamentReward are both transferable with provenance preserved; ordinary matches award no diamonds.
- This is a traceability/design document only. No backend controls, database/SQL, credentials, test fixtures, C# source/tests, Unity assets, payment verifier, fraud tooling or admin tooling were implemented or executed. No staging tests, database query, Unity compile/EditMode test, Android build or deployment was performed.
- Current wallet production activation remains NO-GO until all Critical tests pass with evidence, High controls are accepted, accountable owners are assigned and release review is signed.
- Next gate: obtain an authorized redacted environment evidence pack and assign accountable owners; then implement and test server-side controls. Do not activate the wallet from documentation alone.


## 72. WP-MP — room leave failure-state correction (2026-12-27)

- Audited `NusantaraRoomService`, roster snapshot/readiness contracts, team roster applier, room UI controller and multiplayer EditMode contract tests.
- Found a state-consistency defect in `LeaveRoomAsync`: the local `activeSession` reference was cleared before awaiting `ISession.LeaveAsync()`. If the SDK operation failed, the client lost its retry/reference state and could incorrectly present itself as no longer in a room.
- Corrected the operation order: retain the session while leave is pending; clear the reference only after `LeaveAsync()` succeeds and only if the active reference still points to that session. On failure, retain the session, report that the player may still be in the room and rethrow for the UI error path.
- This is a client-side failure-state correction only. It does not establish authoritative host identity, server roster locking, synchronized gameplay, or successful remote membership removal after an ambiguous network timeout.
- Existing room code remains a Unity Multiplayer Services session/Relay starter for 10 participants. It is not a completed authoritative 5v5 FPS networking implementation.
- No new tests were added or executed. No Unity compile, EditMode test, multiplayer session, Relay allocation, Android build or device test was run. Verification performed here is repository read-back of the changed source only.
- Next gate: inspect the SDK's actual session change/event API and current Unity package lock before implementing live roster/player-count updates; do not guess event signatures or claim live counts until verified. Then add failure-path tests for leave retry and UI state.


## 73. WP-MP — live session membership events and SDK 2.6 leave lifecycle (2026-12-27)

- Confirmed project dependencies: `com.unity.services.multiplayer` 2.6.0 and Unity Editor 6000.3.0f1.
- Implemented event subscriptions in `NusantaraRoomService` for `ISession.Changed`, `PlayerJoined`, `PlayerHasLeft`, `RemovedFromSession`, `Deleted` and `StateChanged`; matching unsubscriptions are performed when clearing the local session.
- The service now republishes `PlayerCountChanged` from the current SDK session count on session/player changes, rather than updating the UI only at create/join/leave button operations.
- When the local player is removed, the session is deleted, or its state becomes Disconnected/Deleted, the service clears the matching active session, publishes an empty room count and clears the displayed room code.
- Important correction to Section 72: the earlier “retain session on every LeaveAsync exception” assumption is not safe for Multiplayer Services 2.6.0. The 2.6 release notes state that partial leave/delete/sign-out failures can still disconnect and remove the local session while the operation throws. The implementation now inspects `ISession.State`: clear the session if Disconnected/Deleted; retain it for retry only if it remains active. This supersedes the blanket retry assumption in Section 72.
- Official API references used: Unity Multiplayer Services SDK session events, session player events, session states and 2.6.0 release notes. Session event delivery can be unreliable or out of order; UI count is therefore read from the SDK's current session snapshot when callbacks arrive, not inferred by incrementing/decrementing a local counter.
- Scope remains limited to client-side session lifecycle and displayed member count. This does not provide canonical account identity mapping, authoritative game roster/team assignment, host-only match start, Netcode for GameObjects gameplay synchronization, dedicated-server authority, reconnect UX, or production multiplayer verification.
- Source was read back from GitHub after the change. Static text checks were performed for event subscription/unsubscription, live count publication and leave-state handling; these are not compiler or runtime tests.
- No Unity compile, EditMode tests, multiplayer session, Relay connection, Android build or device test was executed. No live service was accessed.
- Next gate: inspect exact player collection and member identity APIs for package 2.6.0, then build a trusted mapping from SDK session member IDs to canonical account IDs without using display names as identity. Preserve host/server authority checks and do not infer match roster readiness from player count alone.


## 74. WP-MP — NGO/session player mapping and trusted membership snapshot (2026-12-27)

- Enabled `WithPlayerMapping()` on both room creation and room join options. This uses the Multiplayer Services 2.6.0 integration that maps Netcode for GameObjects client IDs to Unity session player IDs; it is not a mapping to Nusantara's canonical account database.
- Added `TryGetConnectedSessionPlayerIds` to expose a validated copy of the current SDK `ISession.Players` IDs. It rejects empty/duplicate IDs and checks that the snapshot count matches the SDK's `PlayerCount`.
- Explicit identity boundary: Unity session player IDs establish authenticated session membership only. They must not be silently treated as Nusantara canonical `AccountId` values. A trusted account-service mapping remains required before constructing `NusantaraSessionMemberIdentity` and authorizing account-scoped roster/team decisions.
- Subscribed/unsubscribed to `PlayerPropertiesChanged` so visible roster-related player metadata can trigger a refresh notification.
- UI now rehydrates room code/player count when re-enabled after the room service already has a session, and keeps the leave button synchronized when the session is removed or cleared.
- Official basis: Unity Multiplayer Services 2.6.0 release notes document `WithPlayerMapping`, `ISession.TryGetPlayerId`, and `IReadOnlyPlayer.TryGetClientId`; Unity session docs expose `ISession.Players` and `IReadOnlyPlayer.Id`. Player mapping reserves one player-property slot, so future player metadata design must account for that capacity.
- Source files were read back from GitHub after changes. No Unity compile, EditMode test, NGO client connection, Relay allocation, multiplayer session, Android build or device test was run. This is source-level implementation only.
- Next implementation gate: integrate authenticated Nusantara account identity with Unity Authentication using a verified account-linking/backend contract. Do not use display names, client-submitted Account IDs, or an anonymous session ID as proof of ownership. Once trusted mapping exists, adapt the existing room identity-binding contract and host-authoritative 5v5 roster flow.


## 75. WP-MP — trusted Unity Player ID to Nusantara Account ID resolution contract (2026-12-27)

- Added `INusantaraAccountIdentityResolver` as the explicit asynchronous backend boundary. Its contract accepts the current Unity Player ID set and returns the trusted backend mapping; it does not ship a concrete HTTP client, endpoint, credentials, or backend.
- Added `NusantaraTrustedAccountIdentityResolution.TryCreateSessionMembers` to convert a resolved mapping into the existing `NusantaraSessionMemberIdentity(AccountId, ParticipantId)` pairs.
- The conversion fails closed unless mapping keys match the current session IDs exactly, each account ID is nonblank/canonical and unique, every session player is unique, and no extra mapping key exists. ParticipantId remains the Unity Authentication Player ID; AccountId remains the stable Nusantara backend account ID.
- Added EditMode test source covering exact mapping, missing/extra mappings, duplicate accounts/session IDs, blank/noncanonical IDs, and empty/null snapshots. Tests were added but NOT executed because no Unity Editor/test runner is available in this workflow.
- Security boundary: the pure resolver contract cannot authenticate its implementation. A future adapter must send a short-lived Unity Authentication credential over HTTPS to a backend that verifies it server-side, derives Player IDs from verified claims, and returns only the mapping for the authenticated caller's current session members. Client-supplied Account IDs are never proof.
- No concrete backend, identity mapping database, token verification, provider linking/recovery, or account resolver implementation is present. Therefore the room service is not yet wired to this interface and match start remains blocked until trusted resolution is deployed and verified.
- GitHub source read-back and static checks are the only verification performed; no Unity compile, NUnit/EditMode execution, live Unity session, backend request, Relay connection, Android build, or device test was run.
- Next gate: implement and test the smallest backend identity-resolution endpoint only after selecting the provider/server verification method and backend runtime. Then add a Unity client adapter that obtains the credential from Unity Authentication without logging it, calls the endpoint over HTTPS, and passes the response through this fail-closed contract. Do not fabricate an endpoint or token validation behavior.


## 76. WP-B — canonical account and Unity identity PostgreSQL schema draft (2026-12-27)

- Added `Backend/postgres/003_account_identity_mapping_schema.sql` as a design-only additive schema draft.
- Introduces stable UUID `nusantara_accounts.account_id`, account lifecycle status, and `unity_account_identities` mapping records scoped by Unity project and environment.
- A partial unique index prevents one active Unity principal from mapping to multiple Nusantara accounts within the same project/environment. Revoked identities retain history rather than being deleted.
- Adds an identity audit envelope for link, revoke and recovery-review events. No provider tokens, bearer credentials, email addresses, or raw secrets are stored.
- The schema explicitly requires trusted backend verification of Unity Authentication credentials, deriving the Unity Player ID from verified claims, atomic account/mapping creation, conflict-safe linking, and server-only database privileges.
- Alignment note: wallet schema drafts 001/002 use legacy `player_id` column names with comments that values must represent Nusantara Account ID. Before any deployment, a separately reviewed additive migration must reconcile those legacy names/types with the UUID `account_id` representation. Existing draft migrations must not be edited if ever applied.
- This SQL is NOT deployed, executed, validated against a selected PostgreSQL version, or security-reviewed. It is not connected to a backend runtime. No endpoint, Unity token verifier, database, credentials, CI migration test, or staging environment is present.
- Next gate: choose and document backend hosting/runtime and PostgreSQL provider based on Android-independent server secret handling, free-tier limits/cost, backups, regional/data protection requirements and operational capability. Then implement a server-side token verifier and transactional identity-resolution endpoint, with disposable staging identities and database concurrency tests before wiring Unity client transport.


## 77. WP-B — canonical wallet v1 client DTO boundary (2026-12-27)

- Added `Assets/Scripts/Economy/DiamondWalletV1Contracts.cs` with dedicated wire DTOs matching the canonical account-oriented API: wallet `accountId`, transfer `recipientAccountId`, and success response containing only `senderWallet`.
- The transfer request contains no sender identity field. The backend must derive the sender from verified authentication.
- Added validation for identifier shape, nonnegative balances and overflow, positive transfer amount, and the two permitted source buckets (`TopUp` and `TournamentReward`).
- Added `Assets/Tests/EditMode/DiamondWalletV1ContractsTests.cs` covering valid account snapshots, malformed account IDs, negative/overflow balances, both transferable buckets, invalid recipients/amounts/buckets, and successful response requirements.
- Compatibility boundary: legacy `DiamondWalletContracts.cs`, `DiamondWalletService.cs`, and `IDiamondWalletTransport.cs` are deliberately unchanged. The new v1 DTOs are not yet wired to a transport or UI, avoiding an unverified breaking rename of serialized public fields. A later integration pass must migrate callers/serialization atomically and then compile in Unity.
- Tests were added but not executed. No Unity compilation, backend request, database migration, live transfer, or Android build was run.
- Next gate: implement and test an authenticated HTTP transport only after backend runtime, hosting, token-verification method, and a real staging endpoint are selected. The transport must send the exact v1 JSON field names and Idempotency-Key, reject malformed/extra fields, and never accept sender identity from the client.


## 78. WP-B — wallet v1 transport seam and rejection semantics (2026-12-27)

- Added `IDiamondWalletV1Transport`, an authenticated transport boundary that accepts canonical v1 DTOs and does not accept a sender ID or production URL.
- Added `DiamondWalletV1Service` to validate wallet snapshots and transfer requests/responses before returning data to UI callers. It does not mutate or cache balances.
- Corrected `DiamondTransferV1Result` so a well-formed business rejection (`accepted=false`, stable `errorCode`, no transaction ID) is valid data rather than a malformed success. Successful responses still require a transaction ID and validated sender wallet snapshot.
- Added `DiamondWalletV1ServiceTests.cs` for missing transport, malformed wallet snapshot, valid wallet snapshot, invalid request short-circuit, exact request object/idempotency preservation, valid business rejection, and malformed success response.
- Transport contract rule: a future HTTP adapter maps HTTP 200 success JSON and documented non-2xx `{errorCode}` responses into the typed result; it must reject unknown error codes, malformed JSON, unexpected properties, wrong content types, and mismatched Idempotency-Key. Authentication must come from the active session credential.
- This is an interface/service seam only. No HTTP implementation, base URL, authentication provider, backend, staging endpoint, or live wallet operation exists. Tests were added but not run; Unity compile and Android build remain unverified.
- Next gate: choose backend host/runtime and identity-token verification method; only then implement a concrete HTTPS adapter and test it against disposable staging accounts.
## 79. WP-B — strict wallet v1 business rejection payload alignment (2026-12-27)

- Tightened `DiamondTransferV1Result.TryValidate`: business rejection now accepts only the stable `errorCode` allowlist defined by the wallet v1 API contract.
- Rejection payloads must not contain `transactionId` or `senderWallet`; this matches the API's non-2xx error envelope and prevents a rejection from smuggling an unrequested wallet snapshot.
- Added EditMode test cases for documented rejection codes, unknown/empty rejection codes, and rejection payloads that incorrectly include a sender wallet snapshot.
- Updated `Docs/DIAMOND_WALLET_BACKEND_API.md` to state the strict rejection response shape and client allowlist behavior.
- Both TopUp and TournamentReward remain transferable; this change only tightens response validation and does not change economy rules.
- Static GitHub read-back is required after these commits. Unity compilation and EditMode tests have NOT been run; no HTTP adapter, backend, staging endpoint, or live transfer exists.
- Next gate remains selection of backend runtime/hosting and verification method, followed by an actual authenticated transport built against a deployed staging contract. Do not invent provider credentials, URLs, or test outcomes.
## 80. WP-B — authenticated wallet v1 client orchestration seam (2026-12-27)

- Added `IDiamondWalletV1RequestTransport` in the Economy assembly as the lower-level authenticated request boundary. It receives the short-lived access token explicitly and does not accept a sender/account ID.
- Added `AuthenticatedDiamondWalletV1Transport` in the Player assembly. It obtains the active token through the existing `IPlayerAccessTokenProvider` for each wallet read/transfer, rejects missing credentials before dispatch, passes cancellation through, and forwards the exact validated transfer request object.
- Added `AuthenticatedDiamondWalletV1TransportTests.cs` covering token forwarding, missing-token rejection, invalid request short-circuit, exact request preservation, and cancellation before token acquisition. Corrected the test to use the canonical `DiamondBucket` enum from the v1 DTO contract.
- Updated `Docs/WALLET_UNITY_CLIENT_INTEGRATION_PLAN.md` to reflect the new dependency seam and clearly distinguish it from a concrete HTTP implementation.
- This is client-side orchestration only. There is no provider-specific token implementation, concrete HTTPS request transport, endpoint/base URL, backend runtime, staging service, or production credential. Do not treat this as working wallet networking.
- Tests are source only and have NOT been executed; Unity compilation, Android build, and device tests remain unverified.
- Next gate: inspect and verify the actual Unity Authentication SDK token API and official server verification contract, then implement provider adapter and HTTPS transport only after a real backend runtime/endpoint is selected.
## 81. WP-B — UGS Authentication token contract verification (2026-12-27)

- Checked current official Unity Authentication documentation for token lifecycle and client API terminology. `AuthenticationService.AccessToken` is the SDK surface for the current signed-in player's short-lived bearer token; Unity Web API responses refer to the UGS-issued JWT as `idToken`.
- Clarified `IPlayerAccessTokenProvider` documentation: the UGS implementation must return the current UGS ID/access token, never the long-lived session token and never a raw Google/Apple external-provider token.
- Updated `Docs/UGS_ID_TOKEN_VERIFIER_CONTRACT_GATE_0_5.md` with official JWKS/token guidance and claim optionality. The current Unity Web API page lists `exp` and `nbf` and marks `sub`, `project_id`, `jti`, and `iss` optional; exact project token profile must be confirmed from real configured tokens before finalizing verifier requirements. JWKS guidance describes roughly eight-hour refresh and refresh on unknown kid while avoiding rate-limit abuse.
- Updated the wallet integration plan with the concrete token terminology and dependency blocker.
- Repository manifest currently does not declare `com.unity.services.authentication`; no package lock is present. Exact Unity 6.3-compatible Authentication package version and resolved API are unverified. Therefore no provider-specific C# adapter was added, and no guessed package dependency was committed.
- Official references reviewed: https://docs.unity.com/en-us/services-web-apis/client-auth ; https://docs.unity.com/en-us/authentication/session-management ; https://docs.unity.com/en-us/authentication/get-started
- This is a documentation/interface-contract verification only. No Unity SDK compilation, EditMode tests, backend verifier, JWKS fetch implementation, live authentication, Android build, or staging test was run.

## 82. WP-B — Unity Authentication SDK token adapter

- Official Unity package release matrix for Editor 6000.3 lists `com.unity.services.authentication@3.9.1` as released for Unity 6.3. The repository manifest now declares version 3.9.1 and the Player assembly references `Unity.Services.Authentication`.
- Added `UnityAuthenticationAccessTokenProvider`, implementing `IPlayerAccessTokenProvider` with `AuthenticationService.Instance.IsAuthorized` and `AuthenticationService.Instance.AccessToken`. It returns no token when the SDK says the player is not authorized, checks cancellation, and never reads/exposes the long-lived session token.
- Added deterministic provider tests for authorized token retrieval, unauthorized state, empty token, cancellation, and null dependencies.
- This adapter only reads the already-authenticated SDK state. It does not initialize Unity Services, sign in, link an identity, or provide account recovery. Those remain the responsibility of the app authentication bootstrap and account-linking workflow.
- Official documentation: Unity package release matrix for 6000.3; Unity Authentication Session Management; Unity Client Authentication and ID Token/JWKS validation guidance.
- Commits recorded for manifest, assembly definition, adapter, tests, and wallet integration plan.
- **Verification boundary:** GitHub source read/write only. Unity Package Manager resolution, generated packages-lock.json, C# compilation, EditMode test execution, Android build/device test, backend token verifier, live API endpoint, and online wallet are NOT verified or deployed.

## 83. WP-B — Shared Unity Services and player authentication bootstrap

- Added `Assets/Scripts/Player/PlayerAuthenticationBootstrap.cs`. Its `Shared` singleton serializes initialization/sign-in through one semaphore so all callers share a single in-process authentication lifecycle.
- The production adapter initializes Unity Services when not initialized, checks `AuthenticationService.Instance.IsAuthorized`, and calls `SignInAnonymouslyAsync` only when authorization is absent. It verifies authorization again before returning success.
- This follows Unity's documented cached-session behavior: `SignInAnonymouslyAsync` restores a cached player when session credentials exist; otherwise it creates an anonymous player. The project must still add a recoverable external identity-linking/account recovery flow. Never clear session tokens merely to force a new player.
- `NusantaraRoomService.InitializeAsync` now delegates to the shared bootstrap, removing its duplicate `isInitializing` loop and checking valid authorization rather than only `IsSignedIn`.
- Player assembly explicitly references `Unity.Services.Core`. Added EditMode source tests for already-authorized flow, sign-in flow, failed authorization, cancellation, and invalid dependencies.
- Official references: Unity Authentication session management and anonymous sign-in documentation; Unity Authentication 3.9.1 release matrix for Editor 6000.3.
- Status: source files committed and to be statically read back. Unity Package Manager resolution, compilation, EditMode execution, Android build/device test, external identity linking, backend verifier, and live wallet API remain unverified/not deployed.

## 84. WP-B — Bootstrap-aware authenticated token composition

- Added `BootstrappedPlayerAccessTokenProvider`. Before returning a token to profile or wallet transports, it awaits the shared `PlayerAuthenticationBootstrap`, checks cancellation, and then reads the current UGS access token through the provider abstraction.
- The default composition uses `PlayerAuthenticationBootstrap.Shared` and `UnityAuthenticationAccessTokenProvider`.
- Failed initialization/sign-in short-circuits before token retrieval. Empty token values are normalized to null. No caller-supplied player ID or session token is accepted.
- Added EditMode source tests for authentication-before-token ordering, failed-bootstrap short-circuit, empty-token handling, and null dependencies.
- Composition rule: use the same `BootstrappedPlayerAccessTokenProvider` instance for profile and wallet authenticated transports to ensure both use the same shared player lifecycle.
- Source-level work only. Unity package resolution, C# compilation, EditMode execution, actual profile/wallet HTTP transports, backend verifier, Android build, and device/network tests remain unverified.

## 85. WP-B — Read-only account security status client service

- Added `IPlayerAccountSecurityTransport` and `PlayerAccountSecurityService` under `Assets/Scripts/Player`. This is a read-only authenticated client seam for retrieving the current player's account-link status.
- The transport contract explicitly forbids client-supplied account/player IDs; the backend must resolve the account from the verified player session.
- Service results distinguish success, missing configuration, empty response, unauthorized session, explicit service outage, and timeout. A missing/failed response is never silently represented as an unlinked guest account.
- Added EditMode source tests covering guest and linked status, provider display preservation, missing transport, empty response, unauthorized response, service outage/timeout, and cancellation.
- Updated `Docs/ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md`. No backend endpoint, JSON schema, provider linking flow, unlink/recovery mutation, or wallet authorization was invented or implemented.
- Verification boundary: files committed to GitHub branch only. Unity compilation, EditMode execution, concrete HTTPS transport, backend deployment, and Android runtime remain unverified.

## 86. WP-B — Combined player account overview orchestration

- Added `PlayerAccountOverviewService` to load the current player's validated profile summary and server-authoritative account-link status concurrently, then compose `PlayerAccountScreenSnapshot`.
- Guest recovery prompt is shown only after an explicit successful `GuestUnlinked` response. Missing configuration, empty security response, unauthorized session, timeout, and service outage do not become a guest state.
- Added EditMode source tests for guest and linked account snapshots, unavailable security service, unauthorized status, missing profile, missing dependencies, and cancellation.
- Updated `Docs/ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md`.
- This is client-side read-only orchestration, not a connected UI, provider linking, recovery endpoint, wallet authorization, or concrete HTTPS backend transport.
- Verification boundary: GitHub source read-back only; Unity compilation, EditMode execution, backend/API integration, and Android build/device tests have not been run.

## 87. WP-B — Authenticated account security request transport

- Added `IPlayerAccountSecurityRequestTransport` as the lower-level read-only request seam.
- Added `AuthenticatedPlayerAccountSecurityTransport`, which obtains the short-lived token from `IPlayerAccessTokenProvider`, rejects missing/blank tokens before sending, and forwards cancellation.
- Added EditMode source tests for token forwarding, missing token rejection, missing dependencies, and cancellation before/after token acquisition.
- Updated `Docs/ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md`.
- No URL, HTTP verb, wire DTO, retry policy, or backend endpoint was invented. The concrete HTTPS request implementation remains blocked until an approved backend API contract exists.
- Verification boundary: source files committed to the GitHub branch; Unity compilation, EditMode execution, backend integration, and Android runtime have not been verified.


## 88. Status note — sequence gap

- No Section 88 implementation or Section 88 record is present in the current branch history inspected for this continuation.
- Do not infer that Section 88 was completed from conversation wording alone. Preserve this gap for reconciliation against the full project plan; Section 89 work below is independently scoped and does not claim to replace Section 88.

## 89. WP-B — Account overview fault isolation and fail-closed presentation

- Hardened `PlayerAccountOverviewService` so unexpected faults from the parallel profile/security reads are mapped to safe presentation outcomes instead of escaping as unhandled task exceptions.
- Unexpected account-security faults map to `ServiceUnavailable`; unexpected profile faults map to `ProfileUnavailable`; unauthorized faults from either side map to `AuthenticationRequired`.
- Caller cancellation is rethrown and is not converted into a guest prompt or ordinary failure snapshot.
- Added EditMode source tests for unexpected account-security faults, unexpected profile faults, and unauthorized faults in the combined overview.
- Updated `Docs/ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md` with the fault-isolation contract.
- No identity state is inferred from transport failure. No endpoint, response schema, retry strategy, or backend behavior was invented.
- Verification boundary: GitHub source write/read-back only. Unity compilation, EditMode test execution, backend/API integration, Android build/device tests, and production runtime remain unverified.


## 90. WP-B — Shared authenticated account overview composition

- Added `PlayerAccountOverviewComposition.Create` as the single composition point for profile and account-security reads.
- Injects the same `IPlayerAccessTokenProvider` instance into both authenticated transport decorators. Each request independently obtains a current short-lived token; this layer does not cache credentials.
- Requires all three dependencies (token provider, profile request transport, account-security request transport) and rejects missing dependencies immediately.
- Added EditMode source tests confirming both reads use the shared provider and that each missing dependency is rejected.
- Updated `Docs/ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md`.
- This is composition only. No concrete HTTP transport, endpoint, JSON schema, provider-linking action, or backend deployment was introduced.
- Verification boundary: GitHub source write/read-back only. Unity compilation, package resolution, EditMode execution, Android build/device testing, and backend/API integration remain unverified.


## 91. WP-B — Account overview load lifecycle coordination

- Added `PlayerAccountOverviewLoadCoordinator` to own the lifetime of read-only account overview loads for a screen/session.
- A newer request cancels the previous request; caller cancellation is linked; disposal cancels active work and rejects future loads.
- The coordinator checks that a completed response still belongs to the active load before returning it, preventing stale responses from replacing newer screen state.
- Cancellation is preserved as cancellation and is never translated into a guest prompt or a successful snapshot.
- Added EditMode source tests for superseding requests, disposal, and constructor dependency validation.
- This is a lifecycle primitive, not a completed account screen. No scene, prefab, UI binding, concrete backend transport, endpoint, or live service was added.
- Verification boundary: source and documentation committed and read back from GitHub. Unity compilation, EditMode execution, scene/UI integration, backend/API integration, Android build/device testing, and production runtime remain unverified.


## 92. WP-B — Read-only account overview screen adapter

- Added `PlayerAccountScreenPresentation` to provide Indonesian display text for account overview states without exposing internal player IDs, provider subjects, access tokens, or raw exception details.
- Service unavailability is displayed as an unverified security status and is never mislabeled as a guest account. Authentication-required state does not expose profile details.
- Added `PlayerAccountOverviewScreenController` under `Assets/Scripts/UI`. It receives an already-composed `PlayerAccountOverviewService` through `Configure`, uses Section 91 lifecycle coordination for refresh, and cancels active work when disabled.
- Added EditMode source tests for guest warning, linked provider display, fail-closed service outage messaging, authentication-required profile hiding, and null snapshot handling.
- This is a view adapter only. No scene, prefab, Inspector references, composition root, HTTP transport, endpoint, provider linking, recovery operation, or backend deployment was added.
- Verification boundary: source and docs committed/read back from GitHub. Unity compilation, EditMode execution, Inspector wiring, scene integration, backend/API integration, Android build/device testing, and production runtime remain unverified.


## 93. WP-B — Account overview API and session credential boundary alignment

- Audited Sections 90–92 against Gates 3.1, 3.2, 3.3 and 3.4 and the canonical account identity/wallet alignment decisions.
- Recorded a critical credential-stage distinction: the current Unity Authentication provider credential is for the trusted provider-verification/exchange boundary; Gate 3.1 specifies a Nusantara game-session credential for subsequent protected APIs. Existing authenticated profile/security adapters currently accept an untyped string and do not distinguish these credential stages.
- Recorded proposed read-only own-profile and own-security API semantics, both deriving the owner from the verified game session and accepting no client-selected account/player ID. These routes remain proposals, not deployed endpoints.
- Identified DTO alignment gaps: `PlayerProfile.playerId` must be explicitly mapped to the approved public identifier and must never expose the internal `game_account_id` or provider subject; profile/career fields need Gate 3.4 and trusted Match/Tournament allowlists; account-security wire enums require an explicit mapping.
- Reaffirmed the canonical owner as one server-issued `game_account_id UUID`. Existing wallet/economy SQL drafts still use legacy TEXT player-ID columns and require separately reviewed, evidence-based additive migration/reconciliation; no blind UUID casts or edits to applied migrations.
- Preserved the economy rule: both TopUp and TournamentReward diamonds are transferable, with source provenance retained for audit; ordinary matches grant no diamonds.
- Added `Docs/ACCOUNT_OVERVIEW_API_SESSION_BOUNDARY_SECTION_93.md` with credential boundary, proposed read contracts, privacy allowlists, error handling, implementation sequence, acceptance checklist, and explicit non-claims.
- No endpoint, backend, OpenAPI schema, HTTP transport, serializer, session storage, verifier, SQL migration, or scene wiring was added. No API/database call, Unity compile, EditMode test, Android build, or live account read was performed.
- Next safe implementation is gated on approved game-session credential lifecycle, backend verifier/account mapping, and versioned OpenAPI response schemas. Do not connect the current UGS provider-token adapter directly to protected account APIs by guessing.


## 94. WP-B — Typed Nusantara game-session credential boundary

- Added `PlayerGameSessionCredential`, an explicit typed wrapper for a Nusantara-issued game-session secret. Its string representation is redacted; its Value remains secret material restricted to approved transports.
- Added `IPlayerGameSessionCredentialProvider`, separate from `IPlayerAccessTokenProvider`, which continues to represent the Unity Authentication provider credential.
- Added typed own-profile and own-account-security request transport interfaces that accept only the Nusantara game-session credential and no client-selected owner/player ID.
- Added `PlayerGameSessionCredentialTests.cs` source tests for empty credential rejection, redacted ToString, typed provider return, and cancellation propagation.
- Added `Docs/GAME_SESSION_CREDENTIAL_TYPED_CONTRACT_SECTION_94.md`.
- Existing Section 90/92 composition is intentionally not rewired: no approved backend exchange/session API, secure storage, refresh/revocation implementation, or staging environment exists. Never convert a UGS provider token into a Nusantara game-session credential.
- No backend, endpoint, token issuer, secure storage, HTTP transport, scene wiring, or production authentication was added. Unity compilation and EditMode tests were not run.
- Economy invariant unchanged: TopUp and TournamentReward diamonds remain transferable with source provenance; ordinary matches award no diamonds.


## 95. WP-B — Account wire DTO and status mapping readiness

- Audited `PlayerProfile`, `PlayerProfileSummary`, `PlayerAccountLinkState`, the Gate 3.4 profile/privacy contract, and the account lifecycle security-state design.
- Confirmed `PlayerProfile.playerId` remains semantically ambiguous: it must not be assumed to mean public Player ID, username, internal `game_account_id`, or provider subject. The eventual API contract must explicitly separate public ID, username, display name, and private canonical owner identity.
- Recorded that the existing ASCII 3–16 `PlayerDisplayNameValidator` is legacy display-name feedback only; it is not an approved username policy. Gate 3.4 still leaves canonical username normalization, uniqueness scope, Unicode/confusable handling, reserved names, and rename policy open.
- Recorded that `PlayerProfileSummary` checks domain consistency but is not a wire-schema validator or authority for competitive statistics. Future wire DTOs must be separate, allowlisted, and mapped only from trusted Match/Tournament projections.
- Recorded that the UI `PlayerAccountLinkStatus` enum differs from Gate 0.6 server security states. No numeric cast or unknown-to-guest fallback is allowed; an explicit exhaustive mapper requires an approved server vocabulary.
- Added `Docs/ACCOUNT_WIRE_DTO_STATUS_MAPPING_SECTION_95.md` with the required versioned OpenAPI decisions, DTO/validator implementation requirements, negative-test matrix, and acceptance checklist.
- No speculative DTO, JSON property, server status string, serializer dependency, endpoint, HTTP transport, or API call was added. The implementation remains gated on approved OpenAPI/schema and game-session contract.
- Unity compilation, EditMode tests, backend/OpenAPI validation, staging, Android build, and device tests were not run. TopUp and TournamentReward diamonds remain transferable with provenance; ordinary matches grant no diamonds.


## 96. WP-B — Cross-module API authentication and identity exposure audit

- Audited Gate 3.3, Sections 93–95, the typed game-session credential contract, and `Docs/DIAMOND_WALLET_OPENAPI.yaml`.
- Identified that Wallet OpenAPI uses generic Bearer/JWT wording without identifying whether the credential is a Unity provider credential or a Nusantara game-session credential. Under the current Gate 3.1/3.3 architecture, protected Wallet APIs must use the approved Nusantara game-session credential; UGS provider credentials remain at the approved exchange boundary.
- Identified that WalletSnapshot currently requires `accountId` described as the stable Nusantara Account ID, while canonical `game_account_id UUID` is an internal owner key. The client-visible necessity and privacy of this field must be resolved before shipping; do not expose internal owner IDs without a justified approved contract.
- Identified recipient reference ambiguity (`recipientAccountId`) against the distinct public Player ID and private canonical owner model. Recipient lookup must be public-safe and server-resolved; sender identity remains session-derived.
- Identified error-envelope mismatch: Gate 3.3 proposes `code/message/correlation_id`, while Wallet OpenAPI defines `errorCode/message`. Account and Wallet contracts need a shared versioned error convention.
- Added `Docs/CROSS_MODULE_API_AUTH_IDENTITY_EXPOSURE_AUDIT_SECTION_96.md` with cross-service invariants and an OpenAPI reconciliation checklist.
- Did not edit Wallet OpenAPI or add speculative field renames because recipient identifier and shared error semantics require cross-module approval. No endpoint, backend, issuer, transport, serializer, database migration, or deployment was added.
- Unity, EditMode, OpenAPI validation, backend, staging, and Android tests remain unrun. TopUp and TournamentReward diamonds remain transferable with provenance; ordinary matches award no diamonds.


## 97. WP-B — Wallet API v2 identity-safe contract reconciliation

- Reconciled Wallet identity against Gate 3.3 session authority, Gate 3.4 public/private identity separation, Gate 3.5 discovery, Gate 2.1 block policy, and the existing Wallet v1 Section 63 error mapping.
- Preserved v1 field meanings as historical draft compatibility (`accountId`, `recipientAccountId`); do not silently rename or reinterpret those v1 fields.
- Added `Docs/DIAMOND_WALLET_OPENAPI_V2_DRAFT.yaml` as a separate incompatible v2 draft. V2 removes owner identifiers from wallet snapshots and transfer responses and accepts `recipientPublicPlayerId` as a public lookup key only; the server must resolve it to canonical private `game_account_id` after privacy, discoverability, block and restriction checks.
- V2 explicitly requires a Nusantara-issued game-session credential for protected Wallet operations. It does not assume JWT format; issuer, audience, expiry, refresh and revocation details remain gated on the approved session issuer contract. Unity provider credentials are not substitutes.
- Preserved Wallet's existing `errorCode` vocabulary and HTTP mapping from Section 63. Cross-service consistency is semantic; optional correlation tracing belongs in HTTP headers, not a forced rename of Wallet's error body.
- Added `Docs/WALLET_API_V2_IDENTITY_SAFE_RECONCILIATION_SECTION_97.md` with migration controls, privacy behavior, idempotency, acceptance tests and explicit non-claims.
- No server endpoint, public-ID resolver, credential issuer/storage, database migration, HTTP transport, production API, or live transfer was implemented. OpenAPI validation, Unity/EditMode, backend, staging and Android tests remain NOT RUN.
- Economy invariants unchanged: both TopUp and TournamentReward diamonds remain transferable with provenance; ordinary matches award no diamonds.

## 98. Audit DTO Wallet v1/v2 dan kontrak klien v2 (2026-12-27)

Status: **ADA DI REPOSITORY — DTO v2 dan tes sumber ditambahkan; eksekusi Unity belum diverifikasi.**

- Audit menemukan tiga keluarga kontrak yang berbeda: `DiamondWalletContracts.cs` (model historis tanpa versi), `DiamondWalletV1Contracts.cs` (wire v1 berbasis account ID), serta `NusantaraDiamondWalletContracts.cs` / `NusantaraDiamondTransferContracts.cs` (model domain/ledger). Jangan menganggap semuanya DTO wire yang saling kompatibel.
- Ditambahkan `Assets/Scripts/Economy/DiamondWalletV2Contracts.cs` sebagai kontrak terpisah untuk draft `/v2`. Snapshot tidak memuat owner ID; request memakai `recipientPublicPlayerId`; result sukses hanya memuat wallet pengirim; error code mengikuti enum string pada OpenAPI v2 draft.
- Validator v2 memeriksa saldo negatif/overflow, revision, recipient kosong, amount, source bucket, kecocokan persis `Idempotency-Key` dan `requestId`, respons sukses cacat, serta error code tak dikenal.
- Ditambahkan `Assets/Tests/EditMode/DiamondWalletV2ContractsTests.cs`, termasuk pemeriksaan refleksi bahwa DTO v2 tidak mempunyai field internal account ID, `recipientAccountId`, `recipientPlayerId`, `senderAccountId`, atau wallet penerima.
- Laporan audit: `Docs/WALLET_V1_V2_DTO_AUDIT_SECTION_98.md`.
- V1 dan model historis dipertahankan tanpa perubahan; tidak ada dual-accept, konversi otomatis, transport, endpoint, credential, backend, database, atau wiring runtime baru.
- Batasan: OpenAPI v2 masih draft; serializer/transport kelak wajib menolak properti JSON tambahan sesuai `additionalProperties: false`. DTO validator ini sendiri tidak dapat membuktikan perilaku parser terhadap properti asing. Panjang/format karakter Public Player ID belum ditetapkan dalam OpenAPI, jadi tidak ditambahkan asumsi format.
- Kedua bucket `TopUp` dan `TournamentReward` tetap transferable dan terpisah untuk audit. Match biasa tetap tidak memberi diamond.
- Belum ada klaim Unity compilation atau eksekusi EditMode tests; perubahan kode dan tes baru ada di repository.


## 99. Audit batas keamanan transport Wallet v2 (2026-12-27)

Status: **RANCANGAN KEAMANAN / BELUM DIWIRE KE RUNTIME.** Audit memeriksa kontrak credential Section 94, DTO Section 98, dan OpenAPI v2 draft.

- Laporan: `Docs/WALLET_V2_TRANSPORT_SECURITY_BOUNDARY_SECTION_99.md`.
- Wallet v2 hanya boleh memakai `PlayerGameSessionCredential` yang diterbitkan issuer sesi Nusantara setelah kontrak issuer, audience, expiry, refresh dan revocation disetujui. Token Unity Authentication bukan pengganti credential ini dan tidak boleh menjadi fallback.
- `IPlayerGameSessionCredentialProvider` masih interface; belum ada implementasi secure storage Android, session exchange, refresh/rotation, revocation, HTTP transport atau backend issuer.
- Transport masa depan wajib HTTPS-only, fail-closed, tidak mengirim owner/internal ID, tidak mencatat secret, memiliki timeout/cancellation/batas ukuran, strict JSON parsing (termasuk penolakan properti asing), serta retry transfer hanya dengan requestId, payload, bucket dan Idempotency-Key identik.
- Public Player ID hanya lookup penerima; requestId dan Idempotency-Key hanya idempotensi; keduanya bukan autentikasi atau owner selector. Canonical owner tetap ditentukan server dari game session terverifikasi.
- Tidak dibuat transport palsu, token dummy, atau endpoint placeholder yang diklaim aktif. OpenAPI v2 tetap draft dan `.invalid` bukan endpoint layanan.
- Kedua bucket `TopUp` dan `TournamentReward` tetap transferable dengan provenance ledger; match biasa tidak memberi diamond. Tidak ada perubahan ekonomi atau runtime wiring.
- Tidak ada klaim Unity compile, test execution, Android secure storage, backend, staging, HTTPS, atau transaksi online berhasil. Seluruhnya masih menunggu implementasi dan pengujian nyata.


## 100. Penyelarasan batas schema dan validasi Wallet v2 (2026-12-27)

Status: **ADA DI REPOSITORY — DTO, OpenAPI draft, tes sumber, dan laporan diperbarui; eksekusi Unity belum diverifikasi.**

- Laporan: `Docs/WALLET_V2_SCHEMA_BOUNDS_VALIDATION_SECTION_100.md`.
- Batas panjang diselaraskan: `revision` 1–256, `recipientPublicPlayerId` 1–128, `transactionId` 1–256, `requestId` 1–128, dan `message` maksimum 256 karakter.
- `DiamondWalletV2Contracts.cs` menolak Public Player ID lebih dari 128 karakter; tes sumber menambahkan kasus recipient/revision/transaction ID yang melewati batas.
- OpenAPI v2 draft diperbarui dengan `maxLength` yang sesuai dan tetap mempertahankan `additionalProperties: false`.
- Strict JSON parsing runtime BELUM tersedia. Belum dipilih serializer yang dapat menjamin penolakan properti asing, duplikasi key, tipe salah, atau payload malformed; `JsonUtility` tidak boleh diasumsikan strict.
- Batas Public Player ID 128 karakter merupakan keputusan draft baru yang perlu disepakati backend sebelum OpenAPI final. Tidak ada transport, endpoint aktif, backend, atau runtime wiring baru.
- V1 dan model historis tetap terpisah. TopUp dan TournamentReward tetap transferable dengan provenance terpisah; match biasa tidak memberikan diamond.
- Unity compilation, NUnit/EditMode execution, OpenAPI linting, serializer behavior, backend/staging, dan Android testing belum dijalankan atau diverifikasi.


## 101. Wallet v2 JSON parser decision
- Laporan: `Docs/WALLET_V2_JSON_PARSER_DECISION_SECTION_101.md`.
- Pemeriksaan `Packages/manifest.json` tidak menemukan deklarasi langsung Newtonsoft.Json atau System.Text.Json; `Packages/packages-lock.json` tidak ditemukan pada jalur yang diperiksa, sehingga dependency graph transitive belum dapat dipastikan.
- Kontrak Wallet v2 saat ini memiliki validasi DTO tetapi belum memiliki parser JSON jaringan. Pencarian repository untuk JsonUtility/Newtonsoft/System.Text.Json tidak menghasilkan kecocokan; hasil pencarian bukan bukti absolut bahwa seluruh repository bebas dari penggunaan tersebut.
- Keputusan: jangan menambahkan dependency JSON spekulatif dan jangan menganggap JsonUtility memenuhi strict parsing untuk payload jaringan yang tidak tepercaya. Tunda adapter parser Wallet v2 sampai kompatibilitas Unity 6.3/Android, lisensi, dependency closure, dan perilaku strict benar-benar diverifikasi.
- Acceptance parser wajib menolak unknown properties, duplicate keys, field wajib hilang/null, tipe salah, angka pecahan pada integer, overflow Int64, payload/depth berlebihan, dan memisahkan validasi response sukses/error. Input harus dibatasi sebelum parsing; tidak boleh ada polymorphic type activation dari input jaringan.
- Setelah parser dipilih, implementasikan adapter terbatas dan EditMode tests; jalankan tes di Unity sebelum menyatakan lulus.
- Invarian ekonomi tidak berubah: TopUp dan TournamentReward sama-sama dapat ditransfer dengan provenance dipertahankan; match biasa tidak memberi diamond. Identitas pengirim tetap ditentukan server dari sesi Nusantara terverifikasi.
- Status Section 101: tinjauan repository dan keputusan dokumentasi selesai; parser runtime, package resolution, Unity compile/tests, Android build, backend, dan staging belum dijalankan atau diverifikasi.


## 16. Profile protected-read credential adapter (Section 106, 2026-12-27)

- Added `Assets/Scripts/Player/AuthenticatedPlayerGameSessionProfileTransport.cs` through commit `d0091b87d02d50261caa457aa81074219c438d28`.
- Added `Assets/Tests/EditMode/Player/AuthenticatedPlayerGameSessionProfileTransportTests.cs` through commit `cef43335158b4f2582dd2304d7afbe11a1b07019`.
- Added audit record `Docs/PLAYER_PROFILE_GAME_SESSION_AUTH_ADAPTER_SECTION_106.md`.
- The new adapter requires `IPlayerGameSessionCredentialProvider` and `IPlayerGameSessionProfileRequestTransport`, and forwards only typed `PlayerGameSessionCredential` values to the request boundary. Missing credentials/dependencies fail closed; cancellation is checked around credential acquisition.
- Four EditMode test cases were added to cover credential forwarding, missing session, cancellation, and missing dependencies.
- The legacy `AuthenticatedPlayerProfileTransport` using raw provider access-token strings remains present and is not silently repurposed. The profile API draft must be reconciled with Gates 3.1/3.3 and Sections 93–96 before any concrete API transport is wired.
- Status: **ADA DI REPOSITORY** for adapter/test/doc sources; **BELUM DIVERIFIKASI** for Unity compilation, test execution, secure credential storage, token refresh/revocation, backend/API integration, staging, and Android device behavior. No online profile feature is claimed as working.


## 17. Player Profile API game-session contract reconciliation (Section 107, 2026-12-27)

- Updated `Docs/PLAYER_PROFILE_API.md` in commit `2988895144d3ddfeefe6a8b419ed618989f1c0c0` and corrected the leaderboard credential header/release-gate numbering in a follow-up commit.
- Updated `Docs/PLAYER_PROFILE_BACKEND_INTEGRATION.md` in commit `df85b80bec8cc415305c24a44103577f19343bcd`.
- Protected profile and leaderboard reads now specify a Nusantara-issued game-session credential. Unity/provider proof is restricted to the approved verification/exchange boundary.
- Server derives the canonical internal account owner from the verified session. Client-supplied account IDs, player IDs, usernames, and display names never prove ownership. Public `playerId` response values must not expose internal `game_account_id` or provider subject.
- Profile API errors now use the shared Gate 3.3 `code`, `message`, `correlation_id` envelope. A 401 follows approved game-session refresh/re-auth; a 403 remains an authoritative restriction/access denial.
- The Section 106 typed adapter remains unwired to HTTP. No backend host, token format, session issuer, secure storage, refresh lifecycle, serializer, API endpoint deployment, or live profile/leaderboard functionality is claimed.
- Status: **KONTRAK DOKUMENTASI DISELARASKAN DAN DIBACA ULANG**; Unity compile/tests, OpenAPI validation, backend implementation, staging, and Android verification remain **BELUM DILAKUKAN**.


## 18. Player Profile wire DTO and parser boundary audit (Section 108, 2026-12-27)

- Added `Docs/PLAYER_PROFILE_WIRE_DTO_BOUNDARY_AUDIT_SECTION_108.md`.
- Updated `Assets/Tests/EditMode/Player/PlayerProfileSummaryTests.cs` in commit `14594f89219f0840bef48500074361ccf234307f` with source cases for unknown achievement enum values, duplicate achievement record IDs, and null achievement entries.
- Audit confirms the current profile service consumes domain/read models directly; no dedicated versioned wire DTO layer, explicit mapper, strict JSON parser, or golden profile JSON fixtures were found in the inspected path.
- DTO `TryValidate` methods do not establish strict JSON parsing. Unknown fields, duplicate keys, missing/null fields, wrong primitive types, fractional integer values, overflow, payload size and nesting depth still require parser-level rejection tests.
- No speculative JSON package or parser was added. Section 101 remains authoritative until Unity 6.3/Android compatibility, license, dependency closure, and strict behavior are verified.
- Before implementation, approve exact versioned wire schema, public-safe Player ID semantics, required/nullability/bounds, enum representation, parser limits, and explicit wire-to-domain mapping. `createdAtUtc`/`avatarId` profile field rules and leaderboard page-envelope validation remain open decisions.
- Status: **AUDIT DOKUMENTASI DAN SUMBER TES ADA DI REPOSITORY**; test execution, Unity compilation, parser selection, OpenAPI validation, backend, staging, and Android verification remain **BELUM DILAKUKAN**.
- Economy invariants unchanged: TopUp and TournamentReward diamond buckets remain transferable with provenance retained; ordinary matches do not grant diamonds.


## 19. Player Profile contract readiness (Section 109, 2026-12-27)

- Added `Docs/PLAYER_PROFILE_CONTRACT_READINESS_SECTION_109.md`.
- Updated `Assets/Tests/EditMode/Player/PlayerProfileSummaryTests.cs` in commit `398942bb55e065cd58acceb010ef11478cfdfa7f` with regression source tests for unknown season status, tournament profile owned by another player, and current-season/tournament-season mismatch.
- The existing test suite now has explicit source cases for unknown award/season enums, duplicate and null achievement entries, foreign achievement/tournament ownership, and season mismatch.
- Added a contract readiness matrix covering profile/career/season/tournament/achievement fields, identity, parser, errors and leaderboard pagination. Exact wire schema version, nullability, enum encoding, avatar policy, timestamp lexical rules and parser selection remain unapproved.
- No JSON parser/package, wire DTO, mapper, endpoint, host or backend implementation was introduced. Section 101 parser decision remains a gate; exact file could not be located at the initially expected path during this section, so no claim is made that its full contents were revalidated.
- Status: **DOKUMENTASI DAN SUMBER TES ADA DI REPOSITORY**; Unity compilation/test execution, parser selection/behavior, OpenAPI validation, backend, staging, and Android verification remain **BELUM DILAKUKAN**.
- Economy rules unchanged: TopUp and TournamentReward diamond balances remain transferable with source provenance retained; ordinary matches do not award diamonds.


## 20. Leaderboard page validation (Section 110, 2026-12-27)

- Added `Assets/Scripts/Player/PlayerLeaderboardPage.cs` in commit `355a1dbf4c06a05c3e15d952d7e32037a5001367`. It validates a bounded page of up to 50 rows, page/row season consistency, unique public player references, non-decreasing rank order (ties allowed), and nullable/non-empty opaque cursor semantics.
- Added `Assets/Tests/EditMode/Player/PlayerLeaderboardPageTests.cs` in commit `fa8addacbfa5548e82c7464742454a0786f35e27` with eight test cases for valid pages, null/oversized entries, foreign season, duplicate player, descending ranks, cursor handling, and ties.
- Updated `Docs/PLAYER_PROFILE_API.md` in commit `4f059adfd4ee91f4cf4b16cc4787a1c4e845153e` to clarify page size (maximum 50), empty page allowance, season consistency, per-page player uniqueness, non-decreasing ranks with ties, and opaque cursor handling.
- Added `Docs/LEADERBOARD_PAGE_VALIDATION_SECTION_110.md`.
- The page validator is defensive client-side consistency checking only. It cannot authenticate rows, verify cursor integrity/expiry/query binding, enforce cross-page uniqueness, or guarantee global stable ordering. Those remain backend responsibilities.
- Status: **SOURCE CODE, TEST SOURCES, API DRAFT, AND DOCUMENTATION ADA DI BRANCH**; Unity compilation/test execution, strict parser, HTTP transport, backend pagination, OpenAPI validation, staging, Android build, and device verification remain **BELUM DILAKUKAN**. No live leaderboard is claimed.
- Economy invariants unchanged: TopUp and TournamentReward diamonds remain transferable with provenance retained; ordinary matches do not grant diamonds.

## 21. Leaderboard pagination consistency and cursor security (Section 111, 2026-12-27)

- Added Docs/LEADERBOARD_PAGINATION_SECURITY_SECTION_111.md.
- Updated Docs/PLAYER_PROFILE_API.md to require cursor binding to authenticated access context, season, effective limit, sort/tie-break policy, and filters; server-side integrity/expiry checks; and re-authentication on every protected page request.
- Backend must explicitly choose and document snapshot-consistent or best-effort pagination. Snapshot guarantees must not be implied unless implemented. Cross-page uniqueness is a backend guarantee only when promised by the selected consistency model.
- Added release requirements for cursor expiry, query mismatch, modified cursors, season closure, traversal/rate limits, concurrent leaderboard changes, stable tie-break ordering, and cross-page duplicate behavior.
- No cursor encoding, cryptographic format, lifetime, endpoint, error code, client traversal coordinator, transport, database, or backend was invented or implemented.
- Status: API DRAFT AND AUDIT DOCUMENTATION ADA DI BRANCH; Unity compilation/tests, backend integration tests, OpenAPI linting, staging, Android build, and device verification remain BELUM DILAKUKAN. No secure cursor or live leaderboard is claimed.
- Economy invariants unchanged: TopUp and TournamentReward diamonds remain transferable with provenance retained; ordinary matches do not grant diamonds.

## 22. Profile and leaderboard integration boundary (Section 112, 2026-12-27)

- Added `Docs/PROFILE_LEADERBOARD_INTEGRATION_BOUNDARY_SECTION_112.md` after inspecting profile, career, season, leaderboard entry/page models and their existing EditMode test sources.
- `PlayerProfileSummary` checks profile/career public player reference and overlapping career counters; leaderboard rows are season-scoped. Lifetime career counters must not be treated as season leaderboard counters.
- Matching public-safe `playerId` values are display references only. They do not establish account ownership, matching snapshot time, freshness, or atomic consistency. Internal `game_account_id` and provider subject must never be used as public join keys.
- Updated `Docs/PLAYER_PROFILE_API.md` to keep profile/career and season leaderboard read models semantically separate. The `/v1/me/profile-summary` scope remains session-derived; leaderboard rows remain public-safe season data.
- No aggregate DTO, shared snapshot/version field, endpoint, freshness guarantee, serializer, HTTP transport, or backend was invented. If atomic cross-model consistency is needed later, its backend contract and tests must be approved before client wiring.
- Status: **AUDIT AND API DRAFT DOCUMENTATION ADA DI BRANCH**; Unity compilation/tests, parser validation, OpenAPI linting, backend integration, staging, Android build, and device verification remain **BELUM DILAKUKAN**. No live integration is claimed.
- Economy invariants unchanged: TopUp and TournamentReward diamonds remain transferable with source provenance retained; ordinary matches do not grant diamonds.

## 23. Public profile access and display-name security (Section 113, 2026-12-27)

- Added `Docs/PLAYER_PROFILE_ACCESS_AND_DISPLAY_NAME_SECURITY_SECTION_113.md`.
- Expanded `Assets/Tests/EditMode/Player/PlayerProfileTests.cs` with source test cases for embedded spaces/control whitespace, non-ASCII names under the current ASCII-only client validator, and 3/16-character boundary examples. These tests have not been executed in Unity.
- Updated `Docs/PLAYER_PROFILE_API.md`: self-profile read remains session-bound; leaderboard public references do not authorize arbitrary private-profile lookup. Any future public profile requires public-safe references, field allowlisting, and explicit privacy/visibility policy.
- Any future rename must be authorized by the Nusantara game session and server-enforced for canonicalization, uniqueness, moderation, abuse limits, and conflict behavior. Client validation is UX-only and does not reserve a name or authorize mutation.
- Final Unicode/normalization and case-folding policy, reserved names, rename limits/cooldowns, public visibility defaults, allowlisted fields, and conflict semantics remain unapproved. No rename/public-profile endpoint, cooldown value, or server algorithm was invented.
- Status: **TEST SOURCE AND API/AUDIT DOCUMENTATION ADA DI BRANCH**; Unity compilation/test execution, moderation integration, backend/API deployment, Android build, and device verification remain **BELUM DILAKUKAN**. No profile mutation or public-profile runtime is claimed.
- Economy invariants unchanged: TopUp and TournamentReward diamonds remain transferable with source provenance retained; ordinary matches do not grant diamonds.

## 24. Account identity isolation, session lifecycle & account-takeover boundary (Section 114, 2026-12-27)

- Added `Docs/ACCOUNT_IDENTITY_SESSION_ISOLATION_TAKEOVER_AUDIT_SECTION_114.md` after reviewing the Gate 3.1 provider-verification, Gate 3.2 identity/session persistence, Gate 3.3 account API/recovery workflows, and profile API contracts.
- Reaffirmed the three-layer separation: provider credential/proof, server-owned internal `game_account_id` mapping, and Nusantara-issued game-session credential. Provider proof is exchange-only; protected APIs must not accept it as a fallback game session.
- Documented account-switch isolation: cancel/supersede old account-scoped reads, reject stale responses from repainting the new account screen, and clear previous-account private presentation/cache state after confirmed switch/logout.
- Server remains authoritative for session issue/refresh/revocation, lifecycle restrictions, owner derivation, identity mapping uniqueness, replay/reuse handling, and authorization. Local credential deletion alone is not proof of server revocation.
- Linking/recovery conflicts must not auto-merge accounts or move wallet, inventory, progression, match history, or tournament history. Public IDs/usernames/display names are not credentials or ownership proof.
- Updated `Docs/PLAYER_PROFILE_API.md` with Section 114 security requirements. No endpoint, provider, token format/lifetime, MFA, recovery channel, device limit, refresh grace period, or rate-limit value was invented.
- Status: **SECURITY AUDIT AND API/BIBLE DOCUMENTATION ADA DI BRANCH**. No auth runtime, secure-storage adapter, account-switch controller, provider verifier, backend, database migration, or UI was implemented. Unity compilation/tests, provider sandbox, backend security tests, deployment, Android build, and device verification remain **BELUM DILAKUKAN**.
- Economy invariants unchanged: all TopUp and TournamentReward diamonds remain transferable with provenance retained for audit; ordinary matches do not grant diamonds.

## 25. Wallet ownership, transfer integrity & diamond provenance security (Section 115, 2026-12-27)

- Added `Docs/WALLET_OWNERSHIP_TRANSFER_INTEGRITY_PROVENANCE_AUDIT_SECTION_115.md`.
- Updated `Docs/DIAMOND_WALLET_BACKEND_API.md` with session-derived sender ownership, recipient privacy, atomic paired debit/credit, sender-scoped idempotency, concurrency safety, append-only ledger, reconciliation, timeout-unknown behavior, and unresolved refund/chargeback handling.
- Updated `Docs/WALLET_BACKEND_SECURITY_TEST_PLAN.md` with Section 115 staging acceptance tests. All remain **NOT RUN**.
- Updated `Docs/DIAMOND_WALLET_OPENAPI.yaml` to avoid assuming JWT as the game-session credential format. Protected wallet calls require a Nusantara-issued game-session credential; provider proof remains exchange-only.
- Confirmed immutable economy rules: **TopUp and TournamentReward diamonds are both transferable**; provenance remains attached to the same bucket across transfer; ordinary matches award no diamonds.
- No endpoint, database engine/isolation level, schema migration, backend, payment provider, transfer limit/cooldown, fee, or refund/chargeback policy was invented. No C# runtime code changed.
- Status: **AUDIT AND CONTRACT DOCUMENTATION ADA DI BRANCH**. Unity compilation/tests, HTTP transport, backend/database implementation, staging/concurrency/failure-injection tests, deployment, Android build, and live transfer remain **BELUM DILAKUKAN**.

## 26. Google Play TopUp verification, entitlement and refund security (Section 116, 2026-12-27)

- Added `Docs/GOOGLE_PLAY_TOPUP_VERIFICATION_SECURITY_SECTION_116.md` and `Docs/GOOGLE_PLAY_TOPUP_SECURITY_TEST_PLAN_SECTION_116.md`.
- Updated `Docs/DIAMOND_WALLET_BACKEND_API.md` with the Section 116 purchase verification boundary.
- TopUp diamonds may be granted only after backend verification of the Google Play purchase token with the Google Play Developer API, `PURCHASED` state, package/product/account attribution, uniqueness, eligibility, and server-owned product-to-diamond mapping. Client callback, screenshot, Order ID alone, local flag, and client-supplied amount are not proof.
- Pending purchases grant zero diamonds. Purchase record plus TopUp ledger credit must be atomic and idempotent. Consume/acknowledgment and RTDN reconciliation follow Google's current lifecycle guidance.
- Refund/revocation after transferable TopUp diamonds have moved remains an unresolved product/legal policy decision. No silent clawback from innocent recipients, no unrelated TournamentReward seizure, and no ledger history rewrite.
- Economy invariants unchanged: **TopUp and TournamentReward diamonds remain transferable**, with provenance preserved; ordinary matches grant no diamonds.
- Google Play policy requires Play Billing for in-app digital goods/virtual currency in Play-distributed apps unless a documented exception applies; virtual currency must be used within the app/game title for which it was purchased. Transferability must receive policy/legal review before release; no compliance approval is claimed.
- No product IDs, package name, diamond quantities, prices, bonus, backend endpoint, service account, RTDN topic, refund/clawback policy, or legal interpretation was invented. No C# runtime code changed.
- Status: **SECURITY CONTRACT AND TEST SPECIFICATION ADA DI BRANCH**. Billing Library integration, Google Developer API verification, RTDN subscriber, Play Console configuration, staging tests, Unity compilation, Android build, and production deployment remain **BELUM DILAKUKAN**.

## 27. Tournament award finalization, recipient integrity & settlement reconciliation (Section 117, 2026-12-27)

- Added `Docs/TOURNAMENT_AWARD_FINALIZATION_RECIPIENT_RECONCILIATION_AUDIT_SECTION_117.md` and `Docs/TOURNAMENT_AWARD_SETTLEMENT_ACCEPTANCE_MATRIX_SECTION_117.md`.
- Updated `Docs/TOURNAMENT_REWARD_VERIFICATION_DISTRIBUTION_GATE_1_5.md` with immutable finalization/award manifest, recipient mapping, team split publication, wallet receipt, timeout retry, reconciliation, dispute and notification boundaries.
- Award manifest references the published prize policy, locked roster, trusted Match Authority finalization IDs, placement/MVP evidence and completed dispute/appeal dispositions. Corrections create linked revisions; original evidence is never overwritten.
- Recipients resolve only from the locked roster and trusted Identity mapping. Client/captain/admin/public Player ID/display name/notification/screenshot/account relink cannot redirect an award. Team award split must be published before registration; undefined split blocks settlement.
- Wallet alone atomically credits canonical `tournament_reward`; Tournament marks SETTLED only after verifying durable Wallet receipt. Timeout is unknown/pending and retries reuse exact award ID/payload.
- Reconciliation detects missing, extra, duplicate, mismatched and orphan award/ledger/receipt records without silently editing balances or ledger history. Disputes hold affected unsettled awards; corrections use linked approved compensating entries.
- Notifications follow confirmed settlement and never create/prove a reward. Already transferred/spent prize recovery remains subject to a separately approved policy; no silent innocent-recipient clawback.
- Economy invariants unchanged: **TopUp and TournamentReward remain transferable** with provenance preserved; ordinary matches award no diamonds.
- No amount, team split, dispute duration, endpoint, schema, database, cryptographic format, service provider, legal interpretation or recovery policy was invented. No runtime code changed.
- Status: **AUDIT AND ACCEPTANCE DOCUMENTATION ADA DI BRANCH**. Tournament/wallet backend, database, admin console, automated settlement, staging tests, Unity compilation, Android build and live award delivery remain **BELUM DILAKUKAN**.


## 28. Inventory ownership, item entitlement & theft-resistance security (Section 118, 2026-12-27)

- Added `Docs/INVENTORY_OWNERSHIP_ITEM_ENTITLEMENT_SECURITY_AUDIT_SECTION_118.md` and `Docs/INVENTORY_ITEM_ENTITLEMENT_ACCEPTANCE_MATRIX_SECTION_118.md`.
- Updated `Docs/INVENTORY_AND_STORE_SHOP.md` with canonical owner, session-derived authorization, permanent/trial/cosmetic ID separation, atomic purchase/grant, match-locked loadout, admin controls and transfer boundaries.
- Reviewed existing `NusantaraStoreContracts.cs`, `NusantaraAttributeEquipmentLoadout.cs` and `NusantaraCosmeticLoadout.cs`: client-side DTO and loadout validation exists as source, but it is not server authentication or authoritative ownership enforcement. No Unity compilation/test execution is claimed.
- Stable Nusantara Account ID owns inventory. Protected reads/mutations derive owner from verified Nusantara game-session credential and trusted identity mapping; client owner/account ID is never authority.
- Permanent store item IDs, cosmetic asset IDs and weapon entitlements remain distinct. Trial weapon grants remain timed and never become permanent by equip/reconnect/cache/device-clock manipulation; expiry uses trusted server time.
- Backend purchase debit and permanent ownership grant must be atomic/idempotent. Store spending priority between TopUp and TournamentReward remains undecided.
- Match Authority locks trusted equipment/loadout snapshot for each match; reconnect/respawn cannot alter it. Cosmetics remain visual-only; AttributeEquipment follows existing 5% per attribute per item cap and approved compatibility rules.
- Store items, skins, weapons and equipment are **not transferable** under current product rule. No gifting/trading/marketplace is introduced. This does not restrict diamond transfers: **TopUp and TournamentReward diamonds remain transferable**, with provenance preserved; ordinary matches award no diamonds.
- Support/admin cannot directly edit ownership or wallet balance. Private inventory is owner-only; corrections require approved auditable compensating events.
- No endpoint, database schema, item transfer feature, MFA/device policy, fraud threshold or new gameplay effect was invented. No C# runtime source changed.
- Status: **AUDIT AND ACCEPTANCE DOCUMENTATION ADA DI BRANCH**. Backend/database implementation, service authentication, atomic transaction tests, Unity compilation, EditMode/PlayMode tests, Android build and live account/inventory tests remain **BELUM DILAKUKAN**.


## 29. Match loadout, weapon synchronization & combat stat integrity (Section 119, 2026-12-27)

- Added `Docs/MATCH_LOADOUT_WEAPON_SYNC_COMBAT_INTEGRITY_AUDIT_SECTION_119.md` and `Docs/MATCH_LOADOUT_COMBAT_INTEGRITY_ACCEPTANCE_MATRIX_SECTION_119.md`.
- Inspected `PlayerWeapon.cs`, `TargetHealth.cs`, `TeamDeathmatchManager.cs`, `EnemyChase.cs`, attribute equipment and cosmetic loadout validators, and the attribute/weapon specification contract.
- Confirmed the current combat path is local prototype behavior: client-side camera raycast and serialized damage/fire cadence, local health mutation/destruction, and local in-memory K/D/A/score/timer. These scripts are not an authoritative online server, trusted hit evaluation, or replicated combat state.
- Required Match Authority to derive participant identity from trusted session/Identity mapping, validate owned/current entitlements and catalog revision, and freeze an immutable match-bound loadout/equipment/weapon snapshot. Reconnect, respawn, scene reload and account switching cannot mutate or cumulatively reapply it.
- Weapon baseline specifications, ammo/reload/cadence, hit/damage evaluation, health, elimination, assists, K/D/A, score, timer and final result must be server-authoritative. Client hit claims, damage, weapon values, ammo, timestamps, stats and winner are never proof.
- Character stats require one approved deterministic authoritative calculator. Preserve the maximum 5% per supported attribute on each individual item; compatible items may stack under approved formulas. Cosmetics remain exactly zero gameplay effect. Unapproved stat direction/formula/rounding/bounds and discrete magazine rules remain release gates.
- Persistent history, leaderboard, rank, XP and tournament evidence consume trusted finalized match records only. Ordinary matches award no diamonds.
- No network protocol/provider, authoritative server implementation, endpoints, schemas, cryptographic/token format, lag-compensation policy, anti-cheat threshold or weapon balance values were invented. No runtime code changed.
- Status: **AUDIT AND ACCEPTANCE MATRIX ADA DI BRANCH**. The existing combat scripts remain local prototype code; no authoritative backend, weapon replication, stat calculator, multiplayer staging tests, Unity compilation, Android build or live 5v5 verification is claimed.


## 30. Match Authority security & combat event integrity (Section 120, 2026-12-27)

- Added `Docs/MATCH_AUTHORITY_COMBAT_EVENT_INTEGRITY_AUDIT_SECTION_120.md` and `Docs/MATCH_AUTHORITY_COMBAT_EVENT_ACCEPTANCE_MATRIX_SECTION_120.md`.
- Re-inspected `TeamDeathmatchManager.cs`, `PlayerWeapon.cs` and `TargetHealth.cs`. Current K/D/A, score, assist, timer and elimination-per-life behavior remains local in-memory prototype logic; client raycast and local health mutation are not authenticated server combat.
- Match Authority must bind every protected combat command to a valid Nusantara game-session credential, trusted canonical Identity mapping, exact active match and roster participant. Provider proof is exchange-only; public Player ID, display name and client-supplied account IDs are not authority.
- State-changing events require server-recognized identity scoped to participant/match, replay deduplication, altered-payload conflict rejection and an approved sequence/order policy. Exact ID/envelope format and ordering protocol remain unresolved.
- Damage, health, ammo, elimination, K/D/A, assists and team score must transition consistently. Concurrent lethal events may produce only one elimination per victim life; old-life events cannot affect a respawned life.
- Event processing must survive retry-after-timeout and process restart without duplicate effects. Do not acknowledge durable acceptance before commit; unknown outcomes remain pending/reconcilable.
- Match finalization is immutable and idempotent. Late events cannot modify it. Match history, leaderboard, rank/XP and tournament consumers accept only trusted finalized results and must deduplicate retries.
- Ordinary matches award no diamonds. No client combat event or match result can create wallet credit.
- No network protocol, event ID format, sequence policy, backend/provider, database/transaction design, endpoint, anti-cheat threshold or penalty policy was invented. No runtime code changed.
- Status: **AUDIT AND ACCEPTANCE MATRIX ADA DI BRANCH**. No Match Authority service, durable event store, replay cache, server transaction, Unity compilation/tests, multiplayer staging, Android build or live 5v5 verification is claimed.


## 31. Match result finalization, match history & competitive integrity (Section 121, 2026-12-27)

- Added `Docs/MATCH_RESULT_FINALIZATION_HISTORY_COMPETITIVE_INTEGRITY_AUDIT_SECTION_121.md` and `Docs/MATCH_RESULT_FINALIZATION_COMPETITIVE_INTEGRITY_ACCEPTANCE_MATRIX_SECTION_121.md`.
- Inspected `TeamDeathmatchManager.cs` and Sections 120 audit/matrix. The existing Unity manager keeps score, K/D/A, assists, timer and finish state in local process memory; `FinishMatch()` invokes a local Unity event. This is prototype behavior, not authenticated or durable online match finalization.
- Match Authority alone may finalize from trusted session/Identity mapping, locked roster/team snapshot, approved ruleset and accepted server combat event history. Client-supplied winner, score, duration, statistics, roster and Unity callbacks are never authoritative.
- Final result must be durable, immutable, provenance-linked and idempotent. Retries resolve to the same result; unknown commit outcomes remain pending/reconcilable. Late events cannot mutate finalized state.
- Match history ownership derives from locked roster and canonical Identity mapping. History ingestion is idempotent per finalized match/participant and private history is scoped to the authenticated account.
- Leaderboard, rank, XP, season progression and tournament evidence consume only trusted finalized records and deduplicate retries. Missing/conflicting provenance is quarantined/reconciled, not partially applied. Tournament awards continue to obey Section 117; match results do not directly credit Wallet.
- Ordinary matches award no diamonds. No match-history, leaderboard, rank or XP event may create wallet credit.
- Tie/draw, cancellation/disconnect/abandonment, completion conditions, score/time/tie-break rules, rank/XP formulas, season policy, history retention/privacy/correction windows, schema/endpoints and infrastructure remain unresolved; no values or policies were invented.
- Status: **AUDIT AND ACCEPTANCE MATRIX ADA DI BRANCH**. No Match Authority backend, persistent result/history store, leaderboard/rank/XP consumer, database/queue, Unity compilation/tests, staging recovery/concurrency tests, Android build or live 5v5 verification is claimed.


## 32. Match history API, privacy & pagination security (Section 122, 2026-12-27)

- Added `Docs/MATCH_HISTORY_API_PRIVACY_PAGINATION_SECURITY_AUDIT_SECTION_122.md` and `Docs/MATCH_HISTORY_API_PRIVACY_PAGINATION_ACCEPTANCE_MATRIX_SECTION_122.md`.
- Reviewed `Docs/PLAYER_PROFILE_API.md`: it currently defines authenticated self-profile summary and season leaderboard pagination, but **does not define a match-history endpoint** or authorize public/party/team access to private history.
- Updated `Docs/PLAYER_PROFILE_API.md` with Section 122 requirements without inventing a route, DTO, query parameter, visibility default or deployed feature.
- Any future private history read must authenticate with a Nusantara-issued game-session credential and derive owner from trusted session/Identity mapping. Provider proof is exchange-only; client-supplied account IDs, Player IDs and display names do not prove ownership.
- History records must derive from Section 121 immutable finalized results. Client result/score/winner/duration/stat claims cannot create or alter history. History ingestion must be idempotent and reconciled to trusted finalization evidence.
- Public/party/team visibility requires separate approval and explicit allowlisted data. Private fields, internal account IDs, provider subjects, credentials, email, device/IP data, wallet and support notes remain excluded from public DTOs/logs.
- Any future history cursor must be opaque, integrity-protected and bound to authenticated owner/context, query, page limit, filters, ordering and snapshot/version where applicable. Every page reauthenticates; server enforces bounded pages and documented consistency, expiry and safe error behavior.
- Account switch/logout/revocation isolates prior-account cache and rejects stale responses/old cursors. History reads do not mutate wallet; ordinary matches award no diamonds.
- Visibility policy, endpoint/schema, cursor format/lifetime, ordering/tie-break, consistency model, retention/deletion, numeric limits and backend remain unresolved.
- Status: **AUDIT AND API CONTRACT REQUIREMENTS ADA DI BRANCH**. No match-history endpoint, public-history feature, backend, cursor implementation, Unity compilation/tests, staging security tests, Android build or live history service is claimed.


## 33. WP-B follow-up — local combat K/D/A, assist, timer and draw audit

Tanggal: 2026-12-27. Pemeriksaan lanjutan WP-B dilakukan pada jalur K/D/A, assist, bot/respawn, timer dan hasil seri. Audit sumber disimpan di `Docs/LOCAL_COMBAT_KDA_ASSIST_TIMER_DRAW_AUDIT_WP_B_FOLLOWUP_2026-12-27.md`.

- `TeamDeathmatchManager` menggunakan satu jalur eliminasi untuk statistik lokal dan skor tim, dengan deduplikasi satu eliminasi per kehidupan. Assist berasal dari kontribusi damage terbaru rekan satu tim selain killer yang masih berada dalam assist window.
- `PlayerHealth` dan `TargetHealth` mendaftarkan damage dan eliminasi pada manager lokal. Friendly fire ditolak bila kedua identitas tim tersedia. Eliminasi tanpa attacker tetap mencatat death, tetapi tidak memberi kill atau skor.
- Respawn mengaktifkan kembali deduplikasi setelah pemain hidup kembali dan tidak melakukan respawn setelah match selesai. `EnemyChase` hanya memilih target hidup bertag Player yang memiliki identitas tim lawan.
- Timer habis dan score limit menggunakan jalur finalisasi lokal yang sama. Skor seri dilaporkan ke HUD dengan sentinel enum negatif dan ditampilkan sebagai pertandingan seri; sentinel ini bukan kontrak hasil online.
- `Assets/Tests/EditMode/Player/TeamDeathmatchManagerTests.cs` diperluas dari 6 menjadi 10 test source: assist satu kali, null attacker, eliminasi setelah match selesai, serta timer habis dengan skor seri. Test belum dijalankan.
- Status tetap **source audit/test source siap untuk validasi; Unity validation pending**. Unity import/compile, Test Runner discovery/execution, Play Mode, Android build/device test, backend, dan online 5v5 belum diverifikasi.
- Tidak ada klaim perubahan ini membuat statistik lokal menjadi authoritative. Hasil online, K/D/A, assist, timer dan finalisasi tetap harus berasal dari Match Authority tepercaya.


## 34. Part 123 — Combat Lifecycle Integration Audit

Tanggal: 2026-12-27. Part 123 melanjutkan WP-B dengan audit integrasi `PlayerHealth`, `TargetHealth`, `EnemyChase`, `PrototypeEnemySpawner`, dan `TeamDeathmatchManager`. Dokumen rinci: `Docs/PART_123_COMBAT_LIFECYCLE_INTEGRATION_AUDIT.md`.

- `PlayerHealth` mengalirkan damage lawan dan eliminasi ke manager yang sama; friendly fire dikenal ditolak, death dijaga satu kali per life, dan respawn mengaktifkan kembali guard setelah health/posisi dipulihkan.
- Respawn lokal menghentikan coroutine tanpa menghidupkan pemain kembali setelah match selesai. Pemilihan spawn memeriksa tim, clearance geometri, dan jarak lawan, dengan fallback ke spawn point/posisi awal.
- `TargetHealth` mengirim damage dan eliminasi target beridentitas tim ke jalur K/D/A/assist/score yang sama; target netral tetap tidak memberi skor. Bot primitive dihancurkan pada root lalu diganti oleh spawner lokal.
- `EnemyChase` memilih target Player hidup dari tim lawan, memperbarui target berkala, memerlukan line-of-sight untuk serangan, dan berhenti ketika match tidak berjalan/selesai.
- Spawner menghitung objek `EnemyChase` beridentitas Rajawali sebagai bot latihan. Ini hanya aman pada scene greybox terisolasi; sebelum pemain manusia Rajawali hadir bersama bot, diperlukan marker/registry kepemilikan bot yang eksplisit.
- Ditambahkan `Assets/Tests/EditMode/Player/CombatLifecycleIntegrationTests.cs` dengan 3 authored integration cases untuk jalur PlayerHealth, friendly fire, dan TargetHealth. Bersama 10 test manager pada file terpisah, seluruhnya masih test source, belum dijalankan.
- Status: **Part 123 source audit dan test authoring selesai; Unity validation pending**. Unity compile, Test Runner, Play Mode, Android build/device, backend, dan online 5v5 belum diverifikasi.
- Part ini tidak mengubah statistik lokal menjadi authoritative dan tidak mengulang kontrak Match History Parts 121–122.


## 35. Part 124 — Practice Bot Ownership Isolation

Tanggal: 2026-12-27. Part 124 menutup temuan Part 123 tentang spawner yang berpotensi salah menghitung combatant Rajawali manusia sebagai bot latihan. Audit rinci: `Docs/PART_124_PRACTICE_BOT_OWNERSHIP_ISOLATION_AUDIT.md`.

- Ditambahkan `Assets/Scripts/Match/PrototypeBotMarker.cs` sebagai marker lokal khusus bot latihan greybox. Marker ini bukan network identity, bukan bukti AI pada online match, dan tidak boleh dipakai sebagai otoritas roster.
- `PrototypeEnemySpawner` kini menambahkan marker pada setiap bot Rajawali yang dibuatnya.
- `CountAlivePracticeBots` hanya menghitung objek yang memiliki `EnemyChase`, `PrototypeBotMarker`, dan `TeamIdentity` Rajawali. Combatant tanpa marker, marker tanpa AI, serta marker bertim Garuda tidak dihitung.
- Ditambahkan `Assets/Tests/EditMode/Player/PrototypeEnemySpawnerOwnershipTests.cs` dengan empat authored test cases untuk memastikan batas kepemilikan tersebut.
- Tidak mengubah aturan faksi/tim, damage, K/D/A, assist, skor, respawn, atau finalisasi match.
- Online 5v5 tetap wajib memakai roster/AI ownership dari catatan participant server tepercaya; komponen Unity di client bukan bukti identitas.
- Status: **Part 124 source change dan test authoring selesai; Unity validation pending**. Unity compile, Test Runner, Play Mode, scene generation, Android build/device, backend dan online 5v5 belum diverifikasi.


## 36. Part 125 — Practice Bot Spawn & Replacement Lifecycle

Tanggal: 2026-12-27. Part 125 melanjutkan Part 124 dengan mengunci lifecycle spawner bot latihan lokal. Audit rinci: `Docs/PART_125_PRACTICE_BOT_SPAWN_REPLACEMENT_LIFECYCLE_AUDIT.md`.

- `PrototypeEnemySpawner.Start` kini hanya mengambil referensi `TeamDeathmatchManager`; gelombang awal tidak lagi dibuat sebelum status match diketahui.
- `Update` menunggu sampai manager berada pada status running dan menolak spawn/replacement ketika match belum berjalan atau sudah selesai.
- Gelombang awal hanya dibuat satu kali melalui guard `hasSpawnedInitialWave`.
- Replacement berikutnya mengikuti interval pemeriksaan dan hanya menghitung bot lokal yang memenuhi marker kepemilikan Part 124, komponen AI, dan tim Rajawali.
- Jika manager tidak tersedia, helper masih mendukung greybox standalone lokal. Ini bukan mode online atau kompetitif.
- Ditambahkan `Assets/Tests/EditMode/Player/PrototypeEnemySpawnerLifecycleTests.cs` dengan empat authored test cases: menunggu match aktif, gelombang awal satu kali, replacement setelah interval, dan berhenti setelah match selesai.
- Tidak mengubah kontrak combat pemain, wallet/diamond, inventory, tournament, match result/history, leaderboard, rank, atau XP.
- Status: **Part 125 source change dan test authoring selesai; Unity validation pending**. Unity compile, Test Runner, Play Mode, scene build, Android build/device, backend, dan online 5v5 belum diverifikasi.


## 37. Part 126 — Room Async Operation Serialization

Tanggal: 2026-12-27. Part 126 menutup risiko operasi asynchronous yang tumpang tindih pada client room service. Audit rinci: `Docs/PART_126_ROOM_ASYNC_OPERATION_SERIALIZATION_AUDIT.md`.

- `NusantaraRoomService` sebelumnya hanya memeriksa `activeSession` sebelum operasi create/join menunggu task SDK. UI busy guard tidak melindungi pemanggil lain yang langsung memanggil service.
- Ditambahkan guard lokal `isRoomOperationInProgress` dan helper `BeginRoomOperation`/`EndRoomOperation`.
- Create, join, dan leave sekarang diserialisasi per instance service; guard dilepas melalui `finally` pada jalur sukses maupun exception.
- Pemeriksaan no-active-room untuk create/join dilakukan sebelum operasi dimulai. Leave ditolak ketika operasi lain sedang berjalan dan tetap no-op jika memang tidak ada sesi aktif.
- Perubahan ini hanya guard proses lokal. Bukan distributed lock, backend Room Authority, host authorization, roster lock, atau izin memulai match.
- Aturan room kapasitas 10, target 5 GARUDA/5 RAJAWALI, password, join code, Unity Authentication bootstrap dan Relay tidak diubah.
- Status: **Part 126 source change selesai; Unity/SDK dan two-device validation pending**. Unity compile, automated tests, live Unity Services, Android build/device dan online 5v5 belum diverifikasi.
- Invarian ekonomi tidak berubah: TopUp dan TournamentReward diamonds tetap dapat ditransfer dengan provenance; match biasa tidak memberikan diamond.


## 38. Part 127 — Deep Assembly, Roster Membership & Respawn Hardening

Tanggal: 2026-12-27. Part 127 menindaklanjuti audit mendalam setelah Part 126. Rincian checklist dan temuan tersisa: `Docs/PART_127_DEEP_ASSEMBLY_ROSTER_RESPAWN_HARDENING_AUDIT.md`.

- Ditambahkan assembly definition eksplisit untuk Combat dan Match. Combat mereferensikan Contracts; Match mereferensikan Combat, Contracts, dan Unity UGUI; Player mereferensikan Combat. Test assembly mereferensikan Player, Match, Combat, Multiplayer.Contracts, Contracts, dan Economy.
- Ditambahkan `CombatInterfaces.cs` untuk memisahkan kontrak health, damageable target, dan match state. PlayerHealth, EnemyChase, PlayerWeapon, TargetHealth, dan TeamDeathmatchManager kini berkomunikasi melalui interface yang menghindari referensi silang Player/Combat/Match yang membentuk siklus.
- Reflection-based tests diperbarui agar mencari tipe di assembly eksplisit, bukan mengasumsikan semua tipe berada di `Assembly-CSharp`.
- Room-start validation kini membandingkan himpunan `NusantaraRoomParticipant.ParticipantId` secara tepat dengan Unity session player IDs yang benar-benar terhubung. Jumlah sama tetapi anggota berbeda, ID duplikat, dan anggota yang hilang ditolak. Ditambahkan empat test source untuk helper perbandingan ini.
- `NusantaraRoomService` kini mengikat event callback pada referensi sesi asal dan mengabaikan callback terlambat yang bukan berasal dari active session. Delegate yang sama digunakan untuk detach; `OnDestroy` juga melepas subscription sesi aktif.
- `PlayerHealth` kini menerapkan pemeriksaan keamanan yang sama pada team spawn marker, configured respawn point, dan initial-position fallback. Bila tidak ada posisi aman, pemain tetap dead dan mencoba lagi setelah delay; match selesai tetap menghentikan respawn.
- Status Part 127: **source hardening dan checklist committed; Unity validation belum dijalankan**. Jumlah authored test source bertambah dari 17 menjadi 21 sebelum empat test roster baru, sehingga total saat ini 25 test source; tidak ada yang boleh disebut lulus sebelum Unity Test Runner dijalankan.
- Belum diverifikasi: Unity 6000.3.0f1 package import/compile, asmdef resolution, Test Runner discovery/pass-fail, Play Mode physics/respawn/bot behavior, Unity Multiplayer Services event ordering, Android build/device, backend, dan online 5v5.
- Batas penting: `ParticipantId` harus berasal dari trusted session membership mapping; Unity player ID bukan Nusantara AccountId. Pemetaan `NusantaraRoomRosterSnapshot.RoomId` ke Unity session ID masih belum didefinisikan dan tidak boleh ditebak. Pemeriksaan roster di client tetap bukan host/server authority.
- Aturan produk tidak berubah: semua diamond TopUp dan TournamentReward tetap transferable dengan provenance; match biasa tidak memberikan diamond; store items/skins/weapons/equipment tetap non-transferable.



## 39. Part 128 — Batched Source Hardening & Final External Validation Register

Tanggal: 2026-12-27. Part 128 menggabungkan perbaikan source yang dapat dilakukan melalui GitHub tanpa mengklaim Unity runtime validation. Perubahan dibuat di branch kerja saja.

### Perbaikan source
- CombatInterfaceLookup.FindFirst kini mengembalikan implementasi hanya jika ditemukan tepat satu kandidat aktif. Jika tidak ada atau ada lebih dari satu match-state manager, lookup mengembalikan null (fail closed) alih-alih memilih manager secara arbitrer. Ini mengurangi risiko combat event diarahkan ke manager pertandingan yang salah ketika beberapa scene/manager aktif.
- PrototypeEnemySpawner kini menghitung bot hanya dari hierarchy yang dimilikinya. Bot yang dibuat dijadikan child spawner; bot milik spawner lain atau objek lain tidak ikut dihitung.
- PrototypeEnemySpawnerLifecycleTests kini menghitung dan menghancurkan hanya bot di bawah spawner yang sedang diuji. Test tidak lagi menghapus semua marker bot di seluruh scene, sehingga mengurangi kontaminasi antar-test dan risiko mengganggu objek scene lain.
- Ditambahkan tiga source test untuk lookup match-state: tidak ada manager, tepat satu manager, dan beberapa manager (fail closed).

### Batas status
- Perubahan di atas hanya source-level. Unity 6000.3.0f1 import/compile, Test Runner discovery, 28 authored test cases, Play Mode, scene/prefab serialization, dan perangkat Android tetap harus diverifikasi di Unity.
- Pemilihan manager yang unik tetap mengasumsikan satu match-state manager aktif per proses/scene gameplay. Jika arsitektur nantinya mendukung beberapa pertandingan lokal dalam satu proses, lookup global harus diganti dengan dependency injection atau scene-scoped reference.
- Parenting bot pada transform spawner berarti spawner harus menjadi anchor yang stabil; bila spawner dipindahkan saat match, bot ikut bergerak. Validasi scene nyata tetap diperlukan.

### Register pekerjaan yang tidak dapat dituntaskan hanya dari GitHub source
1. Unity & tests: package resolution, asmdef import, compile, Console, Test Runner, EditMode dan Play Mode.
2. Scenes & assets: pemeriksaan Inspector, GUID/meta yang dibuat Unity, prefab references, Build Settings, greybox scene, dan 18 map scene katalog.
3. Android: APK/AAB, kontrol sentuh, safe area, performa, panas, memori, dan uji perangkat.
4. Multiplayer: UGS/Relay live sessions, dua perangkat, reconnect, authoritative roster/host, Netcode gameplay replication, server-authoritative combat dan 5v5.
5. Backend & ekonomi: layanan produksi Identity, Match Authority, Wallet, Inventory, History, Leaderboard, Rank/XP, Tournament; transaksi atomik, idempotensi, ledger, rekonsiliasi dan Google Play server verification.
6. Kebijakan & operasi: kredensial/secret, deployment, monitoring, anti-cheat, privacy/account deletion, Play policy, dan tinjauan hukum/pembayaran Indonesia.
7. Keputusan produk yang masih terbuka: refund/reversal diamond ketika diamond sudah ditransfer atau dibelanjakan; prioritas pemakaian diamond TopUp versus TournamentReward; kebijakan pembatalan/settlement terkait timeout. Jangan menebak keputusan ini.

### Aturan produk yang tetap berlaku
- Diamond dari TopUp dan TournamentReward sama-sama dapat ditransfer antarpemain; provenance tetap tercatat.
- Match biasa tidak memberikan diamond.
- Item toko, skin, senjata, dan equipment tidak dapat ditransfer.
- Jangan aktifkan pembayaran uang nyata atau hadiah turnamen bernilai uang sebelum verifikasi teknis, kebijakan platform, dan tinjauan hukum selesai.

**Status Part 128: source hardening committed; runtime and production validation pending.** Detailed consolidated checklist and final blockers: Docs/PART_128_BATCHED_SOURCE_HARDENING_AND_FINAL_BLOCKERS.md. Authored player suite now contains 28 test cases; none executed.


## 40. Branch alignment correction — 2026-12-27

Branch `feature/faksi-skenario-nusantara` was realigned directly on current `main` after detecting historical divergence. The pre-alignment history and full snapshot are preserved at `archive/faksi-skenario-nusantara-pre-sync-20261227`. Active branch head at alignment: `b2f6283f5bfebde1ce6cba636519c6d0f03f9b85`, parent/current main: `e56831b4268f2df90a3fab0734695f44692b0354`. Verified status: 1 commit ahead, 0 behind, merge base equals main. Main itself was not modified. Full tree count at verification: 361 entries, including Part128 report and source hardening files. The active branch now follows main; future project changes should continue from this branch and periodically sync main through reviewed fast-forward updates.
