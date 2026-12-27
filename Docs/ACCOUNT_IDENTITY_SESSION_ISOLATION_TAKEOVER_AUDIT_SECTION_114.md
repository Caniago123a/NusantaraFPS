# NusantaraFPS — Account Identity Isolation, Session Lifecycle & Takeover Boundary Audit (Section 114)

**Date:** 27 December 2026  
**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** SECURITY CONTRACT AUDIT AND API DOCUMENTATION. No authentication backend, provider verifier, session runtime, or account-switch UI is implemented by this section.

## 1. Inspected repository contracts

- `Docs/AUTH_PROVIDER_TOKEN_VERIFICATION_SECURE_SESSION_GATE_3_1.md`
- `Docs/ACCOUNT_DATABASE_SCHEMA_IDENTITY_MAPPING_SESSION_PERSISTENCE_MIGRATION_GATE_3_2.md`
- `Docs/ACCOUNT_API_SESSION_DEVICE_RECOVERY_WORKFLOW_GATE_3_3.md`
- `Docs/PLAYER_PROFILE_API.md`
- `Docs/NUSANTARAFPS_MASTER_PROJECT_BIBLE.md`

The existing design already separates provider proof, internal `game_account_id`, and Nusantara-issued game session. The provider-neutral contract also defines server-side mapping, refresh rotation/reuse handling, logout/revocation, session listing, account linking, recovery, and privacy boundaries. Provider, credential formats, lifetime values, MFA/step-up policy, recovery factors, and device limits remain open.

## 2. Section 114 findings

1. **Provider identity is not the game account.** A provider subject is a verified external login identifier. It is mapped server-side to one stable internal `game_account_id`; neither provider subject nor public player reference is a client-selected owner key.
2. **Provider proof is exchange-only.** Provider access tokens/proofs must be verified through the selected provider's official server-side mechanism at the approved exchange boundary. They must not be substituted for the Nusantara game-session credential on protected game APIs.
3. **Account switching is a security boundary.** A client must not keep displaying or mutating the previous account's private cached state after a different session becomes active. On confirmed account change/logout, clear account-scoped in-memory presentation state and invalidate/cancel outstanding account-scoped reads. This is a client isolation requirement, not a server identity mechanism.
4. **Session lifecycle is server-owned.** Refresh rotation, expiry, revocation, logout, session-family reuse handling, and account lifecycle checks are decided by the backend. Client clock, local flags, and deletion of local credentials cannot prove server revocation.
5. **Recovery/linking must not reassign assets.** A provider identity conflict must not auto-merge accounts or move wallet, inventory, progression, match history, or tournament history. Recovery re-establishes access to the canonical account; it does not create a new owner mapping from a public ID or screenshot.
6. **Public identifiers are non-authoritative.** Public player ID, username, display name, room code, and session reference are not credentials or proof of ownership.
7. **Secrets must stay out of telemetry.** Provider proof, game-session access/refresh credentials, Authorization headers, challenge secrets, and recovery proofs must be excluded from logs, analytics, crash reports, push payloads, and ordinary DTOs.

## 3. Required client isolation behavior

- Protected requests use only a typed Nusantara game-session credential obtained after successful provider verification/exchange.
- Missing, expired, revoked, malformed, or unavailable session state must fail closed. Never silently fall back to a provider token or guest account.
- When the authenticated principal changes, cancel/supersede outstanding requests from the previous account and prevent late responses from repainting the current account screen.
- Clear private account-scoped caches and UI snapshots when logout or account switch is confirmed. Do not clear or recreate server-owned assets as a side effect.
- A client-side logout must request server revocation where the approved contract requires it, then clear local credentials safely. Local deletion alone is not server logout.
- A failed network request, empty response, or timeout must not be interpreted as logout success, guest status, successful recovery, or successful account switch.
- Server authorization must derive the account owner from the verified game session on every protected request; request body/path player IDs cannot select the owner.

## 4. Required server-side protections

- Verify provider issuer, audience/project/environment, signature or official provider status, subject, expiry/not-before, and nonce/state when required by the chosen provider flow.
- Enforce one active mapping for each verified `(provider_key, provider_subject)` pair using database uniqueness and atomic transactions.
- Bind every game session to the canonical internal account and enforce account lifecycle/restriction on protected operations.
- Rotate refresh credentials atomically; detect reuse/replay according to the approved session-family policy. Revoked sessions must not regain access through stale credentials.
- Authorize session listing/revocation against the authenticated account principal; opaque session references are not bearer credentials.
- Use generic external errors where needed to prevent account/provider enumeration. Apply rate limits and audit events without logging secrets.
- Require approved step-up/re-authentication for high-risk operations such as logout-all, unlink, recovery completion, or identity rebind; exact policy remains open.
- Keep recovery, identity linking, and account deletion separate from wallet/store/progression ownership. No automatic merge or asset transfer is allowed.

## 5. Acceptance matrix — NOT RUN

| Case | Required result |
|---|---|
| Provider proof submitted to a protected profile/wallet API | Reject; require game session |
| Game session belongs to Account A, request contains Account B public/internal ID | Ignore caller owner claim or reject; operate only on A where endpoint semantics permit |
| Account changes while old profile read is pending | Old response cannot overwrite new account UI |
| Logout request times out | Do not claim server revocation succeeded; handle uncertain state safely |
| Revoked/expired session used again | Protected request rejected |
| Refresh credential replay/reuse | Apply approved server-side family policy and audit |
| Provider subject already mapped to another account | Reject link; no merge or asset movement |
| Recovery request has only username/public ID/screenshot | Insufficient proof; no ownership change |
| Session list queried by another account | Deny without revealing target sessions |
| Secret appears in log/analytics/crash payload | Security test fails |

These are acceptance requirements, not executed tests. Provider-specific test vectors and exact error/status mapping await provider and backend selection.

## 6. Explicit non-decisions

This audit does not select an identity provider, credential format, token lifetime, refresh grace/retry behavior, device limit, MFA factor, step-up threshold, recovery channel, rate-limit value, session notification policy, or endpoint. No token string format, endpoint path, cryptographic algorithm, or provider SDK behavior is invented.

## 7. Verification boundary

Only repository documents were inspected and updated. No runtime authentication code, secure storage adapter, account-switch controller, server verifier, database migration, backend endpoint, or UI was implemented. Unity compilation/EditMode tests, provider sandbox tests, backend security tests, deployment, Android build, and device verification have not been performed.

**Outcome:** provider identity, internal account ownership, and Nusantara game sessions remain explicitly isolated. Account switching and stale-response isolation are documented as client requirements; server authentication/revocation remain backend responsibilities.
