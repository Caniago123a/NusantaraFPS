# NusantaraFPS — Tournament Championship Finals, Grand Final Ceremony, MVP Selection, Champion Records & Hall of Fame Gate 5.6

**Status: product, authority and data-contract design only. No championship runtime, ceremony UI, MVP engine, Hall of Fame service or production tournament event is claimed.**

## 1. Purpose and scope

Gate 5.6 defines the championship experience after tournament registration, bracket, match integrity, referee operations and reward verification. It covers:
- Grand Final eligibility and completion;
- official champion, runner-up and placement records where the approved event format supports them;
- Most Valuable Player (MVP) selection governance;
- championship ceremony and presentation;
- immutable champion history and Hall of Fame;
- reward handoff to the owning authorities;
- corrections, disputes, privacy and public display.

This gate does not define tournament format, number of teams, prize amounts, MVP formula, season schedule, ceremony duration or eligibility thresholds. These remain governed by event policy and require explicit approval.

## 2. Authority boundaries

- Tournament Authority owns event state, bracket revision, final placement and championship record publication eligibility.
- Match Authority alone finalizes each match result from trusted dedicated-server evidence.
- Gate 5.5 Security Operations handles integrity cases; unresolved integrity holds prevent premature championship finalization.
- Referee/Dispute Reviewer provides event-scoped review within Gate 5.4; cannot overwrite authoritative match events.
- MVP selection service/workflow may calculate or present candidates only from approved trusted records; final decision authority and method must be configured in event policy.
- Inventory, Progression and Wallet remain sole authorities for their own rewards.
- Profile/Achievement authorities own public presentation and earned cosmetic entitlements.
- Notification and ceremony presentation are read-only consumers; neither can create a champion, MVP or reward.

Organizer, captain, referee, support agent, spectator and client cannot directly declare a champion or mutate final records.

## 3. Grand Final eligibility and finalization

A Grand Final may be marked ready only when:
1. The current bracket revision is valid and all required predecessor matches are finalized.
2. The final participants/teams are bound to the event's authoritative locked roster revisions.
3. Each participant satisfies event registration and eligibility policy.
4. The final match has an authenticated dedicated server allocation and approved event ruleset/arena version.
5. Match Authority finalizes the match result.
6. Any required Gate 5.5 integrity review and Gate 5.4 dispute window are resolved under published event policy.
7. Tournament Authority atomically commits the final placement snapshot against the exact bracket and policy revisions.

A crash, missing server event stream, incomplete match, unresolved dispute or invalid result cannot automatically produce a champion. A remake, forfeit, disqualification or exceptional completion must follow an explicit versioned event rule and auditable decision.

## 4. Champion, runner-up and placement records

The official champion record must reference:
- tournament/event ID and immutable event policy revision;
- final bracket revision and final match reference;
- champion team/guild identity as registered for that event;
- participant account references and locked roster revision;
- Match Authority final result reference;
- finalization timestamp from server time;
- integrity/dispute disposition references where applicable;
- publication revision and correction history.

Runner-up and other placements may be recorded only when supported by the event format and finalized bracket. Do not infer placements from incomplete brackets or create a third-place result when the event did not define one.

Team name, emblem and captain shown in historical records must be event-time snapshots or stable references to versioned display data; later guild rename, captain change or disbandment must not rewrite historical champion identity. Public account identifiers are display references, never authentication credentials.

## 5. MVP selection governance

MVP is a separate award from team championship. It must not alter match result, bracket advancement, ranked MMR, XP progression or tournament eligibility.

Potential evidence may include approved Match Authority statistics and event match participation. Candidate inputs must:
- come only from finalized trusted matches in the same event;
- be bound to immutable match and roster revisions;
- exclude practice, bots, incomplete, voided, disputed or unverified matches;
- use a published, versioned metric definition;
- handle disconnects, substitutions and different participation counts consistently under event policy;
- be protected from client-submitted statistics and manipulated votes.

The MVP decision method is intentionally open: deterministic metric-based evaluation, a documented judging panel, or a hybrid can be selected only after fairness and abuse review. If voting is later approved, eligibility, vote integrity, anti-brigading, privacy and tie handling must be specified. Popularity alone must not be presented as objective performance.

No MVP formula, weighting, threshold, tie-breaker, number of MVP awards or voter eligibility is invented in this gate. If evidence is insufficient or a dispute remains unresolved, MVP may be withheld rather than guessed.

## 6. Grand Final ceremony and presentation

Ceremony is a presentation layer that reads finalized event records. Possible content:
- event title and approved season/edition label;
- finalist team identities and approved logos;
- final score/result summary from Match Authority;
- champion and runner-up announcement;
- MVP announcement only if formally finalized;
- approved trophy/title/banner presentation;
- link to official bracket and historical event record.

Ceremony content must be generated from a versioned publication snapshot. It cannot create or edit match results, award entitlements, wallet balances, rank or progression. If a result is under review, presentation must show a neutral pending state or be postponed.

Live broadcast, spectator feed, replay, voice recording and VOD remain subject to Gate 5.3 and separate privacy, consent, copyright, delay and cost approval. Ceremony must still work as a post-finalization presentation if live broadcast is unavailable.

No animation duration, visual asset, music, sponsor placement or broadcast provider is selected here.

## 7. Hall of Fame and historical archive

Hall of Fame is a curated read model over immutable finalized tournament records. Candidate sections may include:
- championship-winning teams/guilds;
- runner-up teams where defined;
- individual MVP recipients;
- event edition history and final bracket;
- approved trophy/title showcase.

Every entry must retain source event ID, finalization reference, policy revision, publication revision and correction history. Stable historical snapshots preserve team/participant context even if current profile or guild data changes.

Only published, finalized records appear as official achievements. Pending, disputed, voided, revoked or unverified records must not appear as confirmed titles. Corrections append a superseding revision and retain an audit trail; they do not silently erase history.

Hall of Fame is not a ranking algorithm or a new MMR/leaderboard. It must not infer greatest player, all-time score or prestige from unapproved formulas.

## 8. Privacy, consent and public display

Public display follows Gate 3.4 profile privacy, Gate 2.1 social privacy/block behavior and applicable event consent policy. Only allowlisted event-time public fields may be shown. Do not expose private account identity, contact/recovery data, session/device details, payment data, moderation evidence, security signals, private communications or unapproved personal information.

Participants must receive clear event terms for public champion/MVP display and media use. Where consent or legal basis is required, lack of consent must not be bypassed by a client setting or organizer override. Historical display, takedown/correction requests and retention require a documented policy.

## 9. Awards and fulfillment

Championship titles, trophies, banners, profile frames and MVP cosmetics are presentation entitlements and must be granted by Inventory/Achievement authority according to approved catalog and event policy. XP is granted only by Progression Authority from an approved award instruction.

Diamond prizes may be issued only through Gate 1.5 Tournament Authority-to-Wallet flow after finalization, integrity and dispute requirements are satisfied. Gate 5.6 creates no new diamond source, bucket, amount or transfer restriction. All existing TopUp and tournament reward diamonds remain transferable with provenance audit. Do not reuse TopUp or TournamentPrize as a surrogate for Mission, Achievement or Ranked rewards.

Reward grants must be idempotent, event/account scoped, revision-bound and auditable. Ceremony display or Hall of Fame entry is not proof that fulfillment succeeded; fulfillment receipt comes from the owning authority. Corrections use owning-domain compensating/revocation workflow, never direct balance or inventory edits.

## 10. Corrections, disputes and appeals

A late integrity finding, bracket correction, participant eligibility issue or adjudicated dispute must route through Tournament Authority and Gate 5.4/5.5 workflows. Publication may be held while the authoritative decision is pending. A correction creates a new event/placement/publication revision with reason, approver, timestamp and source references.

Moderation sanctions remain Moderation Authority-owned and cannot be imposed by the ceremony or Hall of Fame system. A Hall of Fame removal or annotation, if policy permits, must be based on a final authorized decision and retain an audit record. Public communication must be privacy-safe and must not disclose sensitive anti-cheat evidence.

## 11. Proposed API surface — not implemented

- GET /v1/tournaments/{tournament_id}/championship
- GET /v1/tournaments/{tournament_id}/final-placement
- GET /v1/tournaments/{tournament_id}/mvp
- GET /v1/tournaments/{tournament_id}/ceremony-snapshot
- GET /v1/hall-of-fame
- GET /v1/hall-of-fame/teams/{team_ref}
- GET /v1/hall-of-fame/players/{public_player_id}
- GET /v1/me/championship-records

Administrative publication/correction endpoints, if needed, must be authenticated, event-scoped, revision-checked, idempotent, audited and restricted to Tournament Authority. Public read endpoints expose only approved fields.

## 12. Acceptance criteria

1. Champion can only be committed from an authoritative finalized bracket and Match Authority result.
2. Grand Final readiness is bound to exact event, bracket, roster, ruleset and policy revisions.
3. Invalid, incomplete, crashed, disputed or integrity-held matches cannot produce an official champion.
4. Runner-up/placement is published only when defined by event format and final bracket.
5. MVP uses only trusted finalized event records and a published versioned selection policy.
6. No invented MVP formula, vote, tie-breaker or performance metric is used.
7. Ceremony and Hall of Fame are read-only projections and cannot mutate match, rank or reward state.
8. Historical team and participant records remain stable across later profile/guild changes.
9. Corrections append revisions with audit; no silent history rewrite.
10. Public records obey profile privacy, block policy, event consent and data minimization.
11. Reward fulfillment is confirmed by Inventory/Progression/Wallet owning authority, not ceremony display.
12. Diamond awards follow Gate 1.5 and current transfer/provenance rules.
13. Tests cover bracket finalization, duplicate finalization, replay, invalid server stream, dispute hold, MVP eligibility, tie/insufficient evidence, privacy filtering, publication correction, idempotent rewards and Hall of Fame archive integrity.

## 13. Open decisions

Event format and placement schema, finalization/dispute windows, MVP method/metrics/weights/ties, ceremony content and assets, Hall of Fame categories, public display/consent, historical retention, correction/takedown policy, reward catalog, provider, localization, accessibility, performance targets, staffing and operating cost remain open. No dates, amounts, thresholds, provider or asset specifications are invented.

## 14. Implementation status

Documentation and authority contract only. No tournament championship backend, bracket finalization engine, MVP selector, ceremony scene/UI, Hall of Fame database/API, reward worker, broadcast pipeline, production deployment, Unity compilation, Play Mode, APK or Android validation has been implemented or verified.


## Addendum — Tournament season and annual recognition Gate 5.7

Hall of Fame may consume only finalized Tournament Season/Series snapshots and approved annual award decisions. Event champion records remain event-scoped and immutable; series champion is a separate derived result. Corrections append superseding revisions and never silently rewrite event history. No season/award runtime is implemented.


## Addendum — Championship prize funding and disclosure Gate 5.8

Champion/runner-up/MVP announcements must distinguish official placement from prize payment status. A prize is not advertised as guaranteed until funding and payout obligations are verified under approved policy. Ceremony/Hall of Fame cannot imply a payout has settled; Finance settlement evidence remains separate from Tournament result authority.
