# NusantaraFPS — Tournament Spectator, Live Viewing, Observer Camera, Scoreboard & Broadcast Gate 5.3

**Status: spectator and broadcast architecture/design contract only. No live spectator transport, observer camera, scoreboard service, recording, streaming provider or production broadcast is claimed.**

## 1. Purpose and authority

Gate 5.3 defines safe viewing of tournament matches, including spectator authorization, observer camera policy, public scoreboard, broadcast delay, privacy, moderation and operational controls.

Tournament Authority owns whether a match/event permits spectators and the event's viewing policy. Spectator Access service issues read-only, short-lived authorization. Dedicated Match Server remains sole live simulation authority. Match Authority remains sole trusted result/finalization authority. Scoreboard and broadcast are read-only projections of approved data; neither can modify match state, score, roster, bracket, MMR, rewards or player inventory.

Gate 5.2 match identity, bracket revision, locked roster, arena/map version and match state are prerequisites. A public match listing is not authorization to view a live feed.

## 2. Spectator eligibility and admission

- Spectator access is disabled unless explicitly enabled by event policy and Tournament Authority.
- Admission is authenticated, object-level authorized, short-lived, revocable and scoped to event, match, spectator account, viewing mode and policy revision.
- Participant, coach, staff, press, public spectator and invited guest are distinct roles. Each role requires explicit event policy and least-privilege grants; no role is assumed by friendship, guild membership, party membership, captain role or possession of a room code.
- Block, privacy, moderation sanctions, regional/legal restrictions and event access rules must be checked before admission and periodically during a session.
- Admission and revocation are server-owned, auditable and replay-safe. Guessable match IDs, deep links, screenshots and client flags do not grant access.
- Staff/observer access requires scoped role-based authorization, reason, expiry and audit trail. No shared permanent observer credential.

## 3. Live feed isolation and competitive fairness

Spectator data plane must be isolated from player command/input channels. Spectator clients are read-only and cannot send movement, camera, weapon, admin or match-control commands to the dedicated match server.

A live spectator feed can reveal positions, rotations, strategy, hidden player state or tactical information. Therefore:
- Public live viewing must use an event-approved delay or other anti-collusion protection.
- Delay duration, eligibility for immediate observer access and whether teams receive different views are event-policy decisions; no numeric delay is invented.
- Participants and team-associated accounts must not receive privileged real-time enemy information through spectator mode.
- Observer access to hidden information, fog-of-war, player outlines, tactical maps, voice, private team communications and anti-cheat telemetry is prohibited unless a separately approved, role-scoped broadcast policy explicitly permits a safe presentation.
- Tournament staff monitoring for operations is separate from public spectator viewing and must not expose privileged monitoring data to participants.
- The server's authoritative match state is not made publicly queryable. A filtered projection is produced for the permitted viewing mode.

A spectator session must never degrade match simulation, change tick rate, alter server state or consume player network authority. Backpressure and viewer spikes must be isolated from the match server.

## 4. Observer camera and viewing modes

Candidate modes include:
- Approved fixed/overview cameras.
- Follow camera bound to an authorized player or team only when event policy allows.
- Observer-controlled camera constrained to an approved arena volume and visibility policy.
- Delayed replay/recap generated from approved match events after the match.

No free camera, wall/terrain penetration, hidden-player reveal, unrestricted x-ray, tactical overlay or live opponent tracking is enabled by default. Camera commands are read-only presentation requests processed by a separate observer presentation layer, not by player movement or combat authority.

Camera bounds, permitted targets, switching cooldowns, spectator UI, map visibility, team-specific views, replay controls and accessibility options remain open decisions. Any camera mode must be tested against map geometry and visibility rules; a camera must not reveal areas or state hidden from active players if that creates competitive advantage.

## 5. Live scoreboard and public data

Scoreboard is a read-only projection sourced from authorized server events and approved Match Authority data. It may show only fields approved for the specific event and viewing audience, such as:
- Event and match identity, round/stage and match state.
- Team labels and faction presentation.
- Approved player display names/public IDs and avatars.
- Approved public match score and match clock.
- Approved aggregate statistics after the relevant safety/delay policy.
- Arena name and public event notices.

No private account ID, email/contact, session/device information, wallet/diamond balance, purchase history, recovery state, moderation evidence, reports, anti-cheat signals, private chat, voice content or unapproved personal statistics may be exposed.

Scoreboard freshness, event ordering, corrections, delay alignment and data provenance must be explicit. Unfinalized or disputed values must be labeled as provisional or withheld; never present them as final. Only Match Authority finalization can mark the result final.

## 6. Broadcast, recording and replay

Broadcast integration is a separate read-only output path. Stream destinations, provider, ingest protocol, stream key custody, branding, overlays, audio rights, region availability, latency and cost require approval. Stream keys and credentials are server-side secrets and must never be embedded in the Android client or repository.

Recording, replay retention, clipping, VOD publication, player voice capture, transcription and downloadable footage are off by default. Any activation requires explicit event rules, consent/notice, privacy and legal review, copyright/music clearance, retention/deletion policy, access controls and incident process. Do not infer consent from joining a match or opening spectator mode.

Broadcast delay and platform-side latency must be considered together. An external stream cannot bypass the tournament's anti-collusion policy. If delay cannot be enforced or measured, public live broadcast must remain disabled or use an approved safer mode.

## 7. Chat, voice and moderation

Spectator chat, reactions, voice and direct messaging are independent capabilities, not implied by viewing access. They remain disabled until separately approved and integrated with Gate 2.2, Gate 2.3 and Gate 3.7 policies.

If enabled later, use authenticated sender identity, rate limits, spam controls, reporting, block enforcement, moderator roles, audit and appeals. Spectator messages must not enter team/match voice channels or reveal participant private communications. Reports are signals, not proof; automated irreversible sanctions are not permitted solely from report volume.

Moderation staff tools and evidence access require least privilege and retention limits. Recording/transcription of voice remains off unless separately consented and reviewed.

## 8. Reliability, security and observability

- Separate match simulation, spectator projection, scoreboard, broadcast relay and analytics capacity.
- Use scoped short-lived credentials, revocation, rate limits, anti-enumeration, replay protection and per-event authorization.
- Apply filtering at the server boundary; do not trust client-side hiding of private fields.
- Prevent stale policy revisions, revoked roles, blocked accounts or event closure from retaining access.
- Apply event sequence numbers, timestamps and revision identifiers to filtered feed messages.
- Protect against stream-key leakage, feed scraping, unauthorized capture endpoints, camera exploit, scoreboard spoofing, resource exhaustion and denial-of-service.
- Record access and administrative actions without logging secrets or unnecessary personal data.
- Viewer traffic, broadcast failure or spectator service outage must not stop or alter the competitive match. Match server and Match Authority remain independent.
- Fail closed for authorization or privacy uncertainty; degrade to no feed rather than exposing privileged state.

## 9. Proposed API surface — not implemented

- GET /v1/tournaments/{tournament_id}/matches/{match_id}/spectator-policy
- POST /v1/tournaments/{tournament_id}/matches/{match_id}/spectator-sessions
- DELETE /v1/spectator-sessions/{session_id}
- GET /v1/spectator-sessions/{session_id}/feed
- GET /v1/tournaments/{tournament_id}/matches/{match_id}/public-scoreboard
- GET /v1/tournaments/{tournament_id}/matches/{match_id}/broadcast-metadata

These are proposed contracts only. Feed transport, provider, token format, endpoints, schema and rate limits are not implemented or selected. No public endpoint returns raw authoritative server state.

## 10. Acceptance criteria

1. Spectator mode is disabled unless event policy explicitly enables it.
2. Admission is authenticated, scoped, short-lived, revocable and audited.
3. Public spectators cannot access player input or match-control channels.
4. Live information is delayed or otherwise protected by an approved anti-collusion policy.
5. Observer camera cannot reveal prohibited hidden state or bypass arena visibility.
6. Scoreboard uses server-authoritative, audience-filtered data and distinguishes provisional from final.
7. Only Match Authority can finalize a result.
8. No private account, wallet, recovery, moderation, anti-cheat, chat or voice data leaks into public views.
9. Recording, VOD, voice capture and transcription remain off until separate consent and policy approval.
10. Spectator/broadcast failure cannot affect match simulation or bracket state.
11. Revoked, blocked, sanctioned or expired access is denied promptly.
12. Load, privacy, access-control, feed-delay, replay, revocation, stream-key and failure-isolation tests pass before release.

## 11. Open decisions

Spectator eligibility, live-vs-delayed policy, delay length, team/coach/staff roles, camera modes, visibility constraints, scoreboard fields, public ID display, player privacy defaults, broadcast provider, stream protocol, regions, viewer limits, moderation, chat/reactions, recording/VOD, consent, retention, copyright/music rights, accessibility, operational staffing, SLO and budget remain open. No provider, price, delay duration, viewer capacity or retention period is invented.

## 12. Implementation status

Documentation and architecture contract only. No spectator service, live feed, observer camera, scoreboard runtime, stream relay, broadcast integration, recording/replay, moderation tooling, backend, deployment, Unity UI, Android test or live tournament broadcast has been implemented or verified.


## Addendum — Tournament staff and spectator administration Gate 5.4

Organizer/referee dashboard may display and administer spectator policy only through Tournament Authority. Staff observer access is distinct from public spectator access, event-scoped, time-limited and audited. Staff privileges do not grant access to raw hidden anti-cheat telemetry, private player data or unrestricted live tactical feeds. Recording/VOD policy remains separately approved. No admin UI is implemented.


## Addendum — Grand Final ceremony and spectator separation Gate 5.6

Ceremony may consume finalized public event snapshots. It is not a match control plane and cannot change spectator permissions, live feed delay, recording or VOD policy. Broadcast and media remain governed by Gate 5.3 consent, privacy, anti-collusion and cost approvals. A post-finalization ceremony must remain possible if live viewing is unavailable.
