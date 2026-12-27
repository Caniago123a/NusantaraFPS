# WP-B Section 65 — idempotency retention and transaction reconciliation contract

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`

## 1. Scope and evidence

Re-fetched:
- `Docs/DIAMOND_WALLET_BACKEND_API.md`
- `Docs/DIAMOND_WALLET_OPENAPI.yaml`
- Section 63 error mapping report
- Section 64 retry/outcome state-machine report
- Master Project Bible

The current API draft documents replay of an identical completed request, 409 for same-key/different-payload, and retry with the same key after an uncertain response. It does not define:
- idempotency record retention duration;
- how a client queries an in-progress or completed transfer;
- whether a key can ever become reusable after expiry;
- concurrent duplicate request behavior;
- a durable reconciliation guarantee.

This section defines a proposed contract and explicitly leaves policy values that require owner/security/legal approval unresolved. No endpoint is live.

## 2. Identity and lookup authorization

A transfer request is always scoped to the authenticated sender's stable Nusantara Account ID:
- Derive sender Account ID from a verified access token and trusted identity mapping.
- Never accept sender Account ID as a query parameter or request body field.
- A lookup by request ID must be authorized against the sender Account ID bound to the original idempotency record.
- A different account must not learn whether another player's request ID exists. Return the same not-found response for absent and not-owned IDs.
- Request IDs are opaque identifiers, not credentials. Do not rely on unguessability instead of authentication.
- Do not disclose recipient wallet balances or private recipient information in reconciliation results.

## 3. Idempotency record and atomicity

Proposed server record fields:
- authenticated sender Account ID;
- request ID / idempotency key;
- canonical payload fingerprint (recipient Account ID, source bucket, amount, API version);
- state: `PROCESSING`, `SUCCEEDED`, or `REJECTED_FINAL`;
- transfer ID / transaction ID when committed;
- stable final error code when finally rejected;
- created and updated timestamps;
- stored response version and replay-safe response data or a durable reference to it.

Required constraints:
1. Unique key on `(sender_account_id, request_id)`.
2. Compare the canonical payload fingerprint before any replay or status disclosure. Same key with different payload is HTTP 409 `request_id_reused_with_different_payload`.
3. Insert/claim the idempotency record before processing so simultaneous duplicate requests cannot both execute.
4. A single database transaction must commit the sender debit, recipient credit, both provenance-preserving ledger postings, transfer record, and final idempotency result. If any write fails, roll back all writes.
5. A duplicate arriving while the original is `PROCESSING` must not start another transfer. Return a documented in-progress response or let the caller poll the status resource; do not invent a second transaction.
6. Final success and replay response must refer to one immutable transaction ID. Replays must never debit/credit again.
7. A final business rejection may be stored and replayed for the same request key and payload. Transient infrastructure failures must not be persisted as a final business rejection unless the backend can prove no mutation occurred.
8. The request key and fingerprint must not be silently deleted in a way that allows a late retry to execute as a new transfer.

The exact database engine, isolation level, lock strategy, and schema migration remain backend implementation decisions.

## 4. Retention policy — explicit release blocker

Do not invent a numeric retention duration in this project document. Before production, the owner must approve:
- maximum client offline/recovery interval;
- support/dispute and fraud-investigation window;
- legal, privacy and financial record-retention obligations;
- response replay-cache duration;
- minimal idempotency tombstone retention;
- account closure/deletion handling.

Separate two kinds of records:
- **Replay material:** enough response data to return the original HTTP 200 or final error. This may have a bounded retention period, once approved.
- **Idempotency tombstone/audit linkage:** minimal sender-scoped key, payload fingerprint, final state and transaction reference needed to prevent a late retry from executing twice. Its retention and deletion policy must be approved with legal/privacy review.

Critical rule: expiration of replay material must never make an old request ID appear new. If a client presents an expired key whose transaction outcome cannot be safely reconstructed, reject processing through a safe unresolved/reconciliation path; never execute it as a fresh transfer. The precise public error/status for this case must be added to OpenAPI only after its semantics are agreed.

A status/ledger record must remain queryable for at least the supported client recovery window. The owner must choose that window before release. No guarantee beyond an approved retention period may be promised to players.

## 5. Proposed transaction reconciliation resource

Proposed authenticated resource for a future API revision or approved v1 additive change:

`GET /v1/wallet/transfers/{requestId}`

Authorization:
- Bearer token required.
- Sender identity is derived server-side.
- Lookup is scoped to the authenticated sender and exact request ID.
- Never permit arbitrary Account ID lookup.
- Return indistinguishable not-found behavior for unknown and not-owned request IDs.

Proposed successful response shape (illustrative, not an implemented schema):

```json
{
  "requestId": "req_00000000000000000000000000000001",
  "status": "succeeded",
  "transactionId": "txn_00000000000000000000000000000001",
  "completedAtUtc": "2026-12-27T10:30:00Z"
}
```

Allowed status values:
- `processing`: the server has claimed the idempotency key; no final outcome yet.
- `succeeded`: atomic ledger transfer committed; transaction ID required.
- `rejected`: a final business rejection was recorded; stable error code required.

Field rules:
- `transactionId` and `completedAtUtc` are present only for `succeeded`.
- `errorCode` is present only for `rejected`.
- No balance snapshots are returned by this status resource. Client performs authenticated `GET /v1/wallet` separately after success.
- A `processing` result must not claim that funds moved.
- A not-found response must not be interpreted as proof that an old expired request never executed unless the server's retention guarantee makes that conclusion authoritative.

This is a proposal, not yet part of the published OpenAPI operation set. Before adding it, decide whether it is a backward-compatible v1 addition or a v2 contract change, and define its not-found/expired semantics. Do not implement a client call to this route until the OpenAPI contract is approved and a server is deployed.

## 6. Client reconciliation behavior

For `OutcomeUnknown`:
1. Retain the original immutable request and request ID.
2. Query the approved status resource when available.
3. `succeeded`: record transaction ID, mark success, then refresh the sender wallet.
4. `rejected`: show a safe message derived from stable error code; do not retry as the same operation.
5. `processing`: wait with bounded polling/backoff; do not submit a second logical transfer.
6. Authoritative not-found within the guaranteed retention window: retry the original POST with the exact same key and payload, not a new ID.
7. Unknown, expired, or retention-ambiguous result: keep the operation unresolved and route to support/reconciliation. Never create a replacement transfer automatically.

Do not treat a changed wallet balance as proof of a specific transfer. Do not expose the recipient's wallet state.

## 7. Concurrent request policy

For two or more requests arriving with the same sender and request ID:
- Same canonical payload: exactly one worker owns execution; others receive `processing` or the final stored result.
- Different canonical payload: reject with the already documented HTTP 409 code.
- Worker crash before atomic commit: transaction rollback must leave no partial debit/credit. The idempotency record must be safely recoverable (for example, lease/ownership recovery) without allowing concurrent execution.
- Worker crash after atomic commit but before HTTP response: retry/status lookup returns the stored successful outcome.
- The lease timeout, recovery ownership algorithm and operational alerting must be designed for the selected database/runtime; no duration is guessed here.

## 8. Security, privacy and abuse controls

- Rate-limit status lookups separately from transfer submissions.
- Do not log bearer tokens or raw sensitive authentication claims.
- Restrict logs and support tools to least privilege; audit staff access.
- Avoid leaking whether a request ID belongs to another account.
- Use opaque server transaction IDs and stable error codes; never expose SQL errors, stack traces, payload hashes or internal lock details.
- Apply data minimization to retained payload data. A one-way fingerprint may be sufficient for mismatch detection, but its canonicalization algorithm and version must be fixed and tested.
- Preserve bucket provenance: TopUp transfers stay TopUp; TournamentReward transfers stay TournamentReward. Both remain transferable; ordinary matches grant no diamonds.

## 9. Required decisions before implementation

Release blockers:
1. Approved client recovery window.
2. Approved replay response retention.
3. Approved minimal idempotency tombstone/audit retention and deletion policy.
4. Whether reconciliation route is additive to v1 or requires v2.
5. Exact status response schema and not-found/expired behavior.
6. Concurrent in-progress duplicate response semantics.
7. Retry-After and transient 429/503 commit guarantees.
8. Backend database atomicity, recovery and monitoring design.
9. Legal/privacy review for transaction history and support access.

## 10. Acceptance test plan

Future backend/API tests must verify:
1. Same sender + same key + same payload executes at most once.
2. Same sender + same key + changed payload returns 409 and no second posting.
3. Different sender cannot discover another sender's request.
4. Two concurrent identical requests create one transfer and one pair of ledger postings.
5. In-progress status does not claim success or reveal balances.
6. Committed transfer remains discoverable after response loss and worker restart.
7. A crash before commit leaves no partial ledger posting.
8. A crash after commit but before response is reconciled as success.
9. Expired replay cache never makes a key reusable.
10. Not-found behavior is consistent for unknown and non-owned request IDs.
11. Retention cleanup respects approved recovery/dispute windows and privacy policy.
12. TopUp and TournamentReward provenance is unchanged by transfer and replay.

## 11. Changes and validation status

- This report records a proposed contract and unresolved owner decisions.
- No API markdown, OpenAPI, C# code, database schema/migration, endpoint, tests, fixtures, UI or backend was changed.
- No database concurrency test, API test, OpenAPI validator, Unity compilation/EditMode test, Android build, deployment or live transfer was run.
- The reconciliation resource is not implemented or published as an active endpoint. Wallet transfer remains non-operational.
