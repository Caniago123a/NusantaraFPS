# Wallet v2 JSON Parsing Decision — Section 101

## Status
**DECISION: defer third-party JSON dependency; do not wire Wallet v2 parsing yet.**

This section records a repository-evidence-based decision for Unity 6.3. It is not an implementation of a strict JSON parser and does not claim runtime compatibility or test execution.

## Evidence inspected
- `Packages/manifest.json` on `feature/faksi-skenario-nusantara` declares Unity packages for collaboration, IDE, multiplayer services, Test Framework, TextMeshPro, UGUI, Android JNI, Physics, UI, and Authentication 3.9.1.
- The manifest does not directly declare Newtonsoft.Json or System.Text.Json.
- `Packages/packages-lock.json` was not found at the expected path in this branch during this inspection; therefore the resolved transitive package graph cannot be asserted from this check.
- `Assets/Scripts/Economy/DiamondWalletV2Contracts.cs` contains DTO validation methods, but no JSON parser/serializer is implemented in that file.
- Repository code search did not return matches for `JsonUtility`, `Newtonsoft`, or `System.Text.Json`; this search result is not proof that no use exists anywhere outside the indexed scope.
- No Unity Editor compilation, package resolution, or tests were run.

## Decision and rationale
1. Do not add a new JSON package solely to satisfy the Wallet v2 draft until its Unity 6.3 compatibility, package source, license, dependency closure, and offline/Android behavior are verified.
2. Do not treat Unity `JsonUtility` as a strict untrusted-network parser. The project requires explicit rejection behavior for unknown properties, duplicate keys, missing/null required fields, wrong JSON types, fractional values for integer fields, numeric overflow, malformed payloads, and oversized input. Those behaviors have not been demonstrated for the project's current runtime.
3. Do not deserialize a network response directly into gameplay/economy state. A future parser must first validate the raw payload and then pass a validated DTO through the existing contract validation methods.
4. Keep Wallet v2 disconnected from transport and UI until parser behavior and server contract are verified. Keep v1 and historic DTOs unchanged.

## Required acceptance criteria before selecting a parser
- Exact Unity Editor version and Android API compatibility are documented.
- Dependency is pinned and its license/source reviewed.
- Unknown properties rejected at root and nested levels.
- Duplicate JSON property names rejected.
- Required fields missing or explicitly null rejected where schema requires non-null.
- Wrong types rejected; no implicit string/number coercion.
- Integer fields reject fractional JSON numbers and values outside Int64 range.
- Input byte/character size is bounded before parsing.
- Excessive nesting/depth is rejected.
- Success and error response envelopes are validated separately.
- No polymorphic type activation or arbitrary runtime type resolution from network input.
- EditMode tests cover each case, and the tests are actually run in Unity before marking them passed.

## Wallet invariants retained
- TopUp and TournamentReward balances remain distinct.
- Both sources are transferable, and the source bucket must be preserved through transfer and audit.
- Ordinary matches do not award diamonds.
- Sender identity remains derived by the verified Nusantara game-session credential on the server; never accept a client-supplied owner/account ID as authority.
- Idempotency and authoritative balance changes remain server responsibilities.

## Next implementation gate
After a supported parser dependency is confirmed in the actual Unity project, implement a narrow Wallet v2 parsing adapter with bounded input and explicit schema validation, then add EditMode tests. Do not add a speculative package or claim runtime behavior before that verification.

## Verification record
Repository files were read from branch `feature/faksi-skenario-nusantara`. This is a source/documentation review only. Unity compilation, package resolution, parser tests, Android build, backend integration, and staging verification remain **NOT RUN / NOT VERIFIED**.
