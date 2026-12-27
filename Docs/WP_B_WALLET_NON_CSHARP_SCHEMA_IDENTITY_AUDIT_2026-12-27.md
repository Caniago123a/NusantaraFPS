# WP-B — Wallet non-C# reference and schema identity audit (Section 53)

Date: 2026-12-27
Branch: `feature/faksi-skenario-nusantara`

## Scope and limits

Inspected the feature-branch recursive Git tree (226 tracked paths; `truncated=false`) and focused on wallet/economy non-C# artifacts:
- `Docs/DIAMOND_TRANSFER_BACKEND_SERVICE_CONTRACT.md`
- `Docs/DIAMOND_WALLET_BACKEND_API.md`
- `Docs/DIAMOND_WALLET_OPENAPI.yaml`
- `Docs/DIAMOND_WALLET_UI_FLOW.md`
- `Docs/TOURNAMENT_AND_DIAMOND_ECONOMY.md`
- `Docs/WALLET_BACKEND_TRANSACTION_ENGINE_GATE_1_2.md`
- `Docs/WALLET_BACKEND_SECURITY_TEST_PLAN.md`
- `Docs/WALLET_UNITY_CLIENT_INTEGRATION_PLAN.md`
- `Docs/GOOGLE_PLAY_TOPUP_VERIFICATION_FULFILLMENT_GATE_1_4.md`
- `Docs/BACKEND_ECONOMY_WALLET_IMPLEMENTATION_BLUEPRINT_GATE_1_0.md`
- `Backend/postgres/TRANSFER_TRANSACTION.md`
- `Backend/postgres/001_wallet_schema.sql`
- `Backend/postgres/002_economy_canonical_ledger_schema.sql`

This is a focused audit of wallet/economy artifacts, not an exhaustive line-by-line scan of every non-C# file or external consumer. One attempted path `Docs/WALLET_API_IDENTITY_INTEGRATION.md` was not found (404); it is not treated as an existing artifact.

## Confirmed findings

1. Several older design documents still used `recipientPlayerId` and `Purchased/TournamentPrize` terminology, while the approved Section 51 v1 API uses `recipientAccountId` and exact bucket strings `TopUp/TournamentReward`.
2. `Docs/DIAMOND_TRANSFER_BACKEND_SERVICE_CONTRACT.md` had the most direct stale wire conflict: client request fields `recipientPlayerId` and `bucket`, and legacy bucket values. It has now been aligned with v1 names and sender-derived identity.
3. `Docs/TOURNAMENT_AND_DIAMOND_ECONOMY.md` described ledger owner as `playerId`. Its ledger identity wording is now `accountId`, optional `counterpartyAccountId`, and transfer request `recipientAccountId`.
4. SQL drafts use canonical storage bucket enums `top_up` and `tournament_reward`, which align semantically with v1 TopUp and TournamentReward.
5. Both SQL drafts use column names `player_id` / `sender_player_id` / `recipient_player_id` / `actor_player_id`. These names are ambiguous against the identity contract separating Unity Player ID from stable Nusantara Account ID. They must mean the stable internal Nusantara Account ID for wallet ownership/actors, never Unity Authentication Player ID. The draft files now carry an explicit warning and additive-migration gate; no SQL column or schema behavior was changed.
6. `Backend/postgres/TRANSFER_TRANSACTION.md` already states that sender is server-derived and the database design is not deployed.
7. `Docs/WALLET_BACKEND_TRANSACTION_ENGINE_GATE_1_2.md` documents `top_up` and `tournament_reward` as canonical storage values and treats Purchased/TopUp and TournamentPrize/TournamentReward as legacy labels. This is consistent with the API vocabulary when adapters are explicit.
8. `Docs/DIAMOND_WALLET_UI_FLOW.md` preserves separate TopUp and TournamentReward balances and same-bucket transfer provenance.
9. The Google Play and tournament documents continue to gate real-money top-up and prize flows on provider, platform, policy, and legal review.
10. No wallet JSON fixture or serializer configuration was established in the focused files. No actual production API, backend, or database exists based on the inspected artifacts.

## Changes made

- Updated `Docs/DIAMOND_TRANSFER_BACKEND_SERVICE_CONTRACT.md` to use `recipientAccountId`, `sourceBucket`, and v1 bucket values; clarified sender AccountId comes only from verified auth; aligned success response privacy and legacy aliases.
- Added a Section 53 alignment note to that transfer service contract.
- Updated `Backend/postgres/001_wallet_schema.sql` and `Backend/postgres/002_economy_canonical_ledger_schema.sql` comments to clarify legacy `player_id` columns must store stable internal Nusantara Account IDs, never Unity Player IDs, and any rename must be additive before deployment.
- Updated the ledger identity fields in `Docs/TOURNAMENT_AND_DIAMOND_ECONOMY.md` to `accountId` and optional `counterpartyAccountId`, and clarified the transfer recipient field.
- No SQL DDL, C# source, tests, JSON schema, endpoint, or runtime implementation changed.

## Remaining migration gates

- Before SQL deployment, decide whether to introduce a new additive migration renaming legacy `*_player_id` columns to `*_account_id`, update constraints/indexes/functions, and prove migration/rollback on a disposable database.
- Confirm every legacy `Purchased/TournamentPrize` consumer and map it explicitly to `TopUp/TournamentReward`; never use enum integer equivalence.
- Finish a complete non-C# repository sweep for JSON/YAML/assets and external consumers before removing or obsoleting duplicate DTO families.
- Pin a concrete serializer and add exact v1 JSON golden payload tests.
- Implement trusted identity resolution and backend transaction service before any wallet operation is enabled.

## Economy and security invariants preserved

- Both TopUp and TournamentReward diamonds are transferable.
- Transfer debit and credit preserve the exact same source bucket.
- Ordinary matches do not grant diamonds.
- Sender is server-derived from verified authentication.
- Transfer response does not expose recipient wallet balance or ledger.
- No real-money transactions are enabled by this audit.

## Validation not performed

- No SQL migration was executed or tested against PostgreSQL.
- No OpenAPI/YAML validator was run.
- No serializer/golden-payload tests, Unity compile, NUnit run, backend deployment, Android build, or online 5v5 test was performed.
- The audit does not establish that every non-C# artifact or external consumer has been found.

## Outcome

Section 53 completes a focused non-C# wallet/economy reference and schema identity audit. It fixes direct documentation conflicts with the approved v1 contract and flags SQL identifier semantics without changing schema behavior. Runtime wallet migration remains gated on the full consumer sweep, serializer decision, and trusted backend.
