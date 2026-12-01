# Project Plan

## Product direction
Touch-first top-down/isometric RTS: gather resources, construct a base, produce units, scout, defend and complete objectives.

## Design principles
- Large touch targets and simple mobile controls.
- Low-poly art, baked lighting and performance budgets for entry-level Android.
- Fictional campaign scenarios; strategic, non-graphic presentation.
- Faction balance is gameplay-driven, not a claim about real military capability.

## Phase 1 — Foundation
1. Unity project and Android configuration.
2. RTS camera and world bounds.
3. Single tap and drag-box unit selection.
4. Ground movement orders.
5. Health, team identity and basic combat loop.
6. Test scene and Android profiling.

## Phase 2 — Economy and base
Resource nodes, harvesters, headquarters, power, production buildings, placement validation and queues.

## Phase 3 — Unit roster
Fictionalized faction rosters, infantry/vehicle/air roles, costs, counters and upgrades.

## Phase 4 — Opponent AI
Difficulty profiles, scouting, economy, attack waves and readable telegraphing.

## Phase 5 — Campaign and UX
Tutorial, mission objectives, save/load, audio, settings and accessibility.

## Phase 6 — Android release
Performance budgets, memory profiling, device QA, store assets and release build.

## Technical assumptions
Unity LTS and C#. Initial prototype uses camera raycasts and lightweight steering; choose NavMesh or custom grid pathfinding after profiling.
