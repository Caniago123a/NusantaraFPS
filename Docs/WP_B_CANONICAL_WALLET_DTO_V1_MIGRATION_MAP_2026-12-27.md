# WP-B — Canonical wallet DTO v1 migration map (Section 52)

Date: 2026-12-27
Branch: `feature/faksi-skenario-nusantara`

## Purpose

Translate the approved Section 51 wallet wire v1 contract into a safe, bounded C# migration plan. This section is a design and source-mapping audit; it does not rename fields or change runtime code.

## Exact current C# state

Inspected the current feature-branch contents of:
- `Assets/Scripts/Economy/DiamondWalletContracts.cs`
- `Assets/Scripts/Economy/DiamondWalletService.cs`
- `Assets/Scripts/Economy/IDiamondWalletTransport.cs`
- `Assets/Scripts/Economy/NusantaraDiamondTransferContracts.cs`
- `Assets/Scripts/Economy/NusantaraDiamondWalletContracts.cs`
- `Assets/Tests/EditMode/DiamondWalletContractsTests.cs`
- `Assets/Tests/EditMode/DiamondWalletServiceTests.cs`
- Section 49's 75-file C# reference inventory.

The active service and transport use the general `DiamondWallet*` family. The separate Nusantara-branded family is not wired into that service/transport in the inspected branch.

## Target v1 C#-to-wire mapping

| Current C# concept | Target v1 wire field/type | Migration rule |
|---|---|---|
| `DiamondWalletSnapshot.playerId` | `accountId` | Rename only in coordinated patch; value must be stable Nusantara Account ID, never raw Unity Player ID. |
| `DiamondTransferRequest.recipientPlayerId` | `recipientAccountId` | Recipient must already resolve to a Nusantara Account ID; no client-supplied sender field. |
| `DiamondLedgerEntry.playerId` | `accountId` | Ledger owner is durable Nusantara Account ID. |
| `DiamondLedgerEntry` counterparty (currently absent) | `counterpartyAccountId` | Add only where the ledger operation has a counterparty; otherwise omit/null according to the selected serializer contract. |
| `DiamondTransferRequest.sourceBucket` | `sourceBucket` string | Explicit mapping: `TopUp` → `TopUp`; `TournamentReward` → `TournamentReward`. Never rely on numeric enum serialization. |
| `DiamondTransferResult.accepted` | HTTP 200 success discriminator | v1 success response requires `accepted: true`; rejected transfers are non-2xx Error envelopes, not a second success-shaped result. |
| `DiamondTransferResult.senderWallet` | `senderWallet` | Required on success; snapshot includes `accountId`. |
| `DiamondTransferResult.recipientWallet` | No v1 response field | Remove from the canonical v1 success DTO; recipient reads their own wallet via authenticated GET. |
| `DiamondTransferResult.errorCode` | Non-2xx Error envelope | Map HTTP status + stable errorCode at transport boundary; do not treat a business rejection as HTTP 200 success. |
| `requestId` | `requestId` + `Idempotency-Key` header | Exact same value in header/body and reused with identical payload on retry. |

## Duplicate Nusantara DTO family

The separate types currently use:
- `NusantaraDiamondBucket.Purchased` / `TournamentPrize`;
- `recipientPlayerId` and `counterpartyPlayerId`;
- `NusantaraDiamondWalletSnapshot` with purchased/prize balance names and no owner AccountId.

Do not merge these types by matching enum integer values. If the family is retained for any consumer, it must be a one-way, explicit, tested adapter with documented mapping:
- `Purchased` ↔ `TopUp`;
- `TournamentPrize` ↔ `TournamentReward`;
- `recipientPlayerId` ↔ `recipientAccountId` only after proving the source value is a Nusantara Account ID (not Unity Player ID);
- `counterpartyPlayerId` ↔ `counterpartyAccountId` under the same identity proof.
Otherwise mark it obsolete and remove it only after a repository-wide non-C#/external-consumer check.

## Canonical target DTO shape (conceptual, not committed C#)

- Wallet snapshot: `accountId`, `topUpBalance`, `tournamentRewardBalance`, `revision`.
- Transfer request: `requestId`, `recipientAccountId`, `sourceBucket`, `amount`. No sender field.
- Transfer success: `accepted = true`, `transactionId`, `senderWallet`. No `recipientWallet`.
- Error response: transport-level non-2xx with `errorCode` and optional bounded `message`; represented separately from success DTO.
- Ledger entry: `transactionId`, `idempotencyKey`, `accountId`, `bucket`, `operation`, `amount`, `referenceId`, `createdAtUtc`, `status`, optional `counterpartyAccountId`.

## Atomic seven-file migration boundary

The Section 49 scan bounded direct wallet C# references to these seven tracked files:
1. `Assets/Scripts/Economy/DiamondWalletContracts.cs`
2. `Assets/Scripts/Economy/DiamondWalletService.cs`
3. `Assets/Scripts/Economy/IDiamondWalletTransport.cs`
4. `Assets/Scripts/Economy/NusantaraDiamondTransferContracts.cs`
5. `Assets/Scripts/Economy/NusantaraDiamondWalletContracts.cs`
6. `Assets/Tests/EditMode/DiamondWalletContractsTests.cs`
7. `Assets/Tests/EditMode/DiamondWalletServiceTests.cs`

The patch must be atomic across active DTO/service/transport/tests. The duplicate Nusantara DTO files require an explicit adapter/deprecation decision, not an unreviewed delete. Re-scan all tracked C# after patch and separately inspect docs, JSON fixtures, serialized assets, and any external consumers.

## Tests required before accepting the migration

- Exact JSON golden payload for GET wallet success with `accountId`.
- Exact transfer request payload and matching Idempotency-Key header.
- Exact successful response with senderWallet only; assert no recipientWallet property.
- Exact non-2xx error envelope mappings for 400/401/409/422/429/503.
- Explicit string bucket mapping and rejection of unknown bucket values.
- Both TopUp and TournamentReward transfer requests remain valid and preserve the source bucket in ledger debit/credit.
- AccountId recipient validation and proof that sender identity is never serialized in client request.
- Long/int64 boundaries, missing/null fields, unknown fields, and request ID reuse behavior.
- Adapter tests for the duplicate DTO family if it is retained.
- Unity 6.3 compilation and EditMode test run on the exact resulting commit.

## Decisions preserved

- Nusantara Account ID is the canonical wallet owner, recipient, and counterparty identity.
- Unity Player ID is an authentication principal resolved by the trusted backend, not a wallet key.
- No sender identity in client transfer request.
- TopUp and TournamentReward diamonds are both transferable.
- Transfer debit and credit preserve the same original source bucket.
- Ordinary matches grant no diamonds.
- No client-side balance mutation or optimistic wallet authority.

## Not performed

- No C# source or test was changed.
- No serializer/package was selected or implemented.
- No external consumer or non-C# serialized asset compatibility test was completed.
- No JSON round-trip/golden tests, OpenAPI validation, Unity compile, NUnit run, backend deployment, Android build, or online 5v5 test was performed.

## Outcome

Section 52 completes the field-by-field migration map and identifies the exact seven-file direct C# boundary. Runtime migration remains gated on choosing a concrete serializer and confirming whether the duplicate Nusantara DTO family has any non-C# or external consumers.
