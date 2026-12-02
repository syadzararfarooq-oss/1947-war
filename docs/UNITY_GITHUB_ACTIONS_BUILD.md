# GitHub Actions: Unity Android build

This repository now includes a manual/automatic GitHub Actions Android build workflow.

## What it does
- Uses Unity **2022.3.62f1**, matching `ProjectSettings/ProjectVersion.txt`.
- Runs on pushes to `main` that change `Assets/`, `Packages/`, `ProjectSettings/`, or the workflow itself.
- Can also be started manually from the repository's **Actions** tab.
- Builds for Android and uploads the output as the `1947-WAR-Android` artifact for 14 days.

## Required one-time setup
GitHub-hosted runners do not include a Unity license. Before the workflow can compile the project:

1. Open the repository on GitHub.
2. Go to **Settings → Secrets and variables → Actions → New repository secret**.
3. Set the secret name to `UNITY_LICENSE`.
4. Paste the Unity license activation file contents for an eligible Unity license.
5. Save the secret, then open **Actions → Unity Android Build → Run workflow**.

Do not put license contents in a repository file, commit, issue, or chat. The workflow intentionally stops with a clear error if the secret is missing.

## How to retrieve the result
After a successful run, open the run in **Actions**, scroll to **Artifacts**, and download `1947-WAR-Android`. Confirm the actual APK is present before treating it as installable.

## Important validation limits
- Adding this workflow does not itself compile the project.
- The first run may expose Unity import, package, script compiler, Android SDK, or build-setting errors. Fix those from the actual log and rerun.
- A successful CI build is not the same as device QA. Install and test the APK on the target Redmi A5 before release.
- The project currently creates its Skirmish prototype scene through the Unity Editor menu **1947 WAR → Setup Skirmish Prototype Scene**. That generated scene must exist in the checked-out workspace before a player build is considered playable. The CI workflow does not fabricate or commit a scene.


## Automated scene and player build entry point
The CI workflow calls `War1947.EditorTools.SkirmishAndroidBuild.BuildAndroid`. This editor entry point creates the prototype scene if it is absent, registers it in Build Settings, selects ARM64, and invokes Unity's Android `BuildPipeline.BuildPlayer`. It throws a build failure when Unity reports anything other than `Succeeded`. This makes the intended scene and output path explicit; it still requires a valid Unity license and a successful real Unity run.
