# Player Identity Contract

## Purpose

NusantaraFPS needs one authenticated player identity across profile data, rooms, tournament records, and the diamond wallet. This document defines the boundary between Unity client code and a future identity-provider adapter.

## Client contract

```csharp
IPlayerAccessTokenProvider.GetAccessTokenAsync(CancellationToken)
```

The provider is responsible for obtaining a short-lived access token from the selected, officially supported identity SDK.

- Return a non-empty short-lived access token only when a valid signed-in session exists.
- Return null or an empty string when the player is signed out or no usable token is available.
- Propagate cancellation; do not silently convert cancellation into a successful authentication result.
- Never expose refresh tokens, passwords, API secrets, or other long-lived credentials through this interface.
- Do not invent a player ID locally and treat it as proof of identity.

## Server trust rules

1. The backend validates token signature, issuer, audience, expiry, and other provider-required claims.
2. The backend derives the stable player subject from the verified token. It must not trust a sender/player ID supplied in a request body.
3. Profile, leaderboard, wallet, tournament, and room authorization must use the same verified account mapping.
4. A guest/anonymous session is not automatically a recoverable account. Account linking and recovery must be explicit and tested before valuable balances are enabled.
5. Wallet transfers and tournament rewards remain server-authoritative; the client token is authentication evidence, not permission to set balances.

## Integration boundaries

- The existing anonymous Unity Gaming Services sign-in is a prototype session, not a complete account recovery system.
- No concrete identity SDK adapter is included by this contract.
- The identity provider and Unity 6.3 package compatibility must be verified before an adapter is implemented.
- Profile and wallet transports must attach the short-lived token using the provider's supported mechanism and must reject unauthenticated requests.
- Tokens must not be logged, stored in plaintext by game code, or included in analytics/crash reports.

## Release gates

Do not enable purchased diamonds, player-to-player transfers, paid tournament entry, or persistent competitive rewards until account linking/recovery, server-side token validation, account mapping, abuse controls, and applicable platform/legal reviews are complete.

## Status

Design contract and interface only. No login UI, provider adapter, backend validation, account linking, or production authentication has been implemented or tested in Unity.


## Gate 0.5 — UGS ID Token verifier security boundary

The future verifier must validate UGS ID token signatures against Unity's official JWKS using a maintained JWT library; decoding alone is not authentication. It must validate issuer, time claims, project/environment, subject, and audience only as required by the current official Unity token profile. Unknown key refresh is bounded; if no trusted key is available, verification fails closed. Provider subject is derived only from verified claims and mapped transactionally to a server-generated internal game account. Tokens and Authorization headers must be redacted from all logs. The identity service has no wallet/economy mutation authority.

This is a design contract only. No verifier, endpoint, backend, sandbox, or tests have been implemented or run. Recheck Unity's current token profile and Unity 6.3 resolved packages before implementation.
