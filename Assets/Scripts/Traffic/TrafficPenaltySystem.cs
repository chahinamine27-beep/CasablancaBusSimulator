using System;
using UnityEngine;
using CasablancaBus.Bus;
using CasablancaBus.World;

namespace CasablancaBus.Traffic
{
    public enum ViolationType
    {
        RedLight,          // Feu rouge - 700 MAD
        SpeedingRadar,     // Excès de vitesse (Radar) - 300 to 700 MAD
        WrongLaneOrStop,   // Sens interdit / Non-respect STOP - 500 MAD
        Collision,         // Accident / Collision - 800 MAD
        NoHeadlightsNight  // Conduite de nuit sans phares - 300 MAD
    }

    /// <summary>
    /// Moroccan Traffic Penalty & Fine System (عقوبات المرور).
    /// Issues realistic MAD fines and deducts driver rating points.
    /// </summary>
    public class TrafficPenaltySystem : MonoBehaviour
    {
        [SerializeField] private BusController bus;
        [SerializeField] private float startingBalanceMAD = 2500f;
        [SerializeField] private float driverRating = 100f;

        public float BalanceMAD { get; private set; }
        public float DriverRating => driverRating;
        public float CurrentZoneSpeedLimitKmh { get; set; } = 60f;

        public event Action<string, int, float> OnPenaltyIssued;

        private float nightHeadlightTimer;
        private float penaltyCooldown;

        public static TrafficPenaltySystem Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            BalanceMAD = startingBalanceMAD;
        }

        private void Update()
        {
            if (bus == null) return;
            if (penaltyCooldown > 0f) penaltyCooldown -= Time.deltaTime;

            // Check driving at night without headlights
            bool isNight = DayNightCycleController.Instance != null && DayNightCycleController.Instance.IsNightTime;
            if (isNight && bus.SpeedKmh > 12f && !bus.HeadlightsOn)
            {
                nightHeadlightTimer += Time.deltaTime;
                if (nightHeadlightTimer >= 6f)
                {
                    nightHeadlightTimer = 0f;
                    IssueFine(ViolationType.NoHeadlightsNight, "Driving at night without headlights / السياقة ليلاً بدون أضواء", 300, 5f);
                }
            }
            else
            {
                nightHeadlightTimer = 0f;
            }
        }

        public void TriggerSpeedRadarCheck(float radarLimitKmh)
        {
            if (bus == null || penaltyCooldown > 0f) return;
            float excess = bus.SpeedKmh - radarLimitKmh;
            if (excess > 5f)
            {
                int fine = excess > 25f ? 700 : (excess > 15f ? 500 : 300);
                IssueFine(ViolationType.SpeedingRadar, $"Speed Radar ({Mathf.RoundToInt(bus.SpeedKmh)}/{radarLimitKmh} km/h) / مخالفة رادار السرعة", fine, 8f);
            }
        }

        public void TriggerRedLightViolation()
        {
            if (penaltyCooldown > 0f) return;
            IssueFine(ViolationType.RedLight, "Ran Red Light (Feu Rouge) / تجاوز الضوء الأحمر", 700, 12f);
        }

        public void TriggerStopOrWrongLaneViolation()
        {
            if (penaltyCooldown > 0f) return;
            IssueFine(ViolationType.WrongLaneOrStop, "Ignored STOP / Wrong Lane / عدم احترام علامة قف", 500, 8f);
        }

        public void TriggerCollisionViolation(string hitObjectName)
        {
            if (penaltyCooldown > 0f) return;
            IssueFine(ViolationType.Collision, $"Collision ({hitObjectName}) / حادث اصطدام", 800, 15f);
        }

        public void AddEarnings(int amountMAD)
        {
            BalanceMAD += amountMAD;
        }

        private void IssueFine(ViolationType type, string description, int fineMAD, float ratingLoss)
        {
            penaltyCooldown = 3.5f;
            BalanceMAD -= fineMAD;
            driverRating = Mathf.Clamp(driverRating - ratingLoss, 0f, 100f);
            Debug.Log($"[TrafficPenalty] {description} | -{fineMAD} MAD | Rating: {driverRating:F0}%");
            OnPenaltyIssued?.Invoke(description, fineMAD, driverRating);
        }
    }
}
