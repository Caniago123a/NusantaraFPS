# WP-B Section 69 — wallet migration readiness gate and safe cutover decision matrix

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`  
Status: DESIGN / REPOSITORY AUDIT ONLY. No live database or deployment was inspected.

## 1. Purpose

Define objective GO / NO-GO criteria for introducing the canonical economy schema and Account ID ownership safely. Section 69 does not select a migration path because repository files cannot prove whether a remote database exists or whether either draft has been applied.

## 2. Evidence re-fetched

- Master Project Bible (including Sections 67–68)
- Section 68 legacy identity namespace audit and preflight
- Section 67 canonical account registry alignment
- Section 66 atomicity and ledger integrity design
- Section 65 idempotency retention/reconciliation contract
- `Backend/postgres/001_wallet_schema.sql`
- `Backend/postgres/002_economy_canonical_ledger_schema.sql`

## 3. Current repository facts

- Migration 001 is explicitly marked design-only and is a separate `wallet_*` schema.
- Migration 002 is explicitly marked design-draft-only and is the planned canonical economy model with transaction envelope, append-only ledger, balance projection and outbox.
- Both drafts contain ambiguous legacy `player_id` / `actor_player_id` TEXT ownership columns and do not yet reference the canonical `game_accounts` registry through foreign keys.
- Neither file proves deployment state, live schema state, production data namespace, backup readiness or operational ownership.
- Migration 001 must not be activated as a second wallet engine or dual-written with migration 002.

## 4. Decision matrix

| Evidence from authorized environment | Decision | Permitted next work |
|---|---|---|
| Confirmed no target DB / no migration applied; clean isolated environment | CLEAN-BOOTSTRAP candidate, not automatic GO | Review schema, account registry FK design, privileges and staging plan |
| Confirmed migration 002 applied with exact checksum and schema matches | EXISTING-CANONICAL candidate | Additive-only follow-up migration after dependency/data audit |
| Migration 001 applied, migration 002 not applied | LEGACY-ONLY HOLD | Design a reviewed forward migration; preserve old history; no dual-write |
| Both 001 and 002 applied, or both wallet engines contain data | DUAL-SCHEMA INCIDENT HOLD | Freeze writes, reconcile all records and determine one authority under operator review |
| Migration registry/checksum unknown, schema drift, mixed owner IDs, unexplained rows | UNKNOWN / NO-GO | Read-only investigation and quarantine; no DDL or data mutation |
| Live rows cannot be mapped to verified game accounts | OWNERSHIP CONFLICT / NO-GO | Trusted identity resolution and manual reviewed exception workflow |

A candidate label is not authorization to run SQL. The accountable database owner must approve the selected path in a separate decision record.

## 5. Mandatory GO gates

All gates must pass; a single failure means NO-GO.

### Gate A — environment and migration provenance
- Database engine/version, environment, cluster/database identity and migration tool confirmed.
- Applied migration versions and checksums exported from the actual migration registry.
- Exact live schema/catalog snapshot compared with the expected migration history.
- Database owner, application owner and change approver identified.

### Gate B — identity and ownership
- Canonical `game_accounts.game_account_id` registry exists or its approved bootstrap is staged.
- Provider identity mapping is unique within the agreed provider/project tenant scope.
- Every wallet, ledger, purchase, award and order owner is mapped using trusted evidence.
- Unknown, duplicate, conflicting and unmapped rows are quarantined; no name/device-based matching.
- Verified Unity Player ID is resolved server-side and never used as the wallet owner key.

### Gate C — economy and ledger integrity
- Ledger is the financial history; balance table is only a projection.
- Every posted transfer has balanced debit/credit postings in the same bucket and amount.
- Source provenance is preserved: TopUp and TournamentReward are independently tracked and both remain transferable.
- Per-account/per-bucket projection equals the replay/reconciliation result of posted ledger entries.
- Idempotency uniqueness, payload mismatch behavior, duplicate in-flight handling and transaction atomicity are verified.
- Ordinary matches award no diamonds.

### Gate D — database safety and operations
- Restorable backup exists and restore rehearsal has succeeded in an isolated environment.
- DDL lock duration, table size, index strategy, transaction duration and maintenance window reviewed for actual engine/version.
- Least-privilege roles, RLS/access policy where required, secrets handling and network restrictions reviewed.
- Monitoring, alerting, audit retention, incident owner and rollback/forward-fix runbook approved.
- Staging concurrency, retry, failure injection and rollback tests pass.

### Gate E — application release readiness
- Backend auth derives sender Account ID from verified principal.
- Client cannot supply or override sender identity.
- Backend and client contract versions are compatible.
- Writes remain disabled until backend, migration, reconciliation and operational gates are approved.
- Unity integration, Android build and device verification are separately recorded; documentation does not count as runtime verification.

## 6. Cutover runbook shape (not executable instructions)

1. Approve a change ticket with selected path, owners, impact, maintenance window and rollback/forward-fix plan.
2. Capture backup and verify restore before any write or DDL.
3. Put wallet mutations into a controlled maintenance/disabled state; do not silently accept queued writes.
4. Capture final migration registry, schema, row counts and per-bucket reconciliation baseline.
5. Apply only the reviewed additive migration appropriate to the confirmed path.
6. Verify constraints, foreign keys, identity mapping coverage, duplicate detection and ledger/projection reconciliation.
7. Deploy backend code only after schema compatibility is proven; keep wallet writes disabled during smoke checks.
8. Enable writes only after explicit approval and monitoring readiness.
9. Monitor rejected requests, idempotency conflicts, ledger imbalance, projection drift, lock waits and outbox backlog.
10. If any invariant fails, stop writes and follow the approved recovery plan. Never delete ledger history or improvise reverse DDL.

This is a governance sequence, not an instruction to execute SQL now. Exact commands and lock strategy depend on the confirmed database version, schema and deployment platform.

## 7. Rollback vs forward-fix policy

- Before any production write: restore/rollback may be possible only as documented and rehearsed.
- After ledger transactions have been accepted: do not erase or rewind financial history. Prefer a reviewed forward-fix or compensating ledger transaction.
- Never restore an old backup over newer accepted wallet writes without a transaction recovery/reconciliation plan.
- Preserve idempotency records, source provenance, transaction IDs, provider receipts, tournament award references and audit evidence.
- If outcome is uncertain, freeze wallet writes and reconcile; do not re-credit or re-debit by guess.

## 8. Cutover acceptance checklist

- [ ] Environment, DB engine/version and migration tool verified.
- [ ] Applied migration versions/checksums verified.
- [ ] Selected path and accountable approver recorded.
- [ ] Canonical account registry and provider mapping validated.
- [ ] All legacy owner values mapped or quarantined.
- [ ] Foreign-key/orphan checks pass.
- [ ] Per-account/per-bucket ledger-to-projection reconciliation is exact.
- [ ] Transfer debit/credit atomicity and idempotency tests pass.
- [ ] Backup restore rehearsal passes.
- [ ] Privileges, monitoring, incident response and rollback/forward-fix approved.
- [ ] Staging failure/concurrency tests pass.
- [ ] Backend/client compatibility and controlled enablement approved.

## 9. Explicit NO-GO state today

Based on repository evidence only, the project is currently **NO-GO for database migration and wallet activation** because no authorized live-environment inventory, migration checksum export, verified identity namespace, backup-restore evidence or staging test results are present in this work context.

This is not a claim that a database does not exist. It means its state is unknown and therefore cannot be treated as safe.

## 10. Unchanged product rules and limitations

- TopUp and TournamentReward diamonds are both transferable; provenance remains recorded.
- Ordinary matches do not award diamonds.
- Recipient wallet balance is not disclosed to sender.
- No live wallet, payment integration or backend endpoint is claimed.
- This section adds a decision matrix and readiness gates only. No SQL, schema, backend, API, C# source/tests, fixtures, Unity asset or database was modified or executed.
- No SQL validation, database test, deployment, Unity compile/EditMode test, Android build/device test or live transfer was run.

## 11. Next gate

Obtain an authorized, redacted, read-only environment evidence pack: engine/version, migration tool and applied versions/checksums, schema/catalog snapshot, aggregate owner namespace profile, backup restore evidence and ledger reconciliation. A database owner must then sign a Path A / Path B / hold decision. Until that exists, do not author executable migration SQL.
