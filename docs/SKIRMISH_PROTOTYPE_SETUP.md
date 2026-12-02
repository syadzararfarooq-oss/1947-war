# Skirmish Prototype — Unity Setup and Test Checklist

## Current scope

This is the first **Skirmish-only** prototype for 1947 WAR. The Pakistan and India campaign missions remain deferred until the Skirmish build has been tested.

## Important build status

The repository currently contains gameplay source files, not a complete Unity project. There is no verified Unity Editor version, complete `ProjectSettings`, `Packages` manifest, configured scene, Android build, or APK in this repository yet. The C# source has been uploaded to GitHub but has **not** been compiled or run in Unity. Do not treat this source upload as a playable APK.

## Prototype behaviour implemented in source

- Procedural test arena, Pakistan HQ and India HQ
- Three infantry units per side
- Green Pakistan units and red India units
- Tap/click a Pakistan infantry unit to select it; a blue ring marks the selected unit
- Tap/click the ground to issue a move order
- Tap/click a red unit to direct the selected unit toward it
- Basic opposing infantry AI and unit combat
- HQ health display, win/loss state, and reset/restart controls

## Unity integration steps

1. Open or create a Unity 3D project using a Unity Editor version compatible with the project's existing scripts.
2. Copy the repository's `Assets` folder into the Unity project's root, preserving folder structure.
3. Confirm the project contains the existing `War1947.Core.TeamId` enum and all referenced project scripts. Resolve any compile errors before continuing.
4. Create a simple 3D scene and save it in the project.
5. Add that scene to **File → Build Settings → Scenes In Build**.
6. Press Play in the Unity Editor. The prototype bootstrap should create the test arena automatically after the scene loads.
7. Test unit selection, movement, combat, HQ destruction, win/loss, and reset.
8. Only after Editor testing passes, switch Build Settings to Android, configure the Android player settings, and build an APK.

## Mobile test checklist

- [ ] App opens without a crash
- [ ] Arena and both HQs are visible
- [ ] Pakistan infantry can be selected by touch
- [ ] Selection ring follows the selected unit
- [ ] Ground tap issues a move order
- [ ] Enemy tap directs an attack
- [ ] Both teams can fight and lose units
- [ ] HQ destruction produces the correct result
- [ ] Reset starts a clean match
- [ ] Runs acceptably on the Redmi A5 target device

## Known limitations before a test build

- The prototype uses primitive shapes and a small flat arena, not final art or a real Pakistan/India map.
- The AI is intentionally basic.
- No persistent save/continue, production economy, engineers, air force, multiplayer, campaign missions, or final settings menu is integrated into this prototype yet.
- The current source still requires Unity compilation and runtime testing; fix any compiler/runtime issues found before producing an APK.
