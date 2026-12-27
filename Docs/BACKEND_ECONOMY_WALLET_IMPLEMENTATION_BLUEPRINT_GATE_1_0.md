# NusantaraFPS — Backend Economy & Wallet Implementation Blueprint Gate 1.0

**Tanggal:** 27 Desember 2026  
**Branch:** feature/faksi-skenario-nusantara  
**Status:** architecture and implementation blueprint based on repository audit. No production backend, deployed database, payment integration, wallet endpoint, or live economy is created by this gate.

## 1. Tujuan dan aturan produk yang tidak berubah

Gate ini menyatukan fondasi ekonomi agar TopUp, saldo, transfer, store purchase, refund/reversal, dan hadiah turnamen memakai satu ledger tepercaya.

- Dua bucket provenance: `TopUp` (pembelian terverifikasi) dan `TournamentReward` (hadiah turnamen final).
- **Kedua bucket dapat ditransfer antarpemain.** Transfer mempertahankan bucket asal; tidak mengubah TopUp menjadi hadiah atau sebaliknya.
- Match biasa dan bot latihan tidak memberi diamond.
- Hadiah turnamen hanya berasal dari Tournament service setelah hasil final dan masa sanggah selesai.
- Store spend mendebit bucket sesuai kebijakan yang masih harus diputuskan; jangan mengasumsikan prioritas bucket.
- Tidak ada cash-out atau penukaran diamond menjadi uang.
- Harga paket Rp5.000 = 50 diamond dan biaya turnamen terdahulu tetap rancangan, bukan produk aktif atau izin memungut uang.

## 2. Audit repository — temuan yang benar-benar ada

File yang ditemukan di branch:
- `Assets/Scripts/Economy/DiamondWalletContracts.cs`: DTO snapshot, transfer request/result, ledger entry, validator input lokal.
- `DiamondWalletService.cs` dan `IDiamondWalletTransport.cs`: client orchestration dan interface transport; belum ada HTTP implementation.
- `NusantaraDiamondWalletContracts.cs` dan `NusantaraDiamondTransferContracts.cs`: kontrak wallet/provenance dan transfer tambahan.
- `Assets/Tests/EditMode/DiamondWalletContractsTests.cs` dan `DiamondWalletServiceTests.cs`: source test files tersedia; keberadaan file bukan bukti tes telah dijalankan.
- `Backend/postgres/001_wallet_schema.sql`: draft schema untuk dua bucket dan transfer atomik.
- `Docs/DIAMOND_WALLET_BACKEND_API.md`, `DIAMOND_WALLET_OPENAPI.yaml`, `WALLET_BACKEND_SECURITY_TEST_PLAN.md`, `WALLET_UNITY_CLIENT_INTEGRATION_PLAN.md`, `DIAMOND_TRANSFER_BACKEND_SERVICE_CONTRACT.md`: kontrak API, keamanan, dan integrasi.

### Celah audit yang harus ditutup sebelum implementasi

1. SQL migration 001 saat ini hanya mendefinisikan transfer debit/kredit; belum memodelkan purchase credit, tournament award credit, store debit, refund/chargeback reversal, atau admin adjustment sebagai tipe ledger lengkap.
2. Skema belum menyertakan tabel/topologi account mapping, verified payment receipts, store orders, tournament award inbox, outbox, dispute/reconciliation, dan audit/admin authorization.
3. UUID request idempotency global di tabel transfer perlu ditinjau terhadap ruang lingkup account/action; semua operasi ekonomi perlu kunci idempotency yang terikat actor, operation, dan payload canonical.
4. Snapshot balance dan ledger perlu aturan formal: ledger sebagai catatan immutable, balance sebagai projection/cache yang dapat direkonsiliasi; transaksi harus memastikan keduanya konsisten.
5. Kontrak lama menggunakan nama bucket TopUp/TournamentReward sedangkan kontrak baru menggunakan Purchased/TournamentPrize. Implementasi harus menetapkan satu vocabulary canonical atau adapter mapping terdokumentasi; jangan mencampur enum/string antar API/DB secara diam-diam.
6. Tidak ada token provider konkret, API host, database deployment, atau secret management yang terverifikasi. Placeholder OpenAPI URL bukan endpoint nyata.

Audit ini tidak mengubah data produksi karena tidak ada backend produksi yang tersedia. Migration 001 tidak boleh diedit in-place setelah dipakai; perubahan berikutnya harus migration bernomor baru setelah review.

## 3. Arsitektur target

Android Unity client → HTTPS API gateway → authenticated application services → PostgreSQL transaction boundary.

Modul backend:
- Identity adapter: verifikasi sesi dan map provider subject ke internal `game_account_id`.
- Wallet: balance snapshot, immutable ledger, transfer, spend, credit, reversal, reconciliation.
- Billing: validasi purchase token/receipt melalui Google Play Developer API server-side; deduplication purchase token/order; acknowledgement/consumption policy sesuai produk.
- Store: catalog version, ownership, price in integer diamonds, atomic purchase + inventory grant.
- Tournament awards: menerima award instruction terautentikasi dari Tournament service; hanya bucket TournamentReward.
- Audit/risk: rate limits, fraud review, restrictions, alerts, support case and appeals.
- Outbox/worker: reliable downstream notifications/projections without making a second economic posting.

Client tidak terhubung langsung ke PostgreSQL, tidak memegang secret server, dan tidak menentukan sender, balance, price, purchase validation, entitlement, atau award.

## 4. Canonical transaction model

Semua mutasi ekonomi adalah command server-side dengan:
- internal authenticated actor/account;
- operation type;
- idempotency key;
- canonical payload hash;
- source/reference ID;
- integer positive amount (kecuali reversal memakai direction terpisah);
- UTC server timestamp;
- transaction status and immutable audit metadata.

Canonical ledger posting model:
- `TopUpCredit` — hanya setelah payment receipt diverifikasi.
- `TournamentRewardCredit` — hanya award valid dari Tournament service.
- `PlayerTransferDebit` + `PlayerTransferCredit` — pasangan atomik, bucket sama.
- `StorePurchaseDebit` — atomik dengan grant inventory.
- `RefundReversal` / `ChargebackReversal` — compensating entries yang merujuk posting awal; tidak menghapus history.
- `AdminAdjustment` — privileged, dual approval, alasan, ticket, audit; tidak tersedia untuk client.

Setiap posting memiliki unique source reference dan uniqueness constraint yang mencegah satu receipt/award/order dipakai dua kali. Amount disimpan integer BIGINT dengan overflow guard. Ledger append-only melalui privilege DB, bukan sekadar konvensi kode.

## 5. Transaction flows

### 5.1 Google Play TopUp
1. Client memulai alur pembelian melalui Google Play Billing; product ID/price belum ditentukan.
2. Client mengirim purchase token ke endpoint autentikasi; token bukan bukti final.
3. Backend memverifikasi token dan product/order state langsung dengan Google Play API, memeriksa aplikasi, produk, status, quantity, dan riwayat pemakaian.
4. Backend menyimpan receipt/order unik dan melakukan credit tepat satu kali ke bucket TopUp dalam transaksi DB.
5. Acknowledge/consume mengikuti jenis produk dan kebijakan Google Play setelah fulfillment aman.
6. Retry, refund, revoke, chargeback, dan duplicate notification diproses idempotent melalui status lifecycle dan compensating ledger entry.

Jangan hardcode harga Rp5.000 atau 50 diamond sebagai konfigurasi live sebelum product ID, negara, pajak, price display, fee, refund, dan Google Play policy diverifikasi.

### 5.2 Player transfer
- Sender berasal dari verified session; client hanya mengirim recipient, bucket, amount, request ID.
- Kedua bucket transfer-enabled; debit/kredit memakai bucket identik.
- Recipient lookup, account restriction, self-transfer, limits/cooldowns, fraud checks, deterministic row locks, atomic commit, and idempotent retry.
- Unknown outcome: query/retry request yang sama, bukan membuat request ID baru.
- Transfer gagal harus tidak meninggalkan partial balance atau ledger.

### 5.3 Store purchase
- Catalog item, price, availability, revision, and grant definition bersumber dari server.
- Server memvalidasi ownership, stock/availability, price revision, account state, dan saldo.
- Debit wallet dan grant inventory berlangsung satu transaksi logis yang atomic/recoverable; idempotency menghindari debit atau item ganda.
- Client tidak mengirim harga, balance, ownership, atau attribute values sebagai fakta otoritatif.
- Bucket spend priority, tax/fee, refund eligibility, duplicate ownership compensation tetap product decisions; jangan mengarang.

### 5.4 Tournament prize
- Tournament service mengirim award ID unik setelah FINALIZED dan dispute window selesai.
- Backend memverifikasi service identity, signature/authentication, recipient internal account, policy version, integer amount, tournament finalization reference, dan replay.
- Credit hanya ke TournamentReward bucket, idempotent, dengan provenance.
- Tournament service tidak dapat menulis wallet table langsung.

## 6. Database and reliability requirements

- Gunakan migration berurutan; migration 001 adalah draft transfer-only dan perlu review, bukan dianggap complete schema.
- Relational transaction dengan isolation/locking yang diuji untuk simultaneous spend/transfer.
- Constraint: nonnegative balances, positive amounts, unique idempotency scope, unique source reference, unique paired ledger posting.
- Balance projection harus dapat direbuild/reconcile dari ledger; mismatch menghasilkan alert dan proses investigasi, bukan auto-correct tanpa audit.
- Outbox pattern untuk event eksternal; jangan publish sebelum DB commit.
- DB backups, point-in-time recovery, restore drills, retention, encryption at rest/in transit, least-privilege DB roles, secret rotation, and operational monitoring.
- Fail closed saat identity/payment/tournament verification unavailable; jangan membuat credit provisional yang bisa dipakai.
- Define transaction status and recovery for timeout, worker retry, duplicate callbacks, partial external provider failures.

## 7. Security, abuse, and privacy

- Verifikasi access token server-side; jangan percaya player/account ID dari body.
- Rate limit per account, device/session, recipient, operation; limits values masih perlu keputusan dan evidence.
- Detect transfer rings, mule accounts, suspicious purchase/refund cycles, bot activity, and account takeover; heuristic hanya sinyal review, bukan auto permanent ban.
- Step-up auth for sensitive account/payment changes; support/admin actions least-privilege and dual approval.
- Redact bearer tokens, purchase tokens, payment details, and recovery evidence from logs.
- Retain minimum evidence necessary; define deletion/privacy requests and incident response.
- No secrets in Unity client, Git repository, screenshots, or public logs.

## 8. Decisions still open — no invented values

- Backend vendor/runtime/region and database provider.
- Identity provider and exact token verifier implementation.
- Canonical external bucket naming and migration mapping.
- Google Play product IDs, product type, actual prices, diamonds per package, acknowledgment policy.
- Store prices, item catalog, spending priority between buckets, duplicate item policy/refund.
- Transfer limits, cooldowns, account age restrictions, fees, self-transfer policy.
- Tournament prize amounts, award review, payment/entry-fee legality.
- Data retention, service SLO, support and appeal process.

No real money or production wallet should be enabled while these remain unresolved.

## 9. Implementation sequence and exit criteria

**E1 — schema and domain review:** canonical bucket/ledger vocabulary, migrations, constraints, idempotency scope, transaction design approved.

**E2 — identity + wallet read:** deployed sandbox only; verified token, stable internal account mapping, authenticated GET wallet, two synthetic accounts, no mutation endpoints.

**E3 — transfer sandbox:** implement atomic paired ledger posting, replay/conflict, concurrency, failure injection, audit and reconciliation tests.

**E4 — store sandbox:** server catalog and atomic debit/grant; no live currency.

**E5 — billing verification sandbox:** Google Play license/test purchases, server receipt verification, duplicate/refund/revoke tests; no production rollout.

**E6 — tournament award sandbox:** authenticated award, finalization and dispute gates, TournamentReward-only credit, replay and rollback tests.

**E7 — release review:** privacy/legal/Google Play review, account recovery, backup restore, incident response, load/security tests, staged rollout and rollback.

Each exit criterion requires evidence. Documentation or C# DTOs alone do not pass a gate.

## 10. Acceptance checklist (not run)

- [ ] Canonical bucket enum mapping has no ambiguity between TopUp/TournamentReward and Purchased/TournamentPrize.
- [ ] Ledger supports TopUp credit, tournament credit, transfer pair, store debit, reversal, and privileged adjustment with immutable provenance.
- [ ] Each source receipt/order/award and idempotency scope is unique and replay-safe.
- [ ] Two concurrent transfers cannot overspend; same-bucket debit and credit commit atomically.
- [ ] Transfer timeout retry returns original outcome; same key with altered payload is rejected.
- [ ] Store debit and inventory grant cannot diverge or duplicate.
- [ ] Unverified/duplicate/refunded Google Play receipt cannot create TopUp credit.
- [ ] Tournament award from untrusted service, stale policy, wrong recipient, or duplicate award is rejected.
- [ ] Purchased/TopUp and TournamentReward balances remain independently auditable and both transferable.
- [ ] Reconciliation detects balance/ledger mismatch; restore procedure preserves consistency.
- [ ] Unauthorized client cannot choose sender, balance, price, entitlement, or admin action.
- [ ] Tokens, purchase credentials, and private evidence never leak into logs.
- [ ] Legal/platform review and operational readiness pass before real-money activation.

## 11. Verified status

- [x] Existing wallet DTO/service/interface, SQL draft, OpenAPI draft, security plan, and client integration plan were located in the repository.
- [x] Important gaps between transfer-only SQL and full economy lifecycle documented.
- [x] Canonical flows and staged implementation exit criteria documented.
- [ ] Backend host/database/auth verifier deployed — not done.
- [ ] SQL migration reviewed/applied — not done.
- [ ] Wallet API/HTTP transport connected — not done.
- [ ] Google Play Billing / receipt verification — not done.
- [ ] Store purchase/inventory transaction — not done.
- [ ] Tournament award endpoint — not done.
- [ ] Sandbox security/concurrency/reconciliation tests — not run.
- [ ] Unity compile, Play Mode, Android build/device test — not run.

**Gate 1.0 is documentation and repository audit only. No economy feature is live.**
