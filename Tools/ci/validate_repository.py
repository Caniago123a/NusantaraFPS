#!/usr/bin/env python3
"""Repository-only validation for NusantaraFPS.

Checks JSON/asmdef syntax and selected source-level invariants. It intentionally
does not claim to compile Unity assemblies or execute NUnit/Unity tests.
"""
from __future__ import annotations

import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
errors: list[str] = []
warnings: list[str] = []

project_version = ROOT / "ProjectSettings" / "ProjectVersion.txt"
manifest_path = ROOT / "Packages" / "manifest.json"


def read_source(relative_path: str) -> str | None:
    path = ROOT / relative_path
    try:
        return path.read_text(encoding="utf-8")
    except OSError as exc:
        errors.append(f"Cannot read {relative_path}: {exc}")
        return None


def require_source_tokens(relative_path: str, tokens: tuple[str, ...], purpose: str) -> None:
    source = read_source(relative_path)
    if source is None:
        return
    missing = [token for token in tokens if token not in source]
    if missing:
        errors.append(f"{relative_path}: missing {purpose} guard(s): {', '.join(missing)}")


if not project_version.is_file():
    errors.append("Missing ProjectSettings/ProjectVersion.txt")
else:
    version_text = project_version.read_text(encoding="utf-8")
    if "m_EditorVersion: 6000.3.0f1" not in version_text:
        errors.append("ProjectVersion.txt does not declare expected Unity 6000.3.0f1")

if not manifest_path.is_file():
    errors.append("Missing Packages/manifest.json")
else:
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        dependencies = manifest.get("dependencies")
        if not isinstance(dependencies, dict) or not dependencies:
            errors.append("Packages/manifest.json must contain a non-empty dependencies object")
        else:
            for package, version in dependencies.items():
                if not isinstance(package, str) or not isinstance(version, str):
                    errors.append(f"Invalid package dependency entry: {package!r}")
    except (OSError, json.JSONDecodeError) as exc:
        errors.append(f"Invalid Packages/manifest.json: {exc}")

json_files = sorted(
    path for path in ROOT.rglob("*.json")
    if ".git" not in path.parts
)
asmdef_files = sorted(
    path for path in ROOT.rglob("*.asmdef")
    if ".git" not in path.parts
)

for path in json_files + asmdef_files:
    try:
        parsed = json.loads(path.read_text(encoding="utf-8"))
        if path.suffix == ".asmdef" and not isinstance(parsed, dict):
            errors.append(f"{path.relative_to(ROOT)}: asmdef root must be an object")
    except (OSError, UnicodeError, json.JSONDecodeError) as exc:
        errors.append(f"{path.relative_to(ROOT)}: invalid JSON: {exc}")

# Project-specific safeguards: preserve both transferable diamond origins,
# require a fully ready 5v5 roster before connected-player matching, and reject
# invalid team/spawn or overflowing healing inputs.
for wallet_path in (
    "Assets/Scripts/Economy/DiamondWalletContracts.cs",
    "Assets/Scripts/Economy/DiamondWalletV1Contracts.cs",
    "Assets/Scripts/Economy/DiamondWalletV2Contracts.cs",
):
    require_source_tokens(
        wallet_path,
        ("DiamondBucket.TopUp", "DiamondBucket.TournamentReward"),
        "transferable wallet provenance",
    )

require_source_tokens(
    "Assets/Scripts/Multiplayer/Contracts/NusantaraRoomStartReadiness.cs",
    ("if (!TryValidate(roster, out error))", "connectedIds.Count != roster.PlayerCount"),
    "locked/ready roster and exact participant-set",
)
require_source_tokens(
    "Assets/Scripts/Combat/TeamSpawnPoint.cs",
    ("value != GameTeam.Garuda && value != GameTeam.Rajawali",
     "throw new ArgumentOutOfRangeException"),
    "official team identity",
)
require_source_tokens(
    "Assets/Scripts/Player/PlayerHealth.cs",
    ("amount >= safeMaxHealth - CurrentHealth",),
    "overflow-safe healing",
)

map_catalog = read_source("Assets/Scripts/Maps/MapCatalog.cs")
if map_catalog is not None:
    map_ids = re.findall(r'new MapEntry\("([^"]+)"', map_catalog)
    if len(map_ids) != 18:
        errors.append(f"MapCatalog must retain 18 declared map entries; found {len(map_ids)}")
    if len(set(map_ids)) != len(map_ids):
        errors.append("MapCatalog contains duplicate map IDs")
    invalid_ids = [value for value in map_ids if not re.fullmatch(r"[a-z0-9-]+", value)]
    if invalid_ids:
        errors.append(f"MapCatalog contains unsafe/noncanonical IDs: {invalid_ids}")

if not (ROOT / "Packages" / "packages-lock.json").is_file():
    warnings.append("Packages/packages-lock.json is absent; resolved package versions are not pinned.")
if not (ROOT / "ProjectSettings" / "EditorBuildSettings.asset").is_file():
    warnings.append("EditorBuildSettings.asset is absent; no committed scene build list can be verified.")
if not any(ROOT.rglob("*.unity")):
    warnings.append("No .unity scene assets are tracked; scene generation/validation requires Unity Editor.")
if not any(ROOT.rglob("*.prefab")):
    warnings.append("No .prefab assets are tracked; prefab references cannot be validated here.")

print(
    f"Validated {len(json_files)} JSON files, {len(asmdef_files)} assembly definitions, "
    "wallet provenance, 5v5 readiness, spawn-team guards, healing overflow, and map catalog."
)
for warning in warnings:
    print(f"WARNING: {warning}")
for error in errors:
    print(f"ERROR: {error}")

if errors:
    sys.exit(1)
print("Repository static validation passed. This is not a Unity compile or test result.")
