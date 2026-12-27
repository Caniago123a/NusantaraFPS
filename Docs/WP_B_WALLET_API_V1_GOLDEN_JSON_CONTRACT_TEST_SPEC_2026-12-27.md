# WP-B Section 62 — API v1 golden JSON fixture and contract-test specification

Date: 2026-12-27  
Branch: `feature/faksi-skenario-nusantara`

## 1. Scope and source files inspected

Re-fetched the current branch versions of:
- `Docs/DIAMOND_WALLET_BACKEND_API.md`
- `Docs/DIAMOND_WALLET_OPENAPI.yaml`
- `Assets/Scripts/Economy/DiamondWalletContracts.cs`
- `Assets/Scripts/Economy/DiamondWalletService.cs`
- `Assets/Scripts/Economy/IDiamondWalletTransport.cs`
- `Assets/Tests/EditMode/DiamondWalletContractsTests.cs`
- `Assets/Tests/EditMode/DiamondWalletServiceTests.cs`
- `Docs/NUSANTARAFPS_MASTER_PROJECT_BIBLE.md`

This is a test-design and fixture-specification section. It does not add runtime serializer code or claim that tests were executed.

## 2. Contract mismatch found and bounded

The API markdown says all required fields must be present/non-null and extra fields rejected. The OpenAPI schemas declare required properties and `additionalProperties: false` for wallet, request, success and error objects.

The existing C# tests only cover domain input validation, balance arithmetic and service delegation through a fake transport. They do not cover JSON serialization/deserialization, wire DTOs, header construction, error-envelope mapping or OpenAPI conformance.

A specific documentation mismatch remains: the API markdown lists `transfer_temporarily_unavailable` among stable error codes, while OpenAPI lists `transfer_temporarily_unavailable` (matching) and also includes `unauthorized` and `rate_limited`; markdown's earlier example code list does not enumerate every schema value. The canonical wire error list should be the OpenAPI enum plus any documented HTTP-specific mapping, and markdown should be aligned in a later API-doc correction. This section does not silently alter the API contract.

The OpenAPI `TransferResult` models success only (`accepted: true`), while error responses are a separate `Error` schema. Tests must preserve that split; no HTTP 200 `accepted:false` error object should be invented.

## 3. Golden fixture set (normative examples for future tests)

All fixture files below are proposed under `Assets/Tests/Fixtures/WalletApiV1/`. They are not created as runtime fixtures in this documentation-only section.

### 3.1 wallet-success.json

```json
{
  "accountId": "acct_sender_001",
  "topUpBalance": 500,
  "tournamentRewardBalance": 120,
  "revision": "rev_0007"
}
```

### 3.2 transfer-request-topup.json

```json
{
  "requestId": "req_00000000000000000000000000000001",
  "recipientAccountId": "acct_recipient_002",
  "sourceBucket": "TopUp",
  "amount": 25
}
```

Matching header fixture value:
```text
Idempotency-Key: req_00000000000000000000000000000001
```

### 3.3 transfer-request-tournament-reward.json

Same field shape as above, with `sourceBucket` exactly `TournamentReward`. Use a distinct request ID in the actual fixture so it cannot be mistaken for a retry of the TopUp operation.

### 3.4 transfer-success.json

```json
{
  "accepted": true,
  "transactionId": "txn_00000000000000000000000000000001",
  "senderWallet": {
    "accountId": "acct_sender_001",
    "topUpBalance": 475,
    "tournamentRewardBalance": 120,
    "revision": "rev_0008"
  }
}
```

There must be no `recipientWallet`, recipient balance, sender request field, or client-provided sender identity in this success payload.

### 3.5 api-error-insufficient-balance.json

```json
{
  "errorCode": "insufficient_balance"
}
```

### 3.6 api-error-temporarily-unavailable.json

```json
{
  "errorCode": "transfer_temporarily_unavailable",
  "message": "Transfer service is temporarily unavailable."
}
```

The optional `message` is bounded to 256 characters by OpenAPI and is display-only/untrusted text. UI must not parse it as a code or expose raw server internals.

## 4. Negative fixture matrix

Create separate one-purpose invalid fixtures or generate test strings for:

- Missing each required property in wallet, request, success and error objects.
- Explicit null for each required property.
- Unknown additional property in each closed object.
- Incorrect casing such as `accountid`, `recipientaccountid`, or `sourcebucket`.
- `sourceBucket` numeric enum value, unknown string, lowercase variant, or null.
- `amount` as decimal, numeric string, zero, negative, or value outside signed int64.
- Negative wallet balances and values outside signed int64.
- `accepted: false` in a success payload.
- Success response containing `recipientWallet`.
- Error response missing `errorCode`, unknown error code, or message longer than 256 characters.
- Empty/overlong requestId, empty/overlong recipientAccountId, empty accountId/revision/transactionId.
- Idempotency-Key missing, differing from requestId, or changed when retrying the same logical operation.

Do not assume a serializer setting alone covers this matrix. Add explicit DTO validation after deserialization and validate HTTP status before choosing success or error DTO.

## 5. Test grouping and acceptance criteria

### A. Golden serialization tests
- Serialize wallet snapshot and transfer request to the exact approved JSON property names and values.
- Assert enum is emitted as exact string, never integer.
- Assert numeric values remain JSON integers.
- Assert request contains no sender identity, balance, or auth token.
- Assert success contains only sender wallet and never recipient wallet.
- Header/body idempotency values are byte-for-byte equal.

### B. Golden deserialization tests
- Deserialize the valid wallet, success and error fixtures.
- Verify all values and int64 boundaries.
- Reject missing, null, unknown, wrong-case, wrong-type and out-of-range values.
- Reject unknown enum strings and numeric enum tokens.

### C. HTTP contract tests
- HTTP 200 maps only to `TransferSuccessV1Dto` with `accepted == true`.
- HTTP 400/401/409/422/429/503 map to a separate `ApiErrorV1Dto` plus status.
- Unknown HTTP status and malformed error body become a bounded transport/protocol error; never fabricate a successful result.
- A timeout is an unknown outcome, not proof of failure. Retry must reuse the exact same request ID and payload.

### D. Provenance and account identity tests
- TopUp debit and credit stay in TopUp.
- TournamentReward debit and credit stay in TournamentReward.
- Both buckets remain transferable.
- Sender identity is derived from the authenticated session at backend; no sender account ID exists in client transfer JSON.
- Recipient is a Nusantara Account ID, not Unity Authentication Player ID.
- Ordinary match rewards do not mint diamonds.

### E. OpenAPI contract tests
- Validate fixtures against the OpenAPI 3.1 schemas.
- Validate all documented stable error codes against the schema enum and report any drift.
- Ensure closed objects reject additional properties.
- Ensure no success fixture contains recipient wallet data.

## 6. Suggested future test file layout

- `Assets/Tests/EditMode/WalletApiV1/WalletApiV1GoldenJsonTests.cs`
- `Assets/Tests/EditMode/WalletApiV1/WalletApiV1ValidationTests.cs`
- `Assets/Tests/EditMode/WalletApiV1/WalletApiV1ErrorMappingTests.cs`
- `Assets/Tests/Fixtures/WalletApiV1/wallet-success.json`
- `Assets/Tests/Fixtures/WalletApiV1/transfer-request-topup.json`
- `Assets/Tests/Fixtures/WalletApiV1/transfer-request-tournament-reward.json`
- `Assets/Tests/Fixtures/WalletApiV1/transfer-success.json`
- `Assets/Tests/Fixtures/WalletApiV1/api-error-insufficient-balance.json`
- `Assets/Tests/Fixtures/WalletApiV1/api-error-temporarily-unavailable.json`

Do not add these as executable fixtures until the Newtonsoft package has been resolved in Unity 6.3 and the v1 wire DTO implementation exists. The examples above are normative test-design samples, not proof of serializer output.

## 7. Migration order

1. Confirm Newtonsoft package resolution and assembly reference in Unity 6.3 Editor.
2. Implement dedicated v1 wire DTOs and strict validation.
3. Add fixture files and golden JSON tests.
4. Add HTTP status/error mapping tests.
5. Migrate the active wallet service/transport and tests atomically; decide fate of duplicate Nusantara DTO family.
6. Validate OpenAPI and all fixtures.
7. Run Unity 6.3 EditMode tests, Android IL2CPP/AOT build and backend contract tests on the exact commit.

## 8. Not performed / status

- This section adds only this specification and its Master Project Bible entry.
- No fixture JSON files, C# DTOs, serializer implementation, tests, API/OpenAPI document, package manifest, asmdef, package lock, backend, database or UI were changed.
- No OpenAPI validator, JSON round-trip, Unity compile, NUnit/EditMode test, Android build, backend deployment or live transfer was run.
- The fixture content is a documented target for future tests, not generated output from an installed serializer. Wallet transfer remains non-operational.
