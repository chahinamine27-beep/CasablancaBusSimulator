using UnityEngine;

namespace CasablancaBus.Bus
{
    public enum DriveMode { Drive, Neutral, Reverse }
    public enum TransmissionType { Automatic, Manual }

    /// <summary>
    /// Realistic heavy city-bus controller (Casabus / Alsa style) with D/N/R shifter,
    /// Automatic & Manual (clutch + 6-speed gearbox), suspension tuning, fuel, and tire PSI integration.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class BusController : MonoBehaviour
    {
        [Header("Wheel Colliders")]
        [SerializeField] private WheelCollider frontLeftWheel;
        [SerializeField] private WheelCollider frontRightWheel;
        [SerializeField] private WheelCollider rearLeftWheel;
        [SerializeField] private WheelCollider rearRightWheel;

        [Header("Wheel Visual Meshes")]
        [SerializeField] private Transform frontLeftMesh;
        [SerializeField] private Transform frontRightMesh;
        [SerializeField] private Transform rearLeftMesh;
        [SerializeField] private Transform rearRightMesh;

        [Header("Bus Specs")]
        [SerializeField] private float maxMotorTorque = 2400f;
        [SerializeField] private float maxBrakeTorque = 4200f;
        [SerializeField] private float maxSteerAngle = 36f;
        [SerializeField] private float maxSpeedKmh = 85f;
        [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.55f, 0.2f);

        [Header("Transmission & Fuel")]
        [SerializeField] private TransmissionType transmissionType = TransmissionType.Automatic;
        [SerializeField] private DriveMode driveMode = DriveMode.Drive;
        [SerializeField] private float[] gearRatios = { 3.6f, 2.4f, 1.7f, 1.25f, 1.0f, 0.82f };
        [SerializeField] private float fuelLiters = 180f;
        [SerializeField] private float maxFuelLiters = 220f;

        [Header("Subsystems")]
        [SerializeField] private TirePressureSystem tirePressure;

        // Runtime inputs (driven by MobileHUDController or keyboard for testing)
        public float SteerInput { get; set; }
        public float ThrottleInput { get; set; }
        public float BrakeInput { get; set; }
        public bool ClutchPressed { get; set; }
        public bool HandbrakeActive { get; set; } = true;
        public bool EngineRunning { get; private set; }
        public bool HeadlightsOn { get; set; }
        public bool WipersOn { get; set; }
        public bool DoorsOpen { get; set; }

        public int CurrentGear { get; private set; } = 1;
        public float EngineRPM { get; private set; } = 650f;
        public float SpeedKmh => rb != null ? rb.linearVelocity.magnitude * 3.6f : 0f;
        public float FuelPercent => Mathf.Clamp01(fuelLiters / maxFuelLiters);
        public DriveMode CurrentDriveMode => driveMode;
        public TransmissionType CurrentTransmission => transmissionType;

        private Rigidbody rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.mass = 11500f; // Realistic 11.5-ton city bus
            rb.centerOfMass += centerOfMassOffset;
            if (tirePressure == null) tirePressure = GetComponent<TirePressureSystem>();
        }

        public void SetEngineState(bool running) => EngineRunning = running;
        public void SetDriveMode(DriveMode mode) => driveMode = mode;
        public void SetTransmission(TransmissionType type) => transmissionType = type;

        public void ShiftUp()
        {
            if (transmissionType == TransmissionType.Manual && !ClutchPressed) return;
            CurrentGear = Mathf.Min(gearRatios.Length, CurrentGear + 1);
        }

        public void ShiftDown()
        {
            if (transmissionType == TransmissionType.Manual && !ClutchPressed) return;
            CurrentGear = Mathf.Max(1, CurrentGear - 1);
        }

        public void Refuel(float liters) => fuelLiters = Mathf.Min(maxFuelLiters, fuelLiters + liters);

        private void FixedUpdate()
        {
            if (frontLeftWheel == null || rearLeftWheel == null) return;

            float grip = tirePressure != null ? tirePressure.GripMultiplier : 1f;
            float speed = SpeedKmh;

            // Steering (reduced sensitivity at higher speed for stability)
            float speedFactor = Mathf.Lerp(1f, 0.48f, speed / maxSpeedKmh);
            float steer = SteerInput * maxSteerAngle * speedFactor * grip;
            frontLeftWheel.steerAngle = steer;
            frontRightWheel.steerAngle = steer;

            // Auto shifting
            if (transmissionType == TransmissionType.Automatic && driveMode == DriveMode.Drive)
            {
                if (EngineRPM > 2100f && CurrentGear < gearRatios.Length) CurrentGear++;
                else if (EngineRPM < 950f && CurrentGear > 1) CurrentGear--;
            }

            // Engine & Torque calculation
            float torque = 0f;
            bool canMove = EngineRunning && fuelLiters > 0.05f && !DoorsOpen && !HandbrakeActive;

            if (canMove && driveMode != DriveMode.Neutral)
            {
                if (transmissionType == TransmissionType.Manual && ClutchPressed)
                {
                    torque = 0f;
                }
                else
                {
                    float direction = driveMode == DriveMode.Reverse ? -0.65f : 1f;
                    float gearRatio = gearRatios[Mathf.Clamp(CurrentGear - 1, 0, gearRatios.Length - 1)];
                    if (speed < maxSpeedKmh)
                        torque = ThrottleInput * maxMotorTorque * gearRatio * direction * grip;
                }

                // Fuel burn scaled by tire PSI
                float psiPenalty = tirePressure != null ? tirePressure.FuelConsumptionMultiplier : 1f;
                fuelLiters = Mathf.Max(0f, fuelLiters - (0.008f + ThrottleInput * 0.045f) * psiPenalty * Time.fixedDeltaTime);
            }

            rearLeftWheel.motorTorque = torque;
            rearRightWheel.motorTorque = torque;

            // Braking & Handbrake
            float brake = (HandbrakeActive || DoorsOpen) ? maxBrakeTorque * 1.4f : BrakeInput * maxBrakeTorque;
            frontLeftWheel.brakeTorque = brake * 0.6f;
            frontRightWheel.brakeTorque = brake * 0.6f;
            rearLeftWheel.brakeTorque = brake;
            rearRightWheel.brakeTorque = brake;

            // Simulated RPM for speedometer/tachometer & audio
            float targetRPM = EngineRunning
                ? Mathf.Clamp(650f + (speed / maxSpeedKmh) * 1850f + ThrottleInput * 550f, 650f, 2600f)
                : 0f;
            EngineRPM = Mathf.Lerp(EngineRPM, targetRPM, Time.fixedDeltaTime * 5f);

            if (tirePressure != null) tirePressure.SimulateWear(speed, Time.fixedDeltaTime);

            UpdateWheelVisual(frontLeftWheel, frontLeftMesh);
            UpdateWheelVisual(frontRightWheel, frontRightMesh);
            UpdateWheelVisual(rearLeftWheel, rearLeftMesh);
            UpdateWheelVisual(rearRightWheel, rearRightMesh);
        }

        private void UpdateWheelVisual(WheelCollider col, Transform mesh)
        {
            if (col == null || mesh == null) return;
            col.GetWorldPose(out Vector3 pos, out Quaternion rot);
            mesh.SetPositionAndRotation(pos, rot);
        }
    }
}
