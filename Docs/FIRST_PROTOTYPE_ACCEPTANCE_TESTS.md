# NusantaraFPS — First Prototype Acceptance Tests

Repository: `Caniago123a/NusantaraFPS`
Branch: `feature/faksi-skenario-nusantara`
Target: Unity 6.3 LTS / Android

## Purpose and status

This checklist defines the first local greybox vertical-slice verification. It is a test plan, not a test report. Every item remains **NOT RUN** until someone opens the project in Unity, performs the check, and records the result. Source-code presence is not runtime evidence.

The first prototype is one local player plus practice bots. It is not a ten-human-player online match.

## A. Before opening Play Mode

- [ ] Open the project with Unity 6.3 LTS.
- [ ] Wait for import and inspect the Console.
- [ ] Resolve compile errors before continuing; record the first error and affected file if any remain.
- [ ] Run `NusantaraFPS/Validate Map Scenes`; save the report. Missing catalog scenes are expected at this stage and must not be reported as completed maps.
- [ ] Run `NusantaraFPS/Build First Prototype Scene`.
- [ ] Confirm `Assets/Scenes/Prototype_DesaNusantara.unity` exists and is saved.
- [ ] Confirm the builder preserved existing Build Settings entries and added the prototype scene.

## B. Scene and mobile HUD

- [ ] Open the generated prototype scene and confirm there is one local player, practice bots, a practice target, a TDM manager, and the greybox village.
- [ ] Confirm HUD labels use GARUDA (Biru) and RAJAWALI (Merah), not BLUE/RED or legacy faction names.
- [ ] Test joystick movement and touch-look independently.
- [ ] Test FIRE and LOMPAT independently; verify their touch regions do not overlap.
- [ ] Test on at least one narrow/tall aspect ratio and one device with a display cutout if available.
- [ ] Confirm all controls remain inside the safe area and the look region still receives touch input.
- [ ] Record frame rate, device model, Android version, and any heat/memory issue during a short session.

## C. Local combat and match rules

- [ ] Confirm a bot without a valid opposing `TeamIdentity` does not become a target.
- [ ] Confirm a bot selects only living players on the opposing team.
- [ ] Confirm same-team damage does not reduce health.
- [ ] Confirm opposing-team damage reduces health.
- [ ] Confirm one elimination increments only the attacker's team score once.
- [ ] Confirm the timer reaches zero and ends the match.
- [ ] Confirm reaching the score limit ends the match.
- [ ] Confirm weapons stop firing after match completion.
- [ ] Confirm dead players do not respawn after match completion.


- [ ] Confirm the result overlay is hidden during the match and appears only after the match ends.
- [ ] Confirm GARUDA win, RAJAWALI win, and draw labels match the final score.
- [ ] Confirm the final score is displayed correctly and the overlay blocks gameplay touches after match completion.

### C2. Local individual match statistics

- [ ] Confirm a valid opposing hit is recorded as damage for assist attribution.
- [ ] Confirm the final opposing hit adds exactly one kill to the attacker.
- [ ] Confirm the eliminated player receives exactly one death.
- [ ] Confirm a different teammate who damaged the victim within the assist window receives one assist.
- [ ] Confirm the killer does not also receive an assist for the same elimination.
- [ ] Confirm same-team damage and self-damage do not create kill/assist credit.
- [ ] Confirm damage outside the assist window does not award an assist.
- [ ] Confirm statistics reset when a new local match begins.
- [ ] Confirm a death without an attributable attacker still increments the victim's death count.
- [ ] Confirm practice targets without player identity do not change player K/D/A.

- [ ] Confirm the local HUD shows the local player's K/D/A while the match is running.
- [ ] Confirm the result overlay shows the same final local K/D/A after match completion.
- [ ] Confirm a scene without a resolvable local TeamIdentity safely shows zero stats rather than another player's data.

These are local session statistics only. Persistence, anti-cheat validation, cross-session history, and online authoritative stats remain unimplemented.

## D. Team spawn behavior

- [ ] Confirm the prototype builder creates five GARUDA and five RAJAWALI spawn markers.
- [ ] Confirm a GARUDA player respawns only at an eligible GARUDA marker.
- [ ] Confirm a RAJAWALI player respawns only at an eligible RAJAWALI marker.
- [ ] Place an obstruction near a marker and confirm the blocked marker is rejected.
- [ ] Place a living opponent within the configured 8 metre exclusion radius and confirm that marker is rejected.
- [ ] Confirm fallback behavior when every team marker is rejected; record the selected position and whether it is safe.
- [ ] Repeat respawn tests several times to detect inconsistent placement.

## E. Roster contract tests (model-level; not online gameplay)

Use isolated test data or Unity tests; do not create ten real accounts just to validate the pure roster rules.

- [ ] Ten unique player IDs can be assigned as exactly five GARUDA and five RAJAWALI.
- [ ] Nine or eleven participants are rejected for a locked 5v5 roster.
- [ ] Duplicate, empty, or missing player IDs are rejected.
- [ ] A locked roster with a 4/6 or 6/4 split is rejected.
- [ ] A roster containing a disconnected participant is rejected by the local start-readiness gate.
- [ ] A valid locked 5/5 roster is accepted by the local preflight gate.

Passing these model checks does not prove server authority, network synchronization, matchmaking, or online combat.

## F. Evidence required before marking the prototype verified

Record all of the following in a dated test report:

1. Unity editor version and project commit SHA.
2. Compile result and Console errors/warnings.
3. Scene asset path and Build Settings result.
4. Checklist pass/fail for sections B–E.
5. Android device model, Android version, screen resolution/aspect ratio, and observed performance.
6. Screenshots or short recordings for HUD, controls, combat, respawn, and match end.
7. Known defects and the next corrective commit.

## Current result

**NOT RUN — no Unity Editor compilation, scene-builder execution, Play Mode test, model test run, Android device test, or APK build is claimed by this document.**

Next milestone: complete sections A–D on the first greybox scene, fix blocking defects, then run section E as automated EditMode tests where the project test setup permits. Only after the local vertical slice passes should production map-scene work expand beyond the first prototype.


## G. Inventory and equipment contract checks (model-level; NOT RUN)

- [ ] A valid inventory can represent cosmetic asset ownership and permanent store item ownership separately.
- [ ] A cosmetic asset ID alone does not grant ownership of an attribute-equipment store item.
- [ ] Duplicate or malformed permanent store item IDs are rejected.
- [ ] An attribute equipment item not present in permanent store ownership is rejected by loadout validation.
- [ ] A Cosmetic catalog item cannot be equipped in an attribute-equipment loadout.
- [ ] An AttributeEquipment catalog item cannot be equipped in a cosmetic-only loadout.
- [ ] An unavailable attribute equipment item is rejected.
- [ ] Attribute equipment outside Outfit, Headgear, Backpack, Gloves, or Footwear is rejected.
- [ ] Duplicate occurrences of the same attribute equipment item ID are rejected.
- [ ] Multiple distinct items in one category are evaluated against the approved server slot configuration; the client snapshot validator must not invent a one-item-per-category rule.
- [ ] Bonus values above 5%, negative values, NaN, Infinity, invalid source item IDs, and duplicate stats on one catalog item are rejected.
- [ ] Different valid equipped items can each retain their own per-item bonus without a combined 5% validation cap.
- [ ] Missing new ownership data fails closed and does not create ownership.

These are source-contract acceptance cases only. No automated test runner or Unity compilation has been executed for this update.


### G2. Central attribute aggregate resolver (model-level; NOT RUN)

- [ ] Resolver rejects null or invalid inventory, catalog, or loadout snapshots.
- [ ] Resolver includes only bonuses from equipped item IDs present in the validated catalog and permanent ownership snapshot.
- [ ] Resolver rejects a bonus whose source item ID does not match its catalog item.
- [ ] Two different equipped items can contribute the same stat and their percentages remain separately attributable by source item.
- [ ] A combined contribution above 5% across different valid items is accepted; the 5% rule remains per item, not per loadout.
- [ ] Duplicate occurrences of the same stat from the same source item are rejected.
- [ ] Un-equipped catalog items do not contribute to the aggregate.
- [ ] Resolver does not invent baseline values, final gameplay stats, rounding, or additive/multiplicative behavior.

Resolver tests are not run. This is not proof that the backend or runtime gameplay uses the aggregate.


### H. Store purchase contract checks (model-level; NOT RUN)

- [ ] Purchase request accepts a valid request ID and catalog item ID.
- [ ] Empty, overlong, or invalid-character request/item IDs are rejected.
- [ ] Purchase request contains no client-supplied account ID, price, balance, ownership, or attribute bonus.
- [ ] A successful response with missing transaction ID, negative balance, error code, missing inventory, or invalid inventory is rejected.
- [ ] A rejected response without an error code is rejected.
- [ ] A rejected response with a valid error code does not grant ownership in the client.
- [ ] Retrying the same request ID is idempotent at the backend and does not charge twice (backend integration test required).
- [ ] Concurrent purchase requests cannot spend the same diamond balance twice (atomic backend transaction test required).
- [ ] Client never grants an item or reports success before a valid authenticated server confirmation.

These are acceptance cases only. No automated test, backend transaction, wallet debit, Google Play Billing, or Unity runtime integration has been executed.


### I. Diamond wallet and ledger contract checks (model-level; NOT RUN)

- [ ] Wallet snapshot accepts nonnegative purchased and tournament-prize balances with a valid revision.
- [ ] Negative bucket balances, malformed revisions, and total-balance overflow are rejected.
- [ ] TopUp ledger entries are accepted only as Purchased-bucket credits.
- [ ] Tournament prize ledger entries are accepted only as TournamentPrize-bucket credits.
- [ ] Store purchase entries are accepted only as debits; bucket spending priority remains a backend/product decision.
- [ ] Tournament transfer entries are accepted from either Purchased or TournamentPrize bucket and require a counterparty player ID.
- [ ] Purchased diamonds and TournamentPrize diamonds can both be represented in transfer debit/credit entries while retaining their original provenance.
- [ ] Non-UTC timestamps, malformed transaction IDs, nonpositive amounts, invalid enums, and unexpected counterparty IDs are rejected.
- [ ] Duplicate transaction IDs in one history snapshot are rejected.
- [ ] Backend transfer processing atomically debits sender and credits recipient, and an idempotent retry cannot duplicate either side (backend integration test required).
- [ ] Client cannot directly change wallet balances or treat a locally submitted match result as a diamond award.

These are source-contract acceptance cases only. No automated tests, wallet backend, Google Play Billing, transfer service, Unity compile, Play Mode, or Android test has been executed.


### J. Player-to-player diamond transfer DTO checks (model-level; NOT RUN)

- [ ] A transfer request accepts a valid request ID, recipient player ID, either valid provenance bucket, and a positive amount.
- [ ] Empty/overlong/invalid-character request or recipient IDs, invalid bucket enums, zero amount, and negative amount are rejected.
- [ ] The request has no sender ID, account ID, client balance, client price, or client transaction ID; sender identity is resolved from the authenticated session.
- [ ] Both Purchased (TopUp-origin) and TournamentPrize buckets are accepted as transfer sources.
- [ ] An accepted response requires a valid transaction ID, no error code, and a valid updated sender wallet.
- [ ] A rejected response requires an error code and cannot claim a transaction ID.
- [ ] An invalid optional wallet in a rejected response is rejected.
- [ ] Backend verifies recipient, self-transfer policy, available balance, limits, risk checks, and idempotency.
- [ ] Backend commits sender debit and recipient credit atomically while preserving source provenance; retry cannot duplicate either side (backend integration test required).
- [ ] Client does not show success or alter wallet state before a valid authenticated service response.

These are DTO/source-contract cases only. No automated tests, backend transfer endpoint, database transaction, transfer UI, Unity compile, Play Mode, or Android test has been executed.


### K. Diamond transfer backend transaction/security tests (DESIGN — NOT RUN)

- [ ] Server derives sender internal account only from verified authentication context.
- [ ] Request-supplied sender/account identifiers cannot change the authenticated sender.
- [ ] Recipient public ID resolves server-side without exposing private account data.
- [ ] Both Purchased and TournamentPrize provenance buckets can be transferred.
- [ ] Selected-bucket insufficient balance rejects even when the other bucket has funds.
- [ ] Same sender + request ID + same payload returns the original transaction result.
- [ ] Same sender + request ID + different payload is rejected as an idempotency conflict.
- [ ] Concurrent duplicate requests create exactly one debit/credit pair.
- [ ] Concurrent transfers cannot overspend a bucket or create negative balances.
- [ ] Sender debit and recipient credit commit atomically or both roll back.
- [ ] Recipient receives the same provenance bucket that was debited from sender.
- [ ] Paired ledger records share transfer group ID and reconcile exactly.
- [ ] A simulated crash at every transaction boundary cannot leave a one-sided transfer.
- [ ] Retry after client timeout does not mint or debit diamonds twice.
- [ ] Wallet revisions and integer-overflow checks remain correct under concurrent credits.
- [ ] Transfer corrections use audited compensating entries rather than editing ledger history.
- [ ] Restricted accounts, rate limits, and risk controls are enforced server-side.
- [ ] Logs contain no bearer tokens, credentials, or unnecessary personal data.

These are backend integration/security test requirements only. No database, backend runtime, endpoint, automated test suite, or live transfer has been deployed or run.


### L. Backend architecture release-gate checks (DESIGN — NOT RUN)

- [ ] API resolves internal account only from a verified identity-provider token.
- [ ] Public player IDs cannot authorize private profile, wallet, or account operations.
- [ ] Wallet, Store, progression, tournament, match, and profile modules enforce their own mutation ownership.
- [ ] Wallet ledger and idempotency record commit in the same transaction as wallet balance changes.
- [ ] Transactional outbox delivery is idempotent and cannot repeat wallet mutations.
- [ ] Google Play receipt verification is server-side; client purchase callbacks alone never credit diamonds.
- [ ] Tournament prize credits require a finalized trusted award ID and are idempotent.
- [ ] Match results originate only from trusted match authority and a locked 5v5 roster.
- [ ] Local practice and client-submitted K/D/A cannot grant XP, diamonds, or competitive statistics.
- [ ] Secrets, service credentials, and database credentials are absent from client builds and repository history.
- [ ] Backup restore, ledger reconciliation, privacy retention, and account recovery are tested before production.
- [ ] Provider, hosting, database, quotas, overage costs, and migration path are documented before Gate 1 implementation.

These are architecture release gates only; no backend or production integration test has been run.


### M. Backend provider Gate 0 / proof-of-concept release checks (DESIGN — NOT RUN)

- [ ] Provider selection remains blocked until owner approval and current price/region verification.
- [ ] Existing UGS anonymous identities are preserved; no silent migration or wallet split.
- [ ] PlayFab proof of concept verifies authenticated server calls with synthetic accounts only.
- [ ] UGS + relational backend proof of concept verifies token validation and maps one identity to one internal game account.
- [ ] Sandbox transfer proves atomic sender debit + recipient credit + paired ledger + idempotency under retries and concurrency.
- [ ] No client build contains database service-role keys, provider secrets, signing keys, or privileged credentials.
- [ ] Dedicated authoritative server build is tested for Indonesia latency; Relay/listen-host is not accepted as ranked authority.
- [ ] Unity Economy new-project sign-up and Unity Multiplay Hosting are not assumed available.
- [ ] Supabase pausing, backups, and paid-plan cost are recorded before relying on it.
- [ ] Firebase Blaze billing-account requirement and overage exposure are recorded before deployment.
- [ ] PlayFab development-mode account cap, MPS region, VM hours, and Asia egress are verified before production planning.
- [ ] No real payment, real wallet balance, paid plan, or production account migration is used during proof of concept.

These are design requirements only; no provider selected, test run, or backend deployment is claimed.


### N. UGS anonymous identity dan room session audit (SOURCE REVIEW / TESTS NOT RUN)

- [ ] Unity Services initialization dan AuthenticationService access diuji pada cold start sesuai versi package yang terkunci.
- [ ] Anonymous sign-in pada sesi baru tidak disalahartikan sebagai akun permanen yang otomatis dapat dipulihkan.
- [ ] Sesi anonim tersimpan, sign-out, reinstall, clear data, dan kehilangan perangkat diuji terpisah.
- [ ] Kegagalan jaringan saat initialize/sign-in dapat di-retry tanpa membuat duplicate internal game account.
- [ ] Concrete `IPlayerAccessTokenProvider` tersedia dan hanya mengembalikan short-lived access token dari sesi aktif.
- [ ] Profile request menolak token kosong/kedaluwarsa; backend memverifikasi issuer, audience, signature, dan expiry.
- [ ] Provider subject dipetakan server-side ke satu internal `game_account_id`; client tidak dapat menentukan account owner.
- [ ] Account linking mempertahankan profil, wallet, progression, inventory, dan tournament history pada account ID yang sama.
- [ ] Login perangkat kedua setelah linking memuat akun internal yang sama.
- [ ] Reinstall guest tanpa recovery method menampilkan batasan pemulihan dengan jujur dan tidak menjanjikan restore.
- [ ] Room create/join/leave tetap berfungsi tanpa menjadikan room code sebagai bukti autentikasi.
- [ ] Roster preflight lokal tidak dapat memulai ranked match tanpa otoritas server yang terverifikasi.
- [ ] Relay/session setup tidak dianggap sebagai replikasi movement, firing, damage, health, respawn, score, atau match result.

Audit source Gate 0.1 selesai untuk file yang dicantumkan dalam `Docs/UGS_ANONYMOUS_IDENTITY_AUDIT_GATE_0_1.md`. Checklist di atas belum dijalankan; belum ada provider permanen, token verification backend, account linking/recovery, deployment, Unity compile, atau Android test.


### O. Identity adapter & backend POC Gate 0.2 (DESIGN — NOT RUN)

- [ ] POC uses sandbox-only synthetic accounts; no real player identity, payment, or wallet is migrated.
- [ ] Provider verification uses the official documented server-side mechanism for the selected environment.
- [ ] Missing, expired, revoked, wrong-issuer/audience, wrong-provider, or wrong-environment credentials are rejected as applicable.
- [ ] Backend derives provider subject only from verified credential context; request-supplied player/account IDs cannot impersonate a user.
- [ ] Provider + issuer + subject has a unique active mapping to one internal game account.
- [ ] Concurrent first sign-ins for the same identity cannot create duplicate internal accounts.
- [ ] A linked identity cannot be claimed by another internal account or merged automatically.
- [ ] Repeated authenticated identity reads return the same sandbox account mapping.
- [ ] Provider outage and timeout fail safely without creating duplicate accounts or changing wallet state.
- [ ] Sandbox and production credentials, databases, and identity namespaces are isolated.
- [ ] No privileged provider/database secret is embedded in the Android client or committed to the repository.
- [ ] Unity 6.3/Android compatibility, account recovery, region, billing prerequisites, quotas, and overage are documented with evidence.
- [ ] Candidate comparison covers PlayFab and UGS + relational backend; no winner is declared without executed evidence.
- [ ] Owner approval is obtained before provider selection, production account migration, paid service activation, or real player data processing.

Gate 0.2 remains design-only until a sandbox POC is executed with synthetic accounts. No provider, SDK, backend, database, or account migration is approved by this checklist.


### P. Backend identity sandbox preparation Gate 0.3 (PREPARATION ONLY)

- [ ] Sandbox and production provider projects, databases, credentials, endpoint URLs, and identity namespaces are isolated.
- [ ] Only synthetic identities are used; no production player accounts or database copies enter sandbox.
- [ ] No secret, token, password, service-role key, signing key, or connection string is committed or embedded in client assets.
- [ ] Secret storage uses host-side secret management with least privilege and per-environment rotation.
- [ ] .env.example contains placeholders only; local .env and credential files are ignored.
- [ ] Backend mapping derives provider identity from server-verified credential, never request-supplied account IDs.
- [ ] Unique active provider/issuer/subject mapping prevents duplicate or conflicting internal accounts.
- [ ] Concurrent first sign-in, invalid credentials, provider/environment mismatch, outage, and conflict tests are prepared.
- [ ] Logs are redacted and do not include authorization headers, tokens, passwords, OTPs, or unnecessary PII.
- [ ] Resolved Unity package versions are confirmed from lockfile before selecting SDK APIs.
- [ ] Region, latency, billing prerequisites, free quotas, overage, pause/suspend, backup, and export path are documented before sandbox creation.
- [ ] No provider project, database, backend deployment, payment, or real player migration is performed without explicit approval.

Gate 0.3 is documentation/repository preparation only. The sandbox and Gate 0.2 POC have not been created or executed.


### Q. Backend identity technical verification Gate 0.4 (DOCUMENTATION VERIFIED — POC NOT RUN)

- [ ] Backend validates UGS Authentication ID token signature using official JWKS and an approved JWT library; it does not merely decode the token.
- [ ] Backend validates allowed algorithm, exp, nbf, expected issuer, expected Unity project_id, and correct environment.
- [ ] JWKS is cached and rotated safely; key-not-found triggers a controlled refresh, not unbounded fetches.
- [ ] Provider subject is derived only from verified token claims; client-supplied player/account IDs are ignored.
- [ ] Tokens and Authorization headers are never written to logs.
- [ ] UGS anonymous account recovery limitation is communicated; linking and cross-device recovery are not assumed.
- [ ] PlayFab AuthenticateSessionTicket, if evaluated, is called only by trusted backend using server-held Title Secret Key.
- [ ] PlayFab UserInfo/PII response is minimized and not retained unnecessarily.
- [ ] PlayFab Evaluation Mode 1,000 lifetime account limit and MPS exclusion are respected; no billing/MPS enabled without approval.
- [ ] Unity 6.3 resolved package versions and API compatibility are confirmed before SDK/API implementation.
- [ ] Synthetic valid/expired/tampered/wrong-issuer/wrong-project/wrong-environment/concurrency/retry tests are executed and recorded.

Gate 0.4 documentation review is complete. No verifier, provider project, sandbox, deployment, or runtime test has been performed.


### R. UGS ID token verifier security contract Gate 0.5 (DESIGN ONLY — NOT IMPLEMENTED)

- [ ] Backend accepts only HTTPS bearer token input and rejects missing, malformed, ambiguous, or oversized headers.
- [ ] JWT signature is verified with maintained library and official Unity JWKS; decode-only validation is prohibited.
- [ ] Only documented/approved algorithm and key type are accepted; alg=none and token-supplied key URLs are rejected.
- [ ] JWKS cache has bounded TTL/timeout, controlled unknown-kid refresh, single-flight behavior, and safe key rotation.
- [ ] Backend fails closed if no trusted key is available; no signature-validation bypass during JWKS outage.
- [ ] Claims exp, nbf, issuer, project_id, subject, and aud are validated according to the current official Unity token profile; no undocumented values are invented.
- [ ] Backend derives provider subject from verified token only; client-supplied playerId/game_account_id cannot select an account.
- [ ] Unique transactional identity mapping handles concurrent first sign-in without duplicate accounts or automatic account merge.
- [ ] Tokens/Authorization headers are redacted from application, proxy, tracing, crash, and analytics logs.
- [ ] Identity verifier has no authority to mutate wallet, diamond transfers, XP, inventory, or tournament awards.
- [ ] Positive, negative, key-rotation, provider-outage, rate-limit, and log-redaction tests pass using synthetic fixtures.
- [ ] Official token profile, Unity 6.3 token API, and resolved packages are rechecked before implementation.

Gate 0.5 defines requirements only. No verifier code, endpoint, sandbox, deployment, or automated test has been created or run.


### S. Account linking and recovery security Gate 0.6 (POLICY DESIGN ONLY)

- [ ] Server-authoritative account security state machine is enforced; client displays only confirmed state.
- [ ] Linking challenge is random, single-use, short-lived, and bound to authenticated game_account_id, session, purpose, and provider flow.
- [ ] Expired, consumed, wrong-account/session/purpose, altered, and concurrently replayed challenges are rejected.
- [ ] Provider identity is verified server-side and unique mapping prevents linking an identity already owned by another account.
- [ ] Linking preserves the same internal game_account_id and all profile, campaign, rank, inventory, entitlement, statistics, history, and wallet ownership.
- [ ] New-device login resolves the same account; unknown identity follows explicit guest/new-account flow without silent duplication.
- [ ] Last recovery method cannot be unlinked without verified replacement and step-up authentication.
- [ ] Recovery approval requires reviewed evidence, verified new identity, uniqueness check, atomic rebind, session revocation, audit, and notifications where supported.
- [ ] Player tag, display name, screenshot, or purchase reference alone cannot prove ownership.
- [ ] Support never requests password, OTP, bearer/refresh token, or recovery code.
- [ ] Recovery denial, review, link, unlink, and provider outage do not mint, burn, move, or reclassify diamonds.
- [ ] Purchased/TopUp and TournamentPrize diamond buckets remain separately auditable; both remain transferable under approved project rule.
- [ ] Identity service cannot grant TopUp credit, tournament prizes, XP, or weapon entitlements.
- [ ] Synthetic end-to-end tests, privacy/security review, and actual support operation are complete before release.

Gate 0.6 is policy/acceptance design only. No login/link/recovery UI, endpoint, database, support workflow, or runtime test has been implemented.


### T. Player session lifecycle security Gate 0.7 (DESIGN ONLY)

- [ ] Provider credentials are verified server-side; client-supplied account IDs, player tags, room codes, and device IDs cannot authorize access.
- [ ] Session states CREATED, ACTIVE, RENEWAL_PENDING, EXPIRED, REVOKED, RISK_RESTRICTED, and CLOSED transition only through server-authoritative versioned updates.
- [ ] Expired/revoked credentials cannot call protected APIs; client clock changes cannot extend validity.
- [ ] Renewal races and stale responses cannot overwrite a newer session version.
- [ ] Logout-this-device and logout-all revoke the intended session scope; retries are idempotent and cannot reactivate sessions.
- [ ] Offline logout is shown as pending until server confirmation; UI never falsely claims global logout.
- [ ] Account recovery/rebind revokes sessions according to policy without deleting profile, wallet, inventory, rank, history, or entitlements.
- [ ] New-device login resolves the same internal game_account_id; provider outage does not silently create a replacement guest account.
- [ ] Reconnect restores only the same authenticated account and existing match participant; duplicate roster/combatant entries are rejected.
- [ ] Reconnect does not duplicate K/D/A, tournament entry, rewards, or wallet records.
- [ ] Room code/password alone cannot authenticate a player or authorize wallet access.
- [ ] Session lifecycle never mints, burns, transfers, or reclassifies diamonds and never grants XP/items.
- [ ] Purchased/TopUp and TournamentPrize buckets remain separately auditable and both transferable under the approved rule.
- [ ] Tokens/secrets are absent from logs, analytics, crash reports, and room metadata.

Gate 0.7 is design-only. No session backend, global logout, device UI, credential storage, or reconnect authority is implemented or tested.


### U. Match integrity & anti-cheat security Gate 0.8 (DESIGN ONLY)

- [ ] Match starts only with ten unique authenticated accounts and exactly five GARUDA plus five RAJAWALI from a server-locked roster version.
- [ ] Client cannot assign teams, lock roster, declare authoritative position, damage, health, ammo, cooldown, kill, death, assist, score, winner, timer, XP, or reward.
- [ ] Server validates movement, weapon ownership/configuration, fire/reload cadence, hit plausibility, line-of-sight/lag compensation, health, elimination, respawn, and score.
- [ ] Duplicate/replayed/stale match events and lifecycle transitions are rejected or idempotently reconciled.
- [ ] K/D/A, career stats, match history, XP, leaderboard, and tournament standings derive only from finalized trusted events.
- [ ] Cancelled/disputed/unresolved matches do not issue competitive awards before approved resolution.
- [ ] Practice bots, neutral targets, and local greybox results never affect ranked records or progression.
- [ ] Detection signals are reviewable; one heuristic/report alone does not cause irreversible permanent sanction.
- [ ] Tournament prize credit requires unique finalized tournament award; ordinary matches award zero diamonds.
- [ ] Match authority cannot mutate wallets; both Purchased/TopUp and TournamentPrize diamond buckets remain separately auditable and transferable.
- [ ] Outage or lost authoritative state cannot fabricate a winner or prize; evidence and tokens are handled with privacy controls.

Gate 0.8 is design-only. No authoritative server, anti-cheat runtime, tournament settlement, online 5v5, or security/load tests are implemented or verified.


### V. Tournament integrity & prize protection Gate 0.9 (DESIGN ONLY)

- [ ] Turnamen memiliki lifecycle server-authoritative berversi dari DRAFT sampai SETTLED/CANCELLED.
- [ ] Aturan, format, map, jadwal, kapasitas, biaya (jika disetujui), hadiah, MVP, tie-breaker, dan masa sanggah dipublikasikan sebelum pendaftaran.
- [ ] Pendaftaran menggunakan akun terautentikasi; akun ganda, slot ganda, dan pemain pada dua guild dalam satu Guild War ditolak.
- [ ] Captain hanya mengelola roster melalui otorisasi dan persetujuan anggota; roster lock tidak dapat diubah oleh klien.
- [ ] Bracket/seed berasal dari snapshot roster eligible dan algoritme berversi; perubahan memiliki audit trail.
- [ ] Hasil hanya diterima dari match authority Gate 0.8; placement/MVP bukan input bebas klien.
- [ ] Sengketa menahan award terkait sampai keputusan final; masa sanggah harus diumumkan sebelum pendaftaran.
- [ ] Prize award hanya dikirim setelah FINALIZED dan masa sanggah berakhir, dengan awardId unik dan idempotency.
- [ ] Wallet hanya menerima award tepercaya pada bucket TournamentPrize; tidak ada kredit langsung dari tournament client/service tanpa verifikasi.
- [ ] Biaya masuk Reguler Rp5.000/pemain dan Guild War Rp25.000/guild tetap rancangan, bukan pembayaran aktif; legal/platform review wajib sebelum aktivasi.
- [ ] Diamond TopUp dan TournamentPrize tetap dapat ditransfer, dengan provenance terpisah.
- [ ] Admin dual-control, audit, privacy, appeal, outage, refund/reversal, dan anti-replay lulus pengujian.

Gate 0.9 adalah desain saja. Tournament backend, bracket engine, pembayaran, award settlement, UI/admin console, dan pengujian belum diimplementasikan.


### W. Backend economy & wallet implementation blueprint Gate 1.0 (DESIGN ONLY)

- [ ] Audit menemukan DTO/service/interface wallet, SQL draft 001, OpenAPI draft, security test plan, dan client integration plan; keberadaan file tidak berarti runtime aktif.
- [ ] SQL draft 001 dinyatakan transfer-only; full economy ledger harus mendukung TopUp credit, tournament credit, transfer pair, store debit/grant, refund/chargeback reversal, dan privileged adjustment.
- [ ] Bucket naming TopUp/TournamentReward vs Purchased/TournamentPrize harus memiliki canonical mapping yang eksplisit sebelum implementasi.
- [ ] Google Play TopUp hanya dikreditkan setelah receipt/purchase token diverifikasi server-side dan source reference unik.
- [ ] Transfer kedua bucket mempertahankan provenance dan memakai atomic paired debit/credit serta idempotency.
- [ ] Store debit dan inventory grant harus atomic/recoverable; client tidak menentukan harga, balance, ownership, atau entitlement.
- [ ] Tournament award hanya dari service tepercaya setelah FINALIZED/dispute selesai dan hanya masuk bucket TournamentReward.
- [ ] Ledger immutable, reconciliation, outbox, backup/restore, least privilege, audit, privacy, dan anti-abuse masuk acceptance.
- [ ] Provider, hosting, product ID/harga, bucket spending priority, transfer limits, dan kebijakan refund tetap keputusan terbuka.
- [ ] Tidak ada real-money activation sebelum review Google Play, hukum/pembayaran Indonesia, security, recovery, dan operational readiness.
- [ ] Backend/database/API/HTTP transport/Google Play Billing/store/award endpoint belum diimplementasikan; sandbox tests belum dijalankan; Unity/Android build belum diverifikasi.

Gate 1.0 adalah audit dan blueprint dokumentasi saja, bukan wallet atau ekonomi live.


### X. Database schema & ledger canonicalization Gate 1.1 (DESIGN ONLY — NOT RUN)

- [ ] Migration 001 tetap tidak berubah; migration 002 bersifat additive dan belum dieksekusi.
- [ ] Canonical mapping eksplisit: DB `top_up` = API/C# `TopUp/Purchased`; DB `tournament_reward` = `TournamentReward/TournamentPrize`.
- [ ] Transaction envelope mengikat actor, operation, idempotency key, dan canonical payload hash.
- [ ] Ledger entries append-only; balance merupakan projection yang dapat direkonsiliasi.
- [ ] Schema mencakup verified purchase registry, tournament award inbox, store order, dan transactional outbox.
- [ ] TopUp hanya dari receipt provider terverifikasi; tournament credit hanya dari award final terautentikasi.
- [ ] Transfer kedua bucket mempertahankan bucket yang sama pada debit dan kredit.
- [ ] Store debit/grant inventory harus atomic atau memiliki recovery protocol yang teruji.
- [ ] Refund/chargeback menggunakan compensating posting, bukan menghapus/mengubah history.
- [ ] Migration syntax/apply, constraints, concurrency, replay, reconciliation, backup/restore, dan privilege tests belum dijalankan.
- [ ] Backend procedures/API, payment integration, store/tournament service, Unity compile, dan Android tests belum dilakukan.

Gate 1.1 adalah schema proposal dan kontrak; tidak ada wallet database live.


### Y. Wallet backend transaction engine Gate 1.2 (DESIGN ONLY — NOT RUN)

- [ ] Actor berasal dari sesi/service identity yang diverifikasi server; client tidak dapat memilih sender atau authority.
- [ ] Idempotency key terikat actor + operation + canonical payload hash; same key/same payload returns original result; changed payload conflicts.
- [ ] Semua wallet mutation menggunakan deterministic row-lock order dan re-read balance setelah lock.
- [ ] Transfer membuat tepat dua ledger lines dengan amount sama, bucket sama, opposite direction, dan dua player berbeda.
- [ ] Kedua bucket `top_up` dan `tournament_reward` transferable; provenance tidak berubah.
- [ ] Ledger, projection, transaction status, dan outbox commit/rollback bersama.
- [ ] BIGINT overflow, nonpositive amounts, insufficient funds, and negative balance ditolak.
- [ ] Deadlock/serialization retry mengulang seluruh transaksi dengan idempotency key yang sama.
- [ ] Commit-response loss retry mengembalikan hasil transaksi semula, bukan mem-posting ulang.
- [ ] TopUp hanya setelah provider verification; tournament award hanya dari issuer tepercaya setelah final/dispute selesai.
- [ ] Store debit + inventory grant atomic atau saga/recovery diuji sebelum rilis.
- [ ] Reconciliation membandingkan ledger posted dengan balance projection dan tidak auto-adjust tanpa audit.
- [ ] SQL procedures, API, provider adapters, outbox worker, concurrency/failure-injection/security tests belum dibuat/dijalankan.
- [ ] Unity compile, Play Mode, Android build/device tests belum dilakukan.

Gate 1.2 adalah desain transaction engine; belum ada wallet runtime aktif.


### Z. Wallet API & Identity Integration Gate 1.3 (DESIGN ONLY — NOT RUN)

- [ ] Endpoint konseptual wallet read, transaction history, transfer create, transfer status, dan minimal current-player identity didokumentasikan.
- [ ] Semua wallet owner diturunkan dari token/session yang diverifikasi server; sender/account ID dari client tidak dipercaya.
- [ ] Token signature, issuer, audience, expiry, project/environment, dan session/revocation diperiksa sesuai profil provider resmi.
- [ ] Wallet read/history hanya dapat mengakses akun pemanggil; pagination cursor terikat akun dan query.
- [ ] Transfer menerima request ID, recipient public ID, bucket, amount; tidak menerima sender ID.
- [ ] Kedua bucket `top_up` dan `tournament_reward` tetap transferable dengan provenance yang sama.
- [ ] Tidak ada public client endpoint untuk langsung mengkredit TopUp atau tournament reward.
- [ ] TopUp server-side verified; tournament award berasal dari issuer tepercaya setelah finalisasi/dispute.
- [ ] Unity token provider dan HTTP wallet transport tetap belum diimplementasikan.
- [ ] Authentication, privacy, authorization, pagination, replay, account-switch dan integration tests belum dijalankan.
- [ ] Unity compile, Play Mode, Android build/device tests belum dilakukan.

Gate 1.3 adalah kontrak API dan integrasi identitas; belum ada wallet API live.


### AA. Google Play TopUp Verification & Fulfillment Gate 1.4 (DESIGN ONLY — NOT RUN)

- [ ] Backend memverifikasi purchase token lewat Google Play Developer API sebelum TopUp credit.
- [ ] Purchase state harus PURCHASED; PENDING/canceled/invalid tidak memberi saldo dan tidak di-consume/acknowledge.
- [ ] Product/package/environment/quantity diverifikasi terhadap server catalog dan hasil API Google.
- [ ] Purchase token unik mencegah satu pembelian dikreditkan dua kali atau ke dua akun.
- [ ] Atomic fulfillment mengikat purchase record, TopUp ledger credit, balance projection, status, dan outbox.
- [ ] Crash/timeout retry tidak menggandakan diamond; consume/acknowledge retry tidak mengkredit ulang.
- [ ] RTDN diperlakukan sebagai trigger untuk re-fetch state Google; duplicate/out-of-order events idempotent.
- [ ] Voided/refund/chargeback ditangani dengan compensating ledger dan audit; kebijakan jika diamond sudah ditransfer/dibelanjakan belum disetujui.
- [ ] Kedua bucket tetap transferable; provenance tidak berubah.
- [ ] Play Console, Billing Library, Developer API credentials, backend verifier, RTDN, database, dan tests belum diimplementasikan/dijalankan.
- [ ] Unity compile, Play Mode, Android build/device tests belum dilakukan.

Gate 1.4 adalah rancangan integrasi Google Play; tidak ada pembelian TopUp live.


### AB. Tournament Reward Verification & Distribution Gate 1.5 (DESIGN ONLY — NOT RUN)

- [ ] Award hanya berasal dari Tournament service terautentikasi setelah FINALIZED dan masa sanggah selesai.
- [ ] Roster lock, match finalization, ruleset version, placement dan MVP berasal dari sumber tepercaya; input klien tidak berwenang.
- [ ] Award recipient berasal dari internal account mapping/registrasi tepercaya.
- [ ] Wallet menolak service identity/proof tidak sah, payload tampering, stale policy, wrong bucket, dan replay.
- [ ] Bucket award wajib `tournament_reward`; TopUp/Purchased tidak dapat dikreditkan oleh Tournament service.
- [ ] Award inbox, transaction, ledger credit, balance projection, status dan outbox atomic/idempotent.
- [ ] Receipt hanya setelah commit; timeout/retry memakai award ID dan idempotency key sama.
- [ ] Dispute menahan award; koreksi/reversal memakai compensating entries dan audit tanpa menghapus history.
- [ ] Hadiah yang sudah ditransfer/dibelanjakan menunggu recovery policy yang disetujui; tidak ada debit negatif diam-diam.
- [ ] Reconciliation membandingkan award expected set dengan Wallet settlement receipts.
- [ ] Nominal podium/MVP, masa sanggah, dan recovery policy belum disetujui.
- [ ] Tournament service, Wallet award endpoint, signer, workers, tests dan live settlement belum dibuat/dijalankan.
- [ ] Unity compile, Play Mode, Android build/device tests belum dilakukan.

Gate 1.5 adalah rancangan verifikasi dan distribusi hadiah; tidak ada hadiah turnamen live.


### AC. Store Purchase & Inventory Fulfillment Gate 1.6 (DESIGN ONLY — NOT RUN)

- [ ] Catalog revision, item availability, type/category, price and bonuses resolved from trusted server catalog.
- [ ] Client cannot submit account ID, price, wallet balance, spend bucket authority, ownership or attribute values.
- [ ] Unapproved spending priority between `top_up` and `tournament_reward` does not silently default.
- [ ] Atomic purchase binds debit ledger, store order, permanent ownership, balance projection, posted status and outbox.
- [ ] Retry same key/payload returns original receipt; changed payload conflicts.
- [ ] Concurrent requests cannot double charge, duplicate grant or overspend.
- [ ] Inventory separates cosmetic asset IDs, permanent store item IDs and trial/permanent weapon entitlements.
- [ ] Missing ownership data fails closed; trial weapon cannot become permanent store ownership.
- [ ] Cosmetic/AttributeEquipment category and 5% per-item attribute rules are enforced by trusted catalog/backend.
- [ ] Compatible attribute effects from different equipped items can stack; no invented combined 5% cap.
- [ ] Attribute equipment does not affect competitive gameplay until formula, balance and server runtime are approved.
- [ ] Refund/revocation/recovery and spent/transferable diamond policy approved before live store.
- [ ] Catalog/purchase APIs, inventory persistence, transaction engine, workers and reconciliation implemented and tested.
- [ ] Unity compile, Play Mode, Android build/device tests not yet performed.

Gate 1.6 adalah rancangan fulfillment store; tidak ada pembelian live atau item grant yang diklaim.


### AD. Player Inventory, Loadout & Character Attribute Runtime Integration Gate 1.7 (DESIGN ONLY — NOT RUN)

- [ ] Inventory, catalog, cosmetic loadout and attribute loadout revisions are bound to authenticated player identity.
- [ ] Client cannot claim ownership or submit authoritative bonus/final stat values.
- [ ] Equip/unequip is server-validated, revision-checked and idempotent.
- [ ] Match authority locks immutable equipment snapshot and ruleset/balance revision.
- [ ] Cosmetic loadout applies visuals only after ownership confirmation.
- [ ] AttributeEquipment remains disabled in competitive gameplay until formula, balance, runtime authority and fairness rules are approved.
- [ ] One authoritative calculator feeds health, movement, sprint and weapon systems consistently.
- [ ] Respawn/reconnect/scene reload/weapon swap do not cumulatively reapply bonuses.
- [ ] Per-item 5% limit and cross-item stacking without combined 5% cap are preserved.
- [ ] Technical limits (500 loadout IDs, 64 aggregate bonuses, 8 per item, 1,000 catalog items) are not treated as product slot counts; approved maxima and early rejection are aligned.
- [ ] Invalid/stale/mismatched snapshots fail closed; no client-computed fallback authority.
- [ ] Backend APIs, runtime adapter, multiplayer replication, automated tests, Unity compile, Play Mode and Android tests are not yet implemented/run.

Gate 1.7 is a runtime integration/security contract only. No live competitive attribute effects are enabled.


### AE. Player Profile, Match Statistics & Leaderboard Integration Gate 1.8 (DESIGN ONLY — NOT RUN)

- [ ] Existing profile/career/summary/history/leaderboard DTOs and profile service/transport reused; no duplicate model set.
- [ ] Authenticated session resolves caller account; public player ID is never authorization proof.
- [ ] Client cannot submit career totals, match result, K/D/A, score, duration, XP, rank or rating.
- [ ] Only trusted finalized Match Authority participant events update competitive statistics.
- [ ] Practice/greybox/bots and incomplete matches never affect ranked stats, XP, leaderboard, tournament standings or diamonds.
- [ ] Roster membership, finalization revision, trusted service identity and event provenance are validated.
- [ ] Duplicate/concurrent event delivery updates history/career/season once; changed payload under same event ID conflicts.
- [ ] Transaction rollback prevents partial history, aggregate or outbox effects.
- [ ] Career totals survive season rollover; abandoned/forfeit/disconnect follow published policy.
- [ ] History pagination uses opaque account-bound cursor and stable snapshot.
- [ ] Leaderboard uses approved board definition, algorithm version, deterministic tie-break and snapshot-consistent pagination.
- [ ] Public data excludes internal account ID, provider subject, credentials, device/IP, recovery evidence, wallet ledger and payment IDs.
- [ ] Tournament profile totals require finalized tournament result; diamond award remains separate Wallet settlement.
- [ ] Name moderation, privacy visibility, data retention/export and appeal policies approved.
- [ ] Backend APIs, database, event consumer, aggregation, leaderboard calculator, UI and automated tests not yet implemented/run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests not yet performed.

Gate 1.8 is an integration/security contract only; no production profile/statistics/leaderboard service is claimed.


### AF. Achievement, Mission & Reward Integrity Gate 1.9 (DESIGN ONLY — NOT RUN)

- [ ] Client cannot submit progress, completion, objective counters, XP, diamonds, item IDs or reward amounts.
- [ ] Local practice, bots, greybox/debug and local saves never satisfy competitive mission conditions or grant competitive rewards.
- [ ] Only authenticated trusted finalized Match/Campaign/Tournament source events are accepted.
- [ ] Event IDs, source revisions and account participation are validated; duplicate/replayed events cannot double-count.
- [ ] Daily/weekly cycle boundaries use server UTC and versioned definitions, not device clock.
- [ ] Catalogue rejects duplicate IDs, invalid prerequisites/cycles, unsupported event sources and unknown reward types.
- [ ] Definition revisions do not silently reset or reinterpret existing progress.
- [ ] One-time unlocks and concurrent/retried claims grant once and return stable receipts.
- [ ] XP grants only through Progression authority and approved XP policy; values/thresholds remain pending.
- [ ] Store, cosmetic and weapon entitlement rewards use their owning authority.
- [ ] Mission/achievement diamond credits remain blocked under current Wallet source rules.
- [ ] Tournament achievement requires finalized tournament result after dispute; placement does not itself mint diamonds.
- [ ] Corrections/reversals preserve evidence and append audited compensating records.
- [ ] Account recovery preserves progress, unlocks and reward receipts.
- [ ] Mission UI, catalog, backend consumer, claim workflow, adapters and automated tests not yet implemented/run.
- [ ] Unity compile, Play Mode, Android build/device and online integration tests not yet performed.

Gate 1.9 is a design/security contract only; no live mission or reward service is claimed.


### AG. Player Notification, Inbox & Reward Delivery Gate 2.0 (DESIGN ONLY — NOT RUN)

- [ ] Inbox hanya dapat dibaca/diubah oleh akun dari sesi terautentikasi; cross-account access ditolak.
- [ ] Client tidak dapat membuat notifikasi, memilih penerima, memalsukan source event atau menyisipkan payload reward.
- [ ] Hanya issuer/domain authority terautentikasi dan event eligible/finalized yang dapat membuat notifikasi.
- [ ] Duplicate source event menghasilkan satu logical inbox record; payload berbeda pada key sama ditolak.
- [ ] Inbox dan delivery outbox atomic; provider outage tidak membatalkan match, wallet, store atau reward transaction.
- [ ] Retry, replay dan dead-letter tidak menggandakan reward atau membuat inbox duplicate tanpa batas.
- [ ] Read/dismiss/batch dan cursor pagination account-scoped, bounded, stable dan idempotent.
- [ ] Push payload tidak memuat saldo, purchase token, email, private match data, recovery data atau personal identifier.
- [ ] Push token refresh, logout, account switch, revoke dan invalid-token cleanup diuji.
- [ ] Deep link mewajibkan autentikasi dan otorisasi; tidak dapat mengklaim hadiah.
- [ ] Notifikasi Tournament, TopUp, Store, XP dan Mission hanya setelah authority domain mengonfirmasi status.
- [ ] Notifikasi misi tidak mengkredit diamond; TopUp/tournament provenance dan transfer rules tetap dipertahankan.
- [ ] Penolakan izin push tidak menghilangkan inbox in-app.
- [ ] Template injection, spoofing, rate limit, privacy, retention, export/deletion, moderation dan outage recovery diuji.
- [ ] Database/API, dispatcher/provider adapter, inbox/preferences UI, deep-link handler dan reconciliation worker belum diimplementasikan.
- [ ] Unity compile, Play Mode, Android permission/device, backend integration dan provider sandbox tests belum dilakukan.

Gate 2.0 adalah kontrak desain notifikasi/inbox/reward delivery; tidak ada push atau inbox live yang diklaim.


### AH. Friends, Social Presence, Block & Report Gate 2.1 (DESIGN ONLY — NOT RUN)

- [ ] Semua operasi sosial mengharuskan sesi terverifikasi; client tidak dapat mengganti actor/account ID.
- [ ] Friend request/friendship canonical, deduplicated, revision-checked dan transactional; self/duplicate/ineligible requests ditolak.
- [ ] Hanya intended recipient dapat accept/decline; stale/replayed transition ditolak.
- [ ] Concurrent accept/remove/block menghasilkan satu state canonical yang valid.
- [ ] Block dua arah mencegah friend requests/invites dan menginvalidasi undangan pending sesuai policy.
- [ ] Unblock tidak memulihkan friendship atau menghidupkan kembali request/invite lama.
- [ ] Presence diturunkan dari authenticated session/server heartbeat dan expiry; client boolean/device clock tidak dipercaya.
- [ ] Presence visibility mengikuti privacy policy dan tidak membocorkan IP, device, location atau session ID.
- [ ] Invite acceptance revalidates block, privacy, eligibility, room capacity dan match/tournament restrictions.
- [ ] Expired/revoked/consumed/replayed invitation tidak dapat digunakan sebagai room credential.
- [ ] Rate limits dan anti-spam melindungi request, invite, presence dan report endpoints.
- [ ] Reports durable, scoped, deduplicated; jumlah laporan tidak otomatis memicu sanction.
- [ ] Reporter identity dan internal evidence tidak dibuka kepada reported player/public profile.
- [ ] Moderation action role-scoped, policy-versioned, reasoned, audited dan memiliki appeal workflow.
- [ ] Gate 2.0 notification tidak dapat memberi reward atau membocorkan social graph privat.
- [ ] Retention, deletion, export, legal hold dan incident response diuji.
- [ ] Social API/database, presence service, moderation console, UI dan automated tests belum diimplementasikan.
- [ ] Unity compile, Play Mode, Android device, reconnect, race, abuse dan online integration tests belum dilakukan.

Gate 2.1 adalah kontrak desain sistem sosial; tidak ada layanan sosial live yang diklaim.


### AI. Chat System, Text Moderation & Communication Safety Gate 2.2 (DESIGN ONLY — NOT RUN)

- [ ] Send/read/subscribe mewajibkan sesi terverifikasi; cross-account dan revoked session ditolak.
- [ ] Client tidak dapat spoof sender, team, channel membership, moderator atau system identity.
- [ ] Team chat GARUDA/RAJAWALI memakai locked authoritative roster, bukan HUD/client label.
- [ ] Lifecycle room/match dan membership change mencabut akses; stale channel ID/cursor tidak melewati otorisasi.
- [ ] Gate 2.1 block/privacy ditegakkan server-side; old conversation/reply/reconnect/replay tidak bypass.
- [ ] Duplicate send retry menghasilkan satu pesan; payload berbeda pada idempotency key yang sama ditolak.
- [ ] Pagination/order stabil pada concurrent send, delayed delivery dan reconnect.
- [ ] Message size, Unicode/confusable, markup, malformed payload dan malicious links ditangani aman.
- [ ] Spam, repeated mentions, link floods dan unsolicited DM dilindungi rate limit/abuse controls.
- [ ] Filter punya review path; report count saja tidak memicu irreversible sanction otomatis.
- [ ] Report merujuk evidence server-side, deduplicated, dan tidak membocorkan reporter/internal moderation notes.
- [ ] Mute preference bukan server ban; block adalah authority untuk scope yang disetujui.
- [ ] Moderation action role-scoped, policy-versioned, reasoned, audited dan appealable.
- [ ] Chat outage/backpressure tidak mengubah match, wallet, XP, inventory atau tournament state.
- [ ] Reconnect revalidates session, block, channel membership dan lifecycle.
- [ ] Retention, export/deletion, legal hold, encryption dan staff access policy direview.
- [ ] Backend, realtime transport, chat UI, moderation tooling dan automated abuse/security tests belum diimplementasikan.
- [ ] Unity compile, Play Mode, Android keyboard/layout, network loss/reconnect dan online integration tests belum dilakukan.

Gate 2.2 adalah kontrak desain chat/communication safety; tidak ada layanan chat live yang diklaim.


### AJ. Voice Chat, Audio Safety & Push-to-Talk Gate 2.3 (DESIGN ONLY — NOT RUN)

- [ ] Microphone permission diminta saat diperlukan; denial/revocation tidak memblokir gameplay/text chat.
- [ ] UI menunjukkan status mic, mute, push-to-talk dan permission dengan jelas.
- [ ] Push-to-talk berhenti saat release, touch cancellation, focus loss, interruption, background, disconnect, channel exit dan match end.
- [ ] Tidak ada stuck transmission setelah Android dialog, rotasi layar, incoming call, sleep atau network loss.
- [ ] Join/publish/subscribe menolak sesi tidak sah, expired/revoked token, cross-account dan channel salah.
- [ ] Client tidak dapat spoof identity, faction, room membership, moderator atau roster.
- [ ] Team voice GARUDA/RAJAWALI berasal dari locked Match Authority roster.
- [ ] Kick, block sesuai scope, suspension, room close dan match lifecycle mencabut akses terkait.
- [ ] Token lama/expired/replay tidak dapat memulihkan akses.
- [ ] Local mute menghentikan capture/transmission; server restriction tidak dapat dilewati dengan manipulasi UI.
- [ ] Recording/transcription default off; evidence optional harus melewati consent/legal/privacy/retention review terpisah.
- [ ] Report diaudit dan tidak auto-ban hanya berdasarkan jumlah laporan.
- [ ] Bluetooth, wired headset, speaker routing, audio focus, incoming call dan lifecycle Android diuji.
- [ ] Voice outage tidak mengubah match/economy/progression state.
- [ ] Log/crash report tidak memuat provider secrets, session token atau data pribadi berlebihan.
- [ ] Notification tidak memuat audio/transcript/room credential dan tidak auto-join.
- [ ] Automated security, token, membership, replay, abuse, privacy dan outage tests belum dijalankan.
- [ ] Unity compile, Play Mode, Android device, multi-device dan 10-player online voice tests belum dilakukan.

Gate 2.3 adalah kontrak desain voice; tidak ada layanan voice live yang diklaim.


### AK. Party, Squad & Team Invitation Lifecycle Gate 2.4 (DESIGN ONLY — NOT RUN)

- [ ] Party operations require verified session; cross-account, expired and revoked sessions rejected.
- [ ] Client cannot spoof leader, member list, capacity, role, ready state, party state or faction.
- [ ] Membership is canonical/revisioned; concurrent invite/accept/leave/kick/transfer preserve one valid state.
- [ ] One active matchmaking party per account enforced if approved; no silent party switching.
- [ ] Invite is intended-recipient-only, expiring, single-use and replay-safe; accept revalidates block/privacy, authority, capacity and eligibility.
- [ ] Block invalidates applicable pending invitations; unblock does not revive old invites.
- [ ] Leader succession and disconnect/deletion recovery follow deterministic approved policy.
- [ ] Queue ticket is idempotent and bound to party membership revision; retries cannot duplicate tickets.
- [ ] Queue cancel/timeout and membership freeze reconcile without ghost tickets or duplicate allocations.
- [ ] Match Authority—not Party—assigns exactly 10 unique players as 5v5 and determines faction.
- [ ] Party split/keep-together policy is explicit and cannot override team balance/playlist constraints.
- [ ] Private room uses Room Authority; party invite/queue token is not room credential.
- [ ] Party chat/voice access is revalidated after membership changes.
- [ ] Notifications do not disclose block/report data or grant membership/queue/room access.
- [ ] Rate limits resist invite spam, enumeration, brute force and leader abuse.
- [ ] Outage/retry/account switch cannot corrupt party or active match/economy state.
- [ ] Automated security, concurrency, replay, abuse and queue reconciliation tests run before release.
- [ ] Unity compile, Play Mode, Android party UI, reconnect and multi-device 5v5 handoff tests run before release.

Gate 2.4 adalah kontrak desain party/squad; belum ada party service atau matchmaking handoff live.


### AL. Matchmaking Queue, Quick Match & Private Room Gate 2.5 (DESIGN ONLY — NOT RUN)

- [ ] Queue admission requires verified session and server-resolved party membership/revision.
- [ ] Client cannot spoof ticket owner, roster, playlist eligibility, skill, region, state or result.
- [ ] Idempotent request creates one ticket; duplicate/conflicting active tickets rejected.
- [ ] Queue cancellation/allocation races reconcile without ghost tickets or duplicate matches.
- [ ] Reconnect retrieves account-bound ticket; account switch cannot reuse it.
- [ ] Party membership freeze/cancel reconciles with queue and allocation state.
- [ ] Standard 5v5 never silently inserts bots; Match Authority locks exactly 10 unique players, 5 per faction.
- [ ] Stale sessions, duplicate players, invalid party revision or failed hosting allocation abort safely.
- [ ] Private-room join validates room state, capacity, privacy, block, sanctions and authenticated membership.
- [ ] Room code is rate-limited/revocable and never sufficient without authorization.
- [ ] Room owner cannot bypass Match Authority or trusted-result policy.
- [ ] Room close revokes credentials and stale chat/voice access.
- [ ] Notification tap does not auto-queue, auto-join or grant credentials.
- [ ] Queue/room abuse, replay, concurrency, outage and reconciliation tests run before release.
- [ ] Unity compile, Play Mode, Android UI, reconnect/network and 10-player online 5v5 tests run before release.

Gate 2.5 adalah kontrak desain matchmaking/private room; layanan live belum tersedia atau terverifikasi.


### AM. Dedicated Match Server, Network Architecture & Real-Time Combat Authority Gate 2.6 (DESIGN ONLY — NOT RUN)

- [ ] Client cannot authoritatively set transform, velocity, health, ammo, reload, hit, damage, death, respawn, score or result.
- [ ] Input sequence replay/duplication/stale timestamps/malformed payloads rejected; queues and packet work bounded.
- [ ] Server validates movement, collision, weapon entitlement, ammo, cooldown, line of sight, hit and damage.
- [ ] Client prediction reconciles to server; remote interpolation and respawn/discontinuity resets work.
- [ ] Lag compensation, if enabled, uses bounded server history and cannot bypass authoritative rules.
- [ ] Respawn/reconnect cannot duplicate player entities or reset trusted state.
- [ ] Match-scoped credentials and server identity reject forged, stale, expired and cross-match connections.
- [ ] Replication prevents hidden-state leaks and meets profiled Android/network budgets.
- [ ] Disconnect, jitter, packet loss, server crash and allocation failure never fabricate winners or rewards.
- [ ] Immutable equipment snapshot is server-validated; competitive AttributeEquipment remains disabled until Gate 1.7 approval.
- [ ] Event stream is authenticated, ordered, replay-safe and finalized only by Match Authority.
- [ ] Security, exploit, load, soak, latency and recovery tests run before release.
- [ ] Unity 6.3 dedicated/headless server build, Android client build and real multi-device 10-player 5v5 tests run before release.

Gate 2.6 adalah kontrak arsitektur dedicated server; belum ada server atau combat authority live.

### AN. Server Deployment Pipeline, Build Automation & Infrastructure Cost Control Gate 2.7 (DESIGN ONLY — NOT RUN)

- [ ] Android client dan dedicated server menghasilkan artifact terpisah dengan manifest, versi dan digest immutable.
- [ ] Unity 6.3 LTS dedicated/headless target, module, platform dan licensing support diverifikasi.
- [ ] CI memvalidasi source, compile/test, dependency/license/secret scan, SBOM dan provenance.
- [ ] Signing key, token, service account dan production secret tidak masuk repo, client, artifact atau log.
- [ ] Dev/staging/prod terisolasi; staging tidak dapat memicu pembayaran atau reward uang sungguhan.
- [ ] Artifact registry dibatasi; deploy memakai digest yang disetujui dan punya rollback artifact.
- [ ] Staging smoke, security, concurrency, load, soak, reconnect dan recovery tests lulus.
- [ ] Production rollout memerlukan approval, health gate, audit dan rollback teruji.
- [ ] Server drain mencegah allocation baru tanpa mengganggu match aktif di luar kebijakan.
- [ ] Database migration, backup dan restore diuji; rollback binary tidak diasumsikan membalik schema.
- [ ] Budget, hard cap jika tersedia, alert routing, autoscaling bounds dan idle shutdown dikonfigurasi.
- [ ] Biaya compute, egress, storage, logs, backups, registry, support, tax dan overage diperhitungkan.
- [ ] Cost per match-hour/player-hour diukur pada beban representatif.
- [ ] Monitoring membedakan metrik server authoritative dari telemetry client.
- [ ] Incident response, secret rotation, cost anomaly dan rollback procedure diuji.
- [ ] Unity compile, Android build, dedicated server build, staging deployment, load test dan rollback benar-benar dijalankan sebelum release.

Gate 2.7 adalah kontrak desain deployment dan cost control; pipeline, artifact, hosting, deployment dan tes belum tersedia/terverifikasi.

### AO. Server Observability, SRE, Incident Response, Capacity Planning & Disaster Recovery Gate 2.8 (DESIGN ONLY — NOT RUN)

- [ ] Metrics, structured logs dan traces menghubungkan alur layanan dengan correlation IDs.
- [ ] Telemetry client dipisahkan dari pengukuran authoritative server.
- [ ] Secret, payment token, private chat/voice content dan PII yang tidak perlu diredaksi/tidak dicatat.
- [ ] Akses, enkripsi, audit, retensi dan data residency disetujui serta diterapkan.
- [ ] SLI diukur; SLO/error budget dan threshold ditetapkan dari benchmark representatif.
- [ ] Alert actionable, deduplicated, memiliki owner/runbook dan diuji end-to-end.
- [ ] Incident commander, escalation, provider support dan responder coverage ditetapkan.
- [ ] Runbook identity, match, wallet, payment, tournament, database, communication, security dan cost diuji.
- [ ] Capacity/degraded-mode test membuktikan backpressure aman dan tidak ada bot substitution diam-diam.
- [ ] Backup terenkripsi/terisolasi; retention dan RPO/RTO disetujui.
- [ ] Restore drill memverifikasi ledger, idempotency, inventory, progression, tournament dan outbox invariants.
- [ ] Match crash/recovery tidak membuat winner atau reward palsu.
- [ ] Region failover/failback diuji dengan pemeriksaan konsistensi.
- [ ] Incident communication dan post-incident review dilatih.
- [ ] Biaya observability, paging, backup dan standby region disetujui sebelum aktivasi.
- [ ] Unity/server, Android, load/soak, outage, restore dan disaster recovery tests dijalankan sebelum production.

Gate 2.8 adalah kontrak reliability dan disaster recovery; monitoring, backup, failover dan recovery drill belum tersedia/terverifikasi.

### AP. Security Operations, Anti-Cheat Monitoring, Fraud Detection & Player Protection Gate 2.9 (DESIGN ONLY — NOT RUN)

- [ ] Client tidak dapat menetapkan movement/combat state, hit, score, result atau trusted reward.
- [ ] Server menolak replay, stale, malformed dan cross-match command/credential.
- [ ] Client telemetry/statistical outlier diperlakukan sebagai sinyal, bukan bukti tunggal.
- [ ] False-positive test mencakup latency, packet loss, device performance dan accessibility.
- [ ] Account recovery/linking, session revocation dan rate limits aman serta diaudit.
- [ ] Transfer diamond dari kedua provenance bucket tetap diizinkan, atomic dan idempotent.
- [ ] Provenance dapat diaudit tanpa pembatasan transfer berdasarkan sumber diamond.
- [ ] Risk signal tidak otomatis menyita diamond atau menjatuhkan permanent sanction.
- [ ] Purchase token, pending purchase, replay, void/refund dan retry diuji.
- [ ] Store debit dan permanent ownership grant atomic/idempotent.
- [ ] Tournament reward memerlukan locked roster, trusted final result dan Wallet Authority.
- [ ] Report tidak otomatis ban; evidence, reason code, reviewer dan appeal dapat diaudit.
- [ ] Permanent/high-impact sanction memerlukan human review dan appeal independen.
- [ ] Staff privilege least-privilege, time-limited dan tercatat.
- [ ] Evidence retention, privacy, redaction dan access policy disetujui.
- [ ] Security incident dan false-positive rollback runbook dilatih.
- [ ] Adversarial, concurrency, privacy, payment, wallet dan appeal tests lulus sebelum release.

Gate 2.9 adalah kontrak desain security/player protection; anti-cheat, fraud detector, moderation dan enforcement belum tersedia/terverifikasi.

## AQ. Account lifecycle — NOT RUN

- [ ] Provider token diverifikasi server (issuer, audience, expiry, nonce/state, environment).
- [ ] Guest upgrade mempertahankan satu account ID dan semua aset tepat satu kali.
- [ ] Login perangkat kedua memulihkan akun yang sama tanpa duplikasi wallet/inventaris/progresi.
- [ ] Linking identity conflict ditolak tanpa merge/overwrite dan replay ditolak.
- [ ] Recovery membuktikan kontrol identitas, mencegah account enumeration, dan diaudit.
- [ ] Session refresh rotation, reuse detection, per-device revoke dan global revoke diuji.
- [ ] Credential tidak masuk log, telemetry, crash report atau push.
- [ ] Account mapping dan aset tetap konsisten setelah recovery/pergantian perangkat.
- [ ] Privasi, retensi, penutupan akun, dukungan dan kebijakan yurisdiksi ditinjau.
- [ ] Semua tes masih NOT RUN sampai dijalankan dan dicatat pada implementasi nyata.

## AR. Authentication Provider, Token Verification & Secure Session Gate 3.1 — DESIGN ONLY / NOT RUN

- [ ] Provider token/status/signature/issuer/audience/subject/expiry/environment diverifikasi server.
- [ ] Provider subject unik terikat pada tepat satu internal `game_account_id`.
- [ ] Concurrent first-login tidak membuat akun/mapping ganda.
- [ ] Guest upgrade mempertahankan account ID dan semua aset tepat satu kali.
- [ ] Linking conflict ditolak tanpa merge/overwrite.
- [ ] Refresh rotation atomik; reuse terdeteksi; revoked session tidak dapat dipakai.
- [ ] Logout local, logout server, revoke satu sesi dan revoke semua sesi diuji.
- [ ] Dev/staging credential tidak diterima di production.
- [ ] Secret/token tidak muncul pada source, APK, logs, traces, analytics atau crash reports.
- [ ] Login, refresh, linking dan recovery memiliki rate limit dan proteksi replay.
- [ ] Cross-device login mengakses wallet/inventory/progression server yang sama tanpa duplikasi.
- [ ] Semua tes memakai synthetic identity/sandbox; belum dijalankan.



## AS. Account database schema, identity mapping & migration Gate 3.2 — DESIGN ONLY / NOT RUN

- [ ] Satu internal UUID `game_account_id` dibuat server dan stabil lintas perangkat.
- [ ] Provider mapping memiliki uniqueness database untuk pasangan provider key/subject.
- [ ] Concurrent first-login tidak membuat akun/mapping ganda.
- [ ] Linking conflict, challenge expired, nonce/state mismatch dan replay ditolak.
- [ ] Session credential disimpan dalam bentuk hash; refresh rotation atomic dan reuse terdeteksi.
- [ ] Revoke satu sesi dan seluruh sesi benar-benar berlaku di server.
- [ ] Wallet, receipt, ledger, inventory, progression, profile, statistics dan tournament history memiliki mapping owner yang terverifikasi.
- [ ] Legacy `player_id TEXT` tidak dianggap otomatis sama dengan UUID `game_account_id`.
- [ ] Backfill additive/idempotent; orphan, duplicate dan ambiguous mapping masuk exception review.
- [ ] Rekonsiliasi ledger, saldo setiap bucket, receipt, transfer, award dan reversal tidak berubah.
- [ ] FK/unique constraints hanya dipasang setelah data bersih dan staging tests lulus.
- [ ] Backup restore dan rollback diuji; secret/PII tidak bocor ke logs/traces.
- [ ] Privacy, retention, recovery factors, database provider dan session policy disetujui.
- [ ] Semua tes tetap NOT RUN sampai benar-benar dijalankan dan dicatat.

Gate 3.2 adalah blueprint; belum ada schema migration yang dieksekusi, database/backend deployment, data migration atau Unity/Android validation.

## AT. Account API, session/device management & secure recovery Gate 3.3 — DESIGN ONLY / NOT RUN

- [ ] Provider exchange memverifikasi proof server-side dan menolak issuer/audience/expiry/nonce/environment yang salah.
- [ ] Timeout/provider outage tidak membuat session atau identity mapping parsial.
- [ ] Concurrent exchange tidak membuat akun/mapping ganda.
- [ ] Refresh rotation atomic; parallel refresh/reuse aman dan terdeteksi.
- [ ] Logout current, logout all dan revoke satu perangkat benar-benar menolak sesi di server.
- [ ] Pemain hanya dapat melihat/mencabut sesi miliknya sendiri.
- [ ] Session list tidak membocorkan token, IP lengkap atau fingerprint invasif.
- [ ] Link challenge terikat account/purpose/provider, sekali pakai, expiry dan replay-safe.
- [ ] Identity conflict ditolak tanpa auto-merge/asset transfer.
- [ ] Guest upgrade mempertahankan account ID dan seluruh aset tepat satu kali.
- [ ] Recovery response mencegah account enumeration; request ID saja bukan proof.
- [ ] Recovery tidak mengubah owner, wallet, inventory, progression atau history.
- [ ] Restricted/closed account tidak melewati policy menggunakan sesi lama.
- [ ] Idempotency, rate limit, abuse, concurrency dan secret redaction diuji.
- [ ] Cross-device login memulihkan akun yang sama dengan data server yang sama.
- [ ] Seluruh tes masih NOT RUN sampai benar-benar dijalankan.

Gate 3.3 adalah kontrak API/workflow; belum ada endpoint/backend/UI/deployment atau Unity/Android validation.


## AU. Player profile, public ID, username, avatar & privacy Gate 3.4 — DESIGN ONLY / NOT RUN

- [ ] Public ID opaque/unik/tidak berurutan dan tidak dapat dipakai autentikasi atau otorisasi.
- [ ] Client tidak dapat memilih `game_account_id` atau mengubah profil pemain lain.
- [ ] Username normalization konsisten; Unicode/case/confusable dan collision diuji.
- [ ] Concurrent username reservation tidak menghasilkan duplikasi.
- [ ] Reserved/prohibited/impersonating names ditolak atau direview sesuai policy.
- [ ] Public profile hanya mengembalikan allowlisted fields; private identity/contact/recovery/payment/moderation data tidak bocor.
- [ ] Availability/search tidak menjadi account enumeration atau scraping oracle.
- [ ] Privacy settings konsisten pada profile, discovery, presence, friends dan history.
- [ ] Block mengalahkan discovery/invitation/chat/voice; unblock tidak menghidupkan kembali relasi yang dicabut.
- [ ] Avatar hanya menerima catalog asset ID sah; arbitrary URL/upload ditolak sampai pipeline disetujui.
- [ ] Profile/privacy revision menginvalidasi cache dan konsisten lintas perangkat.
- [ ] Statistik hanya berasal dari finalized trusted Match Authority aggregates.
- [ ] Rate limit, replay, idempotency, concurrency, audit dan moderation/appeal diuji.
- [ ] Data export/deletion/retention/privacy/legal policy disetujui.
- [ ] Semua tes tetap NOT RUN sampai benar-benar dijalankan.

Gate 3.4 adalah kontrak desain; belum ada API/database/UI/avatar pipeline/deployment atau Unity/Android validation.


## AV. Player search, friend discovery & social profile integration Gate 3.5 — DESIGN ONLY / NOT RUN

- [ ] Search hanya mengembalikan discoverable profiles dan allowlisted fields.
- [ ] Exact public ID/username tidak melewati privacy atau block.
- [ ] Search tidak membocorkan account existence, provider identity, kontak, internal account ID atau moderation state.
- [ ] Normalisasi query sama dengan Gate 3.4; Unicode/case/confusable diuji.
- [ ] Cursor terikat query/principal/policy revision dan tidak dapat dipakai untuk scraping lintas akun.
- [ ] Block mengalahkan discovery/interaksi tanpa mengungkap status block.
- [ ] Friend request memakai principal verified session dan target server-resolved.
- [ ] Duplicate, crossed, concurrent, replayed requests menghasilkan satu canonical state.
- [ ] Accept/decline/cancel/remove memeriksa ownership, state, privacy dan block.
- [ ] Unblock tidak menghidupkan request/friendship yang dicabut.
- [ ] User A tidak dapat membaca/mengubah request atau friend list User B.
- [ ] Friendship tidak otomatis memberi akses party, room, match, chat atau voice.
- [ ] Presence/statistics/history mematuhi privacy dan sumber otoritatif.
- [ ] Cache invalidation, rate limits, abuse detection, audit, pagination dan outage/retry diuji.
- [ ] Semua tes tetap NOT RUN sampai backend staging dan client Android tersedia.

Gate 3.5 adalah kontrak desain; belum ada search/social runtime, UI, deployment atau Unity/Android validation.


## AW. Social Hub, Friends List, Player Search UI & Invitation Center Gate 3.6 — DESIGN ONLY / NOT RUN

- [ ] Hub membuka Friends/Search/Requests/Invitations/Inbox sesuai session state.
- [ ] Panel memiliki loading, empty, error, retry, offline, unauthorized dan rate-limited states.
- [ ] Friend rows hanya menampilkan allowlisted profile/presence.
- [ ] Search dan profile preview mematuhi privacy, normalization, block dan rate limits.
- [ ] Friend actions memakai Social Authority; double tap/retry tidak menggandakan transisi.
- [ ] Cross-device changes direkonsiliasi; stale state tidak menghidupkan request lama.
- [ ] Party invitations berasal dari canonical Party/Inbox state; push tidak menerima atau join otomatis.
- [ ] Accept/Decline invitation revalidate policy; tidak memberi akses chat/voice/queue secara otomatis.
- [ ] Expired/revoked/consumed invitation tidak dapat digunakan ulang.
- [ ] Cache, badge, presence dan privacy state diinvalidasi atau ditandai stale.
- [ ] PII, token, room code, moderation evidence dan block reason tidak bocor ke UI/log/telemetry.
- [ ] Session expiry/revocation menghentikan mutasi dan memicu re-auth.
- [ ] Touch target, readability, accessibility dan layout diuji di Android.
- [ ] Semua kontrol memiliki action serta success/failure/reconciliation.
- [ ] Unity compile, Play Mode, Android, multi-device dan accessibility tests dijalankan sebelum release.

Gate 3.6 adalah UX/integration contract; belum ada Unity UI/runtime, backend, deployment atau Android validation.


## AX. Player Safety, Blocking, Reporting, Moderation & Appeals Gate 3.7 — DESIGN ONLY / NOT RUN

- [ ] Block/unblock hanya memengaruhi block list akun terautentikasi dan idempotent.
- [ ] Block diterapkan konsisten pada search, friendship, party, chat, voice dan invitations.
- [ ] Unblock tidak menghidupkan relasi/request/invitation yang dicabut; match roster aktif tidak berubah diam-diam.
- [ ] Report target/context dikonfirmasi; client tidak dapat memalsukan metadata evidence otoritatif.
- [ ] Retry report tidak membuat duplicate case; report status hanya terlihat bagi pihak berwenang.
- [ ] Jumlah laporan tidak otomatis membuktikan pelanggaran atau menjatuhkan permanent ban.
- [ ] Automated signal hanya memprioritaskan review atau containment reversible sesuai policy.
- [ ] Moderator access, evidence view/export, decision dan enforcement tercatat serta role-scoped.
- [ ] Notifikasi tidak membocorkan pelapor, evidence, reviewer atau detail investigasi.
- [ ] Appeal terautentikasi, terhubung ke sanction yang tepat, idempotent dan dapat ditinjau independen.
- [ ] Evidence retention/deletion, redaction, privacy dan breach response diuji.
- [ ] Report/appeal abuse control tidak memblokir urgent safety escalation.
- [ ] Android UI menangani offline/session expiry/accessibility/small screens.
- [ ] Unity compile, backend integration, security dan Android tests benar-benar lulus sebelum release.

Gate 3.7 adalah policy/UX/service contract; belum ada runtime, deployment, legal approval atau Unity/Android validation.


## AY. Player Support Center, Customer Service & Dispute Resolution Gate 3.8 — DESIGN ONLY / NOT RUN

- [ ] Support Center hanya menampilkan ticket milik principal terautentikasi.
- [ ] Ticket create/reply/retry idempotent, rate-limited dan memiliki public/internal note separation.
- [ ] Account recovery tidak mengubah owner/provider identity berdasarkan public ID atau screenshot.
- [ ] Pending/unverified Google Play purchase tidak menerima diamond dari Support.
- [ ] Verified purchase/refund direkonsiliasi lewat Google verification + Wallet ledger, bukan edit balance.
- [ ] Semua bucket diamond tetap transferable dan provenance tetap diaudit.
- [ ] Store Support tidak dapat grant item tanpa Store/Inventory Authority.
- [ ] Tournament Support tidak dapat menentukan winner atau award manual.
- [ ] Client telemetry tidak dapat mengubah score, XP, rank, diamond atau ownership.
- [ ] Attachment opt-in, scanned, redacted, access-controlled dan retention-bound.
- [ ] Password, OTP, refresh token, payment token dan recovery secret tidak diminta/disimpan dalam ticket.
- [ ] Agent access, evidence, correction, escalation dan resolution diaudit serta role-scoped.
- [ ] Notifications tidak membocorkan data privat; deep link reauthorize ticket ownership.
- [ ] Moderation appeal tetap di Gate 3.7 authority.
- [ ] Unity, backend, payment sandbox, security/privacy dan Android tests dijalankan sebelum release.

Gate 3.8 adalah support policy/UX/service contract; belum ada runtime, deployment, SLA atau legal approval.


## AZ. Player Retention, Daily Login, Daily/Weekly Missions & Engagement Gate 3.9 — DESIGN ONLY / NOT RUN

- [ ] Daily check-in server-owned, cycle-bound dan idempotent across devices/reinstall/reconnect.
- [ ] Device clock/timezone manipulation tidak menggandakan atau mereset check-in.
- [ ] Daily/weekly assignment terikat account, cycle dan immutable catalog version.
- [ ] Hanya trusted finalized match/campaign events yang memperbarui progress.
- [ ] Practice/bot/client-submitted/invalid/replayed results tidak memberi competitive mission progress.
- [ ] Mission tidak menginsentifkan AFK, intentional loss, kill trading, harassment atau exploit farming.
- [ ] Duplicate/late/out-of-order events menghasilkan progress deterministik.
- [ ] Catalog update tidak diam-diam mengubah assignment yang sudah ada.
- [ ] Claim memvalidasi owner, eligibility, cycle, state, version dan idempotency.
- [ ] Retry/partial failure tidak menggandakan XP, item atau diamond.
- [ ] XP hanya melalui Progression Authority; item melalui Store/Inventory Authority.
- [ ] Mission diamond reward ditolak sampai Wallet MissionReward source resmi disetujui dan tersedia.
- [ ] Semua bucket diamond yang ada tetap transferable dan provenance dapat diaudit.
- [ ] Notification/deep link tidak mengubah progress atau claim tanpa authenticated server action.
- [ ] UI membedakan completed, claim pending, claimed, failed dan expired.
- [ ] Offline/stale cache tidak menampilkan reward palsu.
- [ ] Accessibility, localization, reduced motion dan Android small-screen diuji.
- [ ] Replay, abuse, concurrency, backend dan Android tests lulus sebelum release.

Gate 3.9 adalah product/reward/UX contract; belum ada runtime, backend, Wallet MissionReward source, deployment atau Unity/Android validation.
