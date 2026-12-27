# NusantaraFPS — Section 100: Wallet v2 Schema Bounds and Validation Alignment

Tanggal: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`  
Status: CONTRACT ALIGNMENT / SOURCE TESTS ADDED; UNITY EXECUTION NOT RUN.

## 1. Temuan

Audit Section 98–99 menemukan beberapa batas panjang yang sudah diterapkan sebagian di C# tetapi belum dinyatakan lengkap pada OpenAPI v2 draft, serta Public Player ID belum memiliki batas maksimum bersama.

## 2. Perubahan kontrak

Batas berikut kini diselaraskan pada DTO C# dan OpenAPI:
- `revision`: 1–256 karakter.
- `recipientPublicPlayerId`: 1–128 karakter.
- `transactionId`: 1–256 karakter.
- `requestId`: tetap 1–128 karakter.
- `message`: maksimum 256 karakter bila disediakan.

Validator C# menolak recipient ID dan revision yang melewati batas, serta transaction ID yang kosong atau melebihi 256 karakter. Tes sumber menambahkan kasus batas berlebih.

## 3. Batas ketat JSON

OpenAPI tetap menggunakan `additionalProperties: false` untuk objek wire. Ini adalah aturan kontrak server/parser, bukan bukti bahwa Unity JsonUtility atau serializer tertentu menolak properti asing. Belum ada serializer Wallet v2 yang dipilih atau diimplementasikan, sehingga Section 100 tidak mengklaim strict JSON parsing runtime telah tersedia.

Sebelum transport dipilih, penerimaan JSON harus diuji untuk:
- properti asing pada root dan nested object;
- field wajib hilang atau null;
- tipe salah (string untuk integer/bool, angka pecahan untuk int64);
- integer overflow dan angka negatif;
- duplikasi nama properti JSON;
- payload kosong, terlalu besar, atau content type salah;
- respons sukses yang tidak sesuai schema dan error code tak dikenal.

## 4. Kompatibilitas

V1, model historis, model domain/ledger, dan v2 tetap terpisah. Tidak ada konversi otomatis, dual-accept, perubahan saldo, atau runtime transport. Batas Public Player ID 128 karakter adalah keputusan kontrak draft v2 baru dan perlu disetujui bersama backend sebelum API final.

## 5. Invarian ekonomi

TopUp dan TournamentReward tetap dapat ditransfer antarpemain dengan provenance terpisah. Match biasa tidak memberikan diamond. Tidak ada perubahan harga, saldo, hadiah, atau hak transfer.

## 6. Verifikasi dan non-claims

Perubahan file dan tes sumber ditambahkan ke repository dan akan dibaca ulang. Unity compilation, NUnit/EditMode execution, OpenAPI linting, serializer behavior, backend contract tests, staging, dan Android testing **BELUM DIJALANKAN / BELUM TERVERIFIKASI**.
