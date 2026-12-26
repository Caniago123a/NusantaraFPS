# Diamond Wallet UI Flow

Status: design specification only. This document does not implement a wallet backend, payment flow, or live diamond transfers.

## Goals

- Make a player's diamond balance and transaction history understandable.
- Keep TopUp and TournamentReward provenance visible and separate.
- Allow a player to transfer diamonds to another player only after the server confirms eligibility and the transfer.
- Never show a transfer as successful based only on a local button press.
- Keep ordinary matches from awarding diamonds.

## Wallet screen

The wallet screen should display:

1. Total available diamonds, calculated from the server-provided wallet snapshot.
2. Separate available balances for TopUp and TournamentReward.
3. A recent transaction list with date, operation, amount, source bucket, and status.
4. A Transfer action.
5. A clear notice: diamonds cannot be withdrawn or exchanged for cash.

The client must not calculate or persist authoritative balances. If wallet data cannot be loaded, show an unavailable/loading state rather than a guessed or cached spendable balance.

## Transfer flow

1. Player opens Transfer.
2. Player enters the recipient's public player ID and the amount.
3. Client validates only basic input formatting and positive amount.
4. Server looks up the recipient and checks account status, transfer limits, available balances, and applicable restrictions.
5. Before submission, show a confirmation screen with recipient identity, amount, and the bucket breakdown that will be debited.
6. Client sends one transfer request with an idempotency key.
7. Show Pending while awaiting the server response.
8. Show Success only after receiving a verified successful server response and refreshed wallet snapshot.
9. If the request times out, show Unknown/Pending and refresh transaction status. Do not blindly submit a new transfer.
10. If rejected, show the server's safe, user-readable reason and leave balances unchanged.

## Provenance rules

- TopUp and TournamentReward remain distinct ledger buckets.
- Both buckets may be transferable, according to the product rule confirmed by the project owner.
- A transfer preserves the original bucket provenance. TopUp diamonds remain TopUp after transfer; TournamentReward diamonds remain TournamentReward after transfer.
- The player selects the source bucket (TopUp or TournamentReward) before confirmation. The client sends that selection as a request, but the server independently validates it, checks the matching bucket balance, and reports the final debit breakdown. The client must never be trusted to edit balances or bypass server validation.
- A transfer is a movement between player accounts, not a cash-out or conversion.

## Confirmation and abuse prevention

- Display the recipient's public identity before final confirmation to reduce mistaken transfers.
- Require server-side authentication; derive the sender account from the authenticated session, never from a client-supplied sender ID.
- Enforce server-side per-account limits, cooldowns, fraud checks, and idempotency.
- Record both sides of every transfer in an append-only ledger.
- Provide a support/reference ID for failed, delayed, or disputed transfers.
- Do not expose private account information in recipient lookup responses.

## Error and loading states

The UI should distinguish:
- Loading wallet
- Wallet unavailable
- Invalid recipient or amount
- Confirmation required
- Transfer pending
- Transfer successful
- Transfer rejected
- Transfer status unknown; checking again

Never optimistically subtract or add spendable diamonds before server confirmation.

## Payment and release gates

- The proposed Rp5,000 = 50-diamond pack is a planning assumption, not a live product or Play Console configuration.
- Google Play Billing requirements and current Google Play policies must be reviewed before enabling top-ups.
- Tournament entry collection and diamond rewards require separate policy, legal, and operational review in Indonesia.
- Do not activate QRIS or other entry-fee collection until the payment flow and applicable requirements have been reviewed.
- No cash-out feature is included.

## Implementation boundary

This document is a UI and product specification. The following remain unimplemented until separately built and tested:

- Authenticated wallet API and production database
- Server-authoritative balance and ledger
- Recipient lookup and transfer endpoints
- Idempotency, rate limits, fraud checks, and support tooling
- Unity wallet screen and transfer UI
- Google Play Billing integration
- End-to-end tests and Android device testing
