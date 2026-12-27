# NusantaraFPS — Player Career Timeline, Match History, Season Records & Performance Overview Gate 4.3

**Status: product/read-model/integration contract only. No production match-history API, career timeline service, season archive, analytics calculator, UI or Unity/Android implementation is claimed.**

## 1. Purpose and authority boundaries

Gate 4.3 defines a unified player-facing destination for career timeline, match history, season records and performance overview. It composes trusted read models; it does not become a new source of match, progression, tournament, achievement or wallet truth.

- Match Authority finalizes competitive match results and participant records.
- Profile/Statistics domain (Gate 1.8) projects verified career and season statistics.
- Progression Authority owns XP, tier progression and progression career events (Gate 4.2).
- Tournament Authority owns finalized tournament placements after dispute resolution.
- Achievement Authority owns achievement unlocks and career/season achievement state (Gate 4.0).
- Career Timeline/Player History is a proposed read composition only. It cannot author or amend source-domain records.
- Authenticated session determines the private account. Stable internal `game_account_id` is never exposed as a public identifier.

## 2. History categories and eligibility

The interface may present clearly separated categories:
1. Competitive match history — only finalized, trusted Match Authority participant records.
2. Campaign milestones — only verified campaign completion events from the campaign authority.
3. Progression milestones — committed XP/tier events from Progression Authority.
4. Tournament history — finalized tournament placements and awards after dispute resolution.
5. Achievement milestones — trusted unlocks from Achievement Authority.
6. Season archive — immutable season snapshots from the trusted statistics/season authority.

Practice, greybox, tutorial, bot matches, incomplete/voided/unverified matches and client-submitted result claims must never appear as competitive match records or affect competitive performance aggregates. If the product later wants a practice history, it must be explicitly labeled as non-competitive and stored separately; this gate does not imply that such history currently exists.

A match record may be displayed only after finalization and policy approval. Pending, disputed, voided or corrected results must have explicit state and must not be presented as a confirmed win/loss or included in confirmed aggregates.

## 3. Match history read model

A future private match-history record may contain only the minimum approved fields, such as:
- Opaque match reference and finalized timestamp.
- Playlist/mode and approved map display identifier.
- Final outcome from Match Authority (win/loss/draw/void or policy-defined state).
- Player's own verified participant statistics, such as kills/deaths/assists and objective contribution only if those fields are part of the trusted finalized schema.
- Faction assignment for that match (GARUDA/RAJAWALI), not a permanent player identity.
- Season reference and result revision where applicable.
- Tournament reference only when the record is authorized for display.

Do not invent new statistics, scoring weights, ratings, medals or performance grades. A field is omitted if the authoritative source does not provide it. Never infer the result from client telemetry, scoreboard screenshots, local save data or a notification.

Proposed, not deployed:
- `GET /v1/me/matches?cursor=...` — authenticated player's paginated finalized match history.
- `GET /v1/me/matches/{match_ref}` — authorized private detail for the caller's own participant record.
- `GET /v1/players/{public_player_id}/match-summary` — privacy-filtered public summary, only if enabled by Gate 3.4 policy.

The server derives account identity from the session. A caller cannot request another player's private match detail by changing an account ID. Public match summary must not expose private participants, hidden profile fields, block state, internal match credentials, server addresses, anti-cheat evidence or moderation data.

## 4. Career timeline composition

Timeline events are references to committed source-domain events, not copies that become independently authoritative. Each event should include:
- Stable opaque event reference and event type.
- Source authority and source event reference.
- Server timestamp and deterministic ordering key.
- Source revision/catalog/season version when relevant.
- Safe display metadata and visibility classification.
- Correction/supersession state where applicable.

Ordering must be deterministic for equal timestamps. Pagination cursor is opaque, bounded, principal-bound and stable against concurrent inserts according to the chosen snapshot policy. Duplicate delivery must not create duplicate visible events. Corrections append a superseding/correction reference and preserve auditability; timeline projection must not erase the original source event.

A timeline aggregation failure must not change match results, XP, awards, achievements or inventory. Rebuild the read projection from source authorities and reconcile counts/revisions.

## 5. Season records and rollover

Season records are immutable, versioned snapshots owned by the season/statistics authority. The timeline may show a season label, approved dates, final participant totals, placement/rating only if those values are officially defined and finalized, and linked achievement/tournament milestones where policy permits.

- Lifetime career totals and season totals are separate projections.
- A season rollover does not delete or reset lifetime history.
- A correction to a finalized season result creates an auditable new revision/superseding snapshot; it does not silently rewrite a previously published record.
- A disputed or unfinalized season must not be displayed as final.
- Season identifiers, start/end dates, calendar, rating resets, placement rules, rewards and retention are not defined by this gate and must not be invented.
- Tournament placement remains owned by Tournament Authority and does not become a season leaderboard result unless a separate approved rule explicitly says so.

Proposed, not deployed:
- `GET /v1/me/seasons` — list the caller's authorized season snapshots.
- `GET /v1/me/seasons/{season_id}` — one season summary and revision.
- `GET /v1/players/{public_player_id}/season-summary` — privacy-filtered public view, if enabled.

## 6. Performance overview and metric semantics

The overview may aggregate only fields already approved by Gate 1.8 and available in finalized trusted records. Candidate displays include total finalized matches, wins/losses/draws, K/D/A totals, and per-match averages only when the underlying fields and denominator policy are defined.

- Show the population and time window for every aggregate (career or a specific season).
- Use explicit denominator rules; do not divide by zero or display misleading averages for missing data.
- Do not combine competitive matches with practice/bot sessions.
- Exclude voided/unverified/disputed results from confirmed totals until the owning authority resolves them.
- Do not calculate a new skill rating, MMR, rank, hidden score, percentile or performance grade in this gate.
- Do not compare players or expose opponent-specific private information.
- If a source field is absent, stale or not yet reconciled, show unavailable/pending rather than fabricate a zero.
- All aggregates must be reproducible from the same versioned participant records and aggregation policy.

## 7. Privacy, social safety and public profile

Private self-history and public profile summary are different response shapes. Every public field must be allowlisted by Profile Authority and filtered for the viewer under Gate 3.4 privacy and Social Authority block rules.

- A public profile ID is a lookup key, never proof of account ownership.
- Private match details, full participant rosters, chat/voice, party membership, device/session data, precise timestamps if restricted, anti-cheat signals and reports remain private.
- Block rules must prevent disallowed discovery and interaction without revealing who blocked whom.
- Hiding profile statistics must also hide equivalent derived aggregates, history links, caches and metadata.
- Tournament/campaign public visibility follows the source domain's own policy plus profile privacy.
- Do not reveal a private player through a match-history link or cursor.

## 8. Performance, pagination and client behavior

The Android client should use bounded cursor pagination, stable ordering, lightweight summaries and on-demand detail. Avoid fetching the entire career history at once. Cache keys must include authenticated principal, visibility/policy revision and source snapshot revision; account switch/logout must clear private cached history. Privacy/block changes require revalidation/invalidation.

The UI must support loading, empty, stale, offline, partial-source and error states. A cached snapshot may be labeled stale but cannot be treated as a new confirmed result. Retry is read-only and idempotent. Small-screen layout, localization, accessible labels, data-saver and low-memory behavior are release requirements.

## 9. Security, integrity and reconciliation

Read endpoints require verified session and authorization. Match history is sourced only from finalized Match Authority events; all participant references are checked against the locked roster. Event IDs and revisions are deduplicated. Public identifiers are not credentials. API responses must not expose internal account IDs, server secrets, payment tokens, recovery material or private moderation evidence.

Reconciliation compares match records, participant aggregates, season snapshots, progression events, tournament placements and achievement references with their owning authorities. A projection discrepancy triggers repair/rebuild and operational review; it never creates a compensating wallet credit, XP grant or match winner.

## 10. Acceptance checklist — NOT RUN

- [ ] Competitive history contains only finalized trusted Match Authority participant records.
- [ ] Practice, bot, incomplete, voided and client-submitted results do not enter competitive history or aggregates.
- [ ] Match detail authorization is bound to authenticated account and participant membership.
- [ ] Career timeline references source-domain events and cannot mutate them.
- [ ] Timeline ordering, pagination, deduplication and correction behavior are deterministic.
- [ ] Lifetime career and immutable season snapshots remain separate across rollover.
- [ ] Disputed/unfinalized results are not presented as final.
- [ ] Performance metrics show defined population/window/denominator and omit unsupported metrics.
- [ ] No new MMR, skill rating, grade, leaderboard or reward formula is introduced.
- [ ] Public summaries enforce Gate 3.4 privacy and Gate 2.1 block policy, including cache invalidation.
- [ ] Private roster, chat/voice, session, anti-cheat and moderation information never leaks.
- [ ] Projection rebuild and reconciliation do not duplicate XP, items, wallet credits or match results.
- [ ] Android pagination, stale/offline, account-switch, localization, accessibility and low-memory tests pass.
- [ ] API authorization, privacy, replay, consistency, pagination and load tests pass.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests pass before release.

## 11. Open product decisions

Public history visibility; allowed public fields; season calendar/IDs and snapshot publication policy; match-detail retention; supported aggregate metrics and denominator rules; pagination limits/cursor lifetime; correction display; tournament/campaign visibility; data retention/legal basis; UI layout; provider, SLO, budget and operational ownership. No numerical limits or policies are invented.

## 12. Verified status and exit criteria

- [x] Authority boundaries, eligibility, read-model shape, timeline semantics, season separation, performance metric safeguards, privacy and acceptance criteria documented.
- [ ] Match-history/career-timeline/season APIs and database projections implemented — not done.
- [ ] Trusted finalized result and source-event consumers integrated — not done.
- [ ] Season snapshot and aggregate calculation policy approved — pending.
- [ ] Public profile visibility and privacy controls implemented — not done.
- [ ] Android career timeline, match list/detail and performance UI implemented — not done.
- [ ] Reconciliation, privacy, pagination, security and load tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests — not run.

**Gate 4.3 is documentation and integration contract only. No live career timeline, match history UI, season archive or performance analytics runtime is claimed.**


## Addendum — Leaderboard snapshots and season publication Gate 4.4

Gate 4.3 career/season read model dapat membaca leaderboard snapshot yang diterbitkan Leaderboard/Season Authority dengan board scope, policy version, snapshot revision dan freshness state. Career performance overview bukan ranking formula. Lifetime career tidak direset saat season rollover; finalized season snapshots immutable dan correction melalui revision. Public match/profile privacy tetap berlaku. Lihat `Docs/PLAYER_LEADERBOARD_GLOBAL_REGIONAL_COMPETITIVE_SEASONS_GATE_4_4.md`. Tidak ada season/leaderboard service runtime.


## Addendum — Career timeline continuity across season rollover Gate 4.8

Season rollover menambah season-scoped record baru dan tidak menghapus lifetime match history, finalized results, career XP atau progression tier. Historical season archive hanya membaca finalized authoritative snapshots dan privacy-filtered fields. Corrections menambah superseding event/revision, bukan menghapus jejak lama. Lihat `Docs/COMPETITIVE_SEASON_CALENDAR_RESET_SOFT_RESET_RANK_DECAY_HISTORICAL_ARCHIVE_GATE_4_8.md`. Tidak ada archive UI/service runtime.


## Addendum — Career timeline championship events Gate 5.6

Career timeline may display champion, runner-up (when defined) and MVP events only from finalized Tournament Authority publication snapshots with stable source references and correction revisions. Disputed, voided, pending or unverified event records are not displayed as official achievements. Lifetime history is not rewritten by later profile or guild changes.
