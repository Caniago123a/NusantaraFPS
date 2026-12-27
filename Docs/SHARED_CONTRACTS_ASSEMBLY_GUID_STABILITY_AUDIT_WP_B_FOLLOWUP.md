# Shared Contracts Assembly & GUID Stability Audit — WP-B Follow-up

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Scope

Read-only follow-up after the Player/Economy dependency-cycle refactor. This audit checks the tracked assembly-definition contents and the presence of Unity `.meta` files for the four source files moved into the shared Contracts folder.

## Verified repository observations

The following assembly definitions were fetched from the target branch:

- `Assets/Scripts/Contracts/NusantaraFPS.Contracts.asmdef`
  - Assembly name: `NusantaraFPS.Contracts`
  - References: none
  - `noEngineReferences: true`
- `Assets/Scripts/Economy/NusantaraFPS.Economy.asmdef`
  - References: `NusantaraFPS.Contracts`
  - `noEngineReferences: true`
- `Assets/Scripts/Player/NusantaraFPS.Player.asmdef`
  - References: `NusantaraFPS.Contracts`, `NusantaraFPS.Economy`
  - `noEngineReferences: false`

The declared assembly-reference direction is therefore:

`Player -> Economy -> Contracts`, plus `Player -> Contracts`. Contracts has no declared assembly references. This confirms the intended static assembly-definition graph only; it does not prove Unity compilation.

## GUID / metadata finding

GitHub Contents API returned 404 for each of these expected metadata paths:

- `Assets/Scripts/Contracts/NusantaraProgressionCatalog.cs.meta`
- `Assets/Scripts/Contracts/NusantaraWeaponEntitlement.cs.meta`
- `Assets/Scripts/Contracts/NusantaraAttributeBonus.cs.meta`
- `Assets/Scripts/Contracts/NusantaraPlayerInventorySnapshot.cs.meta`

It also returned 404 for the corresponding old-location metadata paths under `Assets/Scripts/Player/`. This records that no tracked `.meta` file was found at either queried location on this branch. It does not establish whether Unity has generated local metadata outside Git.

## Safe conclusion

- The assembly reference graph is structurally consistent with the documented one-way dependency plan.
- Unity asset GUID continuity for the moved scripts remains unverified.
- Do not invent GUIDs or create replacement `.meta` files remotely: doing so without inspecting the actual Unity project could break serialized references or create a second identity for an asset.
- The actual Unity Editor must import the project and inspect Console/import warnings and any serialized references before metadata remediation is chosen.

## Status

**SOURCE AUDIT COMPLETE; UNITY VALIDATION BLOCKED / NOT RUN.**

Not performed: Unity package resolution, C# compilation, EditMode tests, scene generation, Play Mode, Android build, or device testing. No runtime readiness is claimed.

## Next action

When the project is next opened in Unity 6.3 LTS, preserve/back up the working tree, allow asset import to finish, inspect Console for missing-script/GUID warnings, and verify references to the four moved types before deciding whether any metadata migration is needed.
