# Multiplayer Room & 5v5 Source Audit — WP-B Follow-up / 2026-12-27

## Scope
Read-only source inspection at branch `feature/faksi-skenario-nusantara`, based on the current files:
- `NusantaraRoomService.cs`
- `NusantaraRoomRosterSnapshot.cs`
- `NusantaraRoomStartReadiness.cs`
- `NusantaraTeamAssignment.cs`
- `NusantaraTeamRosterApplier.cs`
- `NusantaraRoomUIController.cs`
- `Packages/manifest.json`
- matchmaking/private-room and authoritative roster design documents.

This is a source audit only. No Unity import, compilation, test execution, service connection, two-device test, dedicated server, or online match was run.

## What is present in source

### Room session starter
- Unity Multiplayer Services session wrapper uses session type `nusantarafps-room`, capacity 10 and Relay network configuration.
- Create/join uses Unity anonymous Authentication when not already signed in.
- Room privacy is passed to `SessionOptions.IsPrivate`; optional password is accepted only when empty or 8–64 characters.
- Join codes are normalized by trimming spaces and converting to uppercase.
- Leave calls `ISession.LeaveAsync()`.
- This is session/Relay setup. The class documentation explicitly says it does not synchronize FPS gameplay.

### Roster and start-readiness contracts
- Immutable roster snapshot rejects null participants, duplicate account IDs, duplicate participant IDs, and more than 10 participants.
- A locked roster requires exactly 10 participants, each assigned, with a 5 GARUDA / 5 RAJAWALI split.
- Start readiness additionally requires the roster to be locked and every participant reported Connected.
- Local room pre-start validation checks active session, capacity 10, current session count 10, roster count matching session count, and readiness.
- The source comments correctly state that local validation does not prove host authority, lock the live roster, or start/synchronize gameplay.

### Team assignment and application
- Team builder accepts exactly 10 unique non-empty IDs, sorts them ordinally, then assigns the first five GARUDA and next five RAJAWALI.
- Roster applier validates ten assignments, ten player identity entries, recognized team values, unique player objects and a 5/5 split before applying.
- These are deterministic local helpers. They do not authenticate identity, verify source authority, publish network state or prevent a modified client from changing local objects.

### Mobile room UI
- Inspector-wired UI exposes create room, join by code, optional private toggle/password, status, room code, player count and leave.
- Busy guard prevents overlapping button operations in this controller.
- It does not show a live participant roster, faction assignments, ready state, owner permissions, Quick Match queue state, or server-confirmed start state.
- UI listeners subscribe to service events, but the inspected service only emits player count after create/join/leave; no participant-change event subscription/update loop is present in the inspected source. Treat the displayed count as a snapshot, not a proven live roster feed.

## Findings / gaps before multiplayer can be called functional

1. **Session != FPS multiplayer.** Relay session creation/join does not establish replicated player movement, aim, fire, damage, hit validation, score, respawn or match state.
2. **No authoritative room API implementation.** The API/DB documents are design contracts. No trusted backend roster lock/start endpoint or database transaction was found in the inspected implementation.
3. **No Quick Match runtime.** Queue ticket, durable queue, allocation worker, cancellation/reconnect lifecycle and matchmaking authority remain documentation-only.
4. **No live roster/ready UI.** The current room UI cannot present a server-authoritative 10-player list or readiness state.
5. **Local start check is not authorization.** It does not verify caller host status, bind the snapshot RoomId to the actual session identity, or independently fetch a fresh trusted roster. It must never be treated as permission to start a competitive match.
6. **Team split is deterministic, not skill-balanced.** Ordinal account-ID sorting gives reproducible 5/5 membership but does not balance rank/skill, latency, party constraints or fairness. No MMR formula or balancing policy should be invented; retain this helper as a deterministic fallback/contract utility until the approved Match Authority policy is implemented.
7. **Network gameplay package/integration remains unproven.** The manifest explicitly lists Multiplayer Services 2.6.0 but does not directly declare Netcode for GameObjects. No NGO network behaviours, NetworkVariables, server RPC validation, or network player-spawn integration were found in the inspected multiplayer files. Do not assume a transitive package provides a supported production gameplay stack; resolve and verify dependencies in Unity.
8. **Anonymous identity is a starter identity only.** Anonymous sign-in is not durable cross-device account recovery and does not itself prove a backend has mapped a verified player account to room membership.
9. **No multiplayer automated tests located in the inspected tree.** Existing EditMode suites cover Economy and Player; no multiplayer-specific test assembly/source was present in the audited tree.

## Required safe implementation order
1. Keep session/Relay room creation explicitly labelled as a prototype session layer.
2. Add pure EditMode tests for password validation, roster uniqueness/capacity, locked 5/5 rules, all-connected readiness, deterministic assignment, and roster applier all-or-nothing validation.
3. Define a trusted identity/session membership adapter and authoritative room roster API implementation before exposing a competitive Start button.
4. Implement participant-change subscription/state refresh and a real roster/team/ready UI driven only by trusted snapshots.
5. Select and verify a supported network gameplay stack; add server-authoritative player spawn, movement, combat, damage, score, respawn and match state.
6. Implement Quick Match queue/allocator only after room/identity/Match Authority contracts and operational cost limits are agreed.
7. Run Unity compile, EditMode tests, two-device session checks, then 10-player dedicated-server tests before claiming online 5v5.

## Status
- [x] Static room/session source review.
- [x] Static roster/readiness/team assignment review.
- [x] Static mobile room UI review.
- [ ] Unity package resolution and compilation — NOT RUN.
- [ ] Multiplayer EditMode tests — NOT PRESENT / NOT RUN.
- [ ] Unity Services account/project configuration and live room tests — NOT RUN.
- [ ] Two-device connection and live roster tests — NOT RUN.
- [ ] Authoritative backend, dedicated server and online 5v5 — NOT IMPLEMENTED / NOT VERIFIED.
- [ ] Quick Match queue runtime — NOT IMPLEMENTED / NOT VERIFIED.

**Conclusion: room-session starter and local 5v5 roster contracts exist; production multiplayer, authoritative start, live roster, Quick Match and synchronized FPS combat are not yet operational.**
