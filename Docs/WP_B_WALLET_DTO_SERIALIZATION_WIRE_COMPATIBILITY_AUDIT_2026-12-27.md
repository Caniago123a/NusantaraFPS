# WP-B — Wallet DTO serialization and wire-compatibility audit (Section 50)

Date: 2026-12-27
Branch: `feature/faksi-skenario-nusantara`

## Scope inspected

Fetched the current branch versions of:
- `Assets/Scripts/Economy/DiamondWalletContracts.cs`
- `Assets/Scripts/Economy/DiamondWalletService.cs`
- `Assets/Scripts/Economy/IDiamondWalletTransport.cs`
- `Assets/Scripts/Economy/NusantaraDiamondTransferContracts.cs`
- `Assets/Scripts/Economy/NusantaraDiamondWalletContracts.cs`
- `Assets/Tests/EditMode/DiamondWalletContractsTests.cs`
- `Assets/Tests/EditMode/DiamondWalletServiceTests.cs`
- `Packages/manifest.json`
- `Docs/DIAMOND_WALLET_BACKEND_API.md`
- `Docs/DIAMOND_WALLET_OPENAPI.yaml`
- Section 49 C# reference inventory and the current Master Project Bible.

This is a focused wallet-path audit. It is not a proof that no serializer exists anywhere else in the repository, in untracked files, or in an external consumer.

## Verified findings

1. The wallet DTO classes use `[Serializable]` and public fields. This is a C#/.NET serialization annotation; by itself it does not define the HTTP JSON serializer, its naming policy, enum representation, null handling, or version negotiation.
2. `DiamondWalletService` only calls methods on `IDiamondWalletTransport`. It does not serialize or deserialize JSON.
3. `IDiamondWalletTransport` is an interface only. It has no HTTP implementation, endpoint, content-type handling, authentication header construction, JSON serializer, or wire-version negotiation.
4. The wallet EditMode tests exercise DTO validation and service orchestration through a fake transport. They do not serialize JSON, deserialize API payloads, or verify compatibility against OpenAPI.
5. The package manifest lists Multiplayer Services, Test Framework, TextMeshPro, UGUI, and Unity modules; it does not directly declare Newtonsoft JSON or another explicit JSON package. This alone does not prove no serializer is available transitively or elsewhere.
6. The OpenAPI document is explicitly a draft and points to `https://wallet-api.example.invalid`. The backend API markdown is also conceptual. There is no configured production wallet endpoint established by this audit.
7. The general DTO family still exposes legacy public field names `playerId`, `recipientPlayerId`, and `DiamondLedgerEntry.playerId`. OpenAPI and backend design use canonical `accountId`, `recipientAccountId`, and `counterpartyAccountId`.
8. The second Nusantara-branded DTO family has distinct field and enum vocabulary (`recipientPlayerId`, `counterpartyPlayerId`, `Purchased`, `TournamentPrize`). It is not the type family used by the current `DiamondWalletService` / `IDiamondWalletTransport`.
9. The OpenAPI success wallet schema requires `accountId`, while the sample success response in the markdown omits `accountId` inside nested sender/recipient snapshots. This is a documentation-level inconsistency to fix before treating the draft as a stable wire contract.
10. The OpenAPI TransferResult schema only models an accepted response with `const: true`; the markdown discusses error codes and the C# result includes `accepted`, `errorCode`, sender wallet, and recipient wallet. Rejection/error response shape needs one explicit documented mapping before transport implementation.

## Decisions

- Do not rename public C# fields in this section. There is no implemented wallet serializer or deployed endpoint against which a safe compatibility migration can be verified.
- Canonical durable wallet identity remains Nusantara Account ID. Wire names are `accountId`, `recipientAccountId`, and `counterpartyAccountId`; Unity Player ID is only an authentication principal resolved by the trusted backend.
- Never add a client-controlled sender ID to a transfer request.
- Both `TopUp` and `TournamentReward` remain transferable. Preserve the original bucket across sender debit and recipient credit; do not convert one source into the other. Ordinary matches grant no diamonds.
- Before implementation, select and explicitly pin the transport serializer and wire version. Define field naming, enum encoding (prefer explicit stable string values), unknown-field behavior, missing/null handling, int64 handling, error mapping, and idempotency behavior.
- Choose one canonical DTO family for the active transport. Retire the unused duplicate family or keep it only behind an explicit versioned adapter. Do not silently treat enum integer equality as compatibility.
- Align the markdown examples with the OpenAPI schemas, including nested wallet owner identity and rejected transfer responses.
- Add serializer golden-payload tests for both directions and contract tests against the OpenAPI document before any production API is enabled.

## Required next implementation sequence

1. Decide the transport and serializer implementation/version, and whether wire version is carried in URL, header, or media type.
2. Correct the API markdown/OpenAPI mismatch: nested wallet `accountId`, success and rejection result shapes, and explicit bucket string mapping.
3. Add a concrete authenticated transport only after a trusted backend endpoint and token verification contract exist.
4. Migrate the seven direct C# consumers atomically to canonical AccountId DTO fields, retaining the request ID across retries and keeping sender identity server-derived.
5. Add serializer round-trip/golden payload tests, legacy-version tests if any legacy payload is actually supported, and OpenAPI contract validation.
6. Run Unity 6.3 compilation and EditMode tests on the exact resulting commit. Separately verify backend integration and Android behavior.

## Not performed

- No C# source or tests changed.
- No serializer was selected or implemented.
- No API endpoint, database, backend, credentials, or payment integration was created.
- No JSON round-trip, OpenAPI validator, Unity compile, NUnit run, backend test/deployment, Android build, or online 5v5 test was performed.

## Outcome

Section 50 completes the focused wallet DTO/transport serialization audit. It confirms the current code has serializable DTOs but no implemented wallet wire serializer/transport. Runtime field renaming remains blocked until the serializer, versioned wire contract, and backend are defined. This is a deliberate safety hold, not a completed wallet implementation.
