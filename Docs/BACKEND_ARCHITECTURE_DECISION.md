# NusantaraFPS — Catatan Keputusan Arsitektur Backend

Status: rekomendasi awal untuk ditinjau; belum ada provider backend yang dipilih atau diaktifkan.

## Keputusan sementara

- Pertahankan Unity Authentication dan Unity Gaming Services Multiplayer untuk identitas pemain serta sesi/room yang sudah mulai dirancang di proyek.
- Jangan simpan saldo diamond otoritatif hanya di perangkat Android.
- Untuk transfer TopUp dan TournamentReward antarpemain, gunakan backend server-side dengan database transaksional (misalnya PostgreSQL) yang dapat melakukan debit pengirim, kredit penerima, dan pencatatan ledger dalam satu transaksi database.
- Cloud Code dan Cloud Save tetap kandidat untuk data game non-finansial/profil, tetapi jangan menganggap dua penulisan data pemain yang terpisah otomatis menjadi satu transaksi atomik.
- Sebelum memilih provider database, uji cara backend memverifikasi identitas Unity Authentication secara resmi dan aman. Jangan menerima player ID dari request sebagai bukti identitas.

## Mengapa bukan saldo klien atau Cloud Save saja?

Transfer melibatkan dua akun. Jika debit pengirim berhasil tetapi kredit penerima gagal, saldo dapat hilang atau tidak seimbang. Jika kredit terjadi dua kali karena retry, diamond dapat tercipta. Karena itu, operasi debit, kredit, dan ledger harus commit atau rollback bersama dalam satu transaksi database, dengan unique idempotency key dan kontrol konkurensi.

Cloud Save dapat diakses dari Cloud Code untuk server-authoritative gameplay. Namun, dokumentasi integrasi Cloud Save menjelaskan akses data pemain dan lintas pemain; itu sendiri bukan jaminan bahwa beberapa perubahan data lintas pemain merupakan satu transaksi database atomik. Desain wallet harus memakai storage/operasi yang memang menyediakan transaksi atomik.

## Kesesuaian Unity 6.3 LTS

Dokumentasi Cloud Code yang diperiksa untuk alur C# modules saat ini mencantumkan Unity 6.7 (6000.7)+ sebagai prasyarat pada versi dokumentasi tersebut. Proyek ini menargetkan Unity 6.3 LTS. Jangan menambahkan paket Cloud Code modules atau mengandalkan alur deployment tersebut sebelum kompatibilitas Unity 6.3 diverifikasi secara langsung.

## Perkiraan biaya UGS (referensi saat pemeriksaan)

Halaman harga resmi UGS saat diperiksa menampilkan:
- Authentication: gratis.
- Cloud Save: 5 GiB penyimpanan, 1.000.000 write, dan 1.000.000 read per bulan pada tier gratis yang ditampilkan.
- Cloud Code: 1.000.000 invocations, 20 compute hours, dan 1 GiB egress per bulan pada tier gratis yang ditampilkan.

Harga dan batas dapat berubah. Penting: dokumentasi billing Unity menyatakan bahwa jika batas gratis suatu layanan terlampaui, akses ke seluruh layanan/API UGS dapat diblokir sampai detail pembayaran dimasukkan; jika tidak diselesaikan dalam 30 hari, layanan proyek dapat dinonaktifkan. Pemilik proyek harus memantau pemakaian dan menyiapkan batas biaya sebelum game dirilis.

## Syarat minimum provider wallet

Provider yang dipilih harus memenuhi semuanya:
1. Database mendukung transaksi atomik lintas baris/akun.
2. Server function/API dapat memverifikasi token identitas pemain.
3. Secret database hanya berada di server.
4. Mendukung unique constraint untuk idempotency key dan transaksi ledger append-only.
5. Mendukung backup, log audit, pembatasan akses, dan pemulihan insiden.
6. Ada batas biaya/usage yang jelas dan dapat dipantau.
7. Dapat diuji serta dikelola tanpa mengandalkan build Android sebagai server.

## Tahapan sebelum implementasi

1. Pastikan Unity 6.3 LTS tetap menjadi target dan cek versi paket yang benar-benar kompatibel.
2. Bandingkan managed PostgreSQL providers berdasarkan free tier, kebutuhan kartu pembayaran, region, backup, dan biaya setelah kuota.
3. Buat proof-of-concept server function untuk memverifikasi identitas UGS.
4. Buat tes integrasi untuk dua akun: transfer sukses, saldo kurang, retry request yang sama, request ID dipakai ulang dengan payload berbeda, dan kegagalan di tengah transaksi.
5. Baru setelah lolos, implementasikan adapter konkret untuk `IDiamondWalletTransport`.

## Referensi resmi yang diperiksa

- UGS pricing: https://unity.com/products/gaming-services/pricing
- UGS pricing and billing: https://docs.unity.com/en-us/services/pricing-and-billing
- Cloud Save with Cloud Code: https://docs.unity.com/en-us/cloud-save/tutorials/cloud-code
- Cloud Code access control: https://docs.unity.com/en-us/cloud-code/3.1.0/server-access-control

## Status implementasi

Dokumen ini adalah keputusan arsitektur sementara. Belum ada provider database dipilih, server function dibuat, token diverifikasi, database disiapkan, atau transfer produksi diaktifkan.


## Addendum — Gate 0.4 technical verification (27 December 2026)

Official Unity documentation now confirms a server-verifiable UGS Authentication ID token flow using the published JWKS endpoint, signature verification, and claim checks including exp, nbf, issuer, and project_id. This makes retaining UGS identity with a relational backend the lowest-disruption first POC candidate, but not a final provider decision.

Official PlayFab Server AuthenticateSessionTicket requires a server-held Title Secret Key and may return PII. Evaluation Mode is limited to 1,000 lifetime unique player accounts and excludes Multiplayer Servers; MPS requires usage-based billing.

UGS anonymous identities remain unrecoverable cross-device when the session token is lost and no portable identity is linked. No provider, sandbox, verifier, deployment, or runtime test has been performed. Unity 6.3 resolved package compatibility remains unverified because the repository branch tree lacks Packages/packages-lock.json.
