# Known issues and validation gaps

## Critical release blockers
- No Unity Editor/CLI, Android SDK/NDK, Java, emulator, or Android device was available in the audited environment. C# compilation, Unity scene import, test execution, APK/AAB creation and device behavior are unverified.
- URP 14.0.11 is declared but no pipeline/renderer asset is assigned. The project may run with the built-in renderer until configured in a verified Unity editor.
- ProjectVersion is a chosen intended LTS patch, not an editor installation detected in the environment. Confirm exact availability and package compatibility.

## Current milestone limitations
- Scene is a minimal bootstrap anchor. The actual world is procedurally spawned primitive geometry, not authored terrain or production-ready art.
- No animation controller or locomotion animations; player body is a static placeholder capsule.
- Touch input now assigns each active finger an independent role for movement, look, sprint, jump, or interaction; simultaneous input is source-implemented but has not been exercised in Unity or on a device. Screen safe areas, left-handed layout, remapping, adjustable HUD scale, and device matrix remain unvalidated.
- Camera sensitivity is exposed through `SensitivityDegreesPerScreen` / `SetSensitivity` and persisted locally. The upward-swipe sign is explicit in code; user feel and platform axis behavior still need device verification.
- Camera collision now filters the player hierarchy and constrains the smoothed result with a second sphere cast to reduce wall/corner clipping. This is source-level only; wall/corner cases require PlayMode and device validation.
- On-screen controls/HUD use IMGUI (`OnGUI`) placeholders, not production Canvas/UI Toolkit.
- Interaction uses a center ray; no focus cycling or accessibility alternative yet.
- Save supports discovery IDs only. Five EditMode persistence tests are authored for defaults, recording/duplicates, JSON round-trip, malformed data recovery, and newer-schema read-only protection; they are not run. Atomic writes and migration testing remain needed before profile data grows.
- Runtime greybox objects are parented under the bootstrap root, repeated colors share cached materials, and owned materials are destroyed with that root. Cleanup/resource behavior is not Unity-profiled.
- Performance monitor reports sampled FPS and installed RAM; it is not a profiler and the proposed Android budgets are not measured.
- No quest, NPC, dialogue, inventory, ability, encounter, audio, settings, region streaming, or environmental puzzle system is implemented in M1.
- Lighting is a single runtime directional light; no baked GI, reflection probes, LODs, occlusion baking, or real Android performance qualification.
