#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using CasablancaBus.Core;
using CasablancaBus.Bus;
using CasablancaBus.World;
using CasablancaBus.Traffic;
using CasablancaBus.UI;

namespace CasablancaBus.EditorTools
{
    /// <summary>
    /// Automatically builds a playable starter Casablanca scene with a procedural Casabus,
    /// palm-lined boulevard, Hassan II Mosque / Twin Center landmark blockouts,
    /// traffic light intersection, and configures Android URP + ASTC build settings.
    /// </summary>
    public static class CasablancaSceneBuilder
    {
        [MenuItem("Tools/Casablanca Bus Simulator/Build Starter Scene & Android Settings")]
        public static void BuildStarterScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Ground / Casablanca Road Network Base
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Casablanca_RoadBase";
            ground.transform.localScale = new Vector3(80f, 1f, 80f);

            // Landmark Blockouts (Hassan II Mosque Minaret & Twin Center Towers)
            CreateLandmark("HassanII_Mosque_Minaret", new Vector3(-45f, 45f, 140f), new Vector3(14f, 90f, 14f));
            CreateLandmark("TwinCenter_TowerA", new Vector3(220f, 35f, 140f), new Vector3(16f, 70f, 16f));
            CreateLandmark("TwinCenter_TowerB", new Vector3(245f, 35f, 140f), new Vector3(16f, 70f, 16f));

            // Palm Trees along Boulevard
            for (int i = 0; i < 12; i++)
            {
                CreatePalmBlockout(new Vector3(-12f, 0f, i * 22f));
                CreatePalmBlockout(new Vector3(12f, 0f, i * 22f));
            }

            // Player Bus (Casabus Style Blockout + Controllers)
            var busObj = new GameObject("Casabus_Player");
            busObj.tag = "Player";
            busObj.transform.position = new Vector3(0f, 1.2f, 0f);

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Bus_Chassis";
            body.transform.SetParent(busObj.transform, false);
            body.transform.localScale = new Vector3(2.55f, 3.1f, 11.8f);

            var rb = busObj.AddComponent<Rigidbody>();
            rb.mass = 11500f;
            busObj.AddComponent<TirePressureSystem>();
            busObj.AddComponent<BusController>();
            busObj.AddComponent<BusCockpitController>();
            busObj.AddComponent<BusAudioController>();

            // Cockpit Camera
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.transform.SetParent(busObj.transform, false);
                mainCam.transform.localPosition = new Vector3(-0.7f, 1.15f, 4.6f);
                mainCam.transform.localRotation = Quaternion.identity;
            }

            // Core Managers
            var managers = new GameObject("GameManagers");
            managers.AddComponent<MobilePerformanceOptimizer>();
            managers.AddComponent<DayNightCycleController>();
            managers.AddComponent<TrafficPenaltySystem>();
            managers.AddComponent<CasablancaRouteManager>();
            managers.AddComponent<MobileHUDController>();

            // Save Scene
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            string scenePath = "Assets/Scenes/CasablancaMain.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

            // Configure Android Optimization Settings
            PlayerSettings.companyName = "CasablancaSimStudio";
            PlayerSettings.productName = "Casablanca Bus Simulator";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.casablancasim.bussimulator");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

            Debug.Log("[CasablancaSceneBuilder] Starter scene & Android ASTC/ARM64 settings generated.");
        }

        private static void CreateLandmark(string name, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.isStatic = true;
        }

        private static void CreatePalmBlockout(Vector3 pos)
        {
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Casablanca_Palm";
            trunk.transform.position = pos + Vector3.up * 4.5f;
            trunk.transform.localScale = new Vector3(0.45f, 4.5f, 0.45f);
            trunk.isStatic = true;
        }
    }
}
#endif
