# 1947 WAR — Game Content Bible

## Product target
A mobile-first, single-player real-time strategy (RTS) game inspired by classic base-building RTS titles. The game uses fictionalized, alternate-history scenarios and stylized factions named Pakistan and India. It is a strategy game, not a real-world military simulator or a guide to real tactics.

## Core pillars
1. Build and defend a base.
2. Gather and spend in-game resources.
3. Train units and assemble combined-arms squads.
4. Scout maps, capture objectives and complete mission goals.
5. Defeat an AI opponent while protecting the player's command structure.
6. Keep touch controls, readable UI and performance suitable for entry-level Android devices.

## Factions and visual identity
### Pakistan faction
- Visual direction: deep green, sand, charcoal and restrained white accents.
- Uniforms: fictional modern RTS field uniforms in green/olive tones; clear team-color shoulder/arm identifiers.
- Structures: compact command post, power station, refinery, barracks, vehicle workshop, radar and defensive emplacements.
- Unit silhouettes: light scout, rifle squad, engineer, support team, light vehicle, main battle tank, self-propelled artillery and reconnaissance aircraft.
### India faction
- Visual direction: saffron, dark green, khaki and charcoal accents.
- Uniforms: fictional modern RTS field uniforms in khaki/olive tones; clear team-color shoulder/arm identifiers.
- Structures: command center, power station, resource depot, barracks, vehicle factory, radar and defensive emplacements.
- Unit silhouettes: scout, rifle squad, engineer, support team, light vehicle, main battle tank, self-propelled artillery and reconnaissance aircraft.
### Fairness
Both factions must have equivalent strategic roles and balanced counters. Differences should be visual and gameplay-flavour differences, not claims about real-world military capability. Use fictional unit names and fictionalized equipment designs rather than reproducing sensitive real-world specifications.

## Unit roster (initial playable roster)
- Infantry: Rifle Squad, Scout Squad, Engineer Squad, Heavy Support Squad.
- Vehicles: Recon Vehicle, Armoured Transport, Main Battle Tank, Rocket Support Vehicle.
- Artillery: Field Artillery, Self-Propelled Artillery.
- Air: Recon Helicopter, Strike Aircraft (abstracted, cooldown-based ability).
- Command: Commander unit and faction command structure.
Each unit needs: icon, model/prefab, team, health, movement speed, attack range, damage, reload/cooldown, build cost, build time, selection feedback, audio cues and counter relationship. All values are game-balance abstractions.

## Weapons and combat
Use fictionalized, non-technical weapon categories: infantry rifle, support weapon, vehicle cannon, indirect-fire artillery and abstract air-strike ability. Combat is health-and-cooldown based with clear range indicators, projectile effects, impact feedback and counterplay. Do not model real weapon construction, real ballistic tables or real-world targeting procedures.

## Maps
Initial map pack:
1. Training Grounds — small, symmetric tutorial map with safe build area.
2. Desert Crossing — open desert, resource nodes and limited cover.
3. River Valley — bridges, river crossings and elevated terrain.
4. Mountain Pass — narrow routes, ridgelines and chokepoints.
5. Urban District — streets, blocks, destructible/blocked routes and capture points.
6. Border Outpost — asymmetric campaign map with multiple objectives.
Each map needs a minimap, navigation bounds, spawn points, resource nodes, cover/obstacle placement, objective markers, AI navigation validation and mobile performance budget. Maps are fictional composites, not exact operational maps of real locations.

## Base building and economy
Resources: Supplies and Power. Structures: Command HQ, Generator, Supply Depot, Barracks, Vehicle Factory, Radar Station, Repair Bay and defensive turret. Building requires placement validation, build radius, cost, construction time, health, selection UI and destruction state. Prevent placement overlap and out-of-bounds placement.

## Campaign and missions
### Pakistan campaign (fictional)
1. First Command — learn camera, selection and movement.
2. Secure the Depot — capture and defend supply points.
3. Desert Relay — establish power and protect a convoy.
4. Valley Watch — hold multiple objectives.
5. Outpost Recovery — rebuild a damaged base and repel AI waves.
6. Final Push — combined-arms objective mission.
### India campaign (fictional)
1. New Orders — learn camera, selection and movement.
2. Supply Route — secure resource points.
3. Hilltop Relay — establish radar coverage and defend positions.
4. River Crossing — control bridge objectives.
5. City Sector — clear and hold strategic capture zones.
6. Final Stand — combined-arms objective mission.
Missions should be fictional, objective-led and designed around gameplay challenges, not real-world political claims. Include difficulty levels, optional objectives, briefing, success/failure conditions and unlock rewards.

## AI opponent
Implement staged AI: gather resources, build economy, produce counters, defend HQ, scout and attack on a readable cadence. Difficulty changes decision delay, resource efficiency and unit composition within fair limits. AI must not cheat by seeing hidden player units.

## UX and accessibility
- Landscape orientation with adjustable camera zoom.
- Touch drag selection, tap-to-move, contextual attack/build buttons and pause menu.
- Large buttons, readable labels, scalable UI and clear team colors.
- Tutorial overlays, mission briefing, minimap, selected-unit panel and end-of-mission summary.
- Save campaign progress and settings locally.

## Audio and art
Create original UI sounds, faction themes, ambient map audio, unit acknowledgements, movement and combat effects. Use original or properly licensed art/audio only. Establish a consistent low-poly/stylized art direction to fit mobile memory and GPU limits.

## Engineering and quality gates
- Unity LTS with C#; use modular systems for input, camera, selection, navigation, health, combat, economy, construction, AI, missions, save data and UI.
- Prefer object pooling, low-poly meshes, baked lighting, limited particles and scalable quality settings.
- Every phase needs compile checks, play-mode tests and device profiling before being marked complete.
- Android release requires a real Unity Android build, install test, touch-control test, thermal/performance test and crash-free mission playthrough on target hardware.
- Do not claim an APK or 100% completion until the build artifact exists and the release checklist passes.

## Delivery phases
1. RTS foundation: project structure, camera, battlefield, selection, movement and health.
2. Economy/base: resources, construction, production queues and minimap.
3. Factions/roster: faction visuals, infantry, vehicles, artillery and aircraft.
4. Combat/AI: attacks, counters, effects, AI economy and waves.
5. Maps/campaign: six maps, twelve campaign missions, objectives, saves and progression.
6. Polish/release: UI/audio, optimization, Android build, device QA and release documentation.
