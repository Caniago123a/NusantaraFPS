# Unity wallet client integration plan

**Status:** authenticated client orchestration seam and Unity Authentication token adapter added at source level; no concrete HTTP transport, production URL, backend, or live wallet service exists.

## Intended dependency direction

Unity UI / `DiamondWalletV1Service`
→ `AuthenticatedDiamondWalletV1Transport`
→ `IDiamondWalletV1RequestTransport`
→ concrete HTTPS API transport
→ trusted wallet backend
→ PostgreSQL transaction and append-only ledger

The Android client must never connect directly to PostgreSQL.

## Implemented source-level boundary

- `IPlayerAccessTokenProvider` supplies the active short-lived session credential through an existing provider-neutral interface.
- `AuthenticatedDiamondWalletV1Transport` obtains a token for each wallet read/transfer, rejects missing credentials before dispatch, preserves the exact transfer request object, and passes cancellation through.
- `IDiamondWalletV1RequestTransport` is the lower-level authenticated request seam. A future implementation must use HTTPS and must not accept caller-supplied sender identity.
- EditMode test source covers token forwarding, missing-token rejection, invalid transfer short-circuit, exact request preservation, and cancellation before token acquisition.
- These are orchestration contracts and fakes only; there is still no HTTP implementation, provider SDK adapter, API URL, backend, or live wallet operation. Tests and Unity compilation have NOT been run.

## Required client-side responsibilities

- Obtain the current session credential from the selected authentication SDK through a narrow token-provider interface.
- Send requests only over HTTPS.
- Send the same `requestId` in the request body and `Idempotency-Key` header.
- Preserve the exact request ID and payload when the outcome is unknown; do not create a new request ID to retry.
- Treat backend wallet snapshots as authoritative. Never optimistically add or subtract displayed balances.
- Distinguish rejected responses from unknown outcomes such as network timeout.
- Do not log bearer tokens, payment data, or private account details.
- Handle cancellation and disposal of network requests safely.

## Decisions required before writing the concrete HTTP adapter

1. Confirm the Unity Authentication SDK package/version and use its current `AuthenticationService.AccessToken` as the short-lived UGS bearer JWT; backend verifier must validate the UGS ID token per the official token profile. Do not use sessionToken or a Google/Apple external-provider token.
2. Choose and deploy the backend host; record the real HTTPS API base URL.
3. Confirm the exact token type, issuer, audience, expiry behavior, and account-linking flow.
4. Confirm response and error payloads against the deployed API.
5. Add Unity assembly references and package dependencies only after verifying the selected Unity 6.3 LTS SDK APIs.

## Why the adapter is intentionally not implemented yet

A guessed token field or unverified JWT check could make account impersonation possible. A placeholder URL cannot deliver requests. The provider-specific `IPlayerAccessTokenProvider` implementation and concrete HTTP request transport must be written against the exact resolved Authentication SDK package and deployed API contract, then compiled and tested in Unity 6.3 LTS. The manifest currently does not declare `com.unity.services.authentication`, so this package/API dependency is not yet verified.

## Phone-only workflow

The documentation and source files can be reviewed from GitHub on Android. A real Unity compile, EditMode test run, Android build, and device test still require a compatible Unity Editor/build environment; GitHub commits alone do not perform those checks.

## UGS Authentication SDK adapter implementation (Section 82)

The repository now declares `com.unity.services.authentication@3.9.1`, the released Authentication package listed by Unity for Editor 6000.3 / Unity 6.3. The `NusantaraFPS.Player` assembly references `Unity.Services.Authentication`.

`UnityAuthenticationAccessTokenProvider` implements `IPlayerAccessTokenProvider` by reading `AuthenticationService.Instance.IsAuthorized` and `AuthenticationService.Instance.AccessToken`. It returns null when the player is not currently authorized or the token is empty, observes cancellation, and never exposes `SessionToken`. It does not initialize Unity Services or sign in; the application authentication bootstrap remains responsible for that lifecycle.

A delegate-injection constructor supports deterministic EditMode tests without depending on a live Unity Authentication singleton. Tests cover authorized token return, unauthorized rejection, empty token, cancellation, and null dependencies.

**Important:** package declaration and source commits are not proof Unity Package Manager resolved the dependency or that code compiles. Unity 6.3 must resolve packages and compile the project; the new tests must be run in EditMode. Backend token verification and HTTPS wallet transport remain separate unimplemented gates.

## Shared player authentication bootstrap (Section 83)

- Added `PlayerAuthenticationBootstrap` as the shared serialized initialization/sign-in boundary for Unity Services and Unity Authentication.
- The bootstrap initializes Unity Services, checks `IsAuthorized` (not merely `IsSignedIn`), and calls `SignInAnonymouslyAsync` only when the current player is not authorized. Unity documents this method as restoring a cached player session when one exists; when none exists, it creates a new anonymous player.
- The bootstrap does not clear session credentials, sign out users, or intentionally replace an identity. Anonymous accounts still need a linked platform identity/account recovery path to avoid loss on uninstall.
- `NusantaraRoomService.InitializeAsync` now delegates to this shared bootstrap instead of maintaining a separate `isInitializing` loop. This is the first integration consumer; profile and wallet composition roots should use the same bootstrap before invoking their authenticated transports.
- Added injected-dependency EditMode source tests for already-authorized state, sign-in path, failed authorization, cancellation, and null dependencies.
- Added explicit `Unity.Services.Core` assembly reference to Player.
- No Unity compile, Package Manager resolution, EditMode execution, backend token verification, or Android runtime test has been performed.

## Authenticated token composition (Section 84)

- Added `BootstrappedPlayerAccessTokenProvider` as the composition decorator for authenticated profile and wallet transports. Its default constructor uses the shared bootstrap and Unity Authentication token reader.
- Each token request first ensures Unity Services are initialized and the player is authorized, then reads the short-lived token. A failed bootstrap prevents token retrieval and therefore prevents the downstream authenticated request.
- Composition roots should pass one `BootstrappedPlayerAccessTokenProvider` to both `AuthenticatedPlayerProfileTransport` and `AuthenticatedDiamondWalletV1Transport`, so both features use the same player identity and lifecycle.
- Added EditMode source tests for ordering, failed authentication short-circuit, empty token handling, and null dependencies.
- This does not create a backend, implement HTTP, or replace the future external identity-linking/recovery flow.
