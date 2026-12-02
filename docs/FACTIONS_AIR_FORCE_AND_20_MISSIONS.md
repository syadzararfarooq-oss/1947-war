# 1947 WAR — Faction Rosters, Air Forces & Map Concepts

This document records faction roster, Air Force and candidate map concepts for the fictional RTS. Campaign mission lists and fixed mission counts have been removed; future non-Skirmish content will be designed separately. Pakistan and India are playable game factions. All equipment, aircraft, weapon categories, unit statistics and battle locations are fictionalized game abstractions. They are not intended to represent real inventories, real capabilities, or real-world operational plans.

## 1. Pakistan faction — named game roster

### Command and infantry
| Unit name | Role |
|---|---|
| Falcon Command Squad | Mobile commander; unlocks command abilities |
| Green Shield Rifle Squad | General-purpose infantry |
| Sandcat Scout Team | Fast reconnaissance and objective spotting |
| Sapper Engineer Team | Repairs, captures and constructs field structures |
| Frontier Support Team | Slow support infantry with area-control ability |
| Medic Support Team | Restores nearby infantry health |

### Ground vehicles and armour
| Unit name | Role |
|---|---|
| Badger Scout Car | Fast light reconnaissance vehicle |
| Dune Armoured Carrier | Infantry transport |
| Shaheen Main Battle Tank | Heavy frontline armour |
| Sandstorm Rocket Carrier | Area-denial support vehicle with abstract cooldown |
| Ironclad Repair Vehicle | Repairs friendly vehicles |
| Falcon Command Vehicle | Mobile command and rally-point support |

### Artillery and air defence
| Unit name | Role |
|---|---|
| Thunder Field Gun | Deployable indirect-fire support |
| Ridgeback Mobile Artillery | Slow, long-cooldown area attack |
| Greenwall Air Guard | Short-range anti-air defence |
| Sentinel Radar Truck | Reveals a limited minimap area |

### Pakistan Air Force — game roster
| Aircraft name | Role |
|---|---|
| Shaheen-Eye Recon Drone | Temporary map reveal; no direct attack |
| Falcon Scout Helicopter | Fast visual scouting |
| Sirocco Gunship | Short-duration close-support ability |
| Thunderbolt Interceptor | Defensive air patrol; counters hostile aircraft |
| Desert Hawk Strike Jet | Cooldown-based precision strike effect, abstracted |
| Skyshield Air Defence Plane | Defensive escort/support ability |

Air Force structures: Sky Command Centre (aircraft production), Forward Air Pad (limited landing/rearm point), Radar Array (temporary airspace awareness), Hangar (aircraft storage and repair), and Air Defence Node (ground-based anti-air). Aircraft use simplified fuel/return timers and cooldowns; avoid simulation of real flight procedures.

## 2. India faction — named game roster

### Command and infantry
| Unit name | Role |
|---|---|
| Trident Command Squad | Mobile commander; unlocks command abilities |
| Saffron Guard Rifle Squad | General-purpose infantry |
| Cheetah Scout Team | Fast reconnaissance and objective spotting |
| Pioneer Engineer Team | Repairs, captures and constructs field structures |
| Vajra Support Team | Slow support infantry with area-control ability |
| Field Medic Team | Restores nearby infantry health |

### Ground vehicles and armour
| Unit name | Role |
|---|---|
| Lynx Recon Vehicle | Fast light reconnaissance vehicle |
| Garuda Armoured Carrier | Infantry transport |
| Arjunite Main Battle Tank | Heavy frontline armour |
| Monsoon Rocket Carrier | Area-denial support vehicle with abstract cooldown |
| Forge Repair Vehicle | Repairs friendly vehicles |
| Trident Command Vehicle | Mobile command and rally-point support |

### Artillery and air defence
| Unit name | Role |
|---|---|
| Agni Field Gun | Deployable indirect-fire support |
| Ghatak Mobile Artillery | Slow, long-cooldown area attack |
| Tricolour Air Guard | Short-range anti-air defence |
| Watchtower Radar Truck | Reveals a limited minimap area |

### India Air Force — game roster
| Aircraft name | Role |
|---|---|
| Garuda-Eye Recon Drone | Temporary map reveal; no direct attack |
| Cheetah Scout Helicopter | Fast visual scouting |
| Vajra Support Helicopter | Short-duration close-support ability |
| Skyguard Interceptor | Defensive air patrol; counters hostile aircraft |
| Monsoon Strike Jet | Cooldown-based precision strike effect, abstracted |
| Aakash Escort Aircraft | Defensive escort/support ability |

Air Force structures: Flight Command Centre (aircraft production), Forward Air Pad (limited landing/rearm point), Sky Radar Array (temporary airspace awareness), Hangar (aircraft storage and repair), and Air Defence Node (ground-based anti-air). Aircraft use simplified fuel/return timers and cooldowns; avoid simulation of real flight procedures.

## 3. Faction balance and combat rules
- Every faction receives equivalent strategic roles: scout, line infantry, engineer, support infantry, transport, tank, artillery, anti-air, recon aircraft, support aircraft and interceptor.
- Unit names, silhouettes, colour palettes, voice lines and cosmetic details distinguish factions.
- Combat uses fictional health, range bands, cooldowns, resource costs and counter classes only.
- Aircraft are powerful but limited by cooldown, rearm timers, anti-air counters and resource cost.
- Artillery requires deployment time and has a visible warning marker so players can react.
- No real-world weapon specifications, ballistic calculations, target coordinates or operational tactics.

## 4. Potential Skirmish map concepts (future selection)
1. **Indus Plains Training Ground** — tutorial arena in a stylized Indus plain setting; mirrored bases, safe build zones and simple routes.
2. **Thar Desert Frontier** — broad desert setting inspired by the real Thar region; scattered supply caches and rock cover.
3. **Indus River Valley** — river and floodplain setting; bridges and alternate crossing points.
4. **Northern Mountain Pass** — stylized Himalayan/Karakoram foothill terrain; mountain lanes and limited vehicle routes.
5. **Punjab City District** — fictional urban district inspired by regional architecture; compact blocks, alleys and capture zones.
6. **Western Coastal Airfield** — fictional airbase setting on a geographically grounded Arabian Sea coastal region; hangar objectives and radar tower remain fictional game mechanics.
7. **Rann Salt Flats** — open salt-flat terrain inspired by the Rann of Kutch; neutral relay objectives and separated resource points.
8. **Ganges–Brahmaputra Delta** — large final map inspired by delta waterways and lowlands, with multiple bases, neutral objectives and several approach lanes.

Each selected Skirmish map will need: player/enemy spawn zones, playable boundary, navmesh/path validation, 2–4 resource locations, cover and obstacles, optional capture objectives, minimap, ambient audio and a mobile performance budget. These are candidate map themes only; none is locked as a campaign mission.

## Geographic inspiration (optional future map work)
- If a future world/map screen uses real geography, use a geographically accurate outline of Pakistan and India, with recognizable coastlines, major terrain regions, mountain ranges, deserts and river systems.
- Show recognizable physical geography at a strategic-game scale: the Indus river system and its plains, the Thar Desert, the Himalayan and Karakoram mountain regions, the northern highlands, the Arabian Sea coastline, the Rann of Kutch region, the Indo-Gangetic plains and the Ganges–Brahmaputra delta.
- Add major cities and broad regional labels as map landmarks where appropriate; use accurate public geographic data and a consistent map projection. Keep labels readable on mobile.
- Depict international boundaries carefully and neutrally. Where borders or territorial status are disputed, use a clearly marked neutral/disputed-area treatment rather than presenting a contested claim as universally settled.
- Any future battlefields, bases and objectives must remain fictional gameplay layouts. Do not reproduce sensitive facility layouts, current military installations, live troop positions or operationally useful targeting detail.
- Skirmish maps may simplify terrain for performance and fair RTS play while retaining a coherent fictional setting.
- Use licensed/open geographic datasets and record the dataset, attribution, licence and map-projection details in the project documentation before shipping.

## 5. Air Force system checklist
- Aircraft production queue and resource costs.
- Hangar capacity, take-off/return animation and rearm cooldown.
- Recon reveal duration and minimap fog-of-war integration.
- Interceptor patrol radius and aircraft counter rules.
- Support aircraft ability with cooldown and clear warning indicator.
- Ground anti-air counters and readable range indicator.
- Aircraft health, selection UI, team colour, sound set and low-poly model.
- AI can build, use and counter aircraft fairly.
- Performance fallback: reduced aircraft particles, shadows and simultaneous active aircraft on low-end devices.

## 6. Completion criteria
This is the content design specification, not proof that the missions or assets are already implemented. Each roster entry needs a working prefab/model, stats, UI icon, audio, production/build logic and tests. Each map and mission needs to be built and play-tested in Unity. The faction rosters and Air Force systems are design concepts only. Any future campaign or mission structure will be decided separately. Do not treat these concepts as implemented gameplay. Never label a feature complete based only on this document.
