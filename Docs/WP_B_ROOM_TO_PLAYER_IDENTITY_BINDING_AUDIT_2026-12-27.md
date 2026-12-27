# WP-B — Room participant to player identity binding audit (2026-12-27)

## Scope
Static review of:
- `NusantaraRoomService.TryValidateCurrentRoomStart`
- `NusantaraRoomRosterSnapshot`
- `NusantaraTeamAssignment`
- `NusantaraTeamRosterApplier`
- `TeamIdentity`

## Confirmed strengths
- Roster snapshot trims account, participant and display IDs and rejects duplicate account IDs and participant IDs (ordinal comparison).
- Start-readiness requires a locked ten-player roster, a 5/5 team split, assignments for all participants, and every participant to be Connected.
- Team assignment rejects blank IDs, trims IDs before duplicate checks, sorts deterministically, and produces five assignments per side.
- Roster applier validates all ten assignment entries, resolves each key to a non-null TeamIdentity, rejects reuse of the same player object, and checks the 5/5 split before mutating any object.
- TeamIdentity rejects undefined team/faction enum values.

## Important integration gap
The current local start check only compares the session's player count with the snapshot count, then calls local readiness validation. It does not prove that the ten roster AccountId/ParticipantId values are the actual authenticated members of the active Unity session.

The roster applier accepts two dictionaries keyed by string, but its API does not declare whether those keys are authenticated AccountIds, session ParticipantIds, or another identifier. It validates dictionary consistency internally, but does not bind those keys to the room snapshot or to an authenticated session membership list.

Consequently, a count-matching but unrelated roster could pass the local count/readiness gate, and an upstream caller could supply a self-consistent but incorrectly keyed identity dictionary. This is not evidence of an exploit in a deployed service; it is a missing contract/integration guarantee in the inspected client source.

## Required design before implementation
1. Choose one canonical key for runtime player identity mapping. Prefer a stable authenticated account ID for account-level identity; keep the session participant ID as a separate session-scoped identifier.
2. Obtain the authenticated account ID and participant ID mapping from a trusted session/backend source, not from display names or client-submitted arbitrary strings.
3. Compare the exact active session membership set against the roster before accepting readiness. A count-only comparison is insufficient.
4. Require the assignment map and spawned-player identity map to cover exactly the same canonical account-ID set as the trusted roster.
5. Keep server/host authority checks and roster lock/start transitions on the trusted authority. Client-side validation remains a usability/consistency check only.
6. Add pure contract tests for missing, extra, swapped, duplicate, and mismatched account/participant mappings before wiring Unity Services adapters.

## Explicitly not implemented or verified
- No authenticated identity-to-session-member binding was added in this audit.
- No backend authority, host authorization, live roster feed, or authoritative match start was implemented.
- Unity import/compile, NUnit discovery/execution, Play Mode, Android build, and live multiplayer tests were NOT RUN.

## Conclusion
The local roster and team contracts have useful structural checks, but the identity chain from authenticated account to room participant to spawned TeamIdentity is not yet closed. The next implementation task is a pure, testable identity-binding contract, followed by a trusted session adapter that supplies verified membership data.
