using System.Collections.Generic;
using UnityEngine;
using CasablancaBus.Bus;
using CasablancaBus.Traffic;

namespace CasablancaBus.World
{
    [System.Serializable]
    public class BusStopZone
    {
        public string stopName;
        public string arabicName;
        public Vector3 position;
        public int waitingPassengers = 6;
        public int farePerPassengerMAD = 6; // Realistic Casabus ticket ~5-6 MAD
    }

    /// <summary>
    /// Manages Casablanca bus routes (Depot HQ -> Hassan II Mosque -> Ain Diab Corniche
    /// -> Twin Center -> Blvd Mohammed V -> Casa-Port) and passenger boarding.
    /// </summary>
    public class CasablancaRouteManager : MonoBehaviour
    {
        [SerializeField] private BusController bus;
        [SerializeField] private Transform glowingObjectiveMarker;
        [SerializeField] private List<BusStopZone> routeStops = new List<BusStopZone>
        {
            new BusStopZone { stopName = "Casabus Depot HQ", arabicName = "مقر الحافلات", position = new Vector3(0, 0, 0), waitingPassengers = 0 },
            new BusStopZone { stopName = "Hassan II Mosque", arabicName = "مسجد الحسن الثاني", position = new Vector3(0, 0, 140), waitingPassengers = 8 },
            new BusStopZone { stopName = "Ain Diab Corniche", arabicName = "كورنيش عين الذئاب", position = new Vector3(120, 0, 260), waitingPassengers = 6 },
            new BusStopZone { stopName = "Twin Center", arabicName = "توين سنتر", position = new Vector3(240, 0, 140), waitingPassengers = 10 },
            new BusStopZone { stopName = "Blvd Mohammed V", arabicName = "شارع محمد الخامس", position = new Vector3(240, 0, 0), waitingPassengers = 7 },
            new BusStopZone { stopName = "Casa-Port Station", arabicName = "محطة الدار البيضاء الميناء", position = new Vector3(110, 0, -90), waitingPassengers = 9 }
        };

        public int CurrentStopIndex { get; private set; } = 1;
        public int PassengersOnBoard { get; private set; }
        public BusStopZone CurrentTargetStop => routeStops[CurrentStopIndex];

        private void Start() => MoveMarkerToCurrentStop();

        private void Update()
        {
            if (bus == null || routeStops.Count == 0) return;

            var stop = routeStops[CurrentStopIndex];
            float dist = Vector3.Distance(bus.transform.position, stop.position);

            // Player must stop at marker and open pneumatic doors to board passengers
            if (dist < 7.5f && bus.SpeedKmh < 2f && bus.DoorsOpen)
            {
                CompleteStop(stop);
            }
        }

        private void CompleteStop(BusStopZone stop)
        {
            int alighting = Mathf.Min(PassengersOnBoard, Random.Range(2, 6));
            PassengersOnBoard -= alighting;
            PassengersOnBoard += stop.waitingPassengers;

            int earnings = stop.waitingPassengers * stop.farePerPassengerMAD;
            TrafficPenaltySystem.Instance?.AddEarnings(earnings);

            Debug.Log($"[Route] Stop completed: {stop.stopName} (+{earnings} MAD, Onboard: {PassengersOnBoard})");
            CurrentStopIndex = (CurrentStopIndex + 1) % routeStops.Count;
            MoveMarkerToCurrentStop();
        }

        private void MoveMarkerToCurrentStop()
        {
            if (glowingObjectiveMarker != null && routeStops.Count > 0)
                glowingObjectiveMarker.position = routeStops[CurrentStopIndex].position + Vector3.up * 0.15f;
        }
    }
}
