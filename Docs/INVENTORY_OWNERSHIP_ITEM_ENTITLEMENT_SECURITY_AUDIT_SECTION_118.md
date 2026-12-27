# NusantaraFPS — Inventory Ownership, Cosmetic Entitlement & Item Theft-Resistance Audit (Section 118)

**Tanggal:** 27 Desember 2026  
**Branch:** `feature/faksi-skenario-nusantara`  
**Status:** Security contract and source review only. No live inventory backend or item ownership service is implemented.

## 1. Existing contracts inspected

Reviewed:
- `Docs/INVENTORY_AND_STORE_SHOP.md`
- `Docs/ATTRIBUTE_BONUSES_AND_WEAPON_SPECS.md`
- `Assets/Scripts/Economy/NusantaraStoreContracts.cs`
- `Assets/Scripts/Player/NusantaraAttributeEquipmentLoadout.cs`
- `Assets/Scripts/Player/NusantaraCosmeticLoadout.cs`
- `Docs/DIAMOND_WALLET_BACKEND_API.md`

Existing client-side contracts already separate permanent store ownership, cosmetic asset ownership and weapon entitlements; validate catalog category/type/availability; and keep trial weapon grants separate from permanent ownership. Store purchase intent excludes account ID, price, balance, ownership and bonus values. Purchase result validation checks response shape only. These checks are useful client validation, not server authentication or proof of ownership.

## 2. Canonical owner and identity boundary

- Every owned item, weapon entitlement, equipped loadout and item transaction belongs to the stable Nusantara Account ID.
- Resolve account ownership only from the verified Nusantara game-session credential and trusted Identity mapping. Unity Player ID is an authentication subject, not an inventory owner key.
- Ignore client-supplied owner/account IDs, item ownership flags, inventory snapshots, entitlement expiry, price, catalog effects, and equip permissions as authority.
- Provider proof is exchange-only; never accept it as a protected inventory credential.
- Account switch/logout must isolate cached inventory and pending responses. A stale response for Account A must never repaint Account B's inventory.
- Recovery, provider relink, display-name change, or account switch must not merge accounts or move items, weapon entitlements, wallet, or progression without a separately approved, audited ownership resolution process.

## 3. Permanent ownership, trials and item identity

Maintain separate server-owned records for:
- permanent store item ownership;
- cosmetic asset entitlement/ownership;
- weapon entitlements, including trial/permanent status and trusted expiry;
- equipped cosmetic loadout;
- equipped attribute-equipment loadout;
- catalog item identity/type/category/revision.

These identifier families are not interchangeable. A cosmetic asset ID is not proof of ownership of an attribute-equipment store item. A trial weapon never becomes permanent by being equipped, cached, copied into a client list, or surviving a reconnect. Expiry uses trusted server time; device clock and client countdown are display-only.

Ownership grants and revocations must be append-only auditable events or immutable transaction records. Do not overwrite historical ownership evidence. Reconciliation must detect duplicate entitlement, missing grant, orphan grant, expired trial still active, and inventory projection drift.

## 4. Store purchase and grant atomicity

- Backend authenticates the account from the game session and loads current catalog, price, availability, ownership and wallet state.
- Client sends only bounded request ID and item ID. Never trust client price, discount, bonus, balance, ownership, item type or attribute values.
- Purchase idempotency is scoped to the authenticated account. Same request ID and same canonical payload returns original outcome; same key with changed item/payload is rejected.
- Diamond debit and permanent ownership grant must commit atomically in one database transaction. Failure means neither happens.
- A successful UI state requires a verified server response and updated inventory snapshot. Do not optimistically add item or deduct local balance.
- Store spending priority between TopUp and TournamentReward buckets remains intentionally undecided. Do not choose a bucket silently.
- A trial entitlement is not a store permanent ownership grant. Catalog changes after purchase must not silently change the already-granted item's identity or grant history.

## 5. Equip authority and match snapshot

- Client loadout validators are defense-in-depth for display and request hygiene only. They do not prove ownership.
- Backend validates ownership, availability, category, item type, slot compatibility, trial expiry, catalog revision and all server-authored attribute values on every equip mutation.
- Before match start, Match Authority captures a trusted immutable loadout/equipment snapshot for each roster member. Mid-match client edits, stale snapshots, or catalog tampering cannot change the current match loadout.
- Respawn/reconnect restores the same match-locked snapshot; it must not cumulatively reapply bonuses or permit expired/unowned items.
- Weapon and cosmetic visuals must be resolved from approved catalog asset IDs. Client-provided asset paths, remote URLs, scriptable-object payloads or arbitrary resource names are not accepted as ownership proof or executable content.
- AttributeEquipment remains subject to the existing per-attribute 5% per-item cap and approved compatibility/balance rules. Cosmetic-only items, including weapon skins, emotes and banners, provide no gameplay bonus.

## 6. Item transfer, gifting and marketplace boundary

- Store items and cosmetic/weapon entitlements are **not transferable** under the current product rule. Do not add gifting, trading, marketplace, sale, drop, or item-to-item transfer endpoints/UI without an explicit new product decision and security/legal review.
- Diamond transferability is separate: TopUp and TournamentReward diamonds remain transferable with provenance preserved. This does not make purchased store items transferable.
- Never allow a diamond transfer to implicitly move inventory ownership.
- No cash-out, resale or real-money redemption path is defined.

## 7. Account takeover and recovery protections

- A valid game session is necessary but not sufficient to approve unusual high-impact ownership changes; server policy may require step-up verification after a future approved implementation.
- Session revocation, account restrictions, suspicious activity review and recovery conflict handling are server-owned.
- Support/admin staff cannot directly edit balances, ownership lists, trial expiry or loadout snapshots. Corrections require least privilege, reason, evidence, approval separation and immutable compensating ownership events.
- Do not invent MFA method, device limit, recovery channel, cooldown, fraud threshold, or step-up mechanism. These remain open product/security decisions.

## 8. Privacy and API response minimization

- Return only the authenticated account's inventory and the public-safe catalog fields needed by the client.
- Never expose another player's full inventory, private ownership history, provider subject, internal account mapping, purchase token, or administrative evidence through lookup/leaderboard/public profile responses.
- Recipient/player discovery must not double as inventory ownership access.
- Error responses should not reveal whether an arbitrary private account owns a rare item unless an approved public-visibility feature is defined.

## 9. Reconciliation and audit events

Maintain auditable references for purchase transaction, source grant, account owner, catalog revision, trial start/expiry, equip mutation, match snapshot, reversal/revocation and actor/service. Avoid storing secrets or unnecessary personal data.

Reconciliation detects:
- purchase debit without matching grant, and grant without verified purchase;
- duplicate permanent ownership or duplicate transaction;
- item owner/account mismatch;
- cosmetic asset/store item ID cross-family substitution;
- trial-to-permanent escalation or expired trial still active;
- equipped item not owned, unavailable, wrong type/category or expired;
- loadout snapshot changed after match lock;
- ownership change without an authorized event;
- catalog or attribute bonus mismatch.

Reconciliation is detect-and-case first. It must not silently fabricate grants, delete history, transfer items, or mutate ownership. Approved corrections use linked append-only compensating events.

## 10. Acceptance tests — NOT RUN

- [ ] Account A cannot read, mutate, equip or purchase against Account B inventory by changing client IDs.
- [ ] Stale Account A response cannot overwrite Account B inventory after account switch.
- [ ] Provider token/proof is rejected by protected inventory operations; only Nusantara game session is accepted.
- [ ] Client-forged ownership list, inventory snapshot, catalog price, availability or attribute values cannot grant/equip an item.
- [ ] Duplicate purchase request returns original outcome; changed payload under same idempotency key is rejected.
- [ ] Wallet debit and permanent ownership grant are atomic under failure injection.
- [ ] Trial weapon remains trial after equip, reconnect, app restart and clock manipulation; expiry uses server time.
- [ ] Cosmetic asset ID cannot impersonate store item ID or attribute-equipment ownership.
- [ ] Unowned, expired, unavailable, wrong-category/type and duplicate-slot items are rejected server-side.
- [ ] Match loadout snapshot is immutable after roster/match lock; reconnect and respawn preserve same snapshot.
- [ ] Cosmetic weapon skin, emote and banner cannot alter gameplay statistics.
- [ ] Attribute bonuses respect per-item 5% and approved compatibility rules; no client-submitted effect is trusted.
- [ ] No item gifting/trading/transfer endpoint exists under current policy; diamond transfer does not move items.
- [ ] Admin/support cannot directly edit ownership; correction requires audited compensating event.
- [ ] Inventory responses reveal only authenticated owner's private data.
- [ ] Reconciliation detects orphan, duplicate, mismatched, expired and unauthorized ownership events without silent mutation.

## 11. Open decisions and implementation boundary

Still open: inventory database schema and constraints, API/endpoint names, catalog revision signing, trial duration policy beyond existing product rules, revocation/appeal policy, item recovery rules, step-up authentication, retention and operational SLA.

No endpoint, schema, database, token format, MFA method, device limit, cooldown, fraud threshold, transfer/gifting feature, marketplace, item price, or new gameplay bonus is invented. No C# runtime source was modified. Unity compilation, EditMode/PlayMode tests, backend tests, Android build and live account/inventory tests were not run.
