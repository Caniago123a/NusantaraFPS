# NusantaraFPS — Player Session Lifecycle Security Gate 0.7

**Tanggal:** 27 Desember 2026  
**Branch:** feature/faksi-skenario-nusantara  
**Status:** lifecycle and security contract only. No session backend, device manager, refresh-token implementation, or production logout/revocation UI exists.

## 1. Scope and invariants

This gate defines how a trusted game account session behaves across login, device change, reconnect, logout, credential expiry, provider outage, and suspected compromise.

Invariants:
1. `game_account_id` is the stable owner key; session IDs, device labels, provider subjects, Unity Player IDs, room participant IDs, and public player tags are not interchangeable.
2. A session is authenticated only after server-side validation of the provider credential and internal account mapping.
3. Client-side state, local timestamps, room codes, device identifiers, and cached profile data never authorize protected actions.
4. Session revocation blocks future protected requests after the server's documented propagation boundary; clients must not claim immediate global logout until verified.
5. Reconnect restores an existing authenticated account/participant only after fresh session validation; it never creates a second wallet, profile, tournament entry, or match participant.
6. Tokens and secrets are never written to logs, analytics, crash reports, screenshots, or public room metadata.
7. Provider/backend outage fails closed for protected mutations. Cached read-only presentation may be shown as stale and clearly labeled.
8. Identity/session services do not mint or mutate diamonds, XP, weapon entitlements, tournament prizes, or match results.

## 2. Identifier separation

- Provider credential: short-lived credential issued by selected identity provider.
- Provider subject: stable provider-side subject extracted only after trusted verification.
- `game_account_id`: backend-generated stable account owner key.
- `session_id`: backend session-family identifier, opaque and non-authorizing by itself.
- `device_record_id`: backend-generated opaque device/session label record; not hardware fingerprint proof.
- Unity Authentication Player ID: provider/session-layer identifier; never assume it is permanent or recoverable.
- Room participant ID: transport/session membership identifier, mapped server-side to the internal account.
- Public player tag: safe display/search identifier, not proof of ownership.

No device fingerprinting or collection of IMEI, advertising ID, serial number, or precise location is required by this contract.

## 3. Session state machine

Conceptual server-authoritative states:
- CREATED: authentication exchange started, not yet trusted.
- ACTIVE: credential and account mapping verified.
- RENEWAL_PENDING: renewal/refresh exchange in progress.
- EXPIRED: credential/session validity ended.
- REVOKED: session family explicitly invalidated.
- RISK_RESTRICTED: sensitive operations blocked pending risk review.
- CLOSED: user logout or lifecycle completion recorded.

Transitions:
- CREATED -> ACTIVE only after trusted provider verification and account resolution.
- ACTIVE -> RENEWAL_PENDING -> ACTIVE only after provider/backend-approved renewal.
- ACTIVE or RENEWAL_PENDING -> EXPIRED when trusted validity ends.
- ACTIVE -> REVOKED on logout-this-device, logout-all, credential compromise, account recovery/rebind, or approved security action.
- ACTIVE -> RISK_RESTRICTED on server-side risk policy; only audited clearance restores ACTIVE.
- EXPIRED/REVOKED/CLOSED sessions cannot be revived; a new authenticated exchange creates a new session family.
- Duplicate/reordered client events cannot roll server state backwards. State changes use a monotonic server-side version and atomic updates.

Exact token lifetimes, refresh mechanism, revocation propagation target, and concurrent-session limits must follow the selected provider and measured backend design; this document does not invent numeric values.

## 4. Login and session establishment

1. Client uses the selected provider's supported SDK sign-in flow.
2. Client submits provider credential over TLS to the backend; the backend validates signature and required claims using the provider's current official profile.
3. Backend resolves the unique provider/issuer/environment/subject mapping to `game_account_id`; no client-supplied account ID is trusted.
4. Backend creates a session record and returns only the documented client session response.
5. Protected API derives account ownership from the validated session, never from request body account IDs.
6. The client fetches profile, wallet, inventory, progression, entitlements, and match/tournament history as separate authorized snapshots.
7. A failed or ambiguous identity exchange must not silently create a second account or wallet.

## 5. Renewal and expiry

- Use only the provider's documented token renewal mechanism; do not invent a custom refresh token or extend provider token expiry.
- Renewal requests are serialized or safely idempotent per session family to prevent refresh races.
- A stale renewal response must not overwrite a newer session version.
- If renewal fails due to invalid/revoked credential, mark local UI signed-out and require a fresh sign-in.
- If the provider is temporarily unavailable, preserve no more than explicitly permitted read-only cached display; block wallet mutations, transfers, purchases, tournament entry/claim, competitive reward claims, and identity changes.
- Client wall-clock changes do not extend or shorten trusted server validity.
- Do not store provider secrets in PlayerPrefs, plain files, source code, or analytics. Secure platform storage must be selected and verified for Android before persistence is implemented.

## 6. Logout and revocation

Required conceptual operations:
- Logout this device/session family.
- Logout all sessions for the internal account.
- Revoke sessions after approved account recovery, identity rebind, credential compromise, or security incident.

Requirements:
1. Server authenticates the request and resolves account ownership from session.
2. Logout-this-device revokes the relevant session family; logout-all increments a server-side account/session revocation version or uses an equivalent authoritative mechanism.
3. Every protected API checks current revocation state according to a documented consistency/propagation design.
4. Client clears local authenticated state and sensitive cached material after server confirmation; if offline, it shows logout pending and retries safely without claiming global revocation.
5. Revocation requests are idempotent; retries cannot restore a revoked session.
6. Session revocation never deletes the game account, profile, inventory, wallet ledger, campaign, rank, match history, or tournament records.
7. A failed logout response must not be presented as confirmed server-side logout.

## 7. Device/session list and user controls

If product UI later exposes active sessions:
- Show only safe labels (for example, user-selected device nickname, platform family, approximate last-active time) supported by collected data.
- Do not claim a device identity is verified from a hardware fingerprint.
- Allow revoking a selected session and all sessions.
- Avoid exposing IP addresses, precise location, provider subject, token metadata, or internal IDs to other players.
- Define retention and deletion policy for device/session records before production.
- Do not promise a maximum device count until concurrent-session policy and backend enforcement are selected.

## 8. Room and match reconnect boundary

- Room membership is not authentication; a join code/password is not account ownership.
- On reconnect, backend revalidates the same `game_account_id` and match membership before restoring the participant.
- A revoked, expired, or risk-restricted session cannot rejoin protected competitive activity.
- Duplicate connections for one account follow a server-defined policy; never allow two active combatants or duplicate roster entries for one account.
- Match authority owns reconnect grace, participant slot reservation, state snapshot, and timeout rules. These values remain product/technical decisions and are not invented here.
- A room/session reconnect must not reset match stats, duplicate kill/death/assist records, create a second tournament entry, or change team assignment.
- If the match authority is unavailable, do not fabricate a local authoritative reconnect.

## 9. Economy and valuable-action boundary

Every mutation must derive the account from the authenticated server session and enforce authorization independently:
- TopUp: validate platform purchase with trusted server receipt verification and idempotent transaction processing.
- Diamond transfer: sender identity from session; recipient is a validated target; atomic debit/credit and provenance preserved.
- Tournament registration/prize: trusted tournament service and eligibility.
- XP/rank/weapon entitlement: trusted match/campaign/progression authority.
- Logout/revocation/renewal/reconnect must never credit, debit, transfer, reclassify, or reset diamonds.
- Purchased/TopUp and TournamentPrize buckets remain separately auditable and both transferable under the approved Master Project rule.
- No client session flag or cached balance can authorize any mutation.

## 10. Logging, abuse, and incident response

- Log opaque session event ID, internal account reference under access control, event type, result code, server timestamp, and correlation ID as minimum operational metadata.
- Redact Authorization headers, provider tokens, refresh credentials, passwords, OTPs, recovery codes, and raw provider payloads.
- Rate-limit sign-in, renewal, logout-all, and session enumeration; apply abuse controls without relying on invasive device fingerprinting.
- Alert on unusual repeated failures, concurrent session anomalies, repeated recovery/rebind, and revocation races.
- Privileged session inspection/revocation requires least privilege and audit.
- Define incident response, key rotation, provider outage, breach notification, and data-retention procedures before production.

## 11. Required acceptance tests

1. Invalid, expired, revoked, wrong-issuer/audience/environment credentials are rejected by the trusted backend.
2. Client-supplied `game_account_id`, player tag, room code, or device ID cannot impersonate another account.
3. A valid login resolves the existing internal account and never creates a duplicate wallet/profile.
4. Expired session cannot access protected APIs; client clock manipulation cannot extend validity.
5. Renewal races and stale responses cannot overwrite newer session state.
6. Logout-this-device invalidates that session; logout-all invalidates every session covered by the authoritative policy.
7. Retried logout is idempotent and cannot reactivate a revoked session.
8. Offline logout is clearly pending until server confirmation; UI does not falsely claim global revocation.
9. Recovery/rebind revokes sessions according to policy without deleting player data.
10. Provider outage blocks protected mutations and does not silently create a guest replacement.
11. Reconnect restores only the same authenticated account and existing match participant; duplicate combatant/roster entry is rejected.
12. Reconnect does not duplicate stats, tournament entry, rewards, or wallet records.
13. Room code/password alone cannot authenticate a player or authorize wallet access.
14. Session lifecycle events never mint, burn, move, or reclassify diamonds or grant XP/items.
15. Both diamond provenance buckets remain auditable and transferable under the approved rule.
16. Tokens and credentials are absent from logs, analytics, crash reports, and room metadata.

All tests use isolated synthetic accounts and no real-money transactions.

## 12. Release status

- [x] Session states and identifier boundaries specified.
- [x] Login, renewal, expiry, logout, and revocation contracts specified.
- [x] Multi-device controls and reconnect authority boundary specified.
- [x] Economy isolation and diamond provenance preserved.
- [ ] Identity/session provider selected and adapter implemented.
- [ ] Backend session store, revocation checks, and APIs implemented.
- [ ] Android secure credential storage selected and verified.
- [ ] Session/device UI and support operations implemented.
- [ ] Synthetic concurrency, revocation, reconnect, and abuse tests run.
- [ ] Privacy/security/legal review complete.
- [ ] Unity compile, Play Mode, Android build and device tests run.

Gate 0.7 is a design contract only. It does not implement session management, global logout, device management, or production reconnect.
