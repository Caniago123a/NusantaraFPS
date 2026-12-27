# NusantaraFPS — Google Play TopUp Security Test Plan (Section 116)

**Status:** Test specification only — NOT RUN.

## Purchase verification
- [ ] Valid `PURCHASED` token for configured package/product grants exactly the server-catalog diamond quantity to the authenticated Nusantara account.
- [ ] `PENDING` token grants zero diamonds and remains pending until Google confirms `PURCHASED`.
- [ ] Canceled, invalid, expired where applicable, refunded, revoked, wrong-package, wrong-product, or mismatched-quantity purchase grants zero diamonds.
- [ ] Screenshot, Order ID alone, local success flag, modified client response, or forged callback cannot grant diamonds.
- [ ] Client-supplied price, currency, bonus, and diamond amount are ignored.
- [ ] Purchase account attribution must match authenticated account; a token cannot be claimed by a different Nusantara account.

## Replay and transaction integrity
- [ ] Repeated token submissions and duplicate client callbacks credit exactly once.
- [ ] Concurrent duplicate verification cannot create duplicate ledger credits.
- [ ] Failure injected between purchase record and ledger posting leaves no partial entitlement.
- [ ] Failure after ledger commit but before consume/acknowledgment is recoverable and idempotent.
- [ ] Duplicate, delayed, and out-of-order RTDN messages trigger safe reconciliation, never duplicate grants.
- [ ] Token uniqueness is enforced in persistent storage; Order ID is not used as the unique purchase key.

## Wallet provenance and transfer
- [ ] Valid TopUp grant posts only to the TopUp bucket.
- [ ] TopUp diamonds remain transferable after grant.
- [ ] Transfer does not rewrite TopUp provenance into TournamentReward.
- [ ] TournamentReward remains transferable and is not frozen by a TopUp refund event without approved policy.
- [ ] Refund/revocation is recorded as a separate immutable event linked to the original purchase and ledger postings.
- [ ] No cash-out or external redemption path is exposed.

## Secret, environment and policy
- [ ] Google service-account credentials are absent from APK, Unity assets, and source repository.
- [ ] Purchase tokens and Authorization headers are redacted from logs and crash/analytics events.
- [ ] Test purchase tokens and products cannot credit production wallet.
- [ ] Price/currency displayed to the user matches current Play product details and checkout.
- [ ] User-facing terms accurately describe diamond quantity, bonus, transferability, and refund/dispute terms.
- [ ] Google Play policy and Indonesian legal review completed before production release.

## Required staging setup

Requires Play Console license testers/test products, isolated backend credentials, Google Developer API access, a disposable wallet database, deterministic failure injection, and RTDN test delivery. No tests in this document have been executed.
