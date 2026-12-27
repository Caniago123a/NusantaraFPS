# WP-B — Gate 1.2 / Gate 1.3 canonical AccountId v1 alignment (Section 56)

Date: 2026-12-27
Branch: feature/faksi-skenario-nusantara
Status: documentation alignment and architecture decision record only.

## Objective

Resolve the conflicting wallet identity and wire-contract terminology found in the Section 55 audit. Establish one canonical persistence identity, one transaction model for future writes, and one v1 API shape before any backend or Unity client implementation.

## 1. Canonical architecture decision

For future wallet/economy mutations, migration 002's economy transaction model is the intended canonical design:
- economy_transactions
- economy_wallet_balances
- economy_ledger_entries
- economy_outbox

Migration 001's wallet_transfers / wallet_balances / wallet_ledger remains a legacy reference/prototype draft and must not be activated as a second authoritative wallet writer. This is an implementation-planning decision only. The repository does not establish whether either SQL draft has ever been applied to a real database; do not rewrite an applied migration or assume deployment state.

## 2. Canonical identity semantics

- Stable Nusantara Account ID is the durable wallet owner and ledger owner.
- Persistence names: account_id, actor_account_id, sender_account_id, recipient_account_id.
- API v1 names: accountId and recipientAccountId.
- Unity Authentication Player ID is an authentication subject only. Backend verifies the provider credential and resolves the subject to a stable Nusantara Account ID through a trusted mapping.
- Client-supplied sender identity is never authoritative and is not part of the transfer request.
- Existing *_player_id SQL columns remain ambiguous until the actual stored values are proven to be stable Nusantara Account IDs. No automatic reinterpretation or blind rename is authorized.

## 3. Gate 1.2 transaction-engine alignment

Updated Docs/WALLET_BACKEND_TRANSACTION_ENGINE_GATE_1_2.md:
- Added the Section 55 architecture decision: migration 002 is the intended canonical future writer; migration 001 is not a parallel authoritative writer.
- Clarified that authentication resolves a stable Nusantara Account ID.
- Replaced legacy persistence references in transaction and locking design with account_id and actor_account_id.
- Set idempotency uniqueness scope to (actor_account_id, operation, idempotency_key).
- Defined the v1 wire authority as the backend API and matching OpenAPI contract.
- Preserved same-bucket transfer, append-only ledger, idempotency, deterministic locking, overflow safety, commit-before-success, outbox, and reconciliation requirements.

## 4. Gate 1.3 API/identity alignment

Updated Docs/WALLET_API_IDENTITY_INTEGRATION_GATE_1_3.md:
- Explicitly superseded the earlier incompatible draft shape using playerId, recipientPlayerId, bucket, and snake_case wallet balances.
- Wallet response fields are accountId, topUpBalance, tournamentRewardBalance, and revision.
- Transfer request fields are requestId, recipientAccountId, sourceBucket, and amount.
- Idempotency-Key header must exactly equal requestId.
- sourceBucket values are exact case-sensitive strings TopUp and TournamentReward; integer enum values and legacy bucket alias are not v1.
- Successful transfer returns senderWallet only; never disclose recipient wallet balance.
- recipientAccountId represents a stable Nusantara Account ID resolved through the approved server-side public-account lookup flow.
- A proposed transfer-status endpoint remains outside the current approved OpenAPI surface and requires a reviewed API change before implementation.
- No sender identity is accepted from client; backend derives it from verified authentication and trusted account mapping.

## 5. Economy decisions retained

- Both TopUp and TournamentReward diamond balances are transferable.
- Transfer debit and credit remain in the exact same source bucket; provenance is never converted or erased.
- Ordinary matches grant no diamonds.
- TopUp credit requires trusted Google Play verification; tournament reward credit requires trusted finalized award verification.
- No public client endpoint may directly mint diamonds.

## 6. Verification and implementation gates

Documentation edits were committed and fetched again from the feature branch. The source changes are documentation only.

Still required before implementation:
1. Select identity provider and validate its official token verification profile.
2. Select backend host, database provider, and PostgreSQL version.
3. Inspect actual database migration history/catalog and prove identity namespace of stored rows.
4. Complete account registry and foreign-key/tombstone design.
5. Choose serializer and migrate C# DTOs/transport as a coordinated versioned change.
6. Implement one canonical transaction service and enforce ledger immutability/transfer pairing.
7. Run OpenAPI validation, PostgreSQL migration tests, concurrency/failure-injection/security tests, and Unity/Android integration tests.

## 7. Not performed

- No SQL migration or schema was changed or executed.
- No database provider, server, endpoint, or account registry was deployed.
- No API server, token verifier, serializer, C# DTO, Unity runtime, or Android client code was changed.
- No OpenAPI validator, PostgreSQL test, Unity compile, NUnit, Play Mode, Android build, or online 5v5 test was run.
- Wallet transfer, TopUp, tournament credit, and live economy are not active.

## Outcome

Section 56 resolves the documentation conflict and records the canonical architecture for future implementation. It does not establish a production-ready backend or authorize live transactions.
