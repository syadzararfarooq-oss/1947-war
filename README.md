# 1947 WAR — Pakistan vs India RTS

A mobile-first fictional real-time strategy game inspired by classic base-building RTS games.

## Target
- Engine: Unity LTS / C#
- Platform: Android, optimized first for Redmi A5-class hardware (4 GB RAM)
- Camera: top-down / isometric RTS
- Controls: touch selection and tap-to-move
- Initial campaign factions: Pakistan and India as fictional game factions

## Game design
- [Full Game Content Bible](docs/GAME_CONTENT_BIBLE.md): faction identities, uniforms, unit roster, fictionalized weapons and artillery, maps, base building, AI, and both campaign outlines.
- [40-Mission Campaign & Faction Rosters](docs/FACTIONS_AIR_FORCE_AND_20_MISSIONS.md): 20 Pakistan missions + 20 India missions; each targets 15–20 minutes of active gameplay.
- [Global Skirmish & Alliance Mode](docs/GLOBAL_SKIRMISH_AND_ALLIANCE_MODE.md): planned 195-country directory, customizable country-vs-country/team matches, alliance creation, AI allies, configurable diplomacy and HQ-destruction victory.
- Geographic map direction: accurate Pakistan–India strategic geography and recognizable real regions; mission battlefields remain fictional game layouts.
- [Project Plan](docs/PROJECT_PLAN.md): architecture, development phases and delivery principles.

## Phase 1 — RTS foundation
- [x] Repository initialized with architecture and prototype scripts
- [x] Team identity and unit movement model
- [x] Tap-to-select and drag-box selection
- [x] Tap ground to issue move orders
- [x] Starter RTS camera controller (two-finger pan/pinch; Editor mouse controls)
- [x] Team resource bank and basic FIFO production queue scripts
- [x] Capturable building ownership, Engineer capture interaction and finite resource node scripts
- [x] Unit health and explicit-target combat starter scripts
- [ ] Unity scene, prefabs, terrain and Android build settings
- [ ] Device profiling and playtest

## Planned phases
1. RTS foundation: camera, selection, movement, health and basic combat
2. Base building, resources and production queues
3. Faction unit rosters, visual identity and balancing
4. AI skirmish opponent and combat objectives
5. Maps, campaign missions, UI, audio and progression
6. Android optimization, QA and release
7. Global Skirmish foundation and alliance/team play
8. Country directory and staged regional faction packs
9. Advanced alliance options; multiplayer only after separate networking and QA gates

Source scaffolding and game design specifications are committed. Camera, resource, production, Engineer capture and resource-node scripts are now added as code foundations; they are not yet wired into a Unity scene or validated by a Unity build. A verified APK requires Unity scene setup, Android build and device testing. No APK is claimed until those checks pass. Global Skirmish and all-country army content are planned specifications, not yet implemented gameplay.
