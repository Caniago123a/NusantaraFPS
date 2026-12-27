# WP-B Section 60 — full tracked C# wallet reference and serialized-asset census

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## 1. Scope and method

- Re-read the recursive branch tree at commit `56160e1dd3033a437b3594cd886d627670440e39`: 233 tracked blobs, `truncated=false`.
- Retrieved and scanned all 75 tracked `.cs` files in batches. The scan checked wallet DTO/type names, service and transport methods, legacy identity field names, and generic `playerId` / `accountId` identifiers.
- Retrieved all 7 tracked `.asmdef` files and inspected their assembly references for serializer/transport declarations.
- Retrieved all non-C# files in likely serialized/config formats identified by the tree: 2 `.meta`, 1 `.yaml`, 1 `.json`, 1 `.txt`. The only JSON config is `Packages/manifest.json`; the YAML is the wallet OpenAPI draft.
- The tracked tree contains 143 Markdown files and 2 SQL files. This section does not claim a complete full-text scan of all Markdown/SQL content or external systems. The OpenAPI and known wallet docs were checked separately in prior sections.
- GitHub default-branch code search was not used as proof of branch completeness.

## 2. C# census result — all 75 files retrieved

### Wallet-specific code references

The wallet-specific references remain confined to these seven C# files:

1. `Assets/Scripts/Economy/DiamondWalletContracts.cs` — general DTO family definitions and validation.
2. `Assets/Scripts/Economy/DiamondWalletService.cs` — active service uses general DTO family and accepts `recipientPlayerId`.
3. `Assets/Scripts/Economy/IDiamondWalletTransport.cs` — transport interface uses general DTO family.
4. `Assets/Scripts/Economy/NusantaraDiamondTransferContracts.cs` — duplicate Nusantara request/result definitions.
5. `Assets/Scripts/Economy/NusantaraDiamondWalletContracts.cs` — duplicate wallet/transaction/history definitions and legacy enum vocabulary.
6. `Assets/Tests/EditMode/DiamondWalletContractsTests.cs` — tests general DTO validators with `recipientPlayerId`.
7. `Assets/Tests/EditMode/DiamondWalletServiceTests.cs` — fake-transport tests for general service and DTOs.

No other one of the 75 retrieved C# files contained the wallet-specific type names, transfer factory/service methods, transport methods, or duplicate-family type names checked in this census.

### Legacy wallet fields and response shape

- General family: `DiamondWalletSnapshot.playerId`, `DiamondTransferRequest.recipientPlayerId`, `DiamondTransferResult.senderWallet`, and `DiamondTransferResult.recipientWallet`.
- Duplicate Nusantara family: `NusantaraDiamondTransferRequest.recipientPlayerId` and `NusantaraDiamondTransaction.counterpartyPlayerId`.
- Duplicate Nusantara enums use `Purchased` / `TournamentPrize`; these are not approved API v1 wire strings.
- Active `DiamondWalletService` and `IDiamondWalletTransport` still consume the general family. The duplicate family has no direct usage in the scanned C# service/transport code.
- No JSON serializer or HTTP implementation was found in these seven wallet-specific files. The transport is an interface, not a live API client.

## 3. Generic playerId census — do not globally rename

The C# scan also found `playerId` in non-wallet domains, including:
- inventory snapshot and weapon entitlement contracts;
- player profile, achievement history, career statistics, leaderboard, season award, and tournament profile contracts;
- player profile summary consistency checks and corresponding EditMode tests;
- multiplayer team assignment uses a local variable named `playerId` for an input identifier, while room roster and identity binding use explicit `AccountId` / `ParticipantId`.

These are separate domain models. Their semantics were not redefined by the wallet API decision. Do not apply a repository-wide textual rename from `playerId` to `accountId`. Each domain needs its own identity contract review before migration.

## 4. Serialized assets and configuration census

The complete tracked tree has these relevant extension counts:
- 75 `.cs`
- 7 `.asmdef`
- 2 `.meta`
- 1 `.yaml`
- 1 `.json`
- 1 `.txt`
- 143 `.md`
- 2 `.sql`

No tracked `.unity`, `.prefab`, `.asset`, `.controller`, `.mat`, `.anim`, or other Unity scene/prefab asset file appeared in this tree. Thus no tracked serialized scene/prefab instance of the legacy wallet DTO fields was found in this census. This says nothing about untracked/local files or assets outside this repository branch.

- Both tracked `.meta` files are UI script metadata and contain no wallet identity/DTO references.
- `Packages/manifest.json` declares Unity Multiplayer Services 2.6.0 and does not declare a direct JSON serializer dependency.
- The 7 assembly definitions declare project assembly references and test settings; none declares a serializer package or concrete wallet HTTP transport.
- `ProjectSettings/ProjectVersion.txt` identifies the Unity editor version; it does not define wallet serialization.
- `Docs/DIAMOND_WALLET_OPENAPI.yaml` is a draft contract, not an implemented serializer or endpoint.

Absence of a direct package declaration is not proof that no transitive serializer exists in an installed Unity project. Actual package resolution must be checked in Unity 6.3.

## 5. Recommended migration boundary

Before runtime edits:
1. Choose and verify the actual Unity 6.3 JSON serializer available in the resolved project.
2. Add golden JSON fixtures for API v1 wallet snapshot, transfer request, success response, and error envelope.
3. Migrate the active general DTO/service/transport/test family together to canonical AccountId v1 names and response privacy.
4. Decide whether the unreferenced Nusantara DTO family is deleted or retained solely as an explicit versioned legacy adapter. Do not silently reinterpret enum integer values.
5. Keep unrelated player/profile/inventory/progression identifiers unchanged unless their own contracts are reviewed.
6. Verify idempotency header/body equality, exact bucket strings, 64-bit amounts, unknown/missing/null fields, rejected responses, and no recipient balance leakage.
7. Only after source/test migration, run Unity 6.3 compilation and EditMode tests on an actual editor environment.

## 6. Canonical product and identity rules reaffirmed

- Durable wallet owner key is Nusantara Account ID (`accountId`); recipient key is `recipientAccountId`.
- Unity Authentication Player ID is a verified auth subject mapped server-side, never a wallet owner key.
- Sender identity is derived by trusted backend authentication, never supplied by the client.
- API v1 bucket strings are exact `TopUp` and `TournamentReward`.
- Both TopUp and TournamentReward diamonds are transferable and provenance must be preserved.
- Ordinary matches do not award diamonds.
- Successful transfer response returns sender wallet only; no recipient balance.
- A public player handle is resolved server-side to Account ID before transfer submission.

## 7. Changes and validation status

- This section added only this audit report and the matching Master Project Bible entry.
- No C# source, test, UI, Unity asset, asmdef, package manifest/lock, SQL, backend, database, API endpoint, or serializer was changed.
- No JSON fixture/test, OpenAPI validator, Unity compile, NUnit/EditMode run, Android build/device test, backend deployment, or online 5v5 test was performed.
- Wallet transfer remains a design/source-contract feature, not an operational service.
- This is a complete retrieval and pattern scan of the 75 tracked C# files and the identified tracked serialized/config files at the audited branch head, but not a complete content scan of all Markdown/SQL files, local untracked files, external consumers, or deployed services.
