# WP-B — Backend batch identity resolution contract (2026-12-27)

## Status and scope
This document specifies the minimum secure backend contract for mapping Unity Authentication Player IDs to stable Nusantara Account IDs. It is a design artifact only. No backend code, database migration, deployed endpoint, secret, cloud project, or provider has been created or configured.

## Canonical identity semantics
- Unity Authentication Player ID is the authenticated Unity principal and the player identifier exposed by Unity Multiplayer Services session membership.
- Nusantara Account ID is a separate stable account identifier owned by the Nusantara backend.
- Existing room contract semantics remain: ParticipantId = Unity Player ID; AccountId = Nusantara Account ID.
- Mapping direction: UnityPlayerId -> NusantaraAccountId.
- Display name, room code, device ID, NGO client ID, PlayerPrefs, and client-generated identifiers are never account identity.

## Critical trust-boundary decision
A player's Unity Authentication idToken proves the identity of that token's owner only. A client must not be allowed to submit ten arbitrary Unity Player IDs or Account IDs and ask the backend to bless the list.

Therefore two distinct operations are specified:

### A. Authenticated self-resolution (client-facing)
POST /v1/me/account

Purpose:
- Resolve the authenticated caller's own stable Nusantara Account ID.
- The caller sends only its Unity Authentication idToken as a Bearer credential.
- The request body is empty; it does not accept a Player ID, Account ID, room roster, or identity pair.

Backend behavior:
1. Verify the bearer idToken cryptographically and validate its claims.
2. Derive Unity Player ID from the verified token subject (sub / Unity user ID claim as defined by the verified Unity token contract); never take it from the request body.
3. Enforce configured Unity project/environment scope.
4. Atomically find or create the stable Nusantara account mapping under unique constraints.
5. Reject disabled, revoked, conflicting, or unmappable identity states.
6. Return only the caller's own Account ID and mapping status.

Illustrative success response:
```json
{
  "accountId": "nusa_<opaque-stable-id>",
  "unityPlayerId": "<derived-from-verified-token>",
  "mappingStatus": "active"
}
```
The example values are placeholders, not actual IDs or a fixed ID-generation scheme.

### B. Trusted room batch resolution (server-to-server only)
POST /internal/v1/rooms/{roomId}/identity-resolution

Purpose:
- Resolve every Unity Player ID in a current, trusted room-membership snapshot.
- This route is not callable with an ordinary player idToken alone.
- The caller must be an authenticated Nusantara room/match service using server-only credentials (for example, mTLS or a short-lived service JWT with a narrow audience/scope). Never embed those credentials in the Android client.

Required trusted input:
- Internal room identifier.
- Session identifier and membership generation/version.
- A current Unity Player ID set obtained by the trusted room authority/adapter from the SDK-managed session membership source.
- A freshness marker and unique request/nonce.
- The service identity and authorization scope.

The backend must reject a client-supplied membership list unless its provenance is independently authenticated. A client-side adapter can perform local preflight, but it cannot turn its own session list into a server-trusted assertion. The exact supported server-side source/API for obtaining current Unity session membership remains an implementation gate and must be verified before this endpoint is wired.

Illustrative internal request:
```json
{
  "sessionId": "<trusted-session-id>",
  "membershipGeneration": 42,
  "unityPlayerIds": [
    "<unity-player-id-1>",
    "<unity-player-id-2>"
  ],
  "snapshotIssuedAtUtc": "2026-12-27T00:00:00Z",
  "requestNonce": "<unique-random-nonce>"
}
```
The example is schematic. Production schema must enforce maximum 10 members for the competitive room, unique non-empty IDs, strict payload size limits, and freshness policy.

Illustrative success response:
```json
{
  "sessionId": "<session-id>",
  "membershipGeneration": 42,
  "mappingStatus": "complete",
  "members": [
    {
      "unityPlayerId": "<unity-player-id-1>",
      "accountId": "nusa_<opaque-stable-id>",
      "status": "active"
    }
  ]
}
```
Only the server-side room authority consumes this response to build AccountId/ParticipantId pairs and compare exact sets with the locked roster, assignments, and spawned identities. The client may receive a minimal readiness result, not authority to choose or mutate mappings.

## Unity idToken verification requirements
Unity documentation describes idToken as a JWT containing the Unity Player ID and states that the relying service is responsible for verifying it. The backend must:
- Verify JWT signature using Unity Authentication JWKS from https://player-auth.services.api.unity.com/.well-known/jwks.json.
- Use an audited JWT library; allow only the expected signing algorithm (Unity documents RS256) and select the key by kid.
- Cache JWKS sensibly (Unity documentation recommends refreshing about every 8 hours; refresh if a key ID is not found, respecting rate limits).
- Validate exp and nbf.
- Validate issuer when present against the documented Unity issuer https://player-auth.services.api.unity.com.
- Validate Unity project scope. Unity documents project_id as an optional claim, so do not assume it is always present; use a configured project/environment context and reject a present mismatched project claim. Confirm actual token shape for this project's environment before production.
- Derive Unity Player ID only from the verified token claims. Never trust a parallel request field.
- Reject malformed, expired, not-yet-valid, wrong-signature, unknown-key, wrong-project, disabled, revoked, or otherwise invalid identities.
- Never log bearer tokens, session tokens, JWKS private material (there should be none), or secrets.

The token is short-lived (Unity documents approximately one hour); the client SDK manages refresh using its session token. The client sends only the current idToken to the self-resolution endpoint. Never send the session token to this API.

## Suggested persistence model
Logical table: unity_account_identity.

Required columns (names are illustrative):
- unity_project_id — configured project scope.
- unity_player_id — non-null.
- nusantara_account_id — non-null stable foreign key.
- status — active, revoked, or pending_review.
- created_at, updated_at.
- linked_at / revoked_at where applicable.
- audit metadata for controlled account-linking/recovery operations.

Required constraints:
- Unique (unity_project_id, unity_player_id) for all active mappings.
- A Unity Player ID can map to no more than one active Nusantara Account ID within a project.
- Account ID is stable and references one durable account record.
- If product policy is one Unity identity per Nusantara account, enforce the corresponding unique constraint explicitly; do not assume the reverse mapping rule without a product decision.
- Mapping creation uses a database transaction and handles concurrent first-login requests without duplicate accounts.
- Identity linking/recovery changes are audited and require a verified account-recovery flow; no silent reassignment.

Do not store raw Unity tokens. Store only identity identifiers and required audit metadata. Apply encryption at rest and least-privilege database access through the selected hosting platform.

## Idempotency, replay, and abuse controls
- Self-resolution should be naturally idempotent for the same verified principal.
- Batch resolution requires a unique request nonce/idempotency key scoped to room, session generation, and service caller.
- Reject stale membership generations, repeated nonces with conflicting bodies, duplicate IDs, and oversized requests.
- Rate-limit per account, service identity, room, and IP where appropriate.
- Apply bounded request timeouts and fail closed on backend/database/JWKS failure.
- Do not reveal whether an arbitrary supplied Unity Player ID belongs to another account through the public endpoint.
- Use generic client-safe errors; keep detailed security diagnostics in protected server logs without credentials.
- Use TLS for all client/server and service/service traffic.

## Error model
Suggested stable error codes:
- AUTH_TOKEN_INVALID
- AUTH_TOKEN_EXPIRED
- AUTH_PROJECT_MISMATCH
- ACCOUNT_MAPPING_CONFLICT
- ACCOUNT_MAPPING_REVOKED
- ROOM_MEMBERSHIP_UNTRUSTED
- ROOM_MEMBERSHIP_STALE
- ROOM_MEMBERSHIP_DUPLICATE
- ROOM_MEMBERSHIP_INCOMPLETE
- IDENTITY_RESOLUTION_UNAVAILABLE

Any non-success or incomplete mapping blocks room readiness and match start. Do not silently omit an unresolved member or reuse a previous ready snapshot.

## Match-start integration
1. Trusted room authority obtains the latest session membership snapshot.
2. Trusted backend batch endpoint resolves each Unity Player ID to exactly one active Nusantara Account ID.
3. Backend constructs canonical AccountId/ParticipantId pairs.
4. Backend verifies exact membership equality with the locked 10-player roster, 5/5 assignments, and authoritative spawned-player identities.
5. Backend records the membership generation and mapping result for the match.
6. Any change to membership invalidates readiness and requires fresh reconciliation.
7. The match authority independently repeats/validates the relevant checks; the client never authorizes match start.

This contract does not solve the separate question of which Unity server-side component can authoritatively obtain the session member list. That must be verified against the selected Multiplayer Services architecture and resolved package API.

## Security and acceptance tests
- Invalid signature, unknown kid, expired exp, future nbf, wrong issuer, and project mismatch are rejected.
- Missing optional claims are handled according to the configured project/environment policy without trusting client-supplied replacements.
- Token subject is used as the only source of Unity Player ID.
- Request body fields attempting to override Unity Player ID or Account ID are rejected/ignored by schema.
- Concurrent first login creates exactly one stable account mapping.
- Duplicate Unity Player ID mapping to two active accounts is impossible.
- Revoked/disabled mappings fail closed.
- A client cannot call the internal batch endpoint using a player token.
- Forged, stale, duplicate, oversized, replayed, or client-originated membership snapshots are rejected.
- Batch result includes exactly one active mapping for each of 10 trusted members or returns failure; partial success cannot authorize match start.
- Membership generation changes invalidate old readiness.
- Logs and telemetry never contain access/session tokens or service secrets.
- Database and service outage blocks match start safely.

## Implementation gates and non-goals
Before implementation:
1. Select backend hosting/runtime and secret-management solution based on actual budget and operational capability; no provider is chosen in this document.
2. Confirm exact Unity token claims for the configured project/environment.
3. Confirm the trusted server-side session membership source and its authority model.
4. Choose and review a maintained JWT validation library and database schema.
5. Add backend automated tests and threat-model review.
6. Deploy only to a non-production environment first and verify with real Unity test accounts.

Not implemented:
- No backend source code or SQL migration was added.
- No hosting provider, database, project ID, service account, API key, secret, or endpoint was configured.
- No Unity package compile, NUnit execution, backend test, deployment, live session, Android build, or online 5v5 test was performed.

## Outcome
**Section 45 contract design complete; implementation intentionally deferred.** The contract distinguishes player self-resolution from trusted server-side batch resolution and prevents a client from asserting arbitrary membership identities.

## Next step
Audit the existing Backend/ artifacts and align this contract with the already planned wallet/account schema without introducing a second account system. Then choose a low-cost backend architecture only after its free-tier limits, secrets handling, and server authority requirements are understood.


##  Existing wallet contract alignment (audit addendum)
The existing `Docs/DIAMOND_WALLET_BACKEND_API.md` already requires the wallet backend to derive the authenticated sender from a verified token and rejects client-provided sender identity for authorization. Its conceptual `wallet_balances.player_id`, `diamond_ledger.player_id`, and `diamond_transfers.sender_player_id/recipient_player_id` fields are not yet formally defined as either Unity Player IDs or Nusantara Account IDs.

To avoid creating a second account system:
- Treat Nusantara Account ID as the canonical owner key for wallet balances, ledger entries, profiles, progression, and other durable game-owned data.
- Keep Unity Player ID in the dedicated identity mapping table and use it only as the external authentication principal.
- Before any wallet database migration or endpoint implementation, explicitly revise the wallet schema contract so its durable owner fields reference Nusantara Account ID (for example, rename conceptual player_id columns to account_id or document a precise compatibility mapping).
- Resolve transfer recipients to a Nusantara Account ID on the server; do not let clients choose an arbitrary Unity Player ID as a wallet owner key.
- Do not create a second wallet/account identity table with competing ownership semantics. Reuse one canonical account record and link one or more supported authentication identities only under an explicit linking policy.
- No existing wallet schema was changed by this audit; this is a contract alignment decision to be applied before backend implementation.

