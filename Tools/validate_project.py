#!/usr/bin/env python3
"""Dependency-free checks for the GUZOND Android app and Unity source scaffold."""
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
    manifest = read("android/app/src/main/AndroidManifest.xml")
    gradle = read("android/app/build.gradle")
    activity = read("android/app/src/main/java/com/guzond/game/MainActivity.java")
    require("applicationId 'com.guzond.game'" in gradle, "Android application ID mismatch")
    require("com.android.application" in gradle, "Android Gradle plugin is missing")
    require('android:name=".MainActivity"' in manifest, "launcher activity is missing")
    require("android.permission.CAMERA" in manifest, "camera permission is missing")
    require("ProcessCameraProvider" in activity, "CameraX preview integration is missing")
    require("showReview()" in activity and "showPrototype()" in activity, "scan navigation is incomplete")

    unity_manifest = json.loads(read("Packages/manifest.json"))
    unity_deps = unity_manifest.get("dependencies", {})
    for package in ("com.unity.xr.arfoundation", "com.unity.xr.arcore", "com.unity.ugui"):
        require(package in unity_deps, f"missing Unity source package: {package}")

    workflow = read(".github/workflows/android.yml")
    for invariant in ("gradle/actions/setup-gradle@v4", ":app:assembleDebug", "actions/upload-artifact@v4"):
        require(invariant in workflow, f"missing Android CI step: {invariant}")
    require("UNITY_LICENSE" not in workflow, "native Android build must not depend on Unity licensing")

    print("GUZOND Android project validation passed.")

if __name__ == "__main__":
    main()
