# NusantaraFPS — Tournament Award Recipient, Finalization & Settlement Reconciliation Audit (Section 117)

**Tanggal:** 27 Desember 2026  
**Branch:** `feature/faksi-skenario-nusantara`  
**Status:** Audit kontrak dan spesifikasi penerimaan saja. Tidak ada service turnamen, backend, database, atau distribusi hadiah live yang dibuat.

## 1. Tujuan dan keputusan yang dikunci

Bagian ini memperkuat Gate 1.5 dan Gate 0.9 tanpa mengganti sumber kebenaran atau aturan ekonomi:
- Tournament Authority menentukan kelayakan dan menerbitkan instruksi award hanya setelah turnamen FINALIZED dan masa sanggah selesai.
- Match Authority adalah sumber hasil match final yang tepercaya.
- Wallet adalah satu-satunya layanan yang menambah/mengurangi saldo dan menulis ledger.
- Bucket internal award harus canonical `tournament_reward`; tampilan produk dapat menyebutnya Hadiah Turnamen/TournamentReward.
- Semua TopUp dan TournamentReward tetap dapat ditransfer antarpemain; transfer mempertahankan provenance.
- Match biasa, Ranked, Mission, Achievement, registrasi, check-in, captain, admin, notifikasi, dan tampilan juara bukan sumber otorisasi award turnamen.
- Tidak ada jumlah hadiah, formula split, periode sanggah, atau ambang fraud baru yang ditetapkan.

## 2. Finalization snapshot is immutable

Pada saat finalisasi, Tournament Authority menyimpan satu snapshot yang dapat direkonstruksi:
- tournament ID dan event/season scope;
- published rules/prize policy version dan snapshot;
- locked roster revision dan internal recipient-account mapping references;
- bracket revision, round/match IDs, Match Authority finalization IDs, ruleset revisions;
- final placements, tie-break decisions, MVP result only if published objective criteria are satisfied;
- dispute/appeal case disposition references and completion status;
- award manifest revision and approval evidence references.

Perubahan setelah finalisasi tidak menimpa snapshot. Koreksi harus menjadi revision/event baru yang menautkan finalization dan award manifest sebelumnya. Award yang terdampak ditahan jika belum settled; award yang sudah settled hanya dikoreksi melalui prosedur compensating/reversal terpisah yang disetujui dan diaudit.

## 3. Recipient resolution and eligibility

- Recipient account reference berasal dari pendaftaran/roster lock dan Identity Authority; bukan dari klien, nama tampilan, Player ID publik, captain, atau operator input bebas.
- Periksa bahwa setiap penerima memang eligible dalam locked roster snapshot dan bahwa award type sesuai published policy.
- Guild/team award split harus sudah ditetapkan dan dipublikasikan sebelum pendaftaran; jika pembagian per anggota belum didefinisikan, tahan award dan jangan membagi secara ad hoc setelah hasil diketahui.
- Account recovery, provider relink, display-name change, account switch, atau login ulang tidak boleh memindahkan hak award ke akun lain atau menggabungkan akun. Konflik identity harus masuk review.
- Satu account/recipient tidak boleh menerima duplikat award untuk kombinasi tournament, finalization revision, award type, dan policy version yang sama, kecuali policy secara eksplisit mengizinkan beberapa komponen award yang memiliki identitas berbeda.
- Data penerima pribadi tidak boleh muncul di leaderboard publik atau instruksi klien.

## 4. Award manifest completeness and uniqueness

Sebelum instruksi dikirim:
1. Bangun expected award manifest dari published policy dan finalized placements.
2. Validasi setiap award memiliki award ID unik, finalization reference, recipient, award type, amount positif, bucket `tournament_reward`, policy version, dan approval/evidence reference.
3. Validasi seluruh expected award punya tepat satu manifest entry; tidak ada recipient/placement yang hilang atau tambahan yang tidak diizinkan.
4. Validasi manifest tidak berisi duplicate award ID atau duplicate logical award key.
5. Bekukan manifest revision sebelum settlement dimulai.
6. Jika manifest tidak lengkap atau terdapat mismatch, tahan seluruh manifest atau bagian yang saling bergantung sesuai kebijakan; jangan settle sebagian secara diam-diam.

Manifest identity/fingerprint format, signature, dan transport authentication tetap ditentukan setelah backend/provider dipilih. Jangan mengarang algoritme kriptografi atau token format.

## 5. Wallet settlement and exactly-once economic effect

- Tournament Authority mengirim award melalui authenticated service-to-service boundary yang disetujui.
- Wallet memvalidasi issuer, schema, bucket, amount, recipient reference, policy/finalization reference, uniqueness, idempotency, dan replay.
- Wallet mencatat award inbox/claim, transaction envelope, satu ledger credit TournamentReward, balance projection, posted state dan outbox secara atomik.
- Satu award ID hanya dapat menghasilkan satu economic credit. Retry identik mengembalikan receipt lama; key yang sama dengan payload berbeda ditolak.
- Tournament Authority hanya menandai SETTLED setelah receipt Wallet diverifikasi dan cocok dengan award manifest.
- Timeout atau respons hilang berarti status UNKNOWN/SETTLEMENT_PENDING, bukan gagal atau sukses. Retry memakai award ID dan payload yang sama; jangan buat award baru.
- Notification/inbox hanya menyampaikan status setelah Wallet receipt terkonfirmasi. Push, email, screenshot, atau UI juara bukan bukti saldo.

## 6. Reconciliation and exception handling

Rekonsiliasi harus membandingkan:
- expected award manifest;
- issued award instructions;
- Wallet award inbox/claim records;
- posted TournamentReward ledger entries;
- verified Wallet settlement receipts;
- notification references (delivery only, not economic proof).

Deteksi setidaknya:
- expected award missing, unexpected award, duplicate award ID/logical key;
- wrong account, amount, award type, bucket, policy version, or finalization revision;
- pending/unknown/rejected state beyond approved operational handling;
- ledger credit without valid award instruction or instruction marked settled without ledger receipt;
- notification sent before settlement or notification duplicated with no economic duplicate;
- compensating entry not linked to original award or not approved.

Reconciliation is read/compare first. It must not silently mutate balances, fabricate receipts, delete ledger history, or automatically claw back from an innocent recipient. Exceptions create an audited case and require authorized resolution.

## 7. Corrections, disputes and already transferred prizes

- Open dispute affecting placement, eligibility, match integrity, or recipient mapping blocks affected unsettled awards.
- Fraud/risk signal alone is not proof and cannot trigger direct debit, permanent sanction, or public accusation.
- Corrections preserve original match result, finalization snapshot, manifest, receipt, and ledger posting.
- Reversal/reissue requires a new linked compensating instruction, approved evidence, role separation and Wallet processing.
- If award diamonds have been transferred or spent, apply only a separately approved, disclosed, legally reviewed recovery policy. Do not silently debit an innocent recipient, freeze unrelated TopUp, or rewrite source provenance.
- No manual support/admin wallet balance editing.

## 8. Operational and privacy safeguards

- Separate tournament operator, match reviewer, dispute reviewer, prize approver, wallet operator, and reconciliation auditor responsibilities.
- Sensitive award, recipient correction, reversal and manual exception require least privilege, step-up authentication, reason, evidence, and dual approval under an approved policy.
- Keep immutable audit events with actor/service, UTC timestamp, before/after revision references, reason and correlation IDs.
- Restrict internal account references and evidence; public DTOs expose only approved display-safe award status.
- Protect service credentials and redact credentials/private account identifiers from logs.
- Backups, restore, incident response, retention, and reconciliation drills are release prerequisites.

## 9. Acceptance tests — NOT RUN

- [ ] Award cannot be issued before FINALIZED and completed dispute/appeal window.
- [ ] Finalization snapshot and award manifest are immutable; corrections create linked revisions.
- [ ] Client, captain, admin UI, screenshot, notification or public player ID cannot choose winner, recipient or amount.
- [ ] Recipient must resolve to eligible account in locked roster snapshot.
- [ ] Team split/recipient allocation must match policy published before registration; undefined split holds award.
- [ ] Account relink/recovery/switch cannot silently redirect an award or merge assets.
- [ ] Expected manifest contains exactly the policy-authorized awards with unique logical keys.
- [ ] Wrong/stale finalization, policy, recipient, amount or bucket is rejected.
- [ ] Wallet alone posts one TournamentReward credit; Tournament service cannot mutate wallet.
- [ ] Duplicate, concurrent and replayed award requests create one credit only.
- [ ] Same idempotency key with changed payload conflicts.
- [ ] Lost response remains unknown/pending; exact retry returns original receipt.
- [ ] Wallet failure leaves no partial award ledger/projection/posted state.
- [ ] Tournament marks SETTLED only after matching Wallet receipt.
- [ ] Notification cannot grant reward and is emitted only after settlement confirmation.
- [ ] Reconciliation detects missing, duplicate, unexpected, mismatched and orphan entries without auto-mutating balances.
- [ ] Dispute/integrity hold blocks affected unsettled awards.
- [ ] Reversal preserves original ledger history and requires approved linked compensating entry.
- [ ] Already transferred/spent reward follows approved policy; no silent innocent-recipient clawback.
- [ ] Ordinary match, Ranked, Mission, Achievement and registration/check-in cannot create tournament awards.
- [ ] TopUp and TournamentReward remain transferable with provenance retained.
- [ ] Privacy, least privilege, dual approval, audit, backup and restore controls pass review.

## 10. Open decisions and implementation boundary

Still unapproved: team award split, exact prize schedule, dispute/appeal duration, award manifest fingerprint/signature, service authentication mechanism, recipient conflict workflow, reversal/recovery policy, database constraints, retention and operational SLAs.

No endpoint, schema, cryptographic format, database engine, numeric limit, prize amount, legal interpretation, or provider was invented. No C# runtime code, tournament backend, wallet backend, admin tool, notification service, Unity build, Android APK, or live award was implemented or tested.
