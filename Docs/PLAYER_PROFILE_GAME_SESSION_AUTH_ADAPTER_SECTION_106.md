# NusantaraFPS — Player Profile Game-Session Authentication Adapter (Section 106)

**Date:** 27 December 2026  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** Typed client adapter and EditMode test source added. No backend, endpoint, credential issuer, secure-storage implementation, or live profile API is implemented.

## 1. Master-project security rule

The approved identity boundary distinguishes:
1. Unity/provider proof used only at the provider-verification and exchange boundary.
2. Internal `game_account_id`, owned and resolved by the backend.
3. Nusantara-issued game-session credential used for protected game APIs.

A Unity provider access token must not be substituted for a Nusantara game-session credential on protected Nusantara APIs.

## 2. Section 106 source changes

Added:
- `Assets/Scripts/Player/AuthenticatedPlayerGameSessionProfileTransport.cs`
- `Assets/Tests/EditMode/Player/AuthenticatedPlayerGameSessionProfileTransportTests.cs`

The adapter implements the existing `IPlayerProfileTransport` orchestration boundary, but requires both:
- `IPlayerGameSessionCredentialProvider`
- `IPlayerGameSessionProfileRequestTransport`

It obtains a typed `PlayerGameSessionCredential`, rejects a missing credential before calling the request transport, checks cancellation before and after credential acquisition, and fails closed when dependencies are absent. Its request interface accepts the typed credential rather than a raw string, reducing accidental substitution of a Unity provider token.

Four test cases were added for typed credential forwarding, missing-session rejection, cancellation before credential acquisition, and missing dependencies.

## 3. Explicit limitations and remaining mismatch

- The existing `AuthenticatedPlayerProfileTransport` and `IPlayerProfileRequestTransport` still exist and use a raw string from `IPlayerAccessTokenProvider`. They have not been deleted or silently repurposed, because the profile API draft and older tests still describe a provider access token while the later account/session security gates require a Nusantara game-session credential.
- The existing `IPlayerGameSessionProfileRequestTransport` is only an interface. No concrete HTTPS request implementation, URL, serializer, response wire DTO, secure token store, refresh lifecycle, or production provider is supplied by this section.
- The new adapter is not registered or wired into UI/composition roots. No claim is made that profile reads now work online.
- The provider choice, session issuer, token format, API host, and approved versioned profile wire schema remain prerequisites for a concrete request transport.

## 4. Required next resolution

Before wiring a concrete profile API:
1. Reconcile `Docs/PLAYER_PROFILE_API.md` with Gates 3.1/3.3 and Sections 93–96 so protected profile reads explicitly use the Nusantara game-session credential.
2. Approve exact credential format, issuer/audience, expiry/revocation and refresh behavior.
3. Approve versioned wire DTO/schema and error mapping; do not deserialize directly into domain/UI objects.
4. Implement secure platform storage and a typed credential provider only after the session lifecycle is selected.
5. Implement the HTTPS request adapter only after backend host and API contract exist.
6. Run EditMode tests in Unity 6.3 LTS, then staging and Android cross-device tests.

## 5. Verification boundary

The new source files were committed and fetched back from the target branch. The EditMode tests have **not** been executed. No Unity compilation, backend/API request, secure-storage test, staging integration, Android build, or device test was performed.
