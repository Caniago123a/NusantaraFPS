# NusantaraFPS — Competitive Matchmaking Rating (MMR), Skill Rating & Matchmaking Fairness Gate 4.5

**Status: matchmaking skill-rating and fairness design contract only. No MMR formula, queue runtime, rating service, team balancer or live online 5v5 is claimed.**

## 1. Purpose and authority boundaries

Gate 4.5 defines how a future competitive matchmaking system may estimate skill, form fair teams and update rating after trusted matches.

- Matchmaking Authority owns queue admission, tickets, candidate selection and allocation (Gate 2.5).
- Party Authority owns pre-match party membership and membership revision (Gate 2.4).
- Match Authority locks the final 10-player roster, assigns GARUDA/RAJAWALI and finalizes results.
- Dedicated Match Server supplies authoritative simulation events; client inputs/scoreboard are not result authority (Gate 2.6).
- Rating Authority owns rating state, calculation policy, provisional status, history and idempotent updates.
- Leaderboard Authority publishes ranking snapshots; leaderboard rank is not matchmaking rating (Gate 4.4).
- Progression Authority owns the 21-tier XP progression; these tiers are not MMR or skill rating (Gate 4.2).
- Tournament Authority owns tournament eligibility/results; tournament play is not automatically included in ordinary ranked rating.

No provider, formula or runtime is selected by this contract.

## 2. Rating concepts and separation

The product may later expose an internal matchmaking skill estimate, a public-facing competitive rating, a provisional confidence state and a separate leaderboard position. These concepts must not be conflated.

- **MMR/skill estimate:** matchmaking input used to estimate competitive ability.
- **Displayed rating:** optional user-facing representation only after formula and privacy policy approval.
- **Leaderboard rank:** position in a published board snapshot under Gate 4.4.
- **Progression tier:** one of the existing 21 XP tiers; unrelated to MMR.
- **Matchmaking ticket:** temporary queue request, not rating identity.
- **Party rating:** any party-level aggregation is a separate policy decision; never assume simple average.

Rating values, units, starting values, uncertainty, tier bands and public display are deliberately unspecified.

## 3. Rating input eligibility

Only a completed, finalized, verified competitive result from Match Authority may trigger rating calculation. Inputs must be bound to:
- Authenticated internal game account IDs resolved server-side.
- Locked roster of exactly 10 unique players for standard 5v5 and authoritative GARUDA/RAJAWALI assignment.
- Supported ranked playlist and applicable policy/season revision.
- Authenticated dedicated-server match result accepted by Match Authority.
- Unique match ID, result revision and participant records.
- Explicit terminal result status and any approved correction/dispute status.

Exclude local practice, bots, tutorial, custom/private rooms unless separately approved, incomplete matches, voided results, unverified event streams, client-submitted outcomes, duplicate/replayed events and matches not eligible under the ranked playlist policy. Disconnects, forfeits, server crashes, remakes, draws, abandoned matches and disputed results need explicit policy; do not infer a win/loss.

A tournament result must not change ordinary ranked MMR unless a separately approved cross-mode policy defines this.

## 4. Rating algorithm — pending approval

This gate does not choose Elo, Glicko, TrueSkill or another model. It does not invent:
- Initial rating, rating floor/ceiling, K-factor or update size.
- Uncertainty/deviation, volatility or confidence parameters.
- Win/loss/draw outcome model or team-vs-team expected result.
- Individual contribution, objective, kill/death or performance weighting.
- Placement matches, provisional duration or calibration count.
- Streak modifiers, inactivity decay, seasonal reset/carryover or party adjustment.
- Rating display precision, divisions, promotion/demotion thresholds or tie-breaks.

Before implementation, product and engineering must approve a versioned policy with mathematical definition, input schema, deterministic test vectors, simulation results, exploit analysis, migration and rollback plan. The model should reward reliable competitive outcomes and avoid incentives for stat farming, intentional losses, queue dodging or manipulation. Team result is authoritative; individual metrics may only be inputs if explicitly approved, trusted and abuse-resistant.

## 5. Team formation and fairness

For standard online 5v5:
- Exactly 10 unique eligible human accounts must be locked into two teams of five.
- Match Authority, not client, assigns GARUDA and RAJAWALI.
- No silent bot substitution or duplicate account placement.
- Team balancing may consider approved skill estimate, rating uncertainty, party constraints, latency/region and queue age, but each input and trade-off needs an approved policy.
- Balance objective, acceptable team-strength gap, role/party constraints and fallback behavior remain open.
- The system must not promise perfectly equal matches; it should report/measure fairness using approved offline metrics.
- If no acceptable candidate or healthy server capacity exists, queue remains waiting/cancels safely rather than forcing a poor allocation.

Private rooms and custom games remain separate from ranked rating by default until an explicit policy is approved. Quick Match casual queue must not silently modify ranked MMR.

## 6. Party and premade group handling

Party membership and revision are authoritative under Gate 2.4. A queue ticket binds to a canonical party membership revision. Before allocation, revalidate membership, leader/authorization, block/privacy, sanctions, eligibility, capacity and ticket state.

Party fairness decisions remain open:
- Whether parties can enter ranked queue and maximum party size.
- Whether parties are matched against comparable premade groups.
- How party skill is estimated (average, highest member, distribution or another approved method).
- Whether parties may be split to achieve fair teams.
- How solo/duo/group queues are separated or combined.
- How a member leaving, joining or disconnecting affects ticket and rating.

Never split or retain a party silently contrary to an explicit product policy. Any party aggregation formula must be tested against boosting and rating exploitation.

## 7. Queue expansion, region and latency

Gate 2.5 owns queue tickets and allocation. Search expansion may gradually relax approved skill/latency constraints as wait time grows, but exact schedule and limits are not set here.

- Candidate region selection must follow approved region policy and actual measured latency.
- Do not infer region from device locale, public IP display or precise geolocation without policy and consent.
- Avoid matching players into unplayable latency conditions solely to shorten queue.
- Region changes, cross-region fallback, party region compatibility and server capacity require explicit rules.
- Queue expansion cannot bypass ranked eligibility, roster validation, block/sanction constraints or dedicated server health.
- Queue timeout, cancel/requeue and reconnect must be idempotent and reconcile the same ticket.

No ping threshold, expansion interval, region list, queue timeout or capacity value is invented.

## 8. Rating lifecycle, seasons and corrections

Rating Authority stores versioned rating state and append-only update history. Each update binds match ID, result revision, rating policy version, prior state revision, new state revision and calculation provenance.

- One finalized match result may affect a player rating at most once per policy application.
- Duplicate delivery is idempotent; conflicting event revisions are quarantined for reconciliation.
- Reversal/correction uses an audited compensating recalculation, never direct client edits.
- Season rollover behavior (carryover, partial reset, placement recalibration or full reset) is a product decision and must align with Gate 4.4 season policy.
- Lifetime skill history, season rating and current matchmaking estimate should remain distinguishable.
- A leaderboard snapshot consumes only approved published rating/metrics; leaderboard position must not feed back into MMR.
- Progression XP and tier history are not reset or modified by MMR updates.

No season duration, reset percentage, decay rate or correction deadline is set.

## 9. Fair play, anti-abuse and player protection

Threats include boosting, win trading, collusion, smurfing, alternate accounts, intentional feeding, queue dodging, party manipulation, disconnect abuse, region hopping and rating farming.

- Use trusted server events and account/party/match provenance.
- Risk signals inform investigation; they are not proof and must not alone cause permanent sanctions or irreversible rating confiscation.
- Detect suspicious patterns across repeated matches without exposing thresholds to clients.
- Human review, proportional action, audit and appeal are required for consequential sanctions.
- Avoid punitive treatment for verified server outage or client connectivity faults without an approved disconnect policy.
- Account recovery, session security, block/report and moderation continue to follow existing authorities.
- Never expose private anti-cheat evidence, internal risk score or hidden rating inputs in public profile/leaderboard.

Thresholds, retention, reviewer SLA and appeal windows remain open.

## 10. Proposed service contracts and API boundaries

Proposed internal contracts, not deployed:
- Rating Authority consumes a trusted finalized match-result event.
- Rating Authority returns an idempotent rating-update receipt keyed by match/result revision and policy version.
- Matchmaking Authority requests a bounded skill estimate for candidate search and team formation.
- Matchmaking Authority submits a proposed roster; Match Authority validates and locks the authoritative roster.
- Player-facing read model may expose current rating/provisional state only after public display policy approval.

Possible future read endpoints:
- `GET /v1/me/competitive-rating?playlist=...`
- `GET /v1/me/competitive-rating/history?playlist=...`
- `GET /v1/competitive-playlists`

No public endpoint may accept client-submitted rating, match outcome, skill estimate, eligibility or team assignment. Rating write APIs must be service-to-service authenticated and inaccessible to the Android client. Public values must respect Gate 3.4 profile privacy and Gate 4.4 leaderboard visibility.

## 11. Fairness measurement and quality assurance

Before launch, use offline simulation and controlled tests to evaluate:
- Expected skill gap between teams under the approved model.
- Match outcome calibration and rating convergence.
- Queue wait time versus fairness trade-off.
- Party-size and premade-group fairness.
- New-player provisional placement and smurf detection.
- Region/latency distribution and cross-region impact.
- Rating inflation/deflation, season transitions and population shifts.
- Robustness to disconnects, draws, remakes, corrections and duplicate events.
- Exploit resistance for win trading, intentional losses and stat padding.

Metric definitions, acceptable thresholds, sample sizes and release gates must be approved; none are invented here. A/B tests must not expose players to materially unfair or deceptive ranked conditions.

## 12. Acceptance checklist — NOT RUN

- [ ] Rating Authority and Matchmaking Authority ownership are separated from Match Authority.
- [ ] Only finalized verified eligible competitive match results update MMR.
- [ ] Standard ranked 5v5 locks exactly 10 unique eligible humans, five per faction.
- [ ] Client cannot submit rating, result, team assignment or eligibility.
- [ ] Algorithm, parameters, team balance objective and deterministic test vectors are approved.
- [ ] Progression 21 tiers, XP, leaderboard rank and tournament placements remain distinct.
- [ ] Private/custom/casual queue rating behavior is explicit and tested.
- [ ] Party membership revision, group constraints and party balancing are explicit.
- [ ] Queue expansion, latency, region and capacity behavior are measured and approved.
- [ ] Duplicate events, replay, conflicting revisions, corrections and season transitions are idempotent/audited.
- [ ] Fairness simulation, calibration, wait-time and exploit tests pass.
- [ ] Anti-abuse review, privacy, sanctions and appeal safeguards are implemented.
- [ ] Reconnect, cancellation, server failure and disconnect policies are tested.
- [ ] Security, concurrency, load and online integration tests pass.
- [ ] Unity compile, Play Mode, Android build/device and real 5v5 tests pass before release.

## 13. Open product decisions

Rating model and parameters; ranked playlist definition; eligibility and placement; public rating visibility; party size/party aggregation/splitting; team-balance objective; queue expansion; region and latency limits; disconnect/remake/draw policy; season carryover/reset; corrections and appeals; fairness metrics and release thresholds; provider, SLO, cost and operational ownership. No values are invented.

## 14. Verified status and exit criteria

- [x] Gate 2.4, 2.5, 2.6, 2.9, 1.8, 4.2 and 4.4 authority boundaries reviewed.
- [x] MMR separation, trusted result eligibility, 5v5 roster rules, party fairness, queue expansion, privacy and anti-abuse contracts documented.
- [ ] Rating model and parameters approved — pending.
- [ ] Ranked playlist, party policy, region/latency and disconnect rules approved — pending.
- [ ] Rating Authority and matchmaking integration implemented — not done.
- [ ] Team balancer, queue expansion and region allocation implemented — not done.
- [ ] Fairness simulation, exploit, security and load tests run — not run.
- [ ] Android ranked queue/rating UI implemented — not done.
- [ ] Unity compile, Play Mode, Android build/device and real online 5v5 tests — not run.

**Gate 4.5 is documentation and integration contract only. No live MMR, rating engine, ranked matchmaking or operational online 5v5 is claimed.**


## Addendum — Ranked playlist and placement lifecycle Gate 4.6

Gate 4.6 menggunakan Rating Authority Gate 4.5 untuk MMR, provisional state dan history. Ranked playlist menentukan policy context; placement adalah calibration state, bukan progression tier. Division/promotion/demotion hanya diturunkan server-side dari policy revision yang disetujui. Ranked queue tetap melalui Matchmaking Authority dan Match Authority lock roster 5v5. Casual/private/tournament tidak otomatis mengubah Ranked MMR. Placement count, formula, division threshold dan season recalibration belum ditetapkan. Lihat `Docs/RANKED_MODE_COMPETITIVE_PLAYLIST_PLACEMENT_PROMOTION_DEMOTION_GATE_4_6.md`. Tidak ada ranked runtime.


## Addendum — MMR/division are not reward fulfillment authority Gate 4.7

Rating Authority memasok state MMR/division yang authoritative dan versioned, tetapi tidak mengeluarkan item, XP atau diamond. Reward hanya mengikuti source finalization dan catalog policy Gate 4.7; division/rating tidak boleh client-submitted. Corrections mengikuti audited source revision dan owning reward authority. Lihat `Docs/RANKED_SEASON_COMPETITIVE_MILESTONE_REWARDS_DISTRIBUTION_INTEGRITY_GATE_4_7.md`. Tidak ada reward runtime.


## Addendum — Rating state across competitive seasons Gate 4.8

Rating Authority harus membuat state season baru berdasarkan versioned policy yang disetujui; season rollover tidak boleh diam-diam mengubah historical rating/standings. Soft reset/carryover formula, placement dan decay masih open. Rank decay tidak aktif sampai policy terpisah disetujui. Lihat `Docs/COMPETITIVE_SEASON_CALENDAR_RESET_SOFT_RESET_RANK_DECAY_HISTORICAL_ARCHIVE_GATE_4_8.md`. Tidak ada rating reset runtime.


## Addendum — Rating consequences require finalized match integrity Gate 4.9

Rating Authority may apply ranked consequences only from trusted finalized Match Authority outcomes under the relevant versioned policy. Disconnect signals, AFK risk, reports and client declarations do not independently update MMR. Invalid/disputed matches are excluded until resolved. Lihat `Docs/RANKED_MATCH_INTEGRITY_DISCONNECT_PENALTIES_RECONNECT_AFK_FAIR_PLAY_GATE_4_9.md`. Tidak ada penalty/rating runtime.
