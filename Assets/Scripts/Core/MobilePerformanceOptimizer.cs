using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CasablancaBus.Core
{
    public enum DeviceTier { Low_2GB, Mid_4GB, High_6GBPlus }

    /// <summary>
    /// Automatically tunes Unity URP settings, texture mipmaps (ASTC), frame pacing,
    /// and shadow distances for 2GB-6GB RAM Android devices (30-60 FPS).
    /// </summary>
    public class MobilePerformanceOptimizer : MonoBehaviour
    {
        [Header("Frame Rate Targets")]
        [SerializeField] private int lowTierFPS = 30;
        [SerializeField] private int midTierFPS = 45;
        [SerializeField] private int highTierFPS = 60;

        [Header("Mirror Optimization")]
        [SerializeField] private Camera leftMirrorCam;
        [SerializeField] private Camera rightMirrorCam;

        public DeviceTier CurrentTier { get; private set; }
        public static MobilePerformanceOptimizer Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            DetectAndApplyTier();
        }

        public void DetectAndApplyTier()
        {
            int ramMB = SystemInfo.systemMemorySize;
            if (ramMB <= 2500)
                CurrentTier = DeviceTier.Low_2GB;
            else if (ramMB <= 4500)
                CurrentTier = DeviceTier.Mid_4GB;
            else
                CurrentTier = DeviceTier.High_6GBPlus;

            ApplyProfile(CurrentTier);
        }

        public void ApplyProfile(DeviceTier tier)
        {
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            var urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

            switch (tier)
            {
                case DeviceTier.Low_2GB:
                    Application.targetFrameRate = lowTierFPS;
                    QualitySettings.globalTextureMipmapLimit = 1; // Half-res textures to save RAM
                    QualitySettings.lodBias = 0.7f;
                    QualitySettings.maximumLODLevel = 1;
                    if (urpAsset != null)
                    {
                        urpAsset.renderScale = 0.75f;
                        urpAsset.shadowDistance = 35f;
                        urpAsset.msaaSampleCount = 1;
                    }
                    ConfigureMirrors(false, 128);
                    break;

                case DeviceTier.Mid_4GB:
                    Application.targetFrameRate = midTierFPS;
                    QualitySettings.globalTextureMipmapLimit = 0;
                    QualitySettings.lodBias = 1.0f;
                    QualitySettings.maximumLODLevel = 0;
                    if (urpAsset != null)
                    {
                        urpAsset.renderScale = 0.88f;
                        urpAsset.shadowDistance = 55f;
                        urpAsset.msaaSampleCount = 2;
                    }
                    ConfigureMirrors(true, 256);
                    break;

                case DeviceTier.High_6GBPlus:
                    Application.targetFrameRate = highTierFPS;
                    QualitySettings.globalTextureMipmapLimit = 0;
                    QualitySettings.lodBias = 1.3f;
                    QualitySettings.maximumLODLevel = 0;
                    if (urpAsset != null)
                    {
                        urpAsset.renderScale = 1.0f;
                        urpAsset.shadowDistance = 85f;
                        urpAsset.msaaSampleCount = 2;
                    }
                    ConfigureMirrors(true, 512);
                    break;
            }

            // Aggressive GC cleanup between chunk loads
            System.GC.Collect();
            Resources.UnloadUnusedAssets();
        }

        private void ConfigureMirrors(bool enabled, int resolution)
        {
            SetupMirror(leftMirrorCam, enabled, resolution);
            SetupMirror(rightMirrorCam, enabled, resolution);
        }

        private void SetupMirror(Camera cam, bool enabled, int res)
        {
            if (cam == null) return;
            cam.enabled = enabled;
            if (!enabled) return;
            if (cam.targetTexture == null || cam.targetTexture.width != res)
            {
                if (cam.targetTexture != null) cam.targetTexture.Release();
                cam.targetTexture = new RenderTexture(res, res / 2, 16, RenderTextureFormat.RGB565);
            }
        }
    }
}
