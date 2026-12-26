# NusantaraFPS — Opsi Backend Gratis untuk Tahap Prototipe

Status: riset awal per 27 Desember 2026. Bukan jaminan layanan gratis selamanya atau siap produksi.

## Kondisi proyek

Pemilik proyek saat ini hanya memiliki ponsel Android dan belum memiliki anggaran untuk server. Karena itu, jangan membuat akun berbayar, memasukkan kartu pembayaran, mengaktifkan billing, atau menaruh secret produksi sebagai syarat untuk melanjutkan pekerjaan kode.

## Perbandingan opsi

| Opsi | Paket gratis yang ditampilkan | Catatan penting |
|---|---|---|
| Prisma Postgres + Prisma Compute | Prisma menampilkan paket Free $0/bulan, tanpa kartu kredit, 200.000 operasi database/bulan, 2 GB storage, dan 1 juta request Compute/bulan. | Batas pemakaian gratis bersifat tetap; saat kuota database habis, query dapat berhenti sampai siklus berikutnya atau upgrade. Perlu proof-of-concept transaksi dan verifikasi identitas Unity. |
| Supabase | Paket Free $0/bulan, 500 MB database, 50.000 MAU, 500.000 Edge Function invocations, dan 5 GB egress. | Proyek gratis dapat dijeda setelah satu minggu tidak aktif. Paket Pro ditampilkan mulai $25/bulan. Perlu Edge Function yang aman dan transaksi Postgres untuk ledger. |
| Unity Gaming Services | Beberapa layanan memiliki kuota gratis sesuai halaman harga Unity. | Integrasi paling dekat dengan layanan multiplayer Unity, tetapi jangan menganggap Cloud Save sebagai transaksi atomik lintas dua pemain. Kesesuaian fitur Cloud Code dengan Unity 6.3 LTS harus diuji dahulu. |

## Rekomendasi tahap ini

Untuk prototipe backend wallet, Prisma Postgres + Prisma Compute layak diuji lebih dahulu karena halaman harga resminya menyebut Free $0 dan tidak memerlukan kartu kredit, serta menetapkan spend limit $0 pada paket Free. Ini hanya rekomendasi untuk eksperimen dan pengujian terbatas, bukan janji cocok untuk server game produksi.

Jangan simpan diamond pemain sungguhan atau memproses pembelian sungguhan di prototipe ini. Sebelum produksi, diperlukan penilaian keamanan, backup/pemulihan, kapasitas, monitoring, ketentuan layanan, dan rencana biaya.

## Pekerjaan yang bisa dilanjutkan tanpa biaya

1. Menulis skema SQL ledger dan tabel saldo dengan constraint non-negatif.
2. Menulis rancangan transaksi transfer atomik dengan idempotency key.
3. Menyiapkan test cases untuk dua akun uji dan kegagalan transaksi.
4. Membuat adapter Unity hanya setelah mekanisme autentikasi backend dipilih dan diuji.
5. Menyusun panduan langkah demi langkah yang bisa dilakukan melalui browser HP.

## Syarat keamanan yang tidak boleh dikurangi

- Verifikasi token identitas di server; jangan percaya player ID dari body request.
- Secret database hanya di server, tidak pernah di APK.
- Debit, kredit, dan ledger dalam satu transaksi atomik.
- Retry harus menggunakan idempotency key dan payload yang sama.
- Pertahankan asal bucket TopUp atau TournamentReward saat transfer.
- Jangan aktifkan pembelian atau transfer uang/diamond sungguhan sebelum review Google Play dan hukum Indonesia.

## Sumber harga resmi (diperiksa 27 Desember 2026)

- Prisma pricing: https://www.prisma.io/pricing
- Supabase pricing: https://supabase.com/pricing
- Unity Gaming Services pricing: https://unity.com/products/gaming-services/pricing

Batas dan harga dapat berubah. Periksa kembali sebelum membuat akun atau mengaktifkan layanan.
