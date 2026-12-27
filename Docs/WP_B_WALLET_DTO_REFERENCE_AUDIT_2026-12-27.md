# WP-B — Wallet DTO reference audit (2026-12-27)

## Scope
Branch: feature/faksi-skenario-nusantara.

Reviewed complete contents of:
- Assets/Scripts/Economy/DiamondWalletContracts.cs
- Assets/Scripts/Economy/DiamondWalletService.cs
- Assets/Scripts/Economy/IDiamondWalletTransport.cs
- Assets/Scripts/Economy/NusantaraDiamondTransferContracts.cs
- Assets/Scripts/Economy/NusantaraDiamondWalletContracts.cs
- Assets/Scripts/Economy/NusantaraFPS.Economy.asmdef
- Assets/Tests/EditMode/DiamondWalletContractsTests.cs
- Assets/Tests/EditMode/DiamondWalletServiceTests.cs
- Assets/Tests/EditMode/NusantaraFPS.Economy.Tests.asmdef
- Assets/Scripts/Economy/NusantaraStoreContracts.cs (checked for account-owner fields; purchase request intentionally carries no account ID)
- Assets/Scripts/Economy/NusantaraWeaponSpecification.cs

The repository recursive tree was also inspected to enumerate tracked C# paths. A full content-level scan of all 82 C# files was attempted but exceeded the connected GitHub tool-call limit. Therefore this report does not claim a complete repository-wide reference search. The reviewed wallet implementation and test files are fully inspected; remaining references must be searched locally or in smaller batches before any breaking rename.

## Finding 1 — two wallet contract families coexist
### Legacy/general wallet family
File: `DiamondWalletContracts.cs`
- `DiamondWalletSnapshot.playerId`
- `DiamondTransferRequest.recipientPlayerId`
- `DiamondLedgerEntry.playerId`
- Validator constants `MaxRecipientPlayerIdLength`
- Validator errors `recipient_player_id_missing` and `recipient_player_id_too_long`
- `DiamondWalletService.CreateTransferRequest(string recipientPlayerId, ...)`
- Both `TopUp` and `TournamentReward` are distinct buckets.

Related tests use the same legacy field names and currently cover the general DTO validator/service behavior.

### Nusantara-branded wallet family
Files:
- `NusantaraDiamondTransferContracts.cs`
- `NusantaraDiamondWalletContracts.cs`
Findings:
- `NusantaraDiamondTransferRequest.recipientPlayerId`
- `NusantaraDiamondTransaction.counterpartyPlayerId`
- `NusantaraDiamondWalletSnapshot` has no owner Account ID field.
- Bucket enum uses `Purchased` and `TournamentPrize`, semantically corresponding to `TopUp` and `TournamentReward` but with a different serialized vocabulary.
- Transfer source/direction enums include compatibility aliases and validation rules.
- No dedicated EditMode test file for these Nusantara-branded transfer/wallet contracts was found in the inspected EditMode root listing.

## Finding 2 — no sender field is present in transfer requests
Both transfer request shapes omit the sender identity, which is correct. Sender must continue to be derived from the verified backend authentication context. Do not add `senderAccountId` as a client-controlled request property.

## Finding 3 — durable owner identity is not consistently represented
The wallet snapshot and ledger shapes do not consistently identify the owner using Nusantara Account ID. A transfer destination/counterparty field named `recipientPlayerId` / `counterpartyPlayerId` is ambiguous and could be mistaken for Unity Player ID.
Decision from Sections 43–46 remains:
- Unity Player ID is authentication identity / room ParticipantId.
- Nusantara Account ID is the durable owner key / transfer recipient key.
- Wallet balance, ledger, transfer sender and recipient references must use Nusantara Account ID.

## Finding 4 — avoid blind rename
The C# contracts are public serializable DTOs. Renaming public fields can break Unity JsonUtility/other serializers, test expectations, and any external transport implementation. A safe migration requires:
1. Repository-wide reference inventory (including non-C# serializers, JSON fixtures, docs, and any remote backend consumers).
2. One canonical DTO family and one canonical bucket enum vocabulary.
3. An explicit wire contract version or coordinated server/client rollout.
4. Atomic updates to DTOs, validators, service method names, transport, UI consumers, and tests.
5. Compatibility decision for existing serialized data; do not silently deserialize old playerId data into an AccountId field unless its provenance is proven.
6. Unity compilation and EditMode test execution before calling the source migration complete.

## Recommended canonical contract decision
- Canonical durable identifier field: `accountId`.
- Canonical transfer destination field: `recipientAccountId`.
- Canonical transaction counterparty field: `counterpartyAccountId`.
- No client-supplied sender field.
- Canonical bucket vocabulary should match the established product/business rules: TopUp and TournamentReward. If a new API wire version is needed, map the legacy Purchased/TournamentPrize values explicitly at a versioned boundary; do not rely on enum integer equivalence alone.
- Both TopUp and TournamentReward diamonds remain transferable. Their original bucket/source is preserved on debit and credit ledger postings for audit. Ordinary matches still grant no diamonds.
- Wallet snapshots should include the authenticated owner's canonical `accountId` only if the API contract requires it; otherwise ownership can be implicit from the authenticated /me route. If included, the backend must derive it, never accept it as a client-supplied owner selector.

## Findings about service and transport
- `DiamondWalletService` is client-side orchestration only.
- `IDiamondWalletTransport` has no production implementation in the reviewed source.
- Sender identity is documented as server-derived.
- Service does not optimistically edit balances and expects idempotent request ID reuse on retries.
- These are useful constraints, but they do not create a production wallet endpoint or server authority.

## No source changes in this section
No C# source, tests, scenes, prefabs, serialized Unity assets, or package manifest were modified in this section. This avoids an unsafe partial migration while the duplicate DTO families and repository-wide consumers remain unresolved.

## Verification limits
- GitHub recursive tree enumerated 82 tracked C# files.
- Wallet-related source/test files listed in Scope were fetched and reviewed.
- Full-content scan of all 82 files could not complete due tool-call limits.
- No Unity compile, NUnit execution, serializer compatibility test, backend test, or Android build was performed.

## Outcome
**Section 47 audit findings documented; source migration deferred pending full reference inventory and canonical DTO decision.**

## Next step
Section 48 should consolidate the duplicate wallet contract families into one versioned canonical contract, starting with a complete reference scan and a serializer-safe migration plan. Only then update C# and tests as one coordinated change.
