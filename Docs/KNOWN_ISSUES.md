# Known issues and validation gaps

## Critical release blockers
- No Unity Editor/CLI, Android SDK/NDK, Java, emulator, or Android device was available in the audited environment. C# compilation, Unity scene import, test execution, APK/AAB creation and device behavior are unverified.
- URP 14.0.11 is declared but no pipeline/renderer asset is assigned. The project may run with the built-in renderer until configured in a verified Unity editor.
- ProjectVersion is a chosen intended LTS patch, not an editor installation detected in the environment. Confirm exact availability and package compatibility.

## Current milestone limitations
- Scene is a minimal bootstrap anchor. The actual world is procedurally spawned primitive geometry, not authored terrain or production-ready art.
- No animation controller or locomotion animations; player body is a static placeholder capsule.
- Mobile controls are a first-pass touch adapter. Screen safe areas, left-handed layout, adjustable sensitivity/scale, touch conflict handling and device matrix are not validated.
- On-screen controls/HUD use IMGUI (`OnGUI`) placeholders, not production Canvas/UI Toolkit.
- Interaction uses a center ray; no focus cycling or accessibility alternative yet.
- Save supports discovery IDs only. Newer schemas are read-only and malformed saves get a recovery copy, but atomic writes, retained backup policy, and migration tests are needed before profile data grows.
- Performance monitor reports sampled FPS and installed RAM; it is not a profiler and the proposed Android budgets are not measured.
- No quest, NPC, dialogue, inventory, ability, encounter, audio, settings, region streaming, or environmental puzzle system is implemented in M1.
- Lighting is a single runtime directional light; no baked GI, reflection probes, LODs, occlusion baking, or real Android performance qualification.
