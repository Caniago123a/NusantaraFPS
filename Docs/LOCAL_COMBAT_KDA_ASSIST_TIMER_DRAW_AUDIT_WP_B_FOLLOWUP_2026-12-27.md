# Local Combat K/D/A, Assist, Timer & Draw Audit — WP-B Follow-up

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Scope

Source-only review of:
- `Assets/Scripts/Match/TeamDeathmatchManager.cs`
- `Assets/Scripts/Player/PlayerHealth.cs`
- `Assets/Scripts/Combat/TargetHealth.cs`
- `Assets/Scripts/Combat/EnemyChase.cs`
- `Assets/Scripts/Match/MatchHUD.cs`
- `Assets/Tests/EditMode/Player/TeamDeathmatchManagerTests.cs`

No Unity Editor execution or runtime simulation was performed.

## Findings

### K/D/A and assist path
- `PlayerHealth.TakeDamage` and `TargetHealth.TakeDamage` register opposing-team damage before applying health reduction and route a lethal event to `RegisterPlayerElimination`.
- `RegisterPlayerElimination` is guarded by `eliminatedThisLife`, increments victim deaths once, increments a valid opposing attacker's kills, awards recent same-team non-killer assists within the configured assist window, removes the victim's damage contributions, and delegates score to the same elimination path.
- Repeated damage by one attacker refreshes that attacker's most recent contribution time rather than creating duplicate contribution entries.
- Same-team damage is rejected by the health handlers when both identities are known. The manager also rejects same-team damage registration and does not award a kill or score for same-team eliminations.
- A null attacker can still produce a victim death in the local prototype, but cannot produce a kill, assist, or team score.
- These values are local prototype statistics only. They are not server-authoritative career statistics or trusted online match results.

### Respawn and bot lifecycle
- Player death is guarded by `IsDead`; the respawn coroutine disables the CharacterController during the wait, avoids respawning after match end, restores health and re-arms one elimination for the new life.
- `EnemyChase` periodically refreshes its target and accepts only living objects tagged `Player` with a known opposing `TeamIdentity`. It stops acting when the local match is stopped or finished.
- Bot pursuit, attack cadence, line-of-sight, respawn placement, and destruction/replacement behavior still require Play Mode validation. Source review is not a simulation.

### Timer, score limit and draw
- The local match timer decrements only while `IsRunning` and not finished; reaching zero calls the same guarded `FinishMatch` path as the score limit.
- `FinishMatch` is idempotent through `IsFinished`, stops the local match, and reports a negative enum sentinel when the final team scores are tied. `MatchHUD` maps that sentinel to the Indonesian draw label.
- The sentinel is a local prototype convention, not a network wire contract. Do not reuse it as an online result DTO without an explicit contract decision.

## Test-source expansion

Extended `TeamDeathmatchManagerTests.cs` from 6 to 10 source-level EditMode test cases. Four added cases cover:
1. Recent teammate assist is counted once despite a duplicate elimination call.
2. Null-attacker elimination records a death without kill or score.
3. An elimination after match finalization is rejected.
4. Timer expiry with tied scores finalizes the match as a draw.

The existing cases continue to cover one elimination per life, respawn re-arming, legacy entry-point consistency, same-team score rejection, match reset, and score-limit finalization.

**Important:** these are authored test sources, not executed test results. Unity Test Runner discovery, compilation, and pass/fail status are unknown until run in Unity 6000.3.0f1.

## Remaining validation

- [ ] Unity 6000.3.0f1 package import and clean compilation.
- [ ] Confirm Player/EditMode test assembly discovery and run all 10 `TeamDeathmatchManagerTests` cases.
- [ ] Play Mode: assist expiry, multiple contributors, self/environment elimination, bot replacement, respawn after match end, timer expiry, score-limit end and draw overlay.
- [ ] Android device: touch controls, HUD safe area, frame pacing, heat and memory.
- [ ] Keep authoritative online combat, K/D/A, assists, match timer, final result and history as backend/Match Authority work; local Unity values remain untrusted.

## Status

**SOURCE AUDIT COMPLETE; TEST SOURCES EXPANDED; UNITY VALIDATION PENDING.**

No Unity compile, EditMode execution, Play Mode simulation, Android build/device test, backend deployment, or live 5v5 test is claimed.
