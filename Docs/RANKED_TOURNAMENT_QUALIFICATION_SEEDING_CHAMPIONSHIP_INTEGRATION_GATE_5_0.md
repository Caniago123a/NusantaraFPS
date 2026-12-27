# NusantaraFPS — Ranked-to-Tournament Qualification, Tournament Seeding & Championship Integration Gate 5.0

**Status: product policy and authority integration design only. No live qualification engine, tournament seeding service, bracket runtime, championship backend, paid registration, or online tournament is claimed.**

## 1. Purpose

Gate 5.0 defines a safe bridge between Ranked competition and organized tournaments: eligible ranked performance may qualify players or teams for a tournament, while Tournament Authority independently controls registration, roster lock, seeding, brackets, match results, disputes, final standings and awards.

Ranked position is an input to a published qualification policy—not a tournament result, guaranteed invitation, or proof of identity.

## 2. Authority boundaries

- **Season/Leaderboard Authority (Gate 4.4/4.8):** publishes immutable, finalized ranked-season snapshots and policy revisions.
- **Rating Authority (Gate 4.5):** owns skill rating and rating history; does not award tournament placement.
- **Ranked Playlist Authority (Gate 4.6):** defines ranked playlist eligibility and season context.
- **Match Authority (Gate 2.6):** supplies trusted finalized competitive match outcomes and locked participant rosters.
- **Tournament Authority (Gates 1.5/0.9):** owns event configuration, qualification windows, registration, roster validation, seeding, bracket, disputes, finalization and awards.
- **Identity/Profile Authority (Gates 3.0/3.4):** resolves internal account identity and approved public display fields.
- **Wallet/Inventory/Progression Authorities:** fulfill only rewards explicitly authorized by their respective contracts.
- **Notification Authority:** informs players of state changes; notification is never a qualification token or permission.
- **Support/Moderation Authorities:** handle disputes, safety restrictions and appeals within their scopes; cannot edit ranked snapshots, bracket results or wallet balances.

No client, party leader, coach, moderator UI or support agent may directly set qualification, seed, bracket outcome or champion.

## 3. Qualification policy

Every event must publish a versioned qualification policy before its qualification window opens. It must define tournament/event ID, eligible ranked playlist(s), region scope if applicable, source season ID and immutable snapshot revision, qualification window and cutoff in server UTC, qualification metric and tie-break order, individual versus team model, eligibility criteria, reserve/waitlist rules, acceptance deadline, appeals, privacy disclosure and public display rules.

No cutoff rank, MMR threshold, number of qualifiers, region list, minimum match count, reward amount, deadline or tie-break formula is invented here. Such values remain unapproved until product owners publish the event policy.

Qualification reads only a finalized immutable season snapshot. It must not query a moving live leaderboard when a player opens the UI. Pending, disputed, voided, unverified or not-refinalized corrected results cannot silently qualify a participant.

## 4. Individual and team qualification

Individual qualification binds an eligible internal account to one qualification record. Team qualification binds a registered team/guild identity and versioned roster snapshot. These are separate products and cannot be conflated.

A public player ID or username is a display/discovery key, never authentication or ownership proof. A party is not automatically a tournament team. Friendship, party membership or social presence does not grant tournament registration. Team roster composition, captain authority, substitutions, reserves, duplicate participation and roster-change cutoff require published rules. A qualified player cannot silently transfer qualification to another account.

Standard competitive match format remains exactly 10 unique human players, five GARUDA and five RAJAWALI, unless a separately approved tournament format says otherwise.

## 5. Seeding and bracket integrity

Seeding is a deterministic Tournament Authority operation over a frozen eligible participant/team set. A published, versioned seeding policy must specify seed input, normalization, tie-breaks, missing data, disqualifications, withdrawals, bracket format, byes, group allocation, draw/randomization rules, roster lock and reseed conditions.

Do not assume highest global rank is automatically seed one. Regional standings, MMR, public leaderboard position, prior tournament results and team averages are not interchangeable. No bracket format, seeding formula, tie-break or draw algorithm is selected here.

After publication and lock, bracket changes require a new revision, reason, authorized approval and audit record. Clients cannot submit or overwrite seeds, bracket slots, winners or progression state.

## 6. Tournament lifecycle and match result authority

Qualification, registration, check-in, roster lock, seeding, bracket, match execution, dispute, finalization and reward settlement are explicit server-side states. Each tournament match binds to event/bracket revision, match ID/server allocation, locked roster and faction assignments, ruleset/map revision, trusted dedicated-server event stream and unique Match Authority finalization reference.

Tournament Authority accepts only trusted finalized results from Match Authority. Client scoreboards, screenshots, chat messages, stream clips or operator-entered scores may be evidence for review, but are not result authority.

A server crash, invalid event stream, unresolved dispute or incomplete match enters a defined hold/review state; it cannot manufacture a winner or advance a team automatically. Remakes, forfeits, walkovers and disqualifications require prepublished rules and audited decisions.

## 7. Disputes, corrections and appeals

Qualification appeals reference the exact source snapshot, policy version and participant identity. Seeding/bracket appeals preserve the original published revision and append a correction. Match disputes are decided by Tournament Authority using Match Authority evidence. Moderation sanctions are consumed only from authoritative moderation state; risk signals alone are not proof. Support staff can route cases but cannot directly change ranking, qualification, seeding, match outcomes or awards.

Any correction after bracket publication records actor, reason, evidence reference, before/after revision and approval. Appeal windows, reviewer staffing, evidence retention and service levels remain open pending policy and legal review.

## 8. Reward and wallet boundary

Tournament prizes remain governed by Gate 1.5: only a finalized tournament award instruction can request Wallet credit, and Wallet alone commits the ledger. Ranked qualification or seeding itself grants no diamond.

Ranked season and milestone rewards remain governed by Gate 4.7. Do not reuse tournament_reward or top_up as a substitute for a future RankedSeasonReward source. Mission/Achievement diamond sources remain blocked until explicitly approved. All existing TopUp and tournament-reward diamonds remain transferable with original provenance preserved.

Cosmetic and XP awards are fulfilled by Inventory and Progression Authorities. Competitive rewards must not grant unapproved AttributeEquipment bonuses or alter MMR, seeding, qualification or match outcomes. No reward amount, item ID, XP value, prize split or cash-out is created here. Paid entry fees remain proposals only and require platform/legal/payment review before activation.

## 9. Privacy, anti-abuse and fair access

Qualification pages expose only fields allowed by Profile privacy policy. Do not disclose private account identifiers, recovery/session data, moderation evidence, device/network telemetry or hidden player status. Block/privacy rules continue to apply to social interactions but must not be misrepresented as tournament eligibility rules.

Protect qualification endpoints against scraping, account enumeration, replay, duplicate registration, roster manipulation, seed tampering, collusion and race conditions. Use server-derived identity, idempotency keys, revision checks, rate limits, audit trails and separation of duties. Risk signals trigger review, not automatic proof of cheating.

## 10. Proposed API surface — not implemented

- GET /v1/tournaments
- GET /v1/tournaments/{tournament_id}
- GET /v1/tournaments/{tournament_id}/qualification
- POST /v1/tournaments/{tournament_id}/registration
- POST /v1/tournaments/{tournament_id}/registration/{registration_id}/accept
- GET /v1/tournaments/{tournament_id}/bracket
- GET /v1/tournaments/{tournament_id}/matches/{match_id}
- POST /v1/tournaments/{tournament_id}/disputes

Privileged finalization, seeding, disqualification, bracket mutation and award issuance are service-to-service/operator workflows, never public client mutation endpoints.

## 11. Acceptance criteria

1. Qualification consumes one immutable finalized season snapshot and exact policy revision.
2. Repeated qualification requests are idempotent and cannot create duplicate slots.
3. Individual and team eligibility are modeled separately.
4. Registration, acceptance, roster lock and substitutions are server-authorized and revision-safe.
5. Seeding is deterministic or uses an auditable approved draw.
6. Bracket mutation creates a new audited revision.
7. Tournament results require trusted Match Authority finalization.
8. Incomplete, disputed or invalid matches cannot advance a bracket as wins.
9. Appeals and corrections preserve prior revisions and evidence provenance.
10. Rewards are issued only by their owning authority; no client or support balance edits.
11. Privacy, block, moderation and account recovery boundaries are enforced.
12. Policy tests cover ties, withdrawals, duplicates, stale snapshots, retries, outages and corrections.

## 12. Open decisions

Tournament types/calendar, qualification format, eligible seasons/playlists, cutoff, region and participant counts, individual/team model, roster size/substitutions, check-in/acceptance deadlines, seeding metric/tie-breaks, bracket format, draw rules, dispute/appeal windows, moderation eligibility, reward catalog/budget, hosting/provider, staffing, legal/platform review, retention and privacy disclosure all require explicit approval.

## 13. Implementation status

This gate is documentation and integration contract only. No qualification API, tournament registration service, seeding engine, bracket backend, admin console, reward worker, paid tournament flow, deployment, Unity integration, Android test or live championship has been implemented or verified.

## Addendum — Registration, roster and check-in Gate 5.1

Gate 5.1 follows Gate 5.0 qualification and seeding. Qualification does not create registration automatically. Tournament Authority validates participant consent, captain scope, roster revision, check-in and final roster lock before handing a lineup to Match Authority. See `Docs/TOURNAMENT_REGISTRATION_TEAM_GUILD_ROSTER_CAPTAIN_AUTHORITY_CHECKIN_GATE_5_1.md`. No runtime is implemented.


## Addendum — Tournament bracket and match flow Gate 5.2

Qualification/seed and registration/roster lock are prerequisites only. Gate 5.2 creates versioned match slots and schedule but does not change source season standings, MMR or qualification eligibility. Tournament Authority alone advances the bracket from trusted finalized match results. No runtime is implemented.


## Addendum — Ranked qualification and Tournament Series separation Gate 5.7

Ranked qualification/season snapshots under Gate 5.0 remain distinct from multi-event Tournament Championship Series standings. Tournament Series points cannot feed Ranked MMR or ranked leaderboard unless a separate approved policy explicitly defines a future integration. No cross-system rating or points conversion is created.
