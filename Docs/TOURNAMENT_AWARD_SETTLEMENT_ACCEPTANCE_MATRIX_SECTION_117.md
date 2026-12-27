# NusantaraFPS — Tournament Award Settlement Acceptance Matrix (Section 117)

**Status:** Specification only — all cases NOT RUN.

| Area | Required evidence | Result |
|---|---|---|
| Finalization | Published policy + locked roster + trusted Match Authority finalization + completed dispute window | NOT RUN |
| Recipient | Identity mapping resolves recipient from locked roster, not client/captain/admin input | NOT RUN |
| Award manifest | Exact expected award set, unique award IDs/logical keys, immutable revision | NOT RUN |
| Team split | Allocation matches published pre-registration policy; missing policy blocks settlement | NOT RUN |
| Wallet credit | Wallet-only atomic TournamentReward ledger credit | NOT RUN |
| Idempotency | Duplicate/concurrent/replayed request yields one credit and original receipt | NOT RUN |
| Timeout | Unknown state retries same award ID and payload; no new award ID | NOT RUN |
| Failure injection | No partial ledger/projection/posted state on rollback | NOT RUN |
| Receipt | Tournament SETTLED only after matching durable Wallet receipt | NOT RUN |
| Notification | Notification follows receipt; notification cannot grant diamonds | NOT RUN |
| Reconciliation | Detect missing/extra/duplicate/mismatch/orphan without auto-editing balances | NOT RUN |
| Dispute/correction | Hold affected unsettled awards; correction/reversal is linked and append-only | NOT RUN |
| Transfer provenance | TournamentReward remains transferable and bucket unchanged after transfer | NOT RUN |
| Privacy/operations | Role separation, dual approval, audit, secret redaction, backup/restore | NOT RUN |

## Required synthetic scenarios

1. Two concurrent deliveries for one award ID.
2. Wallet commits but response is lost; Tournament retries exact same request.
3. Tournament marks settlement only after receipt validation.
4. Client submits fake winner/recipient/amount and forged result screenshot.
5. Roster changed after lock or account identity relinked before settlement.
6. Team prize split missing or changed after registration.
7. Dispute opened before award issuance.
8. Correction after settlement where recipient already transferred/spent reward.
9. Notification duplicated or delayed after Wallet settlement.
10. Reconciliation discovers ledger credit without matching valid manifest.

All scenarios require an isolated staging backend, synthetic accounts, deterministic failure injection and test ledger. No live players, real-money payments, production wallet, or production credentials.
