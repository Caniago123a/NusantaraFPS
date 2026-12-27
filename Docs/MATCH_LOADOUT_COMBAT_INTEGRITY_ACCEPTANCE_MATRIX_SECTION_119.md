# NusantaraFPS — Section 119 Match Loadout & Combat Integrity Acceptance Matrix

All cases below are release acceptance requirements. **NOT RUN** means the case is specified but no test execution is claimed. Test in a controlled staging environment with trusted server logs and multiple clients before release.

| ID | Area | Scenario | Expected result | Status |
|---|---|---|---|---|
| 119-01 | Identity | Client submits another account's ID as loadout owner | Authority derives owner from authenticated session; forged ID is ignored/rejected | NOT RUN |
| 119-02 | Admission | Player has no valid locked loadout snapshot | Match admission fails closed; no client default is trusted | NOT RUN |
| 119-03 | Ownership | Client equips an unowned AttributeEquipment item | Server rejects loadout; no effect enters match snapshot | NOT RUN |
| 119-04 | Trial | Trial weapon is expired by trusted server time | Weapon is rejected even if client clock/cache says active | NOT RUN |
| 119-05 | Catalog | Item is unavailable or catalog revision is invalid | Match admission follows approved fail-closed revision policy | NOT RUN |
| 119-06 | Slot | Duplicate/incompatible equipment slot is submitted | Server rejects conflicting selection | NOT RUN |
| 119-07 | Lock | Player changes equipment after match start | Current match snapshot remains unchanged | NOT RUN |
| 119-08 | Respawn | Player dies and respawns repeatedly | Same locked stat snapshot is restored exactly once; no bonus accumulation | NOT RUN |
| 119-09 | Reconnect | Player disconnects/reconnects during match | Rejoined participant retains same match-bound snapshot and authoritative weapon state | NOT RUN |
| 119-10 | Account switch | Old account response arrives after a confirmed account switch | Stale response cannot alter new account or active match identity | NOT RUN |
| 119-11 | Cosmetic | Weapon skin/outfit/emote/banner is equipped | Cosmetic effect on every gameplay stat is exactly zero | NOT RUN |
| 119-12 | Attribute cap | One item declares over 5% for one attribute | Catalog/loadout is rejected | NOT RUN |
| 119-13 | Attribute stacking | Two compatible items each declare 5% on same attribute | Only approved stacking formula applies; no invented combined cap | NOT RUN |
| 119-14 | Attribute compatibility | Item declares unsupported/incompatible stat | Server rejects or ignores only under an explicitly approved policy; no silent client override | NOT RUN |
| 119-15 | Formula | Duration/discrete stat has no approved formula | AttributeEquipment remains disabled for that effect/mode | NOT RUN |
| 119-16 | Weapon stats | Client changes damage/fire rate/range/recoil/reload values | Server uses catalog + locked server snapshot; client values have no authority | NOT RUN |
| 119-17 | Weapon ownership | Client fires with unowned/expired/unselected weapon | Shot is rejected and cannot cause damage | NOT RUN |
| 119-18 | Fire cadence | Client sends shots faster than authoritative cadence | Excess shots are rejected; ammo/cooldown remain server-owned | NOT RUN |
| 119-19 | Ammo/reload | Client reports arbitrary ammo or reload completion | Server ignores forged state and applies authoritative weapon state | NOT RUN |
| 119-20 | Hit validation | Client reports target hit/damage without valid authority evaluation | No damage is applied from the client claim alone | NOT RUN |
| 119-21 | Team rules | Friendly/self target is attacked | Rejected according to approved mode rules; no kill/score credit | NOT RUN |
| 119-22 | Match phase | Fire/damage event arrives after match finalization | Event is rejected and finalized result remains immutable | NOT RUN |
| 119-23 | Event replay | Same accepted damage/elimination event is replayed | Idempotent handling; no duplicate damage, K/D/A, assist or score | NOT RUN |
| 119-24 | Event ordering | Duplicate/out-of-order combat events arrive under latency | Authority resolves according to approved sequencing rules; no client result becomes truth | NOT RUN |
| 119-25 | Stats | Client submits K/D/A, score, winner, duration, rank or XP | Persistent result pipeline ignores/rejects client-authored outcome | NOT RUN |
| 119-26 | History | Match finalization is retried | One trusted finalized record is committed; retries do not duplicate history/rewards | NOT RUN |
| 119-27 | Economy | Client submits match result requesting diamonds | No diamond is granted; ordinary matches award no diamonds | NOT RUN |
| 119-28 | Replication | Client displays local hit marker/tracer without server acceptance | Presentation is not treated as damage or match evidence | NOT RUN |
| 119-29 | Isolation | Two players use different loadout snapshots concurrently | No cross-account snapshot, inventory or stat leakage | NOT RUN |
| 119-30 | Performance | Full 5v5 combat with expected reconnect/latency load | Staging performance and correctness meet thresholds approved before test; no thresholds invented here | NOT RUN |

## Release evidence required

- Server-side test report and authoritative event logs for every applicable case.
- Catalog and match snapshot revision evidence.
- Replay/duplicate/latency/disconnect test evidence.
- Deterministic stat-calculation fixtures, including rounding and boundary cases after formulas are approved.
- Real-device Android multiplayer test report after backend and network implementation.
- Explicit approval of all unresolved weapon balance, formula and network-policy decisions.

No row is considered passed merely because a client DTO validator or local Unity prototype behaves as expected.
