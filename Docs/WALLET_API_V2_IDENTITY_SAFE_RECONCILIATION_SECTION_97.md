# NusantaraFPS — Wallet API v2 Identity-Safe Contract Reconciliation (Section 97)

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** VERSIONED CONTRACT DRAFT. No API server, issuer, endpoint, or production transfer service exists.

## 1. Purpose and inspected authority

Section 97 reconciles the Wallet API with the identity model already defined by:
- Gate 3.3: verified session and server-derived account principal.
- Gate 3.4: `public_player_id` is an opaque public lookup key; `game_account_id` is private canonical owner identity.
- Gate 3.5 and Gate 2.1: discovery, privacy, block, relationship and eligibility are enforced by authoritative services.
- Wallet API v1 and Section 63: stable Wallet-specific `errorCode` vocabulary and HTTP mapping.
- Sections 93–96: provider credential/game-session distinction and cross-module identity exposure audit.

## 2. Locked identity boundary for v2

1. The sender is always derived from the verified Nusantara game-session credential.
2. The client sends no sender ID, account ID, Unity Player ID, provider subject, username, display name, or device ID as sender authority.
3. The client-facing transfer target is `recipientPublicPlayerId`, sourced from the approved public player lookup/profile surface.
4. `public_player_id` is only a lookup key. The backend resolves it to the private canonical `game_account_id` after applying current discoverability, block, restriction, lifecycle and transfer policy.
5. The backend never returns `game_account_id` in wallet snapshots or transfer responses.
6. Username/display name are not accepted as transfer authorization or stable v2 target identity. Their normalization and rename policy remain open under Gate 3.4.
7. Recipient not found, not discoverable, blocked, restricted, or otherwise unavailable must be handled with a privacy-safe public error policy; do not reveal which private condition applied.

## 3. Why v2 is separate from v1

The existing v1 contract explicitly requires `WalletSnapshot.accountId` and `TransferRequest.recipientAccountId`; prior Sections 46/51/53 record those fields as v1 wire decisions. Silently changing their meaning or deleting them would break v1 compatibility and existing DTO assumptions.

Section 96 identified that these v1 fields can expose/use an internal account key at the client boundary. Therefore:
- v1 remains a historical draft contract and must not be treated as production-ready.
- The new `Docs/DIAMOND_WALLET_OPENAPI_V2_DRAFT.yaml` defines a separate incompatible v2 proposal.
- v2 omits account identifiers from `WalletSnapshotV2` and `TransferResultV2`.
- v2 accepts `recipientPublicPlayerId`; server-side resolution is mandatory.
- Do not dual-accept `recipientAccountId` and `recipientPublicPlayerId` in one request. Do not silently reinterpret v1 payloads as v2.
- Before release, backend routing, migration/compatibility policy, and client DTO rollout must be versioned and reviewed.

## 4. Credential boundary

The v2 OpenAPI bearer scheme names the credential as a Nusantara game-session credential and explicitly rejects the assumption that it is necessarily a JWT. The exact encoding, issuer, audience, expiry, refresh and revocation behavior remain owned by the approved Gate 3.1/3.3 session issuer contract.

Unity Authentication provider credentials remain at the approved provider verification/exchange boundary. They must not be passed directly to protected Wallet v2 operations. No fake session token or hardcoded endpoint is introduced.

## 5. Error contract reconciliation

Wallet v1's Section 63 mapping already has a Wallet-specific stable `errorCode` vocabulary and HTTP status mapping. Preserve that machine-readable contract for Wallet operations; do not replace it casually with Gate 3.3's account-service `code` envelope.

Cross-service consistency is semantic rather than requiring identical JSON property names:
- HTTP status meanings are consistent across services.
- Each API version documents its exact error schema and allowlisted codes.
- Wallet v2 retains `errorCode` plus optional bounded display-only `message`.
- An optional `X-Correlation-ID` response/request tracing convention may be shared at the HTTP header layer; it is never identity or authorization.
- Error bodies must not disclose internal account IDs, provider subjects, block direction, recovery evidence, fraud signals, stack traces, SQL details, or credentials.
- Unknown or malformed error payloads fail closed; they are never interpreted as success.

## 6. Wallet v2 operation behavior

### GET /v2/wallet
- Requires Nusantara game-session credential.
- Server derives owner from verified session.
- Returns only TopUp balance, TournamentReward balance, and opaque wallet revision.
- Does not accept or return account owner identifiers.

### POST /v2/wallet/transfers
- Requires Nusantara game-session credential.
- Requires `Idempotency-Key` exactly equal to `requestId`.
- Body contains only requestId, recipientPublicPlayerId, sourceBucket, and positive integer amount.
- Server resolves recipient public ID, enforces Gate 3.4/3.5/2.1 privacy and block rules, then performs atomic debit/credit on the same provenance bucket.
- Success response includes transaction ID and sender wallet snapshot only; never recipient balance or private owner identifier.
- Same sender + same key + same normalized payload replays original success without a second debit/credit.
- Same key with changed payload returns HTTP 409.
- Timeout is an unknown outcome; client keeps same idempotency key and exact payload when reconciling/retrying. Never create a fresh key automatically for the same user intent.
- TopUp and TournamentReward remain transferable and retain source provenance. Ordinary matches grant no diamonds.

## 7. v1 to v2 migration controls

- Keep v1 and v2 schemas distinct. No field aliases or fallback identity parsing.
- Do not enable v1 production routes merely because a draft exists.
- Before any production migration, inventory all C# DTO, serializer, UI, tests and server consumers of `accountId` and `recipientAccountId`.
- Introduce explicit v2 DTOs and adapters; never deserialize v2 payloads into v1 domain/wire types without a reviewed mapping.
- Ensure v2 response payloads and logs contain no internal owner IDs.
- Version the client and backend rollout; reject unsupported API versions explicitly and safely.
- Do not rewrite already-applied database migrations or infer legacy TEXT identifiers as UUIDs.

## 8. Acceptance checklist — NOT RUN

- [ ] OpenAPI v2 passes a standards-compliant OpenAPI 3.1 validator.
- [ ] Game-session issuer contract supplies token format, issuer, audience, expiry, refresh and revocation semantics.
- [ ] UGS provider credential is rejected by protected Wallet v2 endpoints.
- [ ] Client request contains no sender/account ID and only public recipient lookup key.
- [ ] Server resolves public Player ID to canonical owner without returning that owner ID.
- [ ] Unknown, non-discoverable, blocked, restricted and unavailable recipient responses do not reveal private state.
- [ ] Wallet snapshot and transfer response contain no accountId/game_account_id.
- [ ] Both provenance buckets transfer atomically and preserve bucket source.
- [ ] Same idempotency key/payload replay is one transfer; changed payload is rejected.
- [ ] Error code/status mapping, malformed payload rejection, body-size limits and correlation redaction pass backend tests.
- [ ] DTO golden fixtures and negative tests pass in Unity EditMode.
- [ ] Staging authorization, privacy, concurrency and Android cross-device tests pass.

## 9. Next implementation gate and non-claims

Next safe implementation is a source-level v2 DTO and validator only after serializer/runtime compatibility is established, followed by backend contract approval and tests. Do not connect to a guessed URL or use current UGS provider token as game-session credential.

This section adds a versioned OpenAPI draft and contract documentation only. It does not deploy endpoints, implement server-side public-ID resolution, create issuer/storage, alter database migrations, implement HTTP transport, run Unity/OpenAPI/backend tests, build an APK, or enable live transfers.
