# Phases 1–4 Implementation Status

This file separates committed source code and design specifications from features that are integrated and verified in a playable Unity build. A GitHub commit alone is not a Unity acceptance test.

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
- Confirm the project's Active Input Handling setting supports the current legacy UnityEngine.Input calls.
- Compile in the chosen Unity LTS version; run selection, movement, combat and HQ-destruction tests.
- Android build and Redmi A5 profiling.

**Status:** Starter source code committed; Unity integration and acceptance tests pending.

## Phase 2 — Economy and base

### Source code present
- Team resource bank.
- FIFO production queue.
- Finite resource-node component.
- Capturable-building ownership and Engineer capture interaction.

### Still required
- Economy UI and resource/harvester scene wiring.
- Construction prefab wiring, progress UI, and validation of completed-building colliders/visuals.
- Production building/prefab wiring, queue UI and spawn-point validation.
- Engineer repair and mission-enabled bridge-repair integration.
- Automated and in-scene economy/capture tests.

**Status:** Core component prototypes committed (including harvester collection, placement validation and construction lifecycle); complete base-building gameplay and scene integration pending.

## Phase 3 — Faction and unit roster

### Design specification present
- Pakistan and India fictional faction concepts, unit rosters, air-force roles and campaign outlines are documented.
- Special Forces concepts are described in the game design documents.

### Still required
- Data-driven faction/unit definitions, unit prefabs, faction selection UI and visual/audio assets.
- Unit roles, costs, counters, abilities and balance implementation.
- Air units, animations, voice lines and touch ability controls.
- Roster validation and performance profiling on target hardware.

**Status:** Design/specification stage; playable faction roster not complete.

## Phase 4 — Opponent AI

### Source code present
- Assets/Scripts/AI/BasicSkirmishOpponentAI.cs: periodic lightweight orders for units assigned to one AI team. It only targets entries supplied through knownEnemyTargets, allowing a future visibility system to control what the AI knows.

### Current limitations
- This is a prototype controller, not a complete skirmish opponent.
- A scene/controller must assign the AI team and update its known-target list.
- It currently chooses the nearest known enemy; it does not build an economy, scout, defend, coordinate attack waves or implement difficulty profiles.
- No fog-of-war or visibility system is implemented by this script.
- Unity compile, play-mode tests and device profiling are pending.

**Status:** First AI code prototype committed; full opponent AI and gameplay testing pending.

## Cross-phase release gate

Do not mark any phase 100% complete until its scene/prefab wiring, compile checks, automated tests where practical, manual gameplay checks and target-device checks have passed. No APK is considered ready until an Android build is produced and tested on the Redmi A5.

## Cloud build readiness (free-first)

### Repository checks
- Unity C# source files and design documents are present in this repository.
- A Unity project scaffold is not yet present: `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`, scenes, and prefab assets are absent from the current repository tree.
- Therefore a Unity Editor compile or Android APK build cannot yet be launched reliably from GitHub Actions.

### Required before cloud Android build
1. Create/commit a complete Unity LTS project scaffold and record its exact Editor version.
2. Add Android Build Support (SDK/NDK + OpenJDK) in the Unity build environment.
3. Configure a Unity Personal license through the user's own Unity account using GitHub Actions secrets or a supported license-file flow. Never commit license files, passwords, or API keys.
4. Add a GameCI workflow pinned to compatible action versions, then run compile/test/build jobs and retain the APK as a workflow artifact.
5. Check GitHub Actions free-minute/storage limits before repeated builds; no paid service is assumed.

**Cloud-build status:** Planning/documentation only. No Unity license has been activated, no cloud build has run, and no APK exists.
