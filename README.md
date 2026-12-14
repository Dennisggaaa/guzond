# GUZOND

A portrait-first mobile room-scanning and exploration game.

## Project direction

GUZOND is being built with Unity 6, URP, AR Foundation and the ARCore XR Plugin. The initial milestone is a reliable Android app shell with a polished portrait menu, an AR camera scan session, scan review, and a first-person room exploration prototype.

## Reality of room scanning

A phone camera does not automatically produce a complete, watertight, object-perfect room model. Results depend on the device, lighting, camera coverage, and depth-sensor support. The implementation will combine AR tracking, depth data where supported, reconstruction, and explicit rescan guidance. Fine text and logos may need image/texture capture or a dedicated recognition pass.

## Build

The Android build is configured through GitHub Actions. A Unity Personal license is required in repository Actions secrets before the workflow can build. See `.github/workflows/android.yml` and `Docs/BUILDING.md`.

## Current status

Project scaffolding and CI configuration are the first milestone; scanning reconstruction, collision-driven movement, and Blender NPCs are staged as subsequent milestones.