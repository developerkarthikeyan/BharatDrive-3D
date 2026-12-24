using UnityEngine;
using BharatDrive.Core;

namespace BharatDrive.Vehicle
{
    public enum TransmissionMode
    {
        Automatic,
        Manual
    }

    /// <summary>
    /// Realistic 4-wheel vehicle physics with Manual + Automatic gearbox,
    /// speed-sensitive steering, anti-roll bars, and fuel-cutoff integration.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class RealisticCarController : MonoBehaviour
    {
        [Header("Configuration")]
        public VehicleConfig config;
        public TransmissionMode transmissionMode = TransmissionMode.Automatic;
        public bool engineRunning = true;

        [Header("Wheel Colliders")]
        public WheelCollider frontLeftCollider;
        public WheelCollider frontRightCollider;
        public WheelCollider rearLeftCollider;
        public WheelCollider rearRightCollider;

        [Header("Wheel Visual Meshes")]
        public Transform frontLeftMesh;
        public Transform frontRightMesh;
        public Transform rearLeftMesh;
        public Transform rearRightMesh;

        [Header("Stability")]
        public Vector3 centerOfMassOffset = new Vector3(0f, -0.35f, 0.15f);
        public float antiRollStiffness = 5500f;

        // Live telemetry for Dashboard & HUD
        public float CurrentSpeedKmh { get; private set; }
        public float CurrentRpm { get; private set; }
        public int CurrentGear { get; private set; } = 1; // -1 = R, 0 = N, 1..6 = Forward
        public float CurrentSteerAngle { get; private set; }
        public bool IsReversing => CurrentGear == -1;
        public bool IsBraking { get; private set; }

        private Rigidbody _rb;
        private FuelSystem _fuelSystem;
        private float _smoothedSteer;
        private float _shiftCooldown;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _fuelSystem = GetComponent<FuelSystem>();

            if (config == null)
                config = VehicleConfig.CreateRuntimePreset("Mahindra Scorpio-N");

            _rb.mass = config.massKg;
            _rb.centerOfMass = centerOfMassOffset;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void OnEnable()
        {
            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnShiftUp += ShiftUp;
                InputManager.Instance.OnShiftDown += ShiftDown;
                InputManager.Instance.OnToggleTransmission += ToggleTransmissionMode;
                InputManager.Instance.OnEngineToggle += ToggleEngine;
            }
        }

        private void OnDisable()
        {
            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnShiftUp -= ShiftUp;
                InputManager.Instance.OnShiftDown -= ShiftDown;
                InputManager.Instance.OnToggleTransmission -= ToggleTransmissionMode;
                InputManager.Instance.OnEngineToggle -= ToggleEngine;
            }
        }

        private void FixedUpdate()
        {
            if (frontLeftCollider == null || InputManager.Instance == null) return;

            float dt = Time.fixedDeltaTime;
            _shiftCooldown = Mathf.Max(0f, _shiftCooldown - dt);

            float forwardVel = Vector3.Dot(transform.forward, _rb.velocity);
            CurrentSpeedKmh = Mathf.Abs(forwardVel) * 3.6f;

            bool hasFuel = _fuelSystem == null || _fuelSystem.HasFuel;
            if (!hasFuel) engineRunning = false;

            float throttle = engineRunning ? InputManager.Instance.ThrottleInput : 0f;
            float brake = InputManager.Instance.BrakeInput;
            bool handbrake = InputManager.Instance.HandbrakeInput;

            // Speed-sensitive steering (full lock at low speed, gentler at highway speed)
            float speedFactor = Mathf.InverseLerp(0f, 140f, CurrentSpeedKmh);
            float maxSteerAtSpeed = Mathf.Lerp(config.maxSteerAngle, config.maxSteerAngle * 0.38f, speedFactor);
            _smoothedSteer = Mathf.MoveTowards(_smoothedSteer, InputManager.Instance.SteerInput, dt * 4.5f);
            CurrentSteerAngle = _smoothedSteer * maxSteerAtSpeed;

            frontLeftCollider.steerAngle = CurrentSteerAngle;
            frontRightCollider.steerAngle = CurrentSteerAngle;

            // Automatic transmission logic
            if (transmissionMode == TransmissionMode.Automatic)
            {
                HandleAutomaticGearbox(forwardVel, throttle, brake);
            }

            // Compute RPM from wheel speed + gear ratio
            UpdateEngineRpm(throttle);

            // Apply drive & brake torques
            ApplyDrivetrain(throttle, brake, handbrake, forwardVel);

            // Anti-roll bars for realistic cornering on ghat roads
            ApplyAntiRoll(frontLeftCollider, frontRightCollider);
            ApplyAntiRoll(rearLeftCollider, rearRightCollider);

            // Sync visual wheels
            UpdateWheelVisual(frontLeftCollider, frontLeftMesh);
            UpdateWheelVisual(frontRightCollider, frontRightMesh);
            UpdateWheelVisual(rearLeftCollider, rearLeftMesh);
            UpdateWheelVisual(rearRightCollider, rearRightMesh);
        }

        private void HandleAutomaticGearbox(float forwardVel, float throttle, float brake)
        {
            if (_shiftCooldown > 0f) return;

            // Reverse engagement when stopped and holding brake
            if (CurrentGear >= 0 && forwardVel < 0.8f && brake > 0.2f && throttle < 0.1f)
            {
                CurrentGear = -1;
                _shiftCooldown = 0.35f;
                return;
            }

            // Return to 1st from Reverse when pressing throttle
            if (CurrentGear == -1 && throttle > 0.1f && forwardVel > -1.5f)
            {
                CurrentGear = 1;
                _shiftCooldown = 0.35f;
                return;
            }

            if (CurrentGear == 0) CurrentGear = 1;

            if (CurrentGear > 0)
            {
                if (CurrentRpm > config.maxRpm * 0.86f && CurrentGear < config.gearRatios.Length)
                {
                    CurrentGear++;
                    _shiftCooldown = 0.35f;
                }
                else if (CurrentRpm < config.idleRpm * 1.65f && CurrentGear > 1 && CurrentSpeedKmh < CurrentGear * 22f)
                {
                    CurrentGear--;
                    _shiftCooldown = 0.35f;
                }
            }
        }

        private void UpdateEngineRpm(float throttle)
        {
            if (!engineRunning)
            {
                CurrentRpm = Mathf.Lerp(CurrentRpm, 0f, Time.fixedDeltaTime * 5f);
                return;
            }

            float avgWheelRpm = (Mathf.Abs(rearLeftCollider.rpm) + Mathf.Abs(rearRightCollider.rpm)) * 0.5f;
            float ratio = 0f;
            if (CurrentGear == -1) ratio = config.reverseGearRatio;
            else if (CurrentGear > 0 && CurrentGear <= config.gearRatios.Length) ratio = config.gearRatios[CurrentGear - 1];

            float wheelDrivenRpm = avgWheelRpm * ratio * config.finalDriveRatio;
            float targetRpm = CurrentGear == 0
                ? Mathf.Lerp(config.idleRpm, config.maxRpm * 0.9f, throttle)
                : Mathf.Max(config.idleRpm + throttle * 650f, wheelDrivenRpm);

            CurrentRpm = Mathf.Clamp(Mathf.Lerp(CurrentRpm, targetRpm, Time.fixedDeltaTime * 8f), 0f, config.maxRpm);
        }

        private void ApplyDrivetrain(float throttle, float brake, bool handbrake, float forwardVel)
        {
            float motorTorque = 0f;
            float brakeTorque = 0f;

            if (CurrentGear == -1)
            {
                // In reverse: Brake pedal reverses in Auto, or Throttle reverses in Manual
                float revDrive = transmissionMode == TransmissionMode.Automatic ? brake : throttle;
                float revBrake = transmissionMode == TransmissionMode.Automatic ? throttle : brake;

                if (CurrentSpeedKmh < 45f && engineRunning)
                    motorTorque = -revDrive * config.maxMotorTorque * 0.75f;
                brakeTorque = revBrake * config.maxBrakeTorque;
                IsBraking = revBrake > 0.05f;
            }
            else if (CurrentGear > 0)
            {
                float gearRatio = config.gearRatios[CurrentGear - 1];
                float torqueScale = gearRatio / config.gearRatios[0];
                if (CurrentSpeedKmh < config.topSpeedKmh && engineRunning)
                {
                    motorTorque = throttle * config.maxMotorTorque * Mathf.Lerp(1.1f, 0.45f, 1f - torqueScale);
                }

                // If moving backward and pressing brake, brake; if stopped in auto, brake holds
                brakeTorque = brake * config.maxBrakeTorque;
                IsBraking = brake > 0.05f || handbrake;
            }
            else // Neutral
            {
                brakeTorque = brake * config.maxBrakeTorque;
                IsBraking = brake > 0.05f || handbrake;
            }

            float frontMotor = (config.driveType == DriveType.FWD || config.driveType == DriveType.AWD) ? motorTorque : 0f;
            float rearMotor = (config.driveType == DriveType.RWD || config.driveType == DriveType.AWD) ? motorTorque : 0f;
            if (config.driveType == DriveType.AWD)
            {
                frontMotor *= 0.5f;
                rearMotor *= 0.5f;
            }

            frontLeftCollider.motorTorque = frontMotor;
            frontRightCollider.motorTorque = frontMotor;
            rearLeftCollider.motorTorque = rearMotor;
            rearRightCollider.motorTorque = rearMotor;

            float rearBrake = handbrake ? Mathf.Max(brakeTorque, config.handbrakeTorque) : brakeTorque;
            frontLeftCollider.brakeTorque = brakeTorque;
            frontRightCollider.brakeTorque = brakeTorque;
            rearLeftCollider.brakeTorque = rearBrake;
            rearRightCollider.brakeTorque = rearBrake;
        }

        private void ApplyAntiRoll(WheelCollider left, WheelCollider right)
        {
            float travelL = 1f;
            float travelR = 1f;

            bool groundedL = left.GetGroundHit(out WheelHit hitL);
            if (groundedL) travelL = (-left.transform.InverseTransformPoint(hitL.point).y - left.radius) / left.suspensionDistance;

            bool groundedR = right.GetGroundHit(out WheelHit hitR);
            if (groundedR) travelR = (-right.transform.InverseTransformPoint(hitR.point).y - right.radius) / right.suspensionDistance;

            float antiRollForce = (travelL - travelR) * antiRollStiffness;
            if (groundedL) _rb.AddForceAtPosition(left.transform.up * -antiRollForce, left.transform.position);
            if (groundedR) _rb.AddForceAtPosition(right.transform.up * antiRollForce, right.transform.position);
        }

        private static void UpdateWheelVisual(WheelCollider col, Transform mesh)
        {
            if (col == null || mesh == null) return;
            col.GetWorldPose(out Vector3 pos, out Quaternion rot);
            mesh.SetPositionAndRotation(pos, rot);
        }

        public void ShiftUp()
        {
            if (transmissionMode != TransmissionMode.Manual) return;
            if (CurrentGear < config.gearRatios.Length) CurrentGear++;
        }

        public void ShiftDown()
        {
            if (transmissionMode != TransmissionMode.Manual) return;
            if (CurrentGear > -1) CurrentGear--;
        }

        public void ToggleTransmissionMode()
        {
            transmissionMode = transmissionMode == TransmissionMode.Automatic
                ? TransmissionMode.Manual
                : TransmissionMode.Automatic;
        }

        public void ToggleEngine()
        {
            if (_fuelSystem != null && !_fuelSystem.HasFuel)
            {
                engineRunning = false;
                return;
            }
            engineRunning = !engineRunning;
        }

        public string GetGearDisplay()
        {
            if (CurrentGear == -1) return "R";
            if (CurrentGear == 0) return "N";
            return CurrentGear.ToString();
        }
    }
}
