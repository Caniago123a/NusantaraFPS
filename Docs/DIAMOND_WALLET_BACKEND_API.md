# NusantaraFPS — Kontrak Backend Wallet dan Transfer Diamond

Status dokumen: rancangan teknis, belum terhubung ke server produksi.

## Tujuan

Mendukung transfer dua sumber diamond:
- `TopUp`: diamond yang berasal dari pembelian yang telah diverifikasi.
- `TournamentReward`: diamond yang berasal dari hadiah turnamen yang telah disahkan.

Kedua bucket boleh ditransfer antarpemain di dalam game. Asal bucket wajib dipertahankan pada setiap debit dan kredit. Diamond tidak dapat ditarik atau ditukar menjadi uang tunai.

## Prinsip keamanan wajib

1. Backend adalah satu-satunya sumber kebenaran saldo. Jangan menerima saldo atau identitas pengirim dari klien sebagai fakta otoritatif.
2. Identitas pengirim diambil dari token autentikasi yang diverifikasi server. Abaikan `senderAccountId` yang dikirim klien untuk otorisasi.
3. Setiap transfer menggunakan ID permintaan/idempotency key unik yang terikat ke akun pengirim.
4. Periksa status akun, larangan transfer, batas harian, cooldown, penerima valid, dan saldo tersedia.
5. Debit pengirim dan kredit penerima dilakukan dalam satu transaksi database atomik. Jika salah satu gagal, seluruh transaksi dibatalkan.
6. Kunci atau lakukan concurrency control pada saldo saat transfer untuk mencegah pengeluaran ganda.
7. Simpan ledger append-only. Jangan mengubah atau menghapus transaksi lama untuk memperbaiki saldo; gunakan transaksi reversal yang merujuk transaksi awal.
8. Terapkan rate limit, deteksi aktivitas mencurigakan, notifikasi, serta mekanisme pelaporan dan pembekuan sementara.
9. Jangan pernah menaruh kredensial database, secret pembayaran, atau kunci administratif di aplikasi Android.
10. Semua jumlah adalah bilangan bulat positif dalam satuan diamond; tolak nol, negatif, pecahan, dan overflow.

## Alur transfer yang disarankan

1. Klien meminta ringkasan wallet dari backend.
2. Pemain memilih bucket sumber (TopUp atau TournamentReward), penerima, dan jumlah.
3. Klien menampilkan ringkasan konfirmasi: nama/ID penerima, bucket sumber, jumlah, dan peringatan transfer.
4. Klien mengirim permintaan transfer dengan request ID unik. Jangan kirim saldo hasil hitungan klien.
5. Server memverifikasi token autentikasi dan mengambil player ID dari token.
6. Server memeriksa idempotency key. Jika request sudah selesai, kembalikan hasil transaksi sebelumnya, jangan memproses ulang.
7. Server memvalidasi penerima, aturan akun, batas, cooldown, dan saldo.
8. Dalam satu transaksi database, server membuat ledger debit pengirim dan ledger kredit penerima pada bucket yang sama, serta mencatat transfer ID.
9. Server commit dan mengembalikan saldo terbaru/revision kedua akun.
10. Klien memperbarui tampilan hanya dari respons server.

## Endpoint konseptual

Endpoint ini adalah kontrak rancangan, bukan API yang sudah tersedia.

### GET /v1/wallet

Autentikasi wajib. Mengembalikan saldo kedua bucket untuk akun yang sedang login.

Contoh respons:
```json
{
  "accountId": "server-derived-nusantara-account-id",
  "topUpBalance": 50,
  "tournamentRewardBalance": 120,
  "revision": "wallet-revision"
}
```

### POST /v1/wallet/transfers

Autentikasi wajib. Server mengambil pengirim dari token, bukan dari body.

Contoh permintaan:
```json
{
  "requestId": "client-generated-unique-id",
  "recipientAccountId": "recipient-account-id",
  "sourceBucket": "TopUp",
  "amount": 10
}
```

Contoh respons berhasil:
```json
{
  "accepted": true,
  "transactionId": "server-generated-transfer-id",
  "senderWallet": {
    "topUpBalance": 40,
    "tournamentRewardBalance": 120,
    "revision": "new-sender-revision"
  },
  "recipientWallet": {
    "topUpBalance": 60,
    "tournamentRewardBalance": 0,
    "revision": "new-recipient-revision"
  }
}
```

Contoh kode kegagalan stabil:
- `request_id_reused_with_different_payload`
- `recipient_not_found`
- `recipient_unavailable`
- `self_transfer_not_allowed`
- `insufficient_balance`
- `transfer_limit_exceeded`
- `transfer_cooldown_active`
- `account_restricted`
- `transfer_temporarily_unavailable`

## Batas integrasi Unity dan autentikasi

Unity client harus memakai satu lapisan transport wallet yang bertanggung jawab mengirim kredensial sesi ke backend melalui HTTPS. Kode UI tidak boleh membuat saldo sendiri atau menyimpan secret server.

Repository menyediakan interface `IDiamondWalletTransport` sebagai batas integrasi:
- `GetWalletAsync` meminta snapshot akun yang sedang terautentikasi.
- `TransferAsync` mengirim request transfer beserta request ID yang stabil.
- Interface tersebut belum memiliki implementasi HTTP dan belum terhubung ke endpoint produksi.

Sebelum backend menerima token dari Unity Authentication, implementasi server harus menetapkan mekanisme verifikasi token yang didukung dan memeriksa signature, issuer, audience, expiry, serta identitas subjek sesuai dokumentasi layanan yang dipilih. Jangan sekadar mempercayai player ID yang dikirim di body atau header buatan klien.

Untuk akun anonim, rencanakan proses account linking dan pemulihan akun sebelum menyimpan nilai ekonomi yang dibeli atau diperoleh. Pemain harus diberi penjelasan tentang cara mempertahankan akses akun ketika berganti perangkat atau kehilangan instalasi. Jangan menganggap akun anonim otomatis dapat dipulihkan.

## Skema data konseptual

### wallet_balances
- account_id
- bucket (`TopUp` atau `TournamentReward`)
- balance (integer, tidak boleh negatif)
- revision
- updated_at

### diamond_ledger
- transaction_id
- idempotency_key
- account_id
- bucket
- operation
- amount (integer positif)
- reference_id
- created_at
- status

### diamond_transfers
- transfer_id
- request_id
- sender_account_id
- recipient_account_id
- source_bucket
- amount
- status
- created_at
- completed_at

Buat unique constraint untuk idempotency key sesuai ruang lingkup akun, serta unique transaction ID. Ledger debit dan kredit harus mengacu pada transfer ID yang sama.

## Aturan asal diamond

- Transfer dari `TopUp` mengurangi saldo TopUp pengirim dan menambah saldo TopUp penerima.
- Transfer dari `TournamentReward` mengurangi saldo TournamentReward pengirim dan menambah saldo TournamentReward penerima.
- Jangan mengubah TopUp menjadi TournamentReward atau sebaliknya melalui transfer.
- Jika pemain memiliki kedua saldo, UI wajib meminta pemain memilih bucket sumber atau menjelaskan aturan pemotongan yang konsisten sebelum konfirmasi.
- Refund pembelian harus mengikuti kebijakan platform dan prosedur reversal backend. Jangan menghapus riwayat transfer.

## Kebijakan produk yang masih harus diputuskan

Sebelum fitur diluncurkan, tetapkan dan publikasikan:
- batas minimum/maksimum transfer;
- batas total per hari dan cooldown;
- apakah akun baru memiliki masa tunggu;
- apakah transfer gratis;
- apakah transfer dapat dibatalkan sebelum penerima menggunakan diamond (jangan menjanjikan pembatalan jika tidak didukung);
- prosedur akun diretas, penipuan, salah kirim, dan sengketa;
- pengaruh refund/chargeback pembelian terhadap diamond TopUp yang telah ditransfer.

## Keterkaitan dengan Google Play dan peluncuran

Transfer diamond yang dibeli dapat memengaruhi klasifikasi dan aturan mata uang virtual, pembayaran, serta fitur ekonomi game. Sebelum merilis, tinjau kebijakan Google Play terbaru, aturan pembayaran yang berlaku, hukum Indonesia, dan ketentuan penyedia backend/pembayaran. Jangan aktifkan pembelian atau transfer produksi sebelum review tersebut selesai.

## Status implementasi

Saat ini repository hanya memiliki DTO C# dan validator input dasar di `Assets/Scripts/Economy/DiamondWalletContracts.cs`. Dokumen ini mendeskripsikan backend yang harus dibangun. Belum ada endpoint, database ledger, autentikasi backend, transfer atomik, batas transfer, ataupun pengujian integrasi. Validasi klien bukan pengganti validasi server.


## Section 46 — canonical account-key alignment (2026-12-27)

The canonical durable owner key for all wallet balances and ledger postings is the stable Nusantara Account ID. Unity Player ID is an authentication principal and must first be resolved by the trusted backend. Therefore:
- Wallet snapshot wire field is `accountId`, not `playerId`.
- Transfer destination wire field is `recipientAccountId`, not `recipientPlayerId`.
- The sender is always derived from the verified Unity identity mapping; a sender account ID is never accepted from the client request.
- Suggested persistence columns use `account_id` for wallet balances, ledger ownership, and transfer sender/recipient references.
- Do not accept a Unity Player ID as a wallet recipient key. The UI should resolve a recipient to a Nusantara Account ID through a safe public account lookup flow before submitting the transfer.
- Unity Player ID remains in the dedicated authentication identity mapping record and is not duplicated as the wallet's owner identifier.

### Client DTO migration gate
The current `Assets/Scripts/Economy/DiamondWalletContracts.cs` still exposes legacy C# field names `playerId` and `recipientPlayerId`. They are not renamed in this documentation-only audit because all source references/serialization compatibility have not yet been exhaustively migrated and compiled. Before changing those public DTO fields, search every reference and update transport serialization, UI, tests, and API mapping together. Do not support both names as competing authoritative identities.

