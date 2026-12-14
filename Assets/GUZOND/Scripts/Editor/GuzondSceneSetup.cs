using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Guzond.Editor
{
    public static class GuzondSceneSetup
    {
        [MenuItem("GUZOND/Generate Bootstrap Scene")]
        public static void Generate()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();

            var bootstrap = new GameObject("GUZOND Bootstrap");
            bootstrap.AddComponent<Guzond.GuzondBootstrap>();

            const string folder = "Assets/GUZOND/Scenes";
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/GUZOND", "Scenes");
            EditorSceneManager.SaveScene(scene, folder + "/Main.unity");
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(folder + "/Main.unity", true)
            };
            AssetDatabase.Refresh();
            Debug.Log("GUZOND bootstrap scene generated.");
        }

        [InitializeOnLoadMethod]
        private static void GenerateOnFirstImport()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isCompiling || EditorApplication.isPlaying) return;
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/GUZOND/Scenes/Main.unity") != null) return;
                Generate();
            };
        }
    }
}
