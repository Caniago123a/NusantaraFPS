# NusantaraFPS — Kontrak Loadout, Equipment, dan Penerapan Atribut

**Status: kontrak desain.** Dokumen ini menetapkan batas aman untuk menyambungkan kontrak katalog store dan bonus atribut ke inventori/loadout. Ini bukan bukti bahwa UI, equip runtime, atau backend telah tersedia.

## 1. Sumber kebenaran

- Katalog item, tipe item, harga, ketersediaan, dan bonus berasal dari katalog yang dikeluarkan backend.
- Inventori adalah snapshot kepemilikan dari backend. Client tidak boleh menambah item ke inventori.
- Loadout aktif harus disimpan dan divalidasi backend. Client hanya mengirim permintaan perubahan loadout dan menampilkan hasil yang dikonfirmasi.
- Bonus yang diterapkan harus dihitung dari item yang benar-benar dimiliki, sedang dipasang, tersedia, dan valid pada revision katalog yang berlaku.
- Client tidak boleh mengirim nilai bonus final, harga, kepemilikan, atau total atribut sebagai sumber otoritatif.

## 2. Jenis item dan slot

Kategori katalog yang sudah ditetapkan:
- WeaponSkin
- CharacterOutfit
- Headgear
- Backpack
- Gloves
- Footwear
- Emote
- PlayerBanner

Aturan tipe:
- Cosmetic selalu visual-only dan daftar bonusnya harus kosong.
- AttributeEquipment hanya boleh berasal dari kategori Outfit, Headgear, Backpack, Gloves, atau Footwear.
- Weapon skin, emote, dan banner tetap kosmetik berdasarkan kontrak saat ini.
- Kategori visual tidak otomatis menentukan atribut. Footwear tidak otomatis memberi MovementSpeed.

Sebelum produksi, backend harus memiliki pemetaan kategori ke slot loadout yang eksplisit. Kebijakan jumlah item per slot, kombinasi outfit, dan apakah beberapa slot dapat memengaruhi stat yang sama harus ditetapkan dalam konfigurasi produk. Jangan mengasumsikan aturan slot yang belum disetujui. Model client saat ini hanya menolak ID item ganda dan kategori item yang tidak diizinkan; model ini sengaja tidak menetapkan jumlah slot atau konflik antar-item berdasarkan kategori. Pemeriksaan konflik slot tetap menjadi tanggung jawab konfigurasi server yang disetujui.

## 3. Aturan bonus yang sudah dikunci

1. Maksimum bonus adalah 5% untuk setiap atribut pada setiap item individual.
2. Item yang sama tidak boleh menyatakan atribut yang sama lebih dari satu kali.
3. Item kosmetik tidak boleh memiliki bonus gameplay.
4. Item berbeda yang benar-benar terpasang boleh menumpuk pada atribut kompatibel yang sama; tidak ada batas gabungan 5% untuk seluruh loadout.
5. Bonus untuk atribut berbeda dihitung terpisah.
6. Bonus hanya boleh menggunakan atribut yang didukung kontrak: MaxHealth, MovementSpeed, SprintDuration, ReloadSpeed, AimStability, RecoilControl, dan SwapSpeed.
7. Bonus negatif, NaN, Infinity, ID sumber yang tidak cocok, atribut tidak dikenal, dan nilai di atas 5% harus ditolak.

## 4. Validasi perubahan loadout

Untuk setiap permintaan equip/unequip, layanan tepercaya harus:
1. Mengautentikasi akun dari sesi server, bukan dari account ID yang dikirim client.
2. Memuat inventori dan loadout terbaru dari database.
3. Memastikan item ada di katalog aktif, tersedia, dimiliki, dan belum dicabut/expired.
4. Memastikan tipe item dan kategori cocok dengan slot tujuan.
5. Memastikan bonus item sama persis dengan data katalog server; abaikan atau tolak bonus yang dikirim client.
6. Memeriksa aturan konflik slot dan batas jumlah item berdasarkan konfigurasi loadout yang telah disetujui.
7. Menyimpan perubahan secara atomik dengan revision/concurrency check.
8. Mengembalikan snapshot loadout dan revision baru hanya setelah transaksi berhasil.

Permintaan berulang dengan request ID/idempotency key yang sama harus mengembalikan hasil transaksi sebelumnya dan tidak menggandakan perubahan.

## 5. Perhitungan atribut

- Gunakan baseline atribut dari konfigurasi server yang terversi.
- Ambil hanya bonus dari item valid yang sedang terpasang pada snapshot loadout tepercaya.
- Gabungkan bonus per atribut sesuai aturan stacking yang disetujui.
- Terapkan hasil melalui satu jalur perhitungan terpusat agar HUD, movement, health, reload, aim, recoil, dan weapon swap tidak memakai angka berbeda.
- Jangan menerapkan bonus dua kali pada respawn, reconnect, pergantian senjata, pergantian scene, atau refresh snapshot.
- Perubahan katalog tidak boleh diam-diam mengubah snapshot transaksi lama; gunakan catalog revision dan aturan migrasi eksplisit.

**Belum diputuskan:** apakah bonus dijumlahkan secara additive atau multiplicative; urutan rounding; batas total keamanan per atribut; baseline dan formula spesifik tiap atribut; serta aturan konflik slot. Jangan menulis angka atau formula final sebelum keputusan produk dan balance sheet disetujui. Ketentuan ini tidak mengubah izin stacking antar-item.

## 6. Tampilan inventori dan loadout

Inventori minimal menampilkan:
- Senjata permanen terpisah dari trial 72 jam.
- Item karakter/equipment, kosmetik, emote, dan banner.
- Status dimiliki/tidak dimiliki, sedang dipasang/tidak, kategori, tipe, dan efek katalog yang tepat.
- Untuk trial, waktu kedaluwarsa dari waktu server, bukan jam perangkat.
- Status error/unavailable jika snapshot server tidak dapat dimuat.

Loadout minimal menampilkan:
- Slot yang telah ditetapkan konfigurasi server.
- Item terpasang dan efek per item.
- Total atribut yang dikirim server beserta revision.
- Perbandingan sebelum/sesudah hanya sebagai preview; hasil final mengikuti respons server.

Jangan menampilkan bonus seolah aktif sebelum server mengonfirmasi loadout. Jangan membuat item atau efek contoh tampak sebagai kepemilikan nyata.

## 7. Pengujian penerimaan wajib

- Item tidak dimiliki tidak dapat dipasang.
- Item tidak tersedia/dicabut tidak dapat dipasang.
- Cosmetic dengan bonus ditolak.
- AttributeEquipment di kategori yang tidak diizinkan ditolak.
- Bonus di atas 5%, negatif, NaN, Infinity, stat tak dikenal, atau sumber item salah ditolak.
- Duplikasi stat pada item yang sama ditolak.
- Dua item berbeda dengan bonus kompatibel dapat ditumpuk tanpa cap gabungan 5%.
- Item yang sama tidak dihitung dua kali akibat retry atau snapshot duplikat.
- Client tidak dapat mengubah bonus, harga, ownership, atau account ID.
- Permintaan equip berulang idempoten.
- Snapshot lama tidak menimpa loadout revision yang lebih baru.
- Respawn, reconnect, dan scene reload tidak menggandakan bonus.
- Trial kedaluwarsa tidak dapat digunakan setelah waktu server melewati expiry.
- Formula rounding dan baseline sesuai konfigurasi versi yang telah disetujui.

## 8. Urutan implementasi

1. Finalisasi aturan slot, formula stacking, rounding, dan balance sheet.
2. Implementasikan penyimpanan inventori/loadout backend dan endpoint snapshot.
3. Implementasikan equip/unequip atomik, idempoten, dan validasi ownership.
4. Implementasikan satu service perhitungan atribut terpusat di gameplay dengan sumber konfigurasi tepercaya.
5. Hubungkan UI inventori/loadout dan preview store ke snapshot server.
6. Uji unit kontrak dan backend, lalu integrasi Unity, Play Mode, dan Android.
7. Aktifkan pembelian/bonus kompetitif hanya setelah validasi keamanan dan fairness.

## 9. Status yang benar saat ini

Sudah ada kontrak C# untuk bonus atribut dan katalog/purchase store serta dokumentasi kategori dan batas 5% per item. Belum dibuktikan tersedia: inventory/loadout backend, endpoint equip, ownership enforcement runtime, service penerapan atribut ke controller/senjata, UI inventori/loadout/store, catalog live, transaksi pembelian, compile Unity, Play Mode, backend deployment, atau APK Android.


## 10. Client-side aggregate resolver foundation

New source: `Assets/Scripts/Player/NusantaraAttributeLoadoutResolver.cs`.

- Resolves the currently equipped item IDs against the supplied inventory and catalog snapshots.
- Re-validates the loadout before collecting bonuses; only catalog-authored bonus values are copied into the aggregate.
- Preserves each bonus's source item ID, allowing validation to reject duplicate same-item/stat entries while permitting compatible bonuses from different items to stack.
- Exposes the existing `NusantaraAttributeBonusSet` percentage totals as contributions per stat. It does not apply a baseline or convert percentages into final health/speed/reload values.
- Does not decide additive versus multiplicative stacking, rounding, total gameplay caps, or runtime controller integration. Those remain blocked on explicit balance approval.
- Callers must provide the latest server-confirmed inventory, catalog, and loadout snapshots. This resolver is client-side consistency logic, not an authority boundary; the backend must independently validate and calculate competitive results.

The resolver has not been compiled or tested in Unity.


## 11. Runtime integration addendum — Gate 1.7

- Inventory, cosmetic loadout, attribute-equipment loadout, catalog and bonus resolver are client-side validation foundations, not backend authority.
- Match authority must bind authenticated player, inventory/catalog/loadout revisions and approved balance revision into an immutable match equipment snapshot.
- Equip/unequip is a server-validated, revision-checked and idempotent request. Client updates visuals only after confirmation.
- Runtime attributes, when approved, are resolved once by a trusted gameplay authority and consumed consistently by health, movement, sprint and weapon systems.
- Respawn/reconnect/scene reload/weapon swap must reuse the same match snapshot and never cumulatively reapply modifiers.
- Cosmetic visuals may be applied after ownership confirmation; AttributeEquipment must not affect competitive stats until formula, balance, server runtime and fairness rules are approved.
- Technical limits currently differ (500 loadout IDs, 64 aggregate bonus entries, 8 bonuses/item, 1,000 catalog entries). These are validation bounds, not approved equipment slots. Product maximums and early aggregate rejection must be aligned before production.
- Gate 1.7 does not implement backend, runtime stat adapter, match snapshot replication, or tests.
