# WP-B — Branch-specific wallet C# reference inventory (2026-12-27)

## Scope and method
Branch: `feature/faksi-skenario-nusantara`.

- Read the current branch recursive Git tree; GitHub returned `truncated=false`.
- Enumerated **75 tracked C# files** (not 82; the earlier Section 47 estimate was incorrect and is superseded by this tree count).
- Fetched and scanned all 75 C# file contents in deterministic batches for:
  `DiamondWallet`, `DiamondTransfer`, `DiamondLedger`, `NusantaraDiamond`, `recipientPlayerId`, `counterpartyPlayerId`, `playerId`, `accountId`, and `recipientAccountId`.
- Inspected the wallet DTO/service/transport and wallet tests in full in this and the preceding section.
- This is a complete inventory of tracked C# files in the observed branch tree at the time of this audit. It does not cover untracked local files, Git LFS objects not returned as source, external consumers, or all non-C# serializer fixtures/configuration.

## Direct wallet DTO consumers found
The following files directly reference the legacy wallet DTO family or fields:

1. `Assets/Scripts/Economy/DiamondWalletContracts.cs` — declarations for `DiamondWalletSnapshot.playerId`, `DiamondTransferRequest.recipientPlayerId`, `DiamondLedgerEntry.playerId`, validator property/error naming.
2. `Assets/Scripts/Economy/DiamondWalletService.cs` — factory method argument and assignment use `recipientPlayerId`; typed against the general wallet DTO family.
3. `Assets/Scripts/Economy/IDiamondWalletTransport.cs` — transport methods typed to the general wallet DTO family.
4. `Assets/Scripts/Economy/NusantaraDiamondTransferContracts.cs` — `NusantaraDiamondTransferRequest.recipientPlayerId`.
5. `Assets/Scripts/Economy/NusantaraDiamondWalletContracts.cs` — `NusantaraDiamondTransaction.counterpartyPlayerId`; separate snapshot/history types.
6. `Assets/Tests/EditMode/DiamondWalletContractsTests.cs` — tests instantiate/read/write legacy recipient field and wallet contracts.
7. `Assets/Tests/EditMode/DiamondWalletServiceTests.cs` — service/transport fake and assertions use legacy DTO types and recipient field.

No other tracked C# file in the 75-file branch tree contained a direct wallet DTO/type or legacy wallet recipient/counterparty field reference.

## Related identity fields that must NOT be blindly renamed
Other tracked C# files contain `playerId` fields for player profile, progression, inventory, achievement, leaderboard, season, or entitlement records, including:
- `NusantaraPlayerInventorySnapshot.cs`
- `NusantaraWeaponEntitlement.cs`
- `PlayerAchievementHistoryEntry.cs`
- `PlayerCareerStatistics.cs`
- `PlayerLeaderboardEntry.cs`
- `PlayerProfile.cs`
- `PlayerProfileSummary.cs`
- `PlayerSeasonAward.cs`
- `PlayerTournamentProfile.cs`
and their corresponding player tests.

These are separate profile/progression contracts. Their identity semantics must be individually reconciled with the AccountId mapping decision; do not run a global text replacement from `playerId` to `accountId`. Room contracts already explicitly use stable `AccountId` and Unity `ParticipantId`.

## Findings and migration boundary
- The wallet DTO migration's direct C# blast radius is bounded to the seven files listed above in this branch snapshot.
- The wallet service and transport are coupled to the general `DiamondWallet*` family. It is the practical migration anchor unless a separate versioned adapter is deliberately chosen.
- The Nusantara-branded DTO family is currently not wired into the inspected wallet service/transport. It is still public source and may be used by non-C# or external consumers, so it must be deliberately retired, adapted, or retained as a clearly versioned boundary—not silently deleted.
- Bucket mapping remains explicit: `TopUp` ↔ `Purchased`, `TournamentReward` ↔ `TournamentPrize`, only if the documented semantics and wire version confirm the mapping. Do not infer compatibility from enum integers.
- Canonical wallet owner/destination/counterparty identifiers remain `accountId`, `recipientAccountId`, and `counterpartyAccountId`. Sender is derived from verified backend authentication and must not appear in a client-controlled request.
- No automatic mapping from a Unity Player ID to Account ID is safe without trusted backend mapping/provenance.

## Recommended exact atomic source patch
When the API version/serialization policy is approved:
1. Update `DiamondWalletContracts.cs` to canonical AccountId fields and validator naming. Decide explicitly whether snapshot/ledger owner AccountId is included in wire payload or implied by authenticated `/me`.
2. Update `DiamondWalletService.cs` factory argument to `recipientAccountId` and preserve request ID reuse/idempotency behavior.
3. Update `IDiamondWalletTransport.cs` only if request/response type names or signatures actually change; preserve authenticated sender derivation.
4. Add explicit versioned adapter or deprecate the unused Nusantara-branded family after checking external/documentation references. Do not leave two mutable competing public contracts indefinitely.
5. Update both wallet test files and add tests for owner identity, transfer recipient AccountId, TopUp and TournamentReward transfer, no sender field, bucket provenance, ledger counterparty, and legacy payload handling.
6. Search all non-C# docs/OpenAPI/JSON fixtures and check serializer behavior before merging. A public field rename may change serialized property names.
7. Run Unity 6.3 compile and EditMode tests on the exact branch commit.

## No source changes
No C# source, tests, serialized assets, scene, prefab, package manifest, backend, database, or endpoint was modified. This section records the full tracked C# reference inventory only.

## Verification limits
- GitHub recursive tree: `truncated=false`, 75 tracked C# paths.
- All 75 tracked C# files fetched and scanned in batches.
- No Unity compile, NUnit execution, JSON serializer compatibility test, backend test/deployment, Android build, or online 5v5 test.
- External consumers and non-C# serialized payloads remain a separate gate.

## Outcome
**Section 49 inventory complete for all 75 tracked C# files in the observed feature branch. Direct wallet C# references are identified in seven files. Runtime migration is now better bounded but remains gated on wire-version and serializer compatibility decisions.**

## Next step — Section 50
Inspect the exact wallet DTO serialization shape and API/OpenAPI compatibility requirements, then prepare one atomic migration patch for the seven direct C# consumer files plus any confirmed non-C# consumers. Do not rename unrelated profile/progression `playerId` fields.
