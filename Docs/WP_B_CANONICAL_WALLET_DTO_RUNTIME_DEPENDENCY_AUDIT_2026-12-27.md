# WP-B Section 57 — canonical wallet DTO runtime dependency audit

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`  
Repository: `Caniago123a/NusantaraFPS`

## Scope

Re-fetched and inspected the seven direct wallet C# files previously inventoried in Section 49:

1. `Assets/Scripts/Economy/DiamondWalletContracts.cs`
2. `Assets/Scripts/Economy/DiamondWalletService.cs`
3. `Assets/Scripts/Economy/IDiamondWalletTransport.cs`
4. `Assets/Scripts/Economy/NusantaraDiamondTransferContracts.cs`
5. `Assets/Scripts/Economy/NusantaraDiamondWalletContracts.cs`
6. `Assets/Tests/EditMode/DiamondWalletContractsTests.cs`
7. `Assets/Tests/EditMode/DiamondWalletServiceTests.cs`

This is a focused re-audit of known direct wallet consumers, not a new exhaustive scan of every repository file, serialized asset, reflection use, or external consumer.

## Verified current implementation

- The active `DiamondWalletService` accepts and returns the general `DiamondWallet*` DTO family and delegates through `IDiamondWalletTransport`.
- `IDiamondWalletTransport` declares only wallet-read and transfer methods. No concrete HTTP transport, serializer, endpoint, authentication-header code, or wire-version negotiation is present in this interface.
- The general DTO family still exposes `DiamondWalletSnapshot.playerId`, `DiamondLedgerEntry.playerId`, `DiamondTransferRequest.recipientPlayerId`, and `DiamondTransferResult.recipientWallet`.
- `DiamondWalletService.CreateTransferRequest` still takes `recipientPlayerId`; the validator emits legacy `recipient_player_id_*` errors.
- The separate Nusantara DTO family is not referenced by the inspected service or transport. It still exposes `NusantaraDiamondTransferRequest.recipientPlayerId` and `NusantaraDiamondTransaction.counterpartyPlayerId`; its bucket enum uses `Purchased` and `TournamentPrize`.
- The two test files exercise validation, balance arithmetic, service orchestration, and fake-transport calls. They do not perform JSON serialization/deserialization, golden-wire-payload checks, HTTP header checks, OpenAPI compatibility checks, or real backend integration.
- Tests assert that the service passes the original request object to the fake transport; they do not establish wire serialization behavior.
- No inspected file provides evidence that a serializer has been selected or pinned.

## Canonical v1 compatibility requirements

The approved documentation contract remains the source of truth for a future runtime migration:

- Stable Nusantara Account ID fields: `accountId`, `recipientAccountId`, and `counterpartyAccountId`. These must never contain raw Unity Authentication Player IDs.
- Transfer request: `requestId`, `recipientAccountId`, `sourceBucket`, `amount`; no client-supplied sender identity.
- `Idempotency-Key` must exactly equal `requestId`.
- Bucket values are case-sensitive strings `TopUp` and `TournamentReward`; numeric enum encoding and legacy `bucket` aliases are not v1.
- Success response contains `accepted: true`, `transactionId`, and sender wallet only. It must not disclose `recipientWallet`.
- Transport maps non-2xx error envelopes separately; an error response must not be misrepresented as a successful transfer DTO.
- Both TopUp and TournamentReward balances remain separately tracked and transferable. Transfer debit and credit preserve the same source bucket. Ordinary matches grant no diamonds.

## Migration boundary and decisions

1. Keep the current runtime fields unchanged until the serializer, serializer settings, and compatibility policy are selected.
2. Treat the general `DiamondWallet*` family as the active migration starting point because the service and transport already depend on it.
3. Do not silently wire the duplicate Nusantara DTO family into the active service. Before retirement or adapter creation, perform a targeted repository-wide reference/serialized-asset check and record the chosen disposition.
4. When implementation is authorized, migrate the active DTOs, service factory/validation, transport contract, serializer mapping, UI consumers, and tests as one coordinated change. Avoid a half-migrated state where the C# shape and v1 wire contract disagree.
5. Prefer explicit wire DTOs or explicit serializer attributes/mapping over relying on public-field naming defaults. The eventual choice must be tested with golden JSON payloads and the exact Unity 6.3 package/runtime environment.
6. Preserve long integer handling, required/null/unknown-field behavior, error mapping, idempotency header equality, account identity semantics, and bucket provenance in tests.
7. Add tests proving a successful transfer response cannot carry or expose recipient wallet balance.

## Required next gates

- Search all tracked files for the duplicate Nusantara DTO type names, including asmdefs, UI, ScriptableObjects, JSON/config fixtures, and documentation; classify every reference before deleting or adapting the types.
- Inspect wallet UI and other call sites for `CreateTransferRequest`, `LoadWalletAsync`, `TransferAsync`, and direct DTO field access.
- Select a serializer supported by the project's actual Unity 6.3 package set; record package/version and exact options only after verifying the manifest and lock resolution in Unity.
- Define wire DTOs and golden JSON fixtures for wallet GET, transfer request, accepted response, and error responses.
- Implement the runtime migration only after the transport/backend authentication and endpoint contract are ready.

## Non-claims / validation status

- No C# source, tests, UI, assets, package manifest, lock file, backend, SQL, database, endpoint, or payment integration was changed.
- No serializer was installed or selected.
- No Unity compile, NUnit/EditMode test execution, JSON round-trip, OpenAPI validation, backend deployment, Android build, device test, or online 5v5 test was performed.
- This report is a source audit and migration gate, not proof that wallet transfer is operational.

