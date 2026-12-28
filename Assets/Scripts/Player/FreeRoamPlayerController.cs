using UnityEngine;
using CasablancaBus.Bus;

namespace CasablancaBus.Player
{
    /// <summary>
    /// Allows the player to exit the bus when stopped, walk around the vehicle or
    /// Casablanca Bus Company HQ, inspect/inflate tires, and re-enter the driver's seat.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FreeRoamPlayerController : MonoBehaviour
    {
        [SerializeField] private BusController bus;
        [SerializeField] private TirePressureSystem tireSystem;
        [SerializeField] private Transform busExitPoint;
        [SerializeField] private Camera busCockpitCamera;
        [SerializeField] private Camera walkingCamera;
        [SerializeField] private float walkSpeed = 4.2f;

        public bool IsWalkingMode { get; private set; }
        public Vector2 MoveInput { get; set; }
        public Vector2 LookInput { get; set; }

        private CharacterController cc;
        private float pitch;

        private void Awake()
        {
            cc = GetComponent<CharacterController>();
            SetWalkingMode(false);
        }

        public void ToggleWalkMode()
        {
            if (bus == null) return;
            if (!IsWalkingMode && bus.SpeedKmh > 2f) return; // Must stop bus before exiting
            SetWalkingMode(!IsWalkingMode);
        }

        private void SetWalkingMode(bool walking)
        {
            IsWalkingMode = walking;
            if (busCockpitCamera != null) busCockpitCamera.enabled = !walking;
            if (walkingCamera != null) walkingCamera.enabled = walking;

            if (walking && busExitPoint != null)
            {
                cc.enabled = false;
                transform.position = busExitPoint.position;
                cc.enabled = true;
            }
        }

        public void InspectAndInflateTires()
        {
            if (!IsWalkingMode || tireSystem == null || bus == null) return;
            if (Vector3.Distance(transform.position, bus.transform.position) < 6f)
            {
                tireSystem.InflateAllTires();
                Debug.Log("[FreeRoam] Bus tires inflated to 110 PSI!");
            }
        }

        private void Update()
        {
            if (!IsWalkingMode) return;

            transform.Rotate(Vector3.up, LookInput.x * 120f * Time.deltaTime);
            pitch = Mathf.Clamp(pitch - LookInput.y * 90f * Time.deltaTime, -60f, 60f);
            if (walkingCamera != null)
                walkingCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            Vector3 move = (transform.right * MoveInput.x + transform.forward * MoveInput.y) * walkSpeed;
            move.y = -9.81f;
            cc.Move(move * Time.deltaTime);
        }
    }
}
