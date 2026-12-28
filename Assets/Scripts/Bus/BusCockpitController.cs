using System.Collections;
using UnityEngine;

namespace CasablancaBus.Bus
{
    /// <summary>
    /// Controls the detailed 3D first-person cockpit: steering wheel & driver hands,
    /// analog speedometer/RPM needles, pneumatic doors, ignition indicator self-check,
    /// wipers, and headlights.
    /// </summary>
    public class BusCockpitController : MonoBehaviour
    {
        [SerializeField] private BusController bus;

        [Header("Cockpit Moving Parts")]
        [SerializeField] private Transform steeringWheelTransform;
        [SerializeField] private Transform speedometerNeedle;
        [SerializeField] private Transform rpmNeedle;
        [SerializeField] private Transform leftWiper;
        [SerializeField] private Transform rightWiper;

        [Header("Pneumatic Doors")]
        [SerializeField] private Transform frontDoorLeaf;
        [SerializeField] private Transform rearDoorLeaf;
        [SerializeField] private float doorSlideOffset = 0.85f;

        [Header("Lights & Dashboard Indicators")]
        [SerializeField] private Light[] headlightBeams;
        [SerializeField] private GameObject[] dashboardCheckLamps;

        private Vector3 frontDoorClosedPos;
        private Vector3 rearDoorClosedPos;
        private float wiperPhase;
        private bool isStartingEngine;

        private void Start()
        {
            if (frontDoorLeaf != null) frontDoorClosedPos = frontDoorLeaf.localPosition;
            if (rearDoorLeaf != null) rearDoorClosedPos = rearDoorLeaf.localPosition;
        }

        public void ToggleIgnition()
        {
            if (bus == null || isStartingEngine) return;
            if (bus.EngineRunning)
            {
                bus.SetEngineState(false);
                SetCheckLamps(false);
            }
            else
            {
                StartCoroutine(IgnitionStartupSequence());
            }
        }

        private IEnumerator IgnitionStartupSequence()
        {
            isStartingEngine = true;
            SetCheckLamps(true); // Dashboard indicator lamp check
            yield return new WaitForSeconds(1.2f);
            bus.SetEngineState(true);
            yield return new WaitForSeconds(0.6f);
            SetCheckLamps(false);
            isStartingEngine = false;
        }

        private void SetCheckLamps(bool on)
        {
            if (dashboardCheckLamps == null) return;
            for (int i = 0; i < dashboardCheckLamps.Length; i++)
                if (dashboardCheckLamps[i] != null) dashboardCheckLamps[i].SetActive(on);
        }

        private void Update()
        {
            if (bus == null) return;

            // Steering wheel rotation (+/- 450 degrees)
            if (steeringWheelTransform != null)
            {
                float targetAngle = -bus.SteerInput * 450f;
                steeringWheelTransform.localRotation = Quaternion.Lerp(
                    steeringWheelTransform.localRotation,
                    Quaternion.Euler(0f, 0f, targetAngle),
                    Time.deltaTime * 10f
                );
            }

            // Analog Speedometer (0-120 km/h -> 130 to -130 deg)
            if (speedometerNeedle != null)
            {
                float speedNorm = Mathf.Clamp01(bus.SpeedKmh / 120f);
                speedometerNeedle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(130f, -130f, speedNorm));
            }

            // Analog RPM Gauge (0-3000 RPM)
            if (rpmNeedle != null)
            {
                float rpmNorm = Mathf.Clamp01(bus.EngineRPM / 3000f);
                rpmNeedle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(120f, -120f, rpmNorm));
            }

            // Pneumatic doors smooth slide
            float doorTarget = bus.DoorsOpen ? doorSlideOffset : 0f;
            if (frontDoorLeaf != null)
                frontDoorLeaf.localPosition = Vector3.Lerp(frontDoorLeaf.localPosition, frontDoorClosedPos + Vector3.forward * doorTarget, Time.deltaTime * 4f);
            if (rearDoorLeaf != null)
                rearDoorLeaf.localPosition = Vector3.Lerp(rearDoorLeaf.localPosition, rearDoorClosedPos + Vector3.forward * doorTarget, Time.deltaTime * 4f);

            // Windshield wipers
            if (bus.WipersOn)
            {
                wiperPhase += Time.deltaTime * 3.5f;
                float angle = Mathf.Sin(wiperPhase) * 42f;
                if (leftWiper != null) leftWiper.localRotation = Quaternion.Euler(0f, 0f, angle);
                if (rightWiper != null) rightWiper.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            // Headlights
            if (headlightBeams != null)
            {
                for (int i = 0; i < headlightBeams.Length; i++)
                    if (headlightBeams[i] != null) headlightBeams[i].enabled = bus.HeadlightsOn;
            }
        }
    }
}
