#!/usr/bin/env python3
"""Offline structural checks only. This does not compile or validate Unity scenes/C# code."""
from pathlib import Path
import json
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
errors = []
def check(condition, message):
    if not condition:
        errors.append(message)

manifest = json.loads((ROOT / "Packages/manifest.json").read_text())
project_asmdef = json.loads((ROOT / "Assets/Scripts/ProjectOrigin.asmdef").read_text())
test_asmdef = json.loads((ROOT / "Assets/Tests/Editor/ProjectOrigin.EditorTests.asmdef").read_text())
check(project_asmdef["name"] == "ProjectOrigin", "Runtime assembly definition invalid")
check("ProjectOrigin" in test_asmdef["references"], "Editor test assembly does not reference runtime assembly")
check(manifest["dependencies"].get("com.unity.render-pipelines.universal") == "14.0.11", "URP package pin missing")
check(manifest["dependencies"].get("com.unity.test-framework") is not None, "Unity Test Framework package missing")
check((ROOT / "Assets/Tests/Editor/SaveDataTests.cs").exists(), "Editor test source is not under Assets")
check("m_EditorVersion: 2022.3.62f1" in (ROOT / "ProjectSettings/ProjectVersion.txt").read_text(), "Intended Unity version missing")
check("defaultScreenOrientation: 3" in (ROOT / "ProjectSettings/ProjectSettings.asset").read_text(), "Landscape orientation is not selected")
check((ROOT / "Assets/Scenes/OriginWorld.unity").exists(), "Build scene missing")
build_settings = (ROOT / "ProjectSettings/EditorBuildSettings.asset").read_text()
scene = re.search(r"path: (.+)", build_settings)
check(scene is not None and (ROOT / scene.group(1)).exists(), "Build settings scene path does not resolve")
checks = {
    "Assets/Scripts/Bootstrap/WorldBootstrap.cs": ["RuntimeInitializeOnLoadMethod", "ThirdPersonCamera", "ResonanceMarker"],
    "Assets/Scripts/Player/ThirdPersonMotor.cs": ["CharacterController", "_input.Sprint", "_input.JumpPressed"],
    "Assets/Scripts/Player/ThirdPersonCamera.cs": ["SphereCast", "Mathf.Clamp"],
    "Assets/Scripts/Input/PlayerInputReader.cs": ["GetTouch", "JumpPressed", "InteractPressed", "GetKeyDown"],
    "Assets/Scripts/Interaction/InteractionScanner.cs": ["IInteractable", "Physics.Raycast"],
    "Assets/Scripts/Persistence/SaveService.cs": ["schemaVersion", "JsonUtility", "RecordDiscovery", "_writesDisabled"],
    "Assets/Scripts/Performance/PerformanceMonitor.cs": ["Time.unscaledTime", "SystemInfo.deviceModel"],
}
for relative, needles in checks.items():
    content = (ROOT / relative).read_text()
    for needle in needles:
        check(needle in content, f"{relative} missing required source marker: {needle}")
for doc in ("FEASIBILITY.md", "GDD.md", "TDD.md", "ROADMAP.md", "KNOWN_ISSUES.md", "DEVLOG.md"):
    check((ROOT / "Docs" / doc).is_file(), f"Missing document: Docs/{doc}")
check((ROOT / "ASSET_MANIFEST.csv").is_file(), "Asset/license manifest missing")
if errors:
    print("STRUCTURAL CHECKS FAILED:")
    print("\n".join(f"- {e}" for e in errors))
    sys.exit(1)
print("PASS: Unity project structure, scene reference, architecture source markers, and required documents are present.")
print("LIMIT: This check does not run Unity, compile C#, import the scene, execute NUnit, build Android, or measure runtime performance.")
