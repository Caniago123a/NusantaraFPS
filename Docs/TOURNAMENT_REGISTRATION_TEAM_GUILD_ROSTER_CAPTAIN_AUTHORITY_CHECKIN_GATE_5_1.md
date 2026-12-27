# NusantaraFPS — Tournament Registration, Team/Guild Roster Management, Captain Authority & Tournament Check-in Gate 5.1

**Status: tournament registration and roster policy contract only. No live registration service, guild roster integration, captain console, check-in endpoint, tournament backend or event operation is claimed.**

## 1. Purpose and authority

Gate 5.1 defines the participant and team lifecycle after a player becomes eligible under Gate 5.0. Tournament Authority owns event registration, team entries, roster snapshots, captain permissions, reserve lists, check-in and roster lock. Identity Authority resolves authenticated internal account IDs. Guild/Social Authority may provide existing group information only through an authorized integration; guild membership by itself does not register a team. Match Authority consumes only the final locked tournament roster.

Captain is a scoped event role, not account owner, guild owner by default, moderator or tournament administrator. Captain actions cannot alter match results, ratings, wallet balances, account credentials or another player's identity.

## 2. Registration lifecycle

Proposed states: DRAFT → SUBMITTED → VALIDATING → ACCEPTED / WAITLISTED / REJECTED → CHECKED_IN → ROSTER_LOCKED → ACTIVE → COMPLETED / WITHDRAWN / DISQUALIFIED. Exact transitions, deadlines and reopening rules are event-policy controlled. Every state transition is server-authorized, versioned, idempotent and audited.

Registration must bind event ID, published rules/prize-policy revision, qualification record where required, authenticated account/team reference, roster revision, captain reference, submission time and acceptance state. Client-submitted public IDs are lookup/display values only; principal and account ownership are resolved from verified session.

An event must publish eligibility, format, roster composition, reserve/substitution policy, check-in window, withdrawal/waitlist behavior, privacy, dispute path and any fees before registration opens. No fee, roster size, deadline, slot count, minimum rank or age rule is invented here.

## 3. Individual and team entries

Individual events register an eligible player account. Team events register a canonical team/guild entity and an immutable event-specific roster snapshot. Do not infer team membership from friends, party membership, chat group or a matching name. A guild may nominate a captain only if the guild integration proves the authorized role and Tournament Authority accepts the nomination.

Every roster member must authenticate and explicitly accept their event slot and applicable rules. A captain cannot enroll a player silently, impersonate acceptance, transfer qualification or consent on behalf of another account. Duplicate account entries across teams/events are checked against the published policy; no global exclusivity assumption is introduced.

Team name, tag, logo, public roster display and captain contact are subject to Profile/privacy, moderation and event policy. Do not expose private account IDs, contact details, recovery data, session/device information or moderation evidence.

## 4. Captain authority and delegation

Captain permissions are limited to event-scoped operations explicitly enabled by policy: create/submit team entry, invite eligible players, view acceptance status, nominate permitted reserves, request a roster change before lock, withdraw the entry and perform check-in. Captain cannot force-accept an invitation, remove a player from their game account, change another player's privacy, override eligibility, edit qualification/seed, alter bracket/results or issue rewards.

Captain transfer requires authenticated consent by the successor and server-side authorization. If captain becomes unavailable, a published succession or Tournament Support escalation process applies. Guild owner/admin status does not silently grant tournament captain authority. All delegation changes are audited and revisioned.

## 5. Invitations, acceptance and roster revisions

Event roster invitations are recipient-scoped, expiring, single-use and replay-safe. The recipient must authenticate and accept explicitly. A push notification, copied link, party invitation or social friendship is not acceptance. Block/privacy policy and account eligibility are rechecked at invite and acceptance time.

Roster changes before lock require current captain authority, member consent, eligibility validation, event policy and a new roster revision. After lock, changes are disabled except for explicitly published reserve/substitution/exception workflows approved by Tournament Authority. No silent replacement is permitted.

## 6. Main roster, reserves and substitutions

Event policy must define whether reserves exist, how many, eligibility, consent, check-in, activation trigger, substitution cutoff, per-match limits and whether a replaced player can return. This gate does not invent reserve count or roster size.

Substitution is an audited Tournament Authority transition from one roster revision to another. It must preserve the previous roster, reason, approver, evidence reference, effective match/round boundary and eligibility check. A captain request alone does not make the change effective.

Where standard competitive 5v5 applies, each match still requires exactly 10 unique human players with five GARUDA and five RAJAWALI. Event team roster size may differ from active match lineup only under a published tournament ruleset; no bot may silently fill a competitive slot.

## 7. Check-in lifecycle

Check-in is a time-bounded confirmation that an accepted player/team remains available for the scheduled event stage. Tournament Authority owns server UTC time and state. Client clock, notification delivery, screenshot or captain chat message is not authoritative check-in.

Define event-level and participant-level check-in separately where needed. Team check-in cannot falsely mark every member present unless policy explicitly defines a team captain attestation and its accountability. Individual presence should be confirmed by the account holder through an authenticated action.

Late, missed, duplicate and interrupted check-in states require published rules: grace period, waitlist promotion, withdrawal, forfeiture, support escalation and outage exception. Do not invent duration or penalty. A platform outage or server failure must be distinguishable from deliberate no-show.

## 8. Roster lock and downstream handoff

At roster lock, Tournament Authority freezes event entry, captain, active roster, reserve list, qualification references, team identity, eligibility decisions, ruleset revision and check-in outcomes into an immutable snapshot. The snapshot receives a unique ID/revision and integrity metadata.

Matchmaking/Match Authority receives only the authorized match lineup and event context. It independently validates unique authenticated accounts, event/round assignment, faction split, eligibility and roster revision before allocating/starting a match. A stale UI or client cache cannot override the locked snapshot.

Gate 5.0 seeding/bracket state remains owned by Tournament Authority. Gate 1.5 reward settlement only follows trusted finalized match results and final tournament lifecycle; registration/check-in never creates a prize entitlement.

## 9. Withdrawal, removal, disqualification and appeals

Voluntary withdrawal requires authenticated actor and explicit confirmation. Captain may request team withdrawal only within published authority; member removal from a roster requires event policy and cannot revoke the player's game account or guild membership. Disqualification requires authorized Tournament Authority decision, reason, evidence, audit and appeal path. Risk signals or a single report are not proof.

Support can create and route cases but cannot change roster, check-in, qualification, bracket, match result or award. Moderation decisions remain with Moderation Authority; tournament eligibility effects must follow published policy and due process.

## 10. Security, privacy and reliability

Use server-derived identity, object-level authorization, idempotency keys, optimistic revision checks, rate limits, anti-replay tokens, audit events and atomic roster transitions. Prevent duplicate registrations, invitation replay, captain privilege escalation, stale roster writes, account enumeration, slot racing and unauthorized team takeover.

Private roster data is visible only to authorized event participants and staff. Public display follows profile privacy and event disclosure. Never expose internal account IDs, provider subjects, session tokens, contact details or hidden moderation state. Check-in telemetry must be minimal and must not infer intent from device model, battery, network type or a single lost heartbeat.

Outage handling must preserve registration and roster state. Retries are idempotent; uncertain operations are reconciled from server state. No client-side offline action may silently create an accepted entry or locked roster.

## 11. Proposed API surface — not implemented

- GET /v1/tournaments/{tournament_id}/registration
- POST /v1/tournaments/{tournament_id}/registrations
- POST /v1/tournaments/{tournament_id}/registrations/{registration_ref}/accept
- POST /v1/tournaments/{tournament_id}/registrations/{registration_ref}/withdraw
- GET /v1/tournaments/{tournament_id}/teams/{team_ref}/roster
- POST /v1/tournaments/{tournament_id}/teams/{team_ref}/invitations
- POST /v1/tournaments/{tournament_id}/invitations/{invitation_ref}/accept
- POST /v1/tournaments/{tournament_id}/teams/{team_ref}/roster-change-requests
- POST /v1/tournaments/{tournament_id}/check-in
- GET /v1/tournaments/{tournament_id}/check-in-status

Privileged roster lock, substitution approval, captain transfer override, disqualification and event-state mutation remain Tournament Authority workflows, not public client endpoints.

## 12. Acceptance criteria

1. Registration requires verified session and server-resolved account/team identity.
2. Published event policy revision is bound to every entry.
3. Individual and team registration cannot be confused.
4. Every member explicitly accepts their slot; captain cannot impersonate consent.
5. Captain permissions are event-scoped and least-privilege.
6. Invitations are recipient-bound, expiring, single-use and replay-safe.
7. Roster changes create new revisions and preserve history.
8. Reserve/substitution behavior follows published policy and cannot silently replace a locked player.
9. Check-in uses server time and handles outage/late states under explicit policy.
10. Roster lock produces immutable snapshot consumed by Match Authority.
11. Standard 5v5 lineup remains 10 unique humans, 5 GARUDA and 5 RAJAWALI.
12. Support, guild admins and clients cannot edit tournament results or rewards.
13. Privacy, block, moderation, appeal and audit controls are enforced.
14. Duplicate, concurrent, replay, stale revision, timeout, outage and recovery tests pass before release.

## 13. Open decisions

Event types, individual/team availability, guild integration provider, team ownership model, roster sizes, captain succession, reserve count, invitation expiry, roster lock deadline, check-in window/grace, substitution limits, duplicate participation policy, waitlist rules, no-show/forfeit policy, withdrawal/refund rules, public roster privacy, appeal windows, staffing, regional operations, retention, costs and legal/platform review remain open. No numeric values or fees are invented.

## 14. Implementation status

This gate is documentation and integration contract only. No registration API, guild service integration, captain dashboard, invitation worker, roster database, check-in service, event operations console, payment flow, deployment, Unity UI, Android test or live tournament operation has been implemented or verified.

## Addendum — Bracket, schedule and match flow Gate 5.2

Gate 5.2 takes the locked roster snapshot and event ruleset from Gate 5.1. Tournament Authority owns bracket, schedule, arena, lobby, readiness and advancement. Match Authority alone supplies trusted finalized result. No bracket progression can be triggered by captain, client or lobby host. See `Docs/TOURNAMENT_BRACKET_MATCH_SCHEDULING_ARENA_ASSIGNMENT_LOBBY_MATCH_FLOW_GATE_5_2.md`.


## Addendum — Roster and captain administration Gate 5.4

Organizer tools may review registration, consent, roster revision, check-in and substitution requests but cannot impersonate participant acceptance or silently modify a locked roster. Any permitted post-lock change must use the Gate 5.1 event-scoped, published, audited substitution workflow. Captain role is not a platform admin role.


## Addendum — Series membership and event roster continuity Gate 5.7

Series eligibility is separate from guild, party, friendship or captain status. Team/individual series mode and roster continuity rules must be explicitly published. Event participant acceptance and locked roster remain Gate 5.1 Tournament Authority responsibilities; series membership cannot impersonate consent or modify locked rosters.


## Addendum — Participant education Gate 5.11

Onboarding must teach event-scoped captain permissions, explicit per-player slot acceptance, roster revisions, server-time check-in and authorized substitution workflow. Tutorial progress cannot act as consent or mutate roster/check-in. Captain cannot accept a slot for another participant or override Tournament Authority. No roster rules or limits are changed by the tutorial.
