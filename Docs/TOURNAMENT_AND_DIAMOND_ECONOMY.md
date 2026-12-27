# NusantaraFPS — Rancangan Ekonomi Diamond dan Turnamen

Dokumen ini mencatat keputusan produk sementara. Ini **bukan** bukti bahwa pembayaran, hadiah, transfer diamond, atau turnamen berbayar sudah aktif.

## 1. Mata uang dalam game

NusantaraFPS memakai dua saldo diamond yang dipisahkan berdasarkan sumber:

| Jenis saldo | Sumber | Dapat ditransfer? | Catatan |
|---|---|---:|---|
| Diamond Top-Up | Pembelian dalam aplikasi | Ya, hanya di dalam game | Tetap dicatat sebagai saldo hasil pembelian. |
| Diamond Turnamen | Hadiah resmi turnamen | Ya, hanya di dalam game | Harus memiliki catatan asal hadiah dan riwayat transfer. |

- Match biasa tidak memberikan diamond.
- Diamond Top-Up dan Diamond Turnamen tidak boleh digabung menjadi satu saldo yang menghilangkan informasi asalnya.
- UI boleh menampilkan total gabungan, tetapi backend wajib mempertahankan dua ledger terpisah.
- Transfer dapat menggunakan saldo Diamond Top-Up maupun Diamond Turnamen.
- Backend wajib mempertahankan bucket asal untuk setiap unit diamond yang dikirim dan diterima; transfer tidak boleh menghapus jejak asal saldo.
- Tentukan urutan pemotongan saldo secara konsisten (misalnya pemain memilih bucket yang akan digunakan) dan tampilkan sumber diamond sebelum konfirmasi.
- Transfer tidak boleh menjadi penarikan uang tunai, penukaran uang, atau mekanisme taruhan.
- Tetapkan batas transfer, cooldown, konfirmasi penerima, proteksi akun, dan audit log. Tinjau pembatasan akun baru dan deteksi pola penyalahgunaan.

## 2. Top-up melalui Google Play

- **Keputusan paket awal: Rp5.000 untuk 50 diamond.**
- Paket ini adalah paket awal yang direncanakan; belum dibuat di Google Play Console dan belum tersedia untuk dibeli.
- Pembelian Android direncanakan memakai Google Play Billing untuk produk diamond digital, sesuai kebijakan dan konfigurasi Google Play Console yang berlaku.
- Produk pembelian harus berupa consumable product yang dapat dibeli ulang.
- Backend harus memverifikasi token pembelian dengan aman sebelum mengkreditkan diamond.
- Terapkan idempotensi agar satu token transaksi tidak dapat dikreditkan dua kali.
- Tangani pending, canceled, refunded, revoked, dan chargeback sesuai mekanisme Google Play.
- Jangan menyimpan service-account credential atau rahasia server di APK.
- Jumlah dan harga paket harus konsisten di Play Console, backend katalog, dan UI.
- Pendapatan bersih owner bukan angka tetap. Hitung dari laporan transaksi aktual setelah biaya layanan, pajak yang berlaku, refund, dan penyesuaian lainnya. Jangan menjanjikan persentase bersih tertentu sebelum status program akun diketahui.

## 3. Kategori turnamen

### Turnamen Reguler
- Terbuka untuk pendaftaran pemain umum.
- Target pertandingan 5v5.
- Rencana biaya partisipasi: Rp5.000 per pemain.
- Hadiah podium berupa Diamond Turnamen, bukan pembayaran tunai.
- Pendaftaran individu atau tim penuh, format bracket, jadwal, dan jumlah peserta maksimum harus ditetapkan sebelum fitur dibuka.

### Guild War
- Pertandingan antarguild dengan roster utama 5 pemain.
- Rencana biaya partisipasi: Rp25.000 per guild/tim.
- Hadiah podium berupa Diamond Turnamen.
- Ketua/captain mengonfirmasi roster; satu pemain tidak boleh terdaftar di dua guild dalam turnamen yang sama.
- Roster dikunci sebelum pertandingan pertama.

### Hadiah
- Hadiah juara 1, 2, dan 3 ditetapkan dalam jumlah diamond secara eksplisit sebelum pendaftaran dibuka.
- Hadiah berasal dari anggaran hadiah diamond yang dialokasikan operator, bukan janji pembagian uang pendaftaran.
- Publikasikan jumlah diamond, syarat kelayakan, jadwal distribusi, aturan diskualifikasi, dan prosedur banding.
- Hadiah hanya dikreditkan setelah hasil pertandingan diverifikasi server/admin dan masa sanggah selesai.
- Catat setiap kredit hadiah dengan ID turnamen, peringkat, pemain, jumlah, waktu, dan petugas/sistem yang mengesahkan.

## 4. Pembayaran dan gerbang kepatuhan

Status: **BELUM DIIMPLEMENTASIKAN / JANGAN DIAKTIFKAN**.

- Top-up diamond digital direncanakan memakai Google Play Billing pada Android, setelah konfigurasi dan pemeriksaan kebijakan.
- Pembayaran biaya masuk turnamen melalui QR/QRIS adalah alur berbeda dari pembelian diamond. Jangan menganggap barcode QRIS otomatis diizinkan sebagai pengganti billing Google Play.
- Sebelum memungut biaya pendaftaran dan memberi hadiah diamond, lakukan pemeriksaan tertulis terhadap kebijakan Google Play tentang real-money gambling, contests, tournaments, dan game loyalty; aturan penyedia pembayaran; serta hukum Indonesia yang berlaku.
- Jangan meluncurkan turnamen berbayar bila model hadiah atau biaya masuk tidak memenuhi kebijakan platform atau hukum.
- Ketentuan biaya, penggunaan dana, hadiah, refund, pembatalan, no-show, dan sengketa harus disampaikan secara jelas sebelum peserta membayar.
- Tidak boleh ada taruhan antarpemain, taruhan pihak ketiga, atau hadiah uang tunai.
- Jangan menyamarkan biaya, pembayaran, atau nilai hadiah dengan label yang menyesatkan.
- Pemisahan UI antara biaya partisipasi dan top-up diamond harus jelas; keduanya tidak boleh disamakan.

## 5. Keamanan ledger diamond

Backend menjadi sumber kebenaran. Klien Android tidak boleh mengubah saldo secara langsung.

Setiap transaksi ledger minimal menyimpan:
- transactionId unik dan idempotency key;
- accountId (Nusantara Account ID pemilik posting);
- counterpartyAccountId bila transaksi memiliki pihak lawan;
- bucket: TopUp atau TournamentReward;
- jenis operasi: purchase_credit, tournament_award, tournament_transfer_debit, tournament_transfer_credit, refund_reversal, atau admin_adjustment;
- jumlah integer positif dan mata uang selalu diamond;
- referenceId (purchase token yang sudah diverifikasi atau tournament/transfer ID);
- timestamp dan status;
- actor/service yang membuat transaksi.

Aturan:
1. Saldo tidak boleh negatif.
2. Transfer harus atomik: debit pengirim dan kredit penerima berhasil bersama-sama atau keduanya batal.
3. Transfer dapat berasal dari bucket TopUp atau TournamentReward sesuai pilihan pengirim; request menggunakan recipientAccountId dan sender diturunkan dari autentikasi server, bukan body klien.
4. Transfer harus tetap berada di dalam game dan tidak boleh menjadi penarikan uang tunai atau penukaran uang.
4. Pengirim tidak boleh mengirim ke dirinya sendiri.
5. Idempotensi wajib untuk callback pembayaran dan permintaan transfer.
6. Perubahan saldo admin harus memiliki alasan dan audit trail.
7. Jangan mencatat data pembayaran sensitif yang tidak diperlukan.

## 6. Rancangan layar

- Store: daftar paket top-up, termasuk paket awal Rp5.000 untuk 50 diamond, harga lokal, dan tombol pembelian Google Play.
- Wallet: saldo Top-Up dan saldo Hadiah Turnamen dipisahkan.
- Transfer: pemain dapat memilih saldo Top-Up atau saldo Hadiah Turnamen; tampilkan sumber saldo, nama/ID penerima, jumlah, biaya jika ada (default tanpa biaya), dan konfirmasi.
- Tournament: jadwal, aturan, status pendaftaran, biaya partisipasi yang transparan, hadiah diamond, bracket, hasil, dan masa sanggah.
- Riwayat: pembelian, hadiah turnamen, transfer masuk/keluar, refund/reversal.

## 7. Tahapan pengerjaan

1. Finalisasi aturan dan jumlah diamond hadiah untuk tiap podium.
2. Finalisasi katalog top-up (jumlah diamond per paket) dan verifikasi konfigurasi Google Play.
3. Implementasikan model ledger terpisah dan API server-authoritative.
4. Implementasikan store UI dan validasi transaksi Google Play.
5. Implementasikan transfer Diamond Turnamen dengan transaksi atomik, batas, dan audit.
6. Implementasikan bracket, roster lock, hasil pertandingan, dispute window, dan distribusi hadiah.
7. Jalankan security review, policy/legal review, pengujian integrasi, dan uji Android sebelum rilis.

## Status implementasi

Keputusan paket awal Rp5.000 = 50 diamond telah dicatat sebagai rancangan produk. Belum ada billing, QR payment, wallet, transfer, bracket, hadiah otomatis, atau backend ekonomi yang aktif. Seluruh alur harus melalui implementasi dan pengujian Unity/backend terlebih dahulu.


## Addendum — Tournament integrity and prize protection Gate 0.9

See `Docs/TOURNAMENT_INTEGRITY_PRIZE_PROTECTION_GATE_0_9.md` for the full tournament lifecycle, rules publication, registration eligibility, roster lock, bracket/seed integrity, trusted match results, placement/MVP, dispute window, and prize settlement contract.

Existing proposed fees (Regular Rp5,000/player and Guild War Rp25,000/team) remain plans only, not permission to collect payment. Paid entry requires written platform/payment-provider and Indonesian legal review. Podium prizes are operator-allocated TournamentPrize diamonds, not an automatic share of entry fees. Prize instructions require a finalized tournament, completed appeal window, unique award ID, and idempotent wallet credit. The wallet alone mutates balances.

Both Purchased/TopUp and TournamentPrize diamonds remain transferable between players while preserving their provenance. No tournament backend, bracket engine, payment flow, admin console, or automated prize settlement is implemented.
