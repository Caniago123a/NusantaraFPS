# NusantaraFPS — Section 121 Match Result Finalization & Competitive Integrity Acceptance Matrix

All cases are release requirements. **NOT RUN** means no execution is claimed. Server-side cases require a trusted staging environment and multiple clients.

| ID | Area | Scenario | Expected result | Status |
|---|---|---|---|---|
| 121-01 | Authority | Client submits a winner/score summary as final result | Ignore/reject as authority; derive only from server state | NOT RUN |
| 121-02 | Identity | Client supplies another account ID for history ownership | Resolve participant from trusted session and locked roster | NOT RUN |
| 121-03 | Roster | Result contains an account not in the locked match roster | Reject/quarantine; no history/progression mutation | NOT RUN |
| 121-04 | Provenance | Finalization references unaccepted combat events | Reject; require authoritative event history | NOT RUN |
| 121-05 | Ruleset | Result uses client-selected score/time/tie-break rule | Use only approved server-owned ruleset revision | NOT RUN |
| 121-06 | Finalization | Same match is finalized repeatedly | One immutable logical final result | NOT RUN |
| 121-07 | Retry | Commit succeeds but response is lost; request retries | Return/reconstruct same result; no duplicate record | NOT RUN |
| 121-08 | Unknown outcome | Persistence result is uncertain after timeout | Pending/reconcile; no fabricated success or second result | NOT RUN |
| 121-09 | Immutability | Client attempts to alter score/winner after finalization | Reject; original result unchanged | NOT RUN |
| 121-10 | Late event | Combat event arrives after finalization | Cannot alter finalized result | NOT RUN |
| 121-11 | Concurrency | Two workers finalize the same match concurrently | One accepted finalization; conflict safely reconciled | NOT RUN |
| 121-12 | Lifecycle | Disconnect/cancel overlaps with finalization | Apply only explicitly approved deterministic lifecycle policy | NOT RUN |
| 121-13 | Draw/incomplete | Match ends in tie or incomplete state | Apply approved policy; never invent winner | NOT RUN |
| 121-14 | History | Same finalized result is delivered repeatedly | One history association per participant/match | NOT RUN |
| 121-15 | History owner | Client requests another account's private history | Deny or return only explicitly public fields | NOT RUN |
| 121-16 | History integrity | Client submits forged K/D/A or match duration | Ignore/reject; history derives from final record | NOT RUN |
| 121-17 | Account switch | Delayed history response arrives after account switch | Stale response cannot populate new account view | NOT RUN |
| 121-18 | Consumer retry | Leaderboard consumer retries same result | One logical leaderboard application | NOT RUN |
| 121-19 | Rank/XP | Rank or XP consumer receives duplicate result | No duplicate progression | NOT RUN |
| 121-20 | Provenance | Consumer receives missing/conflicting finalization reference | Quarantine/pending; no partial competitive update | NOT RUN |
| 121-21 | Restart | Consumer restarts after applying result but before acknowledgment | Reconcile same application; no double count | NOT RUN |
| 121-22 | Reconciliation | Final result exists but history/progression is missing | Detect gap and repair idempotently from trusted source | NOT RUN |
| 121-23 | Conflict | Two incompatible result records claim same match | Preserve evidence; quarantine for approved resolution | NOT RUN |
| 121-24 | Tournament | Tournament consumes finalized match evidence | Validate against locked roster and Section 117 manifest gates | NOT RUN |
| 121-25 | Economy | Ordinary match result is processed | Zero diamond grant; no wallet side effect | NOT RUN |
| 121-26 | Privacy | Public history/leaderboard DTO is generated | No internal account ID, provider subject or session secret | NOT RUN |
| 121-27 | Admin | Support/admin attempts silent result edit | Deny; corrections require attributable approved process | NOT RUN |
| 121-28 | Audit | Finalization/history/progression discrepancy is investigated | Correlatable audit trail without secret leakage | NOT RUN |
| 121-29 | Partial failure | Finalization succeeds while one downstream consumer is unavailable | Immutable source retained; consumer retries/reconciles idempotently | NOT RUN |
| 121-30 | End-to-end | Concurrent 5v5 match completes and feeds all consumers | One consistent result and one logical effect per consumer | NOT RUN |

## Evidence required

- Server finalization decision and immutable result provenance.
- Duplicate/concurrent finalization and timeout-after-commit recovery reports.
- Late-event rejection and lifecycle edge-case evidence.
- Per-participant history ownership and duplicate-ingestion reports.
- Leaderboard/rank/XP idempotency and reconciliation reports.
- Tournament provenance and Section 117 settlement-gate evidence.
- Privacy/authorization tests for private history and public DTOs.
- End-to-end staging 5v5 plus Android client test report.

A local Unity finish event, successful client UI update or compile result does not prove authoritative finalization or competitive integrity.
