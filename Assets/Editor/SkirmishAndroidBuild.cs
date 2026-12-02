using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace War1947.EditorTools
{
    /// <summary>Creates the Skirmish scene when needed and builds a release Android APK.</summary>
    public static class SkirmishAndroidBuild
    {
        private const string SceneFolder = "Assets/Scenes";
        private const string ScenePath = SceneFolder + "/SkirmishPrototype.unity";
        private const string OutputPath = "build/1947-WAR.apk";

        public static void BuildAndroid()
        {
            EnsurePrototypeScene();
            Directory.CreateDirectory("build");

            PlayerSettings.productName = "1947 WAR";
            PlayerSettings.companyName = "BRAIN Studios";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.brainstudios.war1947");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new System.Exception(
                    "1947 WAR Android build failed: " + report.summary.result +
                    ". Check the Unity build log for compiler and Android toolchain errors.");
            }

            Debug.Log("1947 WAR Android APK created: " + OutputPath +
                      " (" + report.summary.totalSize + " bytes)");
        }

        private static void EnsurePrototypeScene()
        {
            if (!AssetDatabase.IsValidFolder(SceneFolder))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            if (!File.Exists(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var bootstrap = new GameObject("Skirmish Runtime Bootstrap");
                bootstrap.AddComponent<War1947.Skirmish.SkirmishPlayablePrototype>();
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            AssetDatabase.SaveAssets();
        }
    }
}
