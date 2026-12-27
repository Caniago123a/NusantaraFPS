# NusantaraFPS — Account Overview API and Session Boundary Alignment (Section 93)

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** REPOSITORY AUDIT + CONTRACT ALIGNMENT ONLY. No API server, endpoint, provider verifier, game-session issuer, database, or deployment exists as a result of this document.

## 1. Purpose

Align the Section 90–92 read-only account overview client with the existing identity/session and profile contracts before any HTTP transport is implemented. This section closes a contract ambiguity; it does not create a live API.

## 2. Source contracts inspected

- `Docs/AUTH_PROVIDER_TOKEN_VERIFICATION_SECURE_SESSION_GATE_3_1.md`
- `Docs/ACCOUNT_DATABASE_SCHEMA_IDENTITY_MAPPING_SESSION_PERSISTENCE_MIGRATION_GATE_3_2.md`
- `Docs/ACCOUNT_API_SESSION_DEVICE_RECOVERY_WORKFLOW_GATE_3_3.md`
- `Docs/PLAYER_PROFILE_PUBLIC_ID_USERNAME_AVATAR_PRIVACY_GATE_3_4.md`
- `Docs/PLAYER_IDENTITY_CONTRACT.md`
- `Docs/WP_B_ACCOUNT_IDENTITY_MAPPING_CONTRACT_2026-12-27.md`
- `Docs/WP_B_CANONICAL_ACCOUNT_REGISTRY_WALLET_IDENTITY_MIGRATION_ALIGNMENT_2026-12-27.md`
- Section 90 composition, Section 91 load coordinator, and Section 92 screen adapter source.

## 3. Critical credential-boundary finding

The repository currently has two different credential stages in its design:

1. **Unity provider credential** — issued by Unity Authentication and used to prove the provider principal to the trusted Nusantara identity backend during the approved exchange flow.
2. **Nusantara game-session credential** — issued by Nusantara backend after provider verification, account mapping, and account-state checks. Gate 3.1 specifies that subsequent protected APIs use the game session.

Current client source:
- `UnityAuthenticationAccessTokenProvider` reads `AuthenticationService.Instance.AccessToken`.
- `BootstrappedPlayerAccessTokenProvider` initializes/signs in through the shared UGS bootstrap before returning that provider credential.
- `AuthenticatedPlayerProfileTransport` and `AuthenticatedPlayerAccountSecurityTransport` pass the returned string directly to their request transport interfaces.
- Those request interfaces do not define whether the bearer value is a UGS provider credential or a Nusantara game-session credential.

**Required resolution:** do not wire these existing UGS token providers directly to protected profile/account-security HTTP endpoints unless the final backend contract explicitly accepts that exact provider credential on those endpoints. Under the current Gate 3.1/3.3 design, the normal protected API credential is the Nusantara game-session credential. A dedicated game-session credential provider/storage/refresh lifecycle must be designed and security-reviewed before those requests are connected.

Do not rename or silently reinterpret the current provider token as a game-session token. Do not put a provider secret, refresh credential, or game-session credential in PlayerPrefs, source control, logs, analytics, crash reports, or UI.

## 4. Canonical identity and owner rules

- The canonical owner is one stable server-issued `game_account_id UUID`.
- Unity Player ID is a verified provider principal and maps to the canonical account; it is not the wallet/profile owner key.
- `NusantaraAccountId` / API `accountId` are naming representations of the same canonical identifier, not a second account registry.
- Public Player ID, username, display name, room participant ID, device ID, and client-generated IDs are not credentials and cannot select an owner.
- Profile and security reads resolve the current account from the verified game session. Requests must not include a client-selected `accountId`, `game_account_id`, Unity Player ID, or sender identity.
- Identity-service permission does not grant wallet, store, tournament, inventory, moderation, or progression mutation authority.

## 5. Proposed read-only API boundary

These are proposed route semantics aligned with existing Gates 3.1, 3.3, and 3.4. They are not deployed endpoints and remain subject to backend/OpenAPI approval.

| Operation | Proposed route | Authorization and result |
|---|---|---|
| Read own profile | `GET /v1/me/profile` | Current verified game session only; returns a profile DTO allowlist and trusted career summary. |
| Read own account security status | `GET /v1/me/security` | Current verified game session only; returns minimal link/recovery display state, never provider subject or recovery secrets. |

Both are HTTPS-only, read-only, bounded responses. They accept no owner ID in path, query, or body. Server derives the account from the authenticated session and enforces account lifecycle restrictions and privacy policy.

### 5.1 Profile response boundary

The profile response may contain only fields approved by Gate 3.4 and the trusted statistics authority. It must not serialize a database entity directly. In particular:
- Never expose `game_account_id`, Unity Player ID/provider subject, email/phone, session/device credential, recovery factor/challenge, purchase token, payment data, moderation-private notes, or internal audit data.
- Public Player ID and username are separate from internal owner identity.
- Display name/avatar references must follow the approved catalog and moderation rules.
- Career statistics, match history, ranking, season and achievements are read-only projections from trusted Match/Tournament authorities; the client cannot submit or grant them.
- Privacy and block policy must be applied server-side wherever the response is visible to another player.

### 5.2 Account-security response boundary

The account-security response is limited to an allowlisted UI state and an optional safe provider display label. It must not return provider subject, email, phone, raw identity mapping, challenge/nonce, recovery evidence, session list, or credential material.

A service outage, empty response, invalid response, or unauthorized response must not be converted to `GuestUnlinked`. Only an authoritative server result may assert guest-unlinked status.

## 6. Existing client model alignment gaps

The source audit found these issues to resolve before wire DTO implementation:

1. `PlayerProfile.playerId` is ambiguous relative to Gate 3.4's distinct `public_player_id` and private `game_account_id`. Its wire meaning must be explicitly mapped to the approved public identifier; it must never be populated with the internal account owner or provider subject for UI display.
2. `PlayerProfile` currently contains display name, avatar ID, and statistics but no explicit public-player-ID/username/privacy contract fields. Do not invent field mappings or serialize the class as the final wire schema.
3. `PlayerProfileSummary` includes career, season and recent-achievement projections. Each nested field requires a source-of-truth and privacy allowlist; profile service must not become the authority for competitive outcomes.
4. `PlayerAccountLinkState` is a UI-facing enum with a provider display label. A backend status enum and mapping table must be approved; unknown server values fail closed to an unavailable/unknown UI state, not guest.
5. Existing request transport interfaces receive a string token but do not encode credential type, endpoint, serialization, HTTP status mapping, or retry behavior. These omissions are deliberate integration blockers, not permission to guess.

## 7. Error and transport behavior required before implementation

- 401/session-expired: stop protected reads and hand off to the approved game-session refresh/re-auth flow; do not automatically create a replacement account.
- 403/account-restricted: show a safe restricted/unavailable state; do not infer guest status.
- 404/empty profile: map only according to an explicit account/profile provisioning contract; do not create profile or wallet client-side.
- 429: respect server retry guidance within a bounded policy.
- 5xx/network/timeout: show service unavailable and preserve the distinction from guest.
- Malformed JSON, unknown enum, invalid identifiers, mismatched owner references, or invalid statistics: reject the response; do not partially display trusted-looking data.
- Cancellation and screen disposal remain cancellation; no automatic retry that can create or switch identity.
- Authorization headers and credential values must be redacted at all client/server logging, tracing, analytics, and crash-report boundaries.

Exact HTTP status mappings, JSON property names, serializer, timeout, retry, cache, and refresh semantics require an approved OpenAPI contract and are intentionally not invented here.

## 8. Required next implementation sequence

1. Approve the exact credential accepted by protected APIs and complete the game-session exchange/refresh/revoke contract.
2. Select backend host/database and implement server-side provider verification, account mapping, and game-session authorization.
3. Approve OpenAPI schemas for own-profile and own-security reads, including public ID semantics, field allowlists, error envelopes, and versioning.
4. Align C# wire DTOs separately from domain/UI models; add golden JSON fixtures and unknown-field/unknown-enum tests.
5. Implement HTTPS request transports using the approved game-session credential provider; add bounded timeout, cancellation, status mapping, and secret redaction.
6. Run backend verifier/identity tests, OpenAPI validation, Unity EditMode tests, staging integration, and Android cross-device tests.
7. Only after identity recovery and authorization pass end-to-end may protected wallet/TopUp/transfer/tournament value operations be considered for enablement.

## 9. Wallet and economy compatibility guard

- Wallet migrations 001/002 remain design drafts and contain legacy `player_id TEXT` / `actor_player_id TEXT` owner columns.
- The canonical account registry design uses `game_account_id UUID`; repository documentation already requires an additive, evidence-based migration and legacy-ID reconciliation.
- Do not cast arbitrary TEXT IDs to UUID, rename applied migrations, create a second wallet authority, or infer ownership from display name/device.
- Both TopUp and TournamentReward diamond buckets remain transferable with source provenance retained for audit. Ordinary matches do not grant diamonds.
- This section does not activate wallet writes, purchase verification, tournament credit, or player transfers.

## 10. Acceptance checklist — NOT RUN

- [ ] Provider credential is accepted only at the explicitly approved exchange boundary.
- [ ] Protected profile/security endpoints require the approved Nusantara game session, unless a separately reviewed design explicitly changes that decision.
- [ ] Server derives one canonical account from verified session; client owner IDs are ignored/rejected.
- [ ] Public profile response contains only Gate 3.4 allowlisted fields.
- [ ] Internal account ID, provider subject, contact/recovery/session/payment secrets never leak.
- [ ] Account security status is authoritative; outages never appear as guest.
- [ ] Unknown/malformed response fields and enum values fail closed.
- [ ] 401/403/404/429/5xx and cancellation map to explicit safe UI states.
- [ ] Profile statistics originate from trusted Match/Tournament authorities.
- [ ] Cross-device reads resolve the same canonical account after recovery.
- [ ] Logs, traces, analytics and crash reports contain no credential values.
- [ ] Unity, backend, OpenAPI and Android integration tests pass on staging.

## 11. Status and non-claims

Section 93 is a repository contract-alignment audit and implementation plan. No C# transport, API endpoint, OpenAPI file, serializer, session credential storage, verifier, backend, SQL migration, or scene wiring was added. No API call, database query, Unity compilation, NUnit/EditMode execution, Android build/device test, or live account read was performed.

**Outcome:** the next safe code change is blocked on the credential/API decision and backend implementation. Do not connect Section 92 to live account endpoints by guessing a URL or treating the current UGS provider token as a Nusantara game-session credential.
