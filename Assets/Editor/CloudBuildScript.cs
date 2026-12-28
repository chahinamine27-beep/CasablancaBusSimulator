#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CasablancaBus.EditorTools
{
    /// <summary>
    /// Entrypoint invoked by GitHub Actions (game-ci/unity-builder) to compile
    /// the ready-to-install Android APK in the cloud without a PC.
    /// </summary>
    public static class CloudBuildScript
    {
        public static void BuildAndroidAPK()
        {
            if (!File.Exists("Assets/Scenes/CasablancaMain.unity"))
            {
                CasablancaSceneBuilder.BuildStarterScene();
            }

            string buildDir = "build/Android";
            Directory.CreateDirectory(buildDir);
            string apkPath = Path.Combine(buildDir, "CasablancaBusSimulator.apk");

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/CasablancaMain.unity" },
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new System.Exception("Android APK build failed: " + report.summary.result);
            }

            Debug.Log("APK successfully compiled at: " + apkPath);
        }
    }
}
#endif
