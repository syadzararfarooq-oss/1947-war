# Skirmish Prototype — Integration and Test Checklist

## Current status

This repository contains Skirmish gameplay source files, but it is **not yet a complete Unity project**. The repository currently has no `ProjectSettings/`, `Packages/manifest.json`, committed scene, or Android build configuration. A source upload is not an installable game or APK.

The prototype bootstrap creates a simple test arena at runtime after a Unity scene loads. It is intended for early mechanics validation, not final visuals.

## Important source fix

`SkirmishPlayablePrototype.cs` now declares the `Actor.selectionRing` reference used by the selection-ring code. This fixed a definite C# compile-time missing-member error found during source inspection. The Unity compiler has not yet been run, so further compile errors may remain.

## What the prototype currently attempts to provide

- A procedural flat arena with Pakistan and India HQs.
- Three infantry actors for each faction.
- Tap/click a Pakistan infantry unit to select it.
- Tap/click ground to issue a move destination.
- Tap/click an India unit to set it as the selected unit's destination/attack target.
- Basic automatic combat and a simple India AI advance.
- HQ health display, win/loss result, and match reset.
- A visible selection ring under the selected Pakistan infantry.

## Required integration steps

1. Install a Unity Editor version that supports the C# APIs used by this source. Use a stable LTS editor.
2. Create a new **3D** Unity project.
3. Copy the repository's `Assets/Scripts/` folder into the new project's `Assets/Scripts/` folder, preserving directory names.
4. Confirm the project contains `War1947.Core.TeamId` and all referenced source files. Resolve any compiler errors shown in Unity's Console before proceeding.
5. Create or open a scene and save it, for example as `Assets/Scenes/SkirmishTest.unity`.
6. Press Play. The bootstrap should create the test arena automatically after the scene loads.
7. Test on desktop first: select a green infantry capsule, click the ground to move, then click a red infantry capsule to attack.
8. Test on an Android device only after the Editor test passes. Build Settings must include the test scene and Android must be installed as a Unity build module.

## Known prototype limitations

- This is a small test arena, not a real Pakistan/India geographic map.
- Only infantry and HQs are represented; no air force, vehicles, engineers, capture system, resource economy, or production UI is connected to this prototype arena yet.
- No match settings menu is wired to the runtime arena yet.
- No save/continue flow is wired to this prototype arena.
- The AI and combat are deliberately basic.
- The HUD uses Unity's immediate-mode `OnGUI`, suitable only as a temporary prototype interface.
- Touch interaction is basic single-touch input; there is no camera pan/zoom gesture or polished mobile control scheme.
- The game has not been compiled, play-tested, profiled on Redmi A5, or packaged as an APK.

## Acceptance checklist before calling it playable

- [ ] Unity project opens without import errors.
- [ ] Unity Console has zero compile errors.
- [ ] Arena and both HQs spawn.
- [ ] Player can select each Pakistan infantry unit.
- [ ] Player can move a selected unit by tapping ground.
- [ ] Player can attack an enemy unit.
- [ ] AI units advance and engage.
- [ ] Destroying either HQ produces the correct result.
- [ ] Restart resets the match.
- [ ] Android touch controls work on a real device.
- [ ] Performance is acceptable on Redmi A5.
- [ ] Android APK installs and launches successfully.

Do not mark the prototype as ready for download until the Android build and device checklist pass.
