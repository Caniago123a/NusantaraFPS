# NusantaraFPS — Player Profile Backend Integration Plan

**Status:** planning document. No backend provider has been selected, configured, or deployed.

## Existing Unity client boundary

The Player assembly now contains:
- `IPlayerProfileTransport`: authenticated transport interface.
- `PlayerProfileService`: calls the transport and validates the returned `PlayerProfileSummary`.
- Profile, career, tournament, season, leaderboard, and achievement read models.

There is intentionally no concrete HTTP implementation. A transport must not be added until the identity provider, token format, API host, and Unity 6.3-compatible networking approach are confirmed.

## Intended request flow

1. Player signs in through the selected identity provider.
2. An authentication adapter obtains a current short-lived access token.
3. A concrete `IPlayerProfileTransport` sends `GET /v1/me/profile-summary` over HTTPS.
4. The backend verifies the token and derives the player's account from its verified subject.
5. The backend returns a minimal profile summary.
6. `PlayerProfileService` validates the payload.
7. UI displays only a successful validated result and provides retry/error states otherwise.

## Implementation requirements

- Use HTTPS only; reject clear-text HTTP.
- Obtain tokens from the official authentication SDK/API, not from user-entered strings.
- Never accept a player ID from the caller as the identity proof.
- Never embed privileged backend secrets in the Android client.
- Apply request timeout and cancellation.
- Bound response size and reject malformed JSON.
- Treat 401 as an authentication refresh/re-login path, not an infinite retry.
- Apply bounded exponential backoff only to safe GET requests and transient failures.
- Do not cache private profile data longer than necessary; define logout/account-switch cache clearing.
- Do not log access tokens or sensitive account data.
- Map server errors to stable error codes for UI.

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
