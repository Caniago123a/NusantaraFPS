# NusantaraFPS — Player Profile Backend Integration Plan

**Status:** planning document. No backend provider has been selected, configured, or deployed.

## Existing Unity client boundary

The Player assembly now contains:
- `IPlayerProfileTransport`: profile service orchestration interface.
- `AuthenticatedPlayerGameSessionProfileTransport`: typed adapter requiring a Nusantara game-session credential provider and typed request transport.
- `IPlayerGameSessionProfileRequestTransport`: request boundary that accepts `PlayerGameSessionCredential`, not a raw provider-token string.
- `PlayerProfileService`: calls the transport and validates the returned `PlayerProfileSummary`.
- Profile, career, tournament, season, leaderboard, and achievement read models.

There is intentionally no concrete HTTP implementation. A transport must not be added until the identity provider, token format, API host, and Unity 6.3-compatible networking approach are confirmed.

## Intended request flow

1. Player authenticates through the selected provider.
2. The client sends provider proof only to the approved exchange boundary.
3. The backend verifies provider proof, resolves the canonical account, checks account lifecycle, and issues a Nusantara game-session credential.
4. An approved credential provider supplies the typed `PlayerGameSessionCredential` to the profile adapter.
5. A concrete `IPlayerGameSessionProfileRequestTransport` sends `GET /v1/me/profile-summary` over HTTPS with that game-session credential.
6. The backend verifies the game session and derives the canonical account owner from the session; no owner ID is sent by the client.
7. The backend returns the versioned, allowlisted public profile summary and shared Gate 3.3 error envelope.
8. `PlayerProfileService` validates the payload.
9. UI displays only a successful validated result and provides explicit authentication/restriction/retry states otherwise.

## Implementation requirements

- Use HTTPS only; reject clear-text HTTP.
- Provider proof must come from the official provider SDK/API and may only be used at the approved exchange boundary.
- Protected profile requests must use the Nusantara game-session credential; never pass `IPlayerAccessTokenProvider` output directly to protected APIs.
- Never accept a player ID from the caller as the identity proof.
- Never embed privileged backend secrets in the Android client.
- Apply request timeout and cancellation.
- Bound response size and reject malformed JSON.
- Treat 401 as an expired/invalid/revoked Nusantara session and follow the approved refresh/re-auth lifecycle; never fall back to a provider token.
- Treat 403 as an authoritative restriction/access denial, not a guest state.
- Apply bounded exponential backoff only to safe GET requests and transient failures.
- Do not cache private profile data longer than necessary; define logout/account-switch cache clearing.
- Do not log access tokens or sensitive account data.
- Use the shared Gate 3.3 error envelope (`code`, `message`, `correlation_id`) and map it to stable UI states; redact credentials and private identity data.

## Test plan before connecting production

1. No transport configured.
2. Valid authenticated response.
3. Expired or invalid token.
4. Account restricted.
5. Empty or malformed response.
6. Player ID mismatch between profile and career.
7. Mismatched career totals.
8. Duplicate or foreign-player achievement.
9. Slow response, timeout, and cancellation.
10. Logout/account switch clears previously displayed profile data.
11. Pagination and leaderboard tie-break consistency.
12. Rate limit and temporary server failure handling.

## Unity 6.3 and provider gate

The project targets Unity 6.3 LTS and currently has only a prototype anonymous room identity. Confirm official package/API compatibility for the exact Unity version before selecting token APIs or adding packages. Keep the backend provider decision aligned with `Docs/BACKEND_ARCHITECTURE_DECISION.md` and account recovery requirements in `Docs/PLAYER_ACCOUNT_AND_AUTHENTICATION_PLAN.md`.

## Mobile-first workflow

The repository contract and documentation can be prepared through GitHub from an Android phone. Actual Unity compilation, EditMode test execution, Android build, and device verification still require an appropriate Unity build environment. Do not represent GitHub file creation as a completed Unity build.

## Release gate

Do not show real online profile/leaderboard status, grant awards, or connect wallet operations based solely on client-side data. Deploy and verify the backend, authentication, privacy controls, and integration tests first.


## Section 107 contract reconciliation

The API draft has been aligned with Gate 3.3 and Section 94:
- Protected profile and leaderboard reads use a Nusantara-issued game-session credential.
- Provider proof is confined to the approved exchange boundary.
- The server derives the internal account owner from the verified game session; the client supplies no owner selector.
- Public `playerId` values must be public-safe references and must never expose internal `game_account_id` or provider subject.
- Errors use the shared `code`, `message`, `correlation_id` envelope. A server-generated correlation reference is authoritative.
- A 401 follows the approved session refresh/re-auth lifecycle; a 403 remains an account restriction/access denial.

The typed client adapter from Section 106 is still not wired to a concrete HTTP transport. No backend host, token format, issuer, session lifetime, refresh policy, serializer, or live endpoint is invented or selected here.
