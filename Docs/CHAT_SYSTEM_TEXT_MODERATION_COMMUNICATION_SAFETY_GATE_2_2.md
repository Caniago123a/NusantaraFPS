# NusantaraFPS — Chat System, Text Moderation & Communication Safety Gate 2.2

**Status: design/security contract only.** This gate specifies text communication channels, authorization, moderation, abuse prevention and retention. It does not claim a chat backend, realtime transport, UI, moderation console, deployment or tested online chat.

## 1. Communication channels and authority

Candidate channels, subject to product approval:
- private direct messages between eligible players/friends;
- party/room chat for authorized members;
- team chat restricted to the authoritative GARUDA or RAJAWALI roster;
- match chat restricted to the active match participant roster;
- system messages from trusted game services only.

Server resolves the sender from the verified session. Client cannot choose or spoof sender, team, room, match, moderator or system identity. Channel membership and message permissions are checked server-side on every send and read. Public player IDs are display/lookup identifiers, not authorization credentials.

Team membership derives from the locked authoritative match roster. A client-side team label or HUD value is never proof of team membership. Spectators, substitutes, disconnected players and post-match participants require explicit channel policy; do not assume access.

## 2. Membership, privacy and block enforcement

- Direct messages require the approved relationship/privacy policy; friend-only messaging is a candidate rule, not an approved default.
- Party, room and match chat require current membership and lifecycle eligibility. Leaving, kicking, blocking, match end, room closure, suspension or session revocation updates access immediately.
- A block in either direction suppresses direct messages and social invitations under Gate 2.1. Whether block also hides team/match messages, public chat, voice or historical messages must be explicitly decided.
- A blocked user cannot bypass restrictions by switching channel, using an old conversation ID, replying to a stale message, changing device or replaying a request.
- Read APIs must enforce current membership and block/privacy policy; possession of a channel/message ID does not grant access.
- Private-room codes, invite tokens, internal account IDs, session tokens and device identifiers must never be posted automatically in chat.

## 3. Message model and delivery lifecycle

A server-accepted message should include immutable message ID, channel ID/type, server-resolved sender account, server timestamp, bounded content, schema/version, moderation state, client idempotency key, and optional reply/reference ID validated within the same channel.

Suggested lifecycle: submitted -> validated -> accepted -> queued/delivered; rejected, quarantined or removed states are separately auditable. A client optimistic bubble is not proof of server acceptance. Message history uses stable server ordering and opaque channel-bound pagination cursors.

Use server timestamps. Do not trust client time, sender display name, team, recipient list or moderation result. Edits/deletes, if approved, must preserve an audit/tombstone and never rewrite evidence silently. Exact edit window, deletion semantics, history retention and message length are open product decisions.

## 4. Moderation and content safety

- Apply versioned policy to harassment, threats, hate, sexual exploitation, self-harm encouragement, personal-data exposure, scams, impersonation, spam and malicious links.
- Use layered controls: normalization, Unicode/confusable handling, rate limits, repeated-message detection, blocklist/risk signals, contextual review and human escalation where appropriate.
- A keyword filter alone is insufficient; avoid claiming perfect detection. Context-sensitive enforcement should support review and appeal.
- User-generated text must be safely encoded/rendered; never interpret message content as markup, commands, executable code or trusted URLs.
- Link handling should disable or safely preview untrusted links; do not auto-open URLs, download files or expose device data.
- Detect attempts to share passwords, OTPs, payment tokens, recovery codes or personal contact/location data and warn or restrict according to approved policy.
- Filtering, warnings, temporary restrictions and sanctions must be policy-versioned. Do not invent thresholds, sanction durations or automatic permanent bans.
- Moderation staff access is least-privilege, audited and limited to necessary context. Avoid exposing reporter identity or private enforcement notes.

## 5. Mute, report, block and appeals

- Mute is a local or account preference for hiding a sender/channel and must not be represented as a server ban. Exact scope and persistence require product approval.
- Block uses Gate 2.1 canonical block state and must be enforced by the server for applicable channels, not only hidden in the UI.
- Report references an immutable message ID and channel context; the server resolves evidence. Client cannot fabricate server telemetry or determine guilt.
- Reports are durable, scoped, deduplicated and rate-limited. Report count alone must not trigger automatic irreversible punishment.
- Preserve original message/evidence under restricted access and approved retention/legal-hold policy; user deletion must not silently destroy evidence required for an active case.
- Moderation actions require authorized role, reason/policy version, audit history and a review/appeal path. Do not expose internal investigation evidence to the reported player.

## 6. Spam, abuse and operational controls

- Apply server-side per-account, per-channel and recipient-aware throttles; exact limits remain unapproved.
- Prevent duplicate sends with idempotency keys and reject changed payload reuse under the same key.
- Restrict new-account bursts, repeated mentions, repeated links, unsolicited direct messages and invitation/message floods using configurable policy.
- Avoid allowing client retries to fan out duplicates. Use bounded queues, backpressure, abuse quarantine and dead-letter handling.
- System messages can only be emitted by allowlisted service identities; client cannot impersonate official announcements or moderation staff.
- Report queue, moderation review and delivery failures must be observable without logging credentials or unnecessary personal data.

## 7. Realtime transport, reconnect and ordering

- Transport technology/provider is undecided. It must support authenticated channel authorization, server-side membership checks, TLS, bounded payloads, backpressure and revocation.
- Reconnect resumes from an authorized cursor after revalidating session, channel membership, block state and match/room lifecycle.
- Duplicate, delayed and reordered delivery must not create duplicate canonical messages or bypass moderation.
- Presence/typing indicators are optional ephemeral hints; do not persist them as proof of activity or expose them to unauthorized users.
- Delivery acknowledgement means accepted by the service/transport, not necessarily read by a human.
- A chat outage must not affect authoritative match simulation, result finalization, wallet, progression or tournament settlement.

## 8. Proposed API/event boundaries — not deployed

Illustrative routes only:
- GET /v1/me/channels — authorized channel summaries.
- GET /v1/channels/{channelId}/messages?cursor=... — authorized, stable history page.
- POST /v1/channels/{channelId}/messages — submit message; sender resolved from session.
- POST /v1/messages/{messageId}/report — report immutable message context.
- POST /v1/me/chat-mutes and DELETE /v1/me/chat-mutes/{targetId} — preference controls if approved.
- Internal service-only system-message and moderation action endpoints.

Realtime subscribe/publish events must be authenticated and channel-scoped. These are proposed boundaries, not active endpoints. No client endpoint may set sender, team, moderation state or system role.

## 9. Privacy, retention and compliance

- Collect only message and metadata needed for delivery, safety, support and legal obligations.
- Do not log passwords, OTPs, access/refresh tokens, provider credentials, purchase tokens or unnecessary IP/device identifiers.
- Define private-message retention, export/deletion, legal hold, parental/age safety requirements where applicable, consent, regional requirements and staff access before production.
- Encrypt data in transit and at rest; restrict key and evidence access; audit administrative reads and exports.
- Public profiles and leaderboards must not expose private message content, block lists, report data or moderation notes.
- User-generated display names and message text must be escaped in all clients, notifications and moderation tools.

## 10. Acceptance tests — NOT RUN

- [ ] Unauthenticated, expired, revoked and cross-account send/read/subscribe requests are rejected.
- [ ] Client cannot spoof sender, team, channel membership, moderator or system identity.
- [ ] GARUDA/RAJAWALI team chat derives access only from locked authoritative roster.
- [ ] Party/room/match lifecycle changes revoke access promptly; stale channel IDs/cursors do not bypass membership.
- [ ] Block and privacy rules are enforced server-side across direct messages and all approved channel scopes.
- [ ] Block cannot be bypassed by old conversation IDs, replies, account switch, reconnect or replay.
- [ ] Duplicate send retries create one canonical message; changed payload under same idempotency key conflicts.
- [ ] Message ordering and pagination remain stable under concurrent sends, reconnect and delayed delivery.
- [ ] Message size, Unicode/confusable, markup, malformed payload and malicious-link handling are safe.
- [ ] Spam, repeated mentions, link floods, unsolicited DM and new-account abuse controls are effective.
- [ ] Filter false positives/negatives have review paths; report count alone cannot automatically cause irreversible sanction.
- [ ] Reports resolve server-side message evidence, are deduplicated and do not expose reporter identity or internal notes.
- [ ] Mute preferences do not masquerade as server enforcement; block is authoritative.
- [ ] Moderation actions are role-scoped, policy-versioned, reasoned, audited and appealable.
- [ ] Chat outage/backpressure does not alter match, wallet, XP, inventory or tournament state.
- [ ] Reconnect revalidates session, block, channel membership and lifecycle; stale/replayed messages are rejected.
- [ ] Retention, export/deletion, legal hold, encryption, access audit and staff access policies pass review.
- [ ] Backend, realtime transport, chat UI, moderation tooling and automated abuse/security tests implemented before release.
- [ ] Unity compile, Play Mode, Android keyboard/layout, network loss/reconnect and 10-player online integration tests are run before release.

Tests use synthetic accounts and controlled content. No real player sanctions or public chat rollout is required for this gate.

## 11. Open decisions

- Which channels launch first: direct, party/room, team and match chat.
- Friend-only DM rule, discoverability and block scope across channel types.
- Message length, history retention, edit/delete semantics and attachment policy.
- Moderation categories, localization, filter thresholds, staff workflow, sanction policy and appeals.
- Mute scope/persistence, mention controls, link policy and user preferences.
- Realtime provider/transport, hosting, operating cost, region and service ownership.
- Age/parental safety, privacy, legal retention, export/deletion and jurisdiction requirements.

Do not invent numerical limits, provider, costs, retention periods or sanction durations.

## 12. Verified status

- [x] Master Bible, acceptance checklist, Gate 2.1 social/block/report contract, Gate 2.0 notification privacy and Gate 0.8 match authority reviewed.
- [x] Channel authorization, team-roster access, block enforcement, moderation, report/evidence, spam, reconnect and privacy boundaries specified.
- [x] Social/report notification integration cannot create rewards or bypass authorization.
- [ ] Chat database/API, realtime transport, moderation service and staff console implemented — not done.
- [ ] Direct/party/team/match chat UI, mute/report flows and link safety UI implemented — not done.
- [ ] Automated moderation, abuse, replay, concurrency and privacy tests run — not run.
- [ ] Unity compile, Play Mode, Android keyboard/layout, network/reconnect and online integration tests — not run.

**Gate 2.2 is a chat-system design/security contract only. No live chat, moderation service or production deployment is claimed.**

## Addendum — Voice authorization and audio safety Gate 2.3

Voice membership must consume Gate 2.1 canonical block/privacy state, Gate 2.2 communication restrictions and Match Authority roster/lifecycle. Friend status or client-side team label alone never grants voice access. Join/publish/subscribe requires fresh server-issued channel-scoped credentials; stale tokens cannot bypass kick, block, suspension or match/room closure. Push-to-talk and local mute are user controls, not substitutes for server authorization. Recording/transcription remains off by default and requires separate consent/privacy/legal review. See `Docs/VOICE_CHAT_AUDIO_SAFETY_PUSH_TO_TALK_GATE_2_3.md`. No voice service or UI is implemented by this addendum.


## Addendum — Party chat membership lifecycle Gate 2.4

Party chat membership must follow the canonical Party service state. Join, send, read and subscribe revalidate current membership; leave, kick, party closure and account/session revocation remove party-channel access. A party invitation or party ID alone is not chat authorization. Match team chat remains controlled by locked Match Authority roster, not party membership. See `Docs/PARTY_SQUAD_TEAM_INVITATION_LIFECYCLE_GATE_2_4.md`. No party/chat integration is implemented by this addendum.


## Addendum — Friend discovery and channel authorization Gate 3.5

Search result atau friendship tidak otomatis memberikan hak join/send/read/subscribe ke chat channel. Chat authorization tetap berdasarkan verified session dan canonical channel membership; block/privacy dan moderation state diperiksa saat operasi. Voice mengikuti aturan Gate 2.3 secara terpisah. Lihat `Docs/PLAYER_SEARCH_FRIEND_DISCOVERY_SOCIAL_PROFILE_INTEGRATION_GATE_3_5.md`. Tidak ada chat/search runtime yang diimplementasikan.


## Addendum — Social Hub communication entry boundary Gate 3.6

Social Hub boleh menyediakan navigation entry ke chat/voice hanya bila user memiliki channel authorization yang sah. Friendship, profile card, invitation card atau notification bukan bukti membership. Chat/Voice Authority tetap memeriksa verified session, channel membership, block, moderation dan lifecycle saat join/send/read/subscribe. Lihat `Docs/SOCIAL_HUB_FRIENDS_SEARCH_UI_INVITATION_CENTER_GATE_3_6.md`. Tidak ada chat/voice UI integration yang dibuat.


## Addendum — Report evidence and communication enforcement Gate 3.7

Communication reports may reference trusted server-side message/event identifiers where policy and retention permit; client-provided screenshots/text are not authoritative evidence. Chat content/evidence is restricted to authorized review, minimized, audited and never placed in push payload. Communication restrictions are applied by owning authority and surfaced safely; a report alone does not prove violation. Lihat `Docs/PLAYER_SAFETY_BLOCK_REPORT_MODERATION_APPEAL_GATE_3_7.md`. Tidak ada moderation/chat runtime yang diimplementasikan.


## Addendum — Tournament team communication authorization Gate 5.10

Tournament team announcements may link to chat channels but do not create channel membership. Gate 2.2 must independently verify authenticated principal, event-scoped channel membership, current locked roster revision, block/privacy and moderation state on each send/read/subscribe. Friendship, party, guild, captain status or notification receipt does not grant channel access. Official event notices remain owned by Tournament Authority and delivered by Gate 2.0; user chat cannot impersonate official notice or change roster, match, result or reward. No chat integration is implemented.
