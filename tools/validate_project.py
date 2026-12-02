#!/usr/bin/env python3
"""Dependency-free structural checks for the 1947 WAR Unity project.

This is not a substitute for Unity compilation or an Android device test.
"""
from pathlib import Path
import json
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
REQUIRED = [
    "Assets/Editor/SkirmishAndroidBuild.cs",
    "Assets/Scripts/Skirmish/SkirmishPlayablePrototype.cs",
    "Assets/Scripts/Core/TeamId.cs",
    "Assets/Scripts/Input/RTSCameraController.cs",
    "Packages/manifest.json",
    "ProjectSettings/ProjectVersion.txt",
]

def fail(message):
    print(f"ERROR: {message}")
    raise SystemExit(1)

for relative in REQUIRED:
    if not (ROOT / relative).is_file():
        fail(f"required project file is missing: {relative}")

try:
    manifest = json.loads((ROOT / "Packages/manifest.json").read_text(encoding="utf-8"))
except (OSError, json.JSONDecodeError) as exc:
    fail(f"Packages/manifest.json is not valid JSON: {exc}")

if not isinstance(manifest.get("dependencies"), dict):
    fail("Packages/manifest.json must contain a dependencies object")

version = (ROOT / "ProjectSettings/ProjectVersion.txt").read_text(encoding="utf-8")
if not re.search(r"^m_EditorVersion:\\s*2022\\.3\\.62f1\\s*$", version, re.MULTILINE):
    fail("ProjectVersion.txt does not match the configured Unity 2022.3.62f1 build")

builder = (ROOT / "Assets/Editor/SkirmishAndroidBuild.cs").read_text(encoding="utf-8")
prototype = (ROOT / "Assets/Scripts/Skirmish/SkirmishPlayablePrototype.cs").read_text(encoding="utf-8")
if "War1947.EditorTools.SkirmishAndroidBuild.BuildAndroid" not in (
    ROOT / ".github/workflows/unity-android-build.yml"
).read_text(encoding="utf-8"):
    fail("Android workflow is not wired to the documented build entry point")
if "BuildPipeline.BuildPlayer(options)" not in builder:
    fail("Android build entry point does not invoke BuildPipeline.BuildPlayer")
if "SkirmishPlayablePrototype" not in builder or "CreateMatch()" not in prototype:
    fail("Skirmish scene bootstrap or match initialization is missing")
if "selectionRing" not in prototype or "attackTarget" not in prototype:
    fail("prototype selection/attack control fields are missing")

# A lightweight delimiter sanity check catches common accidental truncation.
for path in (ROOT / "Assets").rglob("*.cs"):
    source = path.read_text(encoding="utf-8")
    if source.count("{") != source.count("}"):
        fail(f"unbalanced braces in {path.relative_to(ROOT)}")

print("PASS: required Unity project files and package manifest are present.")
print("PASS: Unity version and Android build entry point are consistent.")
print("PASS: Skirmish bootstrap, selection, and attack fields are present.")
print("PASS: C# source files pass basic delimiter sanity checks.")
print("NOTE: Unity compilation, APK generation, and Redmi A5 QA still require a licensed Unity build environment.")
