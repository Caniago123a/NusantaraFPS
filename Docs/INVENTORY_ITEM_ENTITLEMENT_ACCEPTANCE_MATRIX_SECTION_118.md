# NusantaraFPS — Inventory Ownership & Item Entitlement Acceptance Matrix (Section 118)

**Status:** Test specification only — all cases NOT RUN.

| Security area | Expected outcome | Status |
|---|---|---|
| Account isolation | Account A cannot access or mutate Account B inventory | NOT RUN |
| Session boundary | Protected inventory API requires Nusantara game session | NOT RUN |
| Stale response | Old account response cannot repaint new account state | NOT RUN |
| Purchase ownership | Owner derives from authenticated session, never client body | NOT RUN |
| Purchase idempotency | Duplicate retry returns original result; changed payload conflicts | NOT RUN |
| Atomic grant | Diamond debit and permanent grant commit/rollback together | NOT RUN |
| Trial entitlement | Trial never becomes permanent; expiry uses server time | NOT RUN |
| ID separation | Cosmetic asset ID cannot stand in for store item ID | NOT RUN |
| Equip validation | Server checks ownership, type, category, availability and expiry | NOT RUN |
| Match lock | Loadout snapshot immutable for current match and reconnect | NOT RUN |
| Cosmetic fairness | Skin/emote/banner cannot alter gameplay stats | NOT RUN |
| Attribute fairness | Server catalog only; max 5% per attribute per item | NOT RUN |
| Item transfer | Store items not transferable absent new approved rule | NOT RUN |
| Diamond distinction | Both diamond buckets remain transferable; no item ownership transfer | NOT RUN |
| Admin safety | No direct staff ownership/balance edits; audited correction only | NOT RUN |
| Privacy | Private inventory is owner-only | NOT RUN |
| Reconciliation | Detect orphan/duplicate/mismatch/expiry drift without auto-mutation | NOT RUN |

## Failure-injection scenarios

1. Two simultaneous purchase requests for the same account/item.
2. Same idempotency key retried with a different item ID.
3. Wallet debit succeeds but ownership write fails; entire transaction must roll back.
4. Ownership write response is lost; exact retry must not duplicate ownership.
5. Client changes account ID, cosmetic asset ID, price, bonus or ownership flags.
6. Device clock moves backward/forward while trial entitlement expires.
7. Player reconnects or respawns after trial expiry and match snapshot lock.
8. Account switches while inventory response is in flight.
9. Catalog item becomes unavailable after purchase but permanent grant history remains auditable.
10. Staff/support attempts direct ownership grant or removal without approved workflow.

Requires isolated staging identity, store, wallet, inventory, match services and synthetic accounts. No production account, live purchase or real wallet is to be used.
