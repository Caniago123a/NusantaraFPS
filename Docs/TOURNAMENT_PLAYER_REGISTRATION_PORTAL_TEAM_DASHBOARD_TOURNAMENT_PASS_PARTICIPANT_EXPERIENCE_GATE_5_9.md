# NusantaraFPS — Tournament Player Registration Portal, Team Dashboard, Tournament Pass & Participant Experience Gate 5.9

**Status: player-facing product and integration contract only. No tournament portal, live registration, tournament pass, team dashboard, backend, payment or Unity/Android UI is implemented or claimed.**

## 1. Purpose and scope

Gate 5.9 defines the participant journey from discovering an event through registration, team coordination, check-in, match participation, result review and post-event records. The portal is a player-facing experience and orchestration layer; it does not become an authority for identity, eligibility, roster, match, tournament, wallet, inventory, finance or moderation.

The design prioritizes a compact Android-first experience, clear Bahasa Indonesia, low-bandwidth loading, accessible controls and recoverable progress. No PC requirement is introduced for ordinary participants.

## 2. Authority boundaries

- Tournament Season Authority owns season/series calendar and season-level policy snapshots.
- Tournament Authority owns event publication state, eligibility rules, registration, participant consent, event team roster, captain scope, check-in, schedule, bracket, lobby authorization, dispute and final placement.
- Identity Authority authenticates the account and resolves internal `game_account_id`; public player ID and username are discovery labels, never credentials.
- Social Authority owns friendship, block and social invitation state. Friendship, guild, party or search result does not itself confer event membership.
- Matchmaking/Allocation provisions capacity only after Tournament Authority authorizes the exact event match.
- Match Authority validates and finalizes trusted match results; Dedicated Match Server owns real-time simulation.
- Wallet Authority alone credits/reverses diamonds under approved sources. Inventory and Progression Authorities fulfill their own rewards.
- Finance/Settlement Authority (proposed) owns fiat funding and payout records; it cannot alter tournament outcomes or player diamond balances.
- Notification Authority sends informational notices only. Support and organizers cannot impersonate participant consent or bypass domain authority.

## 3. Participant journey

### 3.1 Discover tournaments

The event directory may show only published, discoverable events and approved public fields:
- event title, format, status and organizer identity;
- registration open/close status and server-time deadline;
- eligibility summary and rule/policy revision;
- team format, roster requirements and whether reserves/substitutions are permitted;
- schedule timezone explicitly named by the event;
- map/arena pool, bracket or series reference when approved;
- prize description only when Gate 5.8 funding and publication prerequisites are satisfied;
- accessibility, device/network requirements and support route.

Draft, private, cancelled, restricted or unapproved events must not leak through search, cache, deep links or public APIs. No invented tournament dates, prize amounts, team limits, fees or eligibility requirements.

### 3.2 Event details and rules acknowledgement

Before joining, show the complete applicable rule revision, eligibility, schedule, privacy notice, code of conduct, dispute path, fees (only if legally/platform approved), prize funding status and cancellation/refund terms. The participant explicitly acknowledges the exact published revision. A material rules change requires a new revision and renewed acknowledgement where policy requires; old consent cannot silently authorize new terms.

### 3.3 Registration and participant consent

Registration is an authenticated, server-authorized operation. The server resolves the account; client-submitted player IDs, screenshots, profile names or device clocks do not prove identity or eligibility.

Every roster slot requires explicit participant acceptance. A captain may invite or request a slot but cannot accept on another player's behalf, access their account or manufacture consent. Invitations remain recipient-bound, expiring, single-use and replay-safe. Registration is idempotent and tied to event and roster revision. Duplicate registration, capacity race, stale revision and eligibility changes must return a safe, explainable state.

### 3.4 Team dashboard

The team dashboard may display:
- event-scoped team identity and current roster revision;
- captain and delegated event-scoped permissions;
- invited, accepted, declined, pending and eligible slot states;
- reserve/substitution requests only where event policy permits;
- check-in readiness and outstanding participant actions;
- schedule, bracket, match lobby status and official notices.

Guild membership, party membership, friends list or a public profile does not automatically create a tournament team. Captain authority is limited to the current event and cannot change results, sanctions, wallet balances, eligibility decisions or locked roster outside the published workflow. Leaving a party or friendship does not silently change a tournament roster.

### 3.5 Tournament Pass

“Tournament Pass” is a participant-facing event credential/status view, not a paid battle pass and not a tradable item by default. It may summarize:
- event registration and acceptance status;
- event rule revision acknowledged;
- check-in status;
- assigned team/roster revision;
- authorized match schedule and lobby instructions;
- participant notices and support/dispute references;
- final participation record after authoritative event finalization.

Possession of a visual pass, QR image, screenshot, local cache or pass identifier is never sufficient admission. Lobby access requires fresh authenticated, short-lived, server-issued authorization bound to account, event, match, roster revision and policy. Offline screenshots cannot check a player in or join a match. QR scanning is not required for launch; if later introduced, it must be signed/short-lived, privacy-minimized and independently verified online.

The term “Pass” must not imply a fee, guaranteed qualification, prize entitlement or premium gameplay advantage. Any paid pass concept requires a separate product, legal, platform and financial review and is not part of this gate.

### 3.6 Check-in and match day

Check-in uses server UTC and event policy; device clock, push notification, screenshot or opening the portal is not proof. Display the authoritative state and any published grace or escalation instructions without inventing deadlines. The portal may request a check-in transition; Tournament Authority validates eligibility, participant consent, roster revision and event state.

A match lobby is entered only through a valid Tournament Authority authorization and Gate 5.2 flow. For standard 5v5, Match Authority must independently lock exactly ten unique human accounts, five GARUDA and five RAJAWALI. No silent bot fill or client-selected faction. If roster, authorization, server allocation or integrity is uncertain, fail closed and show a clear recovery/support path.

### 3.7 Live match and result

The portal may display permission-filtered match state and approved scoreboard projections. It must not accept client-submitted kills, score, winner, completion or match duration as authoritative. A result is final only after Match Authority validates the trusted server event stream and Tournament Authority commits the event/bracket revision. Incomplete, disputed, voided, crashed or integrity-held matches are visibly pending/held, not presented as wins or losses.

### 3.8 Completion, rewards and history

After event finalization, display official placement, participation and award delivery status from the owning authorities. A portal claim button, notification or pass does not create an award. Tournament diamonds use Gate 1.5 and Wallet Authority; item and XP rewards use their respective authorities. No new diamond source is created by Gate 5.9. All existing TopUp and tournament reward diamonds remain transferable with provenance audit; store-spending priority remains undecided.

## 4. Participant states and lifecycle

Suggested read-model states (not independent authority):
- DISCOVERABLE / NOT_DISCOVERABLE;
- REGISTRATION_NOT_OPEN / OPEN / CLOSED;
- ELIGIBILITY_PENDING / ELIGIBLE / INELIGIBLE;
- INVITED / ACCEPTED / DECLINED / EXPIRED;
- REGISTERED / WAITLISTED / WITHDRAWN;
- CHECK_IN_REQUIRED / CHECKED_IN / CHECK_IN_MISSED;
- ROSTER_LOCKED / SUBSTITUTION_PENDING;
- MATCH_SCHEDULED / LOBBY_AUTHORIZED / IN_MATCH;
- RESULT_PENDING / DISPUTED / FINALIZED;
- AWARD_PENDING / AWARDED / NOT_ELIGIBLE.

States are projections of authoritative service responses, not client-editable flags. Exact state machine, waitlist and withdrawal policy remain event-configured and versioned. Do not assume waitlisting, late registration or re-entry exists unless the event policy enables it.

## 5. Android-first UX and reliability

- Use concise Bahasa Indonesia, readable typography and clear primary actions.
- Provide loading, empty, offline, retry, stale-data and permission-denied states.
- Keep critical text/rules accessible without heavy media; lazy-load decorative assets.
- Use cursor pagination and bounded result sizes; do not preload entire season histories.
- Preserve unsent drafts locally only when safe; never treat local drafts as accepted registration.
- Reconcile after reconnect using server revisions; do not replay stale mutations blindly.
- Prevent duplicate taps with request idempotency and visible pending state.
- Deep links must reauthenticate and reauthorize the target event/match; links are navigation, not credentials.
- Support small screens, screen readers, touch targets, reduced motion and low-bandwidth conditions.
- Avoid requiring a QR scanner, push permission or microphone for basic registration.

## 6. Privacy, safety and abuse prevention

Apply Gate 3.4 privacy allowlists, Gate 2.1 block enforcement and Gate 3.7 moderation policy. Do not expose private email, recovery factors, session/device secrets, payment tokens, moderation evidence, anti-cheat signals or private staff notes. Search and event discovery must resist enumeration and scraping. Blocked users must not receive private information through roster/search/portal side channels; exact event-specific conflict handling follows published policy and legal review.

Collect only data required for event eligibility and operations. Any age verification, identity document, tax or payout data requires separate necessity, legal basis, access, retention, deletion and vendor review; this gate does not authorize collecting such data. Do not ask users for passwords, OTP, refresh tokens or payment tokens.

## 7. Fees, sponsorship, ads and pass terminology

Gate 5.8 controls monetization and financial transparency. Gate 5.9 does not activate entry fees, paid passes, ads, sponsor offers, cash prizes or payout. Any event fee must be shown before acknowledgement with approved currency, total price, taxes/fees, refund/cancellation terms and provider flow; hidden fees or surprise charges are prohibited. Google Play Billing must not be assumed suitable for tournament entry fees or prize disbursement. No external payment workaround is authorized by this document.

Ads and sponsor placements must be clearly labeled and cannot interrupt live gameplay, change eligibility, influence seeding/results/MVP or expose participant personal data. No ad reward in diamonds unless Wallet explicitly approves a new source and ledger policy. Avoid targeted advertising to minors and follow applicable consent/platform requirements.

## 8. Proposed API surface — not implemented

- GET `/v1/tournaments`
- GET `/v1/tournaments/{tournament_id}`
- GET `/v1/tournaments/{tournament_id}/rules`
- POST `/v1/tournaments/{tournament_id}/registrations`
- GET `/v1/me/tournaments`
- GET `/v1/me/tournaments/{tournament_id}/participant-view`
- POST `/v1/tournaments/{tournament_id}/invitations`
- POST `/v1/tournaments/{tournament_id}/invitations/{invitation_id}/accept`
- POST `/v1/tournaments/{tournament_id}/invitations/{invitation_id}/decline`
- POST `/v1/tournaments/{tournament_id}/check-in`
- GET `/v1/tournaments/{tournament_id}/team-dashboard`
- GET `/v1/tournaments/{tournament_id}/matches`
- GET `/v1/tournaments/{tournament_id}/matches/{match_id}/participant-status`
- GET `/v1/me/tournament-history`

All routes are proposals. Mutation requests require authenticated principal, event policy/revision, idempotency and server-side eligibility/consent checks. Never accept client-selected account owner, captain authority, roster lock, match winner, award amount or payment status.

## 9. Failure and recovery scenarios

Define safe participant-facing handling for registration capacity race, invitation expiry, revoked eligibility, stale roster revision, captain loss, participant withdrawal, missed check-in, schedule change, event cancellation, network outage, lobby token expiry, server allocation failure, match integrity hold, dispute, award delay and account recovery. The UI must explain what is known, what action is available and which authority owns resolution. It must not promise a result, deadline, refund or award that has not been confirmed.

## 10. Acceptance criteria

1. Event directory exposes only published, discoverable and approved fields.
2. Rules and terms are versioned; participant acknowledgement binds the exact revision.
3. Registration is authenticated, idempotent, race-safe and server-authorized.
4. Each participant explicitly accepts their own event roster slot.
5. Captain permissions are event-scoped and cannot impersonate consent or alter results/rewards.
6. Team dashboard reflects authoritative roster revisions and does not infer guild/party/friendship membership.
7. Tournament Pass is informational; screenshots/QR/local cache never authorize admission.
8. Check-in uses server time and published event policy.
9. Lobby authorization is short-lived and bound to account/event/match/roster revision.
10. Standard 5v5 uses ten unique human accounts, five per faction, without silent bot substitution.
11. Client data cannot finalize match result, bracket, award or wallet transaction.
12. Privacy, block, moderation, anti-enumeration and accessibility policies are enforced.
13. No fee, paid pass, ad reward or sponsor influence is enabled without Gate 5.8 and required approvals.
14. Reconnect, duplicate tap, replay, stale revision, race, deep-link authorization, cancellation and recovery tests pass before release.

## 11. Open decisions

Event directory filters/sort, public event fields, waitlist, withdrawal/re-entry, eligibility criteria, roster size/reserves, captain succession, invitation expiry, registration deadlines, check-in window/grace, participant display privacy, timezone display, event pass branding, optional QR use, accessibility targets, localization beyond Bahasa Indonesia, support operating model, API pagination, retention, provider, SLO, budget, legal review and platform certification remain open. No limits, fees, schedules, reward values, payment provider or launch date are invented.

## 12. Implementation status

Documentation and integration contract only. No participant portal, tournament pass UI, team dashboard, registration backend, check-in service, APIs, payment/ad integration, push integration, Unity scene/prefab, Android build, deployment, end-to-end tests or live tournament operation has been implemented or verified.

## 13. Cross-gate dependencies

- Gate 5.0: qualification and seeding inputs.
- Gate 5.1: event registration, explicit consent, captain authority, roster and check-in.
- Gate 5.2: bracket, schedule, lobby and match flow.
- Gate 5.3: spectator/broadcast access, independent of participant admission.
- Gate 5.4: organizer/referee operations and disputes.
- Gate 5.5: tournament integrity and fraud review.
- Gate 5.6: championship and Hall of Fame publication.
- Gate 5.7: multi-event season and series calendar.
- Gate 5.8: monetization, sponsor, advertising and financial transparency.
- Gates 1.5/1.6/1.8 and 2.6: rewards, inventory, trusted records and match authority.
- Gates 3.0–3.8: identity, profile, discovery, safety and support.



## Addendum — Official event communications Gate 5.10

Gate 5.9 portal may present official announcements and participant inbox references from Gate 5.10, but it does not own message delivery or event state. Notices must be versioned, audience-scoped and sourced from committed Tournament Authority transitions. Read/open/acknowledge cannot accept rules, perform check-in, authorize lobby admission or claim rewards. Push is best-effort; portal/inbox must reconcile current server revision. Team notices follow current event roster revision and Gate 2.2 channel authorization. No communication runtime or UI is implemented.


## Addendum — Tournament onboarding and rules education Gate 5.11

Portal Gate 5.9 may expose a resumable Android-first onboarding/tutorial. It explains account safety, event rules revision, explicit participant slot consent, captain boundaries, check-in, lobby admission, fair play, disputes and reward status. Tutorial completion is educational progress only; it cannot substitute for rules acknowledgement, identity verification, roster acceptance, check-in, match authorization or reward claim. Offline cache cannot perform critical event mutations. No tutorial UI or runtime is implemented.


## Addendum — Mobile portal performance and offline safety Gate 5.12

The portal/team dashboard/Tournament Pass should use compact paginated read models, lazy optional media, accessible responsive layouts and account-scoped revision-aware cache. Cached pass, screenshot, QR or stale roster is never admission proof. Offline mode is read-only; registration, consent, check-in and lobby actions require online server authorization. Mutation timeouts must be reconciled idempotently and must not show false success. Performance budgets require Android benchmark validation; none is claimed.


## Addendum — Participant portal beta and launch Gate 5.14

Tournament portal, team dashboard and Tournament Pass may be enabled by approved stage and cohort only after the exact candidate passes Gate 5.13 and operational/support/privacy readiness. Beta disclosure must distinguish test-only data, disabled rewards/payments and production state. Cached portal/pass/screenshot never grants admission or check-in. No public launch or participant cohort is claimed.
