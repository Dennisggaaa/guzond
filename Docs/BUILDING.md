# Building GUZOND for Android

## Requirements
- Unity 6.0.23f1 (matching `ProjectSettings/ProjectVersion.txt`)
- Android Build Support, Android SDK & NDK tools, and OpenJDK
- A GitHub account with Actions enabled

## GitHub Actions license setup
The workflow uses GameCI's Unity Builder. Add the following repository Actions secrets:
- `UNITY_LICENSE`: the contents of your Unity Personal license file
- `UNITY_EMAIL`: Unity account email
- `UNITY_PASSWORD`: Unity account password

Do not commit license files, passwords, keystores, or signing credentials.

## Run
Push to `main` or open Actions → Android Build → Run workflow. The workflow uploads the generated APK as an artifact. The first build can fail until the Unity license secrets and Android modules are configured.

## Device support
AR tracking and depth availability vary by Android model. The first Android milestone targets ARCore-supported devices. Unsupported devices should eventually receive a clear compatibility screen rather than a fake scan.
