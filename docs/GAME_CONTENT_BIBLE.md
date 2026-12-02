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
1. Training Basin — symmetric tutorial arena with safe build areas.
2. Saffron Dunes — desert, supply caches and rock cover.
3. Green River Valley — bridges and alternate crossings.
4. Twin Peaks Pass — mountain lanes and ridgelines.
5. Old City Grid — urban blocks, alleys and capture zones.
6. Dustline Airfield — fictional airbase objectives and hangars.
7. Salt Flats Relay — radar outposts and separated resource points.
8. Frontier Citadel — large finale map with multiple objectives.
Each map needs a minimap, navigation bounds, spawn points, resource nodes, cover/obstacle placement, objective markers, AI navigation validation and mobile performance budget. Maps are fictional composites, not exact operational maps of real locations.

## Geographic map accuracy — Pakistan and India
- The campaign world map must use a geographically accurate outline of Pakistan and India, with recognizable coastlines, major terrain regions, mountain ranges, deserts and river systems. Do not use a made-up continent or fictional national outlines.
- Show recognizable physical geography at a strategic-game scale: the Indus river system and its plains, the Thar Desert, the Himalayan and Karakoram mountain regions, the northern highlands, the Arabian Sea coastline, the Rann of Kutch region, the Indo-Gangetic plains and the Ganges–Brahmaputra delta.
- Add major cities and broad regional labels as map landmarks where appropriate; use accurate public geographic data and a consistent map projection. Keep labels readable on mobile.
- Depict international boundaries carefully and neutrally. Where borders or territorial status are disputed, use a clearly marked neutral/disputed-area treatment rather than presenting a contested claim as universally settled.
- Campaign missions should be placed in recognizable real geographic regions, but individual battlefields, bases, objectives and enemy positions are fictional gameplay layouts. Do not reproduce sensitive facility layouts, current military installations, live troop positions or operationally useful targeting detail.
- Mission maps may simplify terrain for performance and fair RTS play, but must preserve the region's recognizable broad geography. The world map is geographically grounded; gameplay scenarios remain fictional and balanced.
- Use licensed/open geographic datasets and record the dataset, attribution, licence and map-projection details in the project documentation before shipping.

## Base building and economy
Resources: Supplies and Power. Structures: Command HQ, Generator, Supply Depot, Barracks, Vehicle Factory, Radar Station, Repair Bay and defensive turret. Building requires placement validation, build radius, cost, construction time, health, selection UI and destruction state. Prevent placement overlap and out-of-bounds placement.

## Campaign and missions
### Campaign scope
- Pakistan campaign: 20 missions.
- India campaign: 20 missions.
- Total: 40 missions, with separate faction campaigns, briefings, primary/optional objectives, failure/success conditions, unlocks and progression.
- Full mission list and faction-specific unit names: [FACTIONS_AIR_FORCE_AND_20_MISSIONS.md](FACTIONS_AIR_FORCE_AND_20_MISSIONS.md).
Missions should be fictional, objective-led and designed around gameplay challenges, not real-world political claims. Include difficulty levels, optional objectives, briefing, success/failure conditions and unlock rewards.

## Mission length and pacing standard
- Every one of the 40 campaign missions has a target of **15–20 minutes of active gameplay**. Briefing, loading screens and post-mission results do not count toward this target.
- Use a flexible pacing arc: 2–3 minutes for opening/scouting and initial orders; 4–5 minutes for economy, base setup or first objective; 5–7 minutes for the main contest and enemy response; and 3–5 minutes for the final objective, extraction/hold or end-state. These are tuning guides, not forced timers.
- Each mission must have enough meaningful objectives, enemy waves, reinforcements, travel distance and strategic decisions to reach the target without artificial waiting. Avoid long idle periods and avoid making a hard countdown the only source of duration.
- Tutorial missions must teach controls in short steps while still providing a complete 15–20 minute mission. Optional objectives can add challenge but must not be required to reach the target duration.
- Play-test each mission at normal difficulty; tune AI wave intervals, build times, resource availability and objective capture/hold times so a competent first-time player generally finishes in 15–20 minutes. Record actual median completion time during QA.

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
5. Maps/campaign: eight maps, forty campaign missions, objectives, saves and progression.
6. Polish/release: UI/audio, optimization, Android build, device QA and release documentation.

## Special Forces and elite units
Special Forces are rare, expensive, high-value RTS units with faction-specific visual identity, voice lines, animations and balanced, cooldown-based abilities. Their abilities are fictional gameplay effects, not representations or instructions for real-world special-operations procedures.

### Pakistan faction
- **SSG Commando Squad** — elite ground infantry; signature game ability: *Veteran's Focus*, a short-duration accuracy/steadiness bonus with a visible cooldown.
- **SSG Scout Team** — specialist reconnaissance role; signature game ability: *Sector Scan*, briefly reveals a limited area of the game map.
- Pakistan elite-unit radio acknowledgements and commander responses use Urdu.

### India faction
- **Para SF Squad** — elite ground infantry; signature game ability: *Rapid Muster*, a short-duration movement/redeployment bonus within the game map.
- **MARCOS Team** — elite coastal/amphibious-themed unit for fictional coastal scenarios; signature game ability: *Coastal Mobility*, a temporary movement bonus on designated water-edge terrain.
- **NSG Response Team** — elite urban-response unit for fictional city missions; signature game ability: *Shielded Advance*, a brief defensive bonus while moving.
- Indian elite-unit radio acknowledgements and commander responses use Hindi.

### Shared elite-unit gameplay rules
- Elite units are limited by a high resource cost, longer production time, low squad cap and meaningful counters; they must not replace standard infantry.
- Each unit has a distinctive but readable silhouette, faction uniform palette, shoulder insignia, portrait, selection ring, movement/attack animations, ability VFX, cooldown UI and original voice lines.
- Abilities are activated by a touch button or supported Urdu/Hindi voice command, such as "SSG team ko select karo", "Para SF ki ability activate karo" or "Special Forces ko defend par lagao".
- Voice commands must resolve only to owned, visible, valid in-game units and objectives. If multiple teams match, ask the player to select the intended squad.
- Use abstract game effects only: temporary concealment from game AI, short map reveal, temporary movement/defence/accuracy modifiers and scripted objective interactions. Do not encode real-world infiltration, breaching, sabotage, targeting or weapons-use procedures.
- All elite abilities need cooldowns, counters, clear telegraphing, accessibility settings and balance tests in both campaigns.

## Engineer unit and structure-capture system
Engineers are dedicated, lightly protected support units for construction support, repairs and strategic structure capture. They are available to both factions with faction-specific uniforms, portraits and voice acknowledgements (Pakistan: Urdu; India: Hindi).

### Engineer actions
- **Capture eligible enemy structures:** An Engineer can capture an eligible enemy or neutral production/support building (for example, Barracks, Vehicle Factory, Radar Station or Supply Depot) by reaching its in-game interaction zone and completing a visible capture interaction. Ownership changes only when the capture progress completes.
- **Capture rules:** Show the target's capture status and ownership clearly. Capture takes time, can be interrupted, and requires the Engineer to remain in the interaction zone. A structure cannot be captured if it is marked non-capturable by the mission.
- **Repair friendly structures:** Restore a friendly building's health over time, limited by resource cost and repair rate.
- **Repair bridges and map utilities:** Restore designated damaged/disabled neutral gameplay objects where the mission allows it.
- **Disable effect:** A mission-scripted, temporary disable interaction may pause an eligible structure's production or radar function for a short duration; it must be clearly telegraphed, reversible and balanced. Do not depict real-world sabotage methods.
- **Rescue interaction:** In scripted missions, Engineers can help recover a stranded friendly squad or restore a disabled friendly support vehicle through a simple progress interaction.

### Balance and feedback
- Engineers have low combat strength and durability; protect them with other units.
- Limit Engineer squad count and structure capture rate; add a resource cost or capture cooldown where needed for balance.
- Captured buildings switch team colour, ownership marker, selection UI and production permissions. Their health and upgrade state follow explicit game rules; no instant free army duplication.
- The original owner receives a clear notification when a structure changes hands. The new owner must meet any power/resource prerequisites before using advanced functions.
- Engineers use distinct repair/capture animations, tool props, progress bars, sound cues and contextual action buttons.
- Touch controls and Urdu/Hindi voice commands both support: select Engineers, capture the selected eligible building, repair selected friendly structure, cancel interaction. Voice orders must validate ownership, range and target eligibility; ambiguous targets require a player choice.
- All capture/repair interactions are fictional game mechanics and do not represent real-world engineering, intrusion or sabotage instructions.



## Global Skirmish and Alliance Mode
Global Skirmish is a separate customizable match mode alongside the Pakistan and India story campaigns. Its long-term country directory target is 195 country entries. A directory entry is not automatically a fully playable army: country identity metadata, roster completeness, source verification, assets, localization and balance status must be shown transparently. Initial playable content remains Pakistan and India; additional countries are added in staged, tested faction packs.

Players can select countries for either side, assign countries to teams, create alliances, appoint an alliance leader, and play 1v1, 2v2, 3v3, 4v4 or other tested custom team sizes. Optional alliance rules include shared map vision, capped resource transfers, AI ally support requests and custom diplomacy. Betrayal/free-for-all conversion is an optional custom-match rule, disabled by default. Solo vs AI remains the offline baseline; multiplayer is not advertised until networking and QA are complete.

Default victory is destruction of the opposing team's designated Main Command Centre(s). All team members share the victory condition. Custom matches may use objective-based victory or time limits. Match setup includes map, teams, AI difficulty, starting resources, fog of war, weather/lighting presets, unit cap and alliance rules.

All country-themed battles are fictional game scenarios. Country identity and any publicly documented equipment references must be sourced and represented respectfully. Unit stats and combat effects remain fictional balance abstractions; no real-world operational plans, current troop positions, sensitive facility layouts, targeting data or nuclear launch mechanics are included. See [Global Skirmish & Alliance Mode](GLOBAL_SKIRMISH_AND_ALLIANCE_MODE.md) for the full specification and staged acceptance gates.
