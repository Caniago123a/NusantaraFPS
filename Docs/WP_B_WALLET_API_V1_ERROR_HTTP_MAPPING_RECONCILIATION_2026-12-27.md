# WP-B Section 63 — wallet API v1 error-code and HTTP-status reconciliation

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`

## 1. Scope

Inspected the current backend wallet API markdown, OpenAPI 3.1 draft, Section 62 fixture/test specification and Master Project Bible. Updated the two API contract documents to make their stable error vocabulary and HTTP status semantics consistent.

## 2. Canonical v1 mapping now documented

| HTTP | Stable errorCode |
|---|---|
| 400 | `malformed_request`, `idempotency_key_mismatch` |
| 401 | `unauthorized` |
| 409 | `request_id_reused_with_different_payload` |
| 422 | `recipient_not_found`, `recipient_unavailable`, `self_transfer_not_allowed`, `insufficient_balance`, `transfer_limit_exceeded`, `transfer_cooldown_active`, `account_restricted` |
| 429 | `rate_limited` |
| 503 | `transfer_temporarily_unavailable` |

All error objects require `errorCode`; optional `message` is limited to 256 characters and is display-only. It must not expose stack traces, secrets, internal implementation details or sensitive account data.

For GET wallet, only 401, 429 and 503 are documented as relevant errors. Transfer-only errors are not used for GET.

## 3. Important semantic clarification

- HTTP 409 is reserved for the same authenticated sender reusing a request ID with a different payload.
- An identical already-completed request must replay the original successful result as HTTP 200, without a second debit.
- HTTP 422 is for business-rule rejections.
- HTTP 429 is request rate limiting. A transfer-specific daily/business limit is HTTP 422 `transfer_limit_exceeded`.
- HTTP 503 is temporary service unavailability. A retry must preserve the exact request ID and payload.
- No generic conflict error code was invented. Internal storage/concurrency failures must be handled safely without expanding the public enum ad hoc.

## 4. Files changed

1. `Docs/DIAMOND_WALLET_BACKEND_API.md`
   - Replaced the incomplete example error-code list with the complete status/code table.
   - Added GET-specific error applicability, safe message rules, and precise 409 replay semantics.
   - Updated the wire v1 summary to reference the canonical mapping.

2. `Docs/DIAMOND_WALLET_OPENAPI.yaml`
   - Clarified 409 as idempotency-key payload mismatch only.
   - Clarified 422 as business-rule rejection.
   - Clarified 429 as request rate limiting, separate from transfer business limits.
   - Added the stable machine-readable errorCode description.

Both files retain draft status and the placeholder API host. No production endpoint is implied.

## 5. Validation performed

- Re-fetched both updated files from the feature branch after commit.
- Confirmed the markdown table contains all 13 enum values present in the OpenAPI Error schema.
- Confirmed the revised HTTP 409 description matches the idempotency replay rule.
- Confirmed the API markdown and OpenAPI retain the separate success and non-2xx error response shapes.

This is a textual consistency check only. No OpenAPI parser/validator, schema test, server implementation, JSON fixture test or runtime integration test was run.

## 6. Not performed

- No C# source, tests, JSON fixtures, serializer package, manifest, asmdef, package lock, database, backend, endpoint, payment integration, UI or game assets were changed.
- No Unity 6.3 compilation, NUnit/EditMode tests, Android build, IL2CPP test, backend deployment or live diamond transfer was performed.
- Wallet API and transfer remain drafts and are not operational.

## 7. Next gate

Next, audit the API v1 retry/error state machine and define the client behavior for timeout/unknown outcomes, replayed success, rejected business responses, cancellation and malformed server payloads. Do not implement a concrete transport until serializer resolution, auth token verification and a real backend endpoint are available.
