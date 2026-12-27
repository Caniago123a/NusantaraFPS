# NusantaraFPS — Google Play TopUp Verification & Entitlement Security Contract (Section 116)

**Date:** 27 December 2026  
**Branch:** `feature/faksi-skenario-nusantara`  
**Status:** Product/security contract only. No Google Play Billing SDK, Developer API client, backend, or production purchase flow is implemented.

## 1. Economy invariants retained

- TopUp purchases create diamonds in the purchasing Nusantara account only after server verification.
- Both `TopUp` and `TournamentReward` diamond buckets remain transferable between players.
- Transfer preserves provenance: TopUp remains TopUp; TournamentReward remains TournamentReward. Provenance is for audit/accounting, not a transfer prohibition.
- Ordinary matches grant no diamonds.
- No cash-out, real-money redemption, or external transfer is defined by this contract.

## 2. Trust boundary and purchase ownership

- The Unity/Android client may launch Google Play Billing and forward the purchase token and selected product reference to Nusantara's backend, but the client is untrusted for entitlement decisions.
- The backend authenticates the Nusantara account using the Nusantara-issued game-session credential. Provider login proof is not a wallet or purchase authorization credential.
- The backend independently verifies purchase data with the Google Play Developer API. A client success callback, screenshot, email receipt, Order ID, local flag, modified APK, or client-supplied price/diamond amount is not sufficient proof.
- Bind the purchase to the intended Nusantara account using an opaque/obfuscated account reference where supported. The backend must verify the returned mapping against the authenticated account before granting. Never put raw internal `game_account_id`, provider subject, email, or other direct identifier into a public purchase payload.
- Purchase token is a sensitive unique transaction reference. Store it securely, restrict access, redact it from logs/analytics/crash reports, and enforce uniqueness in persistent storage. Do not use Order ID as the uniqueness key.

## 3. Server-side verification gate

Before granting any diamond, the backend must verify with Google and check at minimum:
- expected Play application/package identity;
- exact configured product ID and product type;
- purchase token is authentic and not previously processed;
- purchase state is `PURCHASED` (never grant for `PENDING`, canceled, or otherwise invalid state);
- account attribution is valid for the authenticated Nusantara account;
- product quantity and other returned purchase facts match the configured product entitlement;
- the purchase is not already refunded/revoked or otherwise ineligible;
- fraud/eligibility checks pass.

The server maps the verified product ID to a server-controlled catalog entry and fixed diamond quantity. Ignore any client-supplied price, currency, package amount, bonus, or diamond count. Do not derive diamond amount from the client's UI.

## 4. Atomic grant, replay defense and acknowledgment/consume

- Persist a unique purchase record keyed by the verified purchase token (or a secure unique token fingerprint with a protected retrievable token where Google API calls require it).
- In one database transaction, record the verified purchase and append exactly one TopUp ledger credit for the configured quantity. A repeated submission, duplicate callback, retry, or duplicate notification must not create a second credit.
- If the transaction outcome is uncertain, reconcile by the same purchase token and purchase record. Never mint a new purchase identity or grant optimistically.
- After a valid purchase is granted, the backend should perform the appropriate Google Play consume operation for a consumable diamond product, using the Developer API when the secure backend is available. Consume/acknowledgment must follow Google's current lifecycle requirements. Do not consume a purchase before its entitlement decision is durably recorded.
- Handle the failure window between ledger commit and consume/acknowledgment with a durable retry/outbox or equivalent recoverable workflow. Reprocessing must remain idempotent.
- Do not grant for `PENDING`; wait for a verified transition to `PURCHASED`. A later purchase-state notification must be re-queried with Google before any grant.

## 5. Notifications and lifecycle synchronization

- If Real-time Developer Notifications (RTDN) are enabled, verify the notification authenticity as required by Google, deduplicate using the notification message identity, and query Google Developer API for the authoritative current purchase state before changing wallet entitlements.
- Notifications are hints to reconcile, not direct wallet commands. Duplicate, delayed, or out-of-order notifications must not duplicate credits or reverse the wrong transaction.
- Monitor unacknowledged/unconsumed purchases and processing failures so valid users do not lose purchases due to a missed client callback or network interruption.
- Refund/revocation/chargeback events must be recorded as separate immutable lifecycle events linked to the original purchase and ledger entries.

## 6. Refund, revocation and transferable TopUp diamonds

Refund/chargeback treatment after TopUp diamonds have been transferred is an unresolved product/legal/accounting decision. Before launch, define and disclose a lawful, fair policy for:
- whether an unspent balance can be adjusted;
- what happens if some/all purchased diamonds have already been spent or transferred;
- recipient protection where the recipient received diamonds in good faith;
- negative-balance prevention and fraud-review handling;
- dispute/support evidence and appeal handling.

Until that policy is approved, do not silently claw back from an innocent recipient, seize unrelated TournamentReward diamonds, edit old ledger rows, or allow support staff to make direct balance edits. Use auditable compensating entries only under an approved policy. Keep TopUp provenance through all transfers and spend events.

## 7. Catalog, pricing and user disclosures

- Product IDs, diamond quantities, bonus quantities, and availability are server-controlled catalog data synchronized with the Play Console catalog.
- Display price and currency from the current Google Play product details; never hardcode a price as proof of what the user paid. The final amount shown in Play's purchase interface is authoritative for the checkout.
- Clearly disclose the diamond quantity, any bonus, purchase terms, and applicable restrictions before purchase. Avoid misleading claims about transferability, refunds, or cash value.
- Google Play's policy generally requires Play Billing for digital goods/virtual currency in Play-distributed apps unless an applicable exception/program applies. Virtual currency must be used within the app/game title for which it was purchased. The transfer feature must be reviewed against current policy and legal requirements before release; this contract does not claim policy approval.
- No external cash-out, sale, or redemption is supported by this design.

## 8. Secret and operational security

- Keep Google service-account credentials and Developer API access exclusively on the server, in managed secret storage with least privilege and rotation.
- Never embed Google service-account private keys or backend credentials in Unity assets, APK resources, source control, or client configuration.
- Redact purchase tokens and authorization credentials from logs. Audit events should record internal event IDs, account references, product ID, state transition, and timestamps without exposing secrets.
- Separate test and production package identities, products, credentials, and purchase records. Test purchases must never credit production wallets.

## 9. Decisions deliberately not invented

No product IDs, package name, diamond quantities, bonus schedule, price, tax treatment, endpoint, Google Cloud project, service account, credential format, RTDN topic, database engine, refund/chargeback clawback policy, or legal interpretation is selected here. These require owner approval and actual Play Console/backend setup.

## 10. Verification boundary

Documentation only. No Billing Library integration, Google Developer API call, RTDN subscriber, server-side verification, wallet ledger implementation, purchase sandbox test, Play Console configuration, production deployment, Unity build, or Android APK was performed.
