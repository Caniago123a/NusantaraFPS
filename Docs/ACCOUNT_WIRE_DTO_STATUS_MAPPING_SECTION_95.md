# NusantaraFPS — Wire DTO and Account Status Mapping Readiness (Section 95)

**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** SOURCE AUDIT + IMPLEMENTATION GATE. No wire schema, serializer, endpoint, or live API is created here.

## 1. Purpose

Prevent the account overview client from treating internal domain models as an approved network contract. Section 95 audits the current profile/security model against Gate 3.4, Sections 93–94, and the account lifecycle contract. It defines the conditions required before wire DTOs and strict deserialization can safely be implemented.

## 2. Audited source and findings

### 2.1 Profile identity ambiguity

- `PlayerProfile.playerId` is required by `PlayerProfileSummary.TryValidate` and compared with career, tournament, and achievement projections.
- The current source does not prove whether this legacy field means Gate 3.4 `public_player_id`, username, provider subject, or internal owner ID.
- It must not be serialized as a wire property or populated from `game_account_id` / provider subject until the mapping is explicitly approved.
- The eventual public profile DTO must keep `public_player_id`, `username`, and `display_name` distinct. Internal `game_account_id` is never a client profile field.

### 2.2 Display-name validation is not username policy

- `PlayerDisplayNameValidator` currently accepts only ASCII letters, digits, and underscore with a 3–16 character range.
- Gate 3.4 explicitly leaves username length, Unicode normalization, case folding, confusable handling, reserved words, uniqueness scope, moderation, rename limits, and fees undecided.
- The legacy validator must not be promoted as the canonical username validator or used to infer the server's future policy.
- A separate approved display-name/username policy and canonical normalization pipeline are required before any write or availability endpoint is implemented.

### 2.3 Statistics and nested projection boundary

- `PlayerProfileSummary` validates required profile/career presence, player-ID consistency, aggregate consistency, season linkage, and a maximum of ten recent achievements.
- These are domain consistency checks, not proof that the wire payload is authentic or that the client is authorized to set competitive results.
- Wire DTOs must be separate from domain/UI models. Career, tournament, season, and achievement fields require an explicit field allowlist and trusted Match/Tournament source ownership.
- The client must reject malformed required fields, invalid identifiers, invalid counts, inconsistent aggregates, duplicate achievement IDs, and invalid nested records before creating a display snapshot. It must never repair or silently default trusted competitive values.

### 2.4 Account-security status mapping

- `PlayerAccountLinkStatus` is a UI-facing enum: GuestUnlinked, Linking, Linked, ProviderConflict, RecoveryRequired, ServiceUnavailable.
- Gate 0.6's server security state machine uses different conceptual states, including GUEST_UNSECURED, LINK_PENDING, LINKED_SECURE, RECOVERY_REVIEW, SECURITY_RESTRICTED, and DELETION_PENDING.
- These enums are not interchangeable. No numeric enum cast, case-insensitive best-effort parse, or unknown-to-guest fallback is permitted.
- A future explicit mapper must map only approved server string values to safe UI projections. Restricted/deletion/recovery states require product-approved UI treatment; they must not be collapsed into Linked or Guest.
- Unknown, absent, malformed, or unauthorized security status fails closed to unavailable/authentication-required and never guest-unlinked.

## 3. Wire contract requirements before DTO implementation

Backend/OpenAPI approval must provide, as a versioned artifact:

1. Exact endpoint and API version for own-profile and own-security reads.
2. Exact JSON property names, casing, required/optional/null semantics, primitive formats, bounds, and identifier formats.
3. Public Player ID semantics and a binding proving it is never the internal owner ID or provider subject.
4. Profile/career/season/achievement field allowlists, privacy rules, and authoritative data owners.
5. Exact server security status vocabulary and a reviewed exhaustive mapping to client presentation states.
6. Error envelope and HTTP status semantics for 401, 403, 404, 409 where relevant, 429, 5xx, timeout, and malformed responses.
7. Versioning/unknown-field policy, pagination/size bounds if applicable, and compatibility rules.
8. Accepted credential type: Nusantara game-session credential for protected reads under Gate 3.1, not the Unity provider credential. Session expiry/refresh/revocation behavior must be specified separately.

No property names or server status strings are invented by this section.

## 4. Required client implementation once schema is approved

- Introduce dedicated immutable wire DTOs; do not deserialize JSON directly into `PlayerProfile`, `PlayerProfileSummary`, `PlayerAccountLinkState`, or UI snapshots.
- Use an explicitly selected Unity-compatible serializer only after package/runtime compatibility is verified. Do not add an unreviewed dependency or assume a serializer is already installed.
- Validate required fields, string/collection bounds, identifier formats, numeric ranges, cross-field invariants, and nested records before domain mapping.
- Reject unknown security statuses. Unknown optional profile fields may be ignored only if the approved versioning policy permits it; unknown required schema versions fail closed.
- Map only allowlisted DTO values into domain objects. Never copy internal owner IDs, provider subjects, contact details, session data, recovery evidence, payment data, or moderation-private notes.
- Do not log raw response bodies, authorization headers, credential values, or sensitive parser exceptions.
- Add golden JSON fixtures for valid responses and malformed/missing/null/overflow/unknown-status/identity-leak cases.
- Add tests for each rejection and mapping rule; run them in Unity EditMode and staging before enabling live account reads.

## 5. Security and economy invariants

- Server derives the owner from the verified Nusantara game session; no client-selected owner ID is accepted.
- Unity Authentication provider credential remains limited to the approved provider-verification/exchange boundary.
- Profile/security UI state is not authorization for wallet, TopUp, diamond transfer, tournament entry/prize, inventory, or account recovery.
- TopUp and TournamentReward diamond buckets remain separately auditable and both transferable. Ordinary matches grant no diamonds. Profile DTO work does not alter these rules.

## 6. Acceptance checklist — NOT RUN

- [ ] Versioned OpenAPI/schema approved and checked into repository.
- [ ] Public ID, username, display name, and internal owner semantics approved and distinct.
- [ ] Server status vocabulary and exhaustive fail-closed mapping approved.
- [ ] Serializer/package compatibility verified against Unity 6.3 LTS.
- [ ] Wire DTOs are separate from domain/UI models.
- [ ] Missing/null/invalid/oversized fields are rejected according to schema.
- [ ] Unknown status never becomes guest.
- [ ] Private identity/session/recovery/payment fields cannot enter UI models or logs.
- [ ] Profile/career projections pass trusted-source and privacy allowlists.
- [ ] Golden fixtures and negative tests pass in Unity EditMode.
- [ ] Staging API and Android cross-device tests pass.

## 7. Outcome and next gate

Section 95 closes the source audit and records a precise implementation gate. It intentionally adds no speculative DTO, JSON property, enum string, serializer, endpoint, or HTTP implementation because the authoritative wire schema and status vocabulary have not been approved. The next executable code task is to implement DTOs, strict validators, and exhaustive mappers from the approved versioned OpenAPI contract—not from guesses.

**Verification boundary:** repository files are inspected from the target branch. No Unity compilation, EditMode execution, backend/OpenAPI validation, API request, staging integration, Android build, or device test was performed.
