using UnityEngine;

namespace CasablancaBus.World
{
    /// <summary>
    /// Lightweight Day/Night cycle designed to pair with Baked Lighting/AO.
    /// Toggles warm building window emissives, street lamps, and night headlight rules.
    /// </summary>
    public class DayNightCycleController : MonoBehaviour
    {
        [Range(0f, 24f)]
        [SerializeField] private float timeOfDay = 10.5f;
        [SerializeField] private float dayLengthMinutes = 12f;

        [Header("Scene References")]
        [SerializeField] private Light sunLight;
        [SerializeField] private Material buildingWindowMaterial;
        [SerializeField] private GameObject[] streetLampGlowObjects;

        [Header("Colors")]
        [SerializeField] private Gradient sunColorGradient;
        [SerializeField] private Gradient ambientColorGradient;
        [SerializeField] private Color warmWindowEmission = new Color(1.0f, 0.78f, 0.42f) * 1.8f;

        public bool IsNightTime => timeOfDay >= 19.2f || timeOfDay <= 6.2f;
        public float TimeOfDay => timeOfDay;

        public static DayNightCycleController Instance { get; private set; }

        private bool lastNightState;

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            float hoursPerSecond = 24f / (Mathf.Max(1f, dayLengthMinutes) * 60f);
            timeOfDay = (timeOfDay + Time.deltaTime * hoursPerSecond) % 24f;

            float t = timeOfDay / 24f;

            if (sunLight != null)
            {
                float sunAngle = (t * 360f) - 90f;
                sunLight.transform.rotation = Quaternion.Euler(sunAngle, 165f, 0f);
                sunLight.intensity = IsNightTime ? 0.12f : Mathf.Clamp01(Mathf.Sin(t * Mathf.PI)) * 1.25f;
                if (sunColorGradient != null) sunLight.color = sunColorGradient.Evaluate(t);
            }

            if (ambientColorGradient != null)
                RenderSettings.ambientLight = ambientColorGradient.Evaluate(t);

            bool night = IsNightTime;
            if (night != lastNightState)
            {
                lastNightState = night;
                ToggleNightVisuals(night);
            }
        }

        private void ToggleNightVisuals(bool night)
        {
            if (buildingWindowMaterial != null)
            {
                if (night)
                {
                    buildingWindowMaterial.EnableKeyword("_EMISSION");
                    buildingWindowMaterial.SetColor("_EmissionColor", warmWindowEmission);
                }
                else
                {
                    buildingWindowMaterial.SetColor("_EmissionColor", Color.black);
                }
            }

            if (streetLampGlowObjects != null)
            {
                for (int i = 0; i < streetLampGlowObjects.Length; i++)
                {
                    if (streetLampGlowObjects[i] != null)
                        streetLampGlowObjects[i].SetActive(night);
                }
            }
        }

        public void SetTime(float hour)
        {
            timeOfDay = Mathf.Repeat(hour, 24f);
            ToggleNightVisuals(IsNightTime);
        }
    }
}
