# NusantaraFPS — Tournament Administration, Organizer Dashboard, Referee Tools, Dispute Review & Event Operations Gate 5.4

**Status: administrative workflow and authority contract only. No live organizer dashboard, referee console, dispute backend, event operations service or production admin tooling is claimed.**

## 1. Purpose and authority boundaries

Gate 5.4 defines secure tournament operations for authorized organizers, referees, reviewers and support staff. The dashboard is an administrative interface, not a domain authority. It orchestrates requests to the owning services and displays permission-filtered state.

- Tournament Authority owns event lifecycle, registration policy, roster revisions, check-in, bracket, schedule, arena assignment, match lobby, dispute workflow and tournament advancement.
- Match Authority owns trusted match validation and finalization.
- Dedicated Match Server owns real-time match simulation.
- Wallet Authority owns diamond ledger and settlement.
- Inventory/Store and Progression Authorities own item and XP grants.
- Identity/Profile Authority owns account identity and profile.
- Moderation Authority owns player sanctions and appeals.
- Support Authority owns support cases, not the underlying game assets or results.
- Notification Authority sends informational notices only.

An admin dashboard cannot bypass these authorities, directly edit domain databases, fabricate match results, change account ownership, credit wallet balances or grant inventory outside the owning service.

## 2. Administrative roles and least privilege

Candidate roles, to be approved per organization/event:
- Event Owner: creates/owns event configuration and delegates scoped roles.
- Tournament Organizer: manages event operations within assigned event scope.
- Referee: reviews match incidents and submits a ruling recommendation or an authorized event disposition where policy permits.
- Dispute Reviewer: handles assigned dispute cases; cannot review own conflict-of-interest case.
- Read-only Auditor: inspects authorized records and audit history without mutation.
- Support Agent: creates/updates support case metadata and routes requests; no direct tournament or economy mutation.
- Platform Security/Operations: handles platform incidents under separate privileged access and audited break-glass procedure.

Role assignment is server-side, scoped to event/environment/action, expires or is reviewed, and is immediately revocable. Public player ID, guild membership, captain status, party membership or possession of a dashboard URL is not an admin credential. No shared admin accounts. High-risk privileges require stronger authentication and periodic review; exact MFA/provider policy remains open.

## 3. Dashboard surfaces

The organizer dashboard may compose these views:
- Event overview: event state, approved policy revision, operational alerts and authorized summary.
- Registration and roster: participant acceptance, captain authorization, roster revision, reserve/substitution requests and check-in.
- Bracket and schedule: bracket revision, match slots, UTC schedule, arena assignment and match state.
- Live operations: server allocation/health status, readiness, match progress and safe spectator/broadcast state.
- Referee queue: assigned incidents, evidence metadata, deadlines under published policy and case state.
- Disputes and appeals: claims, evidence references, reviewer assignment, decision status and appeal path.
- Settlement status: read-only award pipeline status and receipts from Tournament/Wallet Authorities.
- Audit and access: role grants, administrative actions, approvals and export history.
- Event closure: finalization prerequisites, outstanding disputes, award status and archive readiness.

Every view must be permission-filtered. Sensitive moderation evidence, credentials, private account data, anti-cheat detection details and payment secrets are not part of general event dashboards.

## 4. Match operations and referee workflow

Referees may observe permitted match status and submit structured incident reports tied to event, match, bracket revision and trusted server references. A referee's visual observation, chat transcript, screenshot or participant allegation is evidence input, not a substitute for Match Authority's trusted server events.

Possible workflow:
1. Incident reported by participant, referee or automated signal.
2. Tournament Authority creates an immutable case reference and preserves permitted evidence references.
3. Conflict-of-interest and role checks assign an independent reviewer.
4. Reviewer inspects authorized evidence and requests additional information through approved channels.
5. Referee/reviewer records a reasoned recommendation or decision within explicit delegated authority.
6. Tournament Authority applies only policy-permitted disposition, creating a new bracket/match revision where needed.
7. Parties receive a privacy-safe notice and appeal route where applicable.
8. Case closes only after required review/appeal state is resolved.

No referee may alter raw match telemetry, overwrite a finalized Match Authority result, impersonate a player, alter locked roster without the published substitution workflow, or privately promise a winner/reward.

## 5. Disputes, evidence and decisions

Dispute categories may include result mismatch, disconnect/server failure, eligibility/roster, check-in, scheduling, substitution, rule interpretation, prohibited conduct and award delivery. Categories and deadlines must be approved in event rules.

Evidence handling:
- Preserve source provenance, timestamp, event/match/revision association and integrity metadata.
- Prefer authoritative server event references over client screenshots or self-reported score.
- Minimize collection; restrict access by case assignment and role.
- Redact secrets and unrelated personal data.
- Define retention, deletion, export and legal-hold rules before collecting sensitive evidence.
- Do not enable voice recording/transcription by default.
- Automated anti-cheat/fraud signals are leads for review, not proof by themselves.

Decisions must identify applicable rule/policy revision, authorized decision-maker, evidence references, rationale, effective time and appeal state. Corrections append a new decision/revision; never silently rewrite history. Sanctions remain owned by Moderation Authority and require its own proportionality, notice and appeal workflow.

## 6. High-risk actions and dual control

Potentially high-impact actions include event cancellation, forced schedule change, match void/remake disposition, bracket correction, roster override/substitution after lock, disqualification, settlement hold/release request, and emergency spectator/broadcast shutdown.

These actions require:
- explicit published policy and delegated role;
- reason code and human-readable rationale;
- fresh authorization and revision precondition;
- immutable audit record;
- second-person approval for actions designated high risk;
- conflict-of-interest checks;
- notification to affected parties when safe and appropriate;
- idempotent execution and post-action reconciliation.

Dual control is a workflow requirement for selected high-risk operations, not permission to bypass service ownership. Wallet credits/debits, item grants, XP grants, account recovery/ownership, match result finalization and moderation sanctions must still be performed only by their owning authorities. Admin UI must not expose arbitrary SQL, direct balance edit or unrestricted service credentials.

## 7. Tournament settlement and rewards

Dashboard may display eligibility, finalization, issuance and receipt status from Tournament and Wallet/Inventory/Progression Authorities. It cannot decide a prize amount or credit diamonds directly.

Gate 1.5 remains authoritative: tournament rewards require eligible finalized event/standing, closed dispute/correction prerequisites and idempotent Wallet issuance. Support/referee/admin cannot edit wallet balance. Corrections use owning authority's audited compensating workflow.

All TopUp and tournament reward diamonds remain transferable under the current global rule, with provenance preserved for audit. Gate 5.4 does not change diamond source, transferability, spending priority or create new reward types. Paid tournament entry fees remain proposals, not enabled operations.

## 8. Access security, audit and session safety

- Require authenticated staff identities, server-side role resolution and event-scoped authorization on every request.
- Use short-lived sessions, step-up verification for sensitive operations, revocation and device/session management.
- Separate production, staging and development; test staff roles cannot mutate production.
- No credentials, refresh tokens, service keys, payment tokens or secrets in browser/client bundles, logs, screenshots or repository.
- Protect against CSRF, XSS, IDOR, privilege escalation, session fixation, replay, stale revision writes, bulk export abuse and audit tampering.
- Log actor, role, event, target, action, reason, before/after revision references, approval chain, timestamp and request correlation ID; do not log unnecessary sensitive payloads.
- Audit logs are append-only or tamper-evident and accessible only to authorized auditors/security.
- Break-glass access is time-limited, justified, alerted and reviewed after use.

## 9. Notifications and communication

Dashboard actions may request Notification Authority to send privacy-safe updates for schedule changes, match holds, dispute status, rulings, appeals, event cancellation and settlement status. Notification delivery is not proof that the user read or accepted a decision and cannot itself mutate tournament state.

Do not reveal reporter identity, confidential evidence, anti-cheat signals, private account details or internal staff notes to other participants. Appeal communications must use approved case channels and retain an auditable record.

## 10. Operational health and incident response

Dashboard should show read-only operational health for tournament services, matchmaking/allocation, dedicated match servers, spectator feed, notification pipeline and settlement workers. Telemetry must distinguish authoritative service state from client-reported status.

During outages, staff follow incident runbooks and freeze only affected transitions. Never create a winner, advance bracket, issue award or edit wallet as a workaround for missing telemetry. Restore/reconciliation must verify Match Authority and Tournament Authority revisions before resuming mutations.

## 11. Proposed API surface — not implemented

- GET /v1/admin/tournaments
- GET /v1/admin/tournaments/{tournament_id}/overview
- GET /v1/admin/tournaments/{tournament_id}/operations
- GET /v1/admin/tournaments/{tournament_id}/cases
- GET /v1/admin/tournaments/{tournament_id}/cases/{case_id}
- POST /v1/admin/tournaments/{tournament_id}/cases/{case_id}/assign
- POST /v1/admin/tournaments/{tournament_id}/cases/{case_id}/decision-proposals
- POST /v1/admin/tournaments/{tournament_id}/actions/{action_id}/approval
- GET /v1/admin/tournaments/{tournament_id}/audit
- GET /v1/admin/me/permissions

All mutation endpoints are proposed contracts only. Server-side authorization, ownership checks, policy revision checks and idempotency are mandatory. A UI-hidden button is not an authorization boundary.

## 12. Acceptance criteria

1. Every staff action is authorized server-side by role, event scope, action and current policy revision.
2. Roles are individually assigned, revocable, audited and least-privilege.
3. Dashboard is an orchestration/read model, never a direct database or wallet authority.
4. Referee reports cannot override trusted Match Authority events or final results.
5. Disputes have case IDs, evidence provenance, independent review, reasoned decisions and approved appeals.
6. High-risk actions use required dual control and revision preconditions.
7. Roster changes after lock follow Gate 5.1 substitution policy and never impersonate player consent.
8. Bracket corrections create new revisions and preserve history.
9. Award status is read-only; Wallet/Inventory/Progression owning services issue grants.
10. Sensitive data is filtered, access audited and retained only under approved policy.
11. Production/staging are isolated; break-glass is time-bound and reviewed.
12. Outage/recovery cannot fabricate match results, winners or rewards.
13. Security, permission matrix, conflict-of-interest, replay, stale-write, audit integrity, privacy and incident recovery tests pass before release.

## 13. Open decisions

Staff identity provider/MFA, role names and scope, event ownership model, staff verification, approval thresholds, dual-control actions, dispute categories/deadlines, evidence types/retention, appeals, referee authority, conflict-of-interest policy, audit retention/export, support operating hours, incident coverage, dashboard accessibility, localization, hosting/provider, security review and budget remain open. No staffing promise, SLA, sanction, fee or numeric deadline is invented.

## 14. Implementation status

Documentation and authority contract only. No admin dashboard, referee console, dispute case service, RBAC backend, audit store, evidence service, settlement controls, API, deployment, Unity/Android validation or live tournament operations tooling has been implemented or verified.


## Addendum — Tournament anti-cheat case visibility and referee limits Gate 5.5

Organizer/referee dashboard may show only permission-filtered case state and evidence references. Raw anti-cheat telemetry, secrets and private security signals remain restricted to authorized Security Operations. Referee recommendation cannot overwrite Match Authority result or impose platform sanction; Moderation Authority owns sanctions and appeals. No live enforcement tooling is implemented.


## Addendum — Championship publication and staff boundaries Gate 5.6

Organizer/referee dashboard may prepare or review championship publication but cannot declare champion, overwrite Match Authority result, select MVP outside approved event policy, grant rewards or silently edit Hall of Fame. Tournament Authority commits final placement/publication revisions; owning reward domains fulfill grants.


## Addendum — Season-wide administration scope Gate 5.7

Gate 5.4 event-scoped organizer/referee roles do not automatically grant season-wide authority. Season publication, calendar revisions, scoring policy changes and final series snapshot require separate Tournament Season Authority permissions, revision checks, audit and conflict-of-interest controls. No admin runtime is implemented.


## Addendum — Organizer financial permissions Gate 5.8

Organizer/referee roles may view only approved event-scoped financial summaries. They cannot edit finance ledger, player Diamond Wallet, sponsor funding confirmation or payout status. Finance initiation and independent approval must be separated, audited and permission-scoped. No finance dashboard or payout runtime is implemented.
