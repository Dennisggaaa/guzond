# GUZOND roadmap

## Milestone 1 — Android foundation
- [x] Unity project and package baseline
- [x] Portrait-first menu and navigation prototype
- [x] GitHub Actions Android build workflow
- [x] Fix UI page RectTransform initialization
- [x] Configure Android ARM64 / IL2CPP / portrait player settings
- [x] Add static project validation and APK size gate
- [ ] Validate first licensed Android build on Actions and install on a physical device

## Milestone 2 — Real room capture
- [ ] ARCore device capability detection and tracking status
- [ ] Live camera background and scan controls
- [ ] Depth acquisition where supported
- [ ] Incremental point-cloud / mesh reconstruction and confidence visualization
- [ ] Coverage map, pause/resume, finish and targeted rescan suggestions
- [ ] Save scan data locally with versioned metadata

## Milestone 3 — Room exploration
- [ ] Reconstruct and optimize the room mesh
- [ ] Generate collision geometry separately from render geometry
- [ ] First-person controller with virtual joystick, jump and interaction
- [ ] Collision tests against walls, furniture and small objects

## Milestone 4 — Blender NPCs
- [ ] FBX/GLB import pipeline and humanoid rig validation
- [ ] Locomotion blend tree and idle/turn animations
- [ ] NavMesh baking from scanned geometry
- [ ] Obstacle-aware navigation and collision avoidance

## Quality gates
- Run dependency-free project validation on every push and pull request
- Compile in the exact Unity editor version used by CI
- Run automated edit-mode tests where practical
- Require a real APK artifact of at least 30 MiB
- Test AR behavior on a physical ARCore device; CI cannot validate camera tracking or reconstruction quality
