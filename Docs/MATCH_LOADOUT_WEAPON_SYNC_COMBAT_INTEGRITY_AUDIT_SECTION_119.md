# NusantaraFPS — Match Loadout, Weapon Synchronization & Combat Stat Integrity Audit (Section 119)

Date: 2026-12-27
Repository: Caniago123a/NusantaraFPS
Branch: feature/faksi-skenario-nusantara

## Scope

Audit the boundary between owned inventory/loadout, match admission, weapon specifications, combat events, character attributes and authoritative match results for the planned Android 5v5 modes. This is a security/design audit, not a claim that online combat exists.

## Existing source observations

Inspected:
- `Assets/Scripts/Combat/PlayerWeapon.cs`
- `Assets/Scripts/Combat/TargetHealth.cs`
- `Assets/Scripts/Match/TeamDeathmatchManager.cs`
- `Assets/Scripts/Combat/EnemyChase.cs`
- `Assets/Scripts/Player/NusantaraAttributeEquipmentLoadout.cs`
- `Assets/Scripts/Player/NusantaraCosmeticLoadout.cs`
- `Docs/ATTRIBUTE_BONUSES_AND_WEAPON_SPECS.md`
- `Docs/INVENTORY_AND_STORE_SHOP.md`

Findings:
1. `PlayerWeapon.Fire()` performs a local camera raycast and uses serialized client-side range, damage and shots-per-second values. It calls target damage directly. These values and the hit result are not proof of a valid online shot.
2. `TargetHealth.TakeDamage()` mutates local health and destroys the local root object. It is not a server-owned health state or a replicated authoritative damage transaction.
3. `TeamDeathmatchManager` stores K/D/A, assist attribution, score and match clock in local memory using Unity `Time.time` / `Time.deltaTime`. It is a local prototype rule core, not an online Match Authority or durable result source.
4. `EnemyChase` uses local scene objects and direct local damage. It is not an authoritative network bot/combat service.
5. Existing attribute/cosmetic loadout validators check client-side snapshot/catalog consistency and ownership identifiers. They do not authenticate the source, prove current server ownership, freeze a match roster, or enforce gameplay statistics on a trusted server.
6. Weapon specifications and attribute formulas remain catalog/balance contracts. No final per-weapon balance values or runtime formula has been approved in the inspected documents.

## Required trust boundaries

### A. Match admission and loadout lock
- Match Authority admits only a valid locked roster and resolves each participant to the canonical Nusantara Account ID through trusted Identity/session mapping.
- Before match start, the authority obtains current server-owned permanent entitlements, trial weapon entitlement state, approved catalog revision, weapon selection and attribute-equipment selection.
- The authority validates ownership, availability, category/slot compatibility, trial expiry using trusted server time, and catalog revision. Client-supplied account IDs, ownership flags, item effects, prices and expiry timestamps are never authority.
- Freeze an immutable per-player match snapshot and a match-wide rules/catalog revision. Bind the snapshot to that match and participant. Reconnect, respawn, scene reload, account switch, stale response, or local cache changes cannot replace or stack the snapshot during the active match.
- If the snapshot is missing, ambiguous, stale under the approved revision policy, or invalid, reject/hold match admission rather than silently granting defaults or trusting client state.

### B. Weapon specification and firing
- Server-approved weapon catalog owns baseline damage, fire cadence, range, magazine capacity, reload duration, effective range and recoil specification.
- A client may send bounded input/intent such as firing input and aim information under the eventual approved transport contract. It must not send an authoritative hit, damage amount, ammo balance, reload completion, cooldown result, kill, assist or score.
- Authority validates participant/session, match phase, weapon entitlement and locked weapon, ammo/reload/cadence state, legal input bounds, target eligibility, team relationship and accepted hit evaluation before applying damage.
- Never accept client-authored weapon stats, attachment bonuses, fire-rate multipliers, arbitrary timestamps, target health, hit distance, wall-penetration result or damage result as truth.
- Replication is a presentation of accepted authoritative state/events. A visual tracer, hit marker, local animation or client prediction is not proof of damage.
- Lag compensation, hitbox model, clock tolerance, rewind window and anti-cheat thresholds are not specified here; they require explicit technical design and tests before implementation.

### C. Character attributes and equipment effects
- Server calculates final match stats from approved baseline + validated locked AttributeEquipment contributions using one canonical calculation path.
- Preserve maximum 5% per supported attribute on each individual item. Different equipped items may stack only when catalog compatibility allows; no combined 5% loadout cap is introduced.
- Cosmetics, including weapon skins, remain visual-only and contribute exactly zero gameplay effects.
- Do not infer effects from visual category. Do not allow client values or local ScriptableObject edits to alter authoritative health, movement, sprint, reload, aim stability, recoil, weapon swap or other stats.
- Each stat's direction, unit, formula, rounding, min/max and stacking behavior must be explicitly approved. A percentage increase cannot be assumed to mean faster/better for duration-based values. Discrete magazine rounds require a separately approved integer rule.
- Apply the final snapshot once. Respawn/reconnect must restore the same match values without cumulative multiplication or repeated bonuses. Match end discards the temporary match calculation; it must not rewrite permanent catalog or ownership.

### D. Damage, elimination and match result
- Authoritative health, accepted damage, elimination, respawn eligibility, K/D/A, assists, team score, match timer, winner and finalization are owned by Match Authority.
- Reject self-damage and friendly damage according to the approved mode rules. Existing local behavior is not a substitute for server enforcement.
- Damage contributions and assist attribution use server-accepted events and server time. Duplicate/replayed elimination events must not increment K/D/A or team score more than once per life/event.
- Client HUD and local manager values are provisional presentation only. Persistent match history, leaderboard, rank, XP and tournament evidence must consume trusted finalized match records only.
- Ordinary matches award no diamonds. No combat result or client event may create wallet credit.

## Threat cases to block

- Edited client damage, range, fire cadence, recoil or reload values.
- Forged hit/target/distance, shooting through invalid geometry, firing while dead, during match end, or without an entitled weapon.
- Ammo/reload/cooldown reset by reconnect, pause, scene reload, clock manipulation or duplicate requests.
- Equipping an unowned item, expired trial weapon, unavailable item, incompatible slot or stale catalog item after roster lock.
- Changing loadout/weapon/attributes after match start or between death and respawn.
- Applying the same attribute bonus repeatedly or stacking a cosmetic as gameplay equipment.
- Client-submitted K/D/A, score, winner, duration, match-end state or reward.
- Duplicate/reordered/replayed combat events producing extra damage, kills, assists or score.
- One participant's snapshot or combat state leaking into another account/session after account switching.

## Required release gates

1. Match/session identity and locked-roster binding are trusted and server-enforced.
2. Catalog/entitlement/loadout snapshot validation is server-side and revision-aware.
3. Weapon state machine and hit/damage evaluation are authoritative.
4. Character stat calculator is approved, deterministic, bounded and shared by all relevant gameplay systems.
5. Reconnect/respawn cannot change the locked snapshot or reset authoritative weapon state.
6. Combat event idempotency/order and match finalization are tested under retries, latency, disconnect and duplicate input.
7. Persistent stats, leaderboard, rank/XP and tournament settlement accept only trusted finalized records.
8. Cosmetic-zero-effect and per-item 5% limits are verified against catalog and runtime calculator.
9. Security/performance tests are run on a real staging multiplayer environment before production claims.

## Explicitly unresolved (do not invent)

- Final weapon balance values and weapon/attachment compatibility catalog.
- Approved per-attribute formula, direction, stacking order, rounding, bounds and discrete-stat handling.
- Network transport/protocol, server runtime/provider and authoritative simulation architecture.
- Hit validation/lag compensation/rewind policy, time tolerances and anti-cheat thresholds.
- Ammo/reload model, input rate limits, event IDs, sequencing and retry semantics.
- Exact match snapshot schema/revision behavior and reconnect policy details.
- Any endpoint, database schema, cryptographic format, token format or deployment configuration.

## Status

**AUDIT / SECURITY CONTRACT ONLY.** The inspected combat scripts remain local prototype code. This section does not implement an authoritative server, network weapon synchronization, stat calculator, transport, backend, database, anti-cheat, or runtime changes. No Unity compilation, EditMode/PlayMode execution, multiplayer staging test, Android build or live 5v5 test is claimed.
