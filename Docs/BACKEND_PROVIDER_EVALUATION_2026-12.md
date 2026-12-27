# NusantaraFPS — Backend Provider Evaluation (27 December 2026)

**Status: Gate 0 research completed; provider selection OPEN.** No provider is connected, no billing is enabled, and no backend is deployed. Public vendor pages reviewed on 27 December 2026; verify all pricing, quotas, regions, and product lifecycle again before implementation.

## 1. Requirements

- Unity 6.3 LTS, Android, phone-only development workflow, very limited budget.
- Existing UGS anonymous sign-in and basic room prototype must not be silently replaced.
- Stable internal `game_account_id` must own profile, wallet, inventory, progression, and tournament history across devices.
- Wallet requires atomic sender debit + recipient credit, paired immutable ledger, provenance preservation, and idempotency for both transferable diamond buckets.
- Google Play receipts, tournament awards, XP, and competitive match results must be verified by trusted server workflows.
- Ranked 5v5 needs authoritative dedicated server logic; lobby/relay connectivity alone is not sufficient.

## 2. Provider comparison

### Unity Gaming Services (UGS)
**Fit:** Best immediate Unity compatibility. Current public pricing lists Authentication as free; Cloud Code includes 1,000,000 invocations/month and Cloud Save lists 5 GiB storage plus 1,000,000 reads and writes/month in its free allowance. Cloud Code can execute server-side logic against Cloud Save.

**Critical findings:**
- Unity Economy stopped accepting new project sign-ups on 8 September 2026. New projects are directed to Cloud Code + Cloud Save + Remote Config. Do not design around creating a new Economy configuration.
- Cloud Save write locks detect conflicting updates, but this review has not established an ACID transaction across two players' wallet buckets, paired ledger rows, and idempotency. Do not assume write locks alone meet the diamond-transfer contract.
- Unity Multiplay Hosting was deprecated from 1 April 2026; new server allocations/scaling are unavailable. Unity 6.3 upgrade documentation also records removal of Multiplay Hosting integration.
- Relay is a peer/listen-host networking model: one player is host. It is not a dedicated authoritative game server.

**Assessment:** retain existing UGS Authentication/session prototype as a compatibility candidate. Cloud Code can be evaluated for appropriate server-side logic. Wallet's cross-account transaction and ranked dedicated hosting still need separate solutions.

### Microsoft PlayFab
**Fit:** Game-focused backend with player accounts, inventory/economy APIs, and dedicated Multiplayer Servers. PlayFab documents server-authoritative inventory operations. Development Mode allows up to 10 development titles and 1,000 lifetime player account creations per title.

**Critical findings:**
- Pay-as-you-go has included meters; dedicated Multiplayer Servers have limited free evaluation capacity, not unlimited free production hosting.
- Public pricing lists included MPS VM hours in East US and North Europe; Asia egress is separately metered (Zone 2 is listed at $0.08/GB beyond the included 10 GB allowance). Verify actual server region availability and VM rates for Indonesia latency.
- Switching primary identity to PlayFab requires a deliberate UGS account-linking/migration plan. Never silently replace accounts or split wallet ownership.

**Assessment:** strongest integrated game-backend candidate for a technical proof of concept, but real Asia hosting costs and identity migration are unresolved.

### Supabase (Postgres + Auth + server functions)
**Fit:** Relational PostgreSQL naturally supports ACID wallet transactions, paired ledger entries, unique idempotency constraints, account mapping, inventory ownership, and audit records.

**Current public pricing findings:** Free lists 500 MB database, 5 GB egress, 50,000 MAU, and two active projects. Free projects can pause after seven days of low activity. Pro starts at $25/month before applicable extra usage/compute. Free lacks automatic backups; paid plans include daily backups as described by the current pricing page.

**Assessment:** strongest relational database candidate for wallet correctness, but account-token integration with existing UGS identity must be designed and Free-tier pausing makes it unsuitable as an always-on production promise.

### Firebase
**Fit:** mature Android ecosystem, authentication, databases, emulators, and serverless functions.

**Critical finding:** deploying Cloud Functions requires the Blaze pay-as-you-go plan and a linked Cloud Billing account. A no-cost invocation allowance exists, but does not remove the billing-account requirement or guarantee a zero bill. Firebase is not a dedicated 5v5 game-server host.

**Assessment:** viable if billing setup is acceptable and budget controls are configured; not the simplest fit under current constraints.

## 3. Shortlist and provisional direction

No vendor is selected. Shortlist:

1. **PlayFab proof of concept:** evaluate integrated identity/economy/server workflows and actual Asia hosting cost. Main risks: UGS identity migration and production MPS cost.
2. **UGS + relational wallet backend:** retain existing UGS integration where useful, use a relational database for ACID wallet operations, and choose a separate dedicated-server host. Main risk: more token/account mapping and integration work.
3. **UGS-only prototype:** continue existing UGS Authentication and Sessions/Relay for non-ranked tests; use Cloud Code/Cloud Save only where concurrency and transaction guarantees have been proven. Not approved as final competitive or diamond-wallet architecture.

**Provisional recommendation:** compare candidates 1 and 2 using synthetic accounts, no real money, and no player-account migration. Test authenticated server calls, account continuity, a sandbox atomic wallet transfer under retries/concurrency, and dedicated-server latency from Indonesia. Decide only after recording evidence and cost estimates.

## 4. Release and cost controls

- No paid plan, vendor migration, public API, database deployment, or server deployment without owner approval.
- Before any paid plan, record billing currency, payment method, quotas, overage rates, region, backup policy, budget alerts, and shutdown procedure.
- Never put service-role keys, signing keys, database passwords, or privileged credentials in Unity assets or APK.
- Preserve current UGS anonymous identities until account linking/recovery migration is tested.
- Ranked match authority must own roster, lifecycle, and finalized results. Client-submitted scores and local practice bots cannot issue competitive rewards.
- Unity Economy new-project sign-up and Unity Multiplay Hosting are not assumed available.

## 5. Sources reviewed

- UGS pricing: https://unity.com/products/gaming-services/pricing
- UGS Economy lifecycle: https://docs.unity.com/en-us/economy
- Cloud Save write locks: https://docs.unity.com/en-us/cloud-save/concepts/write-locks
- Relay limitations/model: https://docs.unity.com/en-us/mps-sdk/relay-limitations and https://docs.unity.com/en-us/mps-sdk/networking/relay-servers
- Multiplay deprecation: https://status.unity.com/info_notices/362941
- Unity 6.3 upgrade guide: https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity63
- PlayFab pricing: https://developer.microsoft.com/en-us/games/products/playfab/pricing/
- PlayFab development mode: https://developer.microsoft.com/en-us/games/products/playfab/
- PlayFab inventory authority: https://learn.microsoft.com/en-us/gaming/playfab/player-progression/player-data/player-inventory
- Supabase pricing and pausing: https://supabase.com/pricing and https://supabase.com/docs/guides/platform/free-project-pausing
- Firebase pricing and Cloud Functions billing: https://firebase.google.com/docs/projects/billing/firebase-pricing-plans and https://firebase.google.com/docs/functions/faq-and-troubleshooting

## 6. Gate 0 outcome

**Research completed; provider selection intentionally remains OPEN.** Next: write a provider-neutral proof-of-concept plan and audit the existing UGS anonymous sign-in/session implementation. Do not implement provider-specific login or wallet transports until the owner approves the shortlist and the identity migration path is understood.

This is research only. No provider was selected or connected; no billing, backend, server, compile, latency test, or deployment was performed.


## Gate 0.4 technical verification addendum (27 December 2026)

- Unity Authentication ID tokens are documented JWTs. Unity publishes a JWKS endpoint and instructs backend verifiers to validate the signature and claims including exp, nbf, issuer, and project_id. Official reference: https://docs.unity.com/en-us/services-web-apis/client-auth
- PlayFab Server AuthenticateSessionTicket validates a client session ticket but requires the Title Secret Key in X-SecretKey and can return PII. Official reference: https://learn.microsoft.com/en-us/rest/api/playfab/server/authentication/authenticate-session-ticket
- PlayFab Evaluation Mode is limited to 1,000 lifetime unique accounts and excludes Multiplayer Servers; enabling usage-based billing is required for MPS. Official reference: https://learn.microsoft.com/en-us/xbox/playfab/pricing/development-mode
- UGS anonymous accounts cannot be recovered after losing the session token unless linked to a recoverable identity. Official reference: https://docs.unity.com/en-us/authentication/use-anon-sign-in
- Provisional first POC candidate: retain UGS Auth + relational backend to minimize identity disruption. This is not final selection and no POC has run.
