# NusantaraFPS — Tournament Monetization, Sponsorship, Advertising, Prize Pool Funding & Financial Transparency Gate 5.8

**Status: financial governance and product-contract design only. No paid tournament, sponsor contract, ad network, prize escrow, payment collection or financial settlement is live or claimed.**

## 1. Purpose and scope

Gate 5.8 defines safe and transparent financial governance for tournament operations and Championship Series. It separates sponsor funding, advertising revenue, optional event fees, operational costs, prize allocations, platform revenue and player-owned wallet assets.

This document does not activate monetization, authorize collection of money, promise returns to sponsors, or establish a legal right to operate paid competitions. All commercial and paid-event features remain disabled until product-owner approval, jurisdiction-specific legal/tax/accounting review, platform policy review, payment-provider approval, operational controls and tested reconciliation are complete.

## 2. Financial authority boundaries

- Tournament Season Authority defines event/series commercial configuration and references approved budgets; it cannot move money.
- Tournament Authority owns event registration and final result/award eligibility; it cannot directly credit player balances.
- Finance/Settlement Authority (proposed domain, not implemented) owns sponsor invoices, funding records, expense records, reconciliation and financial reporting.
- Wallet Authority alone issues/reverses in-game diamond ledger entries under approved Wallet sources and rules.
- Google Play purchase verification owns validation of Google Play TopUp purchases; tournament sponsorship or prize funding is not a substitute for an in-app purchase.
- Inventory and Progression Authorities fulfill their own rewards.
- Support, organizer, referee, captain and client cannot edit financial ledger, player wallet balance or settlement records.
- Independent finance reviewer/auditor roles must be separated from the person initiating or approving a payout.

No authority, endpoint or admin UI described here is implemented.

## 3. Permitted funding categories — conceptual only

Potential funding categories, each requiring approval and separate ledger classification:
1. Sponsorship contribution under a signed agreement.
2. Advertising revenue under an approved ad-network/publisher contract.
3. Optional event registration fees, only if separately approved for the specific jurisdiction, event format and platform.
4. Platform-funded prize contribution explicitly budgeted by the owner.
5. Other approved grants or partner contributions with documented source and restrictions.

These categories must never be conflated with player TopUp purchases, player-to-player diamond transfers, or tournament reward diamonds. No sponsor or advertiser obtains authority over match outcomes, roster selection, player accounts or moderation decisions.

## 4. Prize pool funding and custody

Before publishing a guaranteed prize:
- identify the legal entity responsible for the event and payout;
- document the source, amount, currency, restrictions and availability of funds;
- confirm funds are received/cleared and allocated for the specific event;
- document payment provider, custody/escrow arrangement if legally required, fees, tax treatment and reconciliation owner;
- publish the prize terms, eligibility, schedule, dispute/forfeit rules and payout method;
- ensure funding is not double-counted across events or seasons.

Do not advertise an unfunded or conditional prize as guaranteed. If sponsorship is conditional, disclose the condition clearly and do not commit funds until conditions are satisfied. Prize amounts and currency are intentionally unspecified.

## 5. Sponsorship governance

Every sponsorship requires a written agreement covering:
- sponsor legal identity and authorized representative;
- deliverables, placement, duration, territory and content specifications;
- funding amount/currency, invoice, due date, payment confirmation and refund/cancellation terms;
- brand/IP ownership, usage license, approvals and takedown rights;
- prohibited categories and content suitability;
- player privacy, data processing and no transfer of personal data without a lawful basis and explicit approved purpose;
- disclosure of sponsored content;
- conflict-of-interest and match-integrity protections;
- termination, breach, dispute and force majeure provisions.

Sponsors cannot:
- influence match results, seeding, referee decisions, MVP decisions or moderation;
- access private player data, anti-cheat evidence, chat/voice or payment credentials;
- require players to buy TopUp or pay to improve competitive rank;
- impersonate official game communications;
- dictate sanctions or access private tournament administration outside an approved sponsor-facing report.

Sponsor deliverables must be fulfilled independently of competition outcome.

## 6. Advertising governance

Advertising, if approved, must be clearly labeled and separated from gameplay controls and official match information. The product owner must approve ad placement, formats, frequency, age/audience suitability, provider, consent/legal basis, data minimization, measurement, fraud controls, brand safety, user controls and fallback behavior.

Advertising must not:
- obstruct critical gameplay HUD, controls, accessibility features or match results;
- appear as fake system notices, reward claims or security warnings;
- manipulate competitive balance or provide purchasable gameplay advantage;
- expose personal data or private match/security information to advertisers;
- make a reward claim unless the reward is explicitly disclosed and fulfilled by its owning authority.

No ad provider, tracking SDK, personalized advertising, rewarded-ad diamond grant, impression target or revenue estimate is selected in this gate. Any rewarded ad requires a separate Wallet/Inventory source contract and anti-fraud review; do not credit diamonds by client callback or reuse TopUp/TournamentPrize as a substitute.

## 7. Event registration fees and paid competition gate

Previously discussed fee proposals (Reguler Rp5,000/player and Guild War Rp25,000/team) remain proposals only, not approved prices, not active and not a commitment. They must not appear as enabled checkout or be collected.

Before any paid registration:
- obtain legal advice for each target jurisdiction and event model, including contest/prize, consumer, age, tax, payment and any licensing requirements;
- review Google Play and other distribution/payment platform rules;
- define eligibility, age restrictions, refund/cancellation, withdrawal, disqualification, dispute and chargeback policies;
- identify merchant of record and responsible legal entity;
- approve payment method, fees, tax invoices/receipts, data handling and customer support;
- prove secure payment verification, idempotency, reconciliation, refund and fraud workflows in sandbox;
- publish rules before payment and provide accessible support/appeal route;
- secure owner approval and explicit release gate.

No paid entry, gambling mechanic, random paid prize, wagering, cash-out, betting, paid advantage or prize guarantee may be introduced by inference. Any such feature requires separate legal/product review and may remain prohibited.

## 8. Financial ledger and accounting separation

Proposed Finance ledger must be append-only, double-entry or otherwise formally reconciled, immutable in audit history, idempotent and permission-controlled. Every entry includes:
- unique transaction and idempotency keys;
- source category and source reference;
- event/season/sponsor/campaign reference where applicable;
- currency and integer minor-unit amount (never floating point);
- gross, fees, tax, net and settlement status as distinct fields;
- created/settled timestamps in UTC;
- initiating principal, approver and approval evidence;
- reversal/adjustment reference and reason;
- reconciliation batch and external provider reference, with secrets/token redacted.

Finance ledger and player Diamond Wallet are separate ledgers. A sponsor contribution is not player diamond credit. A prize pool cash balance is not an in-game diamond balance. Any diamond award still follows the owning Wallet source policy and Gate 1.5 verified award flow.

## 9. Revenue allocation and owner reporting

Any allocation between prize pool, operations, platform revenue, taxes, payment fees, sponsor deliverables and reserve must be defined in an approved event budget before public promotion. No revenue share, owner profit, sponsor ROI, prize percentage or operating margin is assumed or invented here.

Reports should show, where applicable:
- opening funded balance;
- confirmed funding by category;
- gross receipts;
- provider/payment fees;
- taxes/withholding as reviewed by qualified professionals;
- refunds, chargebacks and reversals;
- committed and paid prizes;
- sponsor deliverable status;
- approved operational expenses;
- closing reconciled balance and outstanding liabilities.

Reports should identify estimates separately from settled values. Public reports use aggregate figures and do not disclose player payment details, personal data, bank account data, sponsor confidential terms or security information. Internal audit access is role-scoped and logged.

## 10. Payment security, refunds and chargebacks

No payment is treated as confirmed from client UI, screenshot, receipt text or redirect alone. Provider verification must be server-side and idempotent. Pending purchases are not fulfilled. Duplicate provider transaction tokens are rejected. Refunds/chargebacks trigger provider reconciliation and approved compensating entries; never directly edit wallet balance or finance history.

For Google Play TopUp, existing Gate 1.4 policy remains: verify purchase token with Google server-side, fulfill only PURCHASED state, enforce globally unique token, process Real-time Developer Notifications as triggers for authoritative re-fetch, retry acknowledge/consume safely and reconcile voided/refunded purchases. This tournament finance gate does not replace Google Play Billing policy or allow external sponsor funds to masquerade as a Play purchase.

## 11. Payout and prize settlement controls

Payout workflow, if legally and operationally approved:
1. Tournament Authority commits final placement and eligibility snapshot.
2. Gate 5.5 integrity and Gate 5.4 dispute requirements are resolved.
3. Finance verifies cleared funding, budget availability and payout terms.
4. Independent approval confirms recipient identity and event eligibility under approved privacy/verification policy.
5. Payment provider executes payout through an authorized merchant/entity.
6. Provider result is reconciled; duplicate payout attempts are idempotently blocked.
7. Receipt, tax/accounting record and dispute route are stored with restricted access.

No organizer or referee may redirect a prize to a different account without a documented authorized process. A player public ID is not proof of payout identity. Support cannot promise payment dates or alter settlement.

## 12. Financial transparency and conflicts

Publish event-specific terms before registration, clearly distinguishing:
- guaranteed funded prize vs conditional sponsor-dependent prize;
- gross prize pool vs net distribution where fees/taxes apply;
- sponsor contribution vs advertising revenue vs entry fee;
- event prize vs in-game cosmetic/XP/diamond reward;
- confirmed settled amount vs estimate or outstanding amount.

Disclose material changes promptly with reason and revision history. Staff, organizers, judges, sponsors and participants must declare relevant conflicts. Independent review is required for related-party transactions, disputed payouts and high-risk adjustments. No staff member may initiate and solely approve the same payout or ledger correction.

## 13. Proposed API surface — not implemented

- GET /v1/admin/finance/events/{event_id}/funding-summary
- GET /v1/admin/finance/events/{event_id}/ledger
- POST /v1/admin/finance/sponsorships
- POST /v1/admin/finance/sponsorships/{sponsor_ref}/confirm-funding
- POST /v1/admin/finance/events/{event_id}/budget-revisions
- POST /v1/admin/finance/events/{event_id}/payouts
- POST /v1/admin/finance/payouts/{payout_ref}/approve
- GET /v1/admin/finance/reconciliation/{batch_ref}
- GET /v1/tournaments/{event_id}/financial-disclosure

All write operations require authenticated role, event scope, revision check, idempotency, separation of duties and immutable audit. Public disclosure endpoint returns only approved aggregate fields.

## 14. Acceptance criteria

1. Sponsorship, advertising, registration fees, prize funding, expenses and player wallet transactions are separate categories and ledgers.
2. No prize is advertised as guaranteed before required funding is confirmed and terms are published.
3. Sponsor cannot influence match outcomes, MVP, moderation, seeding or private player data access.
4. Ads are labeled, brand-safe, privacy-reviewed and cannot obstruct critical gameplay or impersonate official system notices.
5. Paid tournament registration remains disabled until legal, tax, platform, payment, support and owner approvals are recorded.
6. Proposed fee amounts remain non-active proposals; no checkout or collection is exposed.
7. All money amounts use currency and integer minor units with gross/fee/tax/net distinctions.
8. Provider payments are server-verified, idempotent, reconciled and auditable; pending payments are not fulfilled.
9. Refund/chargeback and payout correction use compensating records, never direct balance edits.
10. Player Diamond Wallet remains separate; all existing TopUp and tournament reward diamonds remain transferable with provenance audit.
11. Finance reporting separates settled facts from estimates and protects personal/confidential information.
12. Payout initiation and approval are separated; provider result and recipient eligibility are reconciled.
13. Public financial disclosure is versioned, aggregate and consistent with published event terms.
14. Sandbox tests cover duplicate payment, pending/failed/refunded/voided transaction, chargeback, sponsor partial funding, budget overrun, duplicate payout, reconciliation mismatch, unauthorized approval and audit integrity.
15. Release requires legal, platform, payment-provider, security, accounting/tax and owner sign-off.

## 15. Open decisions

Legal entity and jurisdiction, sponsor policy, ad provider/format, age/audience rules, consent and tracking, registration fees, merchant of record, currencies, tax treatment, payment provider, custody/escrow, refund policy, payout verification, budget allocation, revenue share, financial disclosure format, audit cadence, retention, staffing, fraud thresholds and operating costs remain open. No provider, price, percentage, date, fee, profit or legal conclusion is invented.

## 16. Implementation status

Documentation and governance contract only. No sponsorship contract, ad integration, paid registration, payment gateway, finance ledger, escrow/custody, payout provider, tax workflow, financial dashboard, settlement worker, production deployment, Unity compilation, Play Mode, APK or Android validation has been implemented or verified.


## Addendum — Monetization restrictions during launch Gate 5.14

Soft launch/beta does not authorize paid entry, prize payout, paid Tournament Pass, ads, sponsorship contracts or external payment workarounds. Gate 5.8 legal, Google Play, consumer protection, contest/sweepstakes/gambling, tax, refund, payout and privacy reviews remain required. Existing TopUp and tournament reward diamonds remain transferable with provenance audit; no new diamond source or source-based transfer restriction is introduced.


## Addendum — Financial sustainability Gate 5.16

No revenue, sponsor funding, prize pool, paid entry, ad income or diamond sale is assumed to fund operating costs. Paid commitments require explicit approval, legal/platform review where applicable, separate fiat records and cost limits. Existing TopUp and tournament reward diamonds remain transferable with provenance; no new diamond source is introduced.
