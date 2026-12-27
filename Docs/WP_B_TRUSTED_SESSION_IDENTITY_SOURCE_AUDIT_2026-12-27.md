# WP-B — Trusted session identity source audit (2026-12-27)

## Scope
Static source and official Unity Multiplayer Services documentation audit for the boundary between `NusantaraRoomService`, `NusantaraRoomRosterSnapshot`, and `NusantaraRoomIdentityBinding`. No Unity package source was available in this repository snapshot and no Unity Editor was run.

## Files inspected
- `Assets/Scripts/Multiplayer/NusantaraRoomService.cs`
- `Assets/Scripts/Multiplayer/Contracts/NusantaraRoomIdentityBinding.cs`
- `Assets/Scripts/Multiplayer/Contracts/NusantaraRoomRosterSnapshot.cs`
- `Assets/Scripts/Multiplayer/Contracts/NusantaraRoomStartReadiness.cs`
- `Assets/Scripts/Multiplayer/NusantaraTeamRosterApplier.cs`
- `Assets/Scripts/UI/NusantaraRoomUIController.cs`
- `Packages/manifest.json`

## Confirmed source facts
1. The service signs in anonymously and stores the returned `ISession` handle, but does not enumerate active session members or build a trusted identity map.
2. `TryValidateCurrentRoomStart` checks the active session capacity, player count, roster count, and local readiness. It does not compare actual session member IDs to roster identities.
3. The roster model deliberately separates stable application `AccountId` from `ParticipantId`; display name is presentation data only.
4. The pure identity-binding contract requires exact `AccountId` ↔ `ParticipantId` pairs supplied by a trusted source. It validates consistency only and cannot authenticate the source.
5. The team roster applier is not wired to the identity-binding contract and remains a local helper.
6. The UI has no live member roster or authoritative ready/lock/start flow.

## Official Unity documentation findings
- Unity's Multiplayer Services glossary defines a session Player ID as the player's Unity Authentication Player ID, which is unique across the Unity project. This is not evidence of a separate SDK-generated, session-scoped participant ID. See https://docs.unity.com/en-us/mps-sdk/glossary and https://docs.unity.com/en-us/services-web-apis/client-auth.
- Session properties documentation lists `Players` as a service-managed list of current session players. See https://docs.unity.com/en-us/mps-sdk/session-properties.
- Session event delivery documentation says the SDK updates its local `ISession` state before firing session/player events, but events may be unreliable or arrive out of order. A production adapter must reconcile snapshots and not treat event delivery alone as a durable authority. See https://docs.unity.com/en-us/mps-sdk/session-event-delivery.
- Unity distinguishes `ISession` (available to every member), `IHostSession` (host-only operations), and `IServerSession` (server-level authority). Calling `AsHost()` checks the caller's role; it does not transform a client into a host. See https://docs.unity.com/en-us/mps-sdk/hosts-clients-servers.
- A session is not itself a netcode gameplay connection and does not replicate FPS movement/combat. See https://docs.unity.com/en-us/mps-sdk/sessions-overview.

## Identity model decision and unresolved mapping
- Treat the Unity session player's ID as the authenticated Unity Authentication Player ID.
- Keep Nusantara's internal `AccountId` as the canonical game-account key if/when a trusted account service exists.
- Do not invent a second session-scoped `ParticipantId` from a display name, join code, local random value, or client-submitted field.
- Before integrating the pure binding contract, define and verify how a trusted service maps Unity Authentication Player ID to Nusantara `AccountId`. If the product intentionally chooses Unity Authentication Player ID as its canonical `AccountId`, document that explicit decision and migration impact first; do not silently conflate the two.
- A future adapter may read the service-managed session player list, but its exact C# member API and package-version compatibility must be confirmed against the resolved Multiplayer Services 2.6.0 package in Unity. The repository has no `packages-lock.json`, and no Unity package source/API compilation was available during this audit.
- The adapter must reject missing, duplicate, unexpected, or stale members and require exact set equality with the authoritative locked roster, assignments, and spawned player account IDs.
- Client-side membership data is useful for display/preflight but must not be treated as an authoritative anti-cheat boundary. Host-only operations and dedicated server authority must be selected and enforced separately.

## Security and integration acceptance criteria
1. Resolve Multiplayer Services 2.6.0 in Unity 6.3 and inspect the actual session player collection/member fields.
2. Decide the canonical mapping from authenticated Unity Player ID to Nusantara AccountId, backed by a trusted account service or an explicit single-ID policy.
3. Obtain session membership from the SDK-managed session state; never accept a client-supplied list as trusted membership.
4. Verify host/server role before any host-only room lock/start operation; for competitive integrity, prefer server-owned authoritative match state and combat.
5. Reconcile membership after join/leave/reconnect and tolerate delayed/out-of-order events by re-reading authoritative current state.
6. Bind exact member identities, locked 5v5 roster, team assignments, and spawned player identities before match start.
7. Add adapter tests plus Unity EditMode/integration tests and multi-device tests before marking the flow complete.

## Outcome
**Audit complete; integration intentionally blocked pending identity mapping and package API verification.** No runtime code was changed in this section. No Unity compilation, NUnit execution, live session test, backend deployment, Android build, or online 5v5 test was performed.

## Next step
Inspect the resolved Multiplayer Services 2.6.0 package in Unity 6.3, confirm the concrete session player API, then design the trusted AccountId mapping adapter. Do not wire guessed fields or client-originated identity data into the contract.
