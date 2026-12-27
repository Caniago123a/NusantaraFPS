# NusantaraFPS — Section 99: Wallet v2 Transport Security Boundary Audit

Tanggal: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`  
Target: Unity 6.3 LTS / Android  
Status: SECURITY DESIGN / REPOSITORY AUDIT. No runtime transport or backend is implemented.

## 1. Tujuan

Memastikan Wallet v2 hanya dapat diakses memakai credential sesi Nusantara yang diterbitkan server, bukan token provider Unity Authentication, ID publik pemain, request ID, atau data yang dikirim klien sebagai penentu pemilik akun.

## 2. Bukti repository yang diperiksa

- `Assets/Scripts/Player/PlayerGameSessionCredential.cs`: wrapper credential sesi Nusantara; `ToString()` melakukan redaksi. Properti `Value` tetap rahasia dan hanya boleh dibaca transport yang disetujui.
- `Assets/Scripts/Player/IPlayerGameSessionCredentialProvider.cs`: provider bertipe terpisah dari `IPlayerAccessTokenProvider`; belum ada implementasi issuer, storage, refresh atau revocation.
- `Assets/Scripts/Economy/DiamondWalletV2Contracts.cs`: DTO v2 terpisah; tidak memuat internal owner ID.
- `Docs/DIAMOND_WALLET_OPENAPI_V2_DRAFT.yaml`: skema bearer hanya untuk Nusantara game-session credential; format token, issuer, audience, expiry, refresh dan revocation belum ditetapkan.
- `Docs/WALLET_V1_V2_DTO_AUDIT_SECTION_98.md`: serializer/transport harus menolak properti tambahan sesuai `additionalProperties: false`.

## 3. Aturan transport wajib

1. **Fail closed:** bila provider tidak tersedia, mengembalikan null, gagal, atau credential kedaluwarsa/tidak valid, jangan kirim request protected dan jangan fallback ke UGS access token.
2. **Credential separation:** jangan mengubah `IPlayerAccessTokenProvider` menjadi provider sesi Nusantara. Exchange provider proof harus menjadi alur terpisah yang kelak disetujui backend.
3. **HTTPS only:** tolak URL non-HTTPS; host/base URL harus berasal dari konfigurasi environment yang disetujui, bukan input pemain atau nilai placeholder `.invalid`.
4. **No owner selector:** jangan kirim `accountId`, `game_account_id`, provider subject, atau owner ID di query/header/body. Server menentukan pengirim dari sesi tervalidasi.
5. **Secret hygiene:** jangan log credential, Authorization header, request/response body yang mengandung rahasia, atau memasukkannya ke analytics/crash report/PlayerPrefs/plaintext file.
6. **Bounded I/O:** tetapkan timeout, cancellation, batas ukuran respons, dan content type JSON sebelum transport diaktifkan. Cancellation tidak boleh mengubah transfer menjadi retry dengan request ID baru.
7. **Strict parsing:** parser v2 harus menolak properti JSON yang tidak dikenal, tipe salah, nilai integer overflow, response sukses tanpa field wajib, dan error envelope cacat. Jangan menganggap validator DTO setelah deserialisasi sudah cukup untuk menolak properti asing.
8. **Retry safety:** hanya retry transfer dengan requestId, payload, bucket dan Idempotency-Key identik. Jangan retry otomatis dengan payload yang dimodifikasi.
9. **Error privacy:** jangan tampilkan apakah akun privat, diblokir, atau dibatasi jika kontrak publik merangkum kondisi itu sebagai recipient unavailable. Jangan tampilkan raw exception atau respons server mentah.
10. **No client authority:** saldo, pemilik, debit/kredit, provenance, limit, cooldown, block/restriction, dan idempotency ledger ditentukan atomik oleh backend.

## 4. Matriks credential

| Material | Boleh untuk Wallet v2? | Ketentuan |
|---|---:|---|
| Unity Authentication access token | Tidak | Hanya provider verification/exchange pada boundary yang disetujui. |
| Nusantara game-session credential | Ya, setelah issuer disetujui | Bearer rahasia, HTTPS, scope/audience tepat, expiry/revocation server-authoritative. |
| Public Player ID | Tidak | Hanya lookup penerima dalam body transfer; bukan autentikasi atau owner selector. |
| requestId / Idempotency-Key | Tidak | Idempotensi saja; bukan autentikasi atau bukti kepemilikan. |
| game_account_id | Tidak dari klien | Identitas internal server-side saja. |

## 5. Risiko yang belum dapat ditutup

- Belum ada kontrak exchange provider proof, issuer/verifier, audience, token encoding, expiry, refresh rotation, revocation, atau session binding.
- Belum ada implementasi secure Android storage.
- Belum ada host environment, sertifikat/pinning policy, HTTP transport, parser strict, atau konfigurasi secret redaction yang dapat diuji.
- OpenAPI v2 masih draft dan endpoint placeholder bukan alamat layanan.
- Tidak ada backend/staging sehingga otorisasi, replay, rate limit, privacy anti-enumeration, dan atomic ledger belum dapat diuji.

## 6. Keputusan Section 99

- Jangan membuat transport HTTP yang berpura-pura siap produksi, token dummy, endpoint palsu, atau fallback UGS.
- Pertahankan kontrak credential typed Section 94 dan DTO terpisah Section 98.
- Wallet v2 tetap **DESIGN ONLY / NOT WIRED** sampai issuer/session contract, secure storage, OpenAPI final, environment, dan backend tersedia.
- Sebelum fitur transfer diaktifkan, wajib ada pengujian negatif: missing/expired/revoked credential, wrong audience, HTTP URL, extra JSON property, response malformed, cancellation, timeout, replay identik, dan requestId dipakai ulang dengan payload berbeda.

## 7. Invarian ekonomi

Kedua sumber diamond `TopUp` dan `TournamentReward` tetap dapat ditransfer antarpemain dengan provenance sumber dipertahankan pada ledger. Match biasa tidak memberikan diamond. Section ini tidak mengubah harga TopUp, aturan hadiah turnamen, saldo, atau hak transfer.

## 8. Verifikasi dan non-claims

File kontrak dan dokumen terkait dibaca dari branch saat audit. Section ini menambahkan dokumentasi batas keamanan; tidak menambahkan implementasi transport. Unity compilation, EditMode tests, Android secure storage, HTTPS, backend issuer, staging, replay protection, dan transaksi online **BELUM DIJALANKAN / BELUM TERVERIFIKASI**.
