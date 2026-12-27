# NusantaraFPS — Section 94: Typed Game Session Credential Contract

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** CLIENT CONTRACT ONLY. No session exchange, refresh, secure storage, HTTP implementation, backend, or runtime wiring is provided by this section.

## 1. Objective

Turn the Section 93 credential distinction into compile-time API boundaries so future protected account transports cannot accidentally accept the existing Unity provider-token interface as if it were a Nusantara game-session credential.

## 2. Credential stages remain separate

| Credential | Source | Intended boundary |
|---|---|---|
| Unity Authentication access/ID token | `IPlayerAccessTokenProvider` / UGS adapter | Trusted provider verification and approved exchange flow only, unless a separately approved backend contract explicitly specifies otherwise. |
| Nusantara game-session credential | `IPlayerGameSessionCredentialProvider` | Protected Nusantara APIs after server-side provider verification, account mapping and session issuance. |

No implicit conversion, shared string provider, fallback, or credential-type guessing is permitted.

## 3. Added source contracts

- `Assets/Scripts/Player/PlayerGameSessionCredential.cs`
  - Non-empty typed wrapper for the Nusantara-issued secret.
  - `ToString()` returns a redacted marker; never reveals the bearer value.
  - The `Value` property is still secret material and may only be read by an approved transport. It must not be logged, displayed, serialized into ordinary DTOs, or persisted in plaintext.
- `Assets/Scripts/Player/IPlayerGameSessionCredentialProvider.cs`
  - Separate provider contract returning the typed credential or null when no Nusantara session exists.
  - Implementations must eventually use approved secure storage and refresh behavior; no implementation is supplied here.
- `Assets/Scripts/Player/IPlayerGameSessionProfileRequestTransport.cs`
  - Typed credential boundary for the protected own-profile read.
- `Assets/Scripts/Player/IPlayerGameSessionAccountSecurityRequestTransport.cs`
  - Typed credential boundary for the protected own-account-security read.
- `Assets/Tests/EditMode/Player/PlayerGameSessionCredentialTests.cs`
  - Source tests cover empty-value rejection, redacted string representation, typed provider return, and cancellation propagation.

The new request interfaces accept no account ID, player ID, provider subject, or owner selector. The server must derive the canonical owner from the verified game session.

## 4. Deliberate non-integration

The new interfaces are contracts only. Existing Section 90 composition and Section 92 screen adapter are not switched to these interfaces because:
- no approved Nusantara session exchange endpoint or response schema exists;
- no approved secure session storage implementation exists;
- no refresh/rotation/revocation client contract is implemented;
- no backend issuer/verifier or staging environment is available;
- existing `IPlayerAccessTokenProvider` continues to represent the Unity Authentication credential and must not be silently reinterpreted.

Do not construct a fake game-session credential from the UGS access token. Do not create a hardcoded token, placeholder production endpoint, or local-only bypass.

## 5. Security requirements for future implementations

- Game-session credential is issued only after server-side validation of provider proof, issuer/audience/environment/expiry/nonce as applicable, identity mapping, and account lifecycle policy.
- Credential must be scoped to the intended game API audience and expire according to an approved policy.
- Secure storage must use platform-appropriate Android protected storage; no PlayerPrefs, plaintext files, source control, analytics, crash reports, or logs.
- Refresh rotation and reuse detection are server-authoritative and atomic. Revocation/expiry must stop protected requests.
- On cancellation, do not retain or replay a stale request. On missing credential, fail closed as authentication required; never create a guest account as an implicit retry.
- Error and telemetry handling must redact the credential and Authorization header.
- The API transport must use HTTPS, bounded request/response sizes, cancellation, safe error mapping, and no caller-supplied owner ID.

## 6. Acceptance tests — source added, execution NOT RUN

Source-level test coverage added for:
- null/empty/whitespace credential rejection;
- no secret disclosure through `ToString()`;
- typed credential provider result;
- cancellation propagation.

Not tested in this environment:
- Unity compilation or assembly/package resolution;
- NUnit/EditMode execution;
- Android secure storage;
- token exchange/refresh/revoke;
- HTTP/API behavior;
- backend signature/audience/issuer verification;
- staging or cross-device recovery.

## 7. Next gates

1. Approve the provider proof exchange contract and backend verifier.
2. Implement server-issued game-session lifecycle and session persistence.
3. Approve secure Android storage and refresh/revocation policy.
4. Implement a concrete credential provider without exposing secrets.
5. Approve versioned OpenAPI response/error schemas.
6. Implement typed HTTPS transports and DTO mapping.
7. Run Unity EditMode, backend security, staging, and Android device tests before enabling any value-bearing economy operations.

## 8. Economy and project invariants

- Canonical owner remains server-issued `game_account_id UUID`; client IDs never select ownership.
- Both TopUp and TournamentReward diamond source buckets remain transferable; provenance remains auditable.
- Ordinary matches do not grant diamonds.
- No wallet, purchase, tournament, recovery, or multiplayer authorization is changed by this client contract.

**Section 94 outcome:** compile-time credential-type boundaries and source tests are committed. No runtime authentication feature or successful test execution is claimed.
