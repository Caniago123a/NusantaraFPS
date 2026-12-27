# NusantaraFPS — Public Profile Access and Display Name Security Audit (Section 113)

**Date:** 27 December 2026  
**Repository:** `Caniago123a/NusantaraFPS`  
**Branch:** `feature/faksi-skenario-nusantara`  
**Target:** Unity 6.3 LTS / Android  
**Status:** CLIENT VALIDATOR TEST SOURCE AND API SECURITY BOUNDARY DOCUMENTED. No profile mutation endpoint or backend is implemented.

## 1. Inspected boundary

Reviewed `PlayerDisplayNameValidator` and `PlayerProfileTests`, the authenticated `/v1/me/profile-summary` draft, and privacy/security requirements. Existing client validation trims outer whitespace, allows ASCII letters/digits/underscore, and enforces 3–16 characters. It is not a uniqueness, moderation, authorization, or name-reservation service.

## 2. Test-source additions

Added regression cases for:
- Rejection of embedded spaces, tab and newline controls.
- Rejection of non-ASCII accented and Japanese characters under the current client validator.
- Acceptance of minimum and maximum length boundary examples (3 and 16 characters).

These tests describe the current validator implementation only. They do not decide the final product display-name policy; the API now explicitly requires product/backend approval of normalization and Unicode rules before implementation.

## 3. Security requirements

- Self-profile read remains bound to the authenticated Nusantara game-session credential.
- No arbitrary private-profile lookup is implied by the leaderboard's public-safe player reference.
- Any future public profile must use public-safe references and an explicit allowlist/visibility policy; never expose internal account IDs, provider subjects, email, or moderation/support-only fields.
- Any future rename operation must be session-authorized and server-enforced for canonicalization, uniqueness, moderation, abuse limits, and conflict behavior.
- Client-side validation is UX-only and cannot reserve a name or authorize a mutation.

## 4. Unresolved product/backend decisions

Unicode and normalization policy, case-folding, reserved names, rename limits/cooldowns, public profile visibility defaults, allowlisted fields, and mutation conflict semantics remain unapproved. No endpoint, cooldown value, or server normalization algorithm was invented.

## 5. Verification boundary

Updated `Assets/Tests/EditMode/Player/PlayerProfileTests.cs` and `Docs/PLAYER_PROFILE_API.md`. Added this report and updated the Master Project Bible. Unity compilation and test execution, moderation integration, backend implementation, API deployment, Android build, and device verification have not been performed.

**Outcome:** display-name and public-profile security responsibilities are explicit without prematurely choosing product policy or inventing a live API.
