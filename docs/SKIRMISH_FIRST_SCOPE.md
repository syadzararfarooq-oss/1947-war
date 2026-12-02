# 1947 WAR — Skirmish-First Development Scope

## Scope decision
The immediate development target is **Skirmish mode only**. The Pakistan 20-mission campaign and India 20-mission campaign are deferred from the active build scope; they are not deleted from the design archive. Do not spend current implementation time creating campaign mission levels, cinematics or campaign progression until Skirmish reaches its first playable acceptance gate.

## First playable Skirmish target
- Offline Solo vs AI; no account or internet required.
- Pakistan and India are the two initially playable factions.
- Choose 1v1, 2v2, 3v3 or 4v4 within tested device limits.
- Assign each slot to a team; each slot can be human or AI.
- Configure map, AI difficulty, starting resources, fog, weather, unit cap and victory rule.
- Main Command Centre destruction is the default victory condition.
- Neutral structures, shared vision, resource sharing, alliance changes and betrayal are optional custom rules, off by default.
- Show match preview before launch and results screen after completion.
- Save/Continue must retain match configuration and active match state when fully implemented.

## Country rollout
Other countries may appear only as clearly labelled directory placeholders. Do not present them as playable until their rosters, assets, balance and tests exist. Long-term target remains 195 countries.

## Redmi A5 performance target
Low graphics preset, default 40-unit cap per team, scalable particles/shadows and bounded AI updates. Warn before starting configurations exceeding tested device budget.

## Added in this commit
- SkirmishMatchSettings.cs: ScriptableObject setup model and validation for slots, teams, Solo vs AI, unit cap and optional rules.
- SkirmishCountryCatalog.cs: initial Pakistan/India entries and explicitly non-playable directory placeholders.
- Existing basic opponent AI and HQ victory components remain starter gameplay components.

## Still not implemented or verified
- Unity scene, prefabs, ScriptableObject instance and match-setup UI.
- Dynamic team/faction spawning and AI ally logic for 2v2–4v4.
- Map selection, weather/fog implementation, alliance gameplay and results screen.
- 195-country directory search/filter and complete metadata.
- Full skirmish save/restore.
- Unity compile, Play Mode tests, Android APK and Redmi A5 QA.

A data model is not a complete playable mode. First playable gate requires a wired Unity scene, tested setup flow, one complete offline match, victory/results flow and device QA.
