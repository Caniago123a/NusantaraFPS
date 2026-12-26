# Unity wallet client integration plan

**Status:** integration plan only. The game currently has a wallet transport interface, but no HTTP transport, production URL, token provider, or live wallet service.

## Intended dependency direction

Unity UI / wallet service
→ `IDiamondWalletTransport`
→ HTTPS API transport
→ trusted wallet backend
→ PostgreSQL transaction and append-only ledger

The Android client must never connect directly to PostgreSQL.

## Required client-side responsibilities

- Obtain the current session credential from the selected authentication SDK through a narrow token-provider interface.
- Send requests only over HTTPS.
- Send the same `requestId` in the request body and `Idempotency-Key` header.
- Preserve the exact request ID and payload when the outcome is unknown; do not create a new request ID to retry.
- Treat backend wallet snapshots as authoritative. Never optimistically add or subtract displayed balances.
- Distinguish rejected responses from unknown outcomes such as network timeout.
- Do not log bearer tokens, payment data, or private account details.
- Handle cancellation and disposal of network requests safely.

## Decisions required before writing the concrete HTTP adapter

1. Choose the authentication provider and confirm its supported server-side token verification method.
2. Choose and deploy the backend host; record the real HTTPS API base URL.
3. Confirm the exact token type, issuer, audience, expiry behavior, and account-linking flow.
4. Confirm response and error payloads against the deployed API.
5. Add Unity assembly references and package dependencies only after verifying the selected Unity 6.3 LTS SDK APIs.

## Why the adapter is intentionally not implemented yet

A guessed token field or unverified JWT check could make account impersonation possible. A placeholder URL cannot deliver requests. The adapter should be written against the actual selected authentication SDK and deployed API contract, then compiled and tested in Unity 6.3 LTS.

## Phone-only workflow

The documentation and source files can be reviewed from GitHub on Android. A real Unity compile, EditMode test run, Android build, and device test still require a compatible Unity Editor/build environment; GitHub commits alone do not perform those checks.
