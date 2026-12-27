# NusantaraFPS — Google Play TopUp Verification & Diamond Fulfillment Gate 1.4

**Status: provider integration design only.** No Play Console product, Billing Library client, Google Play Developer API credential, backend endpoint, purchase verifier, fulfillment worker, or live purchase has been configured or tested.

## 1. Locked product and economy rules

- Google Play TopUp creates diamonds in canonical bucket `top_up` (legacy Purchased).
- Tournament rewards are separate in `tournament_reward` (legacy TournamentPrize).
- Both buckets remain transferable between players. A transfer preserves the originating bucket.
- Ordinary matches never award diamonds.
- Only server-verified, eligible, completed one-time purchases may credit TopUp diamonds.
- No cash-out or conversion to real money is part of this design.
- Product IDs, package price, diamond quantity, promotions, tax/fee treatment and final Google Play catalog are not set here. Do not assume Rp5,000 automatically maps to a particular quantity or net revenue.

## 2. Trust boundary

1. Android Billing Library launches the Play purchase flow and receives purchase updates.
2. Client sends the purchase token and minimal claim context to NusantaraFPS backend over HTTPS using the authenticated account session.
3. Backend verifies caller identity and maps it to the stable internal game account.
4. Backend calls the official Google Play Developer API using server-held credentials and checks the current purchase resource.
5. Backend validates package, product ID, purchase state, quantity/offer details as applicable, and account binding/eligibility against the server catalog and policy.
6. Backend performs one atomic, idempotent TopUp credit using Gate 1.2 transaction engine.
7. Backend acknowledges/consumes the consumable purchase through the supported server-side Google Play API after successful fulfillment, checking current consumption state first.
8. Client receives a server-authoritative fulfillment result and refreshes wallet snapshot.

A client callback, screenshot, order ID, locally decoded token, or client statement that payment succeeded is never sufficient proof. The backend must independently verify with Google. Never put service-account credentials or Developer API secrets in Unity assets, APK, Git repository, or client logs.

## 3. Conceptual client claim endpoint

### POST /v1/billing/google-play/claims

Authenticated session required. The endpoint is a claim request, not an instruction to credit a balance.

Proposed request fields:
- `purchaseToken`: opaque Google purchase token; treat as sensitive.
- `clientRequestId`: stable request correlation/idempotency value for this client claim.
- optional app-side diagnostic version fields, which are never purchase authority.

Do not accept account ID, wallet owner, balance, diamond quantity, price, currency, product entitlement, purchase state, or ledger direction as authoritative request fields. Backend derives account from the verified session and derives product/quantity/price from Google verification plus the approved server catalog.

Safe response states:
- `pending_verification`: no spendable diamonds credited yet.
- `fulfilled`: server committed credit and returns transaction receipt plus refreshed caller wallet.
- `already_fulfilled`: same verified purchase was previously credited to the same entitled account; return original fulfillment receipt.
- `rejected`: safe error code; no credit.
- `temporarily_unavailable`: unknown/retry state; client reuses same claim identity and does not submit a new purchase or assume failure.

The response is only `fulfilled` after the database transaction has committed. Do not optimistically add diamonds in the client.

## 4. Google Play verification requirements

Use the official Google Play Developer API product-purchase resource for one-time products and current official Billing integration guidance. Before crediting:
- verify the purchase token with Google, not merely decode it;
- verify the application package name is the expected production/test environment;
- verify product ID is on the server-side approved catalog;
- verify purchase state is `PURCHASED`, not `PENDING` or canceled;
- verify quantity and product details match the server catalog and supported purchase configuration;
- verify the purchase has not already been credited or consumed by another internal account;
- verify the authenticated account association using supported obfuscated account/profile identifiers when implemented, without trusting client-supplied account ID;
- verify the current consumption/acknowledgement state before calling consume/acknowledge;
- retain sufficient evidence for audit while protecting purchase token confidentiality.

The exact Developer API resource/method, supported fields, SDK version, acknowledgement/consumption sequence, and credential permissions must be revalidated against the current official Google documentation when implementation begins. Never infer a field or claim not returned by the verified API resource.

### Pending purchases

- `PENDING` is not paid/fulfilled. No TopUp ledger credit, no spendable diamonds, and no consume/acknowledge.
- When Google later reports `PURCHASED`, re-fetch/verify current state and then process through the same idempotent fulfillment path.
- If pending purchase is canceled, close the claim without credit.
- App startup/resume should query purchase state using supported Billing Library APIs so purchases completed while app was closed are not missed.

### Consumable processing

Diamond packs are intended as consumable one-time products. After the backend verifies and atomically fulfills the purchase, the backend should use the appropriate Google Play Developer API consumption operation when supported, after checking whether it was already consumed. Consumption/acknowledgement failures must be retried and reconciled without crediting the same purchase twice. Do not consume rejected or unfulfilled purchases. Do not rely on client-only consumption as the source of wallet truth.

Google's documented acknowledgement window and automatic refund behavior must be monitored; the current official guidance states unacknowledged completed purchases can be refunded/revoked after the required window. Exact deadline and handling must be rechecked before release.

## 5. Purchase-token idempotency and account binding

- Google purchase token is the primary purchase uniqueness key for one-time fulfillment; do not use order ID alone as the unique key because not all purchases necessarily have an order ID.
- Persist every verified purchase token reference; protect raw token at rest with encryption and strict access controls. Prefer keyed HMAC/digest for lookup/uniqueness where feasible, retaining encrypted token only where needed for Google API calls.
- Unique constraint prevents the same token from being fulfilled twice, including across accounts.
- Bind a purchase to one internal game account on first successful verified claim; never silently move it to another account after device switch or account recovery.
- If token was already claimed by another account, reject safely and route to audited support review; do not disclose the other account's identity.
- Same token/same account retry returns original fulfillment result. Same token with conflicting product/account/claim context is rejected and logged as a security event.
- Database transaction writes verified purchase record, economy transaction, `top_up` credit ledger entry, balance projection, fulfillment status, and outbox event atomically.
- Google API verification happens outside the DB transaction; the verified result is then committed atomically with a short-lived verification record and unique token constraint. Recheck current purchase state before irreversible external consume call as required by implementation.
- If process crashes after DB commit but before Google consume succeeds, retry consumption using the same purchase record; do not credit again.
- If process crashes before DB commit, retry full verification/fulfillment with same token and idempotency key.

## 6. RTDN and voided-purchase reconciliation

- Configure Google Play Real-time Developer Notifications (RTDN) through a properly authenticated Pub/Sub integration only after the Play Console project and cloud resources are established.
- Treat an RTDN message as a signal to fetch the authoritative current purchase state from Google, not as standalone proof to credit or debit a wallet.
- Validate message origin/transport configuration, package name, event type and purchase token; deduplicate notification message IDs and tolerate out-of-order/repeated delivery.
- Process voided/refund notifications and periodically reconcile with the official Voided Purchases API as applicable.
- Keep a durable event inbox and retry failed events. Notifications must be idempotent and observable.
- Do not delete original purchase, credit, transfer, or spend ledger history. Any economic correction is a compensating transaction linked to the original purchase and review case.

### Refund, chargeback, and already-transferred/spent diamonds

A refund/void event must trigger an audited review workflow:
1. Mark the purchase as refunded/voided in the purchase registry and prevent duplicate fulfillment.
2. Calculate the outstanding economic exposure using the original TopUp credit and subsequent transfer/spend ledger chain.
3. Apply only an approved reversal/recovery policy through compensating ledger entries.
4. Preserve provenance: TopUp-origin diamond remains traceable as TopUp-origin after player transfer.
5. If diamonds have already been transferred or spent, do not silently debit another player's unrelated balance, create a negative balance, or erase history.
6. Restrict affected account actions only under a published, legally reviewed policy with support appeal path.
7. Record operator/system reason, evidence reference, timestamps, original transaction IDs and policy version.

The exact treatment for partial refund, full refund, chargeback, transferred/spent value, recipient impact, account restriction, negative exposure and support appeal remains an explicit product/legal/provider decision. No automatic clawback rule is invented here.

## 7. Catalog and pricing integrity

- Maintain server-side product catalog mapping Google Play product ID to diamond quantity, product type, active environment, and catalog version.
- Read product display metadata/pricing from Google Play Billing product details at runtime where required; do not hardcode a price in the app as proof of payment.
- Fulfillment quantity comes from verified server catalog and verified purchase data, never from client request.
- Distinguish test and production package/project/catalog environments. Test purchases must never credit production wallets.
- Any catalog change is audited/versioned; historic purchase keeps the mapping/policy version used when it was fulfilled.
- No final product IDs, prices, quantities, bundle values or promotion policy have been approved in Gate 1.4.

## 8. Security, operations and privacy

- Use least-privilege Google Play Developer API service account access and managed server-side secret storage.
- Restrict purchase token access; encrypt raw tokens at rest and redact from logs, analytics, crash reports and support tickets.
- Rate-limit claim endpoint and detect token spraying, cross-account claims, repeated invalid receipts, unusual purchase velocity and account takeover signals.
- Separate production and license-test credentials, package names, databases and wallet ledgers.
- Monitor pending claims, verification latency, duplicate tokens, consume failures, RTDN backlog, voided purchases and ledger reconciliation.
- Provide support workflow for paid-but-not-credited purchases using transaction IDs and safe evidence, never ask players to send passwords or session tokens.
- Define retention/deletion policy for purchase evidence and legal/accounting records before launch.
- No production TopUp or transferable purchased diamond launch until policy, platform and Indonesian legal reviews are complete.

## 9. Acceptance tests — NOT RUN

- [ ] Valid completed purchase credits exactly one `top_up` transaction.
- [ ] `PENDING`, canceled, invalid, refunded, wrong-package, wrong-product and wrong-environment purchase never credits.
- [ ] Client cannot choose diamond amount, price, account owner, or purchase state.
- [ ] Same purchase token claimed concurrently from same account credits once.
- [ ] Same purchase token claimed by another account is rejected without identity disclosure.
- [ ] Same claim retried after lost response returns original fulfillment receipt.
- [ ] Different token with same client request ID or conflicting payload follows deterministic idempotency conflict behavior.
- [ ] Google API outage leaves claim pending/retryable and no spendable balance.
- [ ] DB failure before commit leaves no partial credit or verified fulfilled state.
- [ ] Crash after DB commit but before consume retries consume without duplicate credit.
- [ ] Consume/acknowledge failure is observable and retried; rejected purchase is never consumed/acknowledged.
- [ ] RTDN duplicate/out-of-order delivery is idempotent and state is re-fetched from Google.
- [ ] Voided purchase reconciliation detects refund/revocation and creates reviewed compensating workflow.
- [ ] Refund after transfer/spend preserves ledger history and follows approved recovery policy.
- [ ] Test environment purchase cannot reach production wallet.
- [ ] Purchase token is encrypted/restricted and absent from logs.
- [ ] Product catalog version and verified purchase quantity remain auditable.
- [ ] Backup/restore and ledger-vs-purchase reconciliation pass.

## 10. Official references checked for this design

Reviewed on 27 December 2026; recheck before implementation because Google APIs and policy can change:
- Google Play Billing integration: https://developer.android.com/google/play/billing/integrate
- Google Play Billing security / fraud prevention: https://developer.android.com/google/play/billing/security
- RTDN reference: https://developer.android.com/google/play/billing/rtdn-reference
- One-time purchase lifecycle: https://developer.android.com/google/play/billing/lifecycle/one-time

## 11. Verified status

- [x] Gate 1.0 wallet blueprint, canonical schema, Gate 1.2 transaction engine, and Gate 1.3 identity/API contracts reviewed.
- [x] Official Google Play Billing verification, pending, consumable, acknowledgement, RTDN and voided-purchase guidance reviewed.
- [x] TopUp verification, idempotent fulfillment, refund/chargeback and operational design documented.
- [ ] Play Console app/products configured — not done.
- [ ] Billing Library integrated into Unity Android build — not done.
- [ ] Google Developer API service account/permissions configured — not done.
- [ ] Backend claim/verifier/fulfillment/RTDN worker implemented — not done.
- [ ] Database migration/unique constraints/ledger procedures deployed — not done.
- [ ] License tester purchase, pending, duplicate, refund and voided flows tested — not run.
- [ ] Unity compile, Play Mode, Android build/device tests — not run.

**Gate 1.4 is a Google Play TopUp integration design contract only. No live billing or diamond fulfillment exists.**
