# PROJECT ORIGIN — milestone roadmap

Status markers: **Done (source-authored only)**, **Blocked on Unity/device validation**, **Planned**. No milestone is considered release-complete from this sandbox alone.

| Milestone | Outcome / exit criteria | Status |
|---|---|---|
| M0 — Studio initialization | Audit, feasibility, GDD/TDD, folder/system map, policies, roadmap, known issues, persistent dev log. | Done; reports included. |
| M1 — Integrated playable foundation | Unity skeleton; bootstrap-generated 3D basin; camera-relative movement/jump/run; mobile touch + desktop input; interactable discoveries; versioned local save seam; HUD/performance readout; source checks. | Source authored. Unity import/compile, EditMode test, actual touch and Android run are blocked by missing tooling. |
| M1.1 — Editor hardening | Verify pinned editor/package versions, generate/assign URP asset + quality tiers, fix import/compiler findings, establish reproducible Android build and device baseline. | Blocked on Unity + Android tool install. |
| M2 — Interaction and first quest | Replace HUD with responsive Canvas; event contracts; quest state machine/objectives/rewards; first NPC conversation; deterministic quest/save tests. | Planned; next dependency-ready source milestone after M1 editor validation. |
| M3 — Traversal and puzzle slice | Climb/vault authored traversal, checkpoints, Attune/Carry/Harmonize puzzle loop, hints/accessibility, animation adapters, sound cues. | Planned. |
| M4 — First authored region | Production art pass for First Light; terrain/paths/landmarks/interior; authored NPC schedule and quest chain; discovery log; baked lighting and LODs. | Planned; requires original/licensed assets. |
| M5 — Region and world services | Additive region scenes, manifests, async transitions, unload/recovery tests, event updates and robust save migrations. | Planned. |
| M6 — Narrative and content breadth | Additional distinct regions, NPC cast, mission/puzzle chains, optional discoveries, world-state consequences. | Planned. |
| M7 — Android optimization and accessibility | Profile real low-end device, budgets and quality tiers, memory/thermal work, safe-area layouts, remapping, subtitles, performance regressions. | Planned; device required. |
| M8 — Release candidate | Content complete, localization and legal audit, crash/error handling, migration QA, package/signing, store assets, reproducible Android AAB, no critical bugs. | Planned; no release claims until evidence exists. |

## Next dependency-ready work

After the Unity editor is available, first validate import/scene structure and URP assignment. If that remains externally blocked, continue source work on an event-driven quest state machine and tests while keeping implementation independent of scene assets. Avoid creating production world content until movement/camera, mobile layout and device budgets are observed on hardware.
