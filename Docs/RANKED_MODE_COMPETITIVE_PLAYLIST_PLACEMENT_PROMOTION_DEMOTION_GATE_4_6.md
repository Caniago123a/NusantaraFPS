# NusantaraFPS — Ranked Mode, Competitive Playlist, Placement Matches & Promotion/Demotion System Gate 4.6

**Status: ranked product rules and service contracts only. No division names, thresholds, placement count, ranked queue, promotion/demotion engine or live runtime is claimed.**

## 1. Purpose and authority boundaries

Gate 4.6 defines the future player-facing Ranked Mode lifecycle and how it consumes the skill-rating system from Gate 4.5.

- Ranked Product/Playlist configuration defines which queues are competitive and their eligibility rules.
- Matchmaking Authority admits eligible tickets, searches candidates and allocates capacity (Gate 2.5).
- Party Authority owns canonical party membership and membership revision (Gate 2.4).
- Rating Authority owns skill estimate, uncertainty/provisional state, rating history and idempotent updates (Gate 4.5).
- Match Authority locks exactly 10 unique human players for standard 5v5, assigns GARUDA/RAJAWALI and finalizes match results.
- Dedicated Match Server provides authenticated simulation events; it is not replaced by client scoreboard or local telemetry (Gate 2.6).
- Leaderboard/Season Authority publishes separate ranked standings and season snapshots (Gate 4.4).
- Progression Authority owns the 21-tier XP catalog; it is not the Ranked division system (Gate 4.2).
- Moderation/Safety Authority owns sanctions, reports and appeals; Ranked must consume authoritative eligibility state, not infer guilt from risk scores.

No ranked playlist, rating formula or provider is selected by this contract.

## 2. Ranked Mode versus other modes

Ranked is a distinct competitive playlist with explicit admission, rating and result policy. It must not silently share rules with:
- Casual Quick Match.
- Private rooms/custom matches.
- Local practice and bot matches.
- Campaign missions.
- Tournaments and Guild War.

Only an explicitly configured ranked playlist may generate Ranked rating updates. Casual/private/tournament/campaign results do not affect Ranked rating by default. A future cross-mode exception requires a separately approved policy, explicit player disclosure, versioning and test coverage.

Ranked match acceptance must be visible before queue entry: playlist, team format, rating consequences, party constraints, season context, disconnect/remake policy and any eligibility requirements. Do not advertise ranked consequences until backend policy is active.

## 3. Competitive playlist catalog and eligibility

A future playlist catalog should be server-authored and versioned. Each playlist definition may include:
- Stable playlist ID and revision.
- Game mode/map pool reference and supported region scope.
- Team format (standard 5v5 unless a separately approved format exists).
- Ranked eligibility state and season binding.
- Party policy, minimum client/server compatibility and maintenance state.
- Rating policy reference and result status policy.
- Queue availability and player-facing description.

No map pool, mode rotation, season schedule, region list or availability window is invented here.

Eligibility must be checked server-side at queue admission and revalidated before allocation and roster lock. Potential checks include authenticated account/session, account state, required onboarding, client compatibility, playlist access, moderation restrictions, party validity, region/latency policy, active queue ticket and healthy server capacity. Exact age/account-level requirements, sanctions, minimum matches and other thresholds remain open.

Client UI may display eligibility reasons returned by server but cannot set or override eligibility. Public Player ID, username, device-local settings or screenshots are not proof of ranked eligibility.

## 4. Placement matches and provisional rating

Placement is a calibration state of Rating Authority, not a separate progression tier. It may be used for new ranked accounts, a new playlist, or a season transition only if product policy explicitly chooses so.

The following remain undecided:
- Whether placements are required on first entry, every season or after inactivity.
- Number of placement matches.
- Initial skill estimate and uncertainty.
- Whether placement results are shown individually or as a provisional range.
- Whether party play is allowed during placement.
- Whether placement uses the same matchmaker/team balance constraints as established players.
- What happens when a placement match is abandoned, voided, disputed or corrected.
- When provisional state ends and how confidence is established.

Placement progress must consume only eligible finalized trusted match results. Practice, bot outcomes, incomplete matches and client-reported scores never count. Repeated queue dodging or deliberate disconnect must not be used to manipulate placement, but any penalty must follow explicit policy and evidence.

No placement count, calibration formula, initial value, confidence threshold or time window is invented.

## 5. Divisions, tiers and visible rank

Ranked may later display divisions or badges as a presentation of a rating band. Gate 4.6 does not define names, order, number of divisions, icons, colors, score ranges or promotion thresholds.

Keep three systems separate:
1. **Progression tier:** existing 21 XP tiers from Rekrut through Penghargaan V.
2. **Ranked division:** optional presentation band derived from an approved Ranked rating policy.
3. **Leaderboard position:** snapshot position under Gate 4.4.

A player may have progression tier, Ranked division and leaderboard position that differ. No system may silently write one into another. Cosmetics, paid items, diamond balance, social popularity and campaign completion cannot buy a competitive division.

Displayed division must be derived server-side from the active policy revision. Client-side cached badge is presentation only and cannot authorize queue entry, reward, matchmaking or competitive status.

## 6. Promotion, demotion and protection against rank manipulation

Promotion/demotion rules must be explicit, versioned and deterministic before launch. Open decisions include:
- Rating thresholds or qualification conditions for promotion/demotion.
- Whether a buffer/protection zone exists around division boundaries.
- Whether consecutive results or a minimum sample are required.
- Whether provisional players can promote/demote.
- Whether decay or inactivity affects division.
- Whether end-of-season placement is separate from mid-season changes.
- How corrections and sanctions affect displayed division.

No hidden or arbitrary rank changes. A rank transition must carry prior/new rating revision, policy version, source match references, server timestamp and reason category. Repeated event delivery must not repeat a promotion reward or notification.

Do not demote or punish a player based only on an unverified client report, risk score or a match that is later voided. Corrected source results trigger audited recalculation; player-facing history should explain that a result/rating was corrected without exposing private anti-cheat evidence.

## 7. Ranked match lifecycle and result handling

Before queue:
- Validate account/session, playlist, eligibility, party revision, block/sanction restrictions and current queue state.
- Create one idempotent server-owned ticket bound to playlist revision, account/party membership revision and approved region constraints.
- Reconcile cancellation, reconnect and duplicate queue requests to the same canonical ticket.

At allocation:
- Revalidate all members and ticket revisions.
- Require healthy dedicated server capacity.
- Match Authority locks exactly 10 unique human accounts for standard 5v5, five per faction.
- No silent bot fill, duplicate account, client-selected faction or client roster override.
- If constraints cannot be satisfied, keep waiting or fail safely according to approved timeout policy.

At match completion:
- Match Authority accepts only authenticated dedicated-server events and finalizes the result.
- Rating Authority processes the finalized result idempotently under the correct playlist/rating policy revision.
- Unfinalized, disputed, voided, incomplete or unverified result must not cause a confirmed rating update.
- A server crash, outage, draw, remake, disconnect or forfeit requires an explicit terminal-state policy; never invent a winner.

## 8. Disconnects, remakes, cancellations and penalties

A disconnect policy must distinguish at least:
- Verified server-side outage or match-server failure.
- Client network loss or app suspension.
- Voluntary leave/forfeit.
- Queue dodge before roster lock.
- Failure to connect or load.
- Reconnect within an approved grace process.
- Match invalidation or remake by Match Authority.

Possible responses such as no-contest, remake, result finalization, queue restriction or competitive penalty require explicit product policy. No timer, penalty duration, grace period or rating deduction is set here.

A player must not receive a confirmed loss solely because a client UI timed out or because the client claims a disconnect. Match Authority determines match terminal state; moderation policy determines sanctions. Rating Authority consumes only that trusted final state.

## 9. Party rules and ranked integrity

Party admission, size and matchmaking constraints require approval. Party Authority owns membership and revision; Ranked queue must revalidate membership before allocation. Potential policy choices include solo-only, limited-size parties, full premades, role restrictions or matching against similar party composition.

No maximum party size, split policy, party MMR aggregation or solo/party queue split is invented. If party splitting is ever permitted, communicate it before queue acceptance and have Match Authority assign the final roster. A party invitation or friendship does not bypass Ranked eligibility.

## 10. Season transition and rank history

Ranked season lifecycle follows Gate 4.4 Season Authority. The following need one coordinated decision across Gate 4.4, 4.5 and 4.6:
- Season calendar and playlist availability.
- Rating carryover, reset, recalibration or placement.
- Whether division display is frozen during review.
- End-of-season finalization and dispute/correction window.
- Archived season rating/division and leaderboard snapshot.
- Reward eligibility, catalog and fulfillment authority.

Lifetime rating history, season rating history, XP progression and career statistics remain separate. Season rollover must not erase lifetime progression or mutate prior immutable season snapshots. No season duration, reset percentage, reward or reward value is defined.

## 11. Ranked rewards and economy safety

Ranked rewards are not active by this design. If later approved:
- Reward catalog and eligibility must be versioned and announced.
- Only finalized season standings and eligible account state may produce a reward.
- Store/Inventory Authority grants items; Progression Authority grants XP; Wallet alone credits diamonds.
- Mission/Achievement diamond source restrictions remain unchanged; do not reuse TopUp or TournamentPrize as a workaround.
- All existing TopUp and tournament reward diamonds remain transferable under the established global rule, with provenance audit.
- Ranked division, MMR or leaderboard position cannot directly mint client-side currency or inventory.
- Reward issuance must be idempotent, auditable and reversible only through owning authority's correction process.

No reward type, diamond amount, item, deadline or monetary value is invented.

## 12. Player communication, privacy and support

Before queue acceptance, show the authoritative playlist and consequence policy. During placements, show provisional state without exposing hidden rating uncertainty unless product policy permits. After match, show only finalized result/rating change; label pending/void/disputed state accurately.

Ranked history and public profile fields follow Gate 3.4 privacy and Gate 4.4 visibility policy. Do not reveal internal account IDs, exact MMR formula parameters, anti-cheat thresholds, private reports, session/device data, precise location, chat/voice or payment details.

Support Center may receive a ranked dispute ticket but cannot directly edit rating, declare a winner or remove a sanction. It routes the case to Match, Rating or Moderation Authority. Corrections are audited and appealable.

## 13. Proposed API and service contracts — not deployed

Possible read endpoints:
- `GET /v1/ranked/playlists`
- `GET /v1/me/ranked-status?playlist_id=...`
- `GET /v1/me/ranked-history?playlist_id=...`
- `GET /v1/me/placements?playlist_id=...`

Possible queue operations are owned by Matchmaking Authority and must bind authenticated principal, playlist revision, party revision and idempotency key. No client endpoint may set rating, division, placement outcome, match result, reward or eligibility.

Rating/placement writes are service-to-service only. Public display uses approved profile fields. API response must distinguish unavailable, provisional, active, suspended, pending result and finalized state without leaking internal moderation details.

## 14. Acceptance checklist — NOT RUN

- [ ] Ranked playlist catalog and version ownership approved.
- [ ] Ranked is separated from casual, private, campaign and tournament rating rules.
- [ ] Eligibility is checked server-side and revalidated at allocation/roster lock.
- [ ] Placement policy, sample requirements and provisional state approved.
- [ ] Division catalog, promotion/demotion thresholds and protection rules approved.
- [ ] Progression 21 tiers, MMR, division and leaderboard position remain separate.
- [ ] Standard 5v5 roster is exactly 10 unique humans, five per faction, with no silent bot substitution.
- [ ] Party admission, party size, premade matching and split behavior approved.
- [ ] Disconnect, outage, reconnect, forfeit, remake and no-contest policies approved and tested.
- [ ] Only finalized trusted Match Authority results update rating and placement.
- [ ] Season carryover/reset, finalization, archive and reward rules aligned with Gate 4.4/4.5.
- [ ] Rank transitions are versioned, idempotent, auditable and correction-safe.
- [ ] Public UI respects privacy and never exposes internal anti-cheat evidence.
- [ ] Support cannot directly edit rating, winner, reward or sanction.
- [ ] Abuse, fairness, replay, concurrency, privacy, security and load tests pass.
- [ ] Unity compile, Play Mode, Android build/device and real online ranked 5v5 tests pass before release.

## 15. Open product decisions

Playlist catalog/mode/map pool; ranked eligibility; placement requirement/count/calibration; division names/count/ranges; promotion/demotion/buffer; inactivity/decay; party limits/aggregation/splitting; queue expansion/region/latency; disconnect/forfeit/remake; season dates/carryover/reset; rank visibility/opt-out; reward catalog and fulfillment; support/appeal workflow; provider, SLO, budget and operational ownership. No numeric values or rules are invented.

## 16. Verified status and exit criteria

- [x] Gate 2.4, 2.5, 2.6, 2.9, 1.8, 4.2, 4.4 and 4.5 authority boundaries reviewed.
- [x] Ranked playlist, placement, division, promotion/demotion, disconnect, party, season and reward boundaries documented.
- [ ] Ranked product decisions and policy revisions approved — pending.
- [ ] Playlist catalog, Rating Authority ranked lifecycle and queue integration implemented — not done.
- [ ] Placement and promotion/demotion calculation implemented — not done.
- [ ] Matchmaking, roster lock and disconnect/reconnect integration implemented — not done.
- [ ] Ranked UI, player history and support dispute integration implemented — not done.
- [ ] Fairness, abuse, privacy, security, replay, concurrency and load tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and real online ranked 5v5 tests — not run.

**Gate 4.6 is documentation and integration contract only. No live Ranked Mode, placement, promotion/demotion or online ranked 5v5 is claimed.**


## Addendum — Ranked season reward fulfillment Gate 4.7

Gate 4.6 hanya menetapkan ranked lifecycle; hadiah season/milestone mengikuti Gate 4.7. Hanya final season snapshot dan trusted finalized milestone dapat memicu reward intent. Reward Orchestrator tidak mengubah rating/division/season standings dan tidak grant reward langsung. Owning authority memvalidasi setiap fulfillment. Lihat `Docs/RANKED_SEASON_COMPETITIVE_MILESTONE_REWARDS_DISTRIBUTION_INTEGRITY_GATE_4_7.md`. Tidak ada ranked reward runtime.


## Addendum — Ranked season rollover Gate 4.8

Ranked playlist hanya menerima ticket pada season ACTIVE dan policy revision yang berlaku. Closing menghentikan admission baru; match berjalan tetap terikat season ID/ruleset saat allocation/roster lock. Soft reset, carryover, placement dan rank decay tidak otomatis; seluruhnya menunggu policy Rating Authority. Lihat `Docs/COMPETITIVE_SEASON_CALENDAR_RESET_SOFT_RESET_RANK_DECAY_HISTORICAL_ARCHIVE_GATE_4_8.md`. Tidak ada rollover/reset runtime.


## Addendum — Ranked match abandonment and reconnect policy Gate 4.9

Ranked eligibility and playlist rules must incorporate server-authoritative reconnect and match-validity state. A disconnect is not automatically abandonment; no loss, rating penalty or restriction without finalized Match Authority result and approved policy. Standard ranked match remains 10 unique human players, 5 per faction, without silent bot substitution. Lihat `Docs/RANKED_MATCH_INTEGRITY_DISCONNECT_PENALTIES_RECONNECT_AFK_FAIR_PLAY_GATE_4_9.md`. Tidak ada ranked enforcement runtime.
