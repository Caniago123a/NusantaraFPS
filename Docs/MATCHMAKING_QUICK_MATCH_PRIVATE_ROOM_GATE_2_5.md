# NusantaraFPS — Matchmaking Queue, Quick Match & Private Room Integration Gate 2.5

**Status: design/security contract only.** This gate specifies queue tickets, Quick Match lifecycle, matchmaking allocation and private-room boundaries. It does not implement or prove a live matchmaking service, authoritative server, private-room service, online 5v5, Unity build or Android test.

## 1. Authority boundaries

- Matchmaking Authority owns queue admission, ticket lifecycle, candidate selection and allocation orchestration.
- Party service (Gate 2.4) owns canonical party membership and membership revision.
- Match Authority (Gate 0.8) owns authoritative match creation, final roster, faction assignment, roster lock, match lifecycle, trusted results and finalization.
- Room Authority owns private-room creation, access, settings, room membership and room lifecycle.
- Identity/session service owns verified account/session state.
- Moderation/social services (Gates 2.1–2.3) supply current block, sanctions, communication restrictions and privacy policy.
- Client UI is an untrusted requester. It cannot choose opponents, assign faction, declare a match started, submit trusted results or mint room/queue credentials.

A queue ticket, party ID, invitation ID, room code or notification is not a match credential and does not replace server authorization.

## 2. Quick Match request and admission

The client requests a playlist/mode using its authenticated session and, if grouped, canonical party ID plus expected membership revision. Server resolves the requester and all party members.

Admission validates:
- Active verified session for every member; no expired/revoked/cross-account session.
- Current party state/revision, member eligibility and one-active-party constraints from Gate 2.4.
- Account state, bans/suspensions, matchmaking restrictions and applicable age/region/legal policies.
- Playlist availability, party size limits, skill/rank eligibility only if approved, network/region policy only if approved.
- No conflicting active queue ticket, room reservation or match membership.
- Any tournament queue uses Tournament Authority and its own eligibility/roster/settlement lifecycle; Quick Match must not masquerade as tournament entry.

Reject with stable machine-readable reason codes and safe localized messages. Do not leak private moderation evidence, other players' identities or hidden matchmaking scores.

## 3. Queue ticket lifecycle

Proposed states:
- REQUESTED: admission request received; not yet admitted.
- QUEUED: one active ticket is accepted for a fixed party membership revision and playlist.
- MATCH_FOUND: a candidate allocation is reserved pending final validation.
- ALLOCATING: Match Authority/hosting allocation is in progress.
- READY_CHECK: optional product feature; not enabled by assumption.
- ASSIGNED: authoritative match and roster references are committed.
- CANCEL_PENDING: cancellation requested but not yet reconciled.
- CANCELLED: server confirms ticket removal and no allocation remains.
- EXPIRED: server timeout ended the ticket.
- REJECTED: admission or allocation failed with reason.

Transitions are server-owned, atomic, revisioned and idempotent. Retries with the same idempotency key return the same logical ticket/result. A second active ticket for the same player or party is rejected unless a future explicit multi-queue policy is approved.

Ticket is bound to requester, canonical party revision, playlist, server timestamps and policy version. Client cannot alter members, region, skill, party size, priority, state or ticket owner after admission.

## 4. Cancellation, timeout and reconnect

- Cancel is a request, not immediate proof of cancellation. Client displays pending until authoritative confirmation.
- If candidate allocation already committed, cancellation returns a conflict or defined recovery result; it must not leave both a live match and a cancelled ticket.
- Queue timeout, service restart and provider outage reconcile ticket state against durable allocation state.
- Reconnect reads current server ticket; it must not create a second ticket.
- Account switch invalidates local cached ticket controls; server still binds ticket to original authenticated account.
- Party membership changes while queued follow Gate 2.4 freeze/cancel policy. No silent roster mutation.
- Exact queue timeout, reconnect grace, retry windows and cancellation cutoff remain open product/operational decisions.

## 5. Match search and allocation policy

Candidate selection may consider playlist, party size, approved skill/rank bands, region/latency, wait time, platform/input fairness and anti-abuse constraints. No scoring formula, MMR, rank weighting, region guarantee or wait-time target is approved in this gate.

- Use server-observed data and approved policy versions, not client-declared skill or ping.
- Avoid exposing exact hidden rating, opponent search pool or anti-abuse signals.
- Party keep-together/splitting and cross-faction placement remain explicit open decisions from Gate 2.4.
- If no valid allocation exists, keep ticket queued or return a deterministic failure; never fabricate missing players.
- Bots are not silently substituted for human players in online 5v5 unless a separately approved playlist explicitly defines bot fill and disclosure.
- Local practice bots are not online matchmaking participants and do not produce trusted competitive results.
- Matchmaking cannot finalize match results, award XP/diamonds, issue tournament prizes or write leaderboard aggregates.

## 6. Match Authority handoff and 5v5 roster

Before assignment, Match Authority must validate the allocation and create a unique authoritative match record.

- Exactly 10 unique eligible player IDs and exactly 5 per faction for the standard 5v5 mode.
- GARUDA/Blue and RAJAWALI/Red assignment is server-controlled and balanced by approved policy; clients cannot choose or rewrite faction.
- Every roster member is bound to the correct authenticated session; no duplicate player, stale party membership or cross-match membership.
- Roster lock is atomic. If validation fails, allocation is aborted/reconciled and tickets return to a safe state or expire.
- Match server/host assignment must use the approved authoritative hosting design; a peer/listen host or Relay connection alone is not proof of server authority.
- Match Authority controls match start/end, combat events, disconnect/reconnect policy, results and finalization.
- Only finalized trusted results feed progression, K/D/A, leaderboard, achievements and tournament settlement.
- Queue assignment never implies match victory, XP, diamond credit or tournament reward.

## 7. Private Room Authority

Private rooms are a separate flow from Quick Match queue. Proposed room lifecycle:
- CREATED: room exists with server-generated opaque room ID and owner.
- OPEN: accepts authorized join requests under room settings.
- LOCKED: owner/authorized role has closed admission.
- START_PENDING: start requested; validation underway.
- MATCH_ASSIGNED: Match Authority accepted a valid match roster.
- CLOSED: room no longer accepts or authorizes members.

Room creation validates authenticated owner, account restrictions, mode availability and applicable capacity. Room settings, owner role, membership and access policy are server-owned.

- Room code, if enabled, must have sufficient entropy, expiry/rotation and rate limits. It is a discovery secret, not a substitute for authenticated authorization.
- Join requires server validation of account, room state, capacity, bans/blocks/privacy policy and any required invite/approval.
- Owner cannot bypass Match Authority roster constraints or start an invalid standard 5v5 match.
- Room owner transfer, kick, lock/unlock, reconnect grace, spectator policy and room code policy need explicit product decisions.
- Room may host noncompetitive custom play only under a separately specified mode; no untrusted client result is allowed to affect ranked stats, XP, tournament rewards or wallet.
- Private-room match results enter trusted progression only if Match Authority marks the mode eligible and finalizes its result under explicit policy.
- Room closure revokes room credentials and channel subscriptions; stale IDs/codes cannot reopen access.

## 8. Party, chat, voice and notification integration

- Queue request consumes Gate 2.4 canonical party membership revision. Queue ticket is not party membership.
- Party changes during queued/allocating state follow explicit freeze/cancel reconciliation; no ghost ticket.
- Party chat/voice channels follow current Party service membership; match team channels follow locked Match Authority roster.
- Room chat/voice channels follow Room Authority membership and fresh scoped credentials.
- Notifications are informational only; tapping does not auto-queue, accept room entry, accept invitation or join a voice channel.
- Block/privacy/sanction state is revalidated at admission and room join. Existing access is revoked according to policy when account or membership state changes.

## 9. Security, abuse and reliability

- Enforce idempotency, durable ticket/allocation state, atomic roster commit and outbox/reconciliation.
- Rate-limit queue spam, room creation, code guessing, join attempts, ready-check manipulation and repeated cancellation.
- Protect against queue dodging, party manipulation, account farming, collusion, region spoofing and reconnect/replay abuse.
- Use opaque IDs and avoid sequential room codes; do not expose hidden MMR or moderation signals.
- Monitor queue wait distribution, admission rejection categories, allocation failures, cancellation races, region latency and server capacity without logging secrets.
- Provider outage cannot corrupt wallet, inventory, progression, tournament settlement or already-authoritative match state.
- Define player-facing status and safe retry behavior for degraded service.

## 10. Proposed API/event boundaries — not deployed

Illustrative routes only:
- POST /v1/matchmaking/tickets — request Quick Match.
- GET /v1/me/matchmaking-ticket — retrieve current ticket.
- POST /v1/matchmaking/tickets/{ticketId}/cancel — request cancellation.
- POST /v1/private-rooms — create room.
- GET /v1/private-rooms/{roomId} — read authorized room state.
- POST /v1/private-rooms/{roomId}/join — request join.
- POST /v1/private-rooms/{roomId}/leave — leave room.
- POST /v1/private-rooms/{roomId}/settings — authorized settings update.
- POST /v1/private-rooms/{roomId}/start — request Match Authority validation and start handoff.

All mutations require verified session, server-side authorization, idempotency, revision/state validation and audit. These are proposals, not live endpoints.

## 11. Acceptance tests — NOT RUN

- [ ] Unauthenticated, expired, revoked and cross-account requests are rejected.
- [ ] Client cannot spoof ticket owner, party members/revision, playlist eligibility, skill, region, ticket state or match result.
- [ ] Duplicate queue requests with same idempotency key resolve to one ticket; conflicting active ticket is rejected.
- [ ] Queue admission revalidates party, sanctions, account state, playlist and existing match/room membership.
- [ ] Cancellation race with match allocation cannot create ghost ticket, duplicate match or contradictory status.
- [ ] Reconnect/account switch retrieves correct account-bound ticket and cannot duplicate queue entry.
- [ ] Party membership freeze/cancel reconciles queue ticket and allocation state.
- [ ] Matchmaking never invents missing players or silently inserts bots into standard 5v5.
- [ ] Match Authority atomically assigns exactly 10 unique eligible players, 5 per faction, and locks roster.
- [ ] Stale session, duplicate player, invalid party revision or failed hosting allocation aborts safely.
- [ ] Private-room code is high-entropy, rate-limited, revocable and never sufficient without authorization.
- [ ] Room join validates state, capacity, privacy, block, sanctions and current membership.
- [ ] Room owner cannot bypass Match Authority or trusted-result policy.
- [ ] Room close revokes credentials and stale channel access.
- [ ] Chat/voice access derives from canonical party/room/match membership.
- [ ] Notification tap does not auto-queue, auto-join or grant credentials.
- [ ] Queue/room abuse, replay, concurrency, outage and reconciliation tests pass before release.
- [ ] Unity compile, Play Mode, Android UI, reconnect, network and 10-player online 5v5 tests run before release.

## 12. Open decisions

- Supported playlist/mode list and quick-match eligibility.
- Queue timeout, cancellation cutoff, reconnect grace and retry policy.
- Skill/rank algorithm, balancing, region selection and latency targets.
- Party keep-together versus split policy and bot-fill policy (default: no bot substitution in standard 5v5).
- Ready-check behavior and acceptance timeout, if any.
- Hosting provider, authoritative server topology, region capacity and operational cost.
- Private-room capacity, room code format/expiry, owner succession, kick/lock and spectator rules.
- Which private-room modes count toward career stats/progression/leaderboards.
- Tournament matchmaking remains separate and governed by Tournament Authority.

Do not invent MMR formula, region promise, capacity, timeout, provider, price, bot-fill, or room policy.

## 13. Verified status

- [x] Gate 2.0–2.4 notification/social/party/chat/voice boundaries and Gate 0.8 Match Authority requirements reviewed.
- [x] Quick Match admission, queue lifecycle, cancellation/reconnect, allocation, authoritative 5v5 handoff and private-room boundaries specified.
- [ ] Matchmaking/Room Authority backend, durable queue, APIs and allocation worker implemented — not done.
- [ ] Authoritative dedicated match hosting selected/deployed — not done.
- [ ] Private-room service, room code security and UI implemented — not done.
- [ ] Automated queue, allocation, concurrency, abuse, outage and reconciliation tests run — not run.
- [ ] Unity compile, Play Mode, Android device, network/reconnect and 10-player online tests — not run.

**Gate 2.5 is a matchmaking/private-room design contract only. No live Quick Match, private-room service, authoritative 5v5 hosting or production deployment is claimed.**


## Addendum — Dedicated server allocation and combat authority Gate 2.6

Queue allocation must hand off a validated locked roster to an authenticated dedicated server instance. Matchmaking does not simulate combat or finalize results. Server readiness, match-scoped credentials, failure reconciliation and authoritative event handoff are required. Relay/peer connectivity alone is not proof of dedicated authoritative simulation. See `Docs/DEDICATED_MATCH_SERVER_NETWORK_COMBAT_AUTHORITY_GATE_2_6.md`. No server allocation or combat integration is implemented by this addendum.

## Addendum — Deployment capacity and queue backpressure Gate 2.7

Matchmaking allocation must respect the dedicated-server fleet's authenticated readiness and approved capacity bounds. Queue admission/backpressure must respond safely when no healthy capacity is available; it must not over-allocate, silently add bots or claim a match is ready before the server and roster are validated. Draining instances stop new allocations while existing matches follow the approved completion/failure policy. Capacity, region limits, queue thresholds, provider and cost ceilings remain open and must be measured/approved. No matchmaking capacity or deployment runtime is implemented by this addendum. See `Docs/SERVER_DEPLOYMENT_PIPELINE_BUILD_AUTOMATION_INFRASTRUCTURE_COST_CONTROL_GATE_2_7.md`.


## Addendum — Skill rating input and fair queue integration Gate 4.5

Matchmaking Authority boleh menggunakan bounded skill estimate dari Rating Authority sebagai salah satu input candidate search, setelah rating policy disetujui. Queue ticket tetap server-owned, idempotent dan terikat party membership revision. Queue expansion tidak boleh melewati eligibility, roster, block/sanction, region/latency atau healthy capacity checks. Standard 5v5 tetap 10 unique human accounts, tanpa silent bot substitution; Match Authority yang mengunci roster dan faction. Rating formula, wait-time expansion, latency thresholds dan party policy belum dipilih. Lihat `Docs/COMPETITIVE_MATCHMAKING_MMR_SKILL_RATING_FAIRNESS_GATE_4_5.md`. Tidak ada queue/rating runtime baru.


## Addendum — Ranked queue admission and playlist binding Gate 4.6

Queue ticket ranked harus mengikat authenticated principal, playlist ID/revision, party membership revision, idempotency key dan policy constraints. Eligibility diperiksa saat admission dan diulang sebelum allocation/roster lock. Standard 5v5 tepat 10 unique human accounts; no silent bot substitution. Casual/private queue tidak otomatis memengaruhi ranked rating. Timeout, disconnect, region/latency dan party policies tetap memerlukan keputusan eksplisit. Lihat `Docs/RANKED_MODE_COMPETITIVE_PLAYLIST_PLACEMENT_PROMOTION_DEMOTION_GATE_4_6.md`. Tidak ada ranked queue runtime.


## Addendum — Ranked disconnect handling at queue/match boundary Gate 4.9

Queue ticket and roster lock remain Matchmaking/Match Authority owned. Reconnect cannot mint a new ticket, change roster/faction or substitute bots in standard ranked 5v5. Matchmaking must honor Match Authority terminal state and reject stale match/season credentials. Disconnect/abandonment classification and any queue restriction follow Gate 4.9; no thresholds are assumed. Lihat `Docs/RANKED_MATCH_INTEGRITY_DISCONNECT_PENALTIES_RECONNECT_AFK_FAIR_PLAY_GATE_4_9.md`. Tidak ada enforcement runtime.


## Addendum — Tournament allocation is separate from casual matchmaking Gate 5.2

Tournament match allocation must consume an authorized tournament match ticket bound to event, bracket revision, match ID, arena/ruleset and locked roster. Casual Quick Match/private room queue state cannot admit or mutate tournament matches. Dedicated server capacity/allocation must be separately approved and fenced against duplicate active allocation. See Gate 5.2; no allocation integration is implemented.
