# NusantaraFPS — Backend Architecture Blueprint and Service Boundaries

**Status: proposed, provider-neutral architecture.** This is the next design layer after the account lifecycle, profile, progression, Store, and diamond transfer contracts. It does not select a vendor, create a deployment, or claim any backend service is running.

## 1. Design goals and constraints

- Android client and Unity 6.3 LTS are untrusted presentation/gameplay clients.
- The server is the authority for accounts, wallet balances, purchases, tournament awards, competitive match results, progression, inventory ownership, and moderation restrictions.
- Reuse existing C# read models and request/result DTOs; do not create parallel client models without a migration reason.
- Preserve one stable internal `game_account_id` across device changes, identity linking, profiles, wallet, progression, inventory, and tournament history.
- Keep costs predictable and avoid premature microservices. The proposed first backend shape is a modular monolith with a relational database and a small background worker only when asynchronous jobs are needed. This is a recommendation for evaluation, not an approved vendor or deployment decision.
- Keep multiplayer real-time networking separate from economy authority. A room/session provider is not automatically an authoritative game server or wallet backend.
- No paid feature or valuable reward is enabled until authentication, receipt verification, abuse controls, account recovery, and end-to-end tests pass.

## 2. Trust zones

### A. Android / Unity client (untrusted)
May render UI and server snapshots and send authenticated intents such as profile changes, transfer, purchase, equip, and room join. It may run local practice and campaign presentation.

Must not set account ownership, wallet balance, prices, item ownership, rank, XP, tournament results, leaderboard positions, or match rewards. It must not contain database/service secrets or treat local bot results/client K/D/A as competitive proof.

### B. Public API edge
Responsibilities:
- TLS termination, request size/schema limits, version routing, rate limiting, correlation IDs.
- Authentication token verification or delegation to a trusted verification layer.
- Resolve verified provider subject to internal `game_account_id`.
- Apply account-state restrictions and operation authorization.
- Return safe error codes without exposing private account or anti-fraud data.

### C. Application modules (proposed modular monolith)
Keep modules isolated by ownership and interfaces:
1. **Identity & Account:** provider subject mapping, guest/linked state, linking challenges, recovery state, sessions/security events.
2. **Player Profile:** public player ID, display name, avatar, privacy visibility.
3. **Wallet & Economy:** wallet snapshots, immutable ledger, TopUp fulfillment, Store debits, player transfers.
4. **Store & Inventory:** server catalog, price/availability, permanent ownership, loadout validation.
5. **Progression & Campaign:** verified XP events, three-route campaign completion, sequential 21-tier claims, weapon entitlements.
6. **Match Authority:** match lifecycle, trusted roster, finalized results, anti-cheat/dispute state.
7. **Tournament:** registration, bracket/state, final result, prize award authorization.
8. **Leaderboard & History:** derived read models from finalized match/tournament events.
9. **Moderation & Risk:** restrictions, reports, rate/risk decisions, audited review and reversals.

Modules may share one deployable initially, but each must own its tables and mutation rules. Cross-module writes should use explicit application services or transactional outbox events, not arbitrary table edits.

### D. Persistence and background processing
- Relational database is the source of truth for account mappings, wallet balances/ledger, purchases, inventory ownership, progression claims, match finalization, and tournament awards.
- Use database transactions and unique constraints for invariants that must survive concurrent requests.
- Use a transactional outbox for events that must be delivered to other modules after a commit.
- Background workers process outbox events idempotently and record attempts/dead letters.
- Cache only derived, non-authoritative read data. Never use a cache as the only source of wallet balance or ownership.
- Backups, restore drills, migrations, audit retention, and access controls are release requirements.

## 3. Logical ownership and key constraints

These are logical entities, not a final SQL schema:

| Domain | Core records | Required invariants |
|---|---|---|
| Identity | game_accounts, external_identities, account_security_events | One provider identity maps to at most one active game account |
| Profile | player_profiles, display_name_claims | Public player ID unique; display name normalized/moderated |
| Wallet | wallets, wallet_ledger, idempotency_records | No negative bucket; append-only ledger; unique idempotency scope |
| Purchase | store_catalog, store_purchase_orders, platform_receipts | One verified platform purchase grants at most once |
| Inventory | inventory_ownership, loadouts | Ownership is server-side; unique grant source where applicable |
| Progression | xp_ledger, campaign_completions, tier_claims, weapon_entitlements | Verified events only; sequential tier claim once |
| Match | matches, match_rosters, participant_results | Roster fixed by trusted authority; finalized result idempotent |
| Tournament | tournaments, entries, brackets, prize_awards | Prize only from finalized authorized award |
| Audit | security_events, admin_actions, outbox_events | Sensitive mutations attributable and auditable |

Use internal account IDs for ownership relations. Public player IDs are lookup/display identifiers only. Never store access tokens or provider secrets in these tables.

## 4. Core request flows

### Authenticated wallet read
1. Client obtains a short-lived token through the selected official identity SDK.
2. API verifies token and resolves internal account.
3. Wallet module reads the authenticated account's two provenance balances and revision.
4. API returns only that account's snapshot; it does not accept an account ID from the client.

### Player transfer
1. API authenticates sender and resolves recipient public ID.
2. Wallet module checks account state, request idempotency, selected-bucket balance, limits, and risk.
3. One database transaction debits sender, credits recipient in the same provenance bucket, appends paired ledger entries, updates revisions, and stores the idempotent result.
4. API returns success only after commit.
5. Outbox/audit events are delivered idempotently; they do not perform a second wallet mutation.

### Google Play TopUp (future; not enabled)
1. Client starts a purchase through the official Google Play Billing flow.
2. Client sends the purchase token/order reference to the backend over TLS; it is not itself proof of payment.
3. Backend verifies purchase state and product ID with the platform's supported server verification mechanism.
4. Backend checks package/product/account mapping, pending/cancelled/refunded/revoked state, duplicate token/order, and environment.
5. A database transaction records the verified receipt and credits Purchased provenance once, using a unique purchase/receipt constraint and idempotency.
6. Client receives the updated wallet only after server confirmation.
7. Refund/revocation handling is a separately audited compensating workflow; never silently erase ledger history.

Do not put service credentials in the APK. Product IDs, price display, tax/fee treatment, refund handling, and platform policy require a separate reviewed implementation plan. No actual Google Play Billing integration is defined here.

### Tournament prize
1. Tournament authority finalizes the result and authorized prize award.
2. Award event includes a stable award ID, recipient internal account mapping, amount, provenance, and tournament reference.
3. Wallet module validates trusted issuer and unique award ID.
4. One transaction records award and credits TournamentPrize bucket once.
5. Repeated delivery returns the prior result and cannot mint additional diamonds.

### Competitive match and XP
1. Match authority creates match ID and locks the ten-player roster at 5 GARUDA / 5 RAJAWALI.
2. Only trusted match authority submits finalized results.
3. Match module validates participant membership, lifecycle, result evidence, and duplicate event ID.
4. One authoritative finalization creates immutable participant result records.
5. Outbox events feed profile statistics, match history, leaderboard, and XP modules idempotently.
6. Local practice bots and client-submitted K/D/A never enter the competitive reward pipeline.

## 5. API boundary and versioning

- All private routes require verified authentication and internal account resolution.
- Use versioned routes and schemas; reject unknown critical fields or invalid enum values.
- Use integer minor units for diamonds; never floating point.
- Mutation routes require idempotency keys and bounded request bodies.
- Separate user intent endpoints from trusted internal event ingestion. Tournament, platform receipt, and match-finalization endpoints must not be callable as ordinary player mutations.
- Return stable, safe error codes; do not disclose whether a private account exists.
- Paginate history with opaque cursors and leaderboards with stable snapshots.
- Generate server timestamps; ignore client timestamps for authoritative records.
- Keep service-to-service credentials separate from player tokens.

## 6. Security and operations baseline

- TLS in transit; encrypted backups and sensitive storage at rest where supported.
- Secrets stored in a managed secret store or protected deployment environment, never in Unity assets, Git, logs, or client builds.
- Least-privilege database roles per runtime/migration/operations path.
- Rate limits, abuse monitoring, account restrictions, audit logs, and incident response.
- Database migrations are reviewed, versioned, reversible where feasible, and tested against a backup copy.
- Outbox consumers are idempotent and observable; failed events enter a retry/dead-letter workflow.
- Reconcile wallet ledger totals against wallet snapshots and paired transfers.
- Never let support/admin tooling directly overwrite a wallet balance; use audited compensating entries.
- Define privacy notice, data retention, account deletion, support, and dispute handling before release.

## 7. Delivery sequence and gates

**Gate 0 — Architecture/provider selection**
- Evaluate identity provider, backend runtime, database, hosting region, Unity 6.3 compatibility, Android SDK support, operational burden, quotas, overage costs, payment verification, and exit/migration path.
- Do not select based on free-tier headline alone. Confirm billing requirements, payment method, usage caps, and what happens when quota is exceeded.
- Record the chosen provider and exact versions in a separate architecture decision record only after verification.

**Gate 1 — Identity foundation**
- Implement provider adapter, verified token validation, internal account mapping, account linking/recovery, and authenticated health/read endpoint.
- Test guest-to-linked continuity and second-device recovery before any valuable wallet feature.

**Gate 2 — Persistence and wallet read**
- Apply reviewed schema/migrations, authenticated wallet read, ledger snapshot, and reconciliation tests.
- No public transfers or purchases yet.

**Gate 3 — Economy mutations**
- Implement TopUp receipt verification, Store purchase, transfer, tournament prize credit, idempotency, atomicity, abuse controls, and refund/reversal workflows.
- Enable only after security/integration tests pass.

**Gate 4 — Competitive authority**
- Implement authoritative 5v5 match lifecycle/results, then idempotent profile/history/XP/leaderboard projections.
- Do not grant competitive rewards from the local prototype.

**Gate 5 — Release hardening**
- Account recovery, moderation/support, monitoring, backups/restore, load tests, privacy/legal review, Play policy review, Android end-to-end testing, and staged rollout.

## 8. Decisions not made by this blueprint

The following remain open and must not be invented in code:
- Identity provider and recovery methods.
- Backend runtime/platform and hosting region.
- Database vendor and deployment topology.
- Real-time authoritative multiplayer hosting/network stack.
- Google Play product IDs, exact price points, fulfillment/refund implementation.
- Self-transfer policy, diamond transfer limits, fees, and spending priority between provenance buckets.
- Public profile visibility, leaderboard metrics/tie-breaks, XP thresholds, and tournament prize/entry rules.
- Data retention, deletion, dispute, and moderation policies.

## 9. Current implementation status

The repository contains client-side DTOs, local gameplay prototypes, and provider-neutral contracts referenced by this blueprint. This document does not add a backend runtime, database, endpoint, identity provider, Google Play Billing integration, authoritative match server, or live transaction. No deployment, Unity compilation, Play Mode test, or Android device test is claimed.


## Addendum — Matchmaking and private-room service boundaries Gate 2.5

The backend architecture separates Matchmaking Authority (queue admission/tickets/allocation orchestration), Party service (canonical membership), Room Authority (private-room lifecycle/access) and Match Authority (authoritative match roster/lifecycle/results). Durable idempotent tickets, atomic roster handoff, outbox/reconciliation and verified session binding are required. Hosting topology/provider, regions, capacity, MMR and operating cost remain open; do not infer that Relay or peer hosting provides dedicated authoritative simulation. See `Docs/MATCHMAKING_QUICK_MATCH_PRIVATE_ROOM_GATE_2_5.md`. This addendum does not deploy any service or choose a provider.


## Addendum — Dedicated match server control/data plane Gate 2.6

Separate control-plane identity/allocation/lifecycle from real-time simulation data plane. Dedicated server instances require authenticated identity, short-lived match-scoped credentials, health/readiness, secure event handoff, bounded simulation and operational observability. Provider selection must evaluate Unity 6.3 headless support, regions, autoscaling, bandwidth/egress, concurrency, security and cost. Relay/listen-host is not equivalent to authoritative dedicated simulation. See `Docs/DEDICATED_MATCH_SERVER_NETWORK_COMBAT_AUTHORITY_GATE_2_6.md`. No provider, runtime or infrastructure is deployed by this addendum.

## Addendum — CI/CD, deployment isolation and infrastructure cost Gate 2.7

Future CI/CD must produce immutable, traceable Android and dedicated-server artifacts separately; enforce dependency/license/secret scans, SBOM/provenance, staged deployment, approvals and rollback. Dev/staging/prod credentials and data must be isolated; production secrets are injected from a protected secret manager and never shipped to clients. Infrastructure-as-code, server draining, migration compatibility, backups, monitoring and incident response are release requirements. Provider, runner, registry, region, budget, hard caps, scaling bounds and SLO/RPO/RTO remain undecided. No workflow, infrastructure, provider or deployment is created by this addendum. See `Docs/SERVER_DEPLOYMENT_PIPELINE_BUILD_AUTOMATION_INFRASTRUCTURE_COST_CONTROL_GATE_2_7.md`.

## Addendum — Observability, SRE and disaster recovery Gate 2.8

Critical service boundaries require metrics, structured logs, traces, correlation IDs, privacy controls, actionable alerts and owned runbooks. Recovery must preserve identity, wallet ledger/idempotency, inventory ownership, progression, tournament settlement and outbox invariants; never correct balances from client values. Match Authority validates event streams before downstream rewards. Backup/restore, RPO/RTO, SLO, retention, region failover, responder coverage and monitoring provider remain undecided. No monitoring, backup, failover or operational service is deployed. See `Docs/SERVER_OBSERVABILITY_SRE_INCIDENT_RESPONSE_CAPACITY_DISASTER_RECOVERY_GATE_2_8.md`.

## Addendum — Security operations and fraud/player protection Gate 2.9

Security services must respect service ownership: Identity controls sessions, Match Authority finalizes trusted results, Wallet Authority mutates the ledger, Store Authority grants ownership, Tournament Authority validates awards and Moderation Authority manages sanctions/appeals. Risk detection is advisory until evidence is reviewed; no client may set balances/results and no automated signal alone may confiscate diamonds or impose permanent sanctions. All diamond provenance buckets remain transferable. See `Docs/SECURITY_OPERATIONS_ANTI_CHEAT_FRAUD_DETECTION_PLAYER_PROTECTION_GATE_2_9.md`. No security/fraud runtime is deployed.

## Addendum — Account lifecycle and cross-device identity Gate 3.0

Identity module owns provider-subject mapping, stable internal `game_account_id`, guest upgrade, verified linking/recovery, session rotation/revocation and security events. Public player IDs are never authentication credentials. Provider subject uniqueness and conflict-safe linking require database constraints and idempotent server workflows. Cross-device reads restore server-owned wallet, inventory, progression and history without client overwrite or duplicate fulfillment. Provider, recovery factors, session policy, retention and jurisdictional requirements remain open. See `Docs/ACCOUNT_LIFECYCLE_PLAYER_IDENTITY_RECOVERY_CROSS_DEVICE_GATE_3_0.md`. No provider, endpoint, database migration, UI or production session service is implemented by this addendum.

## Addendum — Authentication provider adapter and secure game sessions Gate 3.1

Identity module exchanges provider proof for an application game session only after server-side verification. Provider-specific SDK/token semantics remain behind an adapter; verifier must follow the selected provider's official server validation mechanism and must not assume every token is JWT/JWKS. Provider subject mapping is unique and transactionally bound to internal `game_account_id`. Session issuance, refresh rotation, reuse detection, logout and revocation are owned by Identity. Provider secrets stay in backend secret storage and dev/staging/prod credentials are isolated. No provider, verifier, endpoint, session store or deployment is implemented. See `Docs/AUTH_PROVIDER_TOKEN_VERIFICATION_SECURE_SESSION_GATE_3_1.md`.


## Addendum — Account database, identity persistence and migration Gate 3.2

Identity persistence memakai stable server-generated `game_account_id` sebagai owner key untuk seluruh domain. Provider identity mapping harus unique/transactional; sessions dan refresh credentials dipisah dari provider token, credential disimpan hashed, dan rotation/reuse detection atomic. Linking/recovery challenge sekali pakai dan audit event append-only tanpa secret. Legacy economy schema migration 002 masih memakai `player_id TEXT`; lakukan additive mapping/backfill/reconciliation sebelum FK internal UUID, tanpa mengubah ledger history. Migration harus idempotent, backup/restore-tested dan reversible melalui routing/cutover plan. Lihat `Docs/ACCOUNT_DATABASE_SCHEMA_IDENTITY_MAPPING_SESSION_PERSISTENCE_MIGRATION_GATE_3_2.md`. Tidak ada database, migration, backend runtime atau deployment yang diklaim aktif.


## Addendum — Identity API and session/device/recovery workflows Gate 3.3

Identity API menyediakan kontrak provider exchange, refresh rotation, logout/revoke, session listing, linking/guest upgrade dan recovery. Principal berasal dari verified game session; account ID dari client tidak dipercaya. Per-device authorization harus mencegah akses lintas akun, refresh/revoke/challenge atomic dan idempotent, recovery enumeration-safe, dan audit tidak menyimpan credential. Domain Wallet/Store/Progression/Match/Tournament tetap memiliki otoritas masing-masing. Lihat `Docs/ACCOUNT_API_SESSION_DEVICE_RECOVERY_WORKFLOW_GATE_3_3.md`. Tidak ada API/backend runtime atau deployment.


## Addendum — Profile identity separation Gate 3.4

Gate 3.4 memperjelas pemisahan internal `game_account_id`, public player ID, username dan display name. Public ID/username tidak boleh menjadi credential atau recovery proof. Profil publik memakai allowlist; provider subject, kontak, session/recovery dan payment data tetap privat. Privacy settings dan block state ditegakkan server-side; avatar upload bebas tetap nonaktif sampai pipeline moderasi dan privacy disetujui. Lihat `Docs/PLAYER_PROFILE_PUBLIC_ID_USERNAME_AVATAR_PRIVACY_GATE_3_4.md`. Belum ada profile API/UI/backend produksi.
