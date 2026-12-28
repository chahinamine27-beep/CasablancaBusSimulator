using UnityEngine;
using UnityEngine.UI;
using CasablancaBus.Bus;
using CasablancaBus.Traffic;
using CasablancaBus.Player;

namespace CasablancaBus.UI
{
    public enum SteeringControlMode { VirtualWheel, Buttons, TiltAccelerometer }

    /// <summary>
    /// Semi-transparent ergonomic mobile HUD driving steering, pedals, D/N/R shifter,
    /// camera toggles, and displaying speed, fuel, MAD balance, and penalty alerts.
    /// </summary>
    public class MobileHUDController : MonoBehaviour
    {
        [SerializeField] private BusController bus;
        [SerializeField] private BusCockpitController cockpit;
        [SerializeField] private FreeRoamPlayerController freeRoam;
        [SerializeField] private SteeringControlMode steeringMode = SteeringControlMode.VirtualWheel;

        [Header("HUD Readouts (Optional UI Text)")]
        [SerializeField] private Text speedText;
        [SerializeField] private Text gearText;
        [SerializeField] private Text balanceText;
        [SerializeField] private Text penaltyBannerText;

        private float penaltyBannerTimer;

        private void Start()
        {
            if (TrafficPenaltySystem.Instance != null)
                TrafficPenaltySystem.Instance.OnPenaltyIssued += ShowPenaltyBanner;
        }

        private void OnDestroy()
        {
            if (TrafficPenaltySystem.Instance != null)
                TrafficPenaltySystem.Instance.OnPenaltyIssued -= ShowPenaltyBanner;
        }

        private void Update()
        {
            if (bus == null) return;

            // Tilt steering option
            if (steeringMode == SteeringControlMode.TiltAccelerometer)
                bus.SteerInput = Mathf.Clamp(Input.acceleration.x * 1.8f, -1f, 1f);

            // Desktop/Editor keyboard fallback for quick testing
            if (Application.isEditor)
            {
                bus.SteerInput = Input.GetAxis("Horizontal");
                bus.ThrottleInput = Mathf.Max(0f, Input.GetAxis("Vertical"));
                bus.BrakeInput = Mathf.Max(0f, -Input.GetAxis("Vertical"));
                if (Input.GetKeyDown(KeyCode.Space)) bus.HandbrakeActive = !bus.HandbrakeActive;
                if (Input.GetKeyDown(KeyCode.E)) cockpit?.ToggleIgnition();
                if (Input.GetKeyDown(KeyCode.L)) bus.HeadlightsOn = !bus.HeadlightsOn;
                if (Input.GetKeyDown(KeyCode.O)) bus.DoorsOpen = !bus.DoorsOpen;
            }

            if (speedText != null) speedText.text = $"{Mathf.RoundToInt(bus.SpeedKmh)} km/h";
            if (gearText != null) gearText.text = $"{bus.CurrentDriveMode} ({bus.CurrentGear})";
            if (balanceText != null && TrafficPenaltySystem.Instance != null)
                balanceText.text = $"{TrafficPenaltySystem.Instance.BalanceMAD:F0} MAD";

            if (penaltyBannerTimer > 0f)
            {
                penaltyBannerTimer -= Time.deltaTime;
                if (penaltyBannerTimer <= 0f && penaltyBannerText != null)
                    penaltyBannerText.gameObject.SetActive(false);
            }
        }

        private void ShowPenaltyBanner(string reason, int fineMAD, float rating)
        {
            if (penaltyBannerText == null) return;
            penaltyBannerText.gameObject.SetActive(true);
            penaltyBannerText.text = $"FINE -{fineMAD} MAD | {reason}";
            penaltyBannerTimer = 4f;
        }

        // UI Button Hooks
        public void SetSteer(float value) => bus.SteerInput = Mathf.Clamp(value, -1f, 1f);
        public void SetThrottle(float value) => bus.ThrottleInput = Mathf.Clamp01(value);
        public void SetBrake(float value) => bus.BrakeInput = Mathf.Clamp01(value);
        public void ToggleHandbrake() => bus.HandbrakeActive = !bus.HandbrakeActive;
        public void ToggleHeadlights() => bus.HeadlightsOn = !bus.HeadlightsOn;
        public void ToggleWipers() => bus.WipersOn = !bus.WipersOn;
        public void ToggleDoors() => bus.DoorsOpen = !bus.DoorsOpen;
        public void ToggleIgnition() => cockpit?.ToggleIgnition();
        public void ToggleWalkMode() => freeRoam?.ToggleWalkMode();
        public void SetDrive() => bus.SetDriveMode(DriveMode.Drive);
        public void SetNeutral() => bus.SetDriveMode(DriveMode.Neutral);
        public void SetReverse() => bus.SetDriveMode(DriveMode.Reverse);
    }
}
