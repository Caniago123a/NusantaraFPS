# WP-B — Account identity mapping contract (2026-12-27)

## Purpose
Define a safe identity boundary between Unity Authentication, Unity Multiplayer Services sessions, and NusantaraFPS game accounts before implementing a runtime adapter.

## Verified Unity identity facts
- Unity Authentication creates a project-unique PlayerID when a player signs in. The SDK also issues session and access tokens.
- Unity Multiplayer Services session Player ID is the player's Unity Authentication Player ID.
- The session's `Players` collection is service-managed and updated as players join and leave.
- A session is a coordination/membership abstraction, not persistent storage and not a gameplay netcode connection.
Official references:
- https://docs.unity.com/en-us/authentication/how-authentication-works
- https://docs.unity.com/en-us/mps-sdk/glossary
- https://docs.unity.com/en-us/mps-sdk/session-properties
- https://docs.unity.com/en-us/mps-sdk/sessions-overview
- https://docs.unity.com/en-us/authentication/identity-management
- https://docs.unity.com/en-us/authentication/platform-signin/custom-id

## Canonical Nusantara identity decision
Use two distinct identifiers with explicit semantics:

1. **UnityPlayerId** — the Unity Authentication Player ID. This is the authenticated principal used by Unity Multiplayer Services session membership. In the existing pure room contract, `ParticipantId` represents this value for the current session.
2. **NusantaraAccountId** — a stable internal account identifier issued and owned by the Nusantara backend. In the existing pure room contract, `AccountId` represents this value.

The mapping is:
`UnityPlayerId -> NusantaraAccountId`

The mapping must be established or verified by a trusted backend using authenticated Unity credentials. Never derive it from display name, room code, device ID, PlayerPrefs, client-generated random IDs, or a client-submitted mapping.

This contract intentionally does not equate the two identifiers. If a future product decision chooses Unity Player ID itself as the permanent game Account ID, that must be a separate documented migration decision covering account linking, recovery, cross-provider identity, and existing player data.

## Required flow
1. Client initializes Unity Services and signs in through Unity Authentication.
2. Client obtains its Unity Player ID and a valid Authentication credential through the SDK; credentials are never logged or exposed in UI.
3. Backend verifies the Unity-issued credential and obtains the authenticated Unity Player ID from the verified token claims. The backend must not trust a Player ID string supplied as an independent request field.
4. Backend resolves or creates the stable Nusantara Account ID for that verified Unity Player ID under a unique database constraint.
5. When a player joins a room, the trusted membership adapter reads the SDK-managed session Players list. Each session member Player ID is mapped to Nusantara Account ID through the trusted mapping service.
6. Build the existing `NusantaraSessionMemberIdentity(AccountId, ParticipantId)` pairs with AccountId = Nusantara Account ID and ParticipantId = session Player ID / Unity Player ID.
7. Validate exact set equality among trusted session membership, locked roster, account-keyed team assignments, and spawned player Account IDs.
8. Any missing, duplicate, unmapped, revoked, or stale identity fails closed and blocks match start. Re-read the latest session membership after membership changes/reconnect rather than relying only on event arrival order.

## Account recovery and linking
- Anonymous sign-in is acceptable for an early prototype, but anonymous-only identity is not sufficient for production account recovery.
- Before real-money purchases or valuable progression are enabled, provide a supported identity-linking/sign-in path and a tested recovery flow.
- Linking conflicts must not silently overwrite or detach another player's external identity. Follow Unity Authentication's conflict handling and recovery guidance.
- Never use a client-supplied Custom ID to impersonate an account. Unity's Custom ID guidance requires a server-authoritative backend to issue the relevant tokens.

## Trust boundaries
- Unity Authentication proves the Unity Player ID to Unity services; it does not by itself prove that a client-supplied Nusantara Account ID is correct.
- A service-managed session membership list is suitable as the source for current Unity Player IDs, but client-side session state alone is not a competitive anti-cheat authority.
- The backend owns the UnityPlayerId-to-NusantaraAccountId mapping and durable account data.
- An authoritative host/server owns roster lock, team assignment, match start, combat outcomes, and rewards. Client UI can display state but cannot decide these outcomes.
- Session membership and Relay connection are not substitutes for Netcode gameplay synchronization or dedicated server authority.

## Minimum backend data constraints
A future backend mapping table should enforce:
- `unity_player_id` NOT NULL and UNIQUE within the Unity project/tenant scope.
- `nusantara_account_id` NOT NULL and stable, with a foreign key to the account record.
- No two active Nusantara accounts may claim the same Unity Player ID.
- Mapping changes/recovery are audited; account linking conflicts require an explicit recovery policy.
- Requests are authorized from verified Unity credentials, rate-limited, and protected against replay/duplicate account creation.
Do not add credentials, access tokens, session tokens, or personal sign-in secrets to source control or logs.

## Implementation blockers
- No Nusantara account backend is currently verified as deployed.
- No server-side Unity token verification or identity mapping endpoint is currently verified.
- The repository has no package lock; exact C# API compatibility for Multiplayer Services 2.6.0 still requires Unity 6.3 package resolution and compilation.
- Current `NusantaraRoomService` does not enumerate `ISession.Players`, subscribe/reconcile membership, or call an identity mapping service.
- Existing pure `NusantaraRoomIdentityBinding` is a consistency validator only; it does not authenticate or resolve identities.

## Acceptance criteria before runtime integration
1. Backend verifies Unity Authentication credentials and extracts Player ID from verified claims.
2. Stable Account ID mapping is created/resolved atomically and covered by backend tests.
3. Adapter reads service-managed session player IDs using the resolved 2.6.0 SDK API.
4. Every session Player ID resolves to exactly one active Nusantara Account ID.
5. Locked 5v5 roster, assignments, and spawned identities match exact sets; all failures block start.
6. Join/leave/reconnect and host changes reconcile current membership correctly.
7. Account linking and recovery are tested before monetization.
8. Unity EditMode/integration tests, backend tests, and two-device tests pass before marking runtime functionality complete.

## Outcome
**Identity mapping contract documented; no runtime implementation was added.** This section defines the identifier semantics and trust boundaries, not a deployed authentication backend or working online multiplayer feature.

No Unity compile, NUnit execution, backend deployment, live session test, Android build, or online 5v5 test was performed.

## Next step
Inspect the resolved Multiplayer Services 2.6.0 package in Unity 6.3 and implement a minimal read-only session membership adapter only after the exact SDK API is confirmed. In parallel, plan the smallest secure backend endpoint for resolving the verified Unity Player ID to a Nusantara Account ID.


## PostgreSQL schema draft alignment (Section 76)

The design-only additive draft at `Backend/postgres/003_account_identity_mapping_schema.sql` defines:
- `nusantara_accounts.account_id` as a stable UUID owned by the backend.
- `unity_account_identities` as a project- and environment-scoped mapping from a verified Unity Player ID to that Account ID.
- A partial unique constraint for active Unity principal ownership, plus retained revocation history.
- An audit table for identity link/revoke/recovery review.

This DDL is not deployed or executed. It does not authenticate requests or enforce API authorization by itself. Wallet draft migrations 001/002 still use legacy `player_id` names; their values are intended to be Nusantara Account IDs. A separate compatibility-reviewed additive migration is required before deployment to reconcile those fields with UUID `account_id`. Do not assume the new identity schema is already connected to wallet tables.
