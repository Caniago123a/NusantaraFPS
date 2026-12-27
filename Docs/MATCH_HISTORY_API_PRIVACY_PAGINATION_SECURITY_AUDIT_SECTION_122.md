# NusantaraFPS — Match History API, Privacy & Pagination Security Audit (Section 122)

Date: 2026-12-27
Repository: Caniago123a/NusantaraFPS
Branch: feature/faksi-skenario-nusantara

## Scope and evidence

This documentation audit extends Sections 111–114 and 121. It reviews the existing API contract in `Docs/PLAYER_PROFILE_API.md` and the result-finalization trust boundary.

The current API draft defines:
- Authenticated `GET /v1/me/profile-summary`, scoped to the verified Nusantara game session.
- Season leaderboard pagination using an opaque backend cursor, with bounded page size, cursor integrity and consistency requirements from Section 111.
- Public-safe leaderboard references and privacy exclusions.
- No arbitrary private-profile lookup.

**No match-history endpoint or match-history pagination contract currently exists in the inspected API draft.** This audit does not invent one or imply that history is deployed.

## Required match-history authorization boundary

1. Any future private match-history read must authenticate using a valid Nusantara-issued game-session credential. Provider proof/token remains exchange-only.
2. The server derives the canonical owner from the verified session. It must not accept client-supplied internal account IDs, public Player IDs, display names or roster claims as proof of ownership.
3. Private history is limited to the authenticated account's participant records from trusted finalized match results. The result provenance and participant association must satisfy Section 121.
4. A public/party/team history feature is not authorized by the current self-profile contract. It requires a separately approved visibility policy and an explicit allowlisted public read model before implementation.
5. A public-safe player reference is a display/lookup reference only; it is not a credential and does not grant access to private history.
6. Cross-account linking, recovery, relogin or account switching cannot transfer or expose match history. Linking conflicts must not merge histories or change their owner.
7. Restricted, deleted, unavailable or otherwise ineligible account behavior must follow a separately approved account lifecycle/privacy contract; this audit does not invent retention or deletion semantics.

## Data minimization and privacy

- Return only fields approved for the requesting audience and necessary for the history UI.
- Never expose internal `game_account_id`, provider subject, provider proof, game-session credential, Authorization header, email, device identifiers, IP address, wallet data, support notes or private moderation data.
- Do not expose another participant's private profile or private account attributes merely because that participant appeared in the same match.
- Public-safe match summaries, if approved later, must use an explicit allowlist and must not inherit private history fields by default.
- Error messages and logs must not reveal whether an arbitrary private account or history record exists where that would create an enumeration risk.
- Log safe correlation references and authorization outcomes, not credentials or private identity payloads.

## Pagination security requirements

Existing Section 111 leaderboard cursor rules remain in force. Any future match-history pagination contract must additionally:
- Require authentication and owner authorization on every page request; a cursor never replaces or bypasses session authentication.
- Bind the cursor server-side to the authenticated canonical owner/access context, requested history scope, effective page limit, approved filters, ordering policy and consistency snapshot/version where applicable.
- Protect cursor integrity and reject malformed, altered, expired, wrong-owner, wrong-filter, wrong-limit, wrong-sort or incompatible-snapshot cursors with safe documented errors.
- Treat cursor contents as opaque. The client preserves the returned value unchanged and never parses, edits, fabricates or uses it as an authorization credential.
- Enforce a bounded page size server-side. A client-provided limit is a request, not authority; no unbounded history response is allowed.
- Define a stable deterministic ordering before implementation. Timestamp-only ordering may be ambiguous for equal timestamps; the server must approve a deterministic tie-break key without exposing internal database identifiers.
- Explicitly choose snapshot-consistent or documented best-effort pagination. Do not claim a stable snapshot unless the backend actually binds and serves one.
- Define duplicate/missing-row behavior across pages under the chosen consistency model. Server-side guarantees cannot be replaced by client-side deduplication.
- Define cursor lifetime, traversal/rate limits, expiry and snapshot-unavailable behavior before release. Numeric values and error codes remain unapproved.
- Recheck current session/account authorization on every continuation request; account switch, logout or session revocation must prevent old cursors from authorizing new-account reads.

## Client isolation and failure handling

- Scope every in-flight history request and cached page to the authenticated principal and query context.
- On logout or confirmed account switch, cancel/supersede prior requests and clear previous-account private history snapshots. Late responses from the old principal must never populate the new account view.
- Network timeout, empty page, 401/403, 404, 429 or 5xx must not be misrepresented as an empty successful history.
- Retry only safe reads under bounded retry/backoff and the approved session lifecycle. Never substitute a provider token for the game-session credential.
- Preserve the server-issued cursor exactly. Do not advance using a guessed cursor or silently repair conflicting authoritative pages.
- Client duplicate detection may report diagnostics, but it cannot rewrite match outcomes, participant statistics or server ordering.

## Integration with finalized match records

- History rows are read models derived only from immutable trusted finalized results under Section 121.
- The server must enforce one logical participant-history association per finalized match and canonical account, with idempotent ingestion and reconciliation.
- Client-supplied score, winner, K/D/A, duration, roster, result ID or timestamps cannot create or edit a history row.
- Missing, duplicate, conflicting or unverifiable finalization provenance must be quarantined/reconciled, not silently displayed as verified.
- Match history reads never award diamonds or mutate wallet state. Ordinary matches award no diamonds.

## Required release gates

1. Approve whether match history is private-self-only or whether any public/party visibility is supported.
2. Approve the public/private field allowlists and account lifecycle/deletion/retention policy.
3. Define a match-history API contract, if required, without reusing leaderboard semantics by assumption.
4. Define authenticated owner scoping, deterministic ordering, page bounds and cursor integrity.
5. Select snapshot-consistent or documented best-effort pagination and define cursor expiry/restart behavior.
6. Implement account-switch/cache isolation and safe error handling.
7. Verify every row against trusted Section 121 finalization provenance.
8. Run authorization, cross-account, cursor tampering, replay, expiry, concurrent-write, duplicate-page and account-switch staging tests.
9. Verify rate limiting, privacy logging and Android client behavior before release.

## Explicitly unresolved — do not invent

- Whether match history is self-only, public, party-visible or team-visible.
- Match-history endpoint/path, HTTP method, request/response DTO, field names and error codes.
- Page-size numeric limits, cursor encoding/signature, lifetime and traversal limits.
- Stable ordering/tie-break key and snapshot consistency model.
- Retention, deletion, export, appeal, correction and moderation policy.
- Visibility of participant names, match details, map/mode metadata and detailed statistics.
- Rate-limit thresholds, backend/provider, database/schema and infrastructure.

## Status

**AUDIT / SECURITY CONTRACT ONLY.** The existing profile/leaderboard API draft has been reviewed and extended with requirements; no match-history endpoint, backend, database, cursor implementation or public-history feature was created. No Unity compilation, client integration tests, staging security tests, Android build or live history service is claimed.
