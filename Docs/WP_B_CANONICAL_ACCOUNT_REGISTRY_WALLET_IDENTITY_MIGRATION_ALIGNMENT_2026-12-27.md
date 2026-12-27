# WP-B Section 67 — canonical account registry and wallet identity migration alignment

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`  
Status: DESIGN / REPOSITORY AUDIT ONLY — no database or migration was executed.

## 1. Objective

Align the wallet database owner key with the existing Nusantara account identity model without creating a second competing account identifier, confusing Unity Authentication Player IDs with durable game accounts, or rewriting historical wallet data without verified mapping.

## 2. Sources re-fetched

- `Backend/postgres/001_wallet_schema.sql`
- `Backend/postgres/002_economy_canonical_ledger_schema.sql`
- `Docs/WP_B_WALLET_ACCOUNT_ID_DATABASE_MIGRATION_DESIGN_2026-12-27.md`
- `Docs/WP_B_ACCOUNT_IDENTITY_MAPPING_CONTRACT_2026-12-27.md`
- `Docs/ACCOUNT_DATABASE_SCHEMA_IDENTITY_MAPPING_SESSION_PERSISTENCE_MIGRATION_GATE_3_2.md`
- Current Master Project Bible.

## 3. Canonical identity decision

Use one durable internal account key only:

- Database canonical key: `game_account_id UUID`, created and controlled by the trusted Nusantara backend.
- Product/API semantic name: `NusantaraAccountId` / `accountId`. These names refer to the same identifier; they must not become separate IDs or separate account registries.
- Provider principal: `UnityPlayerId` (Unity Authentication Player ID), verified from the provider credential by the backend. It is not a wallet owner key.
- Public player ID, display name, device ID, room code and client-generated IDs are not authentication credentials and cannot establish ownership.

The trusted Identity service resolves verified provider identity to exactly one active `game_account_id`. Wallet, profile, inventory, progression, tournament and statistics ownership must use that canonical account key through backend authorization.

## 4. Account registry minimum model

The existing Gate 3.2 blueprint remains the source design for:
- `game_accounts(game_account_id UUID PRIMARY KEY, lifecycle_state, created_at, updated_at, row_version, ...)`;
- `provider_identities(provider_key, provider_subject, game_account_id, verified/link lifecycle metadata)`;
- unique active provider mapping within the provider/project tenant scope;
- append-only security/audit events for linking, recovery, revocation and lifecycle changes.

Do not add a parallel `nusantara_accounts` table or a second UUID merely to match API naming. If implementation later chooses a different physical table name, it must preserve the same single-key semantics and be documented as a naming adapter, not another identity domain.

The exact lifecycle enum, provider list, session token format, recovery factors, unlink policy and retention remain unresolved. Do not invent them in SQL.

## 5. Wallet schema incompatibility found

Migration 002 is still a draft and currently stores owner references as `TEXT`:
- `economy_transactions.actor_player_id`;
- `economy_wallet_balances.player_id`;
- `economy_ledger_entries.player_id`;
- `verified_store_purchases.player_id`;
- `verified_tournament_awards.player_id`;
- `economy_store_orders.player_id`.

It does not declare foreign keys to a canonical account registry. These TEXT values must not be assumed to be UUIDs or stable Nusantara Account IDs solely from their column names or comments.

Migration 001 has separate legacy `wallet_*` tables and similarly ambiguous `player_id` columns. It remains reference-only; do not deploy it as a second authoritative wallet.

## 6. Required migration sequence

1. Determine whether either draft migration has ever been applied in any environment. Repository contents cannot answer deployment state.
2. Identify the actual meaning and provenance of every existing owner value in every affected table. If values are Unity Player IDs, mixed namespaces or unknown, stop and create a separately reviewed identity-resolution process.
3. Confirm database provider/version, schema state, constraints, dependencies, migration registry and a restorable backup.
4. Create/verify the canonical account registry and provider mapping under unique constraints before wallet backfill.
5. Build an explicit, auditable legacy-ID-to-`game_account_id` mapping dataset from trusted evidence. Never infer ownership from display name or device.
6. Classify rows as mapped, unmatched, duplicate, conflicting or ambiguous. Quarantine exceptions; do not auto-merge accounts.
7. Backfill using a new additive migration or controlled idempotent batch. Do not edit an already-applied migration and do not cast arbitrary TEXT values directly to UUID.
8. Add foreign keys and NOT NULL constraints only after all rows are proven mapped and orphan checks pass.
9. Update backend queries and API adapters in a coordinated release. The authenticated sender is resolved server-side; client-supplied `accountId` never overrides the principal.
10. Reconcile balances per account and bucket against posted ledger history, purchase receipts, tournament awards, transfers and reversals before cutover.
11. Run staging concurrency, duplicate/replay, recovery, rollback and backup-restore tests. Keep wallet writes disabled until all gates pass.

## 7. Cutover and rollback safeguards

- No dual-write to migration 001 and 002.
- No destructive rename/backfill against an unknown live schema.
- Preserve transaction IDs, idempotency keys, payload fingerprints, source bucket, ledger entries, timestamps, purchase evidence and tournament award references.
- Do not change TopUp or TournamentReward transferability. Both remain transferable, with source provenance preserved. Ordinary matches grant no diamonds.
- If any row cannot be mapped with trustworthy evidence, block cutover for the affected data; do not fabricate an owner.
- Rollback must preserve new audit/mapping evidence and must not silently revert ownership or discard transactions.

## 8. Acceptance tests required before implementation is considered complete

- A verified Unity Player ID resolves to exactly one active game account.
- Duplicate concurrent first-login requests cannot create two accounts or provider mappings.
- One provider subject cannot be linked to two active accounts.
- Client-supplied Account ID cannot change the authenticated wallet sender.
- Unknown, duplicate, conflicting and unmapped legacy IDs are detected and quarantined.
- Backfill is idempotent and preserves row counts, transaction keys and provenance.
- Every wallet/ledger/receipt/award owner FK resolves to the canonical account registry.
- Per-account/per-bucket balances reconcile exactly to posted ledger entries.
- No account merge occurs without an explicit reviewed recovery decision.
- Backup restore reproduces account mapping and economy consistency.

## 9. Open decisions and blockers

Still unresolved: database provider/version and deployment state; actual legacy ID namespace; provider tenant scope; account lifecycle policy; account linking/unlinking and recovery rules; privacy/legal retention; staging environment; migration ownership and operational runbook. These must be approved before executable migration SQL is authored.

## 10. Change and verification status

- Added this design report and a matching Master Project Bible entry only.
- No SQL migration, schema, table, index, trigger, role, grant, backend service, API endpoint, C# code, test, fixture, UI or Unity asset was changed.
- No database connection, SQL parser, migration execution, concurrency test, backend deployment, Unity compile/EditMode test, Android build or live wallet transfer was run.
- This report aligns and tightens the existing Gate 3.2 identity blueprint; it does not claim an account registry or wallet is operational.
