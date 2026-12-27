# NusantaraFPS — Player Profile Customization, Avatar Collection, Nameplates, Frames & Profile Showcase Gate 4.1

**Status: product and integration contract only. No live customization service, asset CDN, UI, backend or Unity/Android implementation is claimed.**

## 1. Purpose and authority boundaries

Gate 4.1 defines player-controlled visual customization for the social/profile surfaces: avatar, profile frame, nameplate, title, badge and trophy showcase. It extends Gate 3.4 profile/privacy, Gate 4.0 achievement/title/trophy entitlements, Gate 1.6 store/inventory fulfillment and Gate 1.7 equipment/fairness boundaries.

- Profile Presentation is a proposed read/orchestration domain; it does not mint ownership.
- Inventory Authority is the source of truth for owned cosmetic entitlements and catalog availability.
- Achievement Authority supplies earned title/badge/trophy entitlements under Gate 4.0.
- Profile Authority owns allowed profile fields and visibility settings under Gate 3.4.
- Client sends selection intent only. Server validates account, ownership, compatibility, visibility and catalog state before persisting an equipped presentation.
- Public Player ID, username, display name and avatar are never authentication credentials or proof of ownership.

## 2. Customization surfaces

Candidate customizable components:
- Avatar portrait: initially curated catalog assets only.
- Profile frame: decorative border around the avatar.
- Nameplate: decorative background/label treatment for approved display name.
- Title: earned or otherwise legitimately entitled cosmetic text from Gate 4.0.
- Badge: earned/owned decorative insignia.
- Trophy showcase: selected earned trophy references with privacy-filtered display.
- Optional profile background/banner: deferred until asset moderation, storage and performance policy is approved.

This gate does not approve specific asset artwork, rarity tiers, numerical slot limits, catalog size, unlock thresholds, prices or release dates.

## 3. Ownership, unlock and equip rules

- Every selectable asset has a stable server catalog ID, asset type, catalog version, lifecycle state and ownership source.
- Store cosmetics are owned only after Store/Inventory Authority confirms successful fulfillment. A pending payment, client receipt screenshot or local cache is not ownership.
- Achievement titles, badges and trophies require Gate 4.0 trusted unlock records.
- Free starter assets must be explicitly listed in the authoritative catalog; no client-generated IDs or arbitrary URL assets.
- Equip/unequip requests are authenticated, idempotent and validated against current ownership, item type, catalog status, slot compatibility and profile policy.
- Retired assets follow an explicit grandfather/unequip policy; they are not silently converted into different assets.
- Refund, chargeback, fraud revocation and account recovery use owning authority audited correction workflows; profile presentation cannot override ownership.
- Cosmetic assets are non-transferable unless a future separately approved product policy explicitly changes that rule. Existing store-item non-transferability remains unchanged.

## 4. Profile layout and showcase

The profile view may combine identity header, avatar/frame, nameplate, title, selected badges, trophy showcase and allowlisted career summary. Layout must degrade gracefully when an asset is unavailable, retired, blocked by policy or not visible to the viewer.

- Server returns only presentation references the viewer is authorized to see.
- A viewer's cached profile is not authoritative; privacy/block changes must invalidate or revalidate cached data.
- The owner preview may show private selections to the owner, but public/friend views must obey Gate 3.4 visibility.
- Block rules from Social Authority apply to discovery and interaction; profile customization must not reveal block state.
- No presence, last-seen, party, match location, account contact, recovery, session or moderation details are added by this gate.
- Public showcase must not imply tournament award settlement, rank validation or endorsement beyond the underlying verified record.

## 5. Asset pipeline, safety and performance

A future asset pipeline must validate file type, dimensions, size, animation/frame budget, transparency, color profile and platform compatibility. Uploaded user assets and arbitrary remote URLs remain disabled until moderation, privacy, storage, copyright, malware and cost controls are approved.

- Prefer curated bundled/catalog assets with immutable IDs and versioned manifests.
- CDN/object storage delivery must use controlled, non-executable formats and safe cache invalidation.
- Missing/corrupt assets use a neutral fallback; never trust client-provided file path or URL.
- Moderate offensive, impersonating, copyrighted, hateful, sexual, violent-extremist and scam content under a documented policy.
- Provide reporting/removal workflow, moderator audit, appeal and safe replacement behavior.
- Optimize thumbnails and full profile assets for Android memory, bandwidth, low-end devices and small screens.
- Respect localization, readable contrast, accessibility labels, reduced motion and data-saver preferences.

No storage provider, CDN, image upload, moderation scanner or asset budget is selected here.

## 6. Competitive fairness boundary

Avatar, frame, nameplate, title, badge, banner and trophy showcase are presentation-only. They must not change health, movement, sprint, reload, aim, recoil, weapon swap, hitbox, visibility, audio, matchmaking, MMR or rewards. They must not be implemented as AttributeEquipment.

Gate 1.7 remains controlling: AttributeEquipment competitive bonuses stay disabled until approved formulas, balance, authoritative runtime and fairness validation exist. Cosmetic display must not alter combat readability; faction GARUDA/RAJAWALI identification and enemy readability remain governed by match HUD rules, not profile cosmetics.

## 7. Privacy and public display

Profile owner controls visibility under Gate 3.4. The service must filter each field and cosmetic reference for the requesting viewer and current privacy/block policy. Private achievements/trophies remain hidden; no hidden ownership, moderation, purchase, account or recovery data leaks through asset URLs, metadata, filenames, API errors or cache keys.

Do not expose private asset inventory merely because one item is equipped publicly. Public profile responses should contain only the selected, approved presentation and explicitly public collection references.

## 8. Proposed API boundaries (not deployed)

Potential authenticated operations:
- `GET /v1/me/profile-presentation` — owner view and current equipped selections.
- `GET /v1/players/{public_player_id}/profile-presentation` — viewer-filtered public presentation.
- `GET /v1/me/cosmetics/catalog?type=...` — catalog plus owned/equippable state.
- `PUT /v1/me/profile-presentation` — selection intent for allowed slots, validated server-side.
- `POST /v1/me/profile-presentation/preview` — optional non-persistent preview, with no ownership mutation.

The API must derive account identity from verified session context, never a client-supplied owner ID. Use revision/ETag or equivalent optimistic concurrency to avoid overwriting another device's newer selection. Reject unknown slots, wrong item types, unowned items, stale incompatible catalog versions and invalid visibility. No API is implemented by this document.

## 9. Data and consistency contract

Persist equipped selection references by internal account ID and stable catalog IDs, plus catalog revision, profile presentation revision, update timestamp and audit metadata. Do not duplicate the full inventory or achievement record in profile storage. Resolve ownership from owning domains or trusted revisioned snapshots.

Cross-device updates must be deterministic: concurrent writes use revision conflict handling; retry with same idempotency key returns the same outcome; stale clients refresh before retry. Outbox events may invalidate profile caches or notify clients after commit. Notification does not equip assets or grant ownership.

## 10. Acceptance checklist — NOT RUN

- [ ] Client cannot create ownership, arbitrary catalog IDs, URLs or asset file paths.
- [ ] Unowned, refunded/revoked, retired or incompatible items cannot be newly equipped.
- [ ] Store cosmetics require confirmed Store/Inventory fulfillment.
- [ ] Titles/badges/trophies require Gate 4.0 trusted entitlements.
- [ ] Equip/unequip is authenticated, idempotent, revision-safe and audited.
- [ ] Public and friend views enforce Gate 3.4 privacy and Social Authority block rules.
- [ ] Hidden inventory, private achievements, moderation evidence and account data do not leak.
- [ ] Missing/corrupt assets use safe fallback and cannot crash profile UI.
- [ ] Asset validation, moderation, copyright and removal/appeal workflow are tested.
- [ ] Profile cosmetics have no combat, hitbox, matchmaking, MMR or reward effect.
- [ ] AttributeEquipment remains disabled for competitive stats until Gate 1.7 approval.
- [ ] Low-end Android, bandwidth, cache invalidation, localization, accessibility and reduced-motion tests pass.
- [ ] Concurrent device updates, stale revisions, replay and ownership revocation are tested.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests pass before release.

## 11. Open product decisions

Avatar/frame/nameplate/banner catalog; default assets; slot count; layout; asset sizes/formats; animation policy; catalog rotation; prices and free unlocks; rename/display-name integration; public showcase limits; privacy defaults; retired-item treatment; CDN/storage/moderation provider; localization; cache lifetime; performance budgets; reporting/appeal policy. No values or provider decisions are invented.

## 12. Verified status and exit criteria

- [x] Authority boundaries, candidate surfaces, ownership/equip rules, privacy, asset safety, fairness and API/data contracts documented.
- [ ] Curated asset catalog and pipeline approved — not done.
- [ ] Profile presentation backend/API and revision conflict handling implemented — not done.
- [ ] Inventory/Achievement entitlement integration implemented — not done.
- [ ] Profile customization and showcase UI implemented — not done.
- [ ] Asset moderation, CDN/storage, cache invalidation and operational controls implemented — not done.
- [ ] Security, concurrency, privacy, performance and Android tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests — not run.

**Gate 4.1 is documentation and integration contract only. No live profile customization or asset pipeline is claimed.**


## Addendum — Profile showcase of championship records Gate 5.6

Profile showcase may expose only public, finalized championship/MVP entitlements and approved event-time team identity under Gate 3.4 privacy, social block rules and event consent. It must not reveal private roster/account data, moderation/security evidence or payment details. Ceremony/Hall of Fame display does not itself grant ownership.

## Addendum — Mobile profile presentation performance and accessibility Gate 5.12

Profile cosmetics and showcase should use bounded thumbnail sizes, lazy loading, safe cache eviction, scalable text and accessible labels. Asset cache cannot prove ownership or equip entitlement; server validation remains required. Avoid large eager asset downloads and ensure account privacy/block rules apply to cached views. No asset pipeline, performance benchmark or Android validation is implied.
