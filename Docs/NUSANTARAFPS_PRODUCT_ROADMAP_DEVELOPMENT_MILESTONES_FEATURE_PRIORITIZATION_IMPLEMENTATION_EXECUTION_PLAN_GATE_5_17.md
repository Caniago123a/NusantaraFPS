# Gate 5.17 — NusantaraFPS Product Roadmap, Development Milestones, Feature Prioritization & Implementation Execution Plan

Status: planning and execution-control specification only. This document does not claim that any milestone has been implemented, compiled, tested, deployed, or released.

## 1. Purpose

Convert the NusantaraFPS Master Project design into a dependency-aware, evidence-driven implementation roadmap. The roadmap prevents documentation progress from being confused with working game features, protects the project's limited budget, and defines what must be proven before work advances.

## 2. Non-negotiable project constraints

- Target: Android, Unity 6.3 LTS; repository `Caniago123a/NusantaraFPS`, working branch `feature/faksi-skenario-nusantara`.
- The project owner currently works from an Android phone and has very limited funds. Prefer phone-accessible repository review and small edits; do not require paid services or purchases without explicit approval.
- Never claim Unity compilation, Play Mode, Android device validation, APK generation, backend deployment, Google Play Billing integration, or online multiplayer operation without reproducible evidence.
- Standard online match target remains exactly 10 unique human players, 5 GARUDA and 5 RAJAWALI. No silent bot substitution.
- Local practice and bots are not online competitive matches and cannot create competitive rewards or records.
- All TopUp diamonds and tournament-prize diamonds remain transferable between players. Preserve source provenance for audit; do not restrict transfer based on source.
- Mission, achievement and ranked-season diamond rewards remain blocked until Wallet has an explicitly approved source, ledger, transfer, provenance and reversal policy. Never reuse TopUp or TournamentPrize as a substitute source.
- AttributeEquipment competitive effects remain disabled until the approved formula, balance policy, server runtime and fairness validation exist.
- No provider, budget, server capacity, calendar date, staffing, player count, price, revenue, SLA or delivery estimate is invented by this roadmap.

## 3. Current baseline and evidence rule

The known baseline includes extensive design documents, client-side contracts and prototype foundations. Important limitations remain: Unity compilation and Android testing have not been verified; UGS anonymous sign-in is not permanent account recovery; local practice is not production multiplayer; backend, authoritative dedicated match server, payment verification, tournament settlement, moderation operations and production infrastructure are not deployed.

Every work item must be labeled one of:
1. **Designed** — documented contract or decision.
2. **In repository** — source/document exists, but may not compile or run.
3. **Built** — exact artifact exists and is identified by digest.
4. **Tested** — test evidence identifies source revision, environment and result.
5. **Deployed** — named environment and deployment record exist.
6. **Released** — approved release dossier and rollout evidence exist.

A commit, document, mock screen, client DTO or successful API response alone does not prove a running feature.

## 4. Priority model

### P0 — blocking foundations and player protection

- Repository/source inventory, branch integrity and dependency audit.
- Establish a reproducible Unity 6.3 LTS compile/test path and Android build evidence.
- Resolve critical source defects and validate existing prototype wiring.
- Select an affordable, secure identity/backend path only after a documented comparison and explicit approval.
- Implement and test server-authoritative match simulation, roster, result finalization and anti-replay protections before competitive online claims.
- Establish trusted Wallet ledger, Google Play purchase verification and idempotent reward/chargeback handling before real-money transactions.
- Privacy, account recovery, security, backup/restore and incident-response controls before production player data or payments.

### P1 — core playable experience

- Android controls, HUD, performance and accessibility.
- Match lifecycle, reconnect, matchmaking, private rooms and map delivery.
- Player profile, inventory, cosmetics, progression and match history, each backed by its owning authority.
- Functional support, moderation and safe player communications.

### P2 — advanced and expansion features

- Tournament operations, spectator/broadcast, voice chat, advanced community systems, sponsorship, advertising, paid entry and prize-pool expansion.
- These features must not leapfrog P0 security, authoritative match integrity, payment/legal review, support/moderation readiness or cost approval.

Priority is dependency-based, not a promise of calendar delivery.

## 5. Roadmap work packages and exit evidence

### WP-A — Repository and source baseline (first practical work package)

Tasks:
- Inventory repository paths, scenes, scripts, packages, assets, build settings and existing documentation.
- Identify the actual active branch and recent commits; check for duplicate, stale or conflicting specifications.
- Map existing C# code to the Master Bible contracts; distinguish implemented code from stubs, DTOs, validators and design-only files.
- Record known compile risks, missing references, TODOs, package compatibility and secrets/configuration risks.
- Create a prioritized issue backlog with file paths, acceptance criteria, dependencies and evidence required.

Exit evidence:
- Dated source inventory tied to a commit.
- List of verified, unverified and missing capabilities.
- Reproducible issue list; no unsupported claim that the project builds.

### WP-B — Build and validation foundation

Tasks:
- Obtain access to a Unity-capable editor/build environment when feasible, without assuming paid access.
- Pin Unity version, package versions, Android toolchain and build configuration.
- Compile the project; resolve errors in small, reviewable changes.
- Add EditMode/PlayMode tests where suitable and a repeatable Android build process.
- Test on a real Android device for controls, lifecycle, memory, thermal behavior, network changes and accessibility.

Exit evidence:
- Build log, exact source commit, toolchain versions, test report and Android artifact digest.
- If a computer or build environment is unavailable, record this as a blocker rather than marking the milestone complete.

### WP-C — Identity, backend and data foundation

Tasks:
- Compare provider options against cost ceiling, security, regional latency, operational burden, exportability and vendor exit.
- Select provider only with explicit owner approval.
- Implement server-side provider token verification, stable internal account identity, session lifecycle, recovery and authorization.
- Establish database migrations, backups, audit, privacy boundaries and staging isolation.
- Prove identity and data flows with synthetic accounts before real users.

Exit evidence:
- Approved architecture decision record, threat review, migration tests, token-verification tests, recovery tests and restore evidence.
- No production account or real payment data in development tests.

### WP-D — Authoritative online match and matchmaking

Tasks:
- Build the dedicated authoritative server prototype and define deterministic match lifecycle.
- Validate server ownership of movement, collision, weapon state, ammo, damage, death, respawn, score and clock.
- Integrate matchmaking allocation with a locked roster of exactly 10 unique human players, five per faction.
- Add reconnect, invalid-stream handling, replay protection, result finalization and audit events.
- Verify that practice/bot/client-submitted outcomes cannot affect competitive XP, MMR, leaderboard or tournament results.

Exit evidence:
- Automated server tests, adversarial tests, load/latency evidence, reconnect tests and end-to-end match dossier.
- No online 5v5 claim until this evidence passes in a controlled environment.

### WP-E — Economy, store and payments

Tasks:
- Implement Wallet as the sole diamond ledger authority with atomic, idempotent entries and provenance.
- Preserve transferability of both TopUp and tournament-prize diamond balances.
- Implement Google Play purchase-token verification on the server; fulfill only verified PURCHASED transactions.
- Handle duplicate notifications, pending purchases, acknowledgement/consumption retry, refund and chargeback through compensating ledger entries.
- Implement store debit and permanent inventory grant atomically; keep client requests free of authoritative price/balance claims.
- Keep unresolved spending priority between diamond provenance buckets explicit until approved.

Exit evidence:
- Ledger invariant tests, concurrency/idempotency tests, Google Play sandbox evidence, refund/chargeback tests and reconciliation report.
- No live billing or paid tournament entry until platform/legal/consumer protection review and explicit approval.

### WP-F — Tournament stack

Tasks:
- Implement event registration, participant consent, event-scoped captain roles, roster revisions and server-time check-in.
- Implement bracket/schedule/lobby and admission authorization.
- Bind match results to trusted Match Authority finalization.
- Add disputes, referee workflow, integrity review, final standings, award settlement and participant communication.
- Keep organizer/support/referee tools from bypassing owning authorities.

Exit evidence:
- Synthetic end-to-end event test, roster and bracket revision audit, dispute/reversal test and reward ledger reconciliation.
- No real prize, paid entry or public event until Gate 5.8 legal/financial controls and Gate 5.13 release certification are satisfied.

### WP-G — Quality, accessibility and controlled release

Tasks:
- Complete unit, integration, contract, end-to-end, adversarial, Android device, accessibility, network, performance and restore testing.
- Bind every test result to exact source and artifact digests.
- Conduct internal alpha, opt-in closed beta and limited rollout only after separate approvals.
- Define stop conditions, rollback, support/moderation coverage, privacy notice and incident ownership before each cohort expands.

Exit evidence:
- Gate 5.13 release dossier, approved test report, security/privacy review, operational readiness, budget approval and rollback evidence.
- Missing or failed critical evidence means HOLD.

### WP-H — Live operations and sustainability

Tasks:
- Operate monitoring, incident response, support, moderation, cost controls and post-event review.
- Track provider dependencies, data export and exit options.
- Reassess risks, accessibility, player feedback and reliability before expanding scope.

Exit evidence:
- Named accountable owners, runbooks, tested recovery, cost review, incident records and governance approval.
- No staffing, uptime, support-hour or cost promise without an approved operating plan.

## 6. Dependency order

The default dependency chain is:

Repository audit → reproducible build/test → Android prototype validation → identity/backend decision → authoritative match server → matchmaking and trusted Match Authority results → Wallet/payment and inventory integrity → tournament lifecycle → QA certification → controlled rollout → live operations.

Some work can proceed in parallel as documentation or isolated prototypes, but downstream production features must not bypass upstream authority and security requirements.

## 7. Definition of Ready and Definition of Done

A work item is Ready only when its owner, scope, source-of-truth authority, dependencies, acceptance criteria, privacy/security impact, cost impact and rollback/disable behavior are known.

A work item is Done only when:
- The change is committed and reviewable.
- It compiles in the declared environment, where compilation applies.
- Relevant automated and manual tests pass with recorded evidence.
- Security, privacy, accessibility and failure paths are reviewed where relevant.
- It does not bypass another domain's authority.
- Documentation and Master Bible status are updated.
- Any deployment or release has separate approval and artifact identity.

Documentation-only work may be marked **Design complete**, never **Feature complete**.

## 8. Budget and device execution policy

- Use GitHub mobile/browser for repository reading, issue tracking and small text/code changes when practical.
- Prefer free local tools and synthetic test data where adequate; verify current terms before relying on any free tier.
- Do not create paid cloud resources, subscriptions, domains, provider accounts or ad/payment services without explicit owner approval.
- A phone-only workflow cannot honestly substitute for Unity Editor compilation, full Android build validation, dedicated server load testing or device-farm QA.
- If a required toolchain is unavailable, prepare code/review tasks that can be completed on the phone and mark execution-dependent tasks blocked.
- Do not ask the owner to purchase a computer or service as an assumed prerequisite; evaluate feasible access alternatives first.

## 9. Change control and release safety

- Every milestone has a named decision owner, source revision, acceptance evidence and unresolved-risk list.
- Breaking contract changes require updates to dependent gates and Master Bible.
- Feature flags must default safely; disabling a feature must not corrupt wallet, inventory, match or tournament state.
- Database changes require migration, rollback/forward-recovery strategy and backup validation.
- Payment, wallet, identity, match result, tournament roster and sanction actions require server authorization and audit.
- Production release requires explicit approval; a merged commit is not a release.

## 10. Immediate next execution sequence

1. Inspect the current repository tree and active branch from GitHub.
2. Inventory Unity scenes, C# scripts, packages and Android build settings.
3. Compare code against the known prototype foundation and identify exact compile/test blockers.
4. Open a small prioritized issue backlog; do not start a broad rewrite.
5. Determine whether a Unity-capable build environment is available at no cost before scheduling build-dependent work.
6. Select one small, testable vertical slice only after the baseline is known.

The first vertical slice should be chosen from verified repository state, not guessed from the roadmap. It must be narrow enough to compile and test independently and must not claim online multiplayer or production economy behavior.

## 11. Open decisions

Provider selection, build environment, cost ceiling, maintainers, feature sequence after source audit, backend hosting, region, test coverage thresholds, release cohorts, support coverage and legal/platform approvals remain open. No dates, budgets, staffing or performance targets are created here.

## 12. Implementation status

Gate 5.17 is a roadmap and execution-control document only. It does not create code, Unity scenes, a build pipeline, a backend, payment integration, dedicated server, tournament runtime, QA certification or a release. All such work requires implementation and evidence under the gates above.


## WP-A execution result — repository baseline

The initial read-only repository inventory is recorded in `Docs/REPOSITORY_SOURCE_BASELINE_AUDIT_WP_A_GATE_5_17.md`. Snapshot contains 194 tracked files, including 73 C# files and 15 EditMode test source files, but no tracked Unity scenes, prefabs or materials. Unity project version is 6000.3.0f1 and Multiplayer Services package is 2.6.0. Package resolution, compilation and tests have not been run.

The Editor scene builder exists, but its generated greybox scene is absent from the repository. The room service is UGS anonymous session/Relay foundation, not authoritative online combat. Wallet transport has no concrete implementation; SQL schemas are drafts only. The next execution blocker is access to a Unity 6.3 LTS Editor/build environment for import, compile, scene generation and EditMode test evidence. No APK, device test, backend or online 5v5 is claimed.


## WP-B preflight result

Preflight menemukan dan memperbaiki satu konfigurasi assembly yang tidak konsisten: Player assembly memerlukan Unity Engine references karena script di dalamnya memakai UnityEngine. `noEngineReferences` kini `false` (commit `8511701510b5ccd1fcffbf0f2e9509d6c8fffeec`). Catatan lengkap: `Docs/BUILD_VALIDATION_PREFLIGHT_WP_B_GATE_5_17.md`.

Perubahan ini belum diuji dengan Unity. Project import, package resolution, compilation, EditMode tests, scene builder, Play Mode, Android build dan real-device testing tetap BLOCKED sampai tersedia Unity 6.3 LTS Editor/toolchain. Jangan tandai build atau test lulus berdasarkan source review saja.

## 11. WP-B follow-up — assembly-definition static review

A follow-up review inspected the Economy production assembly definition, Economy and Player EditMode test assembly definitions, the corrected Player production assembly definition, and representative test sources.

Result: the Economy production assembly and both test assemblies have configuration consistent with the inspected source boundaries; no additional `noEngineReferences` change was justified. The Player production assembly correctly enables Unity Engine references. No gameplay source was changed.

This does not complete Unity validation. Package resolution, Unity compilation, test discovery/execution, prototype scene generation, Play Mode and Android device validation remain blocked pending a Unity-capable environment. WP-B remains **source preflight in progress; Unity validation pending**.

## 12. WP-B blocker — Player/Economy assembly cycle

A deeper source dependency inspection supersedes the earlier preliminary conclusion that all assembly boundaries were consistent. Economy store contracts use Player inventory/attribute types, while Player loadout source uses Economy store catalog/item types. The Economy and Player assemblies therefore have dependencies in both directions at the source level. Adding a reference to only one asmdef would not safely resolve this.

Next action: inventory all references to the affected loadout, store, inventory and attribute types; choose a one-directional ownership boundary (single owning assembly or a shared contracts assembly); migrate files/references coherently; then validate with Unity compilation and EditMode tests when a Unity environment is available. No code/asmdef refactor or compile success is claimed yet. WP-B remains **source preflight in progress; assembly-cycle blocker open; Unity validation pending**.

## 13. WP-B source refactor — shared Contracts assembly

Applied a source/configuration refactor to remove the Player/Economy assembly cycle. Added `NusantaraFPS.Contracts` and moved the progression catalog, weapon entitlement, attribute bonus and player inventory snapshot types into it while preserving their namespaces. Economy now references Contracts; Player references Economy and Contracts; Player tests reference all three. The intended dependency graph is one-way: Player → Economy → Contracts, with Player → Contracts.

This is not Unity compile evidence. WP-B source-level assembly-cycle blocker is addressed in the repository, but WP-B remains pending Unity package resolution, compilation, EditMode tests, prototype scene generation, Play Mode and Android device validation.

## 14. WP-B follow-up — dependency graph rechecked

Post-refactor inspection confirms the Economy-to-Player namespace import is limited to `NusantaraStoreContracts.cs`, whose referenced attribute and inventory types were moved into Contracts while preserving namespace. Player references Economy and Contracts; Economy references Contracts; Contracts has no project assembly references. The inspected Economy and Contracts sources do not use UnityEngine. No additional source/asmdef changes were justified by this pass.

The repository contains no tracked scenes/prefabs and no metadata files for the moved scripts, so serialized Unity references and generated GUID behavior cannot be validated from GitHub. WP-B is **static assembly dependency review completed for inspected scope; Unity validation pending**. Do not report compilation or tests as passed.

## 15. WP-B package and test preflight update

Static inspection confirms Unity 6000.3.0f1 and Multiplayer Services 2.6.0 in the manifest; Unity's official 6000.3 released-package listing identifies Multiplayer Services 2.6.0 as released for that Editor version. Test Framework 1.4.5 is explicitly listed in the manifest, but Unity 6.3 treats Test Framework as a core package supplied with the Editor. Because `Packages/packages-lock.json` is absent, the resolved version cannot be verified; do not change the pin without Package Manager evidence from the target Editor.

Both EditMode test asmdefs are Editor-only and use `UNITY_INCLUDE_TESTS` plus `TestAssemblies`. Sampled test files use NUnit and do not import UnityEngine. No test discovery or execution is claimed. The repository tree has no package lock, CI workflow, tracked scene, or prefab. Package resolution, compilation, tests, scene generation, and Android validation remain pending.

## 16. WP-B Android/prototype static audit

The prototype scene builder creates only a single local practice scene and appends it to Build Settings; it does not generate the 18 map scenes or provide authoritative online 5v5. The map validator is read-only and checks 18 map scene paths plus enabled Build Settings entries. Neither Editor tool has been executed. The HUD source is runtime-generated; touch usability and safe-area behavior require physical Android validation.

Only `ProjectSettings/ProjectVersion.txt` is tracked under ProjectSettings. No tracked EditorBuildSettings/ProjectSettings asset, custom Android manifest, Gradle template, keystore, APK or AAB was found. This is not proof Unity cannot generate defaults. Android Build Support, SDK/NDK/JDK, Player Settings, signing and build must be checked in Unity Editor. No secrets should be committed.

Detailed evidence checklist is in `Docs/ANDROID_BUILD_SETTINGS_AND_PROTOTYPE_SCENE_PREFLIGHT_WP_B_GATE_5_17.md`. WP-B remains statically audited but not Unity-validated.

## 17. WP-B combat prototype audit and source correction

Static source review covered local bot spawn/AI, weapon raycast, target/player health, respawn, TDM score/KDA/assists, HUD, team identity and mobile input. The prototype is local-only and not an authoritative online match implementation. A source defect was corrected: team-identified practice bot damage now contributes to assist attribution, and bot eliminations use the same player elimination path as K/D/A and team scoring. Commit `f0bf360de637e325e04e108ea1e8f39c5bfa6f3c`. No Unity compilation or tests were run; treat this as an unverified source correction until Editor validation. Details are in the WP-B preflight document.

## 18. WP-B respawn and combat lifecycle follow-up

Static review confirms same-team damage rejection for known identities, one-time death guards in player/target health, local respawn safety checks, no player respawn after a finished match, Rajawali-only practice bot replacement, and local HUD event subscription. A defensive healing clamp was corrected in `PlayerHealth.RestoreHealth`: health now remains within a valid range and dead players/non-positive healing are ignored. Commit `9328e37f376929ec46da6a911f0972ac1537d5f8`. These are source-level findings only; no Unity compile, tests, Play Mode or Android validation.
