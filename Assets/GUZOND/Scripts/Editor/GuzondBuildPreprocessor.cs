using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Guzond.Editor
{
    /// <summary>
    /// Guarantees that CI has an enabled startup scene before Unity begins the player build.
    /// This avoids relying only on editor startup callbacks in a fresh headless checkout.
    /// </summary>
    public sealed class GuzondBuildPreprocessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/GUZOND/Scenes/Main.unity") == null)
            {
                GuzondSceneSetup.Generate();
            }

            var scenes = EditorBuildSettings.scenes;
            var hasEnabledStartupScene = false;
            foreach (var scene in scenes)
            {
                if (scene.enabled && scene.path == "Assets/GUZOND/Scenes/Main.unity")
                {
                    hasEnabledStartupScene = true;
                    break;
                }
            }

            if (!hasEnabledStartupScene)
            {
                throw new BuildFailedException("GUZOND startup scene is missing or disabled.");
            }

            PlayerSettings.productName = "GUZOND";
            PlayerSettings.companyName = "GUZOND Studio";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.guzond.game");
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;

            Debug.Log("GUZOND build preflight passed: startup scene and Android settings are ready.");
        }
    }
}
