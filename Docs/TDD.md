# PROJECT ORIGIN — Technical Design Document (foundation draft)

## 1. Goals and constraints

- Unity 2022.3 LTS baseline, C#, URP package; offline-first, Android first.
- Modular gameplay code and content-first extension points; no paid packages or cloud dependency.
- Runtime greybox is intentionally generated from primitive objects to keep the seed project dependency-free.
- Current input uses Unity's legacy `Input` API (Active Input Handling = Both) to minimize package risk and support desktop iteration; replace behind the input boundary with Input System actions after editor/device verification.

## 2. Proposed project tree

```text
Assets/
  Scenes/                 OriginWorld (bootstrap anchor scene)
  Settings/               URP asset, renderer, quality profiles (pending editor setup)
  Scripts/
    Bootstrap/             runtime initialization and world composition
    Input/                 device-to-action adapter / control layout
    Player/                motor, camera, animation adapter
    Interaction/           interactable contract and scanner
    World/                 region, discovery, streaming and event systems
    NPC/                   actor state, schedules, perception
    Dialogue/              nodes, presentation, localization
    Quests/                definitions, objective graph, state machine
    Inventory/             item definitions, collections, rewards
    Progression/           abilities, unlock rules, profile state
    Encounters/             fictional resonance encounter state machines
    Persistence/            versioned local profile and migrations
    UI/                    HUD, menus, settings, accessibility
    Audio/                  routing, ambience and cues
    Performance/            budget telemetry and quality profiles
  Prefabs/                 authored player, NPC, props, interaction prefabs
  Materials/ Models/ Textures/ Audio/ VFX/ AddressableAssetsData/
  Tests/                   EditMode and PlayMode test assemblies
Docs/                      GDD, TDD, feasibility, roadmap, known issues, dev log
Packages/manifest.json     pinned package dependencies
ProjectSettings/           editor, player, graphics and build configuration
Tools/                     source-level validation and build helpers
```

Folders beyond the initial scripts are planned extension points; they do not imply those systems are implemented.

## 3. System boundaries / dependency map

```text
Bootstrap -> World composition -> Region/scene services
Bootstrap -> Player (Motor -> Input snapshot; Motor -> Camera orientation)
Player -> Interaction scanner -> IInteractable implementations
Interaction -> Quest event bus / discovery service (next milestone)
Quest definitions -> Quest state machine -> Progression / Inventory rewards
NPC actor -> Dialogue session -> Quest acceptance/turn-in
World region manager -> Addressables async load/unload -> encounter, NPC, location content
Save service <-> profile data (quests, discoveries, inventory, abilities, settings)
UI -> read-only presentation facades; input commands -> system interfaces
Performance monitor -> telemetry; quality policy -> URP/LOD/AI update settings
Audio service <- gameplay events; does not own gameplay state
```

Rules: systems communicate through narrow interfaces/events; content definitions are ScriptableObjects; runtime state is owned by services, not ScriptableObjects. Scene-specific systems are injected/configured by bootstrap. Avoid static mutable global managers except the current save facade, which is a temporary simple offline profile seam. UI must not mutate internal quest state directly.

## 4. Implemented foundation

- `WorldBootstrap`: before-first-scene startup builds one small greybox, daylight, player, camera, two markers, HUD, and performance HUD. `Application.targetFrameRate` starts at 30. Runtime-created material/geometry are temporary and should become authored assets/prefabs.
- `PlayerInputReader`: keyboard/mouse and per-finger touch roles for left drag movement, right drag look, held run, jump, and use. Touch deltas are normalized by viewport dimensions and independent across fingers; safe-area/remapping validation is still pending.
- `ThirdPersonMotor`: CharacterController planar movement, camera-relative direction, smooth heading, sprint, jump and gravity.
- `ThirdPersonCamera`: orbit and pitch clamp; public `SensitivityDegreesPerScreen` / `SetSensitivity` API with PlayerPrefs persistence; non-allocating sphere casts ignore the player hierarchy and constrain both desired and damped camera positions.
- `IInteractable` + `InteractionScanner`: forward raycast and prompt/action contract.
- `ResonanceMarker`: records a stable discovery id and simple feedback.
- `SaveService`: JSON in PlayerPrefs with schema version 1, explicit migration seam, read-only refusal for newer schemas, and first-recovery-copy retention on parse/migration failure; not cloud synced or encrypted. Atomic writes and migration tests remain needed before release.
- `WorldBootstrap`: runtime objects share cached materials by color, are parented below the persistent runtime root, and owned materials are released when the root is destroyed.
- Editor test source covers fresh profile, discovery/duplicate handling, JSON round-trip, malformed recovery, future-schema preservation, and camera pitch sign/clamps. It has not been executed without Unity.
- `OriginHUD` / `PerformanceMonitor`: temporary immediate-mode HUD, half-second FPS sampling and device RAM reporting; diagnostic only, no profiler substitute.

## 5. World streaming strategy

Use additive region scenes orchestrated by a `WorldRegionService` with a lightweight region manifest. Keep a compact persistent bootstrap/player/profile scene; asynchronously load the current region and a small transition neighbor. Use Addressables only after a justified package/content catalog is tested; initial alternative is additive scenes plus built-in async scene APIs. Define region entry/exit anchors, stable IDs, save boundaries, ownership, unload cleanup, and recovery for missing bundles. Never claim seamless transitions until observed on target hardware. Stream distance, memory, and concurrent loads are device-tier configurable.

## 6. Save schema and migration

Versioned JSON `OriginSaveData` is the minimum local save container. Production schema should add player checkpoint, quest/objective state, discoveries, inventory, ability ranks, settings, and completed world-event IDs. Migrations run serially (`vN -> vN+1`) on a copy, validate ranges/IDs, write a backup before replacing the active profile, and never silently downgrade or overwrite a newer schema. Save checkpoints after meaningful transactions and on app pause/quit; handle storage failure and interrupted writes. Add migration/corrupt-save tests before adding data fields. Current code only stores discoveries and is not release-grade save/load.

## 7. Performance envelope (initial targets, must profile)

| Budget | Baseline target on declared low-end Android device | Notes |
|---|---:|---|
| Frame pacing | 30 FPS; 33.3 ms frame | 60 FPS opt-in tier only after device measurement. |
| CPU main thread | <= 20 ms sustained | Leave margin for OS/thermal variance; profile p95 and spikes. |
| GPU | <= 28 ms at 30 FPS | Dynamic render scale; mobile-friendly URP renderer. |
| App memory | <= 700 MB steady-state target | Keep below device pressure; actual floor determined by test devices. |
| Draw calls | <= 250 visible opaque + transparent draws baseline | Material consolidation/instancing; confirm on device. |
| Shadow casters | <= 2 directional cascades / carefully capped distance | Low tier may use one cascade or no real-time shadows. |
| Visible environment | region-local; initial greybox < 100 visible primitives | Do not infer production scene performance from this. |
| Managed allocations | no per-frame gameplay GC after warmup | Profile allocations, pooling for recurring effects/actors. |

Quality tiers: Low (reduced render scale, short shadows, sparse vegetation, smaller textures), Balanced (30 FPS baseline), High (higher scale, longer shadows, denser foliage), and optional 60 FPS mode only where thermal and frame-time evidence support it. Use ASTC where broadly supported with ETC2 fallback; LODs, static batching/instancing, occlusion and baked lighting where justified. Monitor thermal state with platform APIs only after device validation. These are engineering targets, not measured results.

## 8. Asset, package, and licensing policy

No third-party art/audio assets are included. Greybox geometry is generated in source using Unity primitives and is visibly temporary. Keep an asset manifest with source, author, license, attribution, import settings, dependencies, and modifications. Prefer commissioned/original assets or verified permissive licenses; store license text and provenance. Audit fonts, sound libraries, shaders, package transitive dependencies, and platform SDK terms before shipping. No paid service/plugin or external account is required for the current build.

## 9. Build and test strategy

1. Install the pinned Unity LTS with Android modules; open the project and let Package Manager resolve URP/Test Framework.
2. Generate a verified URP Forward renderer/pipeline asset in the editor and assign in Graphics + all quality levels; record exact editor/package versions. The committed project currently declares URP but has not yet committed this editor-generated asset.
3. Run Unity EditMode tests, then PlayMode smoke tests for bootstrap, movement, touch action mapping, interaction and persistence. Validate scene/build-settings import.
4. Android Build Settings: Android, IL2CPP, ARM64 (review ARMv7 need), Vulkan + tested OpenGL ES fallback; landscape; ARM64 native plugin audit. Produce APK for local test and AAB only after signing/release review.
5. Test clean install, update migration, pause/resume, memory pressure, thermal throttling, orientation/safe areas, multiple aspect ratios, low-end device and a 60 Hz-capable device.
6. Record device model/OS, build hash, test duration, average/p95 frame time, memory, thermal state and crash logs. Never treat Editor FPS as device evidence.

## 10. Risk register

- **Tooling unverified:** no Unity or Android build tools in this sandbox. Gate release work on a real editor and Android device.
- **URP setup absent:** package exists in manifest; pipeline asset not yet generated/assigned. Rendering may use Unity's default pipeline until setup.
- **Runtime world is primitive greybox:** no art, animation, authored collision design, or lighting bake.
- **Immediate-mode HUD and legacy touch adapter:** suitable only for first loop; safe areas, UI event semantics, scaling, remapping and accessibility are incomplete.
- **Persistence is narrow:** current save supports discovered marker IDs only; future schema handling needs preservation/backup work.
- **Scope:** NPC, quest, world streaming, audio, settings, localization, richer tests and performance evidence remain milestones.
