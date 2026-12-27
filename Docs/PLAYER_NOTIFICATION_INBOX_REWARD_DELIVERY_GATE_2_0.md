# NusantaraFPS — Player Notification, Inbox & Reward Delivery Integration Gate 2.0

**Status: design/security contract only.** Gate 2.0 defines authenticated inbox reads, notification delivery, push-token handling and reward-receipt presentation. It does not claim a notification backend, push provider, inbox UI, reward worker, deployment or live delivery.

## 1. Purpose and authority

Notifications are advisory delivery and presentation records. They are never proof of a match result, tournament placement, purchase, wallet credit, mission completion or item ownership.

- Authenticated session resolves the internal game account. Clients cannot choose the recipient account or read another account's inbox.
- Domain authorities remain authoritative: Match Authority, Tournament, Wallet, Store/Inventory, Progression and Mission services.
- A notification may reference a domain receipt or object ID, but the client must fetch current authorized state from that domain before displaying sensitive details or enabling an action.
- Notification delivery failure must never roll back a finalized match, wallet transaction, item grant or mission claim.
- A notification click, push payload, deep link or read receipt cannot create a reward, credit diamonds, grant ownership, change statistics or complete an objective.

## 2. Notification categories and preferences

Candidate categories, subject to product approval:
- account/security and account recovery;
- match result and party/room activity;
- tournament registration, schedule, result and dispute status;
- mission/achievement progress and claim receipt;
- store purchase and inventory fulfillment receipt;
- wallet transfer and TopUp/transaction status;
- maintenance and important service announcements.

Preferences should be per category and channel where supported. Essential security/transactional notices may have mandatory delivery rules, but the exact opt-out policy must be approved. Marketing consent must be separate from gameplay/transactional notices. Do not invent default notification frequency, quiet hours or retention periods.

## 3. Inbox record and delivery lifecycle

A server-created inbox record should include:
- immutable notification ID and schema version;
- recipient internal account reference;
- category, template ID/revision and localization key;
- safe structured parameters, with sensitive values fetched from the owning domain;
- related domain/type and opaque reference where appropriate;
- created-at UTC, optional expiry UTC and priority;
- read state/read-at UTC and dismissal state where policy allows;
- source event ID, source revision and deduplication key;
- delivery channel/status metadata kept separate from inbox/read state.

Suggested delivery states: created, queued, dispatched, delivered, failed or suppressed. Inbox state (unread, read, optionally archived) is a separate dimension. Provider acceptance is not proof that a person saw a push notification. The inbox remains the durable in-app record according to retention policy.

Use server UTC and stable ordering (created-at plus notification ID). Pagination uses opaque account-bound cursors and a stable snapshot. Read/dismiss operations are authenticated, recipient-scoped, bounded and idempotent. Bulk operations must have strict limits.

## 4. Trusted event-to-notification pipeline

Only authenticated domain services may emit eligible notification events. The pipeline must:
1. authenticate issuer and allowlist event types;
2. validate source lifecycle/revision and recipient relationship;
3. insert a durable inbox/outbox event with unique source deduplication key;
4. render a versioned template using validated parameters;
5. commit the inbox record and delivery outbox atomically;
6. dispatch asynchronously with bounded retry/backoff and dead-letter handling;
7. deduplicate provider retries and reconcile delivery outcomes;
8. preserve source event and delivery audit without logging credentials or unnecessary personal data.

Duplicate event delivery creates one logical inbox record per recipient/source/notification purpose. Reuse of an event/deduplication key with a different payload conflicts and is quarantined. Out-of-order events must not regress a newer domain state.

## 5. Reward and transaction delivery boundaries

A notification is not the reward itself.
- Tournament diamond awards: Tournament Authority issues an eligible finalized award; Wallet alone posts the tournament_reward ledger credit and returns a settlement receipt. Inbox may link to the receipt/status only after authoritative confirmation.
- TopUp: Google Play purchase verification and Wallet fulfillment remain authoritative. A client callback or push cannot credit diamonds.
- Store items: Store/Inventory authority confirms atomic purchase and permanent ownership grant before a success notification is emitted.
- XP/mission rewards: Progression/owning reward authority confirms the grant; Mission service cannot bypass it.
- Mission/achievement diamond rewards remain blocked because Wallet has no approved MissionReward source.
- Both TopUp and tournament-reward diamond buckets remain transferable with provenance preserved. Ordinary matches do not award diamonds.
- A notification retry must never repeat the underlying reward command. Reward idempotency belongs to the domain transaction, not the push provider.

If a reward is pending, disputed, reversed or unavailable, notification wording must reflect the authoritative status and must not promise a grant. Corrections create a new audited status/notice; do not silently erase prior receipts.

## 6. Push tokens, device privacy and deep links

- Push token registration requires an authenticated session and binds the token to the resolved account/device installation on the server.
- Token refresh, logout, account switch, reinstall, invalid-token response and revocation must be handled; one token must not remain associated with a previous account after logout/account switch.
- Store tokens encrypted/restricted, never expose them in profile or public APIs, and never log access tokens, refresh tokens or raw push credentials.
- A push payload should contain only minimal non-sensitive routing metadata (opaque notification ID/category/version). No wallet balance, purchase token, email, private match details, recovery data or personal identifiers.
- Opening a deep link requires normal authentication and server-side authorization. Reject malformed, expired, replayed or cross-account references; never trust a client-supplied recipient or reward payload.
- Device permission denial or unavailable push services must not prevent durable in-app inbox creation.

## 7. Privacy, moderation and abuse controls

- Inbox queries are account-scoped; public player IDs are not authorization credentials.
- Apply rate limits to reads, token registration, read/dismiss operations and outbound notifications.
- Validate template parameters and escape user-generated display names/content to prevent injection, spoofing or malicious links.
- Blocked-player, moderation, suspension and privacy rules must govern social notifications without disclosing private enforcement evidence.
- Security notices must not reveal whether a sensitive account exists to an unauthenticated requester.
- Define retention, export, deletion, legal hold, consent, localization and incident-response policies before production.
- Administrative sends require role-scoped authorization, reason/audit record, preview and approval for high-impact broadcasts.

## 8. Proposed API boundaries — not deployed

Illustrative routes only:
- GET /v1/me/inbox?cursor=... — authenticated inbox page.
- GET /v1/me/inbox/{notificationId} — one authorized notification.
- POST /v1/me/inbox/{notificationId}/read — idempotent read receipt.
- POST /v1/me/inbox/read-batch — bounded batch read operation.
- POST /v1/me/devices/push-token — register/refresh installation token.
- DELETE /v1/me/devices/{installationId}/push-token — revoke installation token.
- GET /v1/me/notification-preferences and PUT /v1/me/notification-preferences — approved preference schema.
- Internal service-only event ingress/outbox dispatch; never a public client endpoint for creating arbitrary notifications or rewards.

Every player route requires verified session, internal account resolution, ownership checks, schema versioning, bounded page/batch sizes and rate limits. Exact routes are proposals, not active URLs.

## 9. Reliability, persistence and observability

Suggested records: notification templates/revisions, account preferences, inbox rows, source-event inbox, delivery outbox, provider attempts, installation-token registry, read receipts and audit events.
- Inbox row plus delivery outbox commits atomically.
- Provider retries use stable delivery IDs; duplicate sends are minimized but external push delivery cannot be guaranteed exactly once.
- Notification failure does not roll back domain transactions.
- Reconciliation detects missing inbox rows, stuck outbox items, repeated failures, invalid tokens and source/recipient mismatch.
- Monitor queue age, dispatch latency, provider errors, dead letters, duplicate suppression, read rates (aggregate only where privacy-approved) and token churn.
- Backups, restore, retention and account deletion must include inbox and token lifecycle consistently.

## 10. Acceptance tests — NOT RUN

- [ ] Unauthenticated, expired and cross-account inbox reads/writes are rejected.
- [ ] Client cannot create a notification, choose recipient, alter source event or attach reward payload.
- [ ] Untrusted issuer, unsupported event, unfinalized source and mismatched recipient are rejected.
- [ ] Duplicate source event creates one logical inbox record; changed payload under same key conflicts.
- [ ] Inbox record and delivery outbox commit atomically; provider outage does not roll back the domain transaction.
- [ ] Retry/dead-letter/replay does not duplicate reward or create unbounded duplicate inbox records.
- [ ] Read/dismiss/batch operations are idempotent and account-scoped.
- [ ] Pagination cursor is opaque, bounded, stable and cannot be reused across accounts.
- [ ] Push payload contains no sensitive wallet, payment, account or personal data.
- [ ] Token refresh, logout, account switch, revocation and invalid-token cleanup work correctly.
- [ ] Deep links require authentication and authorization and cannot claim rewards.
- [ ] Tournament, TopUp, Store, XP and Mission notices appear only after the owning authority confirms status.
- [ ] Mission/achievement notifications cannot credit diamonds; TopUp and tournament diamond provenance/transfer rules remain unchanged.
- [ ] Push permission denial still leaves the in-app inbox usable.
- [ ] Template injection, spoofed names/links, rate limits, privacy, retention, export/deletion and moderation tests pass.
- [ ] Unity compile, Play Mode, Android notification permission/device behavior, backend integration and provider sandbox tests pass before release.

All tests use synthetic accounts and sandbox data. No real-money purchase or live push campaign is required for this gate.

## 11. Open decisions

- Notification categories, mandatory/optional policy and preference defaults.
- Push provider, platform setup, credentials and operational cost.
- Template catalogue, localization, priority, expiry and retention periods.
- Read/dismiss/archive semantics and maximum batch/page sizes.
- Quiet hours, frequency caps, marketing consent and broadcast approval workflow.
- Account deletion/export and legal retention policy.
- Backend provider, schema, worker, monitoring and incident ownership.

Do not invent provider, cost, retention duration, delivery guarantee or product defaults.

## 12. Verified status

- [x] Master Bible, acceptance checklist, profile contract and Gate 1.9 reward boundaries reviewed.
- [x] Notification/inbox, trusted issuer, outbox, push-token, privacy and reward-domain boundaries specified.
- [x] Wallet source restrictions and diamond transfer/provenance rules preserved.
- [ ] Notification database/API, event consumer, dispatcher and provider adapter implemented — not done.
- [ ] Push credentials/platform configuration and token lifecycle implemented — not done.
- [ ] Inbox/preferences UI and deep-link handling implemented — not done.
- [ ] Reward-domain integrations and reconciliation workers implemented — not done.
- [ ] Automated security/replay/outage/privacy tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and provider sandbox tests — not run.

**Gate 2.0 is a notification/inbox/reward-delivery design contract only. No live inbox, push notification, reward service or production deployment is claimed.**

## Addendum — Social notification privacy Gate 2.1

Friend requests, invitations, block/report state and presence changes may emit only approved notification events through the Gate 2.0 trusted event pipeline. Notifications must not reveal a block action, reporter identity, moderation evidence, private presence details or social graph data to unauthorized recipients. A notification click cannot accept an invite, bypass block/privacy checks or grant room access; the server revalidates the invitation and current relationship state. Social actions never create XP, items or diamond credits. See `Docs/FRIENDS_SOCIAL_PRESENCE_BLOCK_REPORT_GATE_2_1.md`. No social notification integration is implemented by this addendum.


## Addendum — Voice invitation and notification privacy Gate 2.3

Voice/party notifications may contain only minimal approved metadata. Never include audio, transcripts, provider credentials, private room tokens, sensitive moderation evidence or reporter identity in push payloads. Tapping a notification cannot auto-join a voice channel, grant microphone permission or bypass fresh session, block/privacy, room membership and server-issued credential checks. Voice recording/transcription is not authorized by notification delivery. See `Docs/VOICE_CHAT_AUDIO_SAFETY_PUSH_TO_TALK_GATE_2_3.md`. No voice notification integration is implemented by this addendum.


## Addendum — Party invitation notification privacy Gate 2.4

Party invite/status notifications may carry only minimal approved metadata. A notification cannot accept an invitation, add a member, join a queue/room or grant chat/voice access. The recipient must open the app and the server must revalidate authenticated account, inviter authority, invitation expiry, block/privacy, capacity, sanctions and current party lifecycle. Do not reveal block/report state or private room credentials in payloads. See `Docs/PARTY_SQUAD_TEAM_INVITATION_LIFECYCLE_GATE_2_4.md`. No party notification integration is implemented by this addendum.


## Addendum — Social Hub inbox presentation Gate 3.6

Social Hub Inbox hanya menampilkan notifikasi canonical dan unread state dari Notification/Inbox Authority. Badge lokal tidak menjadi source of truth; deep link membuka ulang app dan melakukan reauthorization. Notifikasi party tidak menerima invitation, menambahkan anggota, join queue/room, atau memberikan chat/voice access. Payload tetap minimal dan tidak berisi private room code, block/report state atau konten privat. Lihat `Docs/SOCIAL_HUB_FRIENDS_SEARCH_UI_INVITATION_CENTER_GATE_3_6.md`. Tidak ada Inbox UI integration yang diimplementasikan.


## Addendum — Moderation notification privacy Gate 3.7

Safety/report/appeal notifications hanya menyampaikan status aman kepada pemilik case atau akun yang terdampak sesuai policy. Jangan pernah mengungkap reporter identity, evidence, moderator, block reason, detection method atau chat/voice content. Notification hanya informatif; tidak mengubah block, case, sanction atau appeal. Deep link wajib reauthorize. Lihat `Docs/PLAYER_SAFETY_BLOCK_REPORT_MODERATION_APPEAL_GATE_3_7.md`. Tidak ada notification integration yang diimplementasikan.


## Addendum — Support ticket notification privacy Gate 3.8

Ticket notifications hanya memberi status aman kepada pemilik ticket; tidak memuat purchase token, recovery secret, private evidence, internal note, fraud signal atau data pemain lain. Deep link harus reauthorize session dan ticket ownership. Notification tidak mengubah ticket, account, wallet, store, tournament atau moderation state. Lihat `Docs/PLAYER_SUPPORT_CUSTOMER_SERVICE_ACCOUNT_APPEALS_DISPUTE_RESOLUTION_GATE_3_8.md`. Tidak ada support notification runtime.


## Addendum — Engagement notification boundary Gate 3.9

Daily/weekly mission reminders and completion notices are informational only. Notification/push/deep link cannot create check-in, progress, assignment, claim, XP, item entitlement or diamond credit. Opening a deep link must reauthorize and fetch current server mission state. Payload remains minimal and respects notification preferences; no manipulative pressure, private match data or sensitive account details. Reward delivery remains with Progression/Store/Inventory/Wallet authorities. Lihat `Docs/PLAYER_RETENTION_DAILY_LOGIN_DAILY_WEEKLY_MISSIONS_ENGAGEMENT_GATE_3_9.md`. Tidak ada notification runtime integration.


## Addendum — Tournament event notices and participant coordination Gate 5.10

Tournament official notices are sourced from committed Tournament/Tournament Season Authority transitions and delivered through Gate 2.0 durable inbox/outbox. Delivery is idempotent per recipient and notice/source revision; push remains best-effort and must not contain sensitive dispute, account, payment or anti-cheat data. Read/open/acknowledge is presentation state only and cannot imply participant consent, check-in, lobby admission, dispute action or reward claim. Deep links reauthenticate and reauthorize through the owning domain. Team audience is checked against current event roster revision; notification cannot grant chat/voice membership or mutate tournament state. No worker/provider/UI is implemented.


## Addendum — Mobile inbox privacy and offline behavior Gate 5.12

Inbox cache must be scoped to authenticated account and privacy policy, cleared on logout/account switch, and must not contain session credentials, payment secrets, recovery material or private moderation evidence. Push is only a hint; opening the app fetches authoritative current state. Read state is presentation metadata; offline cache cannot claim delivery, consent, reward or event action. No Android implementation or benchmark is implied.
