# WP-B Section 61 — wallet JSON serializer selection and API v1 serialization preparation

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## 1. Existing project state re-verified

- `Packages/manifest.json` declares Unity Multiplayer Services 2.6.0, Test Framework 1.4.5, TextMeshPro 3.0.9, UGUI 2.0.0 and Unity modules. It does not directly declare a JSON serializer package.
- The economy asmdef has `noEngineReferences: true`, references only `NusantaraFPS.Contracts`, and has no serializer reference configured.
- The economy EditMode test asmdef references the economy assembly only.
- The current wallet service delegates to `IDiamondWalletTransport`; the transport is an interface with no HTTP/JSON implementation.
- The current DTO family still has legacy names `playerId`, `recipientPlayerId`, and `recipientWallet`. API v1 requires AccountId-based names and a sender-only successful transfer response.
- No `packages-lock.json` is tracked, so the resolved package graph cannot be verified from the repository alone.

## 2. Serializer options

### Unity JsonUtility

Unity 6 documentation describes `JsonUtility.ToJson` as generating JSON from public fields using Unity's serializer. It supports plain classes/structs but follows Unity serialization rules. The wallet's current public-field DTOs look superficially compatible, but this alone does not establish the API v1 contract requirements: exact field naming, strict unknown-property rejection, required/non-null validation, explicit enum-as-string values, and strict wire compatibility. See Unity's `JsonUtility.ToJson` documentation: https://docs.unity3d.com/6000.0/Documentation/ScriptReference/JsonUtility.ToJson.html

Decision: do not select JsonUtility as the API v1 wallet wire serializer. It may remain useful for simple local Unity data, but local save serialization and authenticated API wire serialization are separate concerns.

### Unity Newtonsoft Json package (Json.NET)

Unity publishes the `com.unity.nuget.newtonsoft-json` package. The official package documentation currently identifies package 3.0.2 and Newtonsoft.Json 13.0.1, and describes JSON object serialization/deserialization and LINQ-to-JSON support:
https://docs.unity3d.com/Packages/com.unity.nuget.newtonsoft-json@3.0/manual/index.html

Json.NET supports configurable serializer settings and converters. Its `MissingMemberHandling.Error` rejects JSON properties that do not map to a member; this does NOT by itself enforce required fields that are absent or null. Required-field and null/type/range checks must still be performed explicitly. String enum conversion is configurable, but API v1's safest DTO boundary is an explicit string `sourceBucket` plus a strict mapping function, not default numeric enum serialization.

## 3. Section 61 decision

**Selected candidate for the future API v1 transport: Unity's official `com.unity.nuget.newtonsoft-json` package, package version `3.0.2` (Json.NET 13.0.1).**

This is a design selection, not an installed/resolved dependency. Do not add it to `manifest.json` or modify asmdefs until a real Unity 6.3 Editor can resolve the package and confirm its assembly reference name and IL2CPP behavior. The repository does not contain a package lock and the user only has an Android phone; GitHub edits cannot prove Package Manager resolution or compilation.

Reasons for candidate selection:
- explicit camelCase contract mapping can be configured;
- unknown-property rejection can be enabled;
- explicit string converters or string-only wire DTO fields avoid numeric enum values;
- required/missing/null values can be validated at the DTO boundary;
- int64 values map naturally to C# `long`;
- the official Unity package is preferable to an abandoned third-party fork.

## 4. Proposed serializer policy for API v1

The future transport should use one centrally configured serializer policy, not per-call defaults:

- Property names: exact case-sensitive camelCase.
- Unknown JSON properties: reject (`MissingMemberHandling.Error`), noting this only catches extra/unmapped properties.
- Required fields: validate explicitly after deserialization; reject missing, null, empty, wrong-type and out-of-range values.
- Null handling: do not silently coerce null to default values for required fields.
- Enum values: represent API bucket as string and accept only exact `TopUp` or `TournamentReward`. Do not serialize C# enum ordinals.
- Numeric amounts and balances: JSON integers within signed int64 range; no decimal or numeric-string coercion.
- Type metadata: `TypeNameHandling.None`; never allow untrusted API payloads to select CLR types.
- Dates: keep timestamps as explicitly specified UTC ISO-8601 strings in wire DTOs; do not rely on machine-local time defaults.
- Request body: `requestId`, `recipientAccountId`, `sourceBucket`, `amount`; no sender ID or wallet balance.
- Header: `Idempotency-Key` exactly equals body `requestId`.
- Wallet snapshot: `accountId`, `topUpBalance`, `tournamentRewardBalance`, `revision`.
- Success: `accepted: true`, `transactionId`, `senderWallet` only. No `recipientWallet`.
- Non-2xx errors: separate error envelope and HTTP-status mapping, not a success-shaped result with `accepted=false`.

## 5. Proposed wire DTO boundary

Do not serialize the current domain DTOs directly. Introduce dedicated API v1 wire DTOs in the coordinated migration:
- `WalletSnapshotV1Dto`
- `TransferRequestV1Dto`
- `TransferSuccessV1Dto`
- `ApiErrorV1Dto`

Use string `sourceBucket` in `TransferRequestV1Dto`, and map to the domain enum only after exact validation. This avoids making enum numeric values part of the network contract. Keep the canonical domain identity as Nusantara Account ID. The public player handle lookup flow must resolve a recipient to AccountId before this transfer request is built.

## 6. Required tests before package/runtime acceptance

1. Golden serialization test for exact wallet snapshot JSON, including `accountId`.
2. Golden transfer request test for exact camelCase names and string bucket.
3. Assert no sender identity, balance, or recipient wallet is serialized in request/success payload.
4. Assert success response has sender wallet only.
5. Reject unknown fields, missing fields, null required fields, wrong JSON types, numeric enum values, unknown bucket strings, decimal amounts, and int64 overflow.
6. Verify both `TopUp` and `TournamentReward` are accepted and retain provenance.
7. Verify `Idempotency-Key` exactly matches `requestId` and retries reuse the same request/payload.
8. Error-envelope mapping tests for HTTP 400, 401, 409, 422, 429, and 503.
9. Run tests on Unity 6.3 Editor and Android IL2CPP; confirm package stripping/AOT behavior on the target build.
10. Validate golden payloads against the OpenAPI v1 document.

## 7. Migration boundary and explicit hold

- Keep the existing seven-file C# migration boundary from Sections 49/52/60.
- Do not rename fields in place yet; introduce dedicated v1 wire DTOs and migrate service/transport/tests atomically after package resolution.
- Decide explicitly whether the duplicate `NusantaraDiamond*` DTO family is removed or retained behind a tested legacy adapter. Do not assume enum integer equivalence.
- Do not change unrelated profile/inventory/progression `playerId` fields.
- A real wallet backend, HTTPS base URL, authentication token provider, and server verification are still required before a concrete HTTP transport can be implemented.

## 8. Changes and validation status

- This section adds this report and a matching Master Project Bible entry only.
- No package was installed; `manifest.json`, asmdefs, package lock, C# source/tests, API docs/OpenAPI, backend, database, and assets were not changed.
- No serializer code, golden fixture, OpenAPI validator, Unity compilation, NUnit/EditMode test, Android IL2CPP build, backend deployment, or live transfer was run.
- The serializer is a selected candidate for future implementation, not a verified dependency. Wallet transfer remains non-operational.
