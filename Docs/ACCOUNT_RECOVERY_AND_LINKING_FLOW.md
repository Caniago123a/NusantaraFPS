# NusantaraFPS account linking and recovery flow

**Status:** UX and backend specification only. No account-linking buttons, recovery screens, email delivery, social provider, or recovery endpoint currently exists.

## Before linking

Show a clear warning to guest players:

> Akun tamu dapat sulit dipulihkan jika data aplikasi dihapus atau perangkat diganti. Hubungkan metode pemulihan yang tersedia agar progres dan akunmu tetap bisa diakses.

Do not imply that guest accounts are recoverable unless the selected provider explicitly supports it.

## Link an identity

1. Player opens Account > Secure Account.
2. App requests linking through a supported provider SDK.
3. Provider completes its own authentication/verification UI.
4. Backend verifies the provider credential and checks whether that identity is already linked.
5. If unused, backend links it to the current game account in a transaction.
6. App refreshes account status from the backend and confirms success.

If the identity is already linked to another game account, reject the automatic link and direct the player to account support. Do not move or merge balances automatically.

## Sign in on a new device

1. Player chooses the previously linked provider.
2. Provider authenticates the player.
3. Backend verifies the credential and resolves the existing game account.
4. App loads profile and wallet snapshots from the backend.
5. App does not create a second wallet if an account is found.

## Lost access and disputes

- Provide a support process that asks only for information necessary to verify ownership.
- Never ask a player to send passwords, one-time codes, or bearer tokens to support.
- Do not restore wallet balances based only on screenshots or a display name.
- Record recovery actions in a protected audit log.
- Require additional review before changing the identity links of an account with purchased or transferable diamonds.
- Establish a documented process for compromised accounts, chargebacks, mistaken links, and duplicate accounts.

## UI states to design

- Guest account — recovery method not linked.
- Linking in progress.
- Link successful.
- Provider cancelled.
- Provider already linked to another account.
- Network/service unavailable.
- Recovery required / support review.
- Signed in on a new device.

## Release checklist

- [ ] Provider and supported linking methods selected.
- [ ] Provider token verification implemented on trusted backend.
- [ ] Duplicate-link and account-merge protections tested.
- [ ] Recovery tested after reinstall and on a second device.
- [ ] Wallet ownership remains unchanged after linking/recovery.
- [ ] Privacy policy, support, and account deletion process published.
- [ ] Google Play and applicable Indonesian privacy/legal requirements reviewed.

Do not enable paid purchases or transferable tournament prizes until account recovery has been tested end-to-end.


## Kontrak teknis lanjutan

`Docs/ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md` menetapkan bahwa linking harus menggunakan challenge acak sekali pakai yang terikat ke akun/sesi, token diverifikasi server-side, dan identity yang sudah dimiliki akun lain tidak boleh dipindah atau digabung otomatis. Login perangkat baru harus memetakan identity provider ke internal game account yang sama. Recovery tanpa bukti cukup tidak boleh mengambil alih akun. Dokumen ini masih rancangan; tidak ada UI, provider, endpoint, atau backend recovery yang berjalan.
