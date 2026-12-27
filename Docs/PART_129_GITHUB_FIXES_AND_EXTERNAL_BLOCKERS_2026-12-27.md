# GitHub Fixes and Remaining External Blockers

Date: 2026-12-27  
Target branch: `feature/faksi-skenario-nusantara`  
Unity target: `6000.3.0f1`

## Changes made in this commit

1. Added `Tools/ci/validate_repository.py` to parse every tracked JSON and Unity assembly-definition file, validate the Unity version declaration, and validate the package manifest shape.
2. Added `.github/workflows/repository-static-validation.yml` to run those checks on pushes, pull requests targeting `main` or this feature branch, and manual dispatch.
3. The validator reports missing Unity-generated/project artifacts as warnings rather than pretending they can be safely generated from repository text alone.

## What this automation does and does not prove

It checks JSON syntax and basic repository metadata only. It does **not** run Unity, resolve packages, compile C#, discover or execute EditMode tests, create scenes/prefabs, build Android, or test online services. A green workflow must not be described as a successful Unity build.

## Remaining work that cannot safely be completed by editing GitHub text files alone

### Unity Editor / Android device required
- Resolve Unity packages and produce a genuine `Packages/packages-lock.json` from Unity Package Manager.
- Open/import the project in Unity 6000.3.0f1; resolve compiler errors and missing references.
- Generate and inspect scenes/prefabs and verify all required `.meta` GUIDs.
- Run EditMode and PlayMode tests and record actual results.
- Configure Android Player/Build settings, signing, build APK/AAB, and test on physical Android hardware.

### External backend / infrastructure required
- Select and provision one canonical PostgreSQL environment and verify whether any draft migrations have ever been applied. Do not run either wallet migration against production without this inventory, backup, and restore rehearsal.
- Complete canonical account registry and stable account-ID mapping.
- Implement and deploy the trusted transaction API, atomic ledger posting, idempotency replay, authorization, RLS/roles, rate limits, monitoring, backups, and reconciliation.
- Integrate Google Play Billing and server-side purchase verification/fulfillment using Play Console products and protected credentials.
- Deploy and verify authoritative online match services, Relay/transport, synchronized gameplay, persistence, and live 5v5 acceptance tests.
- Complete account deletion, privacy policy/data-retention, AdMob configuration, and operational/security review using the real provider consoles and legal policy decisions.

## Wallet migration safety

The repository contains two distinct SQL transaction drafts. They must not both be activated as independent authoritative wallet engines. The current audit recommends treating migration 002 as the intended canonical design only after full schema/identity review. Migration 001 remains a legacy/prototype reference unless an explicit architecture decision replaces that recommendation. No live database state was available in this GitHub-only pass, so no migration was executed or rewritten.

## Status

- Repository static validation tooling: added; execution result awaits GitHub Actions.
- Unity compilation/tests/Android build: not verified.
- Backend deployment, Google Play, and online multiplayer: not verified.
- Production readiness: not established.

## Additional source-level fixes in the follow-up pass

The follow-up review found and corrected three issues that were safe to fix in repository code:

- `NusantaraRoomStartReadiness.TryValidateConnectedParticipants` now independently requires a locked, complete, balanced, fully connected 5v5 roster before comparing participant IDs. It can no longer be called directly to bypass the normal readiness gate.
- `TeamSpawnPoint.SetTeam` now rejects enum values other than Garuda and Rajawali instead of storing an invalid spawn team.
- `PlayerHealth.RestoreHealth` now saturates before addition, preventing a very large positive heal from overflowing the integer health value.

Regression tests were added for those behaviors:
- `Assets/Tests/EditMode/Multiplayer/NusantaraMultiplayerContractTests.cs`
- `Assets/Tests/EditMode/Player/PlayerHealthHealingTests.cs`
- `Assets/Tests/EditMode/Player/TeamSpawnPointTests.cs`

The GitHub static validator now also checks these source invariants, verifies both diamond provenance buckets remain transferable in the three wallet contract versions, and checks that the map catalog contains 18 unique canonical IDs. These are source-level checks only; the Unity/NUnit test files still require Unity Test Runner to execute.
