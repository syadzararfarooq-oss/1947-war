# Save & Continue System

## Player-facing behavior
- Three local save slots are provided (slots 1–3).
- Save files are written to Unity's `Application.persistentDataPath`, so they remain on the same device between app launches and are not tied to a GitHub account.
- Loading a slot reopens the saved scene, then restores registered object state.
- The manager exposes `SaveSlot(int)`, `LoadSlot(int)`, `HasSave(int)`, and `DeleteSave(int)` for menu buttons.

## Unity scene setup
1. Add one GameObject named `SaveGameManager` to the first/bootstrap scene and attach `SaveGameManager.cs`.
2. Do not add another manager to later scenes; the manager persists across scene changes.
3. Add `IGameSaveParticipant` to each gameplay component that needs persistence.
4. Give every participant a stable, non-empty, unique `SaveId` in its Inspector. IDs must remain unchanged between game versions for existing saves to restore correctly.
5. Connect Save, Load, and Delete menu buttons to the public methods. Check `HasSave(slot)` to show whether a slot is occupied.

## Currently integrated state
- UnitSelectable: world position, rotation, and any in-progress move destination.
- UnitHealth: current health and destroyed state.
- ResourceBank: faction credits.
- Active scene name and elapsed session time.

## Still required before calling save/load complete
- Persist ProductionQueue active/queued products and remaining build time.
- Persist building ownership, construction progress, resource-node depletion, mission objectives, campaign unlocks and match settings.
- Add the save-slot UI, timestamps/preview, confirmation dialogs and autosave policy.
- Assign stable IDs to every runtime-spawned unit/building (IDs must be unique per match); ensure newly spawned objects are recreated before restoring their state.
- Unity compile, scene integration, save/load round-trip tests, app-restart tests and Android device QA.

This is a code foundation, not a verified in-game save menu or tested APK yet. A save can only restore the components that implement `IGameSaveParticipant`.
