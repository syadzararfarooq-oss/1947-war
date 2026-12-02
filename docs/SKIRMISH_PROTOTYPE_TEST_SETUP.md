# Skirmish Prototype — Unity Test Setup

## Current prototype behavior

`Assets/Scripts/Skirmish/SkirmishPlayablePrototype.cs` is a procedural runtime prototype. When a Unity scene loads, it creates a temporary arena, camera, lighting, Pakistan and India HQs, and three infantry units per side. It uses primitive Unity objects so the first test does not depend on final art assets or prefab setup.

Controls:
- Tap a green Pakistan infantry unit to select it.
- Tap the ground to issue a move order.
- Tap a red India unit to move toward and attack it.
- India AI periodically advances toward Pakistan's base.
- Destroy the opposing HQ to win. If both HQ health values reach zero in the same update, the result is a draw.
- Use Restart / Reset Match to restart the active scene.

The prototype is a small combat-loop proof, not the full RTS. It does not yet include production buildings, resource gathering, engineers, aircraft, real map terrain, save/continue, sound, campaign missions, or final art.

## Unity integration requirements

The repository currently contains source folders and documentation only. A Unity project shell is still required before an Android build can be produced:
1. Open Unity Hub and create/open a Unity 3D project using a Unity LTS version.
2. Copy the repository's `Assets` folder into the Unity project's `Assets` folder.
3. Wait for script compilation and resolve any version/API errors in the Console.
4. Create or open a test scene and save it.
5. Ensure the scene is included in Build Settings / Build Profiles.
6. Enter Play Mode. The runtime bootstrap should create the prototype automatically after the scene loads.
7. Test selection, movement, combat, HQ destruction, restart, and touch input.
8. Switch Build Settings to Android, set a package identifier, choose ARM64, and build an APK.
9. Install and test on the Redmi A5. Record frame rate, touch behavior, crashes, and memory use.

## Important validation status

- GitHub source upload: done.
- Touch input and selected-unit feedback: added in source.
- Unity Editor compilation: not run.
- Unity Play Mode test: not run.
- Android APK build: not run.
- Redmi A5 device test: not run.

Do not label this prototype as a tested or downloadable APK until those checks have actually passed.
