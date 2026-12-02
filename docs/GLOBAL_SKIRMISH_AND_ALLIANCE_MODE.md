# 1947 WAR — Global Skirmish & Alliance Mode

## Status and scope
This document defines a planned game mode. It is a design specification, not proof that the mode, country roster, AI, multiplayer, assets or Android build have been implemented.

**Global Skirmish** is a customizable, replayable RTS mode separate from the Pakistan and India story campaigns. The long-term content target is a selectable directory for all 195 widely recognized sovereign states. Country selection is a game-faction identity layer; it does not imply that every country has an equally large or fully researched real-world military inventory.

All battles are fictional game scenarios. Country names, flags and broad publicly documented equipment references may be used respectfully, but unit statistics, combat effects, map layouts and match outcomes are game abstractions. Do not include real-world operational plans, current troop positions, sensitive facility layouts, real targeting data, weapon construction details or nuclear launch/operation mechanics.

## Player flow
1. Open **Skirmish** from the main menu.
2. Choose Solo vs AI or, when a separately tested online service exists, Private Multiplayer.
3. Choose a map, match rules, difficulty and starting conditions.
4. Select a country/faction for each player or AI slot.
5. Assign each slot to a team, create alliances, or let the game generate balanced teams.
6. Review the match summary and confirm.
7. Play, pause, surrender or leave; show a clear results screen with winner, objectives and match statistics.

## Country directory
- Long-term directory target: **195 country entries**, each with display name, ISO country code where applicable, flag asset attribution, region grouping, localization keys and content status.
- Search and filter by country name, region and playable-content status. Support favorites and recently used factions.
- A country entry may be selectable as a cosmetic/identity faction before it has a fully unique roster. Clearly label roster completeness rather than silently inventing equipment.
- Initial playable content remains Pakistan and India. Additional countries are released in tested content packs, beginning with a small representative set, then expanding by region.
- Each country's data record tracks: country ID, display/localized names, flag asset and licence, faction palette, voice/localization availability, roster tier, unit-role coverage, unique models status, balance status and release status.
- Use original or properly licensed flag, portrait, uniform, audio and model assets. Avoid stereotypes; keep visual identities respectful and readable.
- Do not infer a country's equipment from its flag or region. Equipment references require reliable public documentation and an explicit source/verification date. Unknown or disputed inventory entries stay unlisted.

## Faction roster model
Every playable faction uses the same strategic role framework so matches remain fair:
- Command and construction: command HQ, builder/engineer role and repair support.
- Infantry: basic line squad, scout/recon role, support role and optional elite role.
- Ground vehicles: light/recon vehicle, transport and heavy vehicle role.
- Indirect support: abstract artillery/support role with visible warning and counterplay.
- Air: reconnaissance, support and interceptor roles where included in that faction's game roster.
- Naval: transport, patrol, escort and larger vessel roles on maps that support water gameplay.
- Defence and information: radar/reveal and air-defence roles represented as abstract game systems.

A faction roster can use shared baseline gameplay archetypes with distinct names, silhouettes, palettes, portraits, voice lines and selected signature abilities. Unique real-world equipment models are optional cosmetic/content variants, not a requirement for every country. All unit values are fictional balance values; no real specifications or performance claims.

## Team and alliance builder
- Support 1v1, 2v2, 3v3, 4v4 and configurable team sizes within the device's tested unit/AI budget.
- Allow any selected country to be assigned to either team. Fictional matchups are not restricted by present-day diplomatic relationships.
- Players can create named alliances, invite/assign AI or human slots, accept or reject invitations, and appoint an alliance leader.
- Alliance leader can manage team membership and match settings before launch. During a match, leadership powers are limited to the agreed game rules.
- Team members share victory conditions. Team colours and UI markers remain distinct even when country flags differ.
- Optional shared minimap vision, resource gifting, allied rally requests and support requests are match toggles. Shared vision is off by default; resources are capped and logged to prevent exploits.
- AI allies can defend, build, reinforce and respond to contextual support requests using the same fair information limits as opponents. AI must not see hidden units or receive free resources.
- Alliance diplomacy is configurable: locked teams, invitation-only alliances, or open diplomacy in custom matches.
- Optional betrayal/free-for-all conversion is a clearly labelled custom rule, disabled by default. A betrayal changes team ownership only through an explicit game event and updates victory conditions consistently.
- Provide alliance status, member list, team chat/ping wheel (if supported), shared objective status and leave/surrender controls.

## Match setup controls
- Mode: Solo vs AI; Private Multiplayer only after networking and abuse-resistance are implemented and tested.
- Teams: 1v1, 2v2, 3v3, 4v4 or custom supported slots.
- Map: choose from validated maps; show map size, terrain theme, water availability and recommended device tier.
- AI difficulty: Easy, Normal, Hard and Expert. Difficulty changes fair decision cadence and composition, not hidden vision or impossible resource advantages.
- Starting resources: Low, Standard or High.
- Starting base: standard HQ or approved custom preset.
- Fog of war: Off, Standard or Advanced.
- Weather and lighting: cosmetic/gameplay-safe presets such as clear, rain, fog, night and sandstorm; effects must remain readable and performance-scalable.
- Victory rules: Main HQ destruction; or custom objective score/hold rules. HQ destruction is the default classic Skirmish rule.
- Optional rules: shared vision, resource sharing, neutral structures, alliance changes, betrayal, unit cap and match time limit.
- Show a complete match preview before launch, including team rosters and all selected rules.

## Victory and defeat
- Default mode: each team protects its own Main Command Centre and must destroy the opposing team's designated Main Command Centre(s).
- A team wins when all opposing teams' required command structures are destroyed, or when the selected custom objective is completed.
- If a team loses its HQ but has surviving units, apply the selected elimination rule consistently: immediate defeat by default, with an optional comeback rule only in custom matches.
- Draw conditions: simultaneous elimination, time-limit tie or agreed mutual surrender.
- Results screen records winner, match duration, country/team lineup, objectives, structures built/captured/lost and unit statistics. Do not rank real countries or imply real-world military superiority.

## AI and performance
- AI slots use the same economy, fog-of-war and production rules as the player.
- AI alliance members prioritize survival, base defence, resource economy and clear support requests; avoid perfect coordination or cheating.
- Use bounded unit counts, update budgets, object pooling, simplified distant simulation and scalable effects.
- On Redmi A5-class hardware, default to low graphics, modest simultaneous unit counts and reduced particles/shadows. Let players lower unit caps and visual effects.
- If a selected map/team configuration exceeds the tested device budget, explain the limit and recommend a smaller match rather than silently degrading controls or crashing.
- Offline Solo vs AI must remain available without account sign-in or network access.

## Accessibility and localization
- Country names and menus should be localizable. Initial interface languages follow the project language plan; faction radio voice language is a separate setting.
- Voice commands are optional and use the existing push-to-talk, transcript preview, validation and touch fallback rules.
- Do not require always-on microphone access. Never retain raw voice recordings by default.
- Use readable team colours, flag labels and iconography; do not rely on colour alone.

## Development rollout and acceptance gates
1. **Skirmish foundation:** add offline Skirmish menu, match setup, country slot model and HQ-destruction victory condition using existing Pakistan/India factions.
2. **Alliance & teams:** implement team assignment, 1v1/2v2, AI ally/opponent slots, alliance leader and team victory/defeat.
3. **Custom rules:** add map selection, resources, fog, weather presets, unit cap and match summary.
4. **Country directory:** add all 195 directory entries with verified identity metadata, search/filter and transparent roster-completeness labels.
5. **Regional faction packs:** add and test additional playable factions in staged releases; each pack needs sourced roster notes, art/licence review, localization and balance tests.
6. **Advanced alliance options:** shared vision, capped resource transfers, support requests and optional betrayal rules.
7. **Multiplayer (separate gate):** only after authoritative server validation, reconnect handling, anti-cheat considerations, privacy controls and network QA. Do not advertise multiplayer before it works.

A phase is complete only when its code, assets, tests and acceptance criteria are present. The country directory being populated does not mean all 195 countries have complete playable armies. Android release requires real Unity builds and target-device tests; never claim an APK or 100% completion based only on this specification.
