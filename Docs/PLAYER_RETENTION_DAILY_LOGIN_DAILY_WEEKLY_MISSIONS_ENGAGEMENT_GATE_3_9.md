# NusantaraFPS — Gate 3.9: Player Retention, Daily Login, Daily Missions, Weekly Missions & Engagement System

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** PRODUCT RULES, REWARD INTEGRITY & UX CONTRACT — DESIGN ONLY.

## 1. Tujuan dan prinsip

Gate 3.9 merancang aktivitas berulang yang memberi tujuan bermain tanpa merusak fairness, memaksa pemain bermain berlebihan, atau menciptakan jalur ekonomi yang tidak sah. Cakupan:
- daily login/engagement check-in;
- daily missions;
- weekly missions;
- progress, claim, expiry dan history;
- mission rotation/catalog versioning;
- reward preview dan delivery status;
- notification entry points;
- anti-abuse, accessibility dan privacy.

Sistem ini tidak boleh mengubah hasil match, mendorong AFK/intentional loss, memberi keuntungan kompetitif tersembunyi, atau membuat tekanan kehilangan reward secara tidak sehat. Tidak menetapkan nilai XP, target, durasi, reset hour, streak, jumlah misi, reward item atau kuota sebelum keputusan produk.

## 2. Authoritative ownership

- Mission/Engagement Authority: catalog aktif, assignment, cycle, eligibility, progress projection, claim state dan audit.
- Match Authority: hanya hasil match online yang tervalidasi dan finalized; client/practice/bot results tidak menjadi sumber misi kompetitif.
- Campaign Authority: campaign event hanya bila rute/penyelesaian tervalidasi oleh sumber tepercaya.
- Progression Authority: satu-satunya authority untuk XP dan tier.
- Store/Inventory Authority: grant item/ownership sesuai kontrak fulfillment.
- Wallet Authority: satu-satunya pemilik ledger diamond. Mission diamond reward tetap **BLOCKED** sampai Wallet menambah source resmi, policy disetujui dan idempotent credit flow diimplementasikan.
- Notification/Inbox Authority: hanya menyampaikan event/status; tidak menambah progress atau claim reward.
- Client UI: menampilkan snapshot, mengirim intent dan merekonsiliasi hasil server; tidak menentukan eligibility/progress/reward.

## 3. Daily login / engagement check-in

Daily check-in harus berasal dari event sesi/account yang tervalidasi server-side, bukan jam perangkat, local storage, tombol UI saja atau klaim client.
- Server menentukan cycle berdasarkan timezone/reset policy yang disetujui; Gate ini tidak menetapkan reset hour atau timezone.
- Retry, reconnect, multi-device dan duplicate events harus idempotent.
- Satu account tidak dapat menggandakan check-in dengan reinstall, ganti device, manipulasi clock, logout/login atau replay request.
- Guest account dan account linking mengikuti Identity Gate 3.0–3.3; progress melekat pada internal game account, bukan device ID/public player ID.
- Streak, catch-up, missed-day recovery, first-day grace, consecutive login rewards dan calendar presentation tetap keputusan terbuka.
- Login/check-in tidak boleh otomatis menghasilkan diamond; reward mengikuti section 7.

## 4. Daily and weekly mission model

Setiap mission definition harus memiliki:
- immutable mission definition ID dan version;
- cycle type dan server-owned cycle boundaries;
- eligibility predicate dan trusted event types;
- target/progress semantics yang jelas;
- repeatability/uniqueness policy;
- reward definition reference;
- activation/expiry and claim window policy;
- localization key, display copy dan accessibility label;
- anti-abuse classification dan audit metadata.

Assignment dibuat server-side dan terikat game_account_id, catalog version dan cycle ID. Daily dan weekly cycle boundaries menggunakan waktu server yang konsisten; UTC cycle menjadi baseline kontrak Gate 1.9 sampai kebijakan final disetujui. Tidak boleh mengasumsikan reset tengah malam lokal pemain.

Mission examples are illustrative categories only, not approved live objectives:
- complete eligible online match;
- participate in finalized team match;
- complete approved campaign objective;
- use approved gameplay mechanic in a valid match.

Avoid missions that reward AFK, intentional death/loss, spawn farming, harassment, team sabotage, kill trading, exploiting matchmaking, excessive spending or reporting other players. Kills/damage/score are eligible only if sourced from trusted finalized match events and abuse-reviewed.

## 5. Progress calculation and integrity

- Only server-validated events from owning authorities update progress.
- Online match progress requires finalized trusted Match Authority event/result; abandoned, invalid, replayed, client-reported or practice/bot match outcomes do not count unless a separately approved non-competitive objective explicitly says otherwise.
- Campaign progress requires trusted campaign completion event.
- Client can request refresh but cannot submit arbitrary progress increments, result payloads, winner, kills, XP or timestamps.
- Event consumption is idempotent by authoritative event ID + mission assignment/version.
- Progress updates are monotonic where mission semantics require it; correction uses audited server-side correction event, not client overwrite.
- Duplicate, late, out-of-order and replayed events are handled deterministically.
- Catalog changes do not silently rewrite an already assigned mission; migration/retirement behavior must be versioned.
- Server validates cycle, eligibility, ownership, mission state and policy on every update/claim.

## 6. Claim lifecycle and delivery

Proposed lifecycle:
`ASSIGNED → IN_PROGRESS → COMPLETED_UNCLAIMED → CLAIM_PENDING → CLAIMED`
Alternative terminal states such as expired, retired or ineligible must be explicit and audited.

- Auto-claim versus manual claim is a product decision; no default assumed.
- If manual claim is selected, server validates completion, cycle, claim window, current account, catalog version and idempotency.
- A repeated claim returns the canonical prior result; it never grants a second reward.
- Mission completion, reward entitlement and delivery status are distinct. A UI animation or notification is not proof of grant.
- Reward delivery is delegated to owning authority with durable idempotent outbox/reconciliation.
- Partial failure must be recoverable without double XP, duplicate item ownership or duplicate ledger entries.
- Expiry and unclaimed rewards policy must be disclosed before activation.

## 7. Reward policy and economy safeguards

Allowed reward candidates only after product approval:
- XP: Progression Authority applies approved XP amount and source attribution.
- Cosmetic/store item: Store/Inventory Authority issues a valid permanent entitlement through its fulfillment flow.
- Non-economic recognition: badge/title/banner only if a trusted authority/catalog supports it.

**Diamond reward restriction:** Mission/achievement diamond credit is blocked under current Wallet source contract. Do not reuse TournamentPrize or TopUp source as a workaround. A future MissionReward bucket/source requires separate wallet schema, API, ledger, transfer/provenance, refund/correction and fraud review, followed by explicit approval and implementation.

Current global diamond rules remain unchanged: all diamond balances are transferable between players, including TopUp and tournament reward diamonds; provenance is retained for audit. Mission reward restriction is because no authorized mission-credit source exists, not because diamond source is non-transferable.

No mission reward may grant AttributeEquipment competitive stats. Cosmetic rewards remain cosmetic; any attribute-bearing item is subject to Gate 1.7 approval and competitive fairness safeguards.

## 8. UX, calendar and player communication

Candidate screens:
- Engagement calendar/check-in status;
- Daily missions;
- Weekly missions;
- mission detail/reward preview;
- claim result and reward delivery status;
- history/expired state where approved.

UI must show source-of-truth state, clear progress semantics, cycle deadline with timezone context, reward type and delivery status. Loading, empty, offline, stale, claim pending, claim failed, expired and session expired states required.
- Countdown is display-only; server cycle boundary decides expiry.
- Local cache is not proof of completion or claim.
- Notification deep links reauthorize and fetch current mission state.
- Avoid manipulative countdowns, shame language, deceptive scarcity, forced notifications and punitive streak loss.
- Notifications are opt-in/controlled by system preferences and product privacy policy.
- Accessibility: readable text, screen reader labels, non-color-only status, reduced-motion option and one-hand mobile navigation.
- No UI element may imply a reward has been granted before the owning authority confirms it.

## 9. Anti-abuse and fairness

Threats include clock manipulation, multi-device replay, multiple accounts, bot/AFK farming, match collusion, kill trading, event spoofing, catalog tampering, claim replay, duplicate outbox delivery and abuse of referral/social systems.
- Server-side eligibility and event provenance are mandatory.
- Risk signals prioritize review; they do not alone prove cheating or trigger permanent moderation.
- Mission objectives must not incentivize toxic behavior, spam reports, harassment, griefing or deliberate match loss.
- Competitive queue/match integrity takes precedence over mission completion.
- Abuse correction must be auditable and must not mutate Wallet from client/support/moderator UI.

## 10. API/service contract — proposal only

Candidate endpoints:
- `GET /v1/me/engagement`
- `GET /v1/me/missions?cycle=daily`
- `GET /v1/me/missions?cycle=weekly`
- `GET /v1/me/missions/{assignment_ref}`
- `POST /v1/me/missions/{assignment_ref}/claim`
- `GET /v1/me/missions/history`

All endpoints derive principal from verified session. Client cannot supply account owner, progress increment, reward amount, XP, item ownership, diamond source or authoritative event ID. Mission event ingestion is internal service-to-service only, authenticated, idempotent and audited. These are contracts, not implemented APIs.

## 11. Acceptance scenarios — NOT RUN

- [ ] Daily check-in is server-owned, cycle-bound and idempotent across devices/reinstall/reconnect.
- [ ] Device clock/timezone manipulation cannot duplicate or prematurely reset check-in.
- [ ] Daily/weekly assignment binds account, cycle and immutable catalog version.
- [ ] Only trusted finalized match/campaign events update progress.
- [ ] Practice/bot/client-submitted/invalid/replayed results do not grant competitive mission progress.
- [ ] AFK, intentional loss, kill trading, harassment and exploit farming are not incentivized.
- [ ] Duplicate/late/out-of-order events produce deterministic progress.
- [ ] Mission catalog update does not silently rewrite assigned objective.
- [ ] Claim validates owner, eligibility, cycle, state, version and idempotency.
- [ ] Retry/partial failure cannot double-grant XP, item or diamond.
- [ ] XP grant only through Progression Authority; item through Store/Inventory Authority.
- [ ] Mission diamond reward is rejected until an approved Wallet MissionReward source exists.
- [ ] All existing diamond buckets remain transferable and provenance auditable.
- [ ] Notification/deep link cannot claim or alter mission state without authenticated server action.
- [ ] UI clearly distinguishes completed, claim pending, claimed, failed and expired.
- [ ] Offline/stale cache cannot display false completion or reward grant.
- [ ] Accessibility, localization, reduced motion and Android small-screen states are tested.
- [ ] Security, replay, abuse, concurrency, backend and Android tests pass before release.

## 12. Open product decisions

Daily/weekly reset timezone and boundary; check-in definition; streak/catch-up/grace policy; mission catalog and rotation; objectives and targets; assignment count; repeatability; claim mode/window; reward values and budget; notification preferences; history retention; localization; anti-abuse thresholds; XP and item reward catalog; MissionReward wallet source; legal/privacy review; analytics and retention. No numerical values, reward rates, reset times or thresholds are invented.

## 13. Status and exit criteria

Gate 3.9 is product rules, reward integrity and UX/service contract only. No daily login runtime, mission catalog service, progress worker, claim API, UI, XP/item grant integration, Wallet MissionReward source, notification worker, backend deployment, Unity compilation, Play Mode or Android validation is implemented or claimed.

Gate closes after product decisions are approved, Mission/Engagement Authority and event pipeline are implemented, reward-owning services are integrated, anti-abuse and idempotency tests pass, and Android acceptance tests pass.

**Status akhir Gate 3.9:** dokumentasi dan rancangan kontrak saja — tidak ada fitur runtime yang diklaim selesai.
