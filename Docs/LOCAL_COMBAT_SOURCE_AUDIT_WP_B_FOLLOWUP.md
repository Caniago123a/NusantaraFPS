# Local Combat Source Audit — WP-B Follow-up

Date: 2026-12-27  
Repository: `Caniago123a/NusantaraFPS`  
Branch: `feature/faksi-skenario-nusantara`

## Scope and method

Read-only inspection of the current working-branch source for the first local practice-scene combat loop. Reviewed:

- `Assets/Editor/NusantaraPrototypeSceneBuilder.cs`
- `Assets/Scripts/Player/PlayerHealth.cs`
- `Assets/Scripts/Player/PlayerMobileController.cs`
- `Assets/Scripts/Combat/PlayerWeapon.cs`
- `Assets/Scripts/Combat/EnemyChase.cs`
- `Assets/Scripts/Combat/TargetHealth.cs`
- `Assets/Scripts/Combat/TeamIdentity.cs`
- `Assets/Scripts/Match/PrototypeEnemySpawner.cs`
- `Assets/Scripts/Match/TeamDeathmatchManager.cs`
- `Assets/Scripts/UI/MobileHUDBuilder.cs`

This is a source inspection only. No files were executed in Unity.

## Verified source flow

1. The editor builder creates one local player object, sets the Player tag, adds CharacterController, mobile movement, health, team identity, weapon and HUD, and wires the camera and HUD references using SerializedObject.
2. The player defaults to GARUDA. The local spawner creates four RAJAWALI practice bots with CharacterController, TeamIdentity, TargetHealth and EnemyChase.
3. The bot AI scans tagged Player objects and selects living targets with a known opposing TeamIdentity. It periodically refreshes the target, uses a line-of-sight raycast before close-range attacks, and stops when the local match is finished.
4. PlayerWeapon raycasts from the center of its aim camera. It resolves PlayerHealth first, ignores its own health component, then falls back to TargetHealth. The attacker TeamIdentity is passed into damage handling.
5. PlayerHealth rejects same-team damage when both identities are known, tracks damage/elimination through the local TeamDeathmatchManager, disables its CharacterController during respawn, and suppresses respawn after match end.
6. TargetHealth rejects known same-team damage, records local damage/elimination for team-identified targets, and destroys the target root after health reaches zero. Neutral practice targets remain damageable but do not award team score.
7. TeamDeathmatchManager maintains local-only team score, timer, K/D/A and assist-window data. It begins automatically from Start and ends on timer or score limit.
8. The HUD builder creates a joystick, touch-look region, FIRE and LOMPAT buttons, safe-area root, scoreboard and match-result overlay. The editor builder creates one prototype scene only.

## Important scope boundary

The generated prototype is one local player plus four local AI practice bots. It is not ten connected human players and is not a 5v5 network match. No authoritative host/server, replicated player movement, networked damage, server-owned scoring, online respawn, reconnect, or production matchmaking is established by these files.

## Risks / items requiring Unity validation

- Bot line-of-sight depends on the configured `lineOfSightMask`, collider hierarchy and target collider arrangement. Validate that walls block attacks while the player collider is recognized as the first ray hit.
- Bot movement uses CharacterController.Move but no NavMesh/path planning. It may stop at complex obstacles and cannot be described as full navigation.
- `PlayerHealth.IsSpawnSafe` uses a sphere overlap and an 8-metre living-opponent distance check. It does not establish line-of-sight-safe spawning, anti-camping protection, or server-side spawn authority.
- Respawn and combat state use local MonoBehaviour references and Unity time. They are not authoritative or synchronized across clients.
- The HUD is created at runtime. Touch-look interaction, control overlap, safe-area behavior, Canvas scaling, pointer ownership, and device-specific input still need real-device testing.
- `FindObjectOfType` / `FindObjectsOfType` searches remain in the prototype path. This is acceptable only as a small prototype convenience; profile before scaling or replace with explicit references/registries in production.
- The editor builder creates a practice target cube with neutral TargetHealth. It can be damaged but does not represent an opposing combatant and does not award TDM score.
- The prototype scene is not tracked until the Editor builder is run and the generated asset is committed. Build Settings are also not yet verified.

## Source-only conclusion

The source contains a coherent local practice loop: player movement/look, raycast firing, local bot pursuit/attacks, health/death/respawn, local team scoring, and runtime-generated HUD. The source does not prove that the loop compiles or works in Unity, and it does not implement production multiplayer.

## Required acceptance checks in Unity

- [ ] Unity 6.3 LTS imports the project and resolves packages without errors.
- [ ] All assemblies compile with no errors.
- [ ] Run `NusantaraFPS/Build First Prototype Scene`; verify the scene asset and Build Settings entry.
- [ ] Confirm player movement, camera look, joystick, FIRE and LOMPAT input.
- [ ] Confirm the four bots acquire only the opposing player, respect walls, and do not damage through obstacles.
- [ ] Confirm player shots damage bots, same-team damage is rejected, and neutral dummy behavior is understood.
- [ ] Confirm death, respawn delay, team spawn selection, safe-spawn fallback, and no respawn after match end.
- [ ] Confirm score, timer, K/D/A/assists, match end and overlay.
- [ ] Test on target Android hardware for touch behavior, safe area, performance, heat and memory.
- [ ] Keep online 5v5 acceptance separate; it requires authoritative networking and multi-device tests.

## Status

**SOURCE REVIEW COMPLETE; UNITY VALIDATION NOT RUN.**

Not performed: Unity package resolution, C# compilation, EditMode tests, Editor scene generation, Play Mode, Android build, APK/AAB creation, device testing, backend deployment, or online multiplayer testing.
