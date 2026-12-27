# NusantaraFPS — Gate 3.8: Player Support Center, Customer Service, Account Appeals & Dispute Resolution

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** SUPPORT POLICY, UX & SERVICE CONTRACT — DESIGN ONLY.

## 1. Tujuan

Gate 3.8 merancang satu pusat bantuan pemain untuk:
- akses akun, login, linking, recovery dan sesi/perangkat;
- Google Play TopUp, pending purchase, duplicate charge, refund/chargeback dan missing diamond;
- pembelian store, item tidak diterima, salah item dan ownership mismatch;
- hadiah turnamen yang belum diterima, salah penerima atau dispute hasil;
- bug, crash, matchmaking, koneksi, laporan teknis dan pertanyaan umum;
- status ticket, permintaan informasi tambahan, eskalasi dan penutupan.

Support Center adalah case-management dan komunikasi layer. Ia bukan Identity, Wallet, Store, Tournament, Match Authority, Moderation atau provider pembayaran. Agent tidak boleh langsung mengubah saldo, membuat purchase, grant item, menetapkan hasil turnamen, mengganti identitas akun atau menghapus sanction tanpa alur authority yang sah.

## 2. Prinsip layanan dan keselamatan

- Pemain menggunakan authenticated session bila tersedia; guest recovery mengikuti Identity Gate 3.0/3.3.
- Jangan meminta password, OTP, refresh token, payment credential, recovery secret atau private key.
- Public Player ID membantu menemukan akun tetapi bukan bukti kepemilikan.
- Jangan meminta screenshot yang memuat password/OTP, nomor kartu penuh, alamat rumah atau data sensitif.
- Support tidak menjanjikan refund, diamond, item, kemenangan, rank atau pemulihan akun sebelum authority terkait memverifikasi.
- Semua akses agent ke akun/ticket/evidence dicatat; least privilege dan separation of duties.
- Status ticket dan notifikasi tidak boleh mengungkap data akun lain, reporter, evidence moderation atau investigasi.
- Bahasa komunikasi harus jelas, sopan, tidak menyalahkan korban dan tersedia jalur eskalasi untuk kasus keamanan/kehilangan akses.

## 3. Support Center information architecture

Entry point dari Lobby/Settings:
1. Help Center / FAQ dan status layanan.
2. My Tickets: open, waiting for player, under review, resolved, closed.
3. Create Ticket: kategori dan konteks.
4. Ticket Detail: timeline, jawaban agent, permintaan informasi, lampiran yang diizinkan.
5. Account & Purchase Help: tautan aman ke alur account recovery atau purchase status.
6. Safety/Moderation Appeal: deep link ke workflow Gate 3.7, bukan duplikasi case yang memintas Moderation Authority.

FAQ harus berversi dan tidak menjanjikan fitur yang belum tersedia. Artikel untuk online 5v5, voice, store, TopUp dan tournament harus menyatakan status produksi secara akurat; prototype/design-only tidak dipresentasikan sebagai layanan live.

## 4. Ticket lifecycle

Canonical case state:
`DRAFT → SUBMITTED → TRIAGED → IN_PROGRESS → WAITING_FOR_PLAYER / WAITING_FOR_AUTHORITY → RESOLVED → CLOSED`

Reopen, duplicate/merged dan escalated adalah transisi eksplisit yang harus diaudit. Status hanya berubah melalui Support Case Service. Ticket reference opaque; client tidak menentukan owner, priority, agent, SLA atau resolution code.

Setiap ticket memiliki:
- ticket reference dan authenticated principal/account mapping server-side;
- category/subcategory, locale, created/updated timestamps;
- short summary dan sanitized description;
- related domain reference (purchase/order/tournament/match/session) bila authorized;
- attachment manifest dan provenance;
- state, assignment queue, internal/public note separation;
- idempotency key, audit events dan retention class.

Agent internal notes tidak pernah dikirim ke player UI. User dapat melihat timeline publik dan permintaan informasi yang aman. Repeated submission/retry harus idempotent atau ditautkan sebagai duplicate, bukan membuat banjir ticket.

## 5. Category-specific authority boundaries

### 5.1 Account access and recovery
- Support dapat menjelaskan langkah recovery dan memeriksa status case sesuai permission.
- Identity Authority memverifikasi provider identity, linking, session dan recovery challenge.
- Agent tidak boleh mengubah email/provider subject/game_account_id berdasarkan public ID, screenshot atau klaim.
- Account merge, unlink dan recovery mengikuti Gate 3.0–3.3; konflik identity tidak diselesaikan dengan merge manual tanpa prosedur resmi dan audit.

### 5.2 Google Play TopUp / missing diamonds
- Google Play purchase token dan status transaksi diverifikasi server-side sesuai Gate 1.4; client screenshot/receipt text bukan bukti final.
- Pending purchase tidak boleh diberi diamond sebelum status PURCHASED diverifikasi.
- Wallet adalah satu-satunya authority credit/debit; Support tidak memiliki endpoint grant.
- Purchase token disimpan/diproses dengan perlindungan secret dan tidak diminta lewat chat/ticket publik.
- Support dapat menghubungkan ticket ke opaque purchase reference dan hasil verifikasi yang aman.
- Refund, voided purchase, chargeback dan dispute ditangani oleh payment verification + Wallet compensating ledger flow; jangan menghapus histori atau mengedit balance.
- Kedua bucket diamond (TopUp/Purchased dan TournamentPrize) tetap dapat ditransfer antarpemain sesuai aturan terbaru; provenance tetap tercatat untuk audit. Support tidak boleh membatasi transfer berdasarkan asal diamond.
- Spending priority antara bucket belum diputuskan; jangan membuat asumsi atau menjanjikan urutan pemakaian.

### 5.3 Store purchase / missing item
- Store Authority memverifikasi order, harga, ownership, idempotency dan fulfillment.
- Inventory Authority mengonfirmasi entitlement/item state.
- Support dapat memulai reconciliation request yang audited, bukan memberi item secara lokal.
- Refund/revoke/chargeback mengikuti policy dan compensating transaction; jangan menghapus order history atau menimpa inventory snapshot.

### 5.4 Tournament reward / result dispute
- Tournament Authority dan Match Authority memvalidasi roster locked, match event, finalization, dispute window dan award eligibility.
- Wallet melakukan credit idempotent hanya atas instruksi service yang sah.
- Support tidak menetapkan pemenang, mengubah bracket, mengedit hasil match atau menerbitkan reward manual.
- Correction/reversal menggunakan audited compensating ledger entries oleh Wallet authority.
- Proposed entry fees tetap tidak aktif sampai legal/platform review dan keputusan produk.

### 5.5 Bug, crash and connectivity
- Diagnostic bundle harus opt-in, minimal, redacted dan diberi preview/consent.
- Jangan mengirim auth tokens, purchase tokens, chat/voice content, contacts atau precise location.
- Client logs/telemetry bukan sumber otoritatif untuk kill, score, match result, XP, diamond atau ownership.
- Bug reports dapat mengaitkan app/build/device model/OS secara minimal; retention dan consent policy harus disetujui.

### 5.6 Moderation and safety appeal
- Ticket support tidak menggantikan appeal Gate 3.7 dan tidak mengungkap reporter/evidence/reviewer.
- Sanction review tetap melalui Appeal Authority; Support hanya membantu navigasi, accessibility dan status yang diizinkan.
- Emergency safety restrictions tidak dihapus oleh agent support.

## 6. Attachments and sensitive information

Allowed attachments must be explicitly approved by category, file type, size, malware scanning, redaction and retention policy. Default is no arbitrary attachment until policy is approved.
- Purchase support should prefer server-side purchase reference lookup, not screenshots with sensitive billing data.
- Account recovery should use secure recovery challenge, not uploaded identity documents by default.
- Diagnostic files require consent and automated secret/PII redaction; user sees what will be shared.
- Evidence from chat/voice is governed by Gate 3.7/2.2/2.3; support cannot silently record or export communications.
- Access, download, export, deletion and legal hold are audited.

## 7. Customer service operations

- Queue routing by category and severity; priority definitions and SLA remain open.
- Separate public reply from internal note.
- Agent permissions scoped by category; finance/economy corrections require separate authorized approver and owning service action.
- Dual control for sensitive account/economy corrections where policy requires.
- Agent identity, ticket access, evidence access, state changes, escalation and resolution are immutable audit events.
- Staff cannot ask for credentials or perform remote account takeover.
- Security incidents, missing paid goods, account compromise and suspected payment fraud have dedicated escalation runbooks.
- Support access can be revoked immediately; all active sessions and privileged tokens follow security policy.

## 8. Player-facing status and communication

Player sees only safe ticket status, public replies, approved requests for information and resolution summary. Do not expose internal priority, fraud signals, moderator notes, provider credentials, other player's data, private purchase token, ledger internals or security controls.

Email/push/in-app notification is informational only. Deep links reauthorize session and ticket ownership. Push payload contains minimal generic wording and no purchase token, diamond balance, evidence, private message or account recovery secret.

## 9. API/service boundaries — proposal only

- Support Case Service: create/list/get/reply/close/reopen own tickets; server derives principal.
- Knowledge Base: published, versioned and localized help articles.
- Identity/Recovery Authority: secure account recovery and session operations.
- Google Play Verification: purchase status and token verification.
- Wallet: ledger history projection, credit/debit and compensating transactions.
- Store/Inventory: order and ownership reconciliation.
- Tournament/Match Authority: result/award verification.
- Moderation/Appeal Authority: sanction and appeal lifecycle.
- Notification Authority: safe ticket updates.

Candidate routes (not implementation):
- `GET /v1/support/articles`
- `GET /v1/me/support/tickets`
- `POST /v1/me/support/tickets`
- `GET /v1/me/support/tickets/{ticket_ref}`
- `POST /v1/me/support/tickets/{ticket_ref}/messages`
- `POST /v1/me/support/tickets/{ticket_ref}/close`
- `POST /v1/me/support/tickets/{ticket_ref}/reopen`
- `POST /v1/me/support/tickets/{ticket_ref}/attachments` only after attachment policy approved.

All endpoints require verified session, ownership checks, rate limiting, idempotency, sanitization and audit. Internal agent APIs are separate, role-scoped and unavailable to the public client.

## 10. Acceptance scenarios — NOT RUN

- [ ] Support Center lists only tickets belonging to authenticated principal.
- [ ] Ticket creation, message and retry are idempotent and rate-limited.
- [ ] Public replies and internal notes are strictly separated.
- [ ] Ticket category routes to owning authority without granting Support mutation powers.
- [ ] Recovery case cannot change account owner/provider identity from public ID or screenshot.
- [ ] Pending/unverified Google Play purchase never receives diamond through Support.
- [ ] Verified purchase and refunds reconcile through Google verification + Wallet ledger, not direct balance edits.
- [ ] All diamond buckets remain transferable; source provenance remains auditable.
- [ ] Store support cannot grant item without Store/Inventory authority.
- [ ] Tournament support cannot declare winner or issue reward; trusted Match/Tournament/Wallet flow required.
- [ ] Match/client telemetry cannot alter score, XP, rank or reward.
- [ ] Attachments are opt-in, scanned, redacted, access-controlled and retention-bound.
- [ ] No password, OTP, refresh token, payment token or recovery secret requested/stored in ticket.
- [ ] Agent actions, evidence access, corrections and escalations are audited and permission-scoped.
- [ ] Ticket notifications do not leak private data; deep link reauthorizes ownership.
- [ ] Moderation appeal remains in Gate 3.7 authority and cannot be bypassed by Support.
- [ ] Session expiry, account compromise, offline and accessibility states are handled.
- [ ] Unity UI, backend, payment sandbox, security, privacy and Android device tests actually pass before release.

## 11. Open product/legal/operational decisions

Support hours and staffing, language coverage, SLA by category/severity, priority rules, ticket/message limits, duplicate/merge policy, attachment types/size/retention, diagnostic consent, account recovery evidence, purchase dispute windows, refund/chargeback policy, store revocation policy, tournament dispute deadline, privacy/legal retention, escalation ownership, agent roles/MFA, customer satisfaction survey and provider/cost remain open. No service hours, refund promise, SLA, fee, attachment limit or numeric threshold is invented.

## 12. Status and exit criteria

Gate 3.8 is support policy, UX and integration contract only. No Support Center UI, ticket backend, agent console, knowledge base runtime, attachment service, purchase verifier, Wallet API, refund tooling, tournament dispute console, staffing, SLA, legal approval, deployment, Unity compilation or Android validation is implemented or claimed.

Gate closes after product/legal policy and operational staffing are approved; Support Case Service and agent console are implemented with least privilege; domain-specific verification/reconciliation flows are integrated; privacy/security/audit tests pass; and Android client acceptance tests pass.

**Status akhir Gate 3.8:** dokumentasi dan rancangan kontrak saja — tidak ada fitur runtime yang diklaim selesai.


## Addendum — Ranked reward dispute and support boundary Gate 4.7

Support Center dapat menerima laporan reward hilang/duplikat dan merutekannya ke Season, Match, Rating, Achievement, Inventory, Progression atau Wallet Authority. Agent tidak boleh mengedit balance, grant/revoke item, mengubah season standings, menentukan winner atau mengubah rating. Koreksi harus berasal dari owning authority, idempotent dan audited; player diberi status yang akurat. Lihat `Docs/RANKED_SEASON_COMPETITIVE_MILESTONE_REWARDS_DISTRIBUTION_INTEGRITY_GATE_4_7.md`. Tidak ada support/reward tooling runtime.


## Addendum — Ranked disconnect and AFK support disputes Gate 4.9

Support may route reconnect failures, alleged false AFK/abandonment and disputed match validity to owning authorities. Agents cannot edit match outcome, roster, rating, wallet or inventory, nor promise a penalty reversal. Final correction must be performed by Match/Rating/Moderation Authority with audit and appeal references. Lihat `Docs/RANKED_MATCH_INTEGRITY_DISCONNECT_PENALTIES_RECONNECT_AFK_FAIR_PLAY_GATE_4_9.md`. Tidak ada support tooling runtime.


## Addendum — Tournament registration and roster dispute boundary Gate 5.1

Support may route registration, captain, invitation, roster, check-in and substitution disputes. Support agents cannot impersonate participant consent, alter locked roster, change qualification/bracket/result or grant awards. Tournament Authority owns decisions and audit; Identity/Social/Guild authorities own their source records. See `Docs/TOURNAMENT_REGISTRATION_TEAM_GUILD_ROSTER_CAPTAIN_AUTHORITY_CHECKIN_GATE_5_1.md`.


## Addendum — Support and tournament administration separation Gate 5.4

Support may route a tournament registration, captain, roster, schedule, match dispute or award-delivery case and display authorized status. Support agents cannot impersonate consent, change locked roster, decide winner, override Match Authority, change bracket or edit wallet/inventory. All domain mutations remain with owning authorities and published workflows.


## Addendum — Support boundaries for tournament finance Gate 5.8

Support may receive and route sponsorship, registration, prize disclosure or payout inquiries under an approved process, but cannot promise payout dates, edit finance records, alter player wallet balances, confirm unverified payment or redirect prize recipients. Payment and payout disputes must be reconciled by Finance and owning payment/Wallet authorities.


## Addendum — Onboarding support and account-safety education Gate 5.11

Tutorial directs participants to official support for account compromise, registration, check-in, match dispute and reward delivery issues. It must warn users never to share password, OTP, refresh token, payment token or recovery secret. Public Player ID, screenshots and Tournament Pass are not proof of account ownership. Support staff cannot impersonate participant consent or alter identity ownership, roster, match result, sanction, wallet or rewards. No new support SLA or recovery proof is introduced.


## Addendum — Beta support readiness Gate 5.14

Any closed beta or limited launch requires a named support owner, escalation path, issue categories, account-safety guidance, moderation coverage and incident communications before invitations are sent. Support agents may route and investigate cases but cannot impersonate participant consent, alter locked roster/results, edit wallet balances, grant items/XP or override sanctions. No staffing level or response SLA is invented.


## Addendum — Post-launch participant support Gate 5.15

Support remains a case-management and routing layer. Account, wallet, inventory, match, tournament and moderation decisions remain with their respective authorities. Post-event feedback and disputes cannot be used to impersonate participant consent, edit locked rosters, fabricate winners, alter diamond balances or bypass appeals. No support SLA or staffing capacity is promised.
