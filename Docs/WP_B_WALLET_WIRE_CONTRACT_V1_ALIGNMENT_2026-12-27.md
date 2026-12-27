# WP-B — Wallet wire contract v1 alignment (Section 51)

Date: 2026-12-27
Branch: `feature/faksi-skenario-nusantara`

## Changes made

Updated:
- `Docs/DIAMOND_WALLET_BACKEND_API.md`
- `Docs/DIAMOND_WALLET_OPENAPI.yaml`

## Canonical v1 wire rules

- Version is explicit in the `/v1` URL path. Breaking wire changes require a new API version.
- JSON UTF-8, `application/json`, camelCase property names, case-sensitive.
- `sourceBucket` is a string enum with exact values `TopUp` and `TournamentReward`; never serialize C# enum integers.
- Amount and balances use integer int64 values, never fractions or numeric strings.
- Required fields missing/null/wrongly typed are rejected. Request/response objects reject unknown properties in v1.
- `Idempotency-Key` header is required and must equal body `requestId`. A retry after unknown outcome must reuse the exact key and identical payload.
- Wallet snapshots include the server-derived stable Nusantara `accountId`.
- HTTP 200 from transfer is success only: `accepted: true`, `transactionId`, and `senderWallet`.
- Transfer response no longer returns `recipientWallet`. This prevents the sender from learning the recipient's entire balance. The recipient reads their own current balance through authenticated `GET /v1/wallet`.
- Transfer failures use non-2xx HTTP status and a stable `errorCode` envelope: 400 malformed/mismatched key, 401 auth, 409 idempotency/state conflict, 422 business rejection, 429 rate limit, 503 temporary outage.
- Sender identity is derived from verified authentication and mapped to Nusantara Account ID. No sender ID is accepted from the client.

## Economy rules preserved

- Both TopUp and TournamentReward diamonds remain transferable.
- Debit and credit retain the exact same source bucket; no conversion between buckets.
- Ordinary matches do not grant diamonds.
- The backend remains the authority for balances, validation, atomic ledger entries, and idempotency.

## Compatibility impact and gates

The current legacy C# DTO still contains `recipientPlayerId` and `DiamondTransferResult.recipientWallet`. It is not wire-compatible with this v1 contract as-is. No C# fields were renamed in this section. A later coordinated migration must update the active DTO family, transport, serializer, UI consumers, tests, and OpenAPI contract together. Do not keep competing legacy and canonical identity fields in one authoritative request.

## Validation and limitations

- Re-fetched the changed Markdown and OpenAPI files after commits.
- Verified the Markdown examples include accountId in the wallet snapshot and senderWallet, and the transfer example does not disclose recipientWallet.
- Verified the OpenAPI TransferResult requires senderWallet and does not define recipientWallet.
- No OpenAPI parser/validator was available or run. No serializer golden-payload tests were run.
- No C# source, Unity settings, scenes, prefabs, backend, database, endpoint, or payment integration changed.
- No Unity compile, NUnit execution, backend deployment, Android build, or online 5v5 test was performed.

## Outcome

Section 51 completes documentation alignment for the proposed v1 wallet wire contract. It does not implement or launch wallet transfer functionality.
