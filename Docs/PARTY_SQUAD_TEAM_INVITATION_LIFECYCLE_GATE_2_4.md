# NusantaraFPS — Party, Squad & Team Invitation Lifecycle Gate 2.4

**Status: design/security contract only.** This gate defines party ownership, membership, invitations, lifecycle and matchmaking handoff. It does not claim a live party service, online matchmaking integration, UI, backend deployment or tested 5v5 party flow.

## 1. Purpose and domain boundaries

A Party is a pre-match social grouping of players who want to queue together or enter an eligible private room. A Party is not a Match Team, not a locked GARUDA/RAJAWALI roster, and not a guarantee that every member will enter the same match.

- Party service owns party membership, leader role, invitations and party lifecycle.
- Matchmaking owns queue tickets, eligibility, placement and match allocation.
- Match Authority owns final match roster, faction assignment, roster lock and match lifecycle.
- Room service owns private-room membership and room capacity.
- Gate 2.1 owns friendship, block, privacy and social invitation state.
- Gate 2.2/2.3 own text/voice channel access; they must consume current party/room/match membership, never define it.
- Notification service (Gate 2.0) delivers minimal invitation/status metadata only; it never accepts invitations or grants membership.

## 2. Party model and membership invariants

A canonical Party record should include opaque party ID, owner/leader account ID, lifecycle state, membership revision, members with roles and join timestamps, creation/update server timestamps, privacy/discoverability policy version and idempotency/audit metadata.

- Every account may belong to at most one active matchmaking party unless a future product decision explicitly changes this rule.
- A party has one canonical leader at a time. Leader role cannot be assigned by client payload.
- Membership changes are transactional and revision-checked. Concurrent joins, leaves, kicks, invites and leader transfers must resolve to one valid state.
- Member list and roles are server-resolved. Client-supplied member IDs, capacity, leader, ready state or team faction are never trusted.
- Party capacity is a product decision and must be configurable by playlist/mode. Do not assume a numeric capacity here or conflate party size with 5 players per faction.
- Party state is separate from friends, guilds, clans, private-room roster and match roster.
- An empty party is closed or transferred only under a defined server lifecycle; do not leave a leaderless active party.

## 3. Party lifecycle and transitions

Proposed states:
- OPEN: accepts eligible invitations/joins under privacy policy.
- QUEUE_PENDING: matchmaking request is being validated/created.
- QUEUED: accepted queue ticket exists.
- MATCH_ALLOCATING: matchmaking has selected an allocation; membership is frozen for handoff.
- IN_MATCH: party members have been assigned to an authoritative match roster, possibly subject to explicit split policy.
- CLOSED: no active membership or queue authority remains.

Transitions are server-owned, atomic and revisioned. Invalid, stale, duplicated or replayed transitions are rejected. A failed queue/allocation returns the party to a safe recoverable state without duplicating tickets or creating a phantom match.

Whether members can change party, invite, leave or be kicked while queued/in allocation/in match is a product decision. Safe default for the design: freeze membership after queue acceptance; explicit cancel returns to OPEN only after queue cancellation is confirmed by matchmaking. Do not silently alter a party while a queue ticket is live.

## 4. Leader authority and succession

- Leader can invite, approve/decline join requests if enabled, kick members, change party privacy and initiate/cancel queue subject to policy.
- Members may leave at any time when lifecycle allows; no leader action is required for self-leave.
- Leader transfer requires an eligible current member, an atomic compare-and-swap/revision check and server acknowledgement.
- If leader disconnects, use a deterministic grace/recovery policy: retain canonical leader during a bounded reconnect window or elect a deterministic eligible successor. Exact duration and successor rule remain open.
- If leader account is deleted, suspended or permanently unavailable, server resolves succession/closure; clients cannot self-promote.
- A leader cannot override block, privacy, suspension, playlist eligibility, party capacity or Match Authority decisions.
- Kick/transfer actions are audited and protected against repeated abuse.

## 5. Invitations and join requests

Invitation record should include opaque invitation ID, party ID, inviter and intended recipient resolved by server, creation/expiry server timestamps, status, party revision and idempotency key.

- Only authorized leader (or explicitly approved role) may invite.
- Recipient must be eligible under Gate 2.1 friendship/discoverability/privacy/block policy and account restrictions.
- Invitation is recipient-scoped, single-use, expiring, replay-safe and cannot be forwarded as a membership credential.
- Accept revalidates inviter authority, recipient session, current block/privacy state, party existence/state, capacity, queue/match lifecycle, bans/suspensions and existing party membership.
- Decline, revoke, expiry, inviter removal, party closure, block or policy change invalidates pending invitation as required.
- Accepting a stale invite must not create a party, duplicate membership or displace an existing party.
- If a player is already in another active party, the service must reject or require an explicit leave/switch flow; never silently move the player.
- Join-by-code/discoverable parties are optional future product features and require entropy, rate limiting, privacy and enumeration protection. No public room code is an authorization token by itself.

## 6. Block, privacy and moderation integration

- Gate 2.1 canonical block state has precedence over party invitations and joins. A block invalidates applicable pending invitations; unblock does not revive them.
- Whether an existing party may continue when two members block one another, and whether one must leave, requires a product decision. Do not silently disclose block status to other members.
- Reports and moderation sanctions may restrict inviting, joining, queueing or party leadership according to approved policy. Report volume alone is not proof.
- Party chat (Gate 2.2) and party voice (Gate 2.3) membership must be revalidated after every party transition. A departed/kicked member loses party channel access; match team channel access is separately controlled by Match Authority.
- Do not expose reporter identity, moderation evidence, private presence or block reason in party roster/invitation notifications.

## 7. Matchmaking handoff and 5v5 integrity

- Party queue request references a server-resolved party ID and expected membership revision; client cannot submit arbitrary roster as authoritative.
- At queue time validate session, member eligibility, party state/capacity, playlist, region/ping policy (if approved), sanctions, account restrictions, party membership and current invitation/block state.
- Create one idempotent queue ticket for one party revision. Retries must return the same result or a deterministic conflict.
- Matchmaking decides whether party members are kept together or split; this is a product policy, not assumed. If kept together, it must still respect team balance and playlist constraints.
- Match Authority creates the final 10-player 5v5 roster with exactly 5 unique players per faction according to the existing authoritative roster contract. Party membership never sets faction.
- If party size, availability or balancing prevents allocation, return an explicit recoverable status; do not create partial/fabricated matches.
- Once match roster locks, party service cannot rewrite team, roster, result, kills, XP, leaderboard or tournament settlement.
- Private-room handoff uses Room Authority and its own roster/capacity policy; it must not reuse matchmaking queue ticket as room credential.
- Party cancellation/timeout must reconcile with matchmaking to prevent ghost tickets, duplicate allocations or double joins.

## 8. Ready state and client UX

Ready state, if enabled, is a server-tracked ephemeral party attribute scoped to current membership revision and playlist. A client ready button is not proof of eligibility and must reset when relevant membership/playlist changes.

Candidate mobile UI:
- Party roster with leader indicator and connection/eligibility hints that do not expose sensitive session data.
- Invite/accept/decline and leave/kick/transfer controls shown only when authorized.
- Clear party state: open, queue pending, queued, allocating, in match or closed.
- Clear error and recovery messages for expired invite, full party, blocked/privacy restriction, already-in-party, queue cancellation and stale revision.
- Avoid placing controls over movement/aim/fire/jump HUD during gameplay. Party UI is lobby/pre-match scope unless a later product decision says otherwise.
- Accessibility, localization and small-screen layout must be validated on Android devices.

## 9. Proposed API/event boundaries — not deployed

Illustrative routes only:
- POST /v1/parties — create party using authenticated actor.
- GET /v1/me/party — read canonical party for current account.
- POST /v1/parties/{partyId}/invites — create recipient-scoped invitation.
- POST /v1/party-invites/{inviteId}/accept and /decline — recipient-only state transitions.
- POST /v1/parties/{partyId}/leave — self-leave.
- POST /v1/parties/{partyId}/kick — leader-authorized removal.
- POST /v1/parties/{partyId}/leader-transfer — atomic succession.
- POST /v1/parties/{partyId}/queue — matchmaking handoff with expected membership revision.
- POST /v1/parties/{partyId}/queue-cancel — cancel and reconcile queue ticket.

Every mutation requires verified session, server-side authorization, idempotency and revision/state validation. Endpoints are design proposals, not active APIs.

## 10. Reliability, abuse and observability

- Rate-limit create/invite/accept/decline/kick/transfer/queue actions; exact thresholds remain open.
- Prevent invite spam, party enumeration, join-code brute force, leader-transfer abuse and queue ticket duplication.
- Use transactional membership transitions, idempotency keys, outbox events and reconciliation for matchmaking handoff.
- Audit membership/leader/queue transitions with actor, reason, server time and policy version; keep sensitive tokens out of logs.
- Handle disconnects, service retries, concurrent operations, partial provider outage and account switch without ghost membership.
- Notification events are minimal and non-authoritative; delivery failure cannot change party state.
- Party service outage must not alter active match, wallet, progression, inventory or tournament results.

## 11. Acceptance tests — NOT RUN

- [ ] Unauthenticated, expired, revoked and cross-account party operations are rejected.
- [ ] Client cannot spoof leader, member list, capacity, role, ready state, party state or faction.
- [ ] Account cannot join two active matchmaking parties under the approved one-party rule.
- [ ] Concurrent invite/accept/leave/kick/transfer operations preserve one canonical membership revision.
- [ ] Only intended recipient can accept; invite is expiring, single-use, replay-safe and recipient-scoped.
- [ ] Accept revalidates block/privacy, inviter authority, capacity, eligibility, sanctions, current party and queue state.
- [ ] Block invalidates applicable pending invites; unblock does not revive old invitations.
- [ ] Stale/expired/revoked invite cannot join, create duplicate membership or bypass party capacity.
- [ ] Leader transfer is atomic; disconnect/deletion follows deterministic approved succession policy.
- [ ] Queue request is idempotent and bound to party membership revision; retries cannot create duplicate tickets.
- [ ] Membership freeze/cancel/queue timeout reconciles with matchmaking; no ghost ticket or duplicate allocation.
- [ ] Match Authority—not Party service—assigns exactly 10 unique players as 5v5 and determines faction.
- [ ] Party split/keep-together policy is explicit and cannot override team balance or playlist constraints.
- [ ] Private-room handoff uses Room Authority and cannot treat invite/queue token as room credential.
- [ ] Party chat/voice access is revoked/revalidated after membership changes.
- [ ] Notification payload does not reveal block/report data or grant membership/queue/room access.
- [ ] Rate limits and abuse controls resist invite spam, enumeration, brute force and leader abuse.
- [ ] Outage/retry/account switch does not corrupt party or active match/economy state.
- [ ] Automated security, concurrency, replay, queue reconciliation and abuse tests run before release.
- [ ] Unity compile, Play Mode, Android party UI, network/reconnect and multi-device 5v5 handoff tests run before release.

Tests use synthetic accounts and controlled matchmaking. No live player kick, paid queue or production match is required for this gate.

## 12. Open decisions

- Party capacity by mode/playlist and whether solo queue auto-creates a party.
- Whether party members must be friends; discoverability, join requests and optional join codes.
- Leader succession and reconnect grace behavior.
- Whether membership is frozen while queued and exact cancellation/recovery UX.
- Keep-together versus party-splitting policy, team balancing and region/latency constraints.
- Ready-state behavior, eligibility display and party privacy defaults.
- Effects of mutual block within an existing party and moderation restrictions.
- Private room versus matchmaking party lifecycle boundaries and operational ownership.
- Numeric rate limits, invite expiry, queue timeout and service guarantees.

Do not invent party capacity, invitation expiry, reconnect grace, queue timeout, matchmaking algorithm, region guarantees or provider costs.

## 13. Verified status

- [x] Gate 2.1 social/block/invitation, Gate 2.2 chat, Gate 2.3 voice, Gate 0.8 Match Authority and existing 5v5 roster requirements reviewed.
- [x] Party membership, leader, invitation, block/privacy, queue handoff, team authority, reliability and abuse boundaries specified.
- [ ] Party database/API/service and realtime event integration implemented — not done.
- [ ] Party, roster, invitation, leader and queue UI implemented — not done.
- [ ] Matchmaking queue-ticket and Room Authority integrations implemented — not done.
- [ ] Automated concurrency, replay, abuse, reconciliation and privacy tests run — not run.
- [ ] Unity compile, Play Mode, Android device and multi-device 5v5 handoff tests — not run.

**Gate 2.4 is a party/squad lifecycle design contract only. No live party service, invitations, matchmaking handoff or operational 5v5 party feature is claimed.**


## Addendum — Queue and private-room handoff Gate 2.5

Party service remains the authority for membership and membership revision. Matchmaking queue tickets bind to that canonical revision; queue/cancel/allocation transitions must reconcile before membership can change. Private rooms are a separate Room Authority domain and do not inherit party invitation or queue credentials. Match Authority alone validates and locks the final 5v5 roster. See `Docs/MATCHMAKING_QUICK_MATCH_PRIVATE_ROOM_GATE_2_5.md`. No queue or room integration is implemented by this addendum.


## Addendum — Friend discovery boundary Gate 3.5

Friendship atau hasil pencarian pemain tidak memberi akses otomatis ke party. Party invitation tetap dibuat, diterima dan divalidasi oleh Party Authority dengan pemeriksaan block/privacy terbaru; target harus resolve ke account principal yang sah. Friend list bukan party roster dan public player ID bukan credential. Lihat `Docs/PLAYER_SEARCH_FRIEND_DISCOVERY_SOCIAL_PROFILE_INTEGRATION_GATE_3_5.md`. Tidak ada integrasi runtime yang dibuat.


## Addendum — Invitation Center presentation Gate 3.6

Invitation Center adalah presentation layer atas canonical Party Authority/Inbox state. Push notification atau stale card tidak menjadi authorization. Accept/Decline selalu revalidate recipient, inviter authority, expiry, block/privacy, capacity, sanction dan party lifecycle. Accept tidak otomatis join chat/voice, queue atau match. Lihat `Docs/SOCIAL_HUB_FRIENDS_SEARCH_UI_INVITATION_CENTER_GATE_3_6.md`. Tidak ada Invitation Center runtime yang dibuat.


## Addendum — Party fairness in ranked matchmaking Gate 4.5

Party Authority tetap pemilik canonical membership dan membership revision. Ranked queue ticket harus terikat revision dan revalidate membership, leader, block/privacy, sanction, capacity dan eligibility sebelum allocation. Party rating aggregation, maximum party size, solo/group queue, opposing premade policy dan party split/keep-together belum diputuskan; client tidak boleh menentukan team atau rating. Lihat `Docs/COMPETITIVE_MATCHMAKING_MMR_SKILL_RATING_FAIRNESS_GATE_4_5.md`. Tidak ada party/ranked runtime baru.


## Addendum — Tournament roster isolation Gate 5.1

Party membership and party captain permissions do not grant tournament captain authority or event roster ownership. Tournament invitations/acceptance are separate, event-scoped and independently authorized by Tournament Authority. Party/queue membership cannot bypass event roster lock or substitution policy. See `Docs/TOURNAMENT_REGISTRATION_TEAM_GUILD_ROSTER_CAPTAIN_AUTHORITY_CHECKIN_GATE_5_1.md`.
