# 1947 WAR — Pakistan vs India RTS

A mobile-first fictional real-time strategy game inspired by classic base-building RTS games.

## Target
- Engine: Unity LTS / C#
- Platform: Android, optimized first for Redmi A5-class hardware (4 GB RAM)
- Camera: top-down / isometric RTS
- Controls: touch selection and tap-to-move

## Current development focus\n- **Skirmish-first:** active work is focused on offline customizable Skirmish mode. The 20 Pakistan + 20 India story campaigns are deferred, not deleted. See [Skirmish-first scope](docs/SKIRMISH_FIRST_SCOPE.md).\n\n## Game design
- [Full Game Content Bible](docs/GAME_CONTENT_BIBLE.md)
- [40-Mission Campaign & Faction Rosters](docs/FACTIONS_AIR_FORCE_AND_20_MISSIONS.md): archived/deferred scope; 20 Pakistan missions + 20 India missions are not part of the current active build.
- [Global Skirmish & Alliance Mode](docs/GLOBAL_SKIRMISH_AND_ALLIANCE_MODE.md): planned 195-country directory, customizable country-vs-country/team matches, alliance creation, AI allies and configurable diplomacy.
- [Project Plan](docs/PROJECT_PLAN.md)
- [Save & Continue System](docs/SAVE_SYSTEM.md): three local save slots and the current persistence integration/pending work.

## Skirmish code foundations added\n- Skirmish match-settings ScriptableObject with validation for slot count, teams, Solo vs AI, unit cap and optional rules.\n- Initial country catalog marks Pakistan and India as playable and other sample entries as directory placeholders only.\n\n## Implemented code foundations
- RTS camera, selection, movement and team identity.
- Resource bank, finite resource nodes, harvester collection and FIFO production queue.
- Capturable buildings, Engineer capture, unit health and explicit-target combat.
- Main Command Centre victory condition, basic skirmish AI and building placement validation.
- Construction progress component.
- Save system foundation: three local JSON save slots, scene reload/restore, unit position/move orders, unit health and faction credits.

## Important status
These are source-code foundations and design specifications, not a complete playable game. Save/load still needs production queue, building, mission and runtime-spawn persistence plus save-slot UI and Unity integration. Campaign missions, faction rosters, maps, menus, audio, multiplayer and all-country army content are not yet complete playable gameplay.

No Unity compilation, Android APK build or Redmi A5 device test has been verified. Do not treat the repository as release-ready until Unity scene/prefab integration, automated checks, Android build and device QA have passed.
