# WP-B Section 59 — wallet repository reference classification and API v1 terminology alignment

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Scope and coverage boundary

- Read the complete recursive Git tree at the start of this work: 232 tracked paths, `truncated=false`.
- Re-fetched and inspected the three wallet DTO source files, the active service/transport/test context from prior sections, selected UI/assembly files, and focused wallet/store/economy documents.
- The review is a targeted reference classification, not a full content scan of all 232 tracked paths. GitHub code search is indexed against the default branch and was not used as proof of feature-branch completeness.
- No claim is made that every textual, reflection-based, serialized, or external consumer has been found.

## Confirmed code references

### Active general DTO/service family

- `DiamondWalletContracts.cs` declares `DiamondWalletSnapshot`, `DiamondTransferRequest`, `DiamondTransferResult`, `DiamondLedgerEntry`, and validation using legacy `playerId` / `recipientPlayerId`.
- `DiamondTransferResult` still contains `senderWallet` and `recipientWallet`; the latter conflicts with approved API v1 response privacy and must not be exposed by a future v1 transport.
- `DiamondWalletService` and `IDiamondWalletTransport` use this general family. Service factory still accepts `recipientPlayerId`.
- The two existing wallet test files test contracts/service with fake transport; they do not prove wire serialization or API v1 compatibility.

### Duplicate Nusantara DTO family

- `NusantaraDiamondTransferContracts.cs` declares `NusantaraDiamondTransferRequest` with `recipientPlayerId`.
- `NusantaraDiamondWalletContracts.cs` declares `NusantaraDiamondTransaction` with `counterpartyPlayerId`; its legacy enum uses `Purchased` and `TournamentPrize`.
- The inspected active service and transport do not reference this family. It remains in tracked source; no removal/deprecation is authorized without a complete reference and consumer audit.

### UI and assembly checks

- `MobileHUDBuilder.cs` and `NusantaraRoomUIController.cs` contain no direct wallet service/DTO calls in the inspected versions.
- Economy runtime/test asmdef files do not declare a serializer or HTTP transport.
- This limited UI inspection does not rule out call sites in every other source file.

## Documentation inconsistency found and corrected

`Docs/INVENTORY_AND_STORE_SHOP.md` still described the duplicate `NusantaraDiamondTransferRequest` as the new client request, used `Purchased` / `TournamentPrize`, and described a legacy response DTO as the transfer response contract.

Updated this document to state:
- API v1 request fields: `requestId`, `recipientAccountId`, `sourceBucket`, `amount`.
- API v1 bucket strings: exact `TopUp` and `TournamentReward`.
- Public player handle is a discovery/lookup identifier only; the trusted server resolves it to stable Nusantara Account ID before transfer.
- Legacy `Purchased` / `TournamentPrize` labels require an explicit versioned adapter and are not API v1 aliases.
- API v1 accepted response exposes `accepted`, `transactionId`, and sender wallet only; no recipient balance.
- General and Nusantara DTO source families remain legacy runtime code until a coordinated migration is implemented.
- Unrelated profile/progression `playerId` fields must not be globally renamed.

The updated document was re-fetched and verified at blob `7dc045ba302c51c4a572f5e23b74afac9b6cbb94`.

## Canonical decisions reaffirmed

- Wallet owner and recipient are stable Nusantara Account IDs: `accountId`, `recipientAccountId`, and where applicable `counterpartyAccountId`.
- Unity Authentication Player ID is only the verified authentication subject resolved by trusted backend mapping; it is not a wallet key.
- No sender ID is supplied by the client.
- `Idempotency-Key` equals `requestId`.
- Both TopUp and TournamentReward diamonds are transferable, with source provenance preserved.
- Ordinary matches grant no diamonds.
- Success response must never disclose recipient wallet balance.

## Next gate

Section 60 should complete an explicit reference/asset census before runtime changes:
1. Retrieve and inspect every tracked C# source in manageable batches for exact wallet DTO type names and method calls.
2. Inspect every tracked Unity asset/config/JSON/meta file for serialized field names or type references.
3. Classify all matching references as active, test-only, documentation-only, legacy, or external/unknown.
4. Select the serializer and transport only after verifying Unity 6.3 package resolution in the actual editor.
5. Then propose a coordinated DTO/service/transport/test migration with golden JSON fixtures.

## Validation and non-claims

- Only `Docs/INVENTORY_AND_STORE_SHOP.md` and this audit/Bible documentation were changed in this section.
- No C# source, test, UI, Unity asset, assembly definition, package manifest/lock, backend, SQL, database, or endpoint changed.
- No serializer was selected, no JSON fixture/test added, no OpenAPI validation, no Unity compile, no NUnit/EditMode run, no backend deployment, no Android build/device test, and no online 5v5 test occurred.
- Wallet transfer is not operational. Section 59 is a bounded source/document audit, not proof of a complete repository-wide consumer census.
