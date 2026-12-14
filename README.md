# PROJECT ORIGIN

Original third-person Android open-world action-adventure in early foundation development. This repository currently contains a Unity project skeleton and a source-authored, runtime-generated greybox: camera-relative movement, jump/run, first-pass touch controls, studyable Resonance markers, locally persisted discoveries, and a diagnostic HUD.

**This is not yet a finished game, authored open world, production art pass, or device-validated Android build.** The audited sandbox did not contain Unity or Android build tools. See [`Docs/FEASIBILITY.md`](Docs/FEASIBILITY.md), [`Docs/KNOWN_ISSUES.md`](Docs/KNOWN_ISSUES.md), and [`Docs/ROADMAP.md`](Docs/ROADMAP.md).

## Start in Unity

1. Install the intended Unity 2022.3 LTS editor and Android Build Support (SDK/NDK + OpenJDK) using Unity Hub. Confirm the pinned patch in `ProjectSettings/ProjectVersion.txt` is available.
2. Open this folder in Unity; let Package Manager resolve URP 14.0.11 and Unity Test Framework.
3. In Unity's URP asset creation UI, create a Forward Renderer + URP Pipeline Asset, assign it under Project Graphics and each quality tier, then commit the generated settings/assets. This editor-generated asset is currently missing; until then the greybox uses a shader fallback.
4. Open `Assets/Scenes/OriginWorld.unity` and enter Play. Desktop: WASD/arrows, hold right mouse to orbit, Space to jump, Shift to run, E to use. Touch: left drag to move, right drag to look; lower-right Use/Jump and upper-right Run zones.
5. Run EditMode tests via Test Runner. Build Android only after verifying build settings, target SDK, device compatibility and performance on hardware.

## Project documents

- [Feasibility audit](Docs/FEASIBILITY.md)
- [Game Design Document](Docs/GDD.md)
- [Technical Design Document](Docs/TDD.md)
- [Milestone roadmap](Docs/ROADMAP.md)
- [Known issues](Docs/KNOWN_ISSUES.md)
- [Development log](Docs/DEVLOG.md)
- [Asset/license manifest](ASSET_MANIFEST.csv)
