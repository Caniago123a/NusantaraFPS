# NusantaraFPS — Match Result Finalization, Match History & Competitive Integrity Audit (Section 121)

Date: 2026-12-27
Repository: Caniago123a/NusantaraFPS
Branch: feature/faksi-skenario-nusantara

## Scope and status

This is a documentation/security-contract audit extending Sections 119–120. It defines the trust boundary from authoritative match finalization into persistent history and competitive progression. It is not a backend implementation or runtime test report.

## Existing source evidence

Inspected:
- `Assets/Scripts/Match/TeamDeathmatchManager.cs`
- Section 120 Match Authority audit and acceptance matrix
- Master Project Bible Sections 29–30

The current `TeamDeathmatchManager` is a local Unity prototype:
- Scores, K/D/A, assists, timer, running/finished flags and elimination guard live in process memory.
- `FinishMatch()` derives a local winner from local scores and invokes a Unity event.
- It has no authenticated server identity, durable match record, immutable result store, transaction boundary, history persistence, leaderboard/rank/XP integration or cross-process idempotency.
- The configured local timer and score limit are prototype settings, not approved authoritative competitive rules.
- A local finish event is not proof that an online match was authoritatively finalized.

## Required authoritative finalization contract

1. Match Authority is the only authority permitted to finalize a competitive match. It uses trusted session-to-canonical-account mapping, locked match roster/team assignment, approved mode rules and server-accepted combat event history.
2. Client winner, score, duration, K/D/A, assists, roster, placement, timestamps, screenshots and Unity callbacks are untrusted claims. They cannot create or amend a final result.
3. Finalization must bind to one exact match identity and one authoritative match lifecycle/state revision. The finalization decision must be derived from accepted server state, not a client summary.
4. The finalized record is immutable. Corrections, if ever authorized by a separately approved process, must be attributable, linked to the original record and preserve original evidence; no silent overwrite.
5. Repeated finalization requests and retries after timeout resolve to the same logical result. Duplicate requests cannot create multiple finalized records or repeat downstream effects.
6. If persistence/commit outcome is unknown, retain a pending/reconcilable state. Do not report success without durable evidence, create a second finalization or guess the winner.
7. Events arriving after the finalization boundary cannot change score, winner, roster, duration, statistics or evidence. Late events are rejected or retained as non-result audit evidence under an approved policy.
8. Cancellation, disconnect, draw/tie, incomplete match, server failure and abandonment must use explicitly approved lifecycle outcomes. No default winner or competitive treatment is invented by this audit.

## Final result integrity and evidence

- Result data must be sourced from server-owned match state, locked participant/roster records and accepted event history.
- Each participant's canonical account mapping is resolved by trusted Identity at match admission and retained as immutable match evidence. Public Player ID/display name is presentation data only.
- Result integrity must preserve match identity, mode/ruleset revision, roster/team snapshot, authoritative final score/outcome, participant statistics and lifecycle evidence as defined by a future approved contract. This list is a requirement checklist, not a finalized DTO/schema.
- The result must be correlated with its finalization decision and source state revision so downstream consumers can verify provenance.
- Internal account IDs, provider subjects, session credentials and secrets must not leak into public history or leaderboard DTOs.
- Reconciliation must detect missing, duplicate, conflicting, orphaned or mismatched finalization records without silently rewriting the source record.

## Match history contract

- Persistent match history accepts only a trusted finalized result reference/record from Match Authority.
- A client cannot create history rows, choose another account as owner, change participant stats, forge outcome, or replay a result into a different account.
- Each participant's history association derives from the locked roster and trusted canonical Identity mapping, not a client-supplied account/player ID.
- History writes are idempotent per finalized match and participant. Retries, reconnects, duplicate delivery and worker restarts cannot create duplicate appearances or alter an existing result.
- Private history access is scoped to the authenticated canonical account; public/party-facing summaries expose only fields approved for that audience.
- Corrections and removals require a separately approved, audited policy; no retention duration, deletion right, appeal window or moderation rule is invented here.

## Competitive progression and leaderboard consumers

- Leaderboard, rank, XP, season progression and tournament evidence consume only the same trusted finalized result, never live client statistics or independently recalculated client claims.
- Each consumer needs its own idempotent application/reconciliation boundary keyed to the finalized result identity (exact key format remains unapproved).
- A result must not be applied twice because of queue retry, timeout, reconnect, consumer restart or duplicate event delivery.
- Conflicting result versions, missing participant mapping or unverifiable provenance must be quarantined/pending rather than partially applied.
- Rank/XP/leaderboard updates must be traceable to the source finalized result and the approved ruleset/revision used at application time.
- Tournament awards remain governed by Section 117: locked roster, published prize policy, finalized trusted evidence, recipient integrity and Wallet's durable settlement receipt. A match result alone does not directly credit tournament diamonds.
- Ordinary matches award no diamonds. No match history, leaderboard, rank or XP event may create wallet credit.

## Operational and security controls

- Keep append-only or tamper-evident decision/audit evidence for finalization, history ingestion, progression application, rejection and reconciliation.
- Restrict result correction authority; support/admin tools must not silently edit finalized score, winner, participant or stats.
- Monitor duplicate finalization, late-event attempts, identity mismatch, consumer lag, missing history, duplicate progression and reconciliation gaps. Alert thresholds and sanctions require separate approval.
- Public DTOs/logs must not disclose provider secrets, Nusantara game-session credentials, internal account IDs or provider subjects.

## Required release gates

1. Authenticated Match Authority and canonical participant/roster binding.
2. Server-derived outcome from accepted event history and approved ruleset.
3. Immutable, durable, idempotent finalization with unknown-outcome recovery.
4. Late-event rejection and deterministic lifecycle/cancellation policy.
5. Idempotent, identity-safe per-participant match history.
6. Leaderboard/rank/XP consumers verify finalization provenance and deduplicate.
7. Tournament consumer reconciles with Section 117 award manifest; no direct match-to-wallet path.
8. Audit, correction controls and missing/duplicate/conflict reconciliation.
9. Concurrency, retry, process-restart, partial failure, stale session and end-to-end 5v5 staging tests.
10. Android client verification against the trusted service before production claims.

## Explicitly unresolved — do not invent

- Final result DTO/schema, field names, identifiers and API endpoints.
- Database, transaction/outbox/queue design, retention and idempotency-key format/duration.
- Tie/draw, cancellation, disconnect, abandonment, incomplete match and server-failure outcomes.
- Authoritative match completion conditions, score/time rule, tie-breaker and overtime.
- Rank algorithm, rating changes, XP amounts, season rules, leaderboard ordering and reset policy.
- History retention/deletion/privacy visibility and correction/appeal windows.
- Tournament prize amounts/splits and settlement policy beyond the already approved Section 117 gates.
- Monitoring thresholds, anti-cheat score, automatic penalties and sanction/appeal policy.

## Status

**AUDIT / SECURITY CONTRACT ONLY.** No Match Authority service, persistent result store, match-history backend, leaderboard/rank/XP service, queue/consumer, database transaction or correction console was implemented. No Unity compilation, EditMode/PlayMode tests, staging concurrency/recovery test, Android build or live 5v5 verification is claimed.
