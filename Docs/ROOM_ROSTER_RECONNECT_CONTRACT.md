# Room Roster, Admission, and Reconnect Contract

Status: implementation contract; not a claim that online roster synchronization is already working.

## Match identity

- Official teams: **Garuda** and **Rajawali**.
- Full match capacity: 10 authenticated player accounts.
- Team capacity: exactly five Garuda and five Rajawali.
- Room host is not automatically trusted to award results, wallet changes, or tournament rewards.

## Identity keys

The roster must use the stable internal account ID, never a display name, nickname, device ID, or client-generated temporary label as its permanent identity.

Each active room participant should have:
- stable internal account ID;
- room-scoped participant/session ID;
- display name and avatar snapshot for presentation only;
- authoritative team assignment (Garuda or Rajawali);
- connection state (Connecting, Connected, Reconnecting, Disconnected, Removed);
- server-issued join/last-seen metadata.

Provider subject IDs must remain mapped to the internal account ID by trusted backend logic. Clients must not be allowed to submit another player's account ID as their own.

## Admission rules

1. The room service validates the session and obtains the authenticated account identity.
2. Reject a participant if the room is full, the account is already present, identity is unresolved, or the room is no longer accepting players.
3. A room may be public or private. Private-room code/password checks are admission checks only; they do not grant team, wallet, or host privileges.
4. Before match lock, the roster may contain fewer than ten players. Do not start a full 5v5 match until there are ten eligible unique accounts.
5. At match lock, the authoritative server creates one immutable roster snapshot with five Garuda and five Rajawali.
6. A reconnecting account resumes its existing participant slot; it must not receive a second slot or be assigned to the opposite team.
7. A player who leaves intentionally is removed according to the room/match policy. Rejoining after removal is a new admission and must pass all checks again.

## Team assignment

- The server is the sole authority for final team assignment.
- The current NusantaraTeamAssignment helper is suitable for validating a complete set of ten IDs, but is not a server and must not be treated as an anti-cheat boundary.
- Never let a client choose or overwrite its own team in a competitive match.
- Preserve the official public names Garuda and Rajawali in roster, scoreboard, match result, and tournament UI.

## Disconnect and reconnect policy

Recommended initial policy:
- A transient network loss marks the participant Reconnecting; do not immediately free the slot.
- Keep the original account-to-slot and account-to-team mapping during a configurable grace period.
- On successful reauthentication, resume the same participant identity and team.
- If the grace period expires, mark the participant Disconnected and apply the configured match rule (for example, allow a replacement only before match lock; after lock, keep the slot vacant or use a clearly disclosed forfeit/bot policy).
- Never create a second active participant for the same account in one room.
- Reconnect attempts must be rate-limited and validated by the backend/session authority.

The grace-period duration and replacement/bot policy are product decisions still to be finalized; do not hardcode a duration until selected.

## Required server events

The authoritative room/match layer should publish ordered events:
- ParticipantAdmitted
- ParticipantConnectionChanged
- RosterLocked
- TeamAssigned
- ParticipantRemoved
- MatchStarted
- MatchEnded

Events need room ID, stable account ID, participant ID, monotonically ordered version/sequence, and server timestamp. Clients should ignore stale versions and request a fresh roster snapshot if a gap is detected.

## Security and privacy

- Never expose authentication tokens, provider secrets, or private account recovery data in room metadata.
- Do not trust client-reported player counts, team assignments, match results, kills, or rewards.
- Room membership must not grant wallet transfer or tournament administration permissions.
- Display names are untrusted presentation text; validate length and sanitize UI output.
- Avoid logging passwords, access tokens, or sensitive provider responses.

## Current implementation gap

The current NusantaraRoomService creates/joins/leaves Unity Multiplayer sessions with a capacity of ten and optional password. It currently exposes local status, room code, and a player-count event after create/join/leave. It does not yet maintain a stable-account roster, subscribe to live membership changes, lock a 5v5 roster, implement reconnect grace periods, or synchronize gameplay through Netcode.

The current NusantaraTeamAssignment helper creates a deterministic 5/5 mapping from exactly ten unique non-empty IDs. It is local helper logic only, not authoritative server assignment.

## Acceptance criteria before calling this feature complete

- [ ] Ten unique authenticated accounts cannot exceed room capacity.
- [ ] Duplicate account admission is rejected.
- [ ] Public and private room admission rules are enforced server-side.
- [ ] Roster updates are received by all clients and recover from missed events.
- [ ] Match lock produces exactly five Garuda and five Rajawali.
- [ ] Clients cannot modify another player's team or their own locked team.
- [ ] Reconnect resumes the same participant and team within the configured grace period.
- [ ] Expired reconnects follow the published replacement/forfeit policy.
- [ ] Leave and rejoin do not create duplicate active participants.
- [ ] Integration tests cover simultaneous joins, full-room race, duplicate identity, disconnect, reconnect, and stale roster events.
- [ ] Unity 6.3 package/API compatibility and Android device behavior are verified before release.

## Verification status

This document specifies the required behavior. It does not implement a live roster backend, reconnect system, authoritative server, Netcode gameplay synchronization, or online match. Those remain future engineering tasks.
