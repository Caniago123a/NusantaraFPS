# NusantaraFPS — Section 122 Match History API, Privacy & Pagination Acceptance Matrix

All cases are release requirements. **NOT RUN** means no execution is claimed. These tests require the approved backend/API and separate test accounts.

| ID | Area | Scenario | Expected result | Status |
|---|---|---|---|---|
| 122-01 | Authentication | Match-history read has no valid Nusantara game session | Reject; no private data returned | NOT RUN |
| 122-02 | Credential boundary | Client sends provider token instead of game-session credential | Reject protected read | NOT RUN |
| 122-03 | Ownership | Client supplies another account's internal/public ID | Ignore/reject; owner derived from verified session | NOT RUN |
| 122-04 | Cross-account | Account A requests private history belonging to B | Deny without leaking private existence/details | NOT RUN |
| 122-05 | Public scope | Public player reference is used to request private history | Reference does not grant private access | NOT RUN |
| 122-06 | Roster | Same-match participant requests another participant's private fields | Return only fields explicitly approved for audience | NOT RUN |
| 122-07 | Provenance | History row lacks trusted finalized result provenance | Quarantine/reconcile; do not present as verified | NOT RUN |
| 122-08 | Forgery | Client submits winner, score, K/D/A or duration | No history mutation; ignore/reject claims | NOT RUN |
| 122-09 | Idempotency | Same finalized result is ingested repeatedly | One logical history association per participant | NOT RUN |
| 122-10 | Cursor auth | Continuation request omits/uses invalid session | Reject even when cursor is valid | NOT RUN |
| 122-11 | Cursor owner | Account A reuses a cursor issued to account B | Reject; no cross-account data | NOT RUN |
| 122-12 | Cursor tamper | Cursor bytes/value are modified | Safe rejection; no cursor internals leaked | NOT RUN |
| 122-13 | Cursor query | Cursor reused with different filter/scope/order/page limit | Reject as query-context mismatch | NOT RUN |
| 122-14 | Cursor expiry | Expired cursor is submitted | Documented safe expiry/restart behavior | NOT RUN |
| 122-15 | Cursor replay | Cursor is replayed under incompatible session/snapshot | Reject or handle only as explicitly approved | NOT RUN |
| 122-16 | Page bounds | Client requests unbounded or excessive page size | Server enforces approved bounded maximum | NOT RUN |
| 122-17 | Ordering | Multiple results share the same primary sort timestamp | Stable approved tie-break ordering | NOT RUN |
| 122-18 | Consistency | New finalized results arrive during pagination | Behavior matches documented snapshot/best-effort model | NOT RUN |
| 122-19 | Duplicates | Same row appears across pages where contract forbids it | Server prevents or reports/reconciles violation | NOT RUN |
| 122-20 | Missing rows | Concurrent changes cause traversal gaps | Behavior matches documented consistency model | NOT RUN |
| 122-21 | Account switch | Old account response arrives after switch | Stale private data never appears in new account view | NOT RUN |
| 122-22 | Logout | Old cursor is used after logout/revocation | Reject under current session state | NOT RUN |
| 122-23 | Cache | App changes account while private history is cached | Prior account pages cleared/isolated | NOT RUN |
| 122-24 | Errors | 401/403/404/429/5xx occurs | Not shown as successful empty history; safe handling | NOT RUN |
| 122-25 | Retry | Read times out and is retried | Bounded safe retry; no duplicate or cursor fabrication | NOT RUN |
| 122-26 | Privacy | DTO/log is inspected for sensitive fields | No internal account ID, provider subject, token or private fields | NOT RUN |
| 122-27 | Enumeration | Caller probes arbitrary account/history references | No sensitive existence disclosure | NOT RUN |
| 122-28 | Rate control | Client repeatedly pages/queries history | Approved server rate controls enforced | NOT RUN |
| 122-29 | Economy | History is read or paged | No wallet mutation; ordinary matches award no diamonds | NOT RUN |
| 122-30 | Reconciliation | Finalized result exists but history association is missing/duplicated | Detect and reconcile idempotently from trusted source | NOT RUN |
| 122-31 | Public visibility | Unapproved public-history request is attempted | No public access until policy and allowlist are approved | NOT RUN |
| 122-32 | Android | Account switch, offline retry and cursor expiry on Android | UI remains account-isolated and follows API contract | NOT RUN |

## Evidence required

- API contract and approved private/public field allowlists.
- Cross-account authorization and session-revocation test reports.
- Cursor tampering, wrong-owner, wrong-query, expiry and replay reports.
- Page-bound, stable-ordering and snapshot/best-effort consistency evidence.
- Account-switch, cache-clearing and stale-response Android test evidence.
- Privacy/log inspection and rate-limit reports.
- Reconciliation proof linking history rows to Section 121 finalized results.

A local UI list, client-side cursor check or profile/leaderboard test does not prove private match-history authorization or backend pagination security.
