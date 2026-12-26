# NusantaraFPS player account and authentication plan

**Status:** design only. The current room service uses Unity anonymous sign-in as a prototype identity. No email/password login, social login, account-linking UI, account recovery UI, or wallet API authentication has been implemented or tested.

## Goals

- Give each player a stable server-recognized account identity.
- Allow a player to recover their account after changing or reinstalling a device.
- Keep display name/profile data separate from the immutable authentication subject.
- Require verified authentication for wallet reads, transfers, tournament rewards, and account-sensitive actions.
- Never trust a player ID supplied by the Android client as proof of identity.

## Identity model

Use separate concepts:

- **Authentication subject:** immutable ID issued by the selected identity provider. The trusted backend derives this from a verified token.
- **Game profile:** public player ID/tag, display name, avatar selection, created date, and moderation state.
- **Account links:** verified provider identities linked to the same game account.
- **Wallet owner:** internal account reference owned by the backend. Clients cannot reassign it.

A display name is not an authentication credential. A player must never be able to claim another player's account by typing their display name or public ID.

## Proposed player flow

1. On first launch, create a temporary guest identity using the chosen Unity Authentication flow.
2. Clearly explain that guest-only access may be lost if app data is cleared or the app is reinstalled.
3. Prompt the player to link a supported recovery identity before enabling paid purchases, valuable tournament rewards, or player-to-player diamond transfers.
4. Verify the linking provider and bind it server-side to the existing game account without replacing the existing account or wallet.
5. On a new device, authenticate with the linked provider and resolve the same backend account.
6. If a provider is already linked to a different game account, stop and use a reviewed account-merge/recovery support process. Never silently merge wallets.

## Backend token verification

Before accepting a request, the backend must verify the exact token type documented by the selected provider, including signature, issuer, audience, expiry, and subject. The backend then maps the verified subject to one internal account.

Do not:
- Trust a client-supplied sender/player ID.
- Accept an unverified decoded JWT as proof of identity.
- Put service-account secrets, signing keys, database passwords, or privileged API keys in the APK.
- Store long-lived credentials in plain text or log bearer tokens.
- Allow a display name to act as an account recovery secret.

## Wallet authorization

- `GET /v1/wallet` resolves the wallet from the authenticated backend account only.
- `POST /v1/wallet/transfers` derives the sender from the same verified account context.
- Tournament prize credits must come from a trusted tournament result/award workflow, not a client request.
- Purchase credits must be granted only after server-side verification of the platform purchase.
- Account restrictions and transfer eligibility are checked on every server-side operation.

## Privacy and support

Collect the minimum data needed. Publish a privacy policy and account deletion/support process before release. Explain what happens to wallet balances, purchase records, and tournament history when an account is restricted or deleted, subject to applicable platform and legal requirements.

## Implementation gate

Do not implement provider-specific token handling until the project has selected the identity provider and confirmed the current Unity 6.3 LTS package/API documentation. The current `NusantaraRoomService` anonymous sign-in is only a prototype room identity; it is not a complete recoverable player account system and is not yet connected to the wallet backend.


## Kontrak siklus hidup akun

Rincian linking/recovery, model data konseptual, challenge sekali pakai, pencegahan identity ganda, login perangkat baru, audit keamanan, dan acceptance test ada di `Docs/ACCOUNT_LIFECYCLE_AND_RECOVERY_CONTRACT.md`. Kontrak ini provider-agnostic. Provider, metode linking, endpoint, dan backend belum dipilih atau diimplementasikan. Wallet, progres campaign, entitlement, dan histori harus tetap terikat pada internal `game_account_id` yang sama setelah linking/recovery.
