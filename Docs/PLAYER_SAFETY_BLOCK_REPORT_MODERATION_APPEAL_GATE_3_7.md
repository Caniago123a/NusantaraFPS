# NusantaraFPS — Gate 3.7: Player Safety, Blocking, Reporting, Moderation & Appeals

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** POLICY, UX & SERVICE CONTRACT — DESIGN ONLY.

## 1. Tujuan dan prinsip

Gate ini menyatukan kontrak keselamatan pemain untuk block, report, moderator case handling, sanctions dan appeals. Tujuannya mengurangi harassment, spam, impersonation, cheating signals, exploit/fraud dan penyalahgunaan komunikasi tanpa menjadikan laporan tunggal sebagai bukti otomatis.

Prinsip:
- keselamatan, privasi, proporsionalitas, konsistensi dan due process;
- server authority dan audit trail;
- laporan adalah sinyal untuk triage, bukan putusan bersalah;
- pembatasan darurat harus proporsional, berbatas waktu dan dapat ditinjau;
- akses bukti dibatasi berdasarkan need-to-know;
- keputusan moderator dapat dijelaskan secara aman dan dapat diajukan banding;
- tidak ada hukuman permanen otomatis hanya dari jumlah laporan.

## 2. Block management contract

Block list dikelola Social Authority Gate 2.1. UI hanya menampilkan status milik akun yang sedang terautentikasi dan hanya data minimum yang diperlukan.
- Block adalah hubungan directional yang dibuat oleh blocker; sistem menerapkan efek privasi dua arah sesuai policy tanpa memberitahu pihak lain alasan/status block.
- Setelah block aktif, cegah interaksi yang ditetapkan policy: friend request, party invitation, DM/channel interaction, profile discovery/presence exposure dan invite delivery. Domain masing-masing tetap memvalidasi block terbaru.
- Block tidak boleh otomatis menghapus pesan historis yang perlu dipertahankan sesuai retention/legal policy; UI menyembunyikan/membatasi sesuai kebijakan yang disetujui.
- Unblock tidak memulihkan friendship/request/invitation yang telah dicabut, dan tidak menghapus report/moderation case.
- Block tidak otomatis mengeluarkan pemain dari match aktif atau mengubah roster; tindakan match-safety harus mengikuti Match Authority dan policy khusus.
- Kapasitas block list, expiry, bulk unblock, efek terhadap historical content dan behavior untuk match aktif masih keputusan terbuka.

## 3. Reporting Center

Kategori laporan hanya dapat diaktifkan setelah taxonomy dan kebijakan final disetujui. Kandidat kategori:
- harassment/bullying/threats;
- hate/abusive language;
- spam/scam/impersonation;
- cheating/exploit;
- griefing/intentional disruption;
- inappropriate profile/content;
- voice/text safety concern;
- other with short optional explanation.

Alur:
1. Pemain memilih target dari konteks yang sah (profile, friend, party, match, chat) atau report reference.
2. UI menampilkan target dan konteks yang akan dilaporkan untuk mencegah salah pilih.
3. Pemain memilih kategori dan dapat memberi penjelasan opsional dengan batas yang akan ditetapkan policy.
4. Sistem hanya melampirkan evidence yang tersedia secara sah dan relevan; user tidak dapat mengubah metadata server.
5. Server membuat case id opaque, mengirim receipt dan mencegah duplikasi melalui idempotency.
6. UI menampilkan status ringkas yang tidak membocorkan investigasi atau tindakan terhadap akun lain.

Jangan mendorong pemain mengumpulkan atau mengunggah data pribadi. Screenshot/video eksternal tidak otomatis dipercaya. Bukti chat/voice tidak boleh dikumpulkan di luar consent, retention, privacy dan legal policy. Voice recording/transcription tetap off by default sesuai Gate 2.3; tidak ada klaim bahwa percakapan voice direkam.

## 4. Evidence integrity & privacy

- Evidence provenance, source service, event time, integrity metadata dan access log dikelola server.
- Report payload tidak menerima arbitrary account ID, moderator role, sanction, result, timestamp atau evidence pointer sebagai fakta otoritatif dari client.
- Simpan hanya evidence minimum yang relevan; redaksi PII/secrets; enkripsi in transit/at rest dan kontrol akses ketat.
- Jangan menampilkan evidence, identitas pelapor, catatan moderator atau detail investigasi kepada pihak terlapor.
- Pelapor tidak dijanjikan hasil tertentu; report tidak menjadi sarana membalas dendam.
- Retention, deletion/legal hold, evidence export, consent, cross-region transfer dan data-subject request perlu policy/legal review.
- Jangan pernah mengirim chat/voice content atau report evidence di push notification.

## 5. Moderation case lifecycle

Canonical workflow:
`SUBMITTED → TRIAGED → UNDER_REVIEW → ACTIONED / NO_ACTION / NEEDS_MORE_CONTEXT → CLOSED`
State tambahan seperti `REOPENED` hanya melalui policy dan audit. Transisi ditentukan server, bukan UI.

Setiap case mencatat:
- opaque case reference;
- reporter/subject internal references dengan akses terbatas;
- category, timestamps dan source context;
- evidence manifest dan provenance;
- assigned queue/role;
- status, decision code dan policy version;
- action history, reviewer identity, timestamps dan reason code;
- appeal linkage bila ada.

Tidak ada akses moderator berbasis public player ID. Role-based access, least privilege, separation of duties, MFA untuk akses sensitif, audit tak dapat diubah dan review akses berkala wajib dirancang sebelum produksi.

## 6. Enforcement & proportionality

Kandidat tindakan (bukan hukuman yang sudah diputuskan):
- no action / educational notice;
- warning;
- communication restriction;
- matchmaking/party/social restriction;
- temporary suspension;
- permanent suspension untuk kasus berat setelah review dan prosedur banding yang sesuai.

Policy harus menentukan definisi pelanggaran, tingkat bukti, durasi, eskalasi, repeat-offense window, emergency containment, exception dan appeal eligibility. Tidak menetapkan angka, ambang laporan, skor otomatis, durasi atau hukuman default dalam Gate ini.

Automated detection boleh memberi risk signals dan memprioritaskan review, tetapi:
- jumlah report tidak membuktikan pelanggaran;
- client telemetry bukan bukti final;
- model/rule tidak boleh menjatuhkan permanent sanction sendiri;
- false positive, bias, evasion dan coordinated false reporting harus dipantau;
- tindakan otomatis terbatas, reversible, dan wajib ada review manusia sesuai risk.

## 7. Player notification & transparency

- Pelapor menerima receipt dan status umum: received, under review, closed; tanpa detail pribadi atau sanksi akun lain.
- Terlapor menerima pemberitahuan yang proporsional ketika ada tindakan yang memengaruhi aksesnya, dengan policy-safe reason code dan durasi jika boleh diungkap.
- Jangan mengungkap identitas pelapor, evidence sensitif, moderator, atau metode deteksi.
- Notifikasi hanya menginformasikan; tidak mengubah case, block atau sanction.
- Deep link wajib reauthorize session dan case ownership/permission.
- Notification payload minimal, tanpa chat/voice content, block reason atau bukti.

## 8. Appeals & review

- Pemain dapat mengajukan banding terhadap tindakan yang eligible melalui authenticated account.
- Appeal harus mengacu pada sanction/case reference server-side; tidak dapat memilih target atau mengganti keputusan sendiri.
- Tampilkan alasan ringkas yang aman, policy version dan tenggat hanya bila policy final.
- Appeal masuk antrean review yang independen dari keputusan awal sejauh kapasitas memungkinkan; reviewer tidak boleh mengubah audit history.
- Appeal dapat menghasilkan uphold, modify, reverse atau request-more-information sesuai policy.
- Emergency restriction dapat tetap berlaku selama appeal hanya bila policy risiko membenarkan, durasi dibatasi dan review dipercepat; tidak ada asumsi bahwa semua banding otomatis menangguhkan sanksi.
- Batas jumlah appeal, window, SLA, bukti tambahan, second appeal dan escalation path belum diputuskan.

## 9. UI contract — Gate 3.6 integration

Social Hub menambahkan entry point:
- Blocked Players: list, profile-safe details, unblock action;
- Report Player/Content: contextual target confirmation, category, optional explanation, submit receipt;
- Safety Center: report status milik sendiri, policy links dan appeal entry bila eligible;
- Appeal form: linked sanction, allowed reason/evidence, submission state.

Semua action menampilkan loading, pending, success, recoverable error, unauthorized, stale/conflict dan rate-limited states. UI tidak menampilkan internal IDs, reviewer identity, evidence restricted, block reason pihak lain atau hidden moderation signals.

## 10. Abuse prevention & operational safeguards

- Rate-limit report creation, appeal submission, block/unblock churn dan moderator queries; limit final ditentukan melalui abuse testing.
- Deteksi coordinated reporting, duplicate reports, retaliation, harassment through report text dan moderator account compromise.
- Rate limits tidak boleh menghalangi urgent safety escalation; jalur emergency perlu policy dan audit.
- Moderator access, evidence view/export, decision, override dan account search dicatat.
- Incident response untuk evidence leak, moderator compromise, wrongful sanction dan coordinated abuse harus punya runbook.
- Support/appeal staff tidak boleh meminta password, refresh token, payment token atau recovery secret.

## 11. API/service boundaries — proposal only

- Social Authority: block/unblock/list and interaction enforcement.
- Report Intake: create report and retrieve own receipt/status.
- Evidence Service: attach trusted evidence manifest, provenance, retention and access audit.
- Moderation Case Service: triage, assignment, decision and audit.
- Enforcement Authority: apply/revoke policy-approved restrictions and expose safe status to affected account.
- Appeal Service: submit/list own appeals and reviewer workflow.
- Notification Authority: safe event delivery only.

Candidate routes, not implementation:
- `GET /v1/me/blocks`
- `POST /v1/me/blocks`
- `DELETE /v1/me/blocks/{block_ref}`
- `POST /v1/reports`
- `GET /v1/me/reports`
- `GET /v1/me/reports/{report_ref}`
- `GET /v1/me/sanctions`
- `POST /v1/me/sanctions/{sanction_ref}/appeals`
- `GET /v1/me/appeals`
- `GET /v1/me/appeals/{appeal_ref}`

Moderator endpoints are internal-only, role-scoped and excluded from public client APIs. Every write derives principal from verified session, validates authorization, idempotency, current policy and audit context.

## 12. Acceptance scenarios — NOT RUN

- [ ] Block/unblock only affects authenticated owner's block list and is idempotent.
- [ ] Block effects are consistently enforced in search, friendship, party, chat, voice and invitations.
- [ ] Block/unblock does not revive revoked friendship/request/invitation.
- [ ] Active match roster is not silently modified by block UI.
- [ ] Report target/context is confirmed; client cannot forge authoritative evidence metadata.
- [ ] Duplicate report retry does not create duplicate case.
- [ ] Report status is visible only to authorized reporter; case/evidence details remain restricted.
- [ ] Single or coordinated reports do not automatically prove guilt or trigger permanent ban.
- [ ] Automated signals only prioritize or trigger policy-bounded reversible safety measures.
- [ ] Moderation transitions, evidence access and enforcement decisions are audited.
- [ ] Moderator permissions, separation of duties and access revocation are tested.
- [ ] Player receives safe, non-identifying notice when policy requires.
- [ ] Appeal is linked to the correct sanction, idempotent, authenticated and independently reviewable.
- [ ] Appeal outcome and sanction history are auditable; no client can overwrite decisions.
- [ ] Evidence retention/deletion, privacy redaction and breach response are tested.
- [ ] Report/appeal abuse controls do not block urgent safety workflows.
- [ ] Android block/report/appeal UX handles offline, session expiry, accessibility and small screens.
- [ ] Unity compilation, backend integration, security tests and Android device tests actually pass before release.

## 13. Open product/legal decisions

Report taxonomy and evidence policy; report/appeal limits and cooldowns; block semantics and list capacity; sanction definitions/durations; evidence thresholds; automated containment scope; moderator staffing and access; appeal SLA/eligibility/second review; retention/deletion/legal hold; privacy notice/consent; child-safety obligations and regional legal requirements; support escalation; localization and accessibility. No numerical thresholds or enforcement policy are invented.

## 14. Status and exit criteria

Gate 3.7 is policy/UX/service contract only. No block/report/appeal UI, moderation console, evidence store, automated detection, moderation backend, sanctions service, APIs, deployment, legal approval, Unity compile, Play Mode or Android validation is implemented or claimed.

Gate closes only after product/legal policies are approved, services and least-privilege moderator tooling are implemented, abuse/privacy/security controls are tested, appeals are operational, and Android client acceptance tests pass.

**Status akhir Gate 3.7:** dokumentasi dan rancangan kontrak saja — tidak ada fitur runtime yang diklaim selesai.


## Addendum — Support escalation and appeal boundary Gate 3.8

Support Center dapat membantu aksesibilitas, navigasi dan status appeal yang diizinkan, tetapi tidak menggantikan Appeal Authority, tidak mengungkap reporter/evidence/reviewer, dan tidak menghapus sanction. Appeal lifecycle, review, decision dan audit tetap dimiliki Moderation/Appeal Authority. Lihat `Docs/PLAYER_SUPPORT_CUSTOMER_SERVICE_ACCOUNT_APPEALS_DISPUTE_RESOLUTION_GATE_3_8.md`. Tidak ada support/appeal runtime yang dibuat.


## Addendum — Ranked integrity reports, review and appeals Gate 4.9

Player reports about AFK, abandonment, reconnect and match validity are signals routed to Match/Security/Moderation Authority. Reports alone do not prove misconduct. Evidence minimization, controlled access, audit, proportional decisions and appeal must apply; Support/Moderation cannot directly rewrite match result or rating. Lihat `Docs/RANKED_MATCH_INTEGRITY_DISCONNECT_PENALTIES_RECONNECT_AFK_FAIR_PLAY_GATE_4_9.md`. Tidak ada review/appeal runtime.


## Addendum — Spectator privacy, chat and recording Gate 5.3

Viewing access does not imply consent to recording, VOD, voice capture, transcription, chat or publication. Those capabilities remain off pending explicit event policy, consent/notice, privacy/legal review, copyright clearance, moderation, retention and deletion rules. Spectator roles cannot bypass block, privacy or moderation controls. No recording or moderation runtime is implemented.


## Addendum — Moderation and dispute review separation Gate 5.4

Tournament disputes and player moderation are related but distinct workflows. Tournament Authority resolves event/match/roster/advancement under event policy; Moderation Authority owns player sanctions and appeals. A referee or organizer cannot independently impose or remove platform sanctions. Evidence access is scoped, minimized and audited; reports/signals are not proof.


## Addendum — Tournament investigation and player protection Gate 5.5

Security investigation and player moderation are separate. Evidence is minimized, provenance-preserving, access-controlled and retained only under approved policy. Automated signals and report volume are not proof. Sanctions require Moderation Authority, proportionality, reasoned notice where safe and appeal. Voice recording/transcription remains off by default.
