# Development log

## 2026-12-14 — M0 audit and M1 foundation source pass
- Inspected repository and environment: clean one-file starter repository; Python 3.11.2 and Git 2.39.5 available; Unity, Android SDK tools, Java, .NET absent.
- Chose Unity 2022.3.62f1 intended LTS baseline and URP 14.0.11; these are project choices and remain to be verified in Unity Package Manager.
- Added project settings/package manifest, build scene anchor, source assembly and Editor test assembly.
- Implemented runtime greybox bootstrap, third-person CharacterController motor, orbit camera, touch/keyboard adapter, interaction contract/scanner, discovery marker and versioned local JSON save seam, temporary HUD and sampled performance overlay.
- Added GDD, TDD, feasibility, roadmap, known issues, asset policy and build/test notes.
- Validation: `python3 Tools/validate_project.py` passed project-structure/source-marker checks; `git diff --check` and lightweight C# delimiter sanity passed. These are not compiler/tests. No Unity import, C# compile, Unity test, Android build, or device test is possible here; no such success is claimed.
- Next: validate import, compilation, EditMode tests, URP assignment, and device behavior when Unity + Android tooling are available.

## 2026-12-14 — M1.1 source hardening
- Replaced touch movement/look/sprint sentinel variables with per-finger role tracking. Separate fingers can now hold movement, camera look, and sprint while pressing jump/use independently; ended/canceled fingers are released by role.
- Defined touch look as normalized per-frame viewport deltas. Camera rotation no longer multiplies those deltas by frame time; upward swipe decreases Unity Euler X pitch (looks up). Exposed `SensitivityDegreesPerScreen` / `SetSensitivity`, clamped to a safe range and locally persisted.
- Reworked camera obstruction handling to filter the player/camera hierarchy, use a non-allocating sphere-cast buffer, apply skin distance, and collision-constrain the damped result to reduce corner tunneling.
- Parent-generated runtime objects under the persistent bootstrap root. Cache one runtime material per greybox color and destroy owned materials when the root is destroyed.
- Expanded save EditMode test source for fresh defaults, recording/duplicate IDs, JSON round-trip, malformed data recovery, and future-schema read-only preservation; tests restore prior PlayerPrefs values. Added camera math tests for upward-swipe pitch direction and pitch limits. Unity Test Runner is unavailable here; all tests are authored, not executed.
- Expanded the Python structural validator to check package pins, assembly references, Android settings, scene path/GUID integrity, required source markers, test coverage, and documents.
- Validation: Python structural validator passed; `git diff --check` passed. No Unity compilation/import, NUnit execution, Android build, camera collision simulation, or device touch test was possible in this environment.
- Next: M1.1 editor/device validation only; do not begin a large new gameplay system until these foundation checks are complete.
