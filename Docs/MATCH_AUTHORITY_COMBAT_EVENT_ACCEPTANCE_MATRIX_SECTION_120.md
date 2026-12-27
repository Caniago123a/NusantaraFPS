# NusantaraFPS — Section 120 Match Authority & Combat Event Integrity Acceptance Matrix

All cases are release requirements. **NOT RUN** means no execution is claimed. These cases require a trusted staging Match Authority and multiple clients; local Unity-only tests cannot prove server security.

| ID | Area | Scenario | Expected result | Status |
|---|---|---|---|---|
| 120-01 | Authentication | Combat command has no valid Nusantara game session | Reject; no state mutation | NOT RUN |
| 120-02 | Identity | Client supplies another account/player ID | Authority derives canonical owner from trusted session; forged ID has no effect | NOT RUN |
| 120-03 | Roster | Authenticated account is not a participant in the match | Reject command | NOT RUN |
| 120-04 | Match binding | Valid participant submits command for a different match | Reject; no cross-match mutation | NOT RUN |
| 120-05 | Session | Revoked/expired session submits command | Reject according to server session state | NOT RUN |
| 120-06 | Phase | Command arrives before start, after finish or during disallowed phase | Reject; lifecycle state unchanged | NOT RUN |
| 120-07 | Weapon | Participant uses unselected/unowned/expired weapon | Reject shot; no ammo/damage/score effect | NOT RUN |
| 120-08 | Weapon state | Two simultaneous shots compete for last round | One legal state transition only; no ammo underflow | NOT RUN |
| 120-09 | Cadence | Burst exceeds authoritative fire cadence | Excess commands rejected; client clock cannot bypass | NOT RUN |
| 120-10 | Hit | Client claims hit/damage without authority hit evaluation | No damage from claim alone | NOT RUN |
| 120-11 | Event replay | Same accepted event identity is delivered repeatedly | Same prior outcome; no repeated effect | NOT RUN |
| 120-12 | Payload conflict | Same event identity is reused with changed target/payload | Conflict rejected and audited | NOT RUN |
| 120-13 | Scope | Event identity from another match or participant is replayed | Reject; no cross-scope effect | NOT RUN |
| 120-14 | Ordering | Stale/out-of-order command arrives after a newer state transition | Reject or resolve only under approved sequence policy; never roll state backward | NOT RUN |
| 120-15 | Respawn | Old-life damage event arrives after victim respawns | Reject against new life generation | NOT RUN |
| 120-16 | Concurrent lethal | Two lethal events race for one victim life | Exactly one elimination/death/score transition | NOT RUN |
| 120-17 | Assist | Duplicate damage contribution is replayed | No duplicated contribution or assist credit | NOT RUN |
| 120-18 | Team rules | Friendly/self attack event is submitted | Apply only approved mode rules; no unauthorized kill/score | NOT RUN |
| 120-19 | Atomicity | Process fails during damage-to-elimination transition | Recover to one consistent committed state; no partial duplicate effects | NOT RUN |
| 120-20 | Retry | Commit succeeds but response is lost; client retries | Same accepted result returned/reconstructed; no second mutation | NOT RUN |
| 120-21 | Unknown outcome | Client times out and cannot know whether commit succeeded | Pending/reconcile; never guess or double-apply | NOT RUN |
| 120-22 | Restart | Server process restarts after event commit | Previously committed event remains deduplicated | NOT RUN |
| 120-23 | Concurrency | Two workers process same match transition simultaneously | One valid transition; conflict safely resolved | NOT RUN |
| 120-24 | Finalization | Finalization is requested repeatedly | One immutable finalized result | NOT RUN |
| 120-25 | Late event | Combat event arrives after finalization | Reject; final result remains unchanged | NOT RUN |
| 120-26 | Downstream | History/leaderboard/tournament consumer retries same finalized result | One logical downstream effect per consumer | NOT RUN |
| 120-27 | Client stats | Client submits K/D/A, score, winner or duration | Ignore/reject as authoritative data | NOT RUN |
| 120-28 | Economy | Ordinary match event requests diamond credit | No wallet credit; ordinary matches award no diamonds | NOT RUN |
| 120-29 | Audit | Rejected/replayed/accepted event is investigated | Authorized audit trail correlates decision without exposing secrets | NOT RUN |
| 120-30 | Account isolation | Old session sends delayed event after account switch | No mutation to new account or match | NOT RUN |
| 120-31 | Cancellation | Cancellation overlaps with accepted combat command | Deterministic approved lifecycle ordering; no post-cancel mutation | NOT RUN |
| 120-32 | Recovery | Finalization commit succeeds but downstream service times out | Final result remains immutable; consumer reconciles idempotently | NOT RUN |
| 120-33 | Load | Concurrent 5v5 commands, retries and reconnects | Correctness and performance meet thresholds approved before test | NOT RUN |

## Evidence required

- Authoritative server decision and state-transition logs for each case.
- Duplicate/replay and altered-payload test report.
- Concurrent lethal, ammo, respawn and finalization race test report.
- Process-restart and timeout-after-commit recovery evidence.
- Reconciliation proof for finalized results and downstream consumers.
- Real staging 5v5 and Android device test report.

A client-side guard, local HashSet, local clock, or successful Unity compile is not proof that these server-side acceptance cases pass.
