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
- The trusted server creates the 10-player roster and assigns exactly five players to **GARUDA (Biru)** and five to **RAJAWALI (Merah)**. These are the public competitive team identities; campaign perspectives remain separate.
- `NusantaraTeamAssignment` is currently a deterministic helper only, not an authority mechanism; clients must not choose or overwrite GARUDA/RAJAWALI assignments.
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
4. Add server-authoritative roster creation, team assignment, reconnect, and duplicate-session handling. The server must own a monotonically increasing roster version, lock transition, participant membership set, connection state, and start decision. A locked roster is immutable for that match; any leave/disconnect before start invalidates readiness and requires a new authoritative snapshot/version.
5. Integrate Netcode and authoritative gameplay; Relay/session setup alone does not synchronize FPS state.
6. Add room roster UI using only public profile fields.
7. Test two devices, reinstall/recovery, reconnect, duplicate login, full/partial rooms, private password, and account/wallet consistency.

## Host and match-start authority contract

The current `NusantaraRoomService` uses Unity Multiplayer Services 2.6.0 for session create/join/leave and exposes a **local preflight** (`TryValidateCurrentRoomStart`). The package manifest confirms the dependency version, but this is not evidence of host authorization or a server-side lock API being wired. Do not infer host status from being the room creator, knowing the join code, or possessing a client-side roster object.

Before implementing a start button, select and document the trusted authority model (for example, a dedicated trusted game server or a verified host-authority design). That authority must: (1) authenticate/map each participant to an internal account; (2) derive the actual room membership and connection state from trusted transport/session events; (3) assign exactly five GARUDA and five RAJAWALI; (4) publish a versioned roster snapshot; (5) atomically lock that exact version; (6) reject stale versions, duplicate accounts, missing participants, and any non-connected player; and (7) emit one idempotent match-start decision. A client-side `IsLocked` flag or local `TryValidateCurrentRoomStart` result is never sufficient. If a participant leaves or disconnects before start, the authority must invalidate readiness and prevent start until a new valid 10-player snapshot is locked.

No authoritative host/server adapter, roster-lock operation, membership-to-account mapping, or match-start operation is currently verified in this repository. Do not add a fake `StartMatchAsync` that only toggles local state.

## Release gates

Do not claim online 5v5 is ready until real device tests verify movement, firing, damage, health, respawn, score, timer, team assignment, disconnect/reconnect, and server-authoritative results.

Do not enable purchases, player-to-player diamond transfers, or paid tournament entry until account recovery, server-side wallet authorization, anti-abuse controls, platform policy, and applicable Indonesian legal/privacy reviews are complete.

## Current implementation truth

- Room sessions/Relay foundation exists in `NusantaraRoomService.cs`; current authentication is anonymous prototype sign-in.
- The room service does not currently attach authenticated profile identity to a roster.
- `NusantaraTeamAssignment` builds a 5v5 assignment from ten IDs but is not connected to an authoritative server.
- Quick Match, Netcode gameplay synchronization, dedicated authoritative server, and end-to-end Android tests are not implemented/verified.


## Addendum — Player session lifecycle Gate 0.7

See `Docs/PLAYER_SESSION_LIFECYCLE_SECURITY_GATE_0_7.md` for the authoritative design of session states, trusted login/renewal, expiry, logout-this-device/logout-all, revocation, safe device/session controls, reconnect, logging, and acceptance tests.

Room membership and join codes are not authentication. A reconnect must revalidate the same internal `game_account_id` and restore the existing match participant under match-authority rules. Duplicate sessions cannot create duplicate roster entries or combatants. Session revocation must not delete player data or mutate wallet/economy state.

No provider adapter, session backend, revocation API, secure Android credential storage, device UI, or reconnect authority is implemented. Existing `NusantaraRoomService` remains an anonymous Unity Multiplayer session foundation; it is not a persistent account or session-security system.


## Addendum — Match authority and result integrity Gate 0.8

The match-result and career-stat rules in this contract are extended by `Docs/MATCH_INTEGRITY_ANTI_CHEAT_SECURITY_GATE_0_8.md`. Only a trusted match authority may finalize results. Client-submitted results, career totals, kills, assists, damage, winner, or match duration are untrusted. Each finalized match contributes at most once; duplicate event delivery must be idempotent, and corrections must preserve the original record with an audited correction event.

Tournament awards require a separate trusted finalized award instruction. Ordinary matches award no diamonds. The match authority cannot mutate wallets. Both Purchased/TopUp and TournamentPrize diamond buckets remain separately auditable and transferable.
