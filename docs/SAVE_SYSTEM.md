# Save & Continue System

## Player-facing behavior
- Three local save slots are provided (slots 1–3).
- Save files are written to Unity's `Application.persistentDataPath`, so they remain on the same device between app launches.
- Loading a slot reopens the saved scene, then restores registered object state.
- The manager exposes `SaveSlot(int)`, `LoadSlot(int)`, `HasSave(int)`, and `DeleteSave(int)` for menu buttons.

## Unity scene setup
1. Add one GameObject named `SaveGameManager` to the first/bootstrap scene and attach `SaveGameManager.cs`.
2. Do not add another manager to later scenes; the manager persists across scene changes.
3. Add `IGameSaveParticipant` to each gameplay component that needs persistence.
4. Give every participant a stable, non-empty, unique `SaveId` in its Inspector. IDs must remain unchanged between game versions for existing saves to restore correctly.
5. Connect Save, Load, and Delete menu buttons to the public methods. Check `HasSave(slot)` to show whether a slot is occupied.

## State currently integrated in source
- UnitSelectable: world position, rotation, and in-progress move destination.
- UnitHealth: current health and destroyed state.
- ResourceBank: faction credits.
- ProductionQueue: active product, remaining production time and queued product names.
- BuildingConstruction: construction elapsed time, paused/building/completed state.
- CapturableBuilding: current faction owner.
- ResourceNode: remaining deposit amount.
- Active scene name and elapsed session time.

## Still required before calling save/load complete
- Add save-slot UI, timestamps/preview, confirmation dialogs and autosave policy.
- Assign stable unique IDs to every participant in every scene and runtime-spawned unit/building.
- Ensure runtime-spawned objects are recreated during scene initialization before the first frame after load; the manager waits one frame after `sceneLoaded` before collecting participants. Objects spawned later than that still need an explicit readiness/restore integration.
- Persist mission objectives, campaign unlocks, match settings, alliances and any other gameplay state not yet implementing `IGameSaveParticipant`.
- Decide and implement what happens when a saved object no longer exists in a later game version.
- The procedural Skirmish prototype now saves/restores its match state: unit/base health, positions, move destinations, active/destroyed status, attack targets, selection, and match result.
- Unity compile, scene integration, save/load round-trip tests, app-restart tests and Android device QA.

This is a source-code persistence foundation, not a verified in-game save menu or tested APK yet. Only components implementing `IGameSaveParticipant` are restored. Save IDs must be configured in Unity Inspector and must not be blank or duplicated.
