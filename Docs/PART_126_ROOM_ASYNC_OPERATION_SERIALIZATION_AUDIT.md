# Part 126 — Room Async Operation Serialization Audit

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Scope

Part 126 follows the existing Multiplayer Room & 5v5 source audit and Gate 2.5 contracts. It addresses one narrow client-service lifecycle risk in `NusantaraRoomService`: overlapping asynchronous create, join, and leave requests.

This is not a new matchmaking implementation and does not claim live multiplayer functionality.

## Finding

Before this change, `CreateRoomAsync` and `JoinRoomAsync` checked `activeSession` before their first asynchronous wait. The mobile UI controller has its own busy guard, but the service methods are public and may be called by other UI paths or future callers. Two callers could therefore both pass the initial no-active-room check before either request assigned `activeSession`.

That creates a client-side race in which more than one Unity Multiplayer Services operation may be in flight for the same service instance. The UI guard alone is not a service invariant.

## Source change

Updated `Assets/Scripts/Multiplayer/NusantaraRoomService.cs`:
- Added private `isRoomOperationInProgress` state owned by the service instance.
- Added `BeginRoomOperation` to reject overlapping room operations and, for create/join, check that no active room exists before setting the guard.
- Added `EndRoomOperation` and `finally` cleanup to create, join, and leave so the guard is released on both success and exceptions.
- Leave rejects while another room operation is active and still returns immediately when no session exists.
- Existing password validation, room capacity 10, join-code normalization, Unity Authentication bootstrap, Relay/session setup, and leave-state reconciliation remain unchanged.
- This is a local in-process serialization guard. It is not a distributed lock, backend room authority, host authorization, roster lock, or match-start permission.

## Acceptance checks still required

- [ ] Start Create and Join from separate callers in the same frame; exactly one may enter the service operation and the other must fail deterministically as busy.
- [ ] Start Create twice before the first SDK task resolves; second request must not call the SDK.
- [ ] Start Join twice before the first SDK task resolves; second request must not call the SDK.
- [ ] Attempt Leave while Create/Join is pending; Leave must reject without mutating session state.
- [ ] Force Create/Join/Leave failures; the operation guard must be released in every exception path.
- [ ] After a failed operation, a fresh valid request must be allowed.
- [ ] After successful Create/Join, another Create/Join must be rejected because an active room exists.
- [ ] Confirm event subscriptions are detached and active-session state is cleared on leave/removal/deletion as before.
- [ ] Unity 6.3 LTS import/compile and Multiplayer Services SDK 2.6.0 API compatibility check.
- [ ] Two-device create/join/leave test on Android.

These checks require Unity/SDK execution and, for live session behavior, configured Unity Services and two devices. They have not been run in this work.

## Boundaries and unchanged product rules

- Standard online 5v5 remains exactly 10 unique human participants, five GARUDA and five RAJAWALI; no silent bot substitution.
- Local practice bots remain outside competitive matchmaking and rewards.
- Quick Match queue runtime, authoritative Room/Match backend, server roster lock, dedicated simulation, replication and combat authority remain unimplemented/unverified.
- Diamond rules remain unchanged: TopUp and TournamentReward diamonds are both transferable with provenance retained; ordinary matches grant no diamonds.
- No new endpoint, backend provider, room timeout, retry interval, queue/MMR formula, server capacity, or pricing rule was invented.

## Status

**PART 126 SOURCE CHANGE COMPLETE; UNITY/SDK AND TWO-DEVICE VALIDATION PENDING.**

The source file was committed and re-fetched from the working branch. No Unity compilation, automated test execution, live Unity Services operation, Android build, device test, backend deployment, or online 5v5 test was performed or verified.
