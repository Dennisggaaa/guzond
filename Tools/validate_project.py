#!/usr/bin/env python3
"""Fast, dependency-free checks for the GUZOND Unity project scaffold."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def require(condition, message):
    if not condition:
        raise SystemExit(f"VALIDATION FAILED: {message}")

def read(path):
    file_path = ROOT / path
    require(file_path.is_file(), f"missing required file: {path}")
    return file_path.read_text(encoding="utf-8")

def main():
    manifest = json.loads(read("Packages/manifest.json"))
    dependencies = manifest.get("dependencies", {})
    for package in (
        "com.unity.render-pipelines.universal",
        "com.unity.xr.arfoundation",
        "com.unity.xr.arcore",
        "com.unity.ugui",
    ):
        require(package in dependencies, f"missing Unity package: {package}")

    version = read("ProjectSettings/ProjectVersion.txt")
    require("m_EditorVersion: 6000.0.23f1" in version, "Unity editor version mismatch")

    runtime = read("Assets/GUZOND/Scripts/Runtime/GuzondBootstrap.cs")
    require('new GameObject("Page", typeof(RectTransform))' in runtime,
            "UI page must be created with RectTransform")
    require('GetBuiltinResource<Font>("LegacyRuntime.ttf")' in runtime,
            "runtime font must use the supported built-in fallback")
    require("ShowMainMenu();" in runtime and "ShowScanReview();" in runtime,
            "menu and scan-review navigation are incomplete")

    preprocessor = read("Assets/GUZOND/Scripts/Editor/GuzondBuildPreprocessor.cs")
    require("IPreprocessBuildWithReport" in preprocessor, "CI build preprocessor is missing")
    require("BuildFailedException" in preprocessor, "build preprocessor must fail clearly without a startup scene")

    editor = read("Assets/GUZOND/Scripts/Editor/GuzondSceneSetup.cs")
    for invariant in (
        'SetApplicationIdentifier(BuildTargetGroup.Android, "com.guzond.game")',
        "ScriptingImplementation.IL2CPP",
        "AndroidArchitecture.ARM64",
        "UIOrientation.Portrait",
    ):
        require(invariant in editor, f"missing Android player setting: {invariant}")

    workflow = read(".github/workflows/android.yml")
    for invariant in (
        "game-ci/unity-builder@v4",
        "UNITY_LICENSE",
        "30 * 1024 * 1024",
        "if-no-files-found: error",
    ):
        require(invariant in workflow, f"missing CI guard: {invariant}")

    print("GUZOND static project validation passed.")

if __name__ == "__main__":
    main()
