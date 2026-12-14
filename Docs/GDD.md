# PROJECT ORIGIN — Game Design Document (foundation draft)

**Genre:** Third-person open-world action adventure
**Primary platform:** Android
**Working title:** PROJECT ORIGIN
**Status:** First playable foundation; all names, story beats, and visuals are original working concepts.

## High concept

In the wind-scoured basin of **Aru**, a young Wayfinder follows a signal that appears only when ancient stone, water, and living memory fall into resonance. The player reconnects scattered communities by listening to places, restoring dormant pathways, and deciding which fragments of the past should be shared. Conflict is expressed through fictional, non-graphic resonance encounters: read patterns, redirect pulses, create safe openings, and calm unstable echoes rather than imitate real-world weapons.

## Player promise and pillars

1. **Read the landscape:** distant silhouettes, sound, weather, and traces tell you where to go without a cluttered minimap.
2. **Move with intent:** responsive camera-relative travel, short climbs, jumps, careful drops, and accessible touch controls.
3. **Interact by understanding:** each place has a legible rule; observation and environmental manipulation solve encounters and puzzles.
4. **Reweave a living world:** discoveries, people, regional access, and local events respond to prior actions.
5. **A quiet cinematic journey:** grounded scale, warm mineral colors, long sightlines, restrained effects, and original sound motifs.

## Setting, regions, and history

The **Aru Basin** was shaped around a network of natural **Resonance Wells**, geological formations that retain patterned vibration. The old **Confluence Compact** used these wells to coordinate water routes and seasonal crossings. A long-ago event called **The Stillening** silenced many links; its cause is intentionally uncertain at the start. Present-day communities built different practices around the same phenomenon. No real cultures, sacred symbols, or existing fictional universes are copied; cultural references need research and sensitivity review before production.

Planned connected regions (content target, not yet built):

- **Saltgrass Basin / First Light** — tutorial basin, causeway, first Resonance markers; muted sage, chalk, oxidized teal.
- **Glasswind Escarpment** — wind-carved shelves and hanging paths; traversal and line-of-sight puzzle region.
- **Morrowfen** — shallow wetlands, reed settlements, water-level and reflection puzzles.
- **Cinder Orchard** — mineral grove and sheltered farming community; sound, timing, and social quest chain.
- **The Underwell** — interior / subterranean converging routes, late-game interpretation of the Stillening.

Regions should connect through authored gateways and background additive loading. No seamless-world claim is made. Each region needs at least one hub, one vertical landmark, one optional discovery trail, one NPC-led quest chain, one environmental puzzle, and an event that changes after resolution.

## First-session slice

- Spawn at the causeway in First Light, learn movement and camera, follow the visible/cyan signal.
- Study the First Resonance marker with the contextual action; a profile discovery persists locally.
- Reach the Watcher Stone as a secondary optional discovery.
- Return to a future settlement / NPC hub (not yet implemented) to convert discoveries into a quest reward and open a route.

The current greybox implements movement, camera orbit, jump, sprint, look-to-interact markers, a minimal objective/HUD, and local discovery persistence. It does **not** yet contain authored terrain, animation, NPCs, dialogue, a quest, combat/encounters, or region streaming.

## Core loop and progression

Explore → notice a trace → approach / traverse → observe and interact → resolve a puzzle or fictional encounter → record a discovery / complete an objective → gain a **Resonance Thread** → open a route or learn an ability → revisit altered locations.

Progression is planned as a small, understandable constellation of three ability families: **Attune** (reveal patterned traces), **Carry** (hold/transport a short-lived pulse), and **Harmonize** (stabilize linked objects). Ability upgrades expand options rather than raw damage. No pay-to-win, energy timers, loot boxes, or mandatory online service.

## Encounters and puzzle rules

- Encounters communicate safe/active states with color, sound, and animation, offer generous reaction windows, and use fictional pulses / echoes only.
- Puzzles present a discoverable rule before requiring execution. Optional hint tiers can be enabled from accessibility settings. Resetting a puzzle must be safe and quick.
- Fail states should reposition or reset components, not punish with graphic violence or loss of long-term progress.

## Characters and tone

The protagonist is a customizable, mostly silent Wayfinder. Planned NPCs: **Sena**, a route-keeper; **Iri**, an apprentice listener; and **Tovan**, a settlement gardener. These are draft names/roles only. NPCs need authored schedules, greeting/quest states, and readable reactions before they count as complete. Tone is reflective, hopeful, curious, and occasionally tense; environmental history is conveyed through spaces, objects, sound, and optional dialogue.

## Mobile UX and accessibility

Landscape orientation; left virtual stick; right drag camera; discrete Jump, Run, and Use zones; large objective card and interaction prompt. Sensitivity and control scale must be adjustable. Planned settings: camera inversion, left-handed layout, reduced camera acceleration, subtitle size/background, color-safe interaction cues, haptic toggle, and hint level. HUD scale is already clamped to screen height; production UI must move to authored Canvas/UI Toolkit and be validated across aspect ratios and safe areas.

## Art and audio direction

Stylized-realistic material response with restrained detail density suitable for mobile. Broad value grouping and silhouette readability take priority over texture microdetail. Palette transitions by region; cyan is reserved for readable resonance cues, not every interactable. Current primitives/materials are a greybox only. Audio should layer wind, distant water, cloth/footsteps, and original tonal motifs; no licensed music or voice is assumed.

## Content quality gates

A region is not considered complete until traversal, boundaries, landmark readability, collision, lighting, NPC/quest integration, localization hooks, save/load behavior, mobile frame-time, and accessibility are reviewed together. All story/assets remain original and source/licensing are tracked in `ASSET_MANIFEST.csv`.
