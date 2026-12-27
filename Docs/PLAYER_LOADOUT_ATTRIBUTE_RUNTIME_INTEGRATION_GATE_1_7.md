# NusantaraFPS — Player Inventory, Loadout & Character Attribute Runtime Integration Gate 1.7

**Status: runtime integration and security contract only. No character-stat runtime adapter, authoritative online stat service, equip API, UI, or gameplay effect activation is implemented by this gate.**

## 1. Purpose and locked rules

Gate 1.7 defines how the existing inventory, cosmetic loadout, attribute-equipment loadout and bonus resolver may eventually connect to character and weapon runtime systems without trusting the Android client.

Preserved decisions:
- Inventory ownership comes from the trusted backend.
- Permanent store ownership, cosmetic asset ownership, and progression weapon entitlements remain separate.
- Cosmetic items are visual-only.
- AttributeEquipment is limited to approved categories: CharacterOutfit, Headgear, Backpack, Gloves and Footwear.
- Supported stats are MaxHealth, MovementSpeed, SprintDuration, ReloadSpeed, AimStability, RecoilControl and SwapSpeed.
- Per item and per supported stat, bonus is 0–5%.
- Different equipped items may stack compatible attributes; no combined 5% loadout cap is introduced.
- Same item cannot provide the same stat more than once.
- No client-submitted ownership, item bonus, final stat, or weapon specification is authoritative.
- Formula, baseline, additive/multiplicative rule, rounding, total safety caps and slot conflicts remain unapproved. Until those decisions are approved and implemented on the trusted gameplay authority, AttributeEquipment must not change competitive gameplay stats.

## 2. Existing source audit

Reviewed on branch `feature/faksi-skenario-nusantara`:
- `NusantaraPlayerInventorySnapshot.cs`: separates weapon entitlements, cosmetic asset IDs and permanent store item IDs; validates identifiers and duplicate entries.
- `NusantaraCosmeticLoadout.cs`: validates cosmetic ownership, category, item type and availability.
- `NusantaraAttributeEquipmentLoadout.cs`: validates permanent store ownership, catalog availability, AttributeEquipment type, allowed category and bonus source identity.
- `NusantaraAttributeBonus.cs`: validates supported enum values and 0–5% per-item bonus; aggregate permits compatible bonuses from different items without a shared 5% cap.
- `NusantaraAttributeLoadoutResolver.cs`: resolves catalog-authored bonus contributions from the equipped snapshot; it does not apply baseline/formula or mutate gameplay controllers.
- `NusantaraStoreContracts.cs`: rejects Cosmetic items carrying gameplay bonuses and rejects AttributeEquipment in unsupported categories.

These are client-side data validation and resolution foundations only. They do not prove backend ownership, signed catalog delivery, server equip authority, online replication, runtime stat application, or anti-cheat protection.

### Audit finding: collection limits need one approved policy

Current technical DTO limits are not a coherent product slot policy: loadout IDs allow up to 500 entries, aggregate bonus sets allow up to 64 entries, each catalog item allows up to 8 bonuses, and catalog snapshots allow up to 1,000 items. The resolver safely rejects an aggregate that exceeds its bonus-set limit, but a very large loadout can be traversed and allocated before rejection. Do not interpret these technical validation caps as permission to equip hundreds of items. Before production, approve a realistic maximum equipped item count and total bonus-record count, align validation at request/catalog/aggregate boundaries, and add early bounded rejection. No gameplay slot count is invented here.

## 3. Snapshot authority and version binding

A trusted backend response must bind:
- authenticated internal player/account reference;
- inventory revision;
- catalog revision;
- cosmetic loadout revision;
- attribute-equipment loadout revision;
- approved attribute-balance/ruleset revision, when one exists;
- effective server UTC timestamp and match/session context where applicable.

The client must not combine a loadout from one player with another player's inventory, or a loadout/catalog from incompatible revisions. A missing, stale, invalid, or mismatched snapshot fails closed for equipment effects. Client cache is display-only and cannot grant ownership.

At match start, the trusted match authority captures an immutable participant equipment snapshot and its revisions. Changes made later in the lobby or another device cannot mutate an active match snapshot. Whether changes are permitted between rounds is a product/match-rules decision and must be explicit.

## 4. Equip and unequip lifecycle

Proposed trusted service flow:
1. Client sends only an equip/unequip intent, target store item ID/slot, expected loadout revision and idempotency key.
2. Backend derives player identity from authenticated session.
3. Backend loads current inventory, catalog, loadout and policy revisions.
4. Backend checks permanent ownership, availability, category/type, approved slot constraints, item bonus integrity and concurrent revision.
5. Backend atomically saves the new loadout revision and audit event.
6. Backend returns the authoritative updated loadout and matching revisions.
7. Client updates visuals only after response confirmation.

Reject stale revision, unowned item, unavailable/revoked item, duplicate item, incompatible slot, unknown category, invalid bonus, replay with changed payload and cross-account snapshot. Same request/key/payload returns the original result. The client cannot write directly to the database or locally mark an item as equipped.

Cosmetic equip may update visual presentation only after trusted ownership confirmation. Attribute equipment remains non-gameplay until the balance and runtime gates below are complete.

## 5. Runtime stat application contract

Once the balance rules are formally approved, runtime integration must follow a single controlled path:
1. Match authority validates and locks the player's equipment snapshot.
2. Trusted gameplay authority resolves catalog effects against that exact snapshot.
3. A versioned attribute calculator applies approved baseline and modifier rules exactly once.
4. Character movement, health, sprint and weapon systems consume the same resolved stat snapshot rather than independently reimplementing percentage math.
5. The authority replicates the resulting permitted state to clients; clients render and predict only within the approved reconciliation model.
6. Respawn, reconnect, scene transition and weapon swap reuse the same immutable match snapshot and must not cumulatively apply modifiers.
7. A loadout or catalog revision change cannot silently alter a match already in progress.
8. When a match ends, the temporary runtime snapshot is discarded; permanent inventory/loadout remains server-owned.

No runtime code may read raw bonus values from an untrusted client message, PlayerPrefs, local JSON, modified ScriptableObject, or UI state. Client-only practice can be used for visual prototyping, but it must not produce ranked stats, XP, leaderboard results, tournament results or diamond rewards.

## 6. Stat-specific integration boundaries

The supported stat names do not yet define their formula or semantics. Before connecting each stat, approve and document:
- **MaxHealth:** baseline, maximum permitted value, spawn/respawn initialization and current-health handling when loadout changes.
- **MovementSpeed:** walk/run/crouch interaction, animation synchronization, acceleration and movement authority.
- **SprintDuration:** stamina/energy model, regeneration, sprint interruption and timing.
- **ReloadSpeed:** weapon-specific base reload duration, animation/event timing, interruption and server validation.
- **AimStability:** aim sway/accuracy model and how it interacts with weapon accuracy.
- **RecoilControl:** recoil pattern, spread, input compensation and anti-cheat boundaries.
- **SwapSpeed:** weapon switch duration, animation lock and server event timing.

Do not assume that a positive percentage always means multiplying the raw stat by (1+p). For duration stats, a positive bonus may mean a shorter duration; for control/stability stats, the direction and curve require explicit definition. This gate does not choose formulas or grant combat advantages.

## 7. Fairness and competitive policy

- The same ruleset and balance revision apply to all participants in a match.
- Match authority records the equipment snapshot and ruleset revision used for each participant.
- Competitive matchmaking may require a uniform loadout policy; whether attribute equipment is allowed in ranked/tournament modes remains an explicit product decision.
- If ranked/tournament fairness policy is not approved, attribute bonuses remain disabled in those modes.
- Cosmetic-only loadouts may be displayed independently from attribute equipment.
- An item being purchased does not automatically authorize competitive stat use.
- Admin adjustments and item revocation require audited server-side state transitions; clients cannot self-restore a revoked item.

## 8. Failure handling and observability

- Inventory/catalog/loadout service unavailable: do not fabricate ownership or silently equip a default bonus.
- Revision mismatch: refresh snapshot and ask the player to retry; do not overwrite newer state.
- Invalid catalog bonus: reject the item effect and raise a catalog integrity alert; do not silently clamp a malicious value.
- Runtime calculator error: fail closed to approved baseline behavior or block match admission according to the approved availability policy; never use client-calculated totals as fallback authority.
- Reconnect: reload the same match-locked snapshot and reconcile revisions.
- Record player internal reference, match ID, snapshot revisions, calculator/ruleset version, applied stat values, transition reason and UTC time in protected audit logs. Do not log credentials or expose private account data.

## 9. Acceptance tests — NOT RUN

- [ ] Unowned, revoked, unavailable or wrong-category item cannot be equipped.
- [ ] Cosmetic loadout cannot contain AttributeEquipment; cosmetic item cannot grant stats.
- [ ] Trial weapon entitlement cannot be interpreted as permanent store ownership.
- [ ] Cross-player inventory/loadout snapshot and mismatched catalog revision are rejected.
- [ ] Client cannot submit authoritative bonus values, final stats, price, ownership or account identity.
- [ ] Same equip request/key/payload is idempotent; same key with changed payload conflicts.
- [ ] Concurrent equip requests cannot overwrite a newer loadout revision silently.
- [ ] Approved slot and collection limits are enforced early at request and aggregate boundaries.
- [ ] Per-item bonus above 5%, negative, NaN/Infinity, unsupported stat, wrong source item and duplicate same-item/stat are rejected.
- [ ] Compatible bonuses from distinct equipped items stack under the approved formula without an invented combined 5% cap.
- [ ] Match snapshot is immutable after match start.
- [ ] Respawn, reconnect, scene reload and weapon swap do not apply bonuses twice.
- [ ] Movement, health, sprint, reload, aim, recoil and swap consume one consistent authoritative stat snapshot.
- [ ] Client tampering with local catalog, PlayerPrefs, UI state or serialized bonus values cannot affect authoritative match stats.
- [ ] Ranked/tournament modes reject attribute bonuses until their fairness policy and balance revision are approved.
- [ ] Runtime calculator version and equipment snapshot are recorded in match audit data.
- [ ] Invalid/stale snapshot fails closed; no optimistic client stat activation.
- [ ] Unity unit tests, Play Mode, multiplayer authority tests and Android device tests pass before release.

## 10. Open decisions and release blockers

- Product maximum equipped attribute items and total bonus records.
- Slot conflict policy and whether multiple items may occupy related slots.
- Per-stat baseline, formula direction, additive/multiplicative stacking and rounding.
- Total safety caps and progression/fairness policy.
- Whether AttributeEquipment is allowed in ranked and tournaments.
- Server runtime/hosting architecture and snapshot replication strategy.
- Handling current health/stamina when a loadout changes outside a match.
- Catalog revision migration and revocation behavior.

No numbers, formulas, slot counts or ranked advantages are invented by Gate 1.7.

## 11. Verified status

- [x] Existing inventory, cosmetic loadout, attribute loadout, bonus resolver and store catalog source reviewed on the project branch.
- [x] Trust boundaries, revision binding, match snapshot, runtime application lifecycle and acceptance requirements documented.
- [x] Collection-limit mismatch recorded for future policy alignment; no product slot count assumed.
- [x] Master Bible, loadout contract and acceptance checklist updated.
- [ ] Backend inventory/catalog/loadout API and persistence implemented — not done.
- [ ] Server-side equip authority and immutable match snapshot implemented — not done.
- [ ] Attribute formulas and balance rules approved — not done.
- [ ] Authoritative runtime calculator and character/weapon integration implemented — not done.
- [ ] Multiplayer replication and anti-cheat validation implemented — not done.
- [ ] Automated tests, Unity compile, Play Mode and Android device tests — not run.

**Gate 1.7 is an integration/security contract only. No attribute bonus is activated in live competitive gameplay.**


## Addendum — Server-authoritative equipment snapshot Gate 2.6

At match admission, the server must load an immutable, server-validated equipment/loadout snapshot. Client cosmetic/inventory state cannot grant weapon entitlement or combat stats. AttributeEquipment bonuses remain disabled in competitive simulation until Gate 1.7 formula, balance, authoritative runtime and fairness approval are complete. Respawn, reconnect, weapon swap and scene reload must not double-apply bonuses. See `Docs/DEDICATED_MATCH_SERVER_NETWORK_COMBAT_AUTHORITY_GATE_2_6.md`. No equipment runtime is activated by this addendum.
