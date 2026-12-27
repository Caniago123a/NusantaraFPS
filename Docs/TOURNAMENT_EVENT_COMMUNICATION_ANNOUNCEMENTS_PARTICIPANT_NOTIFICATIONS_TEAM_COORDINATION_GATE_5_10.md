# NusantaraFPS — Tournament Event Communication, Announcements, Participant Notifications & Team Coordination Gate 5.10

**Status: communication and integration contract only. No live tournament announcement service, team chat, notification provider, push campaign or Unity/Android UI is implemented or claimed.**

## 1. Purpose

Gate 5.10 defines how tournament information reaches participants from event discovery through registration, check-in, match day, dispute handling, finalization and archive. It coordinates Gate 5.9 participant portal with Gate 2.0 inbox/notification delivery, Gate 2.1 social safety, Gate 2.2 chat moderation, Gate 2.3 voice safety and Gate 5.4 organizer operations.

Communication is informational and must never become an authority for registration, participant consent, check-in, roster, match admission, result, sanction, award or payment.

## 2. Authority boundaries

- Tournament Season Authority owns season/series calendar announcements and season policy revisions.
- Tournament Authority owns event state, official event notices, schedule revisions, participant/roster state, check-in, match notices and final tournament status.
- Match Authority owns trusted match result finalization; Dedicated Match Server owns simulation.
- Notification Authority owns durable inbox/outbox and push delivery. It cannot mutate tournament or game assets.
- Chat Authority owns message transport, channel membership and moderation integration under Gate 2.2.
- Voice Authority owns voice channel credentials and push-to-talk safety under Gate 2.3.
- Social Authority owns friendship, block, privacy and social relationship state under Gate 2.1.
- Moderation Authority owns reports, sanctions and appeals.
- Identity Authority authenticates the sender and recipient; public player ID is not authentication.
- Support Authority owns support cases, not tournament outcomes.
- Wallet, Inventory, Progression and Finance Authorities retain their separate reward and financial responsibilities.

No organizer, captain, referee, participant, notification payload or chat message may bypass these authorities.

## 3. Communication surfaces

### 3.1 Official event announcement feed

A read-only, versioned event feed may publish:
- event publication, registration opening/closing and approved rule revision;
- schedule, arena/map or lobby instruction changes;
- check-in instructions and event-state changes;
- match hold, reschedule, remake or cancellation notices after authorized Tournament Authority action;
- dispute process/status notices safe for the affected participant;
- finalization, placement and award-delivery status from owning authorities.

Every official notice carries an immutable notice ID, event reference, source authority, policy/bracket/roster revision where relevant, server timestamp, locale, visibility scope, severity/category, expiry/archive policy and safe deep-link target. Edits create a new revision or superseding notice; do not silently rewrite a notice already delivered. A notice cannot itself change event state.

### 3.2 Participant inbox

Private participant messages are delivered through Gate 2.0 durable inbox/outbox. Each message is scoped to the authenticated recipient and carries minimal data: notice reference, category, safe summary, timestamp, read state and authorized deep link. Sensitive evidence, reporter identity, payment secrets, private account data and anti-cheat telemetry are excluded.

Read/unread state is presentation metadata only. Opening, dismissing, acknowledging receipt or deleting a notification does not equal accepting rules, checking in, joining a lobby, accepting an invitation or filing/withdrawing a dispute.

### 3.3 Push notifications

Push is best-effort delivery, not the source of truth. Payloads should be minimal and privacy-safe; fetch current content only after authentication and authorization. Never include passwords, OTP, session credentials, payment tokens, private dispute evidence or sensitive roster details in push payloads.

Push permission denial, provider outage, disabled notifications or token expiry must not block registration, check-in, match participation or access to the in-app inbox. Token registration/revocation follows Gate 2.0 lifecycle. Repeated sends are deduplicated by stable event/notice/recipient key and provider delivery IDs.

### 3.4 Team coordination

Candidate team coordination surfaces:
- event-scoped roster status and participant task checklist;
- official team notices to accepted roster members;
- schedule reminders and match readiness guidance;
- links to permitted party/team chat channels under Gate 2.2;
- support and dispute entry points.

Team announcements are not a substitute for authenticated chat membership. The event roster and current locked roster revision determine any tournament team channel membership. Party, guild, friendship or captain-created group does not independently grant tournament channel access. Captain permissions remain event-scoped and cannot impersonate participant consent or force check-in.

### 3.5 Chat and voice links

Gate 5.10 may display a link or entry point to a separately authorized chat/voice channel. It does not create chat membership or voice credentials. Gate 2.2 revalidates sender, channel membership, block/privacy and moderation for every operation. Gate 2.3 issues short-lived channel-scoped voice credentials and enforces push-to-talk stop behavior on release, focus loss, app background, disconnect, channel exit and match end.

Text chat launch order, DM availability, event channel retention and voice channel policy remain subject to their own gates. Voice recording/transcription stays off by default pending explicit consent and legal/privacy approval.

## 4. Audience, authorization and privacy

Each notice must declare an audience class, for example public event followers, registered participants, accepted roster members, a specific participant, assigned staff or authorized reviewers. Server-side policy determines membership at delivery and at read time. Do not trust client-supplied event IDs, public IDs, group names or role claims.

- Public notices contain only approved event information.
- Participant notices are visible only to the intended authenticated account(s).
- Team notices are bound to the current event roster revision and appropriate participant state.
- Staff-only notices require event-scoped staff role and must not leak to participants.
- Dispute and moderation communications are case-scoped and disclose only information needed by the recipient.
- Block/privacy rules apply to social communication; tournament-required official notices may follow a separately reviewed event/legal policy, but must not expose block status or private social data.
- Do not reveal reporter identity, private evidence, anti-cheat signal, staff notes, account recovery data or another player's contact information.

No contact import, bulk unsolicited messaging or cross-event marketing opt-in is assumed.

## 5. Notice lifecycle and delivery semantics

Proposed notice lifecycle:
1. Owning authority commits an event/policy transition.
2. A transactional outbox event is written atomically with that transition where supported.
3. Notification Authority validates schema, audience, source revision and recipient eligibility.
4. Durable inbox entries are created idempotently per recipient.
5. Push delivery is attempted asynchronously and may retry.
6. Client fetches current authorized notice; read state is updated separately.
7. Corrections create superseding notices; original provenance remains auditable.
8. Expiry/archive follows approved retention policy.

A notification cannot be emitted as official confirmation before the source transition commits. Delivery may be delayed, duplicated or fail; the inbox must reconcile using stable IDs and source revisions. Do not claim push delivery guarantees or exact delivery times.

## 6. Event triggers and message content

Candidate triggers include:
- event published, registration open/closing/closed;
- invitation received/accepted/declined/expired;
- rules revision requiring renewed acknowledgement;
- roster slot accepted, roster revision changed, substitution request decision;
- check-in opens, check-in status changed, grace/escalation notice under published policy;
- schedule/arena/map/lobby instruction revision;
- match authorization available, match delayed/held/rescheduled/cancelled;
- dispute case status or decision/appeal update;
- match result pending/finalized/voided after authoritative decision;
- bracket advancement and championship finalization;
- award issuance status and support case response.

Each message must be factual, localized, concise and tied to an authoritative source reference. Avoid speculative language such as “you have won” before finalization. Avoid exposing another participant's eligibility, sanction, private dispute or payment status.

No reminder frequency, send time, quiet hours, expiry, escalation deadline or delivery SLA is fixed by this gate; these require product-owner approval and privacy/platform review.

## 7. Abuse prevention and content safety

- Rate-limit organizer broadcasts and participant-generated reports/messages.
- Prevent notification flooding, duplicate sends, malicious deep links, spoofed sender labels and cross-event IDOR.
- Sanitize and render untrusted text safely; prohibit executable markup or arbitrary external redirects.
- Apply Gate 2.2 text moderation and report workflows to chat content; official announcements use approved templates and authorized publisher roles.
- Automated abuse signals are triage signals, not proof for permanent sanctions.
- Keep staff actions individually attributed, scoped, revocable and audited.
- Do not allow sponsor/advertiser to send direct participant messages or access personal data absent separately approved consent and legal basis.
- No targeted ad messaging to minors; no ad or sponsor content may influence competition, result, roster or MVP.
- Do not send diamonds, XP, item grants or rewards through a notification payload.

## 8. Deep links and action safety

Deep links are navigation hints only. On open, client reauthenticates as needed and server rechecks recipient, event state, policy revision, block/privacy, roster membership and action eligibility. A deep link cannot:
- accept rules or roster invitation automatically;
- perform check-in or mark readiness;
- join a match without current lobby authorization;
- change captain, roster or substitution;
- finalize match result or dispute;
- claim or credit reward;
- complete payment or payout.

Any action must use the owning domain's authenticated, idempotent API and explicit user interaction.

## 9. Accessibility, Android and low-bandwidth behavior

- Bahasa Indonesia as baseline, with locale metadata for future translations.
- Clear distinction between official notice, team message, system notification and user-generated chat.
- Text-first content, bounded payloads, pagination and lazy loading.
- Accessible contrast, scalable text, screen-reader labels and adequate touch targets.
- Offline view may show cached notices marked with their last server revision/time; no offline mutation is authoritative.
- On reconnect, fetch current revisions and mark superseded notices clearly.
- Notification denial or disabled push must leave in-app event feed and inbox accessible.
- Do not require microphone, camera, contact access or push permission for core tournament participation.

## 10. Proposed API surface — not implemented

- GET `/v1/tournaments/{tournament_id}/announcements`
- GET `/v1/me/tournament-inbox`
- GET `/v1/me/tournament-inbox/{notice_id}`
- POST `/v1/me/tournament-inbox/{notice_id}/read`
- GET `/v1/tournaments/{tournament_id}/team-notices`
- POST `/v1/admin/tournaments/{tournament_id}/announcements`
- POST `/v1/admin/tournaments/{tournament_id}/announcements/{notice_id}/supersede`
- GET `/v1/me/notification-preferences`
- PUT `/v1/me/notification-preferences`

All routes are proposals. Public and participant read endpoints enforce audience policy server-side. Admin mutation requires Gate 5.4 event-scoped role, approved template, current revision, audit and idempotency. Preference endpoints cannot disable critical in-app safety/account notices where legally required; exact categories remain open.

## 11. Acceptance criteria

1. Official notices originate only from the owning authority and committed source revision.
2. Notices are immutable/versioned; corrections supersede without erasing provenance.
3. Inbox delivery is durable, recipient-scoped, idempotent and reconciled through outbox.
4. Push is best-effort and contains no sensitive secrets or private evidence.
5. Push denial/outage does not block core tournament participation.
6. Audience is checked server-side at delivery and read time.
7. Team notices use current event roster revision; party/friendship/guild does not grant membership.
8. Chat/voice access is independently authorized by Gate 2.2/2.3.
9. Read/acknowledge/open does not imply consent, check-in, admission or reward claim.
10. Deep links reauthenticate and reauthorize; they never perform privileged actions automatically.
11. No notification or chat payload can create reward, change wallet, roster, bracket or result.
12. Reports, blocks, privacy, moderation and appeal boundaries are preserved.
13. Spam, replay, duplicate outbox, stale revision, revoked membership, IDOR, malicious link, provider outage and reconnect tests pass before release.
14. Android accessibility, localization, low-bandwidth and offline-cache behavior are validated before release.

## 12. Open decisions

Official publisher roles, event notice categories, audience policy, mandatory notices, preference granularity, quiet hours, reminder frequency, localization, retention, inbox pagination, push provider, delivery metrics, team channel launch order, chat retention, report workflow, legal basis, minors policy, sponsor content categories, accessibility targets, SLO, cost and support coverage remain open. No provider, SLA, numerical threshold, reminder schedule or marketing consent is invented.

## 13. Implementation status

Documentation and integration contract only. No announcement service, notification worker, push provider, team chat, inbox UI, API, admin console, Unity scene/prefab, Android build, end-to-end test, deployment or live tournament communication is implemented or verified.

## 14. Cross-gate dependencies

- Gate 2.0: durable inbox/outbox and push-token lifecycle.
- Gate 2.1: friendship, block, privacy and social authority.
- Gate 2.2: text chat, channel membership and moderation.
- Gate 2.3: voice channel credentials and push-to-talk safety.
- Gate 3.4–3.8: profile privacy, discovery, safety, support and appeals.
- Gate 5.1–5.2: registration, roster, check-in, schedule, lobby and match flow.
- Gate 5.4–5.5: organizer permissions, dispute and integrity review.
- Gate 5.8: sponsor/advertising and financial transparency.
- Gate 5.9: participant portal, team dashboard and Tournament Pass.


## Addendum — Onboarding communication and education Gate 5.11

Gate 5.10 announcements/inbox may link to versioned onboarding lessons and current event rule revisions. Notifications only remind; opening a lesson or push does not acknowledge rules, accept roster slot, check in, enter lobby or claim reward. If rules or safety content changes, the portal fetches the authoritative revision and clearly distinguishes educational completion from formal Tournament Authority acknowledgement. No new notification or tutorial runtime is implied.


## Addendum — Mobile communication and low-bandwidth behavior Gate 5.12

Announcements/inbox should be text-first, paginated, revision-aware and privacy-scoped. Push remains best-effort; disabling push does not block tournament participation. Cached notices are visibly stale and deep links reauthorize. Avoid aggressive polling, autoplay and large media downloads. No performance or accessibility validation is claimed.


## Addendum — Official launch communication Gate 5.14

Launch and beta announcements must be authorized, versioned and factual. Clearly state scope, exclusions, supported Android/device limitations, feedback/privacy choices and official support route. Push remains best-effort; in-app status is authoritative. Do not promise launch dates, uptime, prizes, support response times or refunds without approved evidence. A notice cannot change cohort access, event registration, check-in or rewards.


## Addendum — Live event and community communications Gate 5.15

Event status and post-event notices must be authorized, factual, versioned and audience-scoped. Push remains best-effort; the authenticated inbox/status is authoritative. Public community summaries must not expose private player, anti-cheat, moderation or security data. Notices cannot mutate registration, check-in, roster, bracket, result or rewards.
