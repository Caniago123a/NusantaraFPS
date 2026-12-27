# NusantaraFPS — Backend Identity Technical Verification (Gate 0.4)

**Tanggal pemeriksaan:** 27 Desember 2026  
**Branch:** feature/faksi-skenario-nusantara  
**Status:** verifikasi dokumentasi resmi selesai; belum ada provider dipilih, sandbox dibuat, kode adapter ditulis, atau tes runtime dijalankan.

## 1. Ringkasan hasil

Gate 0.4 memeriksa mekanisme identity server-side untuk dua kandidat yang sudah ada di shortlist: UGS Authentication dan PlayFab.

Temuan utama:
- **UGS Authentication:** dokumentasi resmi menjelaskan ID token JWT, JWKS endpoint, signature verification, dan claim validation. Ini memberi jalur teknis yang konkret bagi backend eksternal untuk memverifikasi pemanggil UGS.
- **PlayFab:** menyediakan Server API AuthenticateSessionTicket untuk memvalidasi session ticket client. Endpoint tersebut memerlukan Title Secret Key di header X-SecretKey, sehingga pemanggilan harus dilakukan hanya dari trusted backend. Respons dapat mengandung PII.
- **PlayFab Evaluation Mode:** dokumentasi resmi menyatakan batas 1.000 lifetime unique player accounts per title. Multiplayer Servers tidak tersedia di Evaluation Mode dan memerlukan usage-based billing.
- **UGS account continuity:** proyek NusantaraFPS saat ini menggunakan anonymous UGS sign-in. Unity memperingatkan anonymous account tidak dapat dipulihkan jika tidak ditautkan dan session token hilang. Jangan melakukan migrasi atau menghapus jalur lama sebelum recovery/linking terbukti.

Hasil ini mendukung UGS Authentication + relational backend sebagai kandidat POC pertama yang paling sedikit mengganggu integrasi yang sudah ada. Ini bukan keputusan final provider atau bukti POC berhasil.

## 2. UGS Authentication — metode verifikasi resmi

Dokumentasi Unity Services Web APIs menjelaskan:
- Authentication ID token adalah JWT yang memuat klaim termasuk PlayerId.
- JWKS resmi tersedia di https://player-auth.services.api.unity.com/.well-known/jwks.json.
- Backend mengambil JWKS dan memverifikasi signature token menggunakan public key yang sesuai.
- JWKS sebaiknya diperbarui berkala; dokumentasi menyarankan refresh sekitar setiap 8 jam dan refresh ulang bila key ID tidak ditemukan.
- Klaim wajib yang dijelaskan dokumentasi meliputi exp dan nbf.
- Klaim tambahan yang perlu divalidasi bila tersedia meliputi sub, project_id, jti, dan iss.
- Expected issuer yang didokumentasikan adalah https://player-auth.services.api.unity.com.
- Token ID berlaku sekitar satu jam; client SDK mengelola refresh melalui session lifecycle.

Implikasi untuk NusantaraFPS:
1. Concrete backend verifier dapat menggunakan library JWT/JWKS standar yang terpelihara; jangan sekadar decode JWT.
2. Verifikasi signature, algoritma yang diizinkan, exp, nbf, issuer, dan project_id sesuai environment proyek.
3. Ambil subject/PlayerId dari token yang sudah diverifikasi, bukan dari request body.
4. Ikat verifier ke Unity Project ID dan environment yang diizinkan.
5. Cache JWKS dengan rotasi key yang aman; jangan mengambil JWKS pada setiap request.
6. Jangan log token mentah atau header Authorization.
7. Gunakan HTTPS dan rate limits.
8. Jangan membuat atau menerima internal game_account_id dari client.

Rujukan:
- https://docs.unity.com/en-us/services-web-apis/client-auth
- https://docs.unity.com/en-us/authentication/how-authentication-works
- https://docs.unity.com/en-us/authentication/use-anon-sign-in

## 3. UGS anonymous identity — batas pemulihan

Unity menjelaskan anonymous sign-in sebagai guest sign-in. Jika session token hilang dan account belum ditautkan ke identity provider yang dapat dipulihkan, account tersebut tidak dapat dipulihkan setelah uninstall/reinstall atau perpindahan perangkat.

Konsekuensi:
- UGS PlayerId bukan bukti bahwa akun guest dapat dipulihkan lintas perangkat.
- Jangan menjanjikan account recovery sebelum linking/login portable benar-benar dibuat dan diuji.
- Jangan mengubah identity existing atau mengganti provider sebelum rencana linking, recovery, dan account continuity diuji dengan synthetic accounts.
- Jangan membuat account baru otomatis ketika backend mengalami timeout; retry harus idempotent.

Rujukan:
- https://docs.unity.com/en-us/authentication/use-anon-sign-in
- https://docs.unity.com/en-us/authentication/anonymous-auth-and-linking

## 4. PlayFab — metode verifikasi dan batas Evaluation

Dokumentasi resmi PlayFab Server API AuthenticateSessionTicket:
- Endpoint memvalidasi session ticket yang diterbitkan Client Login API.
- Server request memerlukan X-SecretKey (Title Secret Key).
- Ticket dikirim dalam request body.
- Respons sukses berisi informasi account pengguna dan dapat memuat PII.

Implikasi:
1. Hanya trusted backend yang boleh memanggil AuthenticateSessionTicket.
2. Title Secret Key tidak boleh berada di APK, Unity assets, repository, log, atau chat.
3. Simpan hanya identifier minimum yang diperlukan dari hasil validasi.
4. Jangan menyimpan seluruh UserInfo response tanpa kebutuhan dan kebijakan retensi yang disetujui.
5. Validasi response/error dan perlakukan timeout/provider outage sebagai gagal tertutup.

PlayFab Evaluation Mode:
- Batas 1.000 lifetime unique player accounts per title.
- Multiplayer Servers tidak tersedia pada Evaluation Mode.
- Mengaktifkan usage-based billing diperlukan untuk fitur dan kapasitas berbayar, termasuk Multiplayer Servers.

Implikasi biaya:
- PlayFab masih dapat dievaluasi untuk alur identity terbatas sesuai Evaluation limits.
- Evaluation tidak membuktikan biaya atau latency server dedicated 5v5.
- Karena proyek tidak memiliki anggaran server saat ini, jangan aktifkan billing atau MPS hanya untuk melanjutkan Gate 0.4.

Rujukan:
- https://learn.microsoft.com/en-us/rest/api/playfab/server/authentication/authenticate-session-ticket
- https://learn.microsoft.com/en-us/xbox/playfab/pricing/development-mode

## 5. Perbandingan teknis sementara

| Kriteria | UGS Auth + relational backend | PlayFab |
|---|---|---|
| Integrasi identity existing | Paling kecil; proyek sudah memakai UGS anonymous sign-in | Perlu akun PlayFab dan strategi link/migrasi terpisah |
| Verifikasi server | JWT + JWKS resmi Unity; backend perlu implementasi verifier yang benar | Server API AuthenticateSessionTicket memakai Title Secret Key |
| Secret privileged | Secret database/backend hanya server-side | Title Secret Key hanya server-side |
| Account recovery | Anonymous belum portable tanpa linking | Perlu memilih dan menguji login provider/linking PlayFab |
| POC tanpa billing | Bisa diteliti tanpa membuat project baru; batas layanan tetap perlu dicek | Evaluation tersedia dengan batas 1.000 akun; MPS tidak tersedia |
| Dedicated 5v5 server | Harus memilih host dedicated terpisah | MPS tersedia di luar Evaluation dan memerlukan billing |
| Risiko utama | Implementasi verifier dan database transaksional menjadi tanggung jawab proyek | Migrasi identity, biaya MPS, dan regional latency |

## 6. Rekomendasi langkah berikut

**Kandidat pertama untuk POC identity:** pertahankan UGS Authentication dan uji trusted backend kecil dengan synthetic accounts. Jangan menambah Cloud Code C# Modules atau paket baru sebelum Unity 6.3 compatibility diverifikasi dari dokumentasi paket dan resolved dependency.

Tahap POC berikutnya:
1. Konfirmasi Unity Editor 6.3 LTS dan versi resolved package dari project yang benar-benar dibuka. Repository branch saat audit tidak memiliki Packages/packages-lock.json, sehingga resolved package belum dapat dibuktikan dari Git.
2. Rancang verifier server-side dengan JWKS, issuer, project_id, exp, dan nbf checks.
3. Siapkan dua synthetic identities hanya jika sandbox dapat dibuat tanpa biaya dan tanpa billing commitment.
4. Uji token valid, token expired, signature invalid, wrong issuer, wrong project_id, wrong environment, missing token, concurrent first sign-in, dan retry.
5. Pastikan account mapping konsisten dan tidak ada duplikasi.
6. Catat latency dari Indonesia dan seluruh kebutuhan biaya sebelum memilih host database/API.
7. Pertahankan PlayFab sebagai kandidat pembanding; jangan mengaktifkan MPS/billing untuk POC identity.

## 7. Keputusan dan batas

- [x] Metode verifikasi UGS ID token dan JWKS ditemukan pada dokumentasi resmi.
- [x] Endpoint PlayFab server-side session-ticket validation ditemukan.
- [x] Batas Evaluation Mode PlayFab dan ketidaktersediaan MPS dalam mode tersebut dicatat.
- [x] Risiko UGS anonymous account recovery ditegaskan kembali.
- [ ] Implementasi verifier — belum dibuat.
- [ ] Provider/sandbox project — belum dibuat.
- [ ] Synthetic account test — belum dijalankan.
- [ ] Database/API deploy — belum dilakukan.
- [ ] Unity compile, Play Mode, Android test — belum dilakukan.
- [ ] Provider final — belum dipilih.

Gate 0.4 selesai sebagai verifikasi dokumentasi. Tidak ada akun pemain, identitas, wallet, diamond, pembayaran, secret, atau konfigurasi provider yang dibuat atau diubah.
