# NusantaraFPS 5v5 Team Assignment

## Rules
- A match requires exactly 10 unique player IDs.
- The authoritative host/server builds one roster.
- IDs are sorted using ordinal comparison to produce a stable 5/5 split.
- Slots 1–5 are assigned to Aparat; slots 6–10 to KelompokLawan.
- `NusantaraTeamAssignment.TryCreateBalancedTeams` rejects incomplete, duplicate, or empty player IDs.

## Important networking boundary
This is a deterministic roster-building utility only. It does not read Unity Lobby players, start a Netcode session, spawn player objects, or synchronize team state. The authoritative server/host must call it once the match roster is locked, then publish the resulting assignments through server-authoritative network state. Clients must treat the published roster as read-only.

For a competitive FPS, do not trust a client-provided team choice or let clients award score. Unity Netcode supports server-authoritative object/state control and persistent synchronization through NetworkVariables; see the official documentation:
- https://docs.unity.cn/Packages/com.unity.netcode.gameobjects/2.6/manual/terms-concepts/ownership.html
- https://docs.unity.cn/Packages/com.unity.netcode.gameobjects/2.6/manual/basics/networkvariable.html

## Current status
- The 5v5 split algorithm is implemented.
- It has not been compiled or tested in Unity Editor.
- Netcode transport, server-authoritative roster publication, player spawning, reconnect handling, and match synchronization are not implemented yet.
