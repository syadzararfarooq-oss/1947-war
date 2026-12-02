# Unity Project Bootstrap — Skirmish

## Current status
The repository now includes a minimal Unity project baseline and an Editor setup command. This makes the source easier to open as a Unity project; it does **not** mean the project has been compiled, played, or Android-built in this environment.

## Open and create the test scene
1. Install/open Unity Hub and install **Unity 2022.3 LTS** with the Android Build Support module (SDK/NDK and OpenJDK).
2. In Unity Hub choose **Add > Add project from disk** and select the downloaded/cloned `1947-war` repository folder (the folder containing `Assets`, `Packages`, and `ProjectSettings`).
3. Open the project and wait for the first import and script compilation to finish.
4. In the Unity Editor menu choose **1947 WAR > Setup Skirmish Prototype Scene**.
5. Open `Assets/Scenes/SkirmishPrototype.unity`. The setup command also registers it in Build Settings.
6. Press Play. The current prototype generates a simple arena, two HQs and infantry at runtime.

## First prototype controls
- Tap a green Pakistan infantry unit to select it.
- Tap the ground to move it.
- Tap a red India unit to order an attack.
- India units use simple automatic opponent behaviour.
- Destroy the opposing HQ to win; use Reset Match to restart.

## Android test build
1. In **File > Build Settings**, select **Android** and choose **Switch Platform** (if required).
2. Confirm `SkirmishPrototype` is listed and enabled in Scenes In Build.
3. Set orientation to Landscape if it is not already set.
4. Connect a test device, enable USB debugging, and use Build And Run; or choose Build to create an APK.

## Known limitations / acceptance gates
- The arena is a greybox/procedural test, not final art or a real geographic Pakistan/India map.
- The current bootstrap is an early prototype, not a complete 15–20 minute RTS match. Unit production, economy, engineers, air force, save/load integration, polished touch UI and campaign missions are not yet wired into this scene.
- The prototype's touch controls currently support single-tap selection and orders; camera pan/zoom and multi-touch UI are not yet connected.
- A successful Unity compile, Play Mode test, Android build, and Redmi A5 device test are still required before calling it playable or publishing an APK.
