# Diamond wallet backend security test plan

**Status:** test specification only. These tests have not been run because no wallet API or database deployment exists.

Run these tests against a disposable staging database and test accounts before enabling any wallet feature.

## Authentication and identity

- [ ] No token: GET wallet and POST transfer return 401.
- [ ] Expired, malformed, wrong-issuer, wrong-audience, or invalid-signature token is rejected.
- [ ] Player A cannot read Player B's wallet by changing a request parameter or header.
- [ ] Player A cannot debit Player B by submitting a forged sender ID. The API must not accept sender identity from the client.
- [ ] A revoked, banned, or transfer-restricted account is denied according to policy.
- [ ] Credentials and tokens are never written to application logs.

## Transfer correctness

- [ ] Valid transfer debits and credits exactly the same amount and source bucket.
- [ ] TopUp remains TopUp; TournamentReward remains TournamentReward.
- [ ] Zero, negative, fractional, malformed, and out-of-range amounts are rejected.
- [ ] Self-transfer and unknown/unavailable recipients are rejected.
- [ ] Insufficient balance leaves both balances and ledger unchanged.
- [ ] Any database failure before commit leaves no partial debit, credit, transfer row, or ledger entry.
- [ ] A successful transfer creates exactly one transfer record and exactly two ledger entries.
- [ ] Ledger entries cannot be edited or deleted by the normal application role.

## Idempotency and concurrency

- [ ] Replaying the same request ID, authenticated sender, and identical payload does not apply a second transfer.
- [ ] Reusing a request ID with a different recipient, bucket, amount, or sender is rejected.
- [ ] A client timeout after commit can safely retry the exact same request ID and payload.
- [ ] Two simultaneous transfers cannot spend the same funds twice.
- [ ] Concurrent transfers lock balance rows in deterministic order and have a bounded deadlock retry policy at the server transaction boundary.
- [ ] Balance and revision values remain correct after concurrent transfers.

## Abuse and operational controls

- [ ] Per-account and per-recipient rate limits are enforced server-side.
- [ ] Daily limits, cooldowns, account-age rules, and account restrictions are enforced server-side.
- [ ] Repeated failed attempts and suspicious transfer patterns create security events without leaking private data.
- [ ] Database backups can be restored and balances reconciled against the ledger.
- [ ] Monitoring alerts on failed transactions, unusual transfer volume, and ledger/balance inconsistencies.
- [ ] Administrative adjustments require a separate privileged workflow, reason, actor identity, and audit trail.

## Release gates

Do not enable real purchases, tournament prizes, or player-to-player transfers until:
1. A hosting provider and authentication verification method have been selected.
2. The API and SQL migration have been implemented and independently reviewed.
3. All critical tests above pass in staging, including concurrency and failure injection.
4. Account recovery, refund/chargeback, fraud, support, privacy, and incident procedures are documented.
5. Google Play policy and applicable Indonesian legal/payment requirements have been reviewed.

A passing client-side Unity test is not evidence that the server is secure.
