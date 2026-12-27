# WP-B Section 64 — wallet API v1 retry and transaction outcome state machine

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`

## 1. Scope and current implementation boundary

Re-fetched the API markdown/OpenAPI, Section 62 and 63 reports, and active wallet service/contracts/transport interface.

Current client service behavior:
- `DiamondWalletService.TransferAsync` validates the request, delegates once to `IDiamondWalletTransport`, and rejects a null result.
- It does not perform automatic retries or optimistic balance changes.
- Its comment already requires the caller to retain and reuse the same request object/ID if the result is unknown.
- `IDiamondWalletTransport` is an interface only; no HTTP transport or HTTP status mapping exists.
- Current domain result DTO has both `errorCode` and `recipientWallet`, which do not match the approved API v1 success/error split. Do not treat this DTO as the future wire response.
- Current request DTO is mutable and uses legacy `recipientPlayerId`; API v1 requires `recipientAccountId`. A future transport must snapshot the request payload at first dispatch and prohibit mutation across retries.

This section specifies behavior only. No runtime code is changed.

## 2. State model

Use one state machine per logical transfer operation. A new request ID means a new logical operation; a retry of the same operation must keep the original request ID and exact payload.

| State | Meaning | Allowed next states |
|---|---|---|
| `Draft` | User has not confirmed dispatch. | `Ready`, `CancelledBeforeSend` |
| `Ready` | Immutable request snapshot and idempotency key are prepared; not yet dispatched. | `Submitting`, `CancelledBeforeSend` |
| `Submitting` | Request may have reached the backend. | `Succeeded`, `Rejected`, `OutcomeUnknown` |
| `OutcomeUnknown` | Client cannot prove whether backend committed (timeout, connection loss, ambiguous 5xx, cancellation after dispatch, malformed success response). | `Submitting`, `Succeeded`, `Rejected` |
| `Succeeded` | Valid HTTP 200 success DTO accepted; transaction ID and sender wallet validated. | Terminal |
| `Rejected` | Valid non-retryable 4xx error envelope mapped to a known API v1 code. | Terminal for this request |
| `CancelledBeforeSend` | Cancellation happened before transport dispatch and transport can prove no bytes/request were sent. | Terminal |
 
A local timeout or cancellation after dispatch is not a confirmed failure. It is `OutcomeUnknown`, not `Rejected` and not `CancelledBeforeSend`.

## 3. Result classification

### Confirmed success
Only accept HTTP 200 with a valid `TransferResult`:
- `accepted == true`;
- non-empty `transactionId`;
- valid `senderWallet` with non-empty `accountId` and `revision`;
- non-negative int64 balances and checked total;
- no unknown fields and no recipient wallet data.

Only then transition to `Succeeded` and replace displayed sender balances from this server response. Never optimistically subtract the amount.

### Confirmed rejection
A valid non-2xx response with a valid `Error` envelope and known status/code pair:
- 400: malformed request or idempotency header mismatch;
- 401: unauthorized;
- 409: request ID reused with different payload;
- 422: known business-rule rejection;
- 429: rate limited;
- 503: temporarily unavailable.

For 400/401/409/422, classify as `Rejected` for this immutable request. Correcting user input or credentials creates a new logical request only after the previous operation is known not to have committed; never reuse an ID with a changed payload. A 401 may require re-authentication, then retry the exact same request ID and payload if the backend contract guarantees it is safe.

429 and 503 should be treated as retryable service responses, but the operation's outcome must remain unresolved unless backend semantics explicitly guarantee no commit for that response. Preserve request ID and payload. Respect `Retry-After` when supplied; otherwise use bounded exponential backoff with jitter and a visible manual retry path. Do not spin retries in the background.

### Unknown outcome
Transition to `OutcomeUnknown` for:
- timeout after dispatch;
- connection reset/loss after dispatch;
- client process termination after dispatch and before response persistence;
- cancellation after dispatch;
- malformed or truncated HTTP 200 response;
- HTTP 200 with `accepted != true`, missing transaction ID, invalid sender wallet, or unexpected fields;
- unclassified HTTP status or malformed error envelope;
- ambiguous 5xx response.

The UI must say the result is being checked / not yet confirmed. Do not say failed, do not allow a new transfer to the same recipient/amount as a workaround, and do not update the wallet balance locally.

## 4. Retry and idempotency rules

1. Create one request ID only after user confirmation, before first dispatch.
2. Freeze the exact request fields: `requestId`, `recipientAccountId`, `sourceBucket`, `amount`. The authenticated sender comes from the server-verified session and is not in the body.
3. Header `Idempotency-Key` must equal that request ID on every attempt.
4. Retry only the same logical operation with byte-equivalent semantic payload and the same authenticated sender.
5. Never create a new request ID merely because the first attempt timed out.
6. Never change recipient, bucket or amount under an existing request ID.
7. If the server returns HTTP 200 replay for a previously completed identical request, treat it as the original success and store its transaction ID.
8. If the server returns 409 for the same ID with different payload, stop; do not auto-generate a replacement request or retry with altered content.
9. Backend must persist idempotency outcome atomically with the ledger posting and enforce uniqueness scoped to authenticated sender. Retention duration and replay availability must be explicitly documented before production. Client must not assume unlimited retention.
10. If idempotency retention has expired while outcome remains unknown, do not automatically create a fresh transfer. Require a server-side transaction/status reconciliation path or human support procedure before any new request.

## 5. Cancellation and app lifecycle

- Before dispatch: cancellation may become `CancelledBeforeSend` only if transport proves it did not dispatch.
- After dispatch begins: cancellation only stops waiting/local work; it cannot roll back the server transaction. Mark `OutcomeUnknown` and retain the operation for reconciliation.
- App backgrounding, process death, device restart or loss of network must not silently discard an unresolved operation.
- Future implementation should persist a minimal pending-operation record before dispatch: request ID, recipient Account ID, bucket, amount, creation time, and state. Do not persist bearer tokens or secrets. Protect local data and define cleanup/retention.
- On app restart, show unresolved transfer and offer a safe same-key retry or server reconciliation; never create a new ID automatically.
- Disable duplicate submit while an operation is `Submitting` or `OutcomeUnknown`.

Local persistence is a future design requirement, not currently implemented.

## 6. UI and wallet consistency

- `Draft/Ready`: show a confirmation summary and clear source bucket.
- `Submitting`: disable repeat submit and show progress.
- `OutcomeUnknown`: clearly explain that the transfer may have completed; offer safe status check/retry using the same request ID. Do not show a failure message or a second-send action.
- `Succeeded`: show transaction ID and refresh sender wallet from the validated server snapshot.
- `Rejected`: show a safe localized message selected from `errorCode`; do not display raw server `message` as trusted instructions.
- Refresh wallet after a confirmed success or a later reconciliation result. A wallet refresh alone may show changed balance but is not sufficient proof of which transfer caused it; transaction status/ledger lookup is preferable.
- Recipient wallet remains private; recipient reads their own wallet separately.
- Preserve TopUp/TournamentReward provenance. Both buckets remain transferable; ordinary matches grant no diamonds.

## 7. Missing backend contract prerequisites

Before implementing reconciliation, backend must define:
- idempotency key scope and uniqueness constraint;
- atomic commit relationship between idempotency record and both ledger postings;
- replay response retention period;
- behavior for in-progress concurrent duplicate requests (wait/replay or documented retryable response);
- whether HTTP 429 and 503 guarantee no commit, or may be returned after an uncertain commit;
- a secure transaction-status lookup or support workflow for unknown outcomes after idempotency retention expires;
- stable transaction status vocabulary if a status endpoint is added.

Do not invent a `GET /transfers/{id}` endpoint in the client before it is added to OpenAPI and deployed.

## 8. Acceptance test plan

Future tests must cover:
1. One dispatch for a normal success; no optimistic balance deduction.
2. Timeout after dispatch => `OutcomeUnknown`; retry preserves same request ID, recipient, bucket and amount.
3. Identical replayed HTTP 200 => one logical success, no duplicate debit.
4. Same ID with changed payload => 409 and terminal rejection; no auto-retry.
5. Valid 422 => business rejection; no retry loop.
6. 401 => re-authentication flow does not mutate request payload or ID.
7. 429 with Retry-After => wait boundedly and reuse same key/payload.
8. 503 or ambiguous server error => unresolved/retryable with same key/payload.
9. Malformed HTTP 200 => unknown outcome, not success or safe-to-resend-new-operation.
10. Cancellation before dispatch vs after dispatch produces distinct states.
11. App restart recovers pending operation without token persistence.
12. Concurrent duplicate submit in UI is blocked.
13. Request mutation after first dispatch is rejected or isolated by immutable snapshot.
14. Bucket provenance and recipient privacy remain intact.

## 9. Changes and validation status

- Added this specification and a matching Master Project Bible entry only.
- No C# code, DTO, transport, UI, fixture, tests, serializer package, manifest, asmdef, package lock, API endpoint, OpenAPI schema, backend or database was changed.
- No state machine was executed, no Unity compilation/EditMode tests, Android build, backend deployment or live transfer was performed.
- This is a design specification. Wallet transfer remains non-operational.
