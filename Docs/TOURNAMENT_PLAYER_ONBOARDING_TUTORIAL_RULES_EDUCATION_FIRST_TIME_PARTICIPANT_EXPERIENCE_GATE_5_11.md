# NusantaraFPS — Tournament Player Onboarding, Tutorial, Rules Education & First-Time Participant Experience Gate 5.11

**Status: product, education and integration contract only. No tutorial flow, onboarding UI, event academy, assessment engine or Unity/Android implementation is claimed.**

## 1. Purpose

Gate 5.11 defines a clear, accessible first-time participant journey so players understand tournament rules, account safety, event registration, roster consent, captain boundaries, check-in, match-day conduct, disputes and reward delivery before entering a tournament. It extends Gate 5.9 participant portal and Gate 5.10 event communication without replacing any authoritative service.

The onboarding must teach what players need to do, what they must never share, where official status comes from, and how to seek help. It must not become a hidden eligibility test or introduce unapproved fees, rewards, ranking rules or gameplay requirements.

## 2. Learning principles

- Android-first, Bahasa Indonesia baseline, short lessons, clear illustrations/text and resumable progress.
- Teach the action and its reason; distinguish tutorial completion from legal consent or event eligibility.
- Use event-specific policy revision and server-provided facts; never hardcode changing dates, fees, roster limits, maps or prize amounts.
- Make critical safety guidance available at any time, not only during onboarding.
- Allow accessibility accommodations: scalable text, screen reader labels, adequate touch targets, reduced motion and low-bandwidth text mode.
- Do not require microphone, camera, contact access, push permission or paid purchase to complete basic education.
- Do not penalize a player for skipping optional learning content unless a separately approved event rule requires an explicit knowledge acknowledgement.

## 3. Authority boundaries

- Identity Authority authenticates account and manages recovery; tutorial completion is not identity proof.
- Tournament Authority owns eligibility, rules revision, participant consent, roster, captain scope, check-in, match authorization, disputes and event finalization.
- Match Authority owns trusted match result finalization; Dedicated Match Server owns simulation.
- Moderation Authority owns sanctions, reports and appeals.
- Notification Authority sends informational reminders only.
- Support Authority routes cases but cannot change identity ownership, roster, match result, wallet or sanction.
- Wallet, Inventory and Progression Authorities own their respective balances, items and XP.
- The onboarding client only displays content and submits explicit acknowledgements/progress events to the correct service.

## 4. Onboarding stages

### Stage A — Welcome and tournament basics

Explain the difference between casual match, ranked playlist, private room, campaign and tournament. A tournament is an event with its own published rules, registration window, roster policy, schedule, bracket and finalization process. A player's XP tier, MMR, leaderboard rank, friend list or party membership does not automatically qualify them or register a team.

### Stage B — Account and device safety

Teach players to:
- use their own authenticated account and protect recovery options;
- never share passwords, OTP, refresh tokens, payment tokens or recovery secrets with captains, organizers, support or other players;
- avoid unofficial APKs, account trading, suspicious links and impersonated staff;
- use official in-app event links and verify the event identity;
- report suspected account compromise through the official support path.

Public Player ID and username are discovery labels, not proof of account ownership. A screenshot of a profile or Tournament Pass cannot prove identity.

### Stage C — Read event rules and eligibility

Before registration, the portal displays the current event rules, eligibility summary, schedule/timezone, roster format, allowed substitutions, check-in process, conduct standards, dispute path, prize/funding status and any approved fees/refund terms. The participant acknowledges the exact rules revision through an explicit server-authorized action. Tutorial completion or viewing a screen is not acknowledgement.

If material rules change, show the new revision and required re-acknowledgement policy. Never imply old consent automatically accepts new conditions.

### Stage D — Registration and team roster

Explain:
- the player registers through authenticated account;
- every roster slot belongs to the player who explicitly accepts it;
- captain may invite/manage only event-scoped permitted actions;
- captain cannot accept for another player, take over accounts, change results or override sanctions;
- guild, party, friendship or social search does not automatically create tournament registration;
- roster changes and substitutions follow event policy and create revisions.

Show clear states such as invitation pending, accepted, declined, expired, registered, eligibility pending, waitlisted (only if event policy supports it), and roster locked. Do not invent waitlist or withdrawal availability.

### Stage E — Check-in and schedule readiness

Teach that check-in uses server time and the published event policy. Device clock, screenshot, opening push notification or being online in lobby is not proof of check-in. The player should check the official portal for current status, schedule timezone, instructions and any authorized changes.

Push notifications are best-effort. If push is disabled or delayed, the in-app portal/inbox remains the authoritative place to refresh current information. No reminder deadline or grace period is invented by tutorial.

### Stage F — Match lobby and competitive conduct

Explain that:
- admission requires current server-issued authorization tied to the player, event, match and roster revision;
- room code, Tournament Pass image, QR screenshot or friend invite alone is not admission;
- standard 5v5 requires ten unique human accounts, five GARUDA and five RAJAWALI; no silent bot substitution;
- follow the published map/arena, readiness and conduct rules;
- do not exploit bugs, use unauthorized software, collude, share accounts or manipulate match outcomes;
- disconnects, AFK decisions, match holds and results are evaluated by authoritative systems, not by chat accusations or client claims.

Do not publish anti-cheat detection thresholds, hidden signals or techniques that enable evasion.

### Stage G — Results, disputes and rewards

Teach the difference between result pending, disputed/held, finalized and voided. A win screen, screenshot, streamer broadcast, chat claim or notification does not replace Match Authority finalization and Tournament Authority bracket commit.

Explain how to open a dispute/support case within the event's published process, what evidence is appropriate, and that false or abusive reports may be moderated under published rules. Do not promise a decision time or outcome.

Rewards are shown only after the owning authority confirms issuance. Tournament diamonds use Gate 1.5 Wallet Authority; items and XP use their owning authorities. Tutorial completion does not grant diamonds, XP, items, MMR, leaderboard points or qualification.

## 5. Knowledge checks and acknowledgements

Optional comprehension checks may reinforce:
- official status comes from authenticated portal/server state;
- each player accepts their own roster slot;
- captain cannot impersonate consent;
- push notification and screenshot are not check-in/admission proof;
- never share account secrets;
- result is final only after authoritative finalization;
- reports and disputes use official channels.

Knowledge check answers are educational feedback, not proof of identity, consent, eligibility or anti-cheat status. Do not use hidden scoring, psychological profiling or punitive failure. Any mandatory acknowledgement must be an explicit, separately versioned server action with clear text and event context.

## 6. Tutorial progress and data minimization

Suggested progress states: NOT_STARTED, IN_PROGRESS, COMPLETED, SKIPPED_OPTIONAL, CONTENT_UPDATED, ACKNOWLEDGEMENT_REQUIRED. These are UI/read-model states. Server may store completion timestamp, content version, locale and account reference only when necessary. Do not collect biometric data, contacts, microphone recordings, device fingerprint, precise location or sensitive personal data for tutorial progress.

Tutorial completion is not a tournament credential. Reopening, resetting or changing device must not alter eligibility or authoritative event records. Content revisions can invalidate old educational completion where material safety guidance changes, but cannot silently revoke a previously valid legal consent; event acknowledgement follows Tournament Authority policy.

## 7. Android UX and offline behavior

- Keep lessons short and navigable with progress indicator and clear back/continue controls.
- Provide text-first and low-data mode; optional media is lazy-loaded.
- Cache only non-sensitive educational content with version and last-updated metadata.
- Mark cached content as possibly outdated; require online refresh before critical rules acknowledgement or event action.
- Tutorial may resume offline, but no registration, check-in, consent, lobby admission, dispute or reward action is completed offline.
- Handle app interruption, backgrounding, network loss and account switch without confusing progress between accounts.
- Do not require push, camera, microphone or QR scan for basic onboarding.

## 8. Content governance and localization

Every lesson and event-specific rule display must carry content owner, version, locale, publication status and effective timestamp. Global education content is reviewed by product/safety owners; event-specific rules are published and versioned by Tournament Authority. Translations must preserve legal meaning and be reviewed before publication. Do not let sponsor or advertiser edit safety, eligibility, anti-cheat or dispute content.

If a conflict exists between tutorial summary and official event rules, the official current event rules govern; surface the conflict and block misleading guidance until corrected. Do not silently rewrite archived content.

## 9. Accessibility and inclusion

Support adjustable text, clear contrast, screen-reader semantics, keyboard/controller alternatives where applicable, reduced motion and simple language. Avoid color-only status indicators. Provide a clear route to support for accessibility barriers without requiring public disclosure of a diagnosis. Do not collect health details as tutorial data.

## 10. Proposed API surface — not implemented

- GET `/v1/tournament-onboarding/content?locale=...`
- GET `/v1/me/tournament-onboarding`
- PUT `/v1/me/tournament-onboarding/progress`
- GET `/v1/tournaments/{tournament_id}/participant-education`
- POST `/v1/tournaments/{tournament_id}/rules-acknowledgements`

All endpoints are proposals. Server derives authenticated account; progress writes are idempotent and version-bound. Rules acknowledgement is a distinct Tournament Authority operation, not a tutorial-progress update. Never accept client-submitted identity, eligibility, roster acceptance, check-in, match result or reward state.

## 11. Acceptance criteria

1. New participant can understand event lifecycle without confusing casual/ranked/private/tournament modes.
2. Account-safety lesson clearly forbids sharing credentials and explains public ID limitations.
3. Current event rules and revision are visible before registration.
4. Tutorial completion cannot substitute for explicit rules acknowledgement or participant consent.
5. Each participant must accept their own roster slot.
6. Captain scope and limitations are explained accurately.
7. Check-in and admission are clearly server-authoritative; screenshots and notifications are not proof.
8. Standard 5v5 rules are explained without permitting bot substitution.
9. Anti-cheat education avoids revealing evasion-sensitive detection details.
10. Pending/disputed/finalized results and dispute path are clearly distinguished.
11. Tutorial cannot grant rewards, XP, rank, MMR, qualification or event access.
12. Progress data is minimized, versioned and isolated per authenticated account.
13. Offline cache cannot perform critical tournament mutations.
14. Accessibility, localization, content-version, app-interruption and account-switch tests pass before release.

## 12. Open decisions

Mandatory vs optional lesson list, content length, visual assets, localization roadmap, age-appropriate wording, event-specific acknowledgement requirements, knowledge-check use, tutorial reset behavior, content retention, accessibility acceptance targets, support escalation, analytics consent, API pagination, provider, SLO and budget remain open. No completion threshold, deadline, fee, roster limit, reward or launch date is invented.

## 13. Implementation status

Documentation and product/integration contract only. No onboarding UI, tutorial assets, content CMS, knowledge-check service, API, event education engine, Unity scene/prefab, Android build, deployment, user study or end-to-end validation is implemented or verified.

## 14. Cross-gate dependencies

- Gate 3.0–3.4: identity, account safety and profile/public ID.
- Gate 3.7–3.8: moderation, appeals and support.
- Gate 2.0–2.3: inbox, social block, chat and voice safety.
- Gate 5.1–5.2: registration, roster, captain, check-in, lobby and match flow.
- Gate 5.4–5.5: organizer/referee authority, disputes and integrity.
- Gate 5.8–5.10: monetization transparency, participant portal and communication.
- Gate 1.5/1.6/1.8 and 2.6: rewards, inventory, trusted stats and match authority.


## Addendum — Mobile UX and accessibility Gate 5.12

Tutorial must follow Android accessibility and low-bandwidth requirements: resumable text-first lessons, scalable text, screen-reader semantics, reduced motion, safe offline cache and clear stale-content indication. Cached lesson progress cannot replace server-authoritative event rules acknowledgement or participant consent. No UI implementation or device validation is implied.
