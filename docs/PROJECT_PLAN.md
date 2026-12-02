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
Resource nodes, harvesters, headquarters, power, production buildings, placement validation and queues; implement Engineers for eligible enemy/neutral building capture, friendly structure repair and mission-enabled bridge repair.

## Phase 3 — Unit roster
Fictionalized faction rosters, infantry/vehicle/air roles, costs, counters and upgrades; add Engineers with capture/repair interactions and elite Special Forces units (Pakistan SSG; India Para SF, MARCOS and NSG) with unique uniforms, animations, voice lines and balanced abstract abilities.

## Phase 4 — Opponent AI
Difficulty profiles, scouting, economy, attack waves and readable telegraphing.

## Phase 5 — Campaign and UX
Tutorial, mission objectives, save/load, audio, settings and accessibility; integrate Special Forces selection and ability controls with touch and Urdu/Hindi voice commands.

## Phase 6 — Android release
Performance budgets, memory profiling, device QA, store assets and release build.

## Technical assumptions
Unity LTS and C#. Initial prototype uses camera raycasts and lightweight steering; choose NavMesh or custom grid pathfinding after profiling.

## Phase 5A — Voice Command System (new feature)
A voice-command layer supplements touch controls; it never removes the standard on-screen controls.

### Player experience
- Push-to-talk microphone button is the default entry point, with an optional hold-to-talk gesture. Do not require an always-listening wake word on low-memory Android devices.
- The player can issue natural-language squad orders in Urdu or Hindi, including mixed unit groups and named in-game targets.
- Example Urdu command: "Meri artillery aur infantry dono le jao aur enemy barracks par attack karo."
- Example Hindi command: "मेरी आर्टिलरी और इन्फैंट्री दोनों को लेकर दुश्मन की बैरक पर हमला करो।"
- Example follow-ups: "Sirf infantry ko wapas bulao", "Sab units ko rukne ka order do", "Attack cancel karo".
- Pakistan faction radio/voice responses are in Urdu; India faction responses are in Hindi. Player command language can be selected independently in settings.

### Command pipeline
1. Capture speech only after the player presses/holds the microphone control and show a clear listening indicator.
2. Speech-to-text supports Urdu and Hindi; show the recognized transcript so the player can correct it.
3. Parse intent, unit classes, selected squad/group, target building/unit and action into a typed in-game command.
4. Validate that the named units exist, are owned/controllable by the player, are available, and that the target is a valid visible in-game object.
5. If a target or unit group is ambiguous, ask the player to choose from on-screen candidates; do not guess.
6. Preview the order (for example, "Artillery + Infantry → Enemy Barracks") and execute on confirmation for high-impact or ambiguous orders. Simple move/stop orders may execute immediately when confidence is high.
7. Give a short spoken and visual acknowledgement in the selected player language; show errors when speech is not understood.
8. All voice orders use the same game command API as touch controls, so both input methods stay consistent.

### Supported initial intents
- Select unit class/group; add or remove unit classes from a group.
- Move, attack a visible enemy target, defend/guard a location, stop, retreat, regroup and cancel the last order.
- Focus fire on a valid in-game target and set a rally point.
- Query friendly unit status and current objective.
- Commands are restricted to the game simulation. No real-world targeting, coordinates, military communications or external device control.

### Mobile implementation and privacy
- Start with push-to-talk and an Android speech-recognition adapter; keep the recognizer replaceable so an offline engine can be evaluated later.
- Request microphone permission only when the player enables voice controls; explain why it is needed.
- Do not record continuously. Do not retain raw audio by default; provide a transcript clear/delete control.
- Handle unavailable recognition, network loss, background noise and unsupported language with touch-control fallback.
- Optimize for entry-level Android: short utterances, bounded processing, lightweight intent parsing, and no always-on background service.
- QA must test Urdu and Hindi recognition separately, mixed-unit commands, accents/noise, false activations, ambiguity handling, cancellation, and performance on the Redmi A5 target device.

### Acceptance criteria
- A player can order artillery and infantry together to attack a valid enemy barracks using one natural-language voice command.
- The UI visibly identifies the recognized units, action and target before executing any ambiguous order.
- A misunderstood or ambiguous command never silently issues an unintended attack.
- Every voice action can also be performed with touch controls.
- Faction acknowledgements use Urdu for Pakistan and Hindi for India.



## Phase 7 — Global Skirmish foundation and alliances
- Add an offline Skirmish entry point using the existing Pakistan and India factions first.
- Build match setup for country slots, team assignment, map selection, AI difficulty, starting resources, fog of war and unit caps.
- Implement HQ-destruction victory, defeat, draw, surrender and results summary.
- Add team/Alliance data model, alliance leader, AI allies, team colours and shared victory state.
- Add tests for team assignment, elimination, simultaneous HQ destruction, ally loss and match result resolution.

## Phase 8 — Global country directory and staged faction packs
- Create a searchable, region-filtered directory targeting 195 country entries with country codes, flag asset attribution and explicit content-completeness status.
- Do not label a country as a fully playable army until its roster, models, UI, localization, source notes, balance and tests are ready.
- Keep Pakistan and India as the first playable factions; add further countries in small regional packs with respectful, source-verified content.
- Reuse balanced strategic unit archetypes where needed; country-specific cosmetic and voice content is added only when assets and localization are ready.

## Phase 9 — Advanced alliances and optional multiplayer
- Add opt-in shared vision, capped resource transfers and contextual support requests.
- Add optional custom-match betrayal/diplomacy rules, disabled by default.
- Keep Solo vs AI fully offline.
- Treat multiplayer as a separate release gate requiring authoritative server validation, reconnect handling, privacy/security review and network QA. Do not claim multiplayer is ready before those checks pass.

### Global Skirmish acceptance gates
- A complete match can be configured and played offline using the initial factions.
- Team victory and defeat resolve correctly when the required HQs are destroyed.
- AI allies follow fair fog-of-war and economy rules and do not receive hidden information or free resources.
- Country directory entries clearly distinguish identity metadata from completed playable rosters.
- All match sizes and visual settings are profiled against the Redmi A5 target; unsupported configurations are blocked with a clear explanation.
- Each phase is marked complete only after code, assets, automated tests and manual play/device checks pass.
