using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Guzond.Editor
{
    public static class GuzondSceneSetup
    {
        private const string SceneFolder = "Assets/GUZOND/Scenes";
        private const string ScenePath = SceneFolder + "/Main.unity";

        [MenuItem("GUZOND/Generate Bootstrap Scene")]
        public static void Generate()
        {
            if (!AssetDatabase.IsValidFolder("Assets/GUZOND"))
            {
                AssetDatabase.CreateFolder("Assets", "GUZOND");
            }

            if (!AssetDatabase.IsValidFolder(SceneFolder))
            {
                AssetDatabase.CreateFolder("Assets/GUZOND", "Scenes");
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.035f, 0.055f, 1f);
            cameraObject.AddComponent<AudioListener>();

            var bootstrap = new GameObject("GUZOND Bootstrap");
            bootstrap.AddComponent<Guzond.GuzondBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            ConfigureAndroidPlayer();
            AssetDatabase.Refresh();
            Debug.Log("GUZOND bootstrap scene generated and Android player settings configured.");
        }

        private static void ConfigureAndroidPlayer()
        {
            PlayerSettings.productName = "GUZOND";
            PlayerSettings.companyName = "GUZOND Studio";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.guzond.game");
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        }

        [InitializeOnLoadMethod]
        private static void GenerateOnFirstImport()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isCompiling || EditorApplication.isPlaying) return;

                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
                {
                    Generate();
                    return;
                }

                ConfigureAndroidPlayer();
            };
        }
    }
}
