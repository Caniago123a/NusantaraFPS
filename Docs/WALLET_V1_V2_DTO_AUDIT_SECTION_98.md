# Audit DTO Wallet v1/v2 — Section 98

Tanggal: 2026-12-27
Branch: `feature/faksi-skenario-nusantara`

## Hasil audit repository

Kontrak wallet yang sudah ada tidak boleh disatukan menjadi satu DTO:
- `DiamondWalletContracts.cs`: model historis tanpa versi dengan `playerId` pada snapshot dan `recipientPlayerId` pada request.
- `DiamondWalletV1Contracts.cs`: kontrak v1 account-based dengan `accountId` dan `recipientAccountId`.
- `NusantaraDiamondWalletContracts.cs` serta `NusantaraDiamondTransferContracts.cs`: model domain/ledger lama; bukan DTO wire v2.
- `DiamondWalletV2Contracts.cs`: DTO khusus draft /v2, tidak menggantikan atau mengubah kontrak di atas.

## Kontrak v2 yang dibuat

- Snapshot hanya memiliki `topUpBalance`, `tournamentRewardBalance`, dan `revision`.
- Request hanya memiliki `requestId`, `recipientPublicPlayerId`, `sourceBucket`, dan `amount`.
- Result sukses hanya memiliki `accepted`, `transactionId`, dan `senderWallet`.
- Error memakai daftar kode yang sama dengan `Docs/DIAMOND_WALLET_OPENAPI_V2_DRAFT.yaml`.
- Validator memeriksa saldo negatif/overflow, revisi kosong, penerima kosong, bucket tidak dikenal, jumlah tidak positif, kesamaan persis header `Idempotency-Key` dengan `requestId`, respons sukses cacat, dan error code tidak dikenal.
- Tes refleksi memastikan DTO v2 tidak memiliki field account ID, recipientAccountId, recipientPlayerId, senderAccountId, atau recipient wallet.

## Batas validasi

Ini validasi bentuk DTO di sisi klien, bukan batas keamanan. Draft OpenAPI v2 belum disetujui dan tidak memiliki server aktif. Serializer yang dipakai transport kelak harus menolak properti JSON tambahan karena `additionalProperties: false`; validator C# ini tidak dapat membuktikan bahwa parser JSON menolak properti asing. Format karakter dan panjang maksimum Public Player ID belum ditetapkan pada OpenAPI, sehingga validator tidak mengarang aturan format tambahan.

## Kompatibilitas dan status

- V1 tetap historis/terpisah; tidak ada dual-accept atau konversi otomatis antara v1 dan v2.
- Tidak ada perubahan runtime wiring, transport HTTP, credential, endpoint, database, backend, atau migrasi.
- Kedua bucket TopUp dan TournamentReward tetap dapat dipilih untuk transfer dan provenance tidak digabung.
- Tidak ada klaim Unity compile atau test execution. File kode dan test hanya ditambahkan ke branch untuk pemeriksaan berikutnya.
