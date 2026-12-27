# NusantaraFPS — Friends, Social Presence, Block & Report Integration Gate 2.1

**Status: design/security contract only.** This gate defines friend relationships, requests, presence, party invitations, blocking and player reports. It does not claim a social backend, moderation console, UI, live presence service, deployment or tested multiplayer integration.

## 1. Identity and trust boundaries

- Every social operation requires a verified authenticated session resolved to an internal game account.
- Public player ID is a lookup/display key, never authorization proof. Client cannot submit a different actor/account ID.
- Server owns relationship state, request state, block state, presence eligibility, invitation authorization and report intake.
- Display name, avatar/cosmetic and public profile fields are read from approved profile/catalog sources; never accept arbitrary client claims as verified identity.
- Social features do not alter match result, K/D/A, rank, XP, inventory, wallet or diamond balances.

## 2. Friend relationship model

Proposed relationship lifecycle: no relationship -> outgoing request / incoming request -> accepted friendship -> removed. Declined, cancelled and expired requests are terminal records with audit metadata and policy-controlled cooldowns.

- A request is created by the authenticated actor for a target public player ID, then resolved server-side to an eligible account.
- Prevent self-requests, duplicate pending requests, duplicate friendship edges and requests to blocked, suspended, deleted or otherwise ineligible accounts.
- Accept is valid only for the intended recipient and current request revision. Decline/cancel/remove operations are actor- and relationship-scoped.
- Friendship should be represented as one canonical relationship with two participants, not two independently mutable client-owned records.
- Concurrent accept/remove/block operations use transactional state transitions and revision checks; stale requests fail safely.
- Mutual friendship does not automatically reveal private profile data or grant party, voice or room privileges.
- Friend search, request limits, cooldowns, maximum friend count and discoverability defaults remain product decisions; do not invent numeric limits.

## 3. Online presence and privacy

Presence is ephemeral server-derived state, not a client-controlled boolean.
- Derive online status from authenticated session lifecycle/heartbeat and server-side expiry. Device clock and client-supplied last-seen time are not trusted.
- Distinguish only approved states, for example online, in-match, in-menu or offline; exact states and visibility policy require approval.
- Stale sessions expire; logout, revocation, account switch and session expiry clear or update presence consistently.
- Friends-only presence is a candidate default, not an approved setting. Define visibility choices and default before launch.
- Do not expose IP address, device identifiers, location, provider subject, session IDs, private room codes or exact activity details.
- Presence outages must fail safely (unknown/offline according to approved UX) and must not grant gameplay access.
- Presence must not be used as proof that a player is available, eligible, or actually controlling the account.

## 4. Party, room and match invitations

- Invitations are server-authorized, recipient-scoped, short-lived and idempotent; exact expiry, rate limits and party size follow separately approved product rules.
- Sender and recipient must be eligible under current account, block, privacy, moderation and match-state rules.
- A block in either direction suppresses new social invitations and prevents acceptance of outstanding invitations between the pair.
- Invitations cannot bypass private-room access controls, team/roster limits, tournament registration or matchmaking eligibility.
- Accepting an invite revalidates current authorization and room/party capacity; the invitation itself is not a room credential.
- Invite payload contains opaque invite ID and minimal routing metadata. Room secrets, tokens and private details are fetched only after authorization.
- Spam protection includes per-actor/recipient throttling, duplicate suppression, abuse detection and user-controlled invite preferences. Exact thresholds remain open.
- Failed, expired, revoked or already-consumed invitations cannot be replayed.

## 5. Block and unblock semantics

Blocking is a safety control and takes precedence over friendship and invitations.
- A block immediately prevents new friend requests, party/room invitations and direct social interactions covered by the approved policy in both directions.
- Existing friendship is removed or made inactive atomically according to one consistent policy; choose and document the product behavior before implementation.
- Pending requests and invitations between the pair are invalidated; accepting stale items after a block is impossible.
- Blocked users should not receive a notification that reveals the blocker or private enforcement details. Avoid exposing a block list to other players.
- Unblock does not automatically restore friendship, pending requests, or old invitations; a new request/invite must follow current rules.
- Prevent trivial bypass by alternate account identifiers only where reliable account-linking/moderation policy exists; do not reveal private linkage evidence.
- Define whether blocking affects public match visibility, post-match history, chat, voice and tournament team interactions before those channels are built.

## 6. Player reports and evidence handling

Reports are moderation signals, not automatic proof or automatic sanctions.
- Authenticated reporter submits a target public player ID, allowed reason category, optional bounded text and a reference to an eligible match/session/content object.
- Server validates reporter/target relationship, context eligibility, rate limits, duplicate reports and evidence availability.
- Client cannot upload arbitrary claims as authoritative telemetry, set severity, select sanctions or determine guilt.
- Preserve relevant server-side match/event identifiers, timestamps, ruleset and integrity telemetry under restricted access and retention policy.
- Minimize collection: do not request passwords, OTPs, payment details, private tokens or unnecessary personal data in report text or attachments.
- Report receipt is opaque and visible only to the reporter/moderation staff under policy. Do not reveal other reporters, internal investigation notes or enforcement evidence.
- Reports are deduplicated and abuse-resistant; coordinated mass reports must not automatically trigger punishment.
- Moderation actions require authorized review and versioned policy. Detection/report signals may trigger triage or temporary protective controls, but irreversible sanctions require due process and appeal policy.
- Provide status categories only as approved (for example received, under review, closed); never promise a specific action or outcome.

## 7. Abuse prevention, moderation and appeals

- Apply server-side quotas, cooldowns, duplicate detection and risk-based throttling to requests, invites, presence updates and reports.
- Escape display names and user-generated text; reject malformed payloads, control characters and malicious links.
- Use moderation policy for impersonation, harassment, spam, threats, cheating and abusive display names. This gate does not invent sanction durations.
- Provide appeal/review routes for enforcement decisions, with role-based access, reason codes, audit history and separation of duties.
- Do not expose reporter identity to the reported player unless a separately reviewed legal/safety policy requires it.
- Administrative relationship changes and moderation actions require least-privilege roles, reason, audit event and review for high-impact operations.
- Define account deletion, retention, legal hold, privacy requests and incident response before production.

## 8. Suggested API boundaries — not deployed

Illustrative routes only:
- GET /v1/me/friends?cursor=... — authenticated friend list.
- GET /v1/players/search?q=... — privacy-filtered player discovery.
- POST /v1/me/friend-requests — create request using target public player ID.
- POST /v1/me/friend-requests/{requestId}/accept and /decline — intended recipient only.
- DELETE /v1/me/friend-requests/{requestId} — cancel eligible outgoing request.
- DELETE /v1/me/friends/{publicPlayerId} — remove relationship.
- GET /v1/me/blocks and POST/DELETE /v1/me/blocks/{publicPlayerId} — private block list and block/unblock.
- GET /v1/me/presence — approved visibility-filtered presence.
- POST /v1/me/invitations and POST /v1/me/invitations/{inviteId}/accept or /decline — authorized party/room invite workflow.
- POST /v1/me/reports — submit a report for moderation intake.
- Internal session/presence events and moderation review endpoints are service/admin-only, never public client authority.

All routes require verified identity, account resolution, authorization, schema validation, bounded pagination/payloads and rate limits. These are proposals, not active URLs.

## 9. Persistence, concurrency and observability

Suggested records: canonical friendship edges, request lifecycle events, block edges, invitation records, ephemeral session/presence leases, report intake, evidence references, moderation decisions, appeals and audit events.
- Enforce unique canonical relationship and pending-request constraints at the database boundary.
- Use transactional transitions/revision checks for accept/remove/block/invite races.
- Presence leases use server time and expiry; avoid storing unnecessary high-resolution activity history.
- Report intake and evidence references commit durably before returning a receipt; evidence storage is access-controlled.
- Outbox events for social notifications integrate with Gate 2.0; notification delivery failure never rolls back relationship/block/report transactions.
- Reconcile stale presence, expired requests/invites, orphaned references and moderation queue failures.
- Monitor abuse rates, queue age, presence lease health and operational errors without exposing private social graph data.

## 10. Acceptance tests — NOT RUN

- [ ] Unauthenticated, expired, revoked and cross-account social operations are rejected.
- [ ] Client cannot impersonate actor, change relationship owner or forge online status.
- [ ] Self-request, duplicate pending request, duplicate friendship and ineligible target are rejected.
- [ ] Only intended recipient can accept/decline; stale revision and replay are rejected.
- [ ] Concurrent accept/remove/block operations converge to one valid canonical state.
- [ ] Blocking either direction prevents requests/invites and invalidates pending social invitations under approved semantics.
- [ ] Unblock does not restore friendship or revive stale requests/invites.
- [ ] Presence expires on stale session, logout, revocation and account switch; device clock is ignored.
- [ ] Presence visibility respects approved privacy settings and reveals no IP/device/location/session data.
- [ ] Invitation accept revalidates block, privacy, account, room capacity and match/tournament eligibility.
- [ ] Expired, consumed, revoked or replayed invites cannot be used as room credentials.
- [ ] Request/invite/report rate limits and spam controls cannot be bypassed by duplicate or reordered calls.
- [ ] Reports are durable, scoped, deduplicated and do not automatically sanction based on report count.
- [ ] Reporter identity and internal evidence are not exposed to reported players or public profiles.
- [ ] Moderation actions require authorized role, policy version, reason and audit; appeals preserve review history.
- [ ] Gate 2.0 notification integration is idempotent and cannot create rewards or reveal private social data.
- [ ] Privacy, deletion, retention, export, legal hold and incident response policies are tested.
- [ ] Backend APIs, database constraints, presence service, moderation console and social UI implemented and tested before release.
- [ ] Unity compile, Play Mode, Android device, reconnect, race-condition, abuse and online integration tests are run before release.

Tests use synthetic accounts and controlled environments. Do not test real sanctions against live players.

## 11. Open decisions

- Friend discoverability and request defaults; maximum friends, request quotas and cooldowns.
- Presence states, visibility defaults and last-seen disclosure.
- Whether block removes friendship or only makes it inactive; effects on chat, voice, match history and tournaments.
- Invitation expiry, party capacity, invite frequency and private-room policy.
- Report categories, evidence retention, review SLAs, sanctions, appeal process and staff roles.
- Account deletion, social graph retention, legal hold and privacy export behavior.
- Backend/provider architecture and operational ownership.

Do not invent numeric limits, sanction durations, default privacy choices or service guarantees.

## 12. Verified status

- [x] Master Bible, acceptance checklist, Gate 2.0 notification contract, profile privacy and match-integrity boundaries reviewed.
- [x] Friend/request, presence, invitation, block, report, moderation and privacy contracts specified.
- [x] Gate 2.0 notification integration and no-reward-from-social-actions boundaries specified.
- [ ] Social database/API, presence service, invite workflow and moderation console implemented — not done.
- [ ] Friend list, search, presence, block/report and invitation UI implemented — not done.
- [ ] Abuse controls, retention workflows, moderation and appeals implemented — not done.
- [ ] Automated security, concurrency, replay, abuse and privacy tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests — not run.

**Gate 2.1 is a social-system design/security contract only. No live friends, presence, invitations, blocking or reporting service is claimed.**

## Addendum — Chat authorization and moderation boundary Gate 2.2

Chat access must consume Gate 2.1 canonical block/privacy state and authenticated social identity. Friend status alone does not grant access to party, room or match channels. Channel membership is revalidated by server for every send/read/subscribe; team channels derive from locked Match Authority roster. Blocked users cannot bypass policy through stale conversation IDs, replies, reconnect or replay. Reports reference immutable server-resolved message evidence and do not automatically sanction. See `Docs/CHAT_SYSTEM_TEXT_MODERATION_COMMUNICATION_SAFETY_GATE_2_2.md`. No chat service or UI is implemented by this addendum.


## Addendum — Party invitation lifecycle Gate 2.4

Party invitations consume Gate 2.1 canonical friendship, block, privacy and report/sanction state. Invitations are recipient-scoped, expiring, single-use and revalidated at acceptance; unblock does not revive revoked invitations. Party membership is distinct from friendship and Match Authority roster. Party actions must not disclose reporter identity, block reason or private presence. See `Docs/PARTY_SQUAD_TEAM_INVITATION_LIFECYCLE_GATE_2_4.md`. No party or invitation service is implemented by this addendum.

## Addendum — Report evidence, moderation safeguards and appeals Gate 2.9

Reports remain allegations, not proof or automatic bans. Moderation must use server-resolved evidence references, reason codes, reviewer identity, policy version, audit trail and proportional actions. Reporter identity and private evidence must be protected; report brigading and duplicate submissions require rate-limit/context handling without suppressing legitimate reports. Permanent/high-impact sanctions require human review and an appeal path independent of the original automated signal. Blocking continues to override social interactions/invitations; unblock does not revive revoked invitations. See `Docs/SECURITY_OPERATIONS_ANTI_CHEAT_FRAUD_DETECTION_PLAYER_PROTECTION_GATE_2_9.md`. No moderation console or live report service is implemented.


## Addendum — Player profile and privacy module Gate 3.4

Profile module menyimpan display/profile preferences yang server-owned dan memisahkan public projection dari private account/security data. Username/public ID bukan authentication principal; profile write mengambil owner dari verified session. Profile statistics hanya membaca finalized Match Authority aggregates. Privacy/block decisions harus konsisten dengan Social/Moderation modules. Avatar upload membutuhkan moderation/storage/privacy approval. Lihat `Docs/PLAYER_PROFILE_PUBLIC_ID_USERNAME_AVATAR_PRIVACY_GATE_3_4.md`. Tidak ada service, schema atau deployment yang diimplementasikan.


## Addendum — Player search and friend discovery Gate 3.5

Gate 2.1 Social Authority tetap canonical owner friendship, friend request, presence, block dan report. Search/Discovery hanya menghasilkan candidate profile yang lolos discoverability/privacy; tidak mengubah friendship. Setiap request transition memeriksa principal verified, target resolved server-side, current block/privacy/restriction state, idempotency dan concurrency. Block mengalahkan search/interaksi tanpa mengungkap status block; unblock tidak revive request yang dicabut. Friendship bukan izin party/chat/voice/match. Lihat `Docs/PLAYER_SEARCH_FRIEND_DISCOVERY_SOCIAL_PROFILE_INTEGRATION_GATE_3_5.md`. Tidak ada service atau UI live.


## Addendum — Social Hub UI boundary Gate 3.6

Social Hub hanya mempresentasikan Friends/Requests/Presence dari Social Authority. UI tidak menulis friendship, presence atau block state secara lokal. Semua friend mutations revalidate current relationship/privacy/block/restriction and session; stale cache direkonsiliasi lintas perangkat. Presence hanya ditampilkan sesuai visibility dan freshness policy. Lihat `Docs/SOCIAL_HUB_FRIENDS_SEARCH_UI_INVITATION_CENTER_GATE_3_6.md`. Tidak ada UI/service live.


## Addendum — Block management and safety center Gate 3.7

Gate 3.7 menambahkan rancangan UI block list milik akun sendiri dan pelaporan kontekstual. Social Authority tetap pemilik block/unblock; semua domain revalidate block terbaru. Unblock tidak revive friendship/request/invitation yang dicabut. Block tidak diam-diam mengubah roster match aktif. Report case dan sanction tidak boleh mengungkap identitas pelapor atau alasan block. Lihat `Docs/PLAYER_SAFETY_BLOCK_REPORT_MODERATION_APPEAL_GATE_3_7.md`. Tidak ada UI/service live.
