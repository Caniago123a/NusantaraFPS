# NusantaraFPS — Cross-Module API Authentication and Identity Exposure Audit (Section 96)

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** CONTRACT AUDIT / SECURITY GATE. No server, endpoint, credential issuer, or production API is implemented by this section.

## 1. Scope

Review existing account/session contracts and the draft Diamond Wallet OpenAPI document for consistency before protected API transports are connected. Sources inspected:
- `Docs/ACCOUNT_API_SESSION_DEVICE_RECOVERY_WORKFLOW_GATE_3_3.md`
- `Docs/ACCOUNT_OVERVIEW_API_SESSION_BOUNDARY_SECTION_93.md`
- `Docs/GAME_SESSION_CREDENTIAL_TYPED_CONTRACT_SECTION_94.md`
- `Docs/ACCOUNT_WIRE_DTO_STATUS_MAPPING_SECTION_95.md`
- `Docs/DIAMOND_WALLET_OPENAPI.yaml`
- Existing typed game-session credential and account request transport interfaces.

## 2. Finding A — Wallet bearer credential type is underspecified

The draft Wallet OpenAPI defines a generic HTTP Bearer scheme with `bearerFormat: JWT`, and its operation descriptions refer to a verified access token. It does not state whether that token is:
- a Unity Authentication provider credential, or
- a Nusantara-issued game-session credential.

This ambiguity conflicts with Gates 3.1/3.3 and Sections 93/94, which distinguish provider proof/exchange from protected game API authentication.

**Required resolution before transport implementation:**
- Protected Wallet reads and mutations must require the approved Nusantara game-session credential under the current architecture.
- Unity Authentication provider credentials may only be accepted at the explicitly approved provider-verification/exchange boundary unless a separately reviewed architecture changes that rule.
- OpenAPI security scheme description, bearer format, issuer/audience expectations, expiry/revocation behavior and 401 semantics must identify the exact credential contract.
- Do not infer that `bearerFormat: JWT` proves the credential is a JWT; the final format must come from the issuer contract.
- No client adapter may pass `IPlayerAccessTokenProvider` output directly to Wallet protected operations as a substitute for `PlayerGameSessionCredential`.

## 3. Finding B — Wallet response exposes an account identifier

The current draft `WalletSnapshot` requires `accountId` and describes it as the stable Nusantara Account ID derived through verified identity mapping. The canonical `game_account_id UUID` is an internal owner key under the identity contract.

Before shipping the Wallet API, decide whether the client needs any owner identifier in the wallet snapshot at all. Preferred default: omit internal `game_account_id` from client responses when it is not required for a concrete UI or protocol purpose. If a client-visible opaque reference is genuinely required, define a distinct public-safe identifier with explicit non-authority semantics; never expose the internal owner key by reusing the name `accountId`.

The sender must continue to be derived from the verified session. A client-visible identifier must never authorize ownership, transfer, balance reads, or mutations.

## 4. Finding C — Recipient identifier semantics must remain distinct

The Wallet transfer request uses `recipientAccountId`. The project identity model distinguishes internal account owner ID from public Player ID. The transfer UI should resolve a recipient through an approved public lookup flow, while the trusted backend resolves that reference to the canonical owner internally.

Before finalizing this field:
- specify whether the request accepts a public Player ID or a separately issued opaque recipient reference;
- do not accept username/display name as proof of identity or as an authorization credential;
- do not let the client submit sender ID;
- ensure the response does not reveal recipient private account identifiers or wallet balances;
- enforce block, restriction, recipient availability, and anti-enumeration policy server-side.

No field rename is made in the draft because the accepted recipient reference has not been approved across the social and wallet contracts.

## 5. Finding D — Error envelope needs cross-API alignment

Gate 3.3 proposes a generic error envelope using `code`, `message`, and `correlation_id`; the current Wallet OpenAPI uses `errorCode` and `message`. These contracts are inconsistent.

Before API implementation, approve one shared error convention or explicitly document a versioned adapter. It must:
- expose stable machine-readable codes without account/provider enumeration;
- keep public messages bounded and safe;
- include a server-generated correlation reference;
- never contain tokens, provider subjects, internal owner IDs, recovery evidence, or raw exception/SQL details;
- define HTTP status-to-code behavior for unauthorized, forbidden/restricted, conflict, validation, rate-limit, and temporary-unavailability cases;
- support `Retry-After` only where the server supplies a valid bounded retry instruction.

Do not silently parse one envelope as the other or map malformed error bodies to success.

## 6. Required shared protected-API policy

All protected Nusantara APIs (Account, Wallet, Store, Tournament, Inventory, Progression and other value-bearing services) must share these invariants:

1. HTTPS only; no client direct database access.
2. Server verifies a Nusantara game-session credential and derives the canonical account principal.
3. Client never selects the sender/owner using account ID, Unity Player ID, username, display name, device ID, or public Player ID.
4. Authorization and account lifecycle restrictions are checked on every protected operation.
5. Credential expiry/revocation stops protected requests; refresh/re-auth follows the approved session lifecycle.
6. Request cancellation, timeout, malformed response, 401, 403, 429, and 5xx never become a successful or guest state.
7. Idempotency is required for retryable value-changing operations and is scoped to authenticated principal plus canonical payload.
8. Logs, traces, analytics and crash reports redact Authorization headers, credentials, provider proof, recovery secrets and private identity fields.
9. Response DTOs are allowlisted and versioned; internal database entities are never serialized directly.
10. Security, replay, concurrency and cross-account authorization tests use synthetic accounts in a controlled staging environment.

## 7. Economy invariants preserved

- Both TopUp and TournamentReward diamond source buckets remain transferable between players.
- Source bucket provenance remains attached to ledger entries for audit and reconciliation.
- Ordinary matches do not award diamonds.
- Wallet transfer must atomically debit and credit the same source bucket; a failed or retried request cannot duplicate value.
- No client profile/security UI state can authorize a transfer, TopUp, tournament entry, prize claim, inventory grant, or purchase.
- This audit does not change prices, revenue split, Google Play Billing configuration, wallet schema, or transfer policy.

## 8. Required OpenAPI reconciliation before implementation

- [ ] Replace generic bearer description with the approved Nusantara game-session credential contract.
- [ ] Remove or explicitly justify the client-visible internal `accountId` field in `WalletSnapshot`.
- [ ] Approve recipient reference semantics across public player lookup, social/block, and Wallet transfer.
- [ ] Align the shared error envelope and status mapping across Account and Wallet APIs.
- [ ] Define API versioning, unknown-field behavior, maximum body/response sizes and bounded timeouts.
- [ ] Confirm all mutation idempotency scopes and replay responses.
- [ ] Add negative OpenAPI/golden JSON fixtures for internal-ID leakage, unknown status, malformed errors, missing fields and oversized responses.
- [ ] Validate the resulting schemas and run backend authorization/replay tests before connecting Android client transports.

## 9. Explicit non-claims and next action

Section 96 records cross-module contract risks and required decisions. It does not edit the existing Wallet OpenAPI file because doing so before approving recipient-reference and shared-error semantics could freeze another incorrect contract. It adds no endpoint, backend, credential issuer, serializer, transport, database migration, or deployment.

**Next implementation gate:** approve one shared game-session bearer contract, client-safe account/recipient identifiers, and a shared error envelope; then revise Account and Wallet OpenAPI together and implement typed transports against that approved schema.

**Verification boundary:** repository source and documentation were inspected. No Unity compilation, EditMode execution, OpenAPI validator, backend test, API request, staging test, Android build, or device test was run.
