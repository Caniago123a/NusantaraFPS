# NusantaraFPS — Account Linking & Recovery Security Gate 0.6

**Tanggal:** 27 Desember 2026  
**Branch:** feature/faksi-skenario-nusantara  
**Status:** policy, state machine, and acceptance design only. No login/link/recovery UI or backend endpoint is implemented.

## 1. Purpose and invariants

This gate turns the existing provider-agnostic account lifecycle contract into operational security requirements while preserving the existing internal account model.

Non-negotiable invariants:
1. A player's permanent owner key is the backend-generated game_account_id.
2. Linking a recoverable identity must not change that ID or create a second profile, wallet, progression record, inventory, entitlement, or match history.
3. A provider identity may have at most one active mapping to one game account within its provider/issuer/environment namespace.
4. No automatic account merge, wallet merge, balance transfer, or identity takeover.
5. A client, display name, public player tag, device identifier, screenshot, or purchase receipt alone cannot authorize account recovery.
6. Guest-only limitations are disclosed honestly. No cross-device recovery promise until end-to-end tested.
7. No live bearer token, password, OTP, refresh token, recovery code, or provider secret is collected by support or stored in application logs.
8. Sensitive actions fail closed during identity provider outage or unresolved account conflict.

## 2. Account security state machine

Conceptual account security states:
- GUEST_UNSECURED: current session has only a temporary/anonymous identity and no verified recovery method.
- LINK_PENDING: a one-time linking challenge has been issued and awaits provider verification.
- LINKED_SECURE: at least one supported recovery identity is verified and attached.
- RECOVERY_REVIEW: recovery request is being reviewed; sensitive actions may be restricted.
- SECURITY_RESTRICTED: automated or human security control has temporarily limited sensitive actions.
- DELETION_PENDING: deletion request has entered an approved retention/legal workflow.

Transitions:
- GUEST_UNSECURED -> LINK_PENDING -> LINKED_SECURE only after challenge, provider verification, and atomic mapping transaction succeed.
- LINK_PENDING -> GUEST_UNSECURED when challenge expires, is cancelled, or fails. No identity mapping is written.
- LINKED_SECURE -> LINKED_SECURE when another approved identity is added after step-up verification.
- LINKED_SECURE -> SECURITY_RESTRICTED or RECOVERY_REVIEW only through audited policy.
- RECOVERY_REVIEW -> LINKED_SECURE only after verified recovery and notification controls; otherwise -> SECURITY_RESTRICTED or closed/rejected according to policy.
- Unlinking the last recovery method is prohibited unless another recovery method is already verified and step-up authentication succeeds.
- Account deletion is separate from unlinking and must not silently erase purchase/accounting records that must be retained.

A state transition is server-authoritative, transactional, versioned, and audited. Client UI is a projection of confirmed server state.

## 3. Linking challenge contract

Conceptual challenge record:
- challenge_id: cryptographically random opaque identifier.
- game_account_id: server-resolved account bound to the authenticated session.
- session_id/session_version: binding to current authenticated session or server-side session family.
- purpose: LINK_IDENTITY.
- nonce_hash: hash of a high-entropy one-time nonce; raw nonce is returned only through the intended secure flow and never logged.
- created_at, expires_at, consumed_at.
- attempt_count, status.
- idempotency_key for safe request retry.

Requirements:
1. Challenge generated only after current account authentication and step-up where risk policy requires.
2. Short expiry; exact duration is a product/security decision to validate during implementation, not invented here.
3. Single use enforced by atomic compare-and-set/transaction.
4. Challenge bound to current game_account_id, session, purpose, and provider flow.
5. Provider credential must be verified server-side, including signature, issuer, audience/nonce/state and expiry as required by that provider.
6. Linking transaction inserts the external identity only if the unique active identity constraint is satisfied.
7. If identity already belongs to another account, reject without disclosing that account's existence and create no merge.
8. Duplicate retries return the same completed outcome for the same idempotency key; a different challenge cannot consume an old response.
9. Rate-limit challenge creation and verification attempts.

## 4. Login on a new device

- User completes the supported provider sign-in through the provider SDK.
- Backend validates the exact documented credential and resolves provider/issuer/subject/environment.
- Existing active mapping resolves the same game_account_id.
- The client then reloads profile, campaign completion, rank, inventory, loadout, weapon entitlements, wallet snapshot, tournament history, and match history from trusted services.
- The client must not initialize a second wallet or seed duplicate progression when the identity is already mapped.
- Unknown identity follows an explicit new/guest account flow with a clear warning; never guess or search by display name.
- If the provider is unavailable, do not fall back to a different account identity or create a replacement account silently.

## 5. Unlink and account change

- Require recent step-up authentication for unlink, provider replacement, and changes to recovery methods.
- Do not unlink the last verified recovery method unless a replacement has already been verified and attached.
- Revoke relevant sessions after a security-sensitive identity change; notify existing verified channels where supported.
- A change in device must not change wallet ownership.
- A request to move an identity from one game_account_id to another is a recovery/support case, not a normal unlink/link operation.
- No account merge endpoint is included in this gate.

## 6. Recovery case policy

Case states:
- OPENED
- EVIDENCE_REQUIRED
- UNDER_REVIEW
- APPROVED
- REJECTED
- CLOSED

Allowed data:
- case ID, claimed public player tag (search hint only), contact channel supplied by claimant, reason category, timestamps, review outcome code, reviewer ID, and minimum risk metadata.
- Evidence attachments, if any, must be kept in a separate restricted system with explicit retention/deletion policy and access audit.
- Never store passwords, OTPs, bearer/refresh tokens, recovery codes, full payment card data, or raw authorization headers.

Decision policy:
1. Opening a case does not prove ownership and does not reveal whether an account exists.
2. Player tag/display name is only a routing hint, never proof.
3. Support cannot ask the player to disclose provider password, OTP, bearer token, or recovery code.
4. Purchase transaction references may be considered only as one signal if the platform's policy permits; they are not by themselves sufficient proof and must not be used to reveal private account data.
5. Evidence standards, reviewer training, escalation threshold, and legal/privacy retention policy must be approved before real recovery is offered.
6. Approval requires a controlled rebind process: verify the new identity, ensure it is not mapped elsewhere, step-up/review authorization, commit atomically, revoke old sessions, and notify channels where possible.
7. Rejection or insufficient evidence leaves current identity mapping and wallet unchanged.
8. Every reviewer action is audited; privileged support access is least-privilege and time-bounded.

## 7. Sensitive-operation safeguards

Until linking/recovery, token verification, and backend authorization have passed end-to-end tests, keep these operations disabled in production:
- real-money TopUp and diamond credit;
- player-to-player diamond transfers;
- paid tournament entry and valuable prize claims;
- account identity rebind/unlink;
- permanent competitive rewards with material value.

Once enabled, apply risk checks to:
- TopUp receipt credit;
- both Purchased and TournamentPrize diamond transfers;
- tournament prize claims;
- changes to recovery identity;
- high-value or unusual account activity.

Identity linking/recovery never changes diamond provenance. Purchased/TopUp and TournamentPrize buckets remain separately auditable, and both remain transferable under the approved Master Project rule. Recovery does not move balances between players or buckets.

## 8. Notifications, privacy, and support

- Notify existing verified channels about successful link/unlink/recovery and suspicious changes when supported.
- Notification must avoid exposing sensitive provider subjects or another account's details.
- Provide a clear in-game security status and safe support route.
- Collect minimum personal data and define retention, deletion, access, and incident response before production.
- Never put personal documents into the public repository or ordinary game analytics.
- Do not promise human recovery availability or response times until an actual support operation exists.

## 9. Required acceptance tests

Identity continuity:
1. Guest account creates one stable internal ID.
2. Linking identity keeps internal ID, profile, campaign, rank, inventory, weapon entitlements, statistics, match history, and wallet ownership unchanged.
3. Login from a second device resolves the same account and reloads server snapshots.
4. Unknown identity enters explicit guest/new-account flow without silently duplicating a known account.

Challenge security:
5. Expired, consumed, wrong-purpose, wrong-session, wrong-account, or altered challenge is rejected.
6. Concurrent use of one challenge results in at most one successful link.
7. Repeated idempotent request does not create duplicate identity mapping.
8. Identity already mapped elsewhere is rejected without account enumeration or merge.
9. Provider outage and timeout do not create fallback account or mutate wallet.
10. Last recovery method cannot be removed without a verified replacement and step-up authentication.

Recovery security:
11. Player tag/display name/screenshot alone cannot approve recovery.
12. Support workflow never requests password, OTP, bearer token, refresh token, or recovery code.
13. Insufficient evidence leaves mapping, wallet, and progression unchanged.
14. Approved recovery rebinds only after new identity verification, uniqueness check, atomic commit, session revocation, and audit.
15. Recovery status response does not reveal whether a different player's account exists.

Economy isolation:
16. Linking, unlinking, recovery review, rejection, and approval do not mint, burn, move, or reclassify diamonds.
17. Both purchased and tournament-prize diamond buckets remain independently auditable and transferable under the approved rule.
18. Identity service cannot issue TopUp credit, tournament prize, XP, or weapon entitlement.

All tests require synthetic identities and isolated test data. No live player data or real-money transactions.

## 10. Release status and next gate

- [x] Security states and transitions specified.
- [x] One-time challenge requirements specified.
- [x] Device-change identity continuity specified.
- [x] Unlink/last-recovery-method protections specified.
- [x] Recovery case states and evidence boundaries specified.
- [x] Economy isolation and diamond provenance preserved.
- [ ] Provider-specific linking flow selected — not selected.
- [ ] UI and support operation — not implemented.
- [ ] Backend endpoints/database — not implemented.
- [ ] Synthetic end-to-end tests — not run.
- [ ] Privacy/legal/support policy review — not completed.
- [ ] Unity compile, Play Mode, Android build/test — not run.

Gate 0.6 is a security policy and acceptance design only. It does not enable account recovery or make guest accounts recoverable.
