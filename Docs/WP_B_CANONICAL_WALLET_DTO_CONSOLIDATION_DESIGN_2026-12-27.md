# WP-B — Canonical wallet DTO consolidation design (2026-12-27)

## Scope and evidence
Branch: `feature/faksi-skenario-nusantara`.

Section 48 inspected the complete current contents of:
- `Assets/Scripts/Economy/DiamondWalletContracts.cs`
- `Assets/Scripts/Economy/NusantaraDiamondWalletContracts.cs`
- `Assets/Scripts/Economy/NusantaraDiamondTransferContracts.cs`
- `Assets/Scripts/Economy/DiamondWalletService.cs`
- `Assets/Scripts/Economy/IDiamondWalletTransport.cs`
- `Assets/Scripts/Economy/NusantaraStoreContracts.cs`
- `Assets/Tests/EditMode/DiamondWalletContractsTests.cs`
- `Assets/Tests/EditMode/DiamondWalletServiceTests.cs`
- Section 47 audit report.

The recursive Git tree for the current branch was enumerated and reported `truncated=false`. It lists 82 C# paths, including the above wallet sources and two wallet EditMode test files. GitHub code search returned no results for legacy symbols because the code-search index covers the default branch, not this feature branch. Therefore those empty search responses are not treated as proof that references do not exist. Section 47's repository-wide full-content scan remains incomplete.

## Newly confirmed integration findings
1. `DiamondWalletService` and `IDiamondWalletTransport` are typed to the legacy `DiamondWalletSnapshot`, `DiamondTransferRequest`, and `DiamondTransferResult` family.
2. `DiamondWalletService.CreateTransferRequest` and the wallet tests directly construct/read `recipientPlayerId`.
3. `NusantaraDiamondTransferRequest` is a second transfer request shape and independently validates `recipientPlayerId`.
4. `NusantaraDiamondTransaction` uses `counterpartyPlayerId`; its wallet snapshot has no owner identity field.
5. The general family has a ledger entry type `DiamondLedgerEntry`, while the Nusantara family has a different transaction/history shape. They are not interchangeable.
6. The general family uses `DiamondBucket.TopUp/TournamentReward`; the Nusantara family uses `NusantaraDiamondBucket.Purchased/TournamentPrize`. Similar integer values do not make these wire contracts equivalent.
7. The inspected tests cover the general family/service. No dedicated tests for the Nusantara-branded wallet/transfer/history family appeared in the enumerated EditMode tree.

## Canonical decision for the next implementation phase
One public wallet contract family will be retained as the sole canonical client contract after a coordinated migration. The intended semantic vocabulary is:

- Durable owner: `accountId` (Nusantara Account ID).
- Transfer destination: `recipientAccountId`.
- Ledger counterparty: `counterpartyAccountId`.
- Sender: never supplied in a client transfer request; derived by the trusted backend from the verified authentication principal.
- Bucket enum: `TopUp = 0`, `TournamentReward = 1`.
- Both buckets remain transferable. Bucket/source provenance is retained on both debit and credit ledger postings.
- Ordinary matches do not grant diamonds.

The current canonical wire contract must not be inferred from the C# type names or enum integer values. The API/OpenAPI version and explicit JSON field mappings must define the wire representation.

## Target DTO responsibilities
The final public model should express these distinct responsibilities without duplicate competing shapes:

1. Wallet snapshot: balances for TopUp and TournamentReward, revision, and optional `accountId` only if the authenticated `/me` response contract requires an explicit owner echo. If present, the backend derives it; it is never a client-selected owner.
2. Transfer request: request/idempotency ID, `recipientAccountId`, source bucket, positive amount. No sender, owner selector, balance, or client authority field.
3. Transfer result: accepted/rejected status, transaction ID or error code, and server-authoritative updated wallet response(s) as specified by the API.
4. Ledger entry: transaction ID, owner `accountId`, bucket, operation/direction, positive amount, source/provenance, reference, timestamp, status, and optional `counterpartyAccountId` only for player-to-player transfers.
5. Transaction history: bounded collection of validated ledger entries and a revision/cursor. Do not keep a second semantically duplicate transaction DTO family.

Avoid creating a new DTO type for every naming correction. Preserve separation between wire DTOs, domain concepts, and UI view models where necessary.

## Explicit migration requirements
Before modifying source:
1. Complete a full content scan of all 82 tracked C# files on this branch, plus JSON fixtures, documentation, serializer attributes/settings, UI bindings, and any external transport/backend consumers. The default-branch-only code-search endpoint is insufficient.
2. Inspect repository history and any serialized fixtures/assets for old JSON property names. Do not infer that Unity `[Serializable]` alone defines the production JSON wire contract.
3. Select one canonical DTO family and decide whether the legacy family is renamed in place or replaced with a versioned API adapter. Do not keep two public mutable representations long-term.
4. Define explicit compatibility behavior for old `playerId`, `recipientPlayerId`, and `counterpartyPlayerId` payloads. Do not automatically reinterpret a Unity Player ID as an Account ID. Reject ambiguous identity values or migrate only when provenance is proven.
5. Define a wire version and coordinated client/backend rollout. The production backend does not yet exist; therefore no live compatibility promise can be made.
6. Update service, transport, validators, UI callers, tests, docs, and OpenAPI together. Use a single atomic source change after the inventory.
7. Add tests for bucket mapping, TopUp and TournamentReward transfers, sender omission, canonical Account ID field handling, malformed/legacy payload rejection or explicit migration, ledger counterparty rules, idempotency, and snapshot/history validation.
8. Run Unity 6.3 compilation and EditMode tests before claiming source migration complete.

## Security and economy invariants
- Nusantara Account ID is the durable wallet/ledger owner key.
- Unity Authentication Player ID remains the authentication principal and room ParticipantId, mapped to Account ID by trusted backend logic.
- The client must not choose sender identity or edit balances.
- Backend must enforce recipient existence, self-transfer policy, sufficient balance, atomic debit/credit, idempotency, rate limits, and audit history.
- Source bucket records provenance, not eligibility. Both TopUp and TournamentReward are transferable under the latest product decision.
- No ordinary-match diamond rewards.
- No real-money payment integration until identity recovery, backend authority, platform purchase verification, refunds, and reconciliation are implemented.

## Implementation status
This section is design/documentation only. No C# source, tests, serialized assets, scene, prefab, package manifest, database, backend, endpoint, payment integration, or production configuration was changed. No Unity compilation, NUnit execution, serializer compatibility test, backend test/deployment, Android build, or online multiplayer test was performed.

## Outcome
**Section 48 canonical consolidation design recorded. Source consolidation remains gated on complete reference inventory, explicit wire-version compatibility, and Unity validation.**

## Next step — Section 49
Complete the branch-specific C# reference inventory in smaller deterministic batches from the recursive tree, inspect any additional wallet/UI/test consumers, and prepare the exact atomic source migration patch. If the full inventory cannot be completed with available tools, keep the runtime DTO migration deferred rather than claiming it is safe.
