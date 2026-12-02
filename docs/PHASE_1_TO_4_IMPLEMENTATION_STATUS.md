# Phases 1–4 Implementation Status

This report separates committed source code and design specifications from features integrated and verified in a playable Unity build. A GitHub commit alone is not a Unity acceptance test.

## Phase 1 — RTS foundation

### Source code present
- RTS camera controller with mobile two-finger pan/pinch and Editor mouse controls.
- RTS input controller for friendly-unit tap selection, drag-box selection and ground move orders.
- Unit team identity, selection and basic movement.
- Unit health, damage, repair and destruction state.
- Explicit-target combat with range and shot cooldown.
- Main Command Centre victory resolver for win/draw.

### Still required
- Unity LTS project/scene, terrain, camera and colliders.
- Unit/building prefabs and Inspector references.
- Confirm Active Input Handling supports current legacy UnityEngine.Input calls.
- Compile in chosen Unity LTS; run selection, movement, combat and HQ-destruction tests.
- Android build and Redmi A5 profiling.

**Status:** Starter source code committed; Unity integration and acceptance tests pending.

## Phase 2 — Economy and base

### Source code present
- Team resource bank and FIFO production queue.
- Finite resource-node component and harvester collection loop.
- Capturable-building ownership and Engineer capture interaction.
- Building placement validation and construction lifecycle (progress, pause, cancel, completion).
- Save-state support for production queue, construction progress, building ownership, resource deposits and faction credits.

### Still required
- Economy UI and resource/harvester scene wiring.
- Construction prefab wiring, progress UI and completed-building collider/visual validation.
- Production building/prefab wiring, queue UI and spawn-point validation.
- Engineer repair and mission-enabled bridge-repair integration.
- Stable save IDs assigned in scenes and save/load UI.
- Automated and in-scene economy/capture/construction/save tests.

**Status:** Core source components committed; complete base-building gameplay and scene integration pending.

## Phase 3 — Faction and unit roster

### Design specification present
- Pakistan and India fictional faction concepts, unit rosters, air-force roles and campaign outlines are documented.
- Special Forces concepts are described in game design documents.

### Still required
- Data-driven faction/unit definitions, unit prefabs, faction selection UI and visual/audio assets.
- Unit roles, costs, counters, abilities and balance implementation.
- Air units, animations, voice lines and touch ability controls.
- Roster validation and performance profiling on target hardware.

**Status:** Design/specification stage; playable faction roster not complete.

## Phase 4 — Opponent AI

### Source code present
- BasicSkirmishOpponentAI: periodic lightweight orders for one AI team, restricted to explicitly supplied known enemy targets.

### Still required
- AI economy, base construction, production decisions, scouting, defence, attack waves and difficulty profiles.
- Visibility/fog-of-war integration and target refresh.
- Scene wiring and Unity play-mode tests.

**Status:** First AI prototype committed; full opponent AI and gameplay testing pending.

## Save & Continue — separate cross-phase system

### Source code present
- Three local JSON save slots under Unity persistentDataPath.
- Scene reload and restoration for registered save participants.
- Unit transform/move order, health, credits, production queue, construction progress, building ownership and resource-node depletion are serializable.

### Still required
- Save-slot menu UI, timestamps/previews, confirmation prompts and autosave policy.
- Stable unique IDs for every participant; recreate runtime-spawned entities before restoring their saved state.
- Campaign/mission objectives, unlocks, match configuration and alliance state persistence.
- Round-trip tests, app-restart tests and Android device QA.

**Status:** Persistence code foundation committed; not yet a complete or tested in-game save feature.

## Cross-phase release gate

Do not mark any phase 100% complete until scene/prefab wiring, compile checks, automated tests where practical, manual gameplay checks and target-device checks have passed. No APK is ready until an Android build is produced and tested on the Redmi A5.

## Cloud build readiness (free-first)

- Unity source scripts and design documents are present.
- A complete Unity project scaffold is still absent: `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`, scenes and prefab assets.
- A cloud build cannot compile the game reliably until the project scaffold and exact Unity LTS version are committed.
- Android Build Support (SDK/NDK + OpenJDK) must be available in the build environment.
- Unity Personal licensing must be configured through the user's own Unity account and protected GitHub secrets or a supported license-file flow. Never commit license files, passwords or API keys.
- Add a compatible GameCI workflow and retain APK artifacts. Check free GitHub Actions usage limits before repeated builds.

**Cloud-build status:** Planning/documentation only. No Unity license has been activated, no cloud build has run, and no APK exists.
