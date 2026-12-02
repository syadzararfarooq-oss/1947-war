# 1947 WAR — Pakistan vs India RTS

A mobile-first fictional real-time strategy game inspired by classic base-building RTS games.

## Target
- Engine: Unity LTS / C#
- Platform: Android, optimized first for Redmi A5-class hardware (4 GB RAM)
- Camera: top-down / isometric RTS
- Controls: touch selection and tap-to-move

## Game design
- [Full Game Content Bible](docs/GAME_CONTENT_BIBLE.md)
- [40-Mission Campaign & Faction Rosters](docs/FACTIONS_AIR_FORCE_AND_20_MISSIONS.md): 20 Pakistan missions + 20 India missions; each targets 15–20 minutes of active gameplay.
- [Global Skirmish & Alliance Mode](docs/GLOBAL_SKIRMISH_AND_ALLIANCE_MODE.md): planned 195-country directory, customizable country-vs-country/team matches, alliance creation, AI allies and configurable diplomacy.
- [Project Plan](docs/PROJECT_PLAN.md)
- [Save & Continue System](docs/SAVE_SYSTEM.md): three local save slots and the current persistence integration/pending work.

## Implemented code foundations
- RTS camera, selection, movement and team identity.
- Resource bank, finite resource nodes, harvester collection and FIFO production queue.
- Capturable buildings, Engineer capture, unit health and explicit-target combat.
- Main Command Centre victory condition, basic skirmish AI and building placement validation.
- Construction progress component.
- Save system foundation: three local JSON save slots, scene reload/restore, unit position/move orders, unit health and faction credits.

## Important status
These are source-code foundations and design specifications, not a complete playable game. Save/load still needs production queue, building, mission and runtime-spawn persistence plus save-slot UI and Unity integration. Campaign missions, faction rosters, maps, menus, audio, multiplayer and all-country army content are not yet complete playable gameplay.

No Unity compilation, Android APK build or Redmi A5 device test has been verified. Do not treat the repository as release-ready until Unity scene/prefab integration, automated checks, Android build and device QA have passed.
