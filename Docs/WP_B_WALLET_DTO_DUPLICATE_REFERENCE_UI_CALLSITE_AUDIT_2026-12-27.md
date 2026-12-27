# WP-B Section 58 — wallet DTO duplicate-reference and UI call-site audit

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Scope and method

- Read the complete recursive Git tree for the target branch: 231 tracked paths; GitHub reported `truncated=false`.
- Re-fetched the seven known direct wallet C# files and inspected the relevant DTO/service/test references.
- Inspected focused UI, economy assembly definitions, and representative player/profile contracts.
- This is a focused reference audit, not a content scan of every one of the 231 tracked files. It does not prove the absence of reflection, serialized JSON, external integrations, or references in every document and asset.

## Findings

### 1. Active wallet call path

The inspected active path remains:

`DiamondWalletService` → `IDiamondWalletTransport` → general `DiamondWallet*` DTOs.

The service exposes:
- `CreateTransferRequest(recipientPlayerId, sourceBucket, amount)`
- `LoadWalletAsync(cancellationToken)`
- `TransferAsync(request, cancellationToken)`

The transport interface exposes `GetWalletAsync` and `TransferAsync` with general DTO types. No concrete HTTP transport or UI wallet call site was found in the inspected UI files.

### 2. UI call-site review

Inspected:
- `Assets/Scripts/UI/MobileHUDBuilder.cs`
- `Assets/Scripts/UI/NusantaraRoomUIController.cs`

Neither file contains wallet DTO names or calls to `CreateTransferRequest`, `LoadWalletAsync`, or `TransferAsync`. Therefore no direct wallet UI integration was established by this review. This does not rule out a call site in an uninspected file.

### 3. Duplicate DTO family

- `NusantaraDiamondTransferContracts.cs` and `NusantaraDiamondWalletContracts.cs` define the second DTO family.
- The inspected service and transport do not reference these types.
- The duplicate family retains `recipientPlayerId` and `counterpartyPlayerId`, and bucket labels `Purchased` / `TournamentPrize`.
- No deletion or deprecation is authorized from this focused audit alone. A full tracked-source and serialized-asset reference sweep is still required before retirement.

### 4. Identity names outside wallet

Representative profile/progression contracts still contain `playerId` fields (including `PlayerProfile`, `PlayerTournamentProfile`, `PlayerLeaderboardEntry`, `PlayerAchievementHistoryEntry`, `PlayerCareerStatistics`, and `PlayerSeasonAward`). These are separate domain contracts. They must not be globally renamed as part of the wallet DTO migration without their own identity/API review.

### 5. Tests and assembly boundaries

- The wallet tests exercise DTO validation, balance arithmetic, service orchestration, and fake transport calls.
- They do not establish JSON serialization, HTTP behavior, v1 wire compatibility, or UI integration.
- The inspected Economy runtime and test assembly definitions do not themselves reference the duplicate DTO family by type name; this is expected for asmdef metadata and is not a substitute for source reference scanning.

## Safe migration boundary

1. Keep all current public C# fields and methods unchanged until a serializer and transport contract are selected and verified in the Unity 6.3 project.
2. Do not globally replace `playerId`; only wallet-owned fields are in scope for a coordinated v1 migration.
3. The general `DiamondWallet*` family remains the active migration baseline because the service/transport depend on it.
4. Do not delete the duplicate `NusantaraDiamond*` family until a complete tracked-source, asset/config, documentation, and external-consumer review classifies its references.
5. When authorized, update DTOs, service factory and validators, transport interface/implementation, UI consumers if any are found, and tests atomically.
6. Add golden JSON tests for wallet snapshot, transfer request, success response, and error envelopes; verify string bucket values, int64 amounts, idempotency header equality, and absence of recipient wallet balance in success payloads.

## Next gate

Section 59 should perform a bounded full repository reference sweep for exact duplicate DTO type names and wallet service methods across all tracked text files, then inspect any matching serialized/config assets. Only after that should the project decide whether the unused duplicate DTO family is deprecated, adapted, or retained. Serializer selection and golden JSON fixtures remain separate prerequisites.

## Validation and non-claims

- No source, test, UI, asset, assembly definition, package manifest/lock, backend, SQL, database, or API file was changed.
- No DTO was renamed or deleted.
- No Unity compile, NUnit/EditMode run, JSON serialization test, OpenAPI validation, backend deployment, Android build, device test, or online 5v5 test was performed.
- This focused audit does not establish that wallet transfer is implemented or operational.
