# WP-B — Backend wallet/account schema audit (2026-12-27)

## Scope and method
Branch audited: feature/faksi-skenario-nusantara.

Inspected:
- Docs/DIAMOND_WALLET_BACKEND_API.md
- Docs/DIAMOND_WALLET_OPENAPI.yaml
- Assets/Scripts/Economy/DiamondWalletContracts.cs
- Assets/Scripts/Multiplayer/Contracts/NusantaraRoomIdentityBinding.cs
- Packages/manifest.json
- Docs/WP_B_BACKEND_BATCH_IDENTITY_RESOLUTION_CONTRACT_2026-12-27.md

Probed expected backend implementation paths:
- Backend/README.md
- Backend/schema.sql
- Backend/migrations/001_initial_schema.sql
- Backend/openapi.yaml

All four path probes returned GitHub 404 on the audited branch. This confirms those expected files are not present at those paths; it is not a claim that every possible backend-related artifact anywhere in the repository was exhaustively enumerated.

## Findings
1. No backend SQL schema, migration, backend README, or backend OpenAPI implementation file was found at the probed Backend/ paths.
2. The wallet API and OpenAPI are explicitly drafts. The OpenAPI server URL is a placeholder ending in example.invalid; no production endpoint is configured.
3. Wallet documentation previously used ambiguous player_id/playerId and recipientPlayerId naming, while Section 43–45 identity decisions define two distinct identifiers:
   - Unity Player ID = authentication principal / room ParticipantId.
   - Nusantara Account ID = stable account / durable owner key.
4. Current Unity DTO source `Assets/Scripts/Economy/DiamondWalletContracts.cs` still exposes legacy serialized fields `playerId` and `recipientPlayerId`, including `DiamondWalletSnapshot.playerId`, `DiamondTransferRequest.recipientPlayerId`, and `DiamondLedgerEntry.playerId`.
5. No wallet transport implementation or production backend is established by the inspected documents. The wallet contract itself says the interface has no HTTP implementation and is not connected to a production endpoint.
6. Existing room identity binding consumes AccountId and ParticipantId separately and validates exact roster/session/assignment/spawned identity sets. This supports keeping the durable wallet key distinct from Unity's session identity.

## Decisions applied
- Canonical durable owner key for wallet balance, ledger, sender, and recipient references is Nusantara Account ID.
- Updated `Docs/DIAMOND_WALLET_BACKEND_API.md` to use accountId / recipientAccountId and account_id terminology, and documented the client DTO migration gate.
- Updated `Docs/DIAMOND_WALLET_OPENAPI.yaml` to use accountId and recipientAccountId and added the identity distinction note.
- Sender identity remains server-derived from a verified Unity identity mapping; no senderAccountId is accepted in a client request.
- Unity Player ID remains only in the dedicated authentication identity mapping record. It must not be used as wallet owner or transfer-recipient key.
- No second account system or parallel wallet identity table is introduced.

## Deferred changes
The C# DTO fields were deliberately not renamed in this audit. Renaming public serialized fields without auditing every reference, transport serializer, UI binding, tests, and migration compatibility could break existing client code. The next source-change pass must search all references and update the contract atomically, then compile and test in Unity.

No SQL migration or backend source was added because there is no verified backend runtime/provider/database selected and no schema source to extend. Do not invent production schema files before choosing and validating the backend architecture.

## Required canonical data model (logical, not executable SQL)
- `accounts`: stable Nusantara Account ID and account lifecycle/status.
- `unity_account_identity`: configured Unity project/environment + Unity Player ID -> Nusantara Account ID; unique active mapping per Unity principal; audited link/revoke lifecycle.
- `wallet_balances`: Account ID + diamond bucket -> non-negative integer balance and revision.
- `diamond_ledger`: Account ID, bucket, operation, positive amount, transfer/reference ID, idempotency metadata, timestamp; append-only.
- `diamond_transfers`: sender Account ID, recipient Account ID, source bucket, amount, idempotency key, state and timestamps.
- Any transfer debit/credit pair must be atomic and retain the same source bucket (TopUp or TournamentReward).
- Unique constraints, foreign keys, concurrency control, append-only ledger permissions, and transaction boundaries must be specified in the eventual provider-specific migration.

## Follow-up implementation checklist
1. Search every C# reference to `playerId`, `recipientPlayerId`, and wallet DTO fields.
2. Design a safe recipient lookup contract that returns a canonical Nusantara Account ID without disclosing private account data.
3. Rename DTOs/wire fields in one compatibility-reviewed change and update serializers/UI/tests together.
4. Select a backend provider only after reviewing free-tier quotas, database durability, server-only secret handling, backups, and operational cost.
5. Produce provider-specific migrations with unique constraints and atomic transfer transaction tests.
6. Add integration tests for identity mapping, wallet owner resolution, both transferable diamond buckets, idempotency, concurrent transfers, reversals, and account restriction.
7. Deploy only to a non-production environment and test with disposable accounts before any real purchase or transfer.

## Not verified
No database exists or was connected through this audit. No backend code, SQL migration, provider, project, endpoint, secret, payment integration, Unity compilation, NUnit test run, backend test, deployment, live multiplayer session, or Android build was performed.

## Outcome
**Section 46 audit and documentation alignment complete; backend implementation remains deferred.**
