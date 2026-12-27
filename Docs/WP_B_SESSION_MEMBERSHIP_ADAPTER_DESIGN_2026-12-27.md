# WP-B — Session membership adapter design (2026-12-27)

## Scope
Design the read-only boundary that converts Unity Multiplayer Services session membership into the existing Nusantara identity-binding contract. This is a design/audit deliverable; no guessed runtime SDK code is introduced.

## Repository baseline inspected
- Assets/Scripts/Multiplayer/NusantaraRoomService.cs
- Assets/Scripts/Multiplayer/Contracts/NusantaraRoomIdentityBinding.cs
- Assets/Scripts/Multiplayer/Contracts/NusantaraRoomRosterSnapshot.cs
- Assets/Scripts/Multiplayer/Contracts/NusantaraRoomStartReadiness.cs
- Packages/manifest.json
- Current Multiplayer Services package declaration: com.unity.services.multiplayer 2.6.0.
- Existing service stores an ISession after create/join and exposes player count, but does not enumerate Players, subscribe to player events, or resolve Unity Player IDs to Nusantara Account IDs.
- The pure identity binding contract expects AccountId + ParticipantId pairs and validates exact identity/team/spawned-player sets, but it does not authenticate their source.

## Confirmed SDK behavior from Unity documentation
1. The SDK-managed session Players collection represents the current session members and is updated as players join/leave.
2. Player lifecycle events include joined, leaving, left, properties changed, and removed-from-session.
3. SDK applies incoming lobby/session changes to its local ISession state before raising session/player events.
4. Event delivery is not guaranteed to be reliable or ordered. Event callbacks must be treated as invalidation/notification signals, followed by reconciliation from the current session snapshot.
5. Session PlayerCount is derived from the current member list. It is a useful quick guard, not a substitute for exact member identity matching.
6. Multiplayer Services 2.6.0 WithPlayerMapping, ISession.TryGetPlayerId, and IReadOnlyPlayer.TryGetClientId map Netcode for GameObjects client IDs to session player IDs. This does not map to Nusantara Account IDs and must not be confused with the account mapping service.

Official references:
- https://docs.unity.com/en-us/mps-sdk/session-properties
- https://docs.unity.com/en-us/mps-sdk/session-player-events
- https://docs.unity.com/en-us/mps-sdk/session-event-delivery
- https://docs.unity.com/en-us/mps-sdk/session-states
- https://docs.unity.com/en-us/mps-sdk/hosts-clients-servers
- https://discussions.unity.com/t/multiplayer-services-package-2-6-0-is-now-available/1744710

## Adapter boundary
Proposed future runtime component: NusantaraSessionMembershipAdapter.

Responsibilities:
- Receive the current valid ISession from NusantaraRoomService; it does not create or join sessions.
- Read the SDK-managed current session player list from the resolved package API.
- Extract each authenticated Unity Player ID from the SDK-owned player entry.
- Resolve each Unity Player ID to exactly one active Nusantara Account ID through a trusted backend endpoint that verifies Unity credentials.
- Produce immutable membership records where ParticipantId = Unity Authentication Player ID and AccountId = backend-issued Nusantara Account ID.
- Reject blank, duplicate, unmapped, revoked, or ambiguous identities.
- Expose a snapshot/result to the room orchestration layer; never write team assignments or mutate the SDK's member list.

Non-responsibilities:
- It does not authenticate arbitrary client-provided IDs.
- It does not own roster lock, team assignment, match start, combat, rewards, or punishment.
- It does not treat display names, player properties, join codes, NGO client IDs, or local device IDs as Account IDs.
- It does not convert an ISession client handle into host/server authority.

## Reconciliation lifecycle
1. After create/join/reconnect completes, subscribe to the SDK's player and session lifecycle events using the exact API names confirmed by package compilation.
2. Immediately take a fresh current-membership snapshot and resolve all member IDs with the backend.
3. On PlayerJoined, PlayerLeaving, PlayerHasLeft, PlayerPropertiesChanged, RemovedFromSession, session state change, or session removal: mark the previous snapshot stale and schedule a serialized reconciliation.
4. Re-read the latest SDK-managed Players collection; do not apply event payloads as a complete authoritative list.
5. Resolve the full current ID set (or use a backend batch endpoint); build a new immutable snapshot only if every member resolves uniquely.
6. Compare exact sets against the locked 10-player roster, account-keyed assignments, and spawned player Account IDs through NusantaraRoomIdentityBinding.TryValidate.
7. If any step fails, mark room readiness false and block match start. Do not retain an old ready result after a membership change.
8. Unsubscribe handlers and invalidate pending work when leaving, replacing, or disposing the session adapter.

## Concurrency and failure rules
- Serialize reconciliation requests; coalesce multiple rapid events into one latest-state read.
- Ignore results from an obsolete session instance/generation after leaving or joining another room.
- A failed backend lookup, SDK refresh, disconnected/deleted session, cancellation, timeout, or incomplete result fails closed.
- Do not mark a player Removed merely because an event arrived; confirm absence in the latest membership snapshot.
- Reconnect must re-read current membership and re-resolve all mappings before restoring ready state.
- Avoid tight polling. Prefer SDK events and an explicit refresh at lifecycle boundaries.
- Never log Unity access/session tokens or backend credentials.

## Authority boundary
A client adapter is a local consistency/preflight component only. Even when a client sees ten matching members, the backend/dedicated server must independently verify identity mapping, locked roster, team assignment, and match state before accepting the match start. Host-only APIs must be called only after checking the current host role; competitive match authority should ultimately be server-owned.

## 2.6.0 player mapping note
The 2.6.0 WithPlayerMapping feature maps Netcode for GameObjects client IDs to session player IDs and reserves a player property slot. It is not required for reading the session player list and does not establish the Nusantara AccountId mapping. The current repository manifest does not directly declare Netcode for GameObjects, so do not enable this option or write code that assumes NGO client IDs exist until the networking stack is selected and package dependencies are resolved in Unity.

## API verification gate
The public documentation confirms the conceptual Players collection and event model, but this repository does not include the resolved package source or package lock. Before implementing concrete C#:
- Resolve package 2.6.0 in Unity 6.3.
- Inspect the actual compile-time types for the session player collection and player ID property.
- Confirm event signatures and unsubscribe behavior against the installed package XML/API.
- Compile a minimal read-only adapter in Unity.
- Add EditMode tests for the pure conversion/reconciliation layer and integration tests for actual SDK events.

Do not guess member property names or callback signatures based solely on conceptual docs.

## Acceptance tests required
- Ten unique SDK session player IDs map to ten unique active Nusantara Account IDs.
- Missing, duplicate, unmapped, revoked, or ambiguous mapping blocks readiness.
- Exact account set mismatch with roster blocks readiness.
- Delayed/out-of-order join/leave events cannot restore a stale ready snapshot.
- Rapid event bursts coalesce and only latest session snapshot is published.
- A result from a previous session generation is ignored after room replacement.
- Reconnect requires fresh member and mapping reconciliation.
- Leave/session deletion unsubscribes handlers and invalidates readiness.
- Host migration changes authority state but does not silently alter account mapping.
- Backend/server independently revalidates before match start.

## Outcome
**Adapter design complete; implementation intentionally deferred.** No runtime source changed, no backend endpoint deployed, and no SDK API names guessed. No Unity compile, NUnit execution, live session test, backend deployment, Android build, or online 5v5 test was performed.

## Next step
Resolve Multiplayer Services 2.6.0 in Unity 6.3 and verify the exact session player/event API. Then implement the smallest read-only adapter and its pure tests, followed by a backend batch identity-resolution endpoint.
