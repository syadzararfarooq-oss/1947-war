# 1947 WAR — Pakistan vs India RTS

A mobile-first fictional real-time strategy (RTS) game inspired by classic base-building RTS games.

## Target
- Engine: Unity LTS / C#
- Platform: Android, optimized first for Redmi A5-class hardware (4 GB RAM)
- Camera: top-down / isometric RTS
- Controls: touch selection, tap-to-move and mobile camera gestures

## Current development focus
- **Skirmish-first:** active work is focused on offline customizable Skirmish mode.
- The previous Pakistan 20-mission and India 20-mission campaign lists have been removed.
- No replacement campaign or mission count has been chosen; future story content will be planned separately.

## Game design
- [Full Game Content Bible](docs/GAME_CONTENT_BIBLE.md)
- [Faction Rosters, Air Forces & Map Concepts](docs/FACTIONS_AIR_FORCE_AND_20_MISSIONS.md): faction/unit concepts and candidate map themes only; no campaign mission list.
- [Global Skirmish & Alliance Mode](docs/GLOBAL_SKIRMISH_AND_ALLIANCE_MODE.md): planned country directory, customizable country-vs-country/team matches, alliance creation, AI allies and configurable diplomacy.
- [Project Plan](docs/PROJECT_PLAN.md)
- [Save & Continue System](docs/SAVE_SYSTEM.md): three local save slots and current persistence integration/pending work.

## Skirmish code foundations
- Skirmish match-settings ScriptableObject with validation for slot count, teams, Solo vs AI, unit cap and optional rules.
- Initial country catalog marks Pakistan and India as playable and other sample entries as directory placeholders only.
- RTS camera, selection, movement and team identity.
- Resource bank, finite resource nodes, harvester collection and FIFO production queue.
- Capturable buildings, Engineer capture, unit health and explicit-target combat.
- Main Command Centre victory condition, basic Skirmish AI and building placement validation.
- Construction progress component.
- Save system foundation: three local JSON save slots and basic participant persistence.

## Important status
These are source-code foundations and design specifications, not a complete playable game. Save/load still needs production queue, building, mission/match and runtime-spawn persistence plus save-slot UI and Unity integration. Faction rosters, maps, menus, audio, multiplayer and all-country army content are not yet complete playable gameplay.

No Unity compilation, Android APK build or Redmi A5 device test has been verified. Do not treat the repository as release-ready until Unity scene/prefab integration, automated checks, Android build and device QA have passed.
