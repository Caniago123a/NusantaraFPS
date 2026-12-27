#!/usr/bin/env python3
"""Repository-only validation for NusantaraFPS.

This intentionally does not claim to compile Unity assemblies or run EditMode tests.
It validates tracked JSON/asmdef syntax and the minimum Unity package manifest.
"""
from __future__ import annotations

import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
errors: list[str] = []
warnings: list[str] = []

project_version = ROOT / "ProjectSettings" / "ProjectVersion.txt"
manifest_path = ROOT / "Packages" / "manifest.json"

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

if not (ROOT / "Packages" / "packages-lock.json").is_file():
    warnings.append("Packages/packages-lock.json is absent; resolved package versions are not pinned.")
if not (ROOT / "ProjectSettings" / "EditorBuildSettings.asset").is_file():
    warnings.append("EditorBuildSettings.asset is absent; no committed scene build list can be verified.")
if not any(ROOT.rglob("*.unity")):
    warnings.append("No .unity scene assets are tracked; scene generation/validation requires Unity Editor.")
if not any(ROOT.rglob("*.prefab")):
    warnings.append("No .prefab assets are tracked; prefab references cannot be validated here.")

print(f"Validated {len(json_files)} JSON files and {len(asmdef_files)} assembly definitions.")
for warning in warnings:
    print(f"WARNING: {warning}")
for error in errors:
    print(f"ERROR: {error}")

if errors:
    sys.exit(1)
print("Repository static validation passed. This is not a Unity compile or test result.")
