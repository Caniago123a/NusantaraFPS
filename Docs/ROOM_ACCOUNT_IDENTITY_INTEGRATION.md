# Room and Account Identity Integration

**Status:** integration contract only. This document does not add a live identity provider, room metadata, matchmaking, or gameplay networking.

## Product requirement

A player should have one stable game-account mapping across My Account/profile, public/private rooms and the 5v5 roster, tournament registration/results, and the diamond wallet/transfer ledger.

The current room service signs in anonymously through Unity Authentication for prototype session access. That Unity player ID must not silently become the permanent game-account ID, and it must not be assumed recoverable after reinstall.

## Identity layers

Keep these identifiers distinct:
1. **Provider subject:** subject from a provider token after trusted backend verification.
2. **Internal account ID:** stable identifier assigned by the game backend.
3. **Public player ID/tag:** safe identifier shown to other players.
4. **Display name/avatar:** presentation data; neither proves ownership.
5. **Room/session participant ID:** transport identity, mapped server-side to the internal account.

Do not expose access tokens, provider credentials, email addresses, or internal wallet identifiers in room metadata.

## Room admission and roster

- Authenticate players before protected competitive actions.
- Resolve the internal account from a verified token on trusted infrastructure.
- Enforce one active participant mapping per account per match, subject to reviewed reconnect/spectator rules.
- The server creates the 10-player roster and assigns exactly five players to Aparat and five to Kelompok Lawan.
- `NusantaraTeamAssignment` is currently a deterministic helper only, not an authority mechanism; clients must not choose or overwrite teams.
- If fewer than ten eligible players are present, do not start a full 5v5 match.
- On reconnect, verify the same authenticated account and restore the existing participant; never create a second wallet or duplicate tournament entry.

## Room behavior to preserve

- Capacity: 10 total participants.
- Public or private visibility.
- Unity-generated join code.
- Optional password, 8–64 characters.
- Players can leave a room.
- Room code is not a substitute for authentication or password.

Never put room passwords or bearer tokens in logs, analytics, player-visible metadata, or crash reports.

## Profile display in a room

The future room roster may display a server-approved public player tag, display name, and selected avatar. Treat these as presentation strings validated by the backend. Apply length limits, moderation, and safe rendering. Do not display private account or payment information.

## Wallet and tournament boundary

- Joining a room does not grant wallet permissions.
- Match results and tournament awards must be accepted only from trusted authoritative match/tournament services.
- Wallet ownership is resolved from the authenticated internal account, not a room code, display name, or client-supplied player ID.
- Keep TopUp and TournamentReward diamond provenance separate through transfers and ledger entries.
- Ordinary matches do not award diamonds.
- Complete account recovery and server-side ownership checks before enabling paid balances, transfers, or valuable tournament rewards.

## Implementation sequence

1. Select and verify the identity provider and Unity 6.3-compatible SDK versions.
2. Implement account linking/recovery and trusted token verification.
3. Add server-side mapping from verified account to room participant.
4. Add server-authoritative roster creation, team assignment, reconnect, and duplicate-session handling.
5. Integrate Netcode and authoritative gameplay; Relay/session setup alone does not synchronize FPS state.
6. Add room roster UI using only public profile fields.
7. Test two devices, reinstall/recovery, reconnect, duplicate login, full/partial rooms, private password, and account/wallet consistency.

## Release gates

Do not claim online 5v5 is ready until real device tests verify movement, firing, damage, health, respawn, score, timer, team assignment, disconnect/reconnect, and server-authoritative results.

Do not enable purchases, player-to-player diamond transfers, or paid tournament entry until account recovery, server-side wallet authorization, anti-abuse controls, platform policy, and applicable Indonesian legal/privacy reviews are complete.

## Current implementation truth

- Room sessions/Relay foundation exists in `NusantaraRoomService.cs`; current authentication is anonymous prototype sign-in.
- The room service does not currently attach authenticated profile identity to a roster.
- `NusantaraTeamAssignment` builds a 5v5 assignment from ten IDs but is not connected to an authoritative server.
- Quick Match, Netcode gameplay synchronization, dedicated authoritative server, and end-to-end Android tests are not implemented/verified.
