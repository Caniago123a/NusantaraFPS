# WP-B Multiplayer Testability & Assembly Boundary Audit — 2026-12-27

## Scope
Read-only inspection of the multiplayer source contracts and existing Unity EditMode test assembly layout on `feature/faksi-skenario-nusantara`. This audit does not run Unity, compile C#, discover tests, or execute NUnit.

## Confirmed source facts
- Multiplayer contract source files currently live under `Assets/Scripts/Multiplayer/`.
- The inspected complete repository tree contains three production asmdefs:
  - `NusantaraFPS.Contracts` under `Assets/Scripts/Contracts/`
  - `NusantaraFPS.Economy` under `Assets/Scripts/Economy/`
  - `NusantaraFPS.Player` under `Assets/Scripts/Player/`
- No `NusantaraFPS.Multiplayer.asmdef` exists in the inspected tree.
- Existing EditMode test assemblies are `NusantaraFPS.Economy.Tests` and `NusantaraFPS.Player.Tests`, both using `optionalUnityReferences: ["TestAssemblies"]` and `UNITY_INCLUDE_TESTS`.
- Multiplayer source currently uses `GameTeam` and, in `NusantaraTeamRosterApplier`, `TeamIdentity`. Those types currently live under `Assets/Scripts/Combat/`, outside the Contracts asmdef.
- The multiplayer roster and readiness classes are pure C# apart from their references to `GameTeam`; the roster applier additionally depends on the Unity `TeamIdentity : MonoBehaviour`.

## Test assembly boundary issue
A new asmdef-based test assembly cannot simply reference Unity's predefined `Assembly-CSharp` assembly. Since the multiplayer source currently has no dedicated asmdef, adding a conventional `NusantaraFPS.Multiplayer.Tests.asmdef` and directly referencing those classes would create an invalid/unavailable assembly reference.

A production Multiplayer asmdef also cannot safely be added in isolation while `GameTeam` and `TeamIdentity` remain in the predefined assembly. Unity asmdef assemblies can reference other asmdef assemblies, but cannot reference the predefined `Assembly-CSharp` assembly. This dependency direction must be corrected before extracting Multiplayer source into its own asmdef.

## Recommended safe refactor sequence
1. Keep the current branch compiling as the baseline; do not add a speculative test asmdef.
2. Move the shared `GameTeam` enum into the existing Contracts assembly while preserving its numeric values and legacy aliases. Keep the old file path/GUID migration deliberate and check all references.
3. Decide the smallest production assembly boundary for pure multiplayer contracts (roster snapshot, readiness and deterministic assignment) and add a Multiplayer asmdef that references Contracts only.
4. Keep Unity scene-facing/session/UI adapters in an assembly that can legally reference Unity Services and the required runtime types. Resolve `TeamIdentity` ownership/dependency before moving `NusantaraTeamRosterApplier`.
5. Add `NusantaraFPS.Multiplayer.Tests.asmdef` referencing the new pure multiplayer assembly and Contracts.
6. Add tests for: participant constructor validation; null/duplicate/over-capacity roster rejection; locked roster exactly 10 and 5/5; immutable snapshot copy; all-connected readiness; null/partial/unlocked readiness rejection; deterministic 10-ID team assignment; invalid/duplicate ID rejection; and roster applier all-or-nothing behavior after its dependency boundary is testable.
7. Only after the refactor, run Unity 6.3 LTS import/compile and EditMode tests. Record actual discovery and pass/fail counts.

## Test cases to preserve as acceptance criteria
- Valid unlocked room roster may contain fewer than 10 participants and partial/no team assignment.
- Locked roster must contain exactly 10 unique accounts and participant IDs, all assigned, split 5 GARUDA / 5 RAJAWALI.
- Start readiness requires every participant to be Connected.
- Assignment requires exactly 10 unique non-empty IDs and deterministically produces five per team.
- Applying an invalid assignment must not mutate any player's TeamIdentity.
- Team aliases remain numerically compatible: Garuda/Aparat/Blue = 0 and Rajawali/KelompokLawan/Red = 1.

## Status
- [x] Existing assembly/test layout inspected.
- [x] Multiplayer source dependency boundary identified.
- [ ] Production assembly refactor — NOT STARTED.
- [ ] Multiplayer test source/asmdef — NOT CREATED (blocked until boundary is safe).
- [ ] Unity compile and EditMode tests — NOT RUN.

**Conclusion: establish a valid assembly boundary first; then add executable multiplayer EditMode tests.**
