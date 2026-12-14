# Building GUZOND for Android

## Requirements
- Unity 6.0.23f1 (matching `ProjectSettings/ProjectVersion.txt`)
- Android Build Support, Android SDK & NDK tools, and OpenJDK
- A GitHub account with Actions enabled

## GitHub Actions license setup
The workflow uses GameCI's Unity Builder. Add this repository Actions secret:
- `UNITY_LICENSE`: the contents of your Unity Personal license file

The workflow also passes `UNITY_EMAIL` and `UNITY_PASSWORD` when supplied, but the license file is the required preflight value for this configuration. Do not commit license files, passwords, keystores, or signing credentials.

## Run
Push to `main` or open Actions → Android Build → Run workflow. The validation job runs first. The Android job then builds an APK, checks that an APK was actually created, enforces a minimum size of 30 MiB, and uploads the artifact.

The size check is intentionally a hard gate. It does not add padding or dummy assets; a small build must be fixed by reviewing the actual included game content and build configuration.

## Device support
The current repository is still a bootstrap project. AR tracking and depth availability vary by Android model. The first AR milestone targets ARCore-supported devices. A successful APK build does not prove camera tracking or room reconstruction; those require physical-device testing.
