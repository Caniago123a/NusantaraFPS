# NusantaraFPS — Tournament Integrity & Prize Protection Gate 0.9

**Tanggal:** 27 Desember 2026  
**Branch:** feature/faksi-skenario-nusantara  
**Status:** provider-agnostic product/security design only. No live tournament service, paid registration, bracket engine, payment collection, diamond award automation, or tournament operations console is implemented.

## 1. Tujuan dan keputusan produk yang dipertahankan

Gate ini mengatur turnamen agar pendaftaran, roster, bracket, hasil, peringkat, MVP, masa sanggah, dan hadiah dapat diaudit serta tidak dapat dimanipulasi klien.

Keputusan/rancangan proyek yang dipertahankan:
- Turnamen Reguler: target pertandingan 5v5; rencana biaya partisipasi Rp5.000 per pemain.
- Guild War: roster utama 5 pemain; rencana biaya Rp25.000 per guild/tim; ketua/captain mengonfirmasi roster.
- Satu pemain tidak boleh terdaftar pada dua guild dalam turnamen Guild War yang sama.
- Hadiah podium juara 1, 2, dan 3 berupa Diamond Turnamen, bukan uang tunai.
- Jumlah hadiah diamond setiap podium harus diumumkan secara eksplisit sebelum pendaftaran dibuka.
- Anggaran hadiah dialokasikan operator; hadiah bukan janji pembagian otomatis uang pendaftaran.
- Hadiah baru dikreditkan setelah hasil diverifikasi dan masa sanggah berakhir.
- Match biasa tidak memberikan diamond.
- Purchased/TopUp dan TournamentPrize disimpan terpisah untuk provenance, tetapi keduanya dapat ditransfer antarpemain. Transfer tidak mengubah bucket asal.
- Tidak ada taruhan antarpemain, taruhan pihak ketiga, cash-out, atau penukaran diamond menjadi uang.

**Penting:** biaya masuk Rp5.000/pemain dan Rp25.000/guild adalah rencana produk terdokumentasi, bukan fitur aktif atau izin untuk memungut pembayaran. Jangan mengaktifkannya sebelum review kebijakan platform, penyedia pembayaran, dan hukum Indonesia selesai.

## 2. Trust boundary dan sumber kebenaran

- Tournament service tepercaya memiliki turnamen, versi aturan, jadwal, kapasitas, pendaftaran, eligibility, roster, bracket, hasil seri, klasemen, masa sanggah, keputusan sengketa, dan instruksi award.
- Identity/session service membuktikan identitas akun; room/join code, nama tampilan, tag, dan client Player ID bukan bukti kepemilikan akun.
- Match authority Gate 0.8 memasok hasil pertandingan final yang terverifikasi, roster snapshot, participant records, ruleset, dan finalization ID.
- Wallet service sendiri yang mengkreditkan diamond melalui ledger atomik. Tournament service tidak boleh mengubah saldo secara langsung.
- Klien hanya mengirim intent pendaftaran, konfirmasi roster, kesiapan, dan laporan/sanggahan; klien tidak menentukan kelayakan, bracket, pemenang, MVP, placement, atau jumlah hadiah.
- Admin/operator menggunakan role-based access, step-up authentication untuk tindakan sensitif, alasan wajib, audit trail, dan pemisahan tugas untuk persetujuan award/koreksi.

## 3. Status lifecycle turnamen

State server-authoritative:
- DRAFT: konfigurasi internal belum dipublikasikan.
- PUBLISHED: informasi, syarat, jadwal, format, dan hadiah diumumkan; pendaftaran belum tentu terbuka.
- REGISTRATION_OPEN: pendaftaran menerima peserta yang memenuhi syarat.
- REGISTRATION_CLOSED: pendaftaran berhenti; eligibility dan roster sedang difinalisasi.
- ROSTER_LOCKED: roster peserta/tim dikunci pada versi tertentu.
- BRACKET_PUBLISHED: bracket dan jadwal final dipublikasikan.
- IN_PROGRESS: pertandingan berlangsung.
- COMPLETED_PENDING_REVIEW: semua hasil yang diperlukan tersedia, masa sanggah berjalan.
- DISPUTED: hasil/kelayakan/administrasi tertentu ditahan untuk pemeriksaan.
- FINALIZED: placement dan award telah disahkan secara final.
- SETTLEMENT_PENDING: instruksi award valid menunggu konfirmasi wallet.
- SETTLED: seluruh award yang diwajibkan telah dikonfirmasi atau ditangani melalui exception workflow yang diaudit.
- CANCELLED: turnamen dibatalkan dengan kebijakan refund/komunikasi yang telah diumumkan.

Semua transisi memiliki version, actor/service, UTC server timestamp, alasan, dan idempotency. Tidak ada lompatan status yang hanya ditentukan klien. Perubahan setelah publikasi harus membuat revisi aturan yang terlihat dan tidak boleh merugikan peserta secara retroaktif; jika perubahan material diperlukan, hentikan pendaftaran atau batalkan sesuai kebijakan yang diumumkan.

## 4. Publikasi aturan sebelum pendaftaran

Setiap turnamen harus menerbitkan snapshot aturan berversi yang mencakup:
- ID, nama, jenis (Reguler atau Guild War), mode, map pool, format pertandingan, ukuran tim, kapasitas, jadwal, zona waktu, dan versi ruleset.
- Syarat akun, batas usia/region jika relevan, larangan akun ganda, status sanksi, dan eligibility lainnya setelah ditinjau.
- Metode pendaftaran, roster/captain, deadline, substitusi, no-show, disconnect, keterlambatan, dan pembatalan.
- Struktur bracket, seed, metode penentuan seed, tie-breaker, walkover, best-of, dan aturan pertandingan ulang.
- Hadiah setiap placement dalam integer diamond, bucket TournamentPrize, syarat penerima, waktu distribusi, dan masa sanggah.
- Kriteria MVP yang objektif dan diumumkan sebelum turnamen; bila belum ditetapkan, jangan tampilkan atau berikan MVP.
- Kebijakan biaya/refund jika pembayaran diaktifkan secara sah, biaya layanan, pembatalan, sengketa, dan kanal dukungan.
- Kebijakan anti-cheat, bukti, diskualifikasi, sanksi, banding, dan privasi.
- Operator/pihak penyelenggara dan kanal pengumuman resmi.

Tidak boleh ada hadiah, biaya, kriteria MVP, atau aturan tie-breaker yang baru diumumkan setelah hasil diketahui.

## 5. Pendaftaran dan eligibility

- Semua pendaftaran terikat pada internal `game_account_id` dari sesi yang diverifikasi.
- Terapkan unique constraint untuk satu pendaftaran per akun per turnamen sesuai jenis turnamen.
- Validasi status akun, sanksi/eligibility, batas roster, dan aturan satu guild per pemain pada Guild War.
- Captain hanya dapat mengelola roster guild yang secara server telah mengakui kewenangannya; nama guild/captain dari klien tidak memberi hak admin.
- Konfirmasi anggota roster harus berasal dari akun anggota masing-masing atau mekanisme persetujuan yang disetujui; captain tidak boleh diam-diam mendaftarkan akun orang lain.
- Satu akun tidak boleh menempati lebih dari satu slot pada turnamen yang sama.
- Perubahan roster sebelum lock memerlukan persetujuan sesuai aturan; setelah lock, perubahan hanya melalui exception policy, dengan versi baru, jejak audit, dan publikasi kepada pihak terdampak.
- Reconnect atau login ulang tidak membuat pendaftaran baru.
- Kegagalan pembayaran/pendaftaran tidak boleh menampilkan status peserta terkonfirmasi.

## 6. Format dan bracket integrity

- Bracket dibuat oleh layanan tepercaya dari roster eligible yang sudah dikunci.
- Seed, bye, pairing, dan tie-breaker menggunakan algoritme deterministik berversi dengan input snapshot yang disimpan.
- Simpan bracket revision, seed source, generated-at UTC, dan alasan setiap perubahan.
- Hindari manipulasi pairing oleh admin tunggal; perubahan manual memerlukan alasan, otorisasi tambahan, dan audit.
- Pertandingan hanya dapat dijadwalkan untuk peserta yang ada pada roster locked snapshot.
- Satu participant/team tidak boleh bermain pada dua pertandingan yang saling tumpang tindih dalam bracket yang sama.
- Hasil seri, disconnect, no-show, walkover, remake, dan pertandingan ulang mengikuti kebijakan yang telah diumumkan; tidak boleh diputuskan ad hoc setelah hasil diketahui.
- Perubahan bracket akibat koreksi harus mempertahankan versi lama dan catatan koreksi.

## 7. Hasil, placement, dan MVP

- Hasil pertandingan diterima hanya dari match authority Gate 0.8 dengan finalization ID unik dan roster version yang cocok.
- Tournament service memverifikasi tournament ID, round, match ID, participant membership, team, lifecycle FINALIZED, ruleset version, dan tidak adanya duplikasi.
- Hasil client/admin yang tidak didukung bukti otoritatif tidak boleh mengubah bracket.
- Placement diturunkan dari bracket dan hasil final, bukan input manual bebas.
- MVP hanya dapat ditetapkan menggunakan metrik dan bobot yang telah dipublikasikan, data pertandingan final, serta aturan tie-breaker yang ditetapkan sebelumnya.
- Jangan membuat skor MVP atau bobot statistik yang belum disetujui. Jika data tidak cukup atau ada sengketa, tahan MVP sampai review atau nyatakan tidak diberikan sesuai aturan.
- Koreksi hasil mempertahankan record asli, membuat correction event, menghitung ulang downstream state secara idempotent, dan mencatat dampak ke peserta.

## 8. Masa sanggah dan sengketa

- Setiap hasil sementara menampilkan waktu mulai dan akhir masa sanggah menurut UTC serta aturan zona waktu yang mudah dipahami peserta.
- Durasi masa sanggah belum diputuskan; tidak boleh mengarang durasi atau menutupnya diam-diam.
- Sanggahan harus mengacu ke turnamen/match/participant/event yang relevan, alasan terstruktur, dan bukti yang diperbolehkan.
- Batasi spam dan penyalahgunaan tanpa menghalangi laporan sah; simpan waktu penerimaan dan status.
- Reviewer tidak boleh menjadi satu-satunya pihak yang mengesahkan sengketa yang melibatkan dirinya.
- Status DISPUTED menahan placement/award terkait sampai keputusan final; jangan membayar sebagian secara spekulatif jika berisiko menghasilkan pembayaran ganda.
- Keputusan menyimpan reviewer, alasan, bukti yang diakses, waktu, hasil, dan jalur banding.
- Berikan pemberitahuan kepada pihak terdampak tanpa membocorkan data pribadi atau bukti rahasia pihak lain.

## 9. Diamond prize settlement

Tournament service menghasilkan award instruction yang ditandatangani atau diautentikasi antarlayanan, berisi:
- unique `awardId` dan idempotency key;
- tournament ID dan finalization/revision ID;
- internal recipient account reference yang berasal dari roster/identity mapping tepercaya;
- placement/MVP award type yang sah;
- integer diamond amount;
- bucket yang wajib `TournamentPrize`;
- published prize-policy version, approval reference, dan UTC timestamp.

Wallet service wajib:
1. Memverifikasi sumber layanan, signature/authentication, award eligibility, tournament final state, dan award ID.
2. Menolak award duplikat, replay, amount negatif/nol bila tidak diizinkan kebijakan, penerima tidak valid, dan policy version yang tidak cocok.
3. Mencatat credit pada bucket TournamentPrize dengan ledger immutable.
4. Menggunakan transaksi atomik dan idempotency agar retry tidak menggandakan saldo.
5. Mengembalikan receipt/status yang dapat diverifikasi tournament service.
6. Menyimpan provenance tournament/placement/award ID.
7. Menangani reversal hanya melalui compensating entry yang diaudit, bukan menghapus ledger.

Tournament service tidak dapat mengirim award ke akun berdasarkan player ID dari klien, tidak dapat mengkredit Purchased/TopUp bucket, dan tidak dapat memodifikasi saldo secara langsung. Setelah award masuk TournamentPrize, aturan transfer diamond proyek tetap berlaku: bucket itu dapat ditransfer antarpemain dengan provenance dipertahankan.

## 10. Biaya masuk dan kepatuhan

- Biaya partisipasi yang tercatat adalah rencana produk, bukan fitur aktif: Reguler Rp5.000 per pemain dan Guild War Rp25.000 per guild/tim.
- Pembayaran entry fee adalah alur berbeda dari TopUp diamond. Jangan menggunakan QRIS atau metode lain sebagai jalan pintas sebelum legal/platform review.
- Jangan membuka paid registration, menerima dana, atau menjanjikan hadiah sebelum pemeriksaan tertulis atas kebijakan Google Play terkait contests/tournaments/real-money gambling/game loyalty, ketentuan payment provider, dan hukum Indonesia yang berlaku.
- Bila model tidak diizinkan atau belum jelas, gunakan hanya turnamen gratis tanpa pembayaran dan tanpa hadiah bernilai ekonomi sampai keputusan legal/platform tersedia.
- Jika pembayaran kelak disetujui, payment service terpisah yang menangani otorisasi, settlement, refund, pending/canceled/chargeback, rekonsiliasi, dan bukti transaksi. Tournament service hanya menerima status pembayaran terverifikasi.
- Jangan menganggap uang pendaftaran otomatis menjadi sumber hadiah; anggaran hadiah operator harus terpisah dan dipublikasikan.
- Tidak ada cash-out, taruhan, atau hadiah uang tunai dalam rancangan ini.

## 11. Admin, audit, fraud, dan privasi

- Role terpisah: tournament operator, bracket manager, match reviewer, dispute reviewer, prize approver, finance/reconciliation, support read-only.
- Tindakan sensitif memakai least privilege, step-up authentication, alasan wajib, dan dual approval sesuai risk policy.
- Log perubahan aturan, roster, bracket, hasil, dispute, placement, MVP, award, refund, dan reversal secara append-only.
- Pantau akun ganda, collusion, boosting, match fixing, pola pendaftaran/withdrawal, dan transaksi hadiah tidak biasa; sinyal tidak otomatis bukti.
- Terapkan review manual dan jalur banding; hindari sanksi permanen otomatis dari satu heuristik.
- Lindungi token, email, nomor telepon, bukti recovery, dan data pembayaran; jangan tampilkan di leaderboard atau metadata turnamen.
- Tetapkan retensi bukti, akses, penghapusan, dan pelaporan insiden sebelum live.

## 12. Required acceptance tests

1. Akun tanpa sesi terverifikasi tidak dapat mendaftar atau mengelola roster.
2. Satu akun tidak dapat mendaftar dua kali atau menempati dua slot turnamen yang sama.
3. Guild War menolak pemain yang terdaftar pada dua guild dalam turnamen yang sama.
4. Captain tidak dapat mengubah roster tanpa otorisasi dan persetujuan yang diwajibkan.
5. Roster yang telah dikunci tidak berubah melalui request klien atau admin tanpa exception workflow.
6. Aturan, hadiah, biaya, map, format, dan masa sanggah yang dipublikasikan memiliki versi dan snapshot.
7. Bracket/seed dapat direproduksi dari snapshot dan versi algoritme; perubahan meninggalkan audit trail.
8. Bracket menolak peserta yang tidak ada pada roster locked snapshot.
9. Hasil palsu dari klien/admin ditolak; hasil match harus berasal dari match authority Gate 0.8.
10. Hasil match yang sama tidak dapat dipakai untuk dua round/award yang tidak sah.
11. Hasil seri, no-show, disconnect, walkover, remake, dan dispute mengikuti policy version yang diumumkan.
12. Placement diturunkan dari hasil final; client tidak dapat memilih juara.
13. MVP tidak diberikan bila kriteria belum dipublikasikan atau data tidak memadai.
14. Dispute menahan award terkait; keputusan dan banding dapat diaudit.
15. Award hanya dikirim setelah turnamen FINALIZED dan masa sanggah selesai.
16. Wallet menolak signature/service yang tidak sah, recipient spoofing, amount tampering, wrong bucket, stale policy, dan award replay.
17. Retry/parallel award request tidak menggandakan credit; ledger bucket adalah TournamentPrize.
18. Ordinary match tidak menghasilkan diamond; transfer Purchased dan TournamentPrize tetap berjalan pada aturan wallet terpisah.
19. Tournament service tidak dapat mengubah wallet secara langsung atau mengirim award ke Purchased bucket.
20. Biaya entry tidak dapat dibuka sebelum legal/platform approval; pembayaran pending/canceled/refunded tidak dianggap lunas.
21. Koreksi/reversal tidak menghapus catatan asli dan tidak menggandakan placement atau award.
22. Admin permission, dual approval, audit logs, privacy, retention, and appeal controls pass security review.
23. Outage pada match authority, tournament service, atau wallet tidak menghasilkan pemenang/hadiah buatan.

Semua pengujian memakai akun sintetis dan sandbox; tidak memakai uang sungguhan atau pemain live.

## 13. Release status and next gate

- [x] Tournament lifecycle, rules publication, registration, eligibility, roster, bracket, result, MVP, dispute, and prize settlement contracts specified.
- [x] Existing proposed entry fees and prize policy boundaries preserved without treating them as live/approved payment flows.
- [x] Tournament prize is separated from wallet credit and uses TournamentPrize provenance.
- [ ] Tournament provider/service/database/API implemented — not done.
- [ ] Registration, roster confirmation, bracket UI/admin console — not done.
- [ ] Match authority integration and dispute tooling — not done.
- [ ] Wallet award endpoint and ledger settlement — not done.
- [ ] Google Play/payment/legal/privacy review — not done.
- [ ] Synthetic end-to-end, replay, concurrency, dispute, and outage tests — not run.
- [ ] Unity compile, Play Mode, Android build, and live tournament tests — not run.

Gate 0.9 is a design and acceptance contract only. It does not activate paid tournaments, payment collection, bracket operation, automated prizes, or production services.
