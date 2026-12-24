using UnityEngine;

namespace BharatDrive.Vehicle
{
    public enum DriveType
    {
        FWD,
        RWD,
        AWD
    }

    /// <summary>
    /// Data-driven vehicle specification for top-selling Indian cars.
    /// </summary>
    [CreateAssetMenu(fileName = "VehicleConfig", menuName = "BharatDrive/Vehicle Config")]
    public class VehicleConfig : ScriptableObject
    {
        [Header("Identity (Real Indian Cars)")]
        public string carName = "Mahindra Scorpio-N";
        public string category = "SUV";
        public string engineSpec = "2.2L mHawk Diesel";

        [Header("Mass & Drivetrain")]
        public float massKg = 1950f;
        public DriveType driveType = DriveType.RWD;
        public float maxMotorTorque = 420f;
        public float maxBrakeTorque = 3200f;
        public float handbrakeTorque = 4500f;
        public float maxSteerAngle = 34f;
        public float topSpeedKmh = 165f;

        [Header("Engine & Gearbox")]
        public float idleRpm = 800f;
        public float maxRpm = 5200f;
        public float[] gearRatios = new float[] { 3.75f, 2.25f, 1.52f, 1.15f, 0.88f, 0.72f };
        public float reverseGearRatio = 3.45f;
        public float finalDriveRatio = 3.73f;

        [Header("Fuel Tank & Consumption")]
        public float fuelTankCapacityLiters = 57f;
        public float baseFuelBurnLitersPerHour = 1.1f;
        public float loadFuelBurnFactor = 0.0022f; // Extra burn scaled by RPM & throttle

        [Header("Default Presets")]
        public static VehicleConfig CreateRuntimePreset(string presetName)
        {
            var cfg = CreateInstance<VehicleConfig>();
            switch (presetName)
            {
                case "Maruti Suzuki Swift":
                    cfg.carName = "Maruti Suzuki Swift";
                    cfg.category = "Hatchback";
                    cfg.engineSpec = "1.2L Z-Series Petrol";
                    cfg.massKg = 920f;
                    cfg.driveType = DriveType.FWD;
                    cfg.maxMotorTorque = 190f;
                    cfg.topSpeedKmh = 160f;
                    cfg.maxRpm = 6500f;
                    cfg.fuelTankCapacityLiters = 37f;
                    break;

                case "Tata Nexon":
                    cfg.carName = "Tata Nexon";
                    cfg.category = "Compact SUV";
                    cfg.engineSpec = "1.5L Revotorq Diesel";
                    cfg.massKg = 1280f;
                    cfg.driveType = DriveType.FWD;
                    cfg.maxMotorTorque = 260f;
                    cfg.topSpeedKmh = 165f;
                    cfg.maxRpm = 5000f;
                    cfg.fuelTankCapacityLiters = 44f;
                    break;

                case "Hyundai Creta":
                    cfg.carName = "Hyundai Creta";
                    cfg.category = "SUV";
                    cfg.engineSpec = "1.5L CRDi Diesel";
                    cfg.massKg = 1365f;
                    cfg.driveType = DriveType.FWD;
                    cfg.maxMotorTorque = 280f;
                    cfg.topSpeedKmh = 175f;
                    cfg.maxRpm = 5200f;
                    cfg.fuelTankCapacityLiters = 50f;
                    break;

                case "Toyota Fortuner":
                    cfg.carName = "Toyota Fortuner";
                    cfg.category = "Full-Size SUV";
                    cfg.engineSpec = "2.8L GD Diesel 4x4";
                    cfg.massKg = 2180f;
                    cfg.driveType = DriveType.AWD;
                    cfg.maxMotorTorque = 500f;
                    cfg.topSpeedKmh = 180f;
                    cfg.maxRpm = 4800f;
                    cfg.fuelTankCapacityLiters = 80f;
                    break;

                default: // Mahindra Scorpio-N
                    cfg.carName = "Mahindra Scorpio-N";
                    cfg.category = "SUV";
                    cfg.engineSpec = "2.2L mHawk Diesel";
                    cfg.massKg = 1950f;
                    cfg.driveType = DriveType.RWD;
                    cfg.maxMotorTorque = 420f;
                    cfg.topSpeedKmh = 165f;
                    cfg.maxRpm = 5200f;
                    cfg.fuelTankCapacityLiters = 57f;
                    break;
            }
            return cfg;
        }
    }
}
