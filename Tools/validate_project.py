#!/usr/bin/env python3
"""Offline repository/configuration checks; deliberately not a Unity or C# compiler."""
from pathlib import Path
import json
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
errors = []
warnings = []

def check(condition, message):
    if not condition:
        errors.append(message)

def read(relative):
    path = ROOT / relative
    if not path.is_file():
        errors.append(f"Required file missing: {relative}")
        return ""
    return path.read_text(encoding="utf-8")

def load_json(relative):
    try:
        return json.loads(read(relative))
    except (json.JSONDecodeError, OSError) as error:
        errors.append(f"Invalid JSON in {relative}: {error}")
        return {}

# Unity editor/package configuration.
version_text = read("ProjectSettings/ProjectVersion.txt")
version_match = re.search(r"^m_EditorVersion:\s*(\S+)\s*$", version_text, re.MULTILINE)
check(version_match is not None, "Unity editor version is not pinned")
if version_match:
    check(version_match.group(1).startswith("2022.3."), "Pinned editor is outside the intended 2022.3 LTS line")

manifest = load_json("Packages/manifest.json")
dependencies = manifest.get("dependencies", {})
check(dependencies.get("com.unity.render-pipelines.universal") == "14.0.11", "URP package pin missing or changed")
check(dependencies.get("com.unity.test-framework") == "1.1.33", "Unity Test Framework package pin missing or changed")
check(set(dependencies) == {"com.unity.render-pipelines.universal", "com.unity.test-framework"},
      "Unexpected package dependency added; review licensing/cost before use")

runtime_asmdef = load_json("Assets/Scripts/ProjectOrigin.asmdef")
test_asmdef = load_json("Assets/Tests/Editor/ProjectOrigin.EditorTests.asmdef")
assembly_info = read("Assets/Scripts/AssemblyInfo.cs")
check("InternalsVisibleTo(\"ProjectOrigin.EditorTests\")" in assembly_info, "Test assembly friendship is not configured")
check(runtime_asmdef.get("name") == "ProjectOrigin", "Runtime assembly definition name is incorrect")
check("ProjectOrigin" in test_asmdef.get("references", []), "Editor test assembly does not reference runtime assembly")
check("Editor" in test_asmdef.get("includePlatforms", []), "Editor tests are not Editor-only")

player_settings = read("ProjectSettings/ProjectSettings.asset")
settings_checks = {
    "Landscape orientation": r"defaultScreenOrientation:\s*3\b",
    "Android minimum SDK 24 or higher": r"AndroidMinSdkVersion:\s*(2[4-9]|[3-9]\d)\b",
    "Android target SDK 35 or higher": r"AndroidTargetSdkVersion:\s*(3[5-9]|[4-9]\d)\b",
    "IL2CPP backend": r"scriptingBackend:\s*1\b",
    "ARM64 architecture enabled": r"AndroidTargetArchitectures:\s*2\b",
    "Both legacy and new input handling enabled": r"activeInputHandler:\s*2\b",
    "Android application identifier": r"Android:\s*com\.originstudio\.projectorigin\b",
}
for label, pattern in settings_checks.items():
    check(re.search(pattern, player_settings) is not None, f"Project setting missing/invalid: {label}")

graphics_path = ROOT / "ProjectSettings/GraphicsSettings.asset"
quality_path = ROOT / "ProjectSettings/QualitySettings.asset"
if not graphics_path.is_file():
    warnings.append("GraphicsSettings.asset is absent; active URP assignment must be created in Unity Editor")
elif re.search(r"m_CustomRenderPipeline:\s*\{fileID:\s*0\}", graphics_path.read_text(encoding="utf-8")):
    warnings.append("GraphicsSettings.asset has no default render pipeline assigned")
if not quality_path.is_file():
    warnings.append("QualitySettings.asset is absent; Android quality tiers need editor configuration")

# Build scene path and asset GUID must agree, otherwise Unity may drop the entry on import.
build_settings = read("ProjectSettings/EditorBuildSettings.asset")
scene_match = re.search(r"^\s*path:\s*(.+?)\s*$", build_settings, re.MULTILINE)
guid_match = re.search(r"^\s*guid:\s*([0-9a-f]{32})\s*$", build_settings, re.MULTILINE)
check(scene_match is not None, "No scene path is configured in EditorBuildSettings")
check(guid_match is not None, "Build scene GUID is missing or malformed")
if scene_match:
    scene_path = scene_match.group(1)
    scene_contents = read(scene_path)
    scene_meta = read(scene_path + ".meta")
    meta_guid = re.search(r"^guid:\s*([0-9a-f]{32})\s*$", scene_meta, re.MULTILINE)
    check("SceneRoots:" in scene_contents and "Runtime World Bootstrap Anchor" in scene_contents,
          "Build scene does not contain the expected root anchor")
    check(meta_guid is not None, "Scene meta GUID is missing or malformed")
    if guid_match and meta_guid:
        check(guid_match.group(1) == meta_guid.group(1), "Build settings GUID does not match the scene meta GUID")

# Required source and focused architecture/behavior markers.
source_checks = {
    "Assets/Scripts/Bootstrap/WorldBootstrap.cs": ["RuntimeInitializeOnLoadMethod", "ThirdPersonCamera", "ResonanceMarker", "_sharedMaterials", "OnDestroy", "SetParent(transform"],
    "Assets/Scripts/Input/PlayerInputReader.cs": ["Dictionary<int, TouchRole>", "GetTouch(i)", "deltaPosition", "TouchRole.Sprint", "TouchRole.Jump", "TouchRole.Interact", "TouchRole.Look", "AssignRole", "OnDisable"],
    "Assets/Scripts/Player/ThirdPersonMotor.cs": ["CharacterController", "_input.Sprint", "_input.JumpPressed"],
    "Assets/Scripts/Player/ThirdPersonCamera.cs": ["SensitivityDegreesPerScreen", "SetSensitivity", "SphereCastNonAlloc", "CollisionSkin", "candidate.IsChildOf(_target)", "CalculatePitchFromSwipe", "currentPitch - normalizedSwipeY * degreesPerScreen"],
    "Assets/Scripts/Interaction/IInteractable.cs": ["interface IInteractable"],
    "Assets/Scripts/Interaction/InteractionScanner.cs": ["IInteractable", "RaycastNonAlloc"],
    "Assets/Scripts/World/ResonanceMarker.cs": ["RecordDiscovery"],
    "Assets/Scripts/Persistence/SaveService.cs": ["CurrentSchemaVersion", "JsonUtility", "RecordDiscovery", "RecoveryKey", "_writesDisabled", "ClearCacheForTests"],
    "Assets/Scripts/UI/OriginHUD.cs": ["Discoveries:"],
    "Assets/Scripts/Performance/PerformanceMonitor.cs": ["Time.unscaledTime", "SystemInfo.deviceModel"],
}
for relative, markers in source_checks.items():
    content = read(relative)
    for marker in markers:
        check(marker in content, f"{relative} missing required implementation marker: {marker}")

input_source = (ROOT / "Assets/Scripts/Input/PlayerInputReader.cs").read_text(encoding="utf-8")
check("_lookFinger" not in input_source and "sentinel" not in input_source,
      "Legacy sentinel-based touch tracking remains")
check((ROOT / "Assets/Tests/Editor/SaveDataTests.cs").is_file(), "Persistence test source missing")
check((ROOT / "Assets/Tests/Editor/ThirdPersonCameraTests.cs").is_file(), "Camera direction test source missing")
camera_test_source = read("Assets/Tests/Editor/ThirdPersonCameraTests.cs")
check("UpwardSwipeDecreasesEulerPitchAndLooksUp" in camera_test_source, "Vertical swipe direction test is missing")
test_source = read("Assets/Tests/Editor/SaveDataTests.cs")
for test_name in (
    "RecordDiscoveryPersistsAndDuplicateIdsAreIgnored",
    "SaveRoundTripsThroughJsonSerialization",
    "MalformedSaveIsCopiedToRecoveryAndStartsFresh",
    "NewerSchemaRemainsReadOnlyAndIsNotOverwritten",
):
    check(test_name in test_source, f"Persistence test is missing: {test_name}")

for doc in ("GDD.md", "TDD.md", "ROADMAP.md", "KNOWN_ISSUES.md", "DEVLOG.md", "FEASIBILITY.md"):
    check((ROOT / "Docs" / doc).is_file(), f"Required project document missing: Docs/{doc}")
check((ROOT / "ASSET_MANIFEST.csv").is_file(), "Asset/license manifest missing")

if errors:
    print("STRUCTURAL VALIDATION FAILED:")
    print("\n".join(f"- {error}" for error in errors))
    sys.exit(1)

print("PASS: project configuration, build scene identity, required source, persistence test coverage, and documentation checks.")
for warning in warnings:
    print(f"WARNING: {warning}")
print("LIMIT: does not parse Unity YAML semantically, compile C#, import assets, execute NUnit, build Android, or measure runtime behavior.")
