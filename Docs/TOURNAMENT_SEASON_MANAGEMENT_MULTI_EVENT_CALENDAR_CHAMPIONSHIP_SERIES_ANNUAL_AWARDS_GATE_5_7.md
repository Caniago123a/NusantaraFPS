# NusantaraFPS — Tournament Season Management, Multi-Event Calendar, Championship Series & Annual Awards Gate 5.7

**Status: product architecture, governance and data-contract design only. No season scheduler, event-series points engine, annual awards service or production calendar is claimed.**

## 1. Purpose and scope

Gate 5.7 defines how multiple independent tournaments can be organized into a tournament season or Championship Series, with a published event calendar, cumulative series standings and annual recognition. It connects Gates 5.0–5.6 without merging tournament competition with Ranked MMR or the 21-tier XP progression.

This gate covers:
- tournament season and edition lifecycle;
- multi-event calendar and schedule publication;
- event-series membership and eligibility;
- cumulative Championship Series standings;
- annual award nomination and finalization governance;
- historical season archive and corrections;
- participant/team continuity and privacy;
- integration with event bracket, security, championship and reward authorities.

It does not decide event count, calendar dates, season duration, series points, scoring weights, drop-event rules, tie-breakers, annual award categories, prize amounts or eligibility thresholds. Those require explicit product and legal approval.

## 2. Domain boundaries and authority

- Tournament Season Authority owns season/series definition, lifecycle, event membership, calendar revisions, series ruleset revision and final series snapshot.
- Tournament Authority owns each event registration, roster, bracket, match schedule, final placement, disputes and event champion record.
- Match Authority owns trusted finalized match results.
- Gate 5.5 Security Operations owns security investigation signals and evidence handling; unresolved integrity cases can block dependent finalization under policy.
- Gate 5.4 event administration roles remain event-scoped; they do not automatically become season-wide administrators.
- Gate 5.6 owns event championship presentation/Hall of Fame source records.
- Leaderboard Authority owns Ranked standings; it is not the Championship Series points authority.
- Inventory, Progression and Wallet own their own reward fulfillment.
- Notification is read-only delivery and cannot register a team, check in, accept an invite, change a schedule or claim an award.

A series read model may aggregate these sources but cannot rewrite event results or authority-owned records.

## 3. Season and series lifecycle

Proposed lifecycle:
1. DRAFT — season and series rules are being prepared.
2. REVIEW — calendar, eligibility, rules, scoring and award policy undergo approval.
3. PUBLISHED — immutable published revision is visible to players.
4. REGISTRATION_OPEN — where season-level enrollment is required.
5. ACTIVE — one or more member events are accepting/playing under their own lifecycle.
6. EVENTS_CLOSING — no new events may join this revision except through an approved revision.
7. FINALIZATION_PENDING — all counted events and disputes/integrity holds are reconciled.
8. FINALIZED — immutable final series snapshot is committed.
9. ARCHIVED — read-only historical record.

The exact lifecycle transitions, enrollment requirement, event-addition cutoff, cancellation, pause and reopening rules remain open. Any material rule change creates a new version/revision and must not retroactively alter already completed event scoring without an explicit published correction policy.

## 4. Multi-event calendar

The calendar is a server-owned schedule of event records. Each event entry references:
- event ID and event policy revision;
- series/season ID and membership revision;
- registration open/close windows;
- check-in and match schedule references;
- timezone identifier and UTC instants;
- event format and approved eligibility summary;
- status, publication revision and change reason.

All authoritative comparisons use server UTC instants; the display layer may localize for the player. Never trust a device clock. A calendar timezone is a presentation/configuration choice and must be explicitly stored, not inferred from player location.

Schedule changes require authorization, revision checks, reason, affected-participant notification and audit. Notifications cannot accept participation or silently reschedule a match. Event-level schedule ownership remains Tournament Authority; series calendar coordinates but cannot bypass event roster locks or bracket state.

No dates, time zone, cadence, event duration or number of events are invented in this gate.

## 5. Series membership and eligibility

Series membership may be defined for teams/guilds, individual players or both, but the selected mode must be explicit per series ruleset. Team membership is bound to event-time Tournament Authority registration and roster snapshots. Guild membership, party membership, friendship, public profile or captain status alone does not establish series eligibility.

Rules must define:
- whether a team must register once for the series or separately per event;
- whether the same team identity/roster must persist;
- how roster changes and substitutions affect series identity;
- whether a player can represent multiple teams across different events;
- how team rename, guild disbandment or captain change is represented;
- whether individual standings coexist with team standings.

All accepted participants and roster revisions remain event-scoped under Gate 5.1. Series membership cannot impersonate participant consent or modify a locked event roster.

## 6. Championship Series points and standings

Series standings are a distinct derived product, not Ranked MMR, Ranked leaderboard rank, XP tier, tournament bracket result or Hall of Fame entry.

A versioned Series Scoring Policy must be approved before standings can be operational. It must specify:
- eligible event types and placement inputs;
- team vs individual scoring model;
- points/weights and any participation conditions;
- treatment of withdrawals, disqualifications, voided events and incomplete results;
- whether all events count or a published drop-event rule applies;
- ties and tie-break sequence;
- event weighting, if any;
- roster continuity and substitution treatment;
- correction and appeal windows;
- final snapshot cutoff.

No point values, multipliers, weights, tie-breaks or drop-event count are selected here.

Only Tournament Authority finalized placements from trusted Match Authority outcomes may feed the series calculation. Pending, disputed, voided, invalid or unverified events are excluded or held according to the published ruleset; they are never guessed. The calculation must be deterministic, versioned, reproducible and idempotent. Each standings row records its source event placements, scoring-policy revision, calculation revision and timestamp.

## 7. Annual awards and recognition

Annual awards are a separate recognition layer built from finalized event/series records. Candidate categories might include series champion, top team, standout player, MVP recognition or community contribution, but no category is approved merely by appearing in this design document.

For every award category, the approved policy must define:
- award purpose and whether it is competitive or community recognition;
- eligible population and time window;
- source-of-truth records;
- selection method (deterministic metrics, independent judging panel or explicitly governed voting);
- tie and insufficient-evidence handling;
- conflicts of interest and reviewer independence;
- public display and consent;
- appeal/correction path;
- reward type and fulfillment authority.

Competitive awards must use finalized trusted records. Community/voting awards, if ever enabled, require anti-brigading, eligibility, privacy and vote-integrity policy. Popularity must not be represented as objective match performance. If evidence is insufficient, the award may be withheld rather than invented.

No annual award formula, winner, vote, category, prize amount, trophy asset or schedule is invented here.

## 8. Series finalization and correction

Final series standings may be committed only after:
1. all included events have authoritative final placement snapshots;
2. all relevant dispute and integrity holds are resolved or handled by explicit exclusion policy;
3. the approved scoring-policy revision is locked;
4. event membership and source revisions are fixed;
5. calculation is reproducible and passes validation;
6. Tournament Season Authority atomically commits the final snapshot.

Late correction must create a superseding series snapshot with reason, source correction reference, approver, timestamp and impact summary. Previous revisions remain auditable. Do not silently rewrite annual winners, event champion records or Hall of Fame history.

## 9. Rewards and economic boundaries

Series and annual awards may eventually grant approved cosmetics/titles/trophies through Inventory/Achievement Authority, XP through Progression Authority or tournament diamond prizes through Gate 1.5 Wallet flow only where event/series award policy and Wallet source support it.

Gate 5.7 does not create a new diamond source or bucket. RankedSeasonReward, MissionReward and AchievementReward remain blocked until separately approved by Wallet. Do not reuse TopUp or TournamentPrize as a surrogate source.

All existing TopUp and tournament reward diamonds remain transferable with provenance audit. Gate 5.7 does not alter transferability or choose store-spending priority. Reward issuance is idempotent and bound to season, account/team, award policy and final snapshot revision. Presentation of an award is not proof of fulfillment.

## 10. Calendar notifications and participant experience

Players may view published calendar, event status, their eligible events, team schedule, series standings and finalized awards subject to privacy policy. Notification may announce registration windows, schedule revisions, check-in reminders and finalization, but cannot:
- register or withdraw a team;
- accept event invitation or participant consent;
- check in or mark ready;
- change roster, match schedule or bracket;
- finalize standings or claim/grant rewards.

Every action must route to the owning authority and be revalidated server-side. Stale clients must refresh to current revision before consequential actions.

## 11. Historical archive and continuity

The archive stores immutable season/series definition, calendar revisions, event membership, scoring policy, final standings snapshots, annual award decisions and correction history. It must preserve source references and event-time team/participant identity even if current profile, guild name or captain changes.

Historical data is read-only to public clients. Privacy filtering follows Gate 3.4 and social block rules. Do not expose private roster data, account/recovery/session details, moderation cases, anti-cheat evidence, payment information or private communications.

Archived series standings do not reset or modify Ranked MMR, progression tiers, lifetime career records or event champion results.

## 12. Proposed API surface — not implemented

- GET /v1/tournament-seasons
- GET /v1/tournament-seasons/{season_id}
- GET /v1/tournament-seasons/{season_id}/calendar
- GET /v1/tournament-seasons/{season_id}/events
- GET /v1/tournament-seasons/{season_id}/standings
- GET /v1/tournament-seasons/{season_id}/standings/{team_or_player_ref}
- GET /v1/tournament-seasons/{season_id}/awards
- GET /v1/tournament-seasons/{season_id}/archive
- GET /v1/me/tournament-series-records

Administrative create/publish/revise/finalize endpoints, if approved, must be authenticated, role-scoped, revision-checked, idempotent and audited. Public endpoints expose only allowlisted fields.

## 13. Acceptance criteria

1. Tournament season and event lifecycles remain distinct and authority-owned.
2. Every published calendar and scoring policy has immutable revision and audit history.
3. Time decisions use server UTC; display timezone is explicit and never inferred from device location.
4. Event schedule changes cannot bypass registration, roster lock, check-in or bracket rules.
5. Series membership is explicit; party, guild, friendship or captain role alone grants no series eligibility.
6. Series points use only finalized trusted Tournament Authority placements.
7. Series scoring is deterministic, versioned, reproducible and idempotent.
8. Pending, disputed, voided, invalid or unverified event results cannot silently affect final standings.
9. Ranked MMR/leaderboard and 21-tier XP progression remain separate.
10. Annual award method, evidence, tie handling and conflicts are policy-defined before use.
11. Corrections create superseding snapshots and preserve historical audit.
12. Reward grants use Inventory/Progression/Wallet owning authorities; no unapproved diamond source is created.
13. Calendar notifications cannot perform consequential event actions.
14. Archive and public display obey privacy, consent, minimization and block rules.
15. Tests cover calendar revisions/timezones, schedule changes, event eligibility, roster changes, scoring reproducibility, duplicate finalization, dispute hold, annual award conflicts, correction, privacy and reward idempotency.

## 14. Open decisions

Season/series naming, cadence, dates, timezone, event count, enrollment model, team/individual series mode, continuity policy, scoring values, drop-event rules, tie-breaks, award categories/methods, judging panel, voting, public consent, archive retention, cancellation, correction windows, APIs, provider, SLO, localization, staffing and operating budget remain open. No dates, amounts, formulas, thresholds or providers are invented.

## 15. Implementation status

Documentation and authority contract only. No tournament-season backend, calendar scheduler, series points calculator, annual awards engine, admin console, player UI, notification worker, archive service, production deployment, Unity compilation, Play Mode, APK or Android validation has been implemented or verified.


## Addendum — Tournament season commercial governance Gate 5.8

Season/series calendar and event membership may reference an approved commercial budget, sponsor disclosure and funding status, but Tournament Season Authority cannot collect or settle money. Sponsor/advertising revenue and any event fees must be separately classified and reconciled. No paid event becomes active from this addendum.
