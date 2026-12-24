using UnityEngine;
using UnityEngine.UI;
using BharatDrive.Vehicle;

namespace BharatDrive.Cockpit
{
    /// <summary>
    /// Drives the 3D cockpit instrument cluster: Speedometer needle, RPM needle,
    /// Fuel gauge needle, digital speed/gear readout, and warning/indicator lamps.
    /// </summary>
    public class DashboardController : MonoBehaviour
    {
        [Header("Target Vehicle")]
        public RealisticCarController car;
        public FuelSystem fuelSystem;
        public VehicleLights lights;

        [Header("3D Analog Needles (Local Z Rotation)")]
        public Transform speedNeedle;
        public float speedMinAngle = 130f;
        public float speedMaxAngle = -130f;
        public float gaugeMaxSpeedKmh = 220f;

        public Transform rpmNeedle;
        public float rpmMinAngle = 130f;
        public float rpmMaxAngle = -130f;

        public Transform fuelNeedle;
        public float fuelEmptyAngle = 55f;
        public float fuelFullAngle = -55f;

        [Header("3D / World-Space Cluster Text (Optional)")]
        public TextMesh digitalSpeedText;
        public TextMesh digitalGearText;

        [Header("Dashboard Warning Lamps (Optional)")]
        public Renderer lowFuelLamp;
        public Renderer leftTurnLamp;
        public Renderer rightTurnLamp;
        public Renderer highBeamLamp;

        private void Update()
        {
            if (car == null) return;

            // Speedometer Needle
            if (speedNeedle != null)
            {
                float t = Mathf.Clamp01(car.CurrentSpeedKmh / gaugeMaxSpeedKmh);
                float angle = Mathf.Lerp(speedMinAngle, speedMaxAngle, t);
                speedNeedle.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            // RPM Needle
            if (rpmNeedle != null && car.config != null)
            {
                float t = Mathf.Clamp01(car.CurrentRpm / Mathf.Max(1f, car.config.maxRpm));
                float angle = Mathf.Lerp(rpmMinAngle, rpmMaxAngle, t);
                rpmNeedle.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            // Fuel Needle
            if (fuelNeedle != null && fuelSystem != null)
            {
                float angle = Mathf.Lerp(fuelEmptyAngle, fuelFullAngle, fuelSystem.FuelNormalized);
                fuelNeedle.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            if (digitalSpeedText != null)
                digitalSpeedText.text = $"{Mathf.RoundToInt(car.CurrentSpeedKmh)}";

            if (digitalGearText != null)
                digitalGearText.text = car.GetGearDisplay();

            // Cluster Lamps
            SetLamp(lowFuelLamp, fuelSystem != null && fuelSystem.IsLowFuel ? new Color(2.5f, 0.7f, 0f) : Color.black);
            SetLamp(leftTurnLamp, lights != null && lights.LeftIndicatorOn && lights.IndicatorBlinkState ? new Color(0.1f, 2.2f, 0.2f) : Color.black);
            SetLamp(rightTurnLamp, lights != null && lights.RightIndicatorOn && lights.IndicatorBlinkState ? new Color(0.1f, 2.2f, 0.2f) : Color.black);
            SetLamp(highBeamLamp, lights != null && lights.HeadlightMode == 2 ? new Color(0.2f, 0.8f, 2.5f) : Color.black);
        }

        private static void SetLamp(Renderer r, Color emission)
        {
            if (r == null || r.material == null) return;
            r.material.EnableKeyword("_EMISSION");
            r.material.SetColor("_EmissionColor", emission);
        }
    }
}
