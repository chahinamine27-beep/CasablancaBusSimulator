using UnityEngine;

namespace CasablancaBus.Bus
{
    /// <summary>
    /// Simulates air pressure (PSI) across bus tires. Low PSI increases rolling resistance,
    /// degrades steering stability, and increases fuel consumption.
    /// </summary>
    public class TirePressureSystem : MonoBehaviour
    {
        [Header("PSI Targets (City Bus Standard ~110 PSI)")]
        [SerializeField] private float optimalPSI = 110f;
        [SerializeField] private float minSafePSI = 85f;
        [SerializeField] private float passiveLeakPerMinute = 0.25f;

        public float[] TirePSI { get; private set; } = new float[] { 110f, 110f, 110f, 110f };

        public float AveragePSI
        {
            get
            {
                float sum = 0f;
                for (int i = 0; i < TirePSI.Length; i++) sum += TirePSI[i];
                return sum / TirePSI.Length;
            }
        }

        public bool HasLowPressureWarning
        {
            get
            {
                for (int i = 0; i < TirePSI.Length; i++)
                    if (TirePSI[i] < minSafePSI) return true;
                return false;
            }
        }

        public float FuelConsumptionMultiplier => Mathf.Lerp(1.35f, 1.0f, Mathf.Clamp01((AveragePSI - 60f) / (optimalPSI - 60f)));
        public float GripMultiplier => Mathf.Lerp(0.65f, 1.0f, Mathf.Clamp01((AveragePSI - 60f) / (optimalPSI - 60f)));

        public void SimulateWear(float speedKmh, float deltaTime)
        {
            if (speedKmh < 1f) return;
            float leak = (passiveLeakPerMinute / 60f) * deltaTime * (1f + speedKmh / 100f);
            for (int i = 0; i < TirePSI.Length; i++)
                TirePSI[i] = Mathf.Max(45f, TirePSI[i] - leak);
        }

        public void ApplyCurbImpact(int tireIndex, float dropPSI = 6f)
        {
            if (tireIndex < 0 || tireIndex >= TirePSI.Length) return;
            TirePSI[tireIndex] = Mathf.Max(40f, TirePSI[tireIndex] - dropPSI);
        }

        public void InflateAllTires()
        {
            for (int i = 0; i < TirePSI.Length; i++)
                TirePSI[i] = optimalPSI;
        }
    }
}
