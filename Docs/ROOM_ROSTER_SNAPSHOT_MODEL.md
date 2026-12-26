# Room Roster Snapshot Model

The source model is in Assets/Scripts/Multiplayer/NusantaraRoomRosterSnapshot.cs.

## Data represented

- Room ID and monotonically increasing roster version.
- Stable internal account ID per participant.
- Room-scoped participant ID.
- Display name for presentation only.
- Connection state: Connecting, Connected, Reconnecting, Disconnected, Removed.
- Optional team assignment using the official GameTeam.Garuda and GameTeam.Rajawali values.
- Locked/unlocked roster state and team counts.

## Validation

The snapshot factory rejects:
- blank room IDs or negative versions;
- missing roster collections or null participant entries;
- more than ten participants;
- duplicate stable account IDs;
- duplicate room participant IDs;
- a locked roster with fewer than ten participants;
- a locked roster without exactly five Garuda and five Rajawali;
- a locked roster with any unassigned team.

Unlocked snapshots may contain fewer than ten participants and may have no team assignments yet.

## Important boundary

This is an immutable client-side data model and validation helper. It does not authenticate account IDs, connect to Unity Multiplayer session events, reserve slots, assign teams authoritatively, implement reconnect grace periods, or synchronize gameplay. Only a trusted server/session authority may supply authoritative roster snapshots.

## Follow-up test coverage

Before integrating into the live room flow, add automated tests for:
- valid partial unlocked roster;
- valid locked 5/5 roster;
- null/blank room ID and negative version;
- null collection and null participant;
- duplicate account and participant IDs;
- over-capacity roster;
- locked roster with fewer than ten players;
- locked roster with 4/6, missing assignments, or invalid team values;
- defensive copy and read-only participant collection;
- all connection states represented without changing account or participant identity.

Unity EditMode tests and compilation have not been run. The current project does not yet expose a dedicated Multiplayer test assembly, so test assembly references should be set up deliberately rather than placing tests in an incompatible assembly.
