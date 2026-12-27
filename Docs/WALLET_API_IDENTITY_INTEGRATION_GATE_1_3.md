# NusantaraFPS — Wallet API & Identity Integration Design Gate 1.3

**Status: API and identity integration contract only.** These routes are conceptual. No HTTP server, identity adapter, wallet transport implementation, database endpoint, or runtime test is present.

**Section 56 authority:** this document is aligned to the approved v1 wire contract in `Docs/DIAMOND_WALLET_BACKEND_API.md` and `Docs/DIAMOND_WALLET_OPENAPI.yaml`. This alignment supersedes the earlier Gate 1.3 draft's `playerId`, `recipientPlayerId`, `bucket`, and snake_case wallet response. Those legacy shapes are not alternative v1 aliases.

## 1. Objective and authority

Connect the authenticated player session to wallet read, ledger history, transfer intent, and transaction-status retrieval without allowing the Android client to select the wallet owner.

Authority chain:
1. Unity identity SDK obtains a short-lived provider token.
2. Client transport attaches it using the provider's supported authorization mechanism over HTTPS.
3. Backend identity middleware verifies signature, issuer, audience, expiry, required claims, environment/project and session status according to the selected provider's current official profile.
4. Backend maps verified provider subject to one stable internal `account_id`.
5. Wallet API derives wallet owner exclusively from that internal account.
6. Wallet transaction engine (Gate 1.2) performs all mutations.
7. Client displays only authenticated server responses and never treats local values as authoritative.

No identity provider is finalized by this document. UGS ID token verification profile and SDK behavior must be rechecked against current official documentation before implementation. The existing anonymous UGS room sign-in is not proof of permanent account recovery.

## 2. Common API rules

- Base path proposal: `/v1`; HTTPS only.
- Require a valid short-lived bearer/session credential supported by the selected provider.
- Never accept `senderAccountId`, `gameAccountId`, wallet owner, balance, role, transaction status, price, fee, or ledger direction from client as authority.
- Use server-derived identity in authorization and database queries.
- Validate request schema/version, content type, bounded body size, identifiers and integer amount.
- Use server UTC timestamps. Client timestamps are display hints only.
- Return stable safe error codes and a correlation ID. Do not disclose token validation internals, private account state, anti-fraud rules, or whether a hidden account exists.
- Apply per-account/session/IP rate controls server-side; exact thresholds remain policy decisions.
- Redact Authorization headers, tokens, purchase tokens, secrets and unnecessary personal data from logs.
- Use versioned DTOs; additive response fields may be tolerated, but unknown enum values must fail safely.
- No endpoint in this contract enables cash-out or conversion to real money.

## 3. Proposed endpoints

### GET /v1/me

Returns the minimal server-resolved player identity needed by the client (public player ID, account state summary and profile display handle if approved). Never return provider subject, internal account key, email, token claims, or recovery evidence.

### GET /v1/wallet

Returns only the authenticated caller's wallet snapshot:
- `accountId`: server-derived stable Nusantara Account ID;
- `topUpBalance`: nonnegative integer (int64);
- `tournamentRewardBalance`: nonnegative integer (int64);
- `revision`: opaque monotonic revision or version;
- `asOfUtc`: server timestamp.

No account selector query parameter is allowed. The response uses `accountId`, `topUpBalance`, `tournamentRewardBalance`, and `revision`, matching API v1. Both buckets remain separately visible and both are transferable.

### GET /v1/wallet/transactions?cursor=...

Returns the authenticated caller's own ledger activity with bounded page size, opaque cursor, stable ordering (server timestamp plus unique transaction/line key), and next cursor. Include only safe fields: transaction ID, operation, bucket, direction, amount, status, server time, and safe counterparty display data when policy permits. Never return another player's full wallet, private identity, or complete ledger. Cursor must be bound to authenticated account and query scope; tampering or cross-account reuse is rejected.

### POST /v1/wallet/transfers

Request contains only:
- `requestId`: one stable idempotency key for this user intent;
- `recipientAccountId`: stable Nusantara Account ID resolved through the approved server-side public-account lookup flow;
- `sourceBucket`: `TopUp` or `TournamentReward`;
- `amount`: positive integer.

There is no sender ID. Server derives sender from verified session. Validate recipient eligibility, self-transfer policy (still undecided), amount, balance, risk restrictions, and approved limits. Both buckets are transferable; the chosen bucket must remain identical on debit and credit.

Successful response is returned only after transaction commit and includes stable `transactionId`, accepted status, sender's updated wallet snapshot/revision, and safe receipt fields. Never return recipient's private wallet balance. Rejected response includes stable safe error code and correlation ID.

### GET /v1/wallet/transfers/{transactionId}

Returns the authenticated sender's safe transfer receipt/status. A recipient may receive a minimal incoming notification/receipt through a separately authorized view, but must not gain access to sender's private wallet. Unknown and unauthorized IDs should not enable account enumeration.

For an unknown outcome after client timeout, retry POST with the **same** requestId and identical payload or query status using a known transaction ID. Never create a new request ID automatically for the same intent.

### TopUp and tournament credit boundary

No public client endpoint may directly credit diamonds.
- TopUp is credited only after trusted server-side Google Play purchase verification and unique purchase reference enforcement.
- Tournament reward is credited only from an authenticated tournament service after award finalization and dispute completion.
- Client may later request a purchase flow, but purchase verification/fulfillment must remain server-to-server. A client receipt upload alone is not proof of payment.
- Ordinary matches award no diamonds.

## 4. Identity middleware and account mapping

- Authentication middleware validates provider token cryptographically and validates all provider-required claims. JWT decode without signature validation is forbidden.
- Resolve mapping using verified provider issuer/environment + subject to a server-generated internal account key, under a unique database constraint and transaction.
- Never auto-merge accounts based on display name, email similarity, device ID, or client-supplied IDs.
- Enforce session lifecycle status, revocation/risk restrictions and account recovery/linking policy before wallet access or mutation.
- Provider outage, JWKS failure, invalid token, unknown mapping, revoked session, or environment mismatch fails closed for protected wallet operations.
- Identity service may authenticate/map accounts but has no authority to credit, debit, transfer, or edit wallet ledger.

## 5. Unity client integration contract

A future implementation should provide a concrete `IPlayerAccessTokenProvider` adapter and an HTTP implementation behind `IDiamondWalletTransport`. UI must call the transport, not build authorization headers or call database APIs directly.

Transport responsibilities:
- Obtain a short-lived access token for each request using the supported SDK flow; do not persist long-lived secrets in game code.
- Attach authorization only over HTTPS and never log token/header.
- Apply bounded timeout/cancellation. Cancellation does not prove server rollback.
- Preserve the same transfer request ID and payload on retry after timeout.
- Parse/validate DTOs, safe error codes and wallet revision.
- Reject malformed, stale or unexpected responses; do not optimistically alter balance.
- On authentication expiry, use provider-supported refresh/re-auth flow; never silently switch to a different account.
- Clear in-memory wallet snapshots on sign-out/account switch and reload from server after sign-in.
- Do not write token, balance, or wallet state to PlayerPrefs as an authority source.

Existing `IPlayerAccessTokenProvider` and `IDiamondWalletTransport` are integration abstractions only. No concrete token provider or HTTP transport is claimed.

## 6. Error contract

Stable categories (exact HTTP mapping is implementation decision):
- `unauthenticated`, `session_expired`, `account_restricted`;
- `invalid_request`, `invalid_amount`, `unsupported_bucket`;
- `recipient_unavailable`, `self_transfer_not_allowed`;
- `insufficient_balance`, `transfer_limit_exceeded`, `transfer_cooldown_active`;
- `idempotency_conflict`, `transaction_pending`, `transaction_not_found`;
- `rate_limited`, `temporarily_unavailable`, `internal_error`.

Errors must not reveal sensitive account existence or anti-fraud decision details. Keep provider-specific diagnostic detail in restricted server logs with secrets redacted.

## 7. Privacy and account lifecycle

- Wallet read/history/transfer require a recoverable account posture appropriate to valuable balances; anonymous session alone is not sufficient.
- Linking and recovery must preserve the same internal account and both provenance buckets; no balance transfer/reclassification occurs during linking.
- Account switching must clear cached wallet data before showing the next account's data.
- Logout/revocation prevents further protected API access according to session policy.
- Support recovery or account restriction cannot directly mutate ledger balances.
- Define retention, deletion, export, dispute and user-visible history policy before production.

## 8. Security and integration acceptance tests — NOT RUN

- [ ] Missing, malformed, expired, revoked, wrong issuer/audience/project/environment token rejected.
- [ ] Token subject maps to exactly one internal account; client-supplied sender/account ID ignored or rejected.
- [ ] Account with no valid mapping fails closed; no implicit account merge.
- [ ] GET wallet never returns another player's balances, including via query/header tampering.
- [ ] History cursor is account-bound, tamper-resistant and stable across pagination.
- [ ] Transfer API accepts both buckets and never accepts a sender field.
- [ ] Same request ID + same payload after timeout returns original outcome; changed payload conflicts.
- [ ] Unauthorized transaction ID does not disclose another player's private data.
- [ ] Account switch clears prior wallet snapshot; sign-out/revocation blocks protected calls.
- [ ] Expired token refresh/re-auth follows provider SDK and does not change account silently.
- [ ] Rate limits and safe errors resist recipient/account enumeration.
- [ ] Tokens, purchase tokens, secrets and private evidence absent from logs/analytics/crash reports.
- [ ] Wallet API cannot directly mint TopUp or TournamentReward diamonds.
- [ ] TopUp provider verification and tournament award issuer remain separate trusted service boundaries.
- [ ] Unity transport cancellation/timeout does not create a new idempotency key for same intent.
- [ ] End-to-end account, wallet, transfer, history and recovery tests pass before launch.

## 9. Open decisions before implementation

- Final identity provider and officially supported token type/verification profile.
- Backend host, API gateway, region, database and secret management.
- Public player ID format and privacy-safe recipient lookup.
- Exact HTTP status mapping, pagination size, timeout/retry policy and rate limits.
- Whether self-transfer is prohibited; transfer limits/cooldowns/fees.
- Account recoverability requirements before valuable balances are enabled.
- Ledger/history retention and privacy/deletion policy.
- Store spend-bucket selection policy and TopUp refund/chargeback handling.

Do not invent these decisions or ship client constants before approval.

## 10. Verified status

- [x] Existing identity, account lifecycle, session, wallet API, transfer service and Gate 1.2 contracts reviewed.
- [x] Proposed API boundaries, account-derived authorization, transport behavior, privacy and test matrix documented.
- [ ] Identity provider selected and current official profile revalidated.
- [ ] Identity middleware/token verifier/account mapping implemented.
- [ ] Wallet API, history query, transfer status endpoint implemented.
- [ ] Unity token-provider adapter and HTTP wallet transport implemented.
- [ ] Backend database and transaction engine deployed.
- [ ] Security, privacy, integration and concurrency tests run.
- [ ] Unity compile, Play Mode, Android build/device tests run.

**Gate 1.3 is an API/identity integration design contract, not a live service.**


## 11. Section 56 canonical v1 alignment

- Canonical wallet owner is stable Nusantara Account ID (`accountId` on the wire; `account_id` in persistence). Unity Authentication Player ID is only the verified authentication subject used by the trusted backend mapping.
- Canonical transfer request fields are `requestId`, `recipientAccountId`, `sourceBucket`, and `amount`; the `Idempotency-Key` header must equal `requestId`.
- Canonical bucket strings are exact case-sensitive `TopUp` and `TournamentReward`; no integer enum values or legacy `bucket` alias are accepted.
- Wallet response fields are `accountId`, `topUpBalance`, `tournamentRewardBalance`, and `revision`. Successful transfer returns senderWallet only; never disclose recipient balance.
- `GET /v1/wallet/transfers/{transactionId}` remains a proposed capability outside the current approved OpenAPI surface and requires a reviewed API change before implementation.
- This document supersedes its earlier incompatible draft wire names. It does not claim any endpoint, token verifier, backend, serializer, or database is implemented.
