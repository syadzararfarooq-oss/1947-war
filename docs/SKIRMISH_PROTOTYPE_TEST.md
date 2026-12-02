# Skirmish Prototype — First Playtest

## What is in this prototype
- Runtime-generated test arena; no art prefabs are required for the first code prototype.
- Pakistan (green) and India (red) sides.
- One HQ per side and three infantry units per side.
- Offline opponent behaviour: Indian units advance toward the Pakistan HQ and engage nearby enemies.
- Pakistan units can be selected and ordered by tapping the ground or an enemy.
- HQ health, win/loss/draw result and restart/reset controls.
- Runtime startup is automatic after a Unity scene loads, through RuntimeInitializeOnLoadMethod.

## Controls
1. Tap a green Pakistan infantry unit to select it.
2. Tap the ground to move it.
3. Tap a red enemy to issue an attack/move order.
4. Destroy the red India HQ to win; protect the green Pakistan HQ.
5. Use RESET MATCH or RESTART to reset the arena.

## Important limitations
This is a first greybox/procedural gameplay prototype, not the finished RTS. It uses primitive shapes, a small fixed roster, basic target selection and simple AI. It does not yet include the final setup menu, faction roster, building/production/economy loop, engineer capture, fog/weather/maps, full save/continue UI, campaign missions, sound or polished art.

## Build and device verification status
The repository currently contains source and documentation only; the root does not yet contain a complete Unity project scaffold (ProjectSettings, Packages/manifest.json, configured scenes, Android build settings, prefabs or art assets). Therefore this source has NOT been compiled in Unity and no APK can honestly be supplied yet.

To make a device-test APK, import the repository's Assets folder into a Unity LTS project, open any scene, allow scripts to compile, verify the runtime arena appears, then configure Android build settings and build/install on the Redmi A5. Resolve any Unity/API compatibility issues found during compilation before calling the prototype tested.
