# NusantaraFPS — Tournament Reward Verification & Diamond Distribution Gate 1.5

**Status: provider-neutral award verification and settlement design only.** No tournament service, award signer, wallet award endpoint, database procedure, operator console, or automated settlement has been implemented or tested.

## 1. Locked project rules

- Only a trusted Tournament service may issue a diamond award instruction.
- Only the Wallet service may credit the player's wallet and append the ledger.
- Award bucket is always canonical `tournament_reward` (legacy TournamentPrize).
- `top_up` and `tournament_reward` remain distinct provenance buckets; both are transferable between players.
- Transfer never changes the original bucket.
- Ordinary matches award no diamonds.
- Award amount, podium split, MVP reward, eligibility details, and dispute duration must be published and versioned before registration. No amount or duration is invented by this gate.
- Awards are not spendable until the Wallet transaction is committed and a receipt is returned.
- Paid entry fees previously recorded (Reguler Rp5.000/player and Guild War Rp25.000/team) are product proposals only, not enabled payment flows. Prize budget is operator-funded, not an assumed share of entry fees. Legal/platform review remains a release prerequisite.

## 2. Authority and service boundaries

**Match Authority**
- Supplies trusted finalized match results, locked roster snapshot, participant identities, match/ruleset versions and unique finalization IDs.
- Client-submitted kills, scores, winner, MVP, match duration or result are not authoritative.

**Tournament Service**
- Owns published tournament rules/prize policy, registration eligibility, roster lock, bracket, result aggregation, disputes, final placement, finalization, and award intent.
- Can issue award instructions only after the tournament is FINALIZED and applicable dispute period is complete.
- Cannot mutate wallet balances or create ledger rows.

**Identity Service**
- Resolves authenticated internal account references and service identities.
- Client-supplied player/account IDs cannot establish award ownership.

**Wallet Service**
- Authenticates Tournament service through the approved service-to-service identity mechanism.
- Verifies award instruction and policy constraints.
- Performs idempotent atomic credit into `tournament_reward` only.
- Returns a durable settlement receipt/status.

No service may bypass these boundaries by direct database access from Unity or tournament client code.

## 3. Award eligibility gate

Before an award is issued, Tournament service must verify:
1. Tournament exists and its rules/prize policy version was published before registration.
2. Tournament lifecycle is FINALIZED, not merely COMPLETED_PENDING_REVIEW, DISPUTED, CANCELLED or SETTLEMENT_PENDING.
3. Roster is locked and award recipient was an eligible participant in the relevant locked snapshot.
4. Required match results came from Match Authority, match finalization IDs are unique, and ruleset/round/bracket revisions match.
5. Placement/MVP is derived from published deterministic rules and verified finalized data; no client or free-form admin selection.
6. Dispute window has ended according to the published UTC policy and no unresolved dispute blocks the award.
7. Required review/approval is complete; high-impact corrections use separation of duties.
8. Award amount is a positive integer from the exact published prize policy version; no client amount or post-result discretionary amount.
9. Unique award identity is generated for this tournament, finalization revision, recipient and award type.
10. Recipient internal account mapping is resolved from trusted registration/identity records, not a client request.

If any condition is unresolved, hold the award in a non-spendable state and route to review. Do not guess or partially settle disputed results.

## 4. Award instruction contract

Tournament service sends a server-to-server instruction with:
- `awardId`: globally unique immutable award identifier;
- `idempotencyKey`: stable retry key for this award operation;
- `tournamentId`;
- `finalizationId` and immutable finalization/revision reference;
- `recipientAccountRef`: internal server-resolved account reference;
- `awardType`: published placement/MVP category;
- `amount`: positive integer diamond amount from published policy;
- `bucket`: must equal `tournament_reward`;
- `prizePolicyVersion`;
- `approval/evidence reference` as opaque audit reference;
- `issuedAtUtc` and schema version.

Transport must use authenticated service identity and integrity protection according to the selected backend platform. Do not invent HMAC/signature algorithms or key rotation details before choosing the platform. The receiving Wallet service independently validates caller identity, payload schema, tournament/award constraints and replay protection. A client must never be able to call this privileged route.

## 5. Wallet award processing

1. Authenticate Tournament service; reject user sessions and untrusted service identities.
2. Validate award ID, idempotency key, tournament/finalization reference, recipient, amount, bucket, policy version and award type.
3. Verify the tournament finalization/approval evidence through a trusted service contract or independently verifiable signed reference; do not trust a bare client assertion.
4. Check award ID uniqueness and same-payload idempotency. Same award/key and same canonical payload returns original settlement receipt. Same key with different payload conflicts.
5. In one database transaction create the award inbox/claim record, economy transaction envelope, one `tournament_reward` credit ledger entry, balance projection update, posted state and outbox event.
6. Commit once. If any step fails, roll back all economic writes.
7. Return a durable settlement receipt only after commit.
8. Tournament service marks that award SETTLED only after validating the Wallet receipt. If the response is lost, retry with the same award ID/key/payload or query status.
9. Reconcile tournament award list against Wallet settlement receipts; any missing/extra/mismatched amount is an exception, never silently corrected.

Tournament service cannot select `top_up`, Purchased, or any other bucket. It cannot directly edit balances or ledger history.

## 6. State model and retries

Suggested award lifecycle:
- `ELIGIBLE`: criteria met, awaiting award instruction/approval.
- `HELD_DISPUTE`: unresolved dispute or review.
- `ISSUED`: immutable award instruction sent.
- `SETTLEMENT_PENDING`: wallet response unknown or retrying.
- `SETTLED`: wallet receipt verified.
- `REJECTED`: wallet rejected instruction; reason safely recorded.
- `REVERSED`: separate compensating transaction confirmed, never deletion.

Transitions require server actor/service, policy version, UTC timestamp, reason and idempotency. A timeout is unknown, not failure; retries reuse the same award ID and idempotency key. Outbox/inbox delivery is at-least-once and consumers deduplicate. Never issue a new award ID just because a response was lost.

## 7. Corrections, disputes and reversals

- A dispute opened before award issuance blocks the affected award.
- A dispute after settlement triggers a review case; it does not authorize direct wallet editing.
- Corrected match results create a new correction event/revision linked to the original finalization. Preserve the original result, bracket, placement and award instruction.
- If a previously settled award must be corrected, create a separate compensating award/reversal instruction with dual approval and evidence.
- Do not delete or mutate posted ledger rows.
- Do not silently debit unrelated balances or create negative wallet balances.
- Treatment where a prize has already been transferred or spent must follow a published, legally reviewed recovery policy; no automatic recipient clawback is assumed.
- Provide notification and appeal path for affected participants; do not expose confidential evidence or another player's private wallet details.

## 8. Placement, podium and MVP safeguards

- Podium awards for first, second and third place use only the published tournament prize schedule.
- MVP is awarded only if objective criteria and tie-breakers were published before registration and sufficient trusted match data exists.
- If criteria are missing, ambiguous, or disputed, do not create an MVP award.
- Do not hardcode prize amounts or create arbitrary operator-side bonus amounts after tournament completion.
- A finalization revision may produce only the award set defined by the corresponding published policy; unique constraints prevent duplicate award type/recipient/finalization combinations as appropriate.
- If a correction changes placement, freeze affected unsettled awards and use audited reversal/reissue workflow for settled awards.

## 9. Reconciliation and operational controls

- Reconcile every FINALIZED tournament's expected award set with issued award instructions and Wallet receipts.
- Check missing awards, duplicate award IDs, mismatched recipient, amount, bucket, policy version, stale pending states, rejected awards, and reversals.
- Monitor repeated award retries, invalid service authentication, replay conflicts, unusual award volume and operator overrides.
- Separate tournament operator, result reviewer, dispute reviewer, prize approver and wallet operations roles.
- Sensitive manual award/reversal requires step-up authentication, reason, evidence, and dual approval.
- Wallet ledger and award evidence are append-only/audited; support staff cannot edit balances directly.
- Protect service credentials and award evidence; redact secrets and private account data from logs.
- Backups, restore, reconciliation drills, retention and incident response are launch requirements.

## 10. Acceptance tests — NOT RUN

- [ ] Non-final, cancelled, disputed or still-in-review tournament cannot issue a spendable award.
- [ ] Award requires trusted finalized Match Authority records and matching locked roster/ruleset revisions.
- [ ] Client-submitted placement, MVP, amount, recipient or winner is ignored/rejected.
- [ ] Recipient is resolved from trusted tournament registration/internal account mapping.
- [ ] Wrong service identity, invalid integrity proof, stale policy version, wrong bucket or tampered amount is rejected.
- [ ] Award bucket is always `tournament_reward`; no tournament instruction can credit `top_up`.
- [ ] Duplicate award ID, concurrent delivery and retry after lost response create one credit only.
- [ ] Same idempotency key with changed payload conflicts.
- [ ] DB failure injection leaves no partial award inbox, ledger, projection or posted state.
- [ ] Wallet receipt is emitted only after commit and Tournament marks SETTLED only after receipt validation.
- [ ] Outbox/inbox replay cannot repeat downstream effects.
- [ ] Dispute holds award; correction preserves original records and creates audited revision.
- [ ] Reversal is compensating ledger activity and never edits/deletes original posting.
- [ ] Already transferred/spent prize follows approved recovery policy; no silent negative balance or unrelated recipient debit.
- [ ] Expected awards reconcile exactly to Wallet receipts.
- [ ] Ordinary match cannot generate diamond award.
- [ ] MVP award is impossible without published objective criteria and trusted sufficient data.
- [ ] Role separation, dual approval, audit, privacy and service credential handling pass review.
- [ ] Outage or lost response leaves award pending/retryable, never fabricated as settled.
- [ ] No paid entry/payment or real-money prize is enabled before legal/platform review.

## 11. Open decisions

- Tournament service provider and service-to-service authentication mechanism.
- Exact award ID format, evidence schema and signing/integrity profile.
- Prize amounts/splits and MVP policy.
- Dispute period and appeal timelines.
- Recipient notification and privacy policy.
- Reversal/recovery rules if prize diamonds are transferred or spent.
- Award retention, reconciliation frequency and support operations.
- Whether any paid tournament model is permitted after legal/platform review.

No amount, threshold, timeline, or provider is invented by this gate.

## 12. Verified status

- [x] Gate 0.8 match integrity, Gate 0.9 tournament integrity, Gate 1.2 transaction engine and Gate 1.4 wallet credit boundaries reviewed.
- [x] Award eligibility, trusted instruction, atomic credit, idempotency, dispute/reversal and reconciliation design documented.
- [x] Master Bible and acceptance checklist updated.
- [ ] Tournament award signer/service authentication implemented — not done.
- [ ] Wallet award endpoint/inbox and database constraints implemented — not done.
- [ ] Tournament-to-wallet integration/outbox worker implemented — not done.
- [ ] Prize/MVP amounts, dispute duration and recovery policy approved — not done.
- [ ] Synthetic replay/concurrency/dispute/outage/reconciliation tests run — not run.
- [ ] Unity compile, Play Mode, Android build/device tests — not run.
- [ ] Live tournament and prize settlement — not done.

**Gate 1.5 is a tournament award verification and distribution design contract only. No live tournament reward is being issued.**


## Addendum — Customer Support tournament dispute boundary Gate 3.8

Support hanya membuat/mengarahkan dispute case; Tournament Authority dan Match Authority tetap memverifikasi roster, trusted result, finalization dan award eligibility. Support tidak dapat mengubah bracket, menyatakan pemenang atau menerbitkan diamond manual. Wallet tetap satu-satunya authority credit/reversal melalui ledger idempotent dan audited. Lihat `Docs/PLAYER_SUPPORT_CUSTOMER_SERVICE_ACCOUNT_APPEALS_DISPUTE_RESOLUTION_GATE_3_8.md`. Tidak ada tournament support runtime.


## Addendum — Ranked and tournament reward source separation Gate 4.7

Tournament Authority tetap memproses tournament awards dari finalized tournament lifecycle; Ranked Season reward adalah program/source terpisah. Jangan gunakan TournamentPrize sebagai source untuk Ranked rewards atau sebaliknya. Wallet tetap satu-satunya authority diamond credit/reversal. Semua diamond TopUp dan tournament reward yang sudah ada tetap transferable dengan provenance audit. Ranked diamond source memerlukan persetujuan khusus sebelum ada credit. Lihat `Docs/RANKED_SEASON_COMPETITIVE_MILESTONE_REWARDS_DISTRIBUTION_INTEGRITY_GATE_4_7.md`. Tidak ada settlement runtime.


## Addendum — Ranked qualification versus tournament award lifecycle Gate 5.0

Ranked qualification and seeding are admission/placement inputs only; they do not authorize a tournament prize. Tournament awards remain payable only after Tournament Authority FINALIZED lifecycle and Wallet validation under this gate. Gate 5.0 does not permit client/operator direct balance changes, nor reuse of tournament_reward for Ranked Season rewards. No live qualification or settlement service is implemented.


## Addendum — Registration and check-in do not authorize awards Gate 5.1

Registration, captain assignment, roster lock and check-in are not tournament prize eligibility or wallet credit. Tournament awards still require trusted Match Authority results, Tournament Authority FINALIZED lifecycle and Wallet atomic ledger settlement under Gate 1.5. No manual support/captain reward grant is allowed. See `Docs/TOURNAMENT_REGISTRATION_TEAM_GUILD_ROSTER_CAPTAIN_AUTHORITY_CHECKIN_GATE_5_1.md`.


## Addendum — Tournament match completion before award settlement Gate 5.2

Gate 5.2 schedule, lobby readiness and match completion are not prize authorization. Tournament Authority advances only after Match Authority trusted finalization and the tournament reaches the required FINALIZED lifecycle under Gate 1.5. Disputed, void, incomplete or invalid match cannot create award credit. Wallet remains sole ledger authority.


## Addendum — Admin access cannot settle rewards Gate 5.4

Tournament organizer, referee, support and admin dashboard cannot credit/debit Wallet or grant items/XP directly. Award eligibility and finalization follow Gate 1.5; Wallet remains sole diamond ledger authority. Corrections use audited compensating entries through the owning service. All TopUp and tournament reward diamonds remain transferable with provenance audit.


## Addendum — Tournament fraud and award integrity Gate 5.5

Tournament fraud signals may trigger review or a policy-authorized hold, but never direct balance edits. Gate 1.5 award eligibility and Wallet idempotent ledger issuance remain mandatory. All TopUp and tournament reward diamonds remain transferable with provenance audit. Mission/Achievement/Ranked reward sources remain blocked until explicit Wallet approval; no surrogate source is permitted.


## Addendum — Championship reward handoff Gate 5.6

Championship/MVP presentation is not proof of reward fulfillment. Cosmetic/title/trophy grants remain Inventory/Achievement-owned, XP remains Progression-owned, and tournament diamond awards remain Gate 1.5 Wallet-owned and idempotent. No new diamond source or transfer restriction is introduced; TopUp and tournament reward diamonds remain transferable with provenance audit.


## Addendum — Tournament Series and annual award Wallet boundary Gate 5.7

Tournament Series/annual award eligibility does not itself authorize diamond credit. Diamond tournament prizes continue through Gate 1.5 Tournament Authority-to-Wallet verification, idempotency and ledger provenance. Gate 5.7 creates no new bucket/source; all existing TopUp and tournament reward diamonds remain transferable. Mission/Achievement/Ranked diamond sources remain blocked pending explicit Wallet approval.


## Addendum — Prize pool and Wallet separation Gate 5.8

Cash prize funding, sponsor contributions, advertising revenue and event fees are separate from the in-game Diamond Wallet. Tournament diamond awards still require Gate 1.5 verified Tournament Authority instructions and Wallet idempotent ledger credit. No finance ledger entry can directly change player diamonds. Existing TopUp and tournament reward diamond transferability remains unchanged.


## Addendum — Tournament reward and wallet QA Gate 5.13

QA fixtures must be isolated synthetic ledger data. Verify only finalized eligible tournament outcomes can trigger the Gate 1.5 reward path; duplicate delivery/retry cannot duplicate credit; correction uses audited compensating entries; no direct balance edits. All TopUp and tournament reward diamonds remain transferable with source provenance audit. Staging must never credit production wallets or use real payment credentials. No Wallet settlement test or production certification is claimed.


## Addendum — Finalization snapshot, recipient integrity & settlement reconciliation (Section 117)

See `Docs/TOURNAMENT_AWARD_FINALIZATION_RECIPIENT_RECONCILIATION_AUDIT_SECTION_117.md` and `Docs/TOURNAMENT_AWARD_SETTLEMENT_ACCEPTANCE_MATRIX_SECTION_117.md`.

- Freeze an immutable finalization snapshot and award manifest revision referencing published prize policy, locked roster, trusted Match Authority finalization IDs, placement/MVP evidence and completed dispute/appeal dispositions. Corrections create linked revisions; never overwrite original evidence.
- Resolve recipients only from the locked roster and trusted Identity mapping. Client, captain, admin UI, public Player ID, display name, notification, screenshot or account relink cannot redirect an award. Team award split must be published before registration; undefined split holds the award.
- Validate manifest completeness and uniqueness before settlement. Every logical award must map to one unique award ID and exactly one policy-authorized recipient/amount/type.
- Wallet alone atomically posts one `tournament_reward` ledger credit. Tournament marks SETTLED only after validating the durable Wallet receipt. Timeout remains unknown/pending and retries reuse the exact award ID and payload.
- Reconciliation compares expected manifest, issued instructions, Wallet receipts and ledger postings. It detects missing/extra/duplicate/mismatched/orphan entries but never silently edits balances or ledger history.
- Disputes hold affected unsettled awards. Corrections/reversals use linked, approved compensating entries. Already transferred/spent prizes remain subject to a separately approved recovery policy; no silent innocent-recipient clawback.
- Notifications are advisory and follow confirmed Wallet settlement; they cannot create or prove a reward.
- No new source or restriction: TopUp and TournamentReward remain transferable with provenance retained; ordinary matches award no diamonds.
- This addendum is documentation only. No tournament/wallet backend, database, admin console, automated settlement, Unity build or live test is implemented.
