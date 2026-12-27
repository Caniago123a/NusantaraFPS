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
5. Server memverifikasi token autentikasi, mengambil Unity Player ID dari klaim token yang tervalidasi, lalu memetakannya ke Nusantara Account ID. Jangan menggunakan Player ID sebagai kunci wallet.
6. Server memeriksa idempotency key. Jika request sudah selesai, kembalikan hasil transaksi sebelumnya, jangan memproses ulang.
7. Server memvalidasi penerima, aturan akun, batas, cooldown, dan saldo.
8. Dalam satu transaksi database, server membuat ledger debit pengirim dan ledger kredit penerima pada bucket yang sama, serta mencatat transfer ID.
9. Server commit dan mengembalikan saldo terbaru/revision kedua akun.
10. Klien memperbarui saldo pengirim hanya dari respons server. Penerima mengambil saldo terbarunya melalui GET /v1/wallet miliknya sendiri; jangan mengirim snapshot saldo penerima kepada pengirim.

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
    "accountId": "server-derived-sender-account-id",
    "topUpBalance": 40,
    "tournamentRewardBalance": 120,
    "revision": "new-sender-revision"
  }
}
```

Kode kegagalan stabil dan pemetaan HTTP:

| HTTP | `errorCode` | Makna |
|---|---|---|
| 400 | `malformed_request` | Body tidak valid, field wajib salah/hilang, atau tipe data tidak sesuai. |
| 400 | `idempotency_key_mismatch` | Header `Idempotency-Key` tidak sama persis dengan `requestId` body. |
| 401 | `unauthorized` | Kredensial tidak ada, tidak valid, kedaluwarsa, atau tidak dipercaya. |
| 409 | `request_id_reused_with_different_payload` | Request ID yang sama dipakai ulang dengan payload berbeda untuk akun pengirim yang sama. |
| 422 | `recipient_not_found` | Account ID penerima tidak ditemukan. |
| 422 | `recipient_unavailable` | Penerima tidak dapat menerima transfer. |
| 422 | `self_transfer_not_allowed` | Pengirim dan penerima adalah akun yang sama. |
| 422 | `insufficient_balance` | Saldo bucket sumber tidak mencukupi. |
| 422 | `transfer_limit_exceeded` | Batas transfer yang berlaku terlampaui. |
| 422 | `transfer_cooldown_active` | Masa cooldown transfer masih aktif. |
| 422 | `account_restricted` | Akun dibatasi dari aktivitas transfer. |
| 429 | `rate_limited` | Batas laju permintaan terlampaui. |
| 503 | `transfer_temporarily_unavailable` | Layanan transfer sementara tidak tersedia; retry hanya dengan request ID dan payload identik. |

Setiap respons error memakai object `{ "errorCode": "..." }`; `message` opsional dan maksimal 256 karakter. `message` hanya untuk tampilan aman, bukan identifier mesin. Jangan mengirim detail internal, stack trace, token, atau data akun sensitif.

Untuk `GET /v1/wallet`, error yang relevan adalah 401 `unauthorized`, 429 `rate_limited`, dan 503 `transfer_temporarily_unavailable`. Kode 400/409/422 khusus operasi transfer tidak digunakan untuk GET.

HTTP 409 pada v1 dikhususkan untuk pemakaian ulang request ID dengan payload berbeda. Konflik penyimpanan internal yang tidak dapat dipetakan ke aturan bisnis tidak boleh diberi kode baru secara spontan; tangani sebagai kegagalan sementara yang aman dan catat secara internal. Replay request identik yang sudah sukses harus mengembalikan hasil sukses asli (HTTP 200), bukan 409.

## Kontrak wire v1 (rancangan)

- Base path versi: `/v1`. Perubahan yang tidak kompatibel harus memakai versi API baru, bukan mengubah arti field pada v1.
- Encoding: JSON UTF-8 dengan media type `application/json`.
- Nama properti JSON menggunakan camelCase dan peka huruf besar/kecil.
- `sourceBucket` adalah string persis `TopUp` atau `TournamentReward`; jangan mengirim integer enum C#.
- Nilai saldo dan `amount` adalah integer positif/non-negatif sesuai field, rentang int64; tidak boleh berupa pecahan atau string angka.
- Field wajib yang hilang, null, atau bertipe salah ditolak. Properti tambahan yang tidak dikenal ditolak pada object request/response v1.
- `Idempotency-Key` wajib sama persis dengan `requestId` pada body dan dipakai kembali bersama payload identik saat retry.
- `GET /v1/wallet` mengembalikan `accountId` yang diturunkan server dan saldo dua bucket.
- `POST /v1/wallet/transfers` pada HTTP 200 hanya mengembalikan hasil sukses: `accepted: true`, `transactionId`, dan `senderWallet`. Snapshot wallet penerima tidak dikirim ke pengirim untuk menjaga privasi saldo penerima.
- Kegagalan dikembalikan sebagai HTTP non-2xx dengan object `{ "errorCode": "..." }` sesuai tabel kode dan status HTTP di atas. Respons penolakan hanya berisi `errorCode` (tanpa `transactionId` dan tanpa `senderWallet`); klien menolak kode yang tidak tercantum dalam allowlist v1. HTTP 409 hanya untuk request ID yang digunakan ulang dengan payload berbeda; replay request identik yang telah berhasil mengembalikan hasil sukses asli.
- Respons sukses yang hilang karena timeout tidak berarti transfer gagal. Klien harus mengulang request dengan Idempotency-Key dan payload yang sama, bukan membuat request ID baru.

## Batas integrasi Unity dan autentikasi

Unity client harus memakai satu lapisan transport wallet yang bertanggung jawab mengirim kredensial sesi ke backend melalui HTTPS. Kode UI tidak boleh membuat saldo sendiri atau menyimpan secret server.

Repository menyediakan interface `IDiamondWalletV1Transport` sebagai batas integrasi:
- `GetWalletAsync` meminta snapshot akun yang sedang terautentikasi.
- `TransferAsync` mengirim request transfer beserta request ID yang stabil.
- Interface tersebut belum memiliki implementasi HTTP dan belum terhubung ke endpoint produksi.
- DTO respons penolakan hanya menerima `errorCode` yang tercantum pada tabel kode kegagalan stabil di atas; kode yang tidak dikenal dianggap payload tidak valid.
- Implementasi transport wajib memetakan HTTP non-2xx ke DTO penolakan hanya setelah memvalidasi status dan body terhadap kontrak v1.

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



## Section 51 — wire contract v1 alignment (2026-12-27)

Kontrak wire v1 diselaraskan dengan OpenAPI:
- Wallet snapshot selalu memiliki `accountId`, termasuk snapshot pengirim yang dikembalikan setelah transfer.
- Transfer sukses mengembalikan snapshot pengirim saja. Saldo penerima tidak diekspos dalam respons pengirim; penerima membaca wallet sendiri melalui endpoint terautentikasi.
- HTTP 200 hanya untuk transfer yang diterima atau replay idempotent sukses. Penolakan menggunakan HTTP non-2xx dengan envelope `errorCode`.
- Bucket wire adalah string case-sensitive `TopUp` atau `TournamentReward`, bukan angka enum.
- `Idempotency-Key` header wajib identik dengan `requestId` body.
- `/v1` adalah versi URL; perubahan wire yang tidak kompatibel memerlukan versi baru.
- Tidak ada perubahan C# runtime pada Section 51. DTO lama yang masih memiliki `recipientPlayerId` dan `recipientWallet` belum kompatibel dengan kontrak final ini dan harus dimigrasikan bersama transport/serializer pada tahap implementasi.


## Section 77 — canonical client DTO boundary

The new `Assets/Scripts/Economy/DiamondWalletV1Contracts.cs` defines separate v1 DTOs using `accountId` and `recipientAccountId`; it intentionally has no sender ID field and does not expose a recipient wallet snapshot in transfer results. Validation covers identifiers, balance overflow, positive amounts, and both transferable source buckets.

This is a compatibility-safe contract layer only. The legacy `DiamondWalletContracts.cs`, service, and transport interface are not yet wired to these DTOs. No HTTP transport or live endpoint exists. Tests were added but not run. Do not mark wallet v1 runtime integration complete until the selected backend is available and the transport/serializer is compiled and tested against staging.


## Client service boundary update

The Unity repository now contains `IDiamondWalletV1Transport` and `DiamondWalletV1Service` as a typed transport/service seam. The service validates request and response shapes, returns valid business rejections as typed results, and passes the exact request object through so retries retain the same `requestId`.

The v1 client result DTO has two valid shapes:
- Success: `accepted: true`, valid `transactionId`, no `errorCode`, and a valid `senderWallet`.
- Business rejection: `accepted: false`, a stable `errorCode`, no `transactionId`; optional sender snapshot only when supplied and valid.

The concrete HTTP adapter must map documented non-2xx error bodies into the rejection DTO while retaining the HTTP status for retry/authentication decisions. This interface/service code is not a live transport and has not been compiled or tested in Unity.
## Section 115 — wallet ownership, transfer integrity & diamond provenance security (2026-12-27)

This section strengthens the existing v1 draft without changing the approved economy rule: **both TopUp and TournamentReward diamond buckets remain transferable between players**. Provenance is retained for audit and accounting; it must never become a source-based transfer prohibition.

- Protected wallet operations authenticate with the Nusantara-issued game-session credential after provider verification/exchange. Provider proof, Unity Player ID, public player ID, username, and client-supplied sender/account owner are not wallet credentials or owner selectors.
- Resolve the sender from the verified session on every request. Resolve the recipient only through the approved safe public lookup flow; the submitted recipient account reference is a destination, never proof that the caller owns it.
- Treat each transfer as one atomic state transition: exactly one sender debit and one recipient credit for the same positive integer amount and same source bucket, linked to one transfer reference. Any failure before commit leaves both balances and all ledger/transfer records unchanged.
- Enforce idempotency server-side, scoped to the authenticated sender. Persist a canonical payload fingerprint covering recipient, source bucket, amount, and relevant contract version. An identical retry returns the original outcome; a reused key with a different payload is rejected. Never generate a new request ID automatically after an uncertain timeout.
- Prevent concurrent overspend with database transactions/locking or equivalent serializable concurrency control. Lock ordering, bounded retry, and isolation behavior must be defined and tested by the selected database implementation; no database engine or isolation level is selected here.
- The append-only ledger is the audit source. A completed transfer must have balanced debit/credit postings of equal amount and bucket. Corrections use audited compensating/reversal entries linked to the original transfer; do not edit/delete historical postings or silently rewrite balances.
- Wallet balance snapshots are derived/maintained under the same transaction boundary as ledger postings. Reconciliation must detect missing/duplicate postings, bucket mismatch, negative balance, orphan transfer rows, and balance-vs-ledger drift. Reconciliation must not silently repair data; use an approved, audited correction workflow.
- Do not disclose recipient balance, private account metadata, provider subject, or internal identity mapping to the sender. Transfer status lookup, if later added, must be authorized against the authenticated participant and reveal only the minimum transaction data.
- A timeout after submission means outcome unknown, not failed. Retry only the exact same idempotency key and payload or use a separately approved status-reconciliation contract. Never optimistically mutate spendable balance.
- Account restrictions, fraud review, rate limits, and any step-up authentication are server-side decisions. Thresholds, cooldowns, fees, new-account waiting period, and high-risk confirmation policy remain unapproved; do not invent values.
- Refund/chargeback handling for TopUp diamonds already transferred remains an explicit unresolved policy. Do not claw back from an innocent recipient, freeze unrelated buckets, or rewrite ledger history without an approved legal/product policy and auditable compensating-entry design.
- Diamond provenance is immutable across transfer: TopUp stays TopUp and TournamentReward stays TournamentReward. Both remain transferable. Ordinary matches still award no diamonds.

This is a contract/security audit only. It does not create endpoints, schema migrations, database constraints, backend code, transfer limits, or a payment provider. Existing C# DTO/service seams remain unverified runtime code until compiled and exercised against a real staging adapter.


## Section 116 — Google Play TopUp verification boundary

See `Docs/GOOGLE_PLAY_TOPUP_VERIFICATION_SECURITY_SECTION_116.md` and `Docs/GOOGLE_PLAY_TOPUP_SECURITY_TEST_PLAN_SECTION_116.md`.

A TopUp credit may be posted only after the backend verifies the Google Play purchase token with the Google Play Developer API, confirms `PURCHASED` state and expected product/package/account attribution, checks token uniqueness and eligibility, and maps the verified product ID to a server-controlled diamond quantity. Client callbacks, screenshots, Order IDs alone, local flags, and client-supplied prices/diamond quantities are never authoritative.

The purchase record and TopUp ledger credit must be atomic/idempotent. Pending purchases grant zero diamonds. Consume/acknowledgment follows the current Google Play lifecycle after the durable entitlement decision, with recoverable retry handling. RTDN messages are deduplicated and reconciled against Google's API before any wallet lifecycle change.

Refund/revocation after transferable TopUp diamonds have moved remains unresolved pending approved policy. No silent clawback from innocent recipients, no seizure of unrelated TournamentReward bucket, and no historical ledger rewrite. Both buckets remain transferable; provenance remains immutable.
