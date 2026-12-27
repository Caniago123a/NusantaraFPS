# WP-B Section 68 — legacy identity namespace audit and migration preflight

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`  
Status: REPOSITORY-ONLY AUDIT / PREFLIGHT DESIGN. No live database was queried.

## 1. Purpose

Establish what the repository proves, what it does not prove, and the safe read-only checks required before any Account ID migration. This section does not infer the contents or deployment state of an external database.

## 2. Repositories and contracts re-inspected

- `Backend/postgres/001_wallet_schema.sql`
- `Backend/postgres/002_economy_canonical_ledger_schema.sql`
- `Docs/WP_B_BACKEND_BATCH_IDENTITY_RESOLUTION_CONTRACT_2026-12-27.md`
- `Docs/WP_B_ACCOUNT_IDENTITY_MAPPING_CONTRACT_2026-12-27.md`
- `Docs/ACCOUNT_DATABASE_SCHEMA_IDENTITY_MAPPING_SESSION_PERSISTENCE_MIGRATION_GATE_3_2.md`
- `Docs/WP_B_WALLET_ACCOUNT_ID_DATABASE_MIGRATION_DESIGN_2026-12-27.md`
- `Docs/WP_B_CANONICAL_ACCOUNT_REGISTRY_WALLET_IDENTITY_MIGRATION_ALIGNMENT_2026-12-27.md`
- Current Master Project Bible.

## 3. Namespace findings — repository evidence only

| Domain / field | What repository says | Migration treatment |
|---|---|---|
| `game_account_id` | Canonical durable internal account key in Gate 3.2 blueprint | Target owner key |
| `NusantaraAccountId` / API `accountId` | Semantic/API name for same durable account ID | Same key; no second UUID |
| Unity Authentication Player ID | Verified provider principal; maps server-side to Account ID | Keep in identity mapping domain; never wallet owner |
| Multiplayer `ParticipantId` | Unity Player ID for current session | Session identity only |
| Wallet migration 001 `player_id`, `sender_player_id`, `recipient_player_id` | Draft comments intend stable Account ID, but actual stored values are unknown | Do not assume; prove namespace before use |
| Economy migration 002 `actor_player_id` and `player_id` columns | Draft comments intend stable Account ID, but columns are TEXT and have no canonical account FK | Do not cast or rename until proven |
| Public ID / display name / device ID / room code | Explicitly not trusted account identity | Never use for ownership mapping |

The repository contains no live rows, applied-migration registry, deployment inventory, or evidence that either wallet SQL draft has ever been executed. Therefore the actual namespace of any deployed values and deployment state remain **unknown**.

## 4. Exact owner-column inventory in migration drafts

Migration 001:
- `wallet_balances.player_id`
- `wallet_transfers.sender_player_id`
- `wallet_transfers.recipient_player_id`
- `wallet_ledger.player_id`

Migration 002:
- `economy_transactions.actor_player_id`
- `economy_wallet_balances.player_id`
- `economy_ledger_entries.player_id`
- `verified_store_purchases.player_id`
- `verified_tournament_awards.player_id`
- `economy_store_orders.player_id`

All are draft SQL text fields; names/comments are not proof of actual row semantics. The exact table/column presence must be discovered from the target database catalog.

## 5. Identity mapping contract reaffirmed

Client self-resolution:
- Authenticated caller sends only the current Unity Authentication idToken as bearer credential.
- Backend verifies signature, claims and configured project/environment scope.
- Backend derives Unity Player ID from verified token claims.
- Backend atomically resolves/creates one stable account mapping.
- Client does not submit either side of an arbitrary identity pair.

Trusted room batch resolution:
- Internal service only, using authenticated service credentials.
- Membership list must originate from a trusted server-side session authority, not an ordinary client assertion.
- The exact Unity server-side membership source remains an implementation gate.

Account registry:
- Existing Gate 3.2 model uses `game_accounts` and `provider_identities`.
- Do not create a parallel account registry or infer one-to-one reverse mapping policy without approval.
- Linking, recovery and account merge require verified recovery policy and append-only audit.

## 6. Read-only preflight plan (PostgreSQL draft target)

These are operator-run inspection templates, not a migration and not verified against a selected PostgreSQL server version. Run only with approved read-only access on the actual target environment.

### A. Establish server and database identity
```sql
SELECT version();
SELECT current_database(), current_user, current_schema();
```

### B. Inspect migration registry candidates
First identify the deployment tool and its actual migration registry. Do not assume a table name such as `schema_migrations` or `flyway_schema_history`. Inspect that tool's documented registry read-only and export applied versions/checksums.

### C. Inspect actual tables and owner columns
```sql
SELECT table_schema, table_name, column_name, data_type, is_nullable
FROM information_schema.columns
WHERE table_schema NOT IN ('pg_catalog', 'information_schema')
  AND (
    column_name IN (
      'player_id','sender_player_id','recipient_player_id',
      'actor_player_id','account_id','game_account_id',
      'unity_player_id','provider_subject'
    )
  )
ORDER BY table_schema, table_name, ordinal_position;
```

### D. Inspect foreign keys and unique constraints
```sql
SELECT tc.table_schema, tc.table_name, tc.constraint_name,
       tc.constraint_type, kcu.column_name,
       ccu.table_schema AS foreign_table_schema,
       ccu.table_name AS foreign_table_name,
       ccu.column_name AS foreign_column_name
FROM information_schema.table_constraints tc
LEFT JOIN information_schema.key_column_usage kcu
  ON tc.constraint_name = kcu.constraint_name
 AND tc.constraint_schema = kcu.constraint_schema
LEFT JOIN information_schema.constraint_column_usage ccu
  ON tc.constraint_name = ccu.constraint_name
 AND tc.constraint_schema = ccu.constraint_schema
WHERE tc.constraint_type IN ('FOREIGN KEY','UNIQUE','PRIMARY KEY')
ORDER BY tc.table_schema, tc.table_name, tc.constraint_name, kcu.ordinal_position;
```

### E. Inspect dependencies before any rename
Inventory views, materialized views, triggers, routines, row-level security policies, grants, application queries, reporting jobs and external consumers. Catalog queries alone cannot find SQL strings or external consumers; combine catalog export with backend/deployment inventory.

### F. Data profiling only after the exact schema is confirmed
For each confirmed owner column, collect:
- total row count;
- NULL/empty count;
- distinct owner count;
- duplicate composite wallet keys;
- orphan count against the verified account registry;
- counts by independently verified namespace/mapping status;
- per-account/per-bucket balance and ledger reconciliation.

Do not classify a value as UUID, Unity Player ID or Account ID from string shape alone. Do not publish raw identifiers in reports; use restricted access and aggregate counts or keyed pseudonymous references.

## 7. Stop conditions

Stop the migration work if:
- deployment state or migration checksums are unknown;
- schema differs from the reviewed draft;
- a column contains mixed, unknown or conflicting identity namespaces;
- an owner cannot be mapped with trusted evidence;
- duplicate provider mappings or account ownership conflicts exist;
- backup restore has not been rehearsed;
- ledger and balance totals do not reconcile;
- backend consumers or privileges/dependencies are not inventoried;
- database provider/version or migration owner is not approved.

Do not rename, cast, delete, merge, auto-map, dual-write or enable wallet writes under any stop condition.

## 8. Migration path decision

No Path A (clean database / unapplied drafts) or Path B (already-applied schema) is selected. The repository cannot establish which path is true. The next action is an authorized operator read-only environment inventory, followed by a reviewed decision record containing database engine/version, migration tool, applied versions/checksums, schema catalog snapshot, owner-column namespace evidence, backup-restore evidence and accountable approver.

## 9. Economy invariants unchanged

- TopUp and TournamentReward diamonds are both transferable between players.
- Source bucket/provenance must remain unchanged and auditable through transfer.
- Ordinary matches do not award diamonds.
- Unity Player ID is never used as the wallet owner key.

## 10. Changes and verification

- Added this Section 68 report and a matching Master Project Bible entry only.
- No SQL migration, database query against a live environment, schema, backend, API, C# code, tests, fixtures, UI or Unity asset was changed.
- The SQL snippets above were authored as inspection templates; they were not executed or parser-validated.
- No database deployment, backend deployment, Unity compile/EditMode test, Android build or live wallet transfer was performed.
- Wallet and account registry remain design-only and non-operational.
