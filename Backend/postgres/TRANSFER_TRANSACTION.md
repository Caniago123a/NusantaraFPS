# PostgreSQL diamond wallet transaction contract

**Status:** implementation specification only. No database has been created, no provider has been selected or connected, and no API is live.

Schema draft: `Backend/postgres/001_wallet_schema.sql`

## Invariants

1. The server derives the sender identity from a verified authentication token. A client cannot choose or impersonate the sender.
2. Top-up and tournament-reward balances remain separate. A transfer debits and credits the same bucket; it never changes the diamond's source category.
3. A normal match does not mint diamonds. Only trusted, separately authorized purchase or tournament-award flows may credit balances.
4. A transfer is all-or-nothing: sender debit, recipient credit, transfer record, and both ledger entries commit in one database transaction.
5. A request ID is an idempotency key. An exact retry returns the original outcome; reuse with a different sender or payload is rejected.
6. Balances cannot become negative. Clients never submit authoritative balance values.
7. Ledger history is append-only. Corrections use compensating entries, not edits to old entries.
8. No cash-out is provided by this design.

## Transaction outline

- Verify authentication and derive the sender on the server.
- Validate the recipient, amount, source bucket, account status, and server-side limits.
- Canonicalize the request and calculate its SHA-256 payload fingerprint.
- Start a database transaction and reserve the request ID in `wallet_transfers`.
- If that ID already exists, compare sender and fingerprint. Return the saved result only for an exact match; otherwise reject the conflict.
- Lock both balance rows in deterministic player-ID order to reduce deadlocks.
- Check funds, debit and credit the same bucket, increment revisions, and write two ledger entries.
- Commit all writes together. Roll back everything on any failure.

## Important implementation notes

- The Android app must call a trusted server API, never PostgreSQL directly.
- Do not put database passwords, service-role keys, or privileged API secrets in the APK or Git repository.
- The SQL is a starting migration, not a complete production security model. Provider-specific authentication, database roles, row-level security where applicable, rate limiting, abuse controls, backups, monitoring, and independent security review are still required.
- The database transaction must be implemented and tested on the chosen PostgreSQL host before any real-money top-up or prize distribution is enabled.
- Google Play billing rules and Indonesian legal/payment requirements must be reviewed before launch. This document does not establish that paid entry or transferable diamonds are permitted.
- No paid service or account setup is required for this documentation step.
