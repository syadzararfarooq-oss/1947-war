using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace War1947.EditorTools
{
    /// <summary>Creates a clean bootstrap scene and registers it for the first Android test build.</summary>
    public static class SkirmishProjectSetup
    {
        private const string SceneFolder = "Assets/Scenes";
        private const string ScenePath = SceneFolder + "/SkirmishPrototype.unity";

        [MenuItem("1947 WAR/Setup Skirmish Prototype Scene")]
        public static void CreatePrototypeScene()
        {
            if (!AssetDatabase.IsValidFolder(SceneFolder))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var bootstrap = new GameObject("Skirmish Runtime Bootstrap");
            bootstrap.AddComponent<War1947.Skirmish.SkirmishPlayablePrototype>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.productName = "1947 WAR";
            PlayerSettings.companyName = "BRAIN Studios";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.brainstudios.war1947");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            AssetDatabase.SaveAssets();
            Debug.Log("1947 WAR: Skirmish scene created and added to Build Settings. Select Android in Build Settings before building.");
        }
    }
}
