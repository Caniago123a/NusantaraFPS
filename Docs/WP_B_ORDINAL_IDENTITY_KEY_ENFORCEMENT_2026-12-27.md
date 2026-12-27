# WP-B — Ordinal Identity-Key Enforcement
Date: 2026-12-27

## Scope
Reviewed the room identity-binding contract and tightened assignment-key validation.

## Finding and correction
The binding validator previously relied on `IReadOnlyDictionary.TryGetValue` and its supplied comparer. A caller could provide a case-insensitive dictionary whose key spelling did not exactly match the canonical AccountId in the locked roster, while lookups still succeeded.

The validator now independently enumerates assignment keys into an ordinal (`StringComparer.Ordinal`) set, rejects blank/non-canonical/unexpected keys, and requires exact set equality with roster AccountIds before accepting the assignment map. This prevents the dictionary's comparer from weakening the identity-key contract.

## Test source
Added `IdentityBinding_RejectsCaseInsensitiveDictionaryWithNonCanonicalAccountKey`. The test source was re-fetched after commit and contains 24 `[Test]` attributes. This count is source-only; tests have not been executed.

## Security boundary
This is stricter local consistency validation, not authentication or server authority. The trusted session member list must still come from a verified server/session adapter. The current room service does not yet expose that trusted AccountId-to-ParticipantId mapping, and the roster applier remains unwired to the binding contract.

## Verification
- Contract source update committed and re-fetched.
- Test source update committed and re-fetched; 24 test attributes confirmed.
- Unity 6.3 import/compile: NOT RUN.
- NUnit discovery/execution: NOT RUN.
- Runtime adapter, host authorization, backend, Android build/device tests, and online 5v5: NOT IMPLEMENTED / NOT RUN.
