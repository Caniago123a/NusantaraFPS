# WP-B — Wallet database AccountId migration design (Section 54)

Date: 2026-12-27
Branch: `feature/faksi-skenario-nusantara`
Status: DESIGN ONLY — no executable migration SQL is added in this section.

## Objective

Define a safe path from ambiguous legacy SQL column names (`*_player_id` / `player_id`) to explicit stable Nusantara Account ID names, without confusing Unity Authentication Player IDs and without losing wallet balances, transaction idempotency records, ledger history, purchase records, or tournament award records.

## Source schemas inspected

- `Backend/postgres/001_wallet_schema.sql`
- `Backend/postgres/002_economy_canonical_ledger_schema.sql`
- `Backend/postgres/TRANSFER_TRANSACTION.md`
- Sections 43, 45, 46, 51 and 53 of the Master Project Bible and wallet contracts.

Both SQL files explicitly say they are design drafts and not deployed. No hosting provider, PostgreSQL server version, live database, or applied migration history is known.

## Canonical identity semantics

- `account_id`, `sender_account_id`, `recipient_account_id`, and `actor_account_id` always mean stable Nusantara Account IDs.
- Unity Authentication Player ID remains an authentication principal and is stored only in the dedicated identity-mapping domain, not as wallet owner or ledger owner.
- A backend must derive the sender Account ID from a verified Unity token and trusted account mapping. A request body cannot choose the sender.
- A recipient Account ID must be resolved/validated server-side.
- Never silently reinterpret existing player IDs. Before any rename, prove that stored values are Nusantara Account IDs; if the values are Unity Player IDs or mixed, stop and perform a separately reviewed identity remapping with an auditable mapping table.

## Exact rename inventory

### Migration 001 — `wallet_*`

| Table | Current column | Target column |
|---|---|---|
| `wallet_balances` | `player_id` | `account_id` |
| `wallet_transfers` | `sender_player_id` | `sender_account_id` |
| `wallet_transfers` | `recipient_player_id` | `recipient_account_id` |
| `wallet_ledger` | `player_id` | `account_id` |

Related index names also contain `player` wording. PostgreSQL column rename updates dependent index definitions, but does not necessarily rename the index objects. Index renaming is cosmetic and should be a separate explicit step only if operational naming consistency is required.

### Migration 002 — `economy_*` and fulfillment tables

| Table | Current column | Target column |
|---|---|---|
| `economy_transactions` | `actor_player_id` | `actor_account_id` |
| `economy_wallet_balances` | `player_id` | `account_id` |
| `economy_ledger_entries` | `player_id` | `account_id` |
| `verified_store_purchases` | `player_id` | `account_id` |
| `verified_tournament_awards` | `player_id` | `account_id` |
| `economy_store_orders` | `player_id` | `account_id` |

The migration 002 schema does not currently declare a separate Unity Player ID column in these tables. Do not add one to wallet records merely for convenience.

## Two deployment paths — choose only after checking migration history

### Path A: neither draft has ever been applied

If a clean database is confirmed and no consumer depends on the old names:
1. Review and amend the baseline SQL drafts before their first application, or replace them with a versioned initial schema that uses canonical AccountId names.
2. Re-run a clean database creation test using the selected PostgreSQL version.
3. Verify all primary keys, unique constraints, indexes, foreign keys, and backend SQL queries use the new names.
4. Record the exact schema version and checksums in the migration registry.
5. Do not ship both old and new baseline definitions into the same fresh install.

### Path B: any old draft has been applied to a database

1. Keep the applied migration file immutable.
2. Take and verify a restorable backup; test restore to a disposable database first.
3. Run preflight checks for every expected table and old/new column pair.
4. Verify every stored identity maps to a stable Nusantara Account ID. If not, stop; do not rename.
5. Apply a new numbered migration (proposed name: `003_wallet_account_id_columns.sql`) inside a reviewed transaction, renaming only known columns after checking schema state.
6. Update backend queries, prepared statements, views, functions, triggers, policies, grants, reporting jobs, and operational scripts in a coordinated release.
7. Verify row counts, balance totals by bucket, revisions, transaction keys, paired ledger totals, and foreign-key/constraint validity.
8. Run the rollback rehearsal on a restored copy. Rollback must rename columns only when target exists and old name does not; never overwrite or merge ambiguous columns automatically.
9. Deploy backend compatibility before enabling wallet writes. If old and new backend versions overlap, use a separately reviewed compatibility view/adapter or a coordinated downtime window; do not assume a column rename is transparent to old SQL clients.

## Preflight and stop conditions

Before either path:
- Confirm database provider and exact PostgreSQL major version.
- Inspect applied migration registry and schema catalog, not repository files alone.
- Confirm table/column presence, constraints, indexes, triggers, views, row-level security policies, grants and dependent functions.
- Check for duplicate/mixed identity namespaces and resolve them through trusted identity mapping.
- Confirm no table contains Unity Player IDs where Account IDs are expected.
- Stop if both old and new columns exist with conflicting values, if the schema differs from the expected draft, or if a migration is partially applied.
- Stop if backup restore has not been rehearsed.

## Data-preservation verification

For each wallet bucket:
- Compare row count before/after.
- Compare aggregate balance and per-account balance.
- Compare revision values and updated timestamps.
- Confirm no negative balances and no duplicate composite wallet keys.

For transfer and ledger history:
- Compare transfer count, request IDs, payload hashes, sender/recipient account pairs, amount, source bucket and timestamps.
- Compare ledger count and all debit/credit pairs.
- Verify each committed transfer's debit and credit have equal amount and identical source bucket.
- Confirm idempotency keys remain unique within the intended scope and retry records still resolve to the original result.

For fulfillment:
- Compare purchase token hashes, provider order IDs, transaction references and revocation timestamps.
- Compare tournament award IDs, tournament/match references and transaction links.
- Verify no purchase or award is credited twice.

For the whole economy:
- Recompute each account/bucket projection from posted ledger entries using the approved accounting semantics.
- Reconcile totals and investigate every difference; never "fix" a mismatch by manually changing balances.
- Confirm no ordinary match reward rows were introduced.

## SQL design cautions

- PostgreSQL DDL and dependency behavior must be verified on the selected server version. This document intentionally does not provide an executable `DO $$` rename script before the actual database catalog and migration state are known.
- A column rename is not a data conversion. It is safe only if the existing values already are stable Nusantara Account IDs.
- Renaming columns does not automatically update SQL strings in backend application code, external reporting, BI jobs, or clients.
- Existing primary-key and unique constraints may retain old constraint names; validate semantics first, rename names only if needed.
- Use a single transaction for a small reviewed rename set where supported and operationally safe; assess table locks and downtime before production.
- Do not run migrations from the Android client. Only a privileged deployment pipeline/operator may apply them.
- Do not put database credentials or privileged service keys in the repository.

## Rollback policy

- Rollback is allowed only if the new schema has not accepted writes that cannot be understood by the previous backend, or if a coordinated compatibility layer preserves both versions.
- After new writes, reverse column renaming alone may not restore compatibility; deploy a compatible backend/schema plan first.
- Never drop either old or new identity columns during rollback.
- Never infer AccountId↔UnityPlayerId mappings from string shape, display name, or client-supplied values.
- Any actual identity remapping requires a separately versioned, audited migration with row-level reconciliation and explicit approval.

## Acceptance checklist before implementation

- [ ] Provider and PostgreSQL major version selected.
- [ ] Migration registry and live schema inspected.
- [ ] AccountId semantics proven for every stored identity value.
- [ ] Backup and restore rehearsal passed.
- [ ] Backend SQL dependency inventory complete.
- [ ] Path A or Path B explicitly selected.
- [ ] Migration and rollback tested on disposable copy.
- [ ] Wallet balance, revision, ledger, transfer, purchase, and award reconciliation passed.
- [ ] Security review and operational approval recorded.

## Not performed

- No executable SQL migration 003 was created.
- No database was created, connected to, queried, migrated, or tested.
- No schema provider/version was selected.
- No C# source, serializer, endpoint, backend service, Unity project, or Android build was changed or tested.

## Outcome

Section 54 provides a controlled migration design and exact rename inventory. It does not authorize running a migration. The next gate is to complete non-C# repository dependency discovery and choose the database provider/version; only then can an executable migration and rollback script be authored and tested.
