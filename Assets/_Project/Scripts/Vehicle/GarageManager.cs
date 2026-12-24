using UnityEngine;
using BharatDrive.Cockpit;

namespace BharatDrive.Vehicle
{
    /// <summary>
    /// Allows live switching between 4 detailed Indian car models in the Garage:
    /// Mahindra Scorpio-N, Toyota Fortuner, Hyundai Creta, and Maruti Suzuki Swift.
    /// </summary>
    public class GarageManager : MonoBehaviour
    {
        public RealisticCarController targetCar;
        public FuelSystem targetFuel;
        public VehicleLights targetLights;
        public WiperController targetWiper;
        public GameObject carBodyShell;

        public readonly string[] AvailableCars = new[]
        {
            "Mahindra Scorpio-N",
            "Toyota Fortuner",
            "Hyundai Creta",
            "Maruti Suzuki Swift"
        };

        public int CurrentIndex { get; private set; }

        public void SelectNextCar()
        {
            CurrentIndex = (CurrentIndex + 1) % AvailableCars.Length;
            ApplyCar(AvailableCars[CurrentIndex]);
        }

        public void ApplyCar(string carName)
        {
            if (targetCar == null) return;

            var cfg = VehicleConfig.CreateRuntimePreset(carName);
            targetCar.config = cfg;

            var rb = targetCar.GetComponent<Rigidbody>();
            if (rb != null) rb.mass = cfg.massKg;

            if (targetFuel != null)
                targetFuel.currentFuelLiters = cfg.fuelTankCapacityLiters * 0.85f;

            if (carBodyShell != null)
                Destroy(carBodyShell);

            carBodyShell = DetailedVehicleBuilder.BuildBodyAndCockpit(
                targetCar.transform,
                carName,
                targetCar,
                targetFuel,
                targetLights,
                targetWiper);
        }
    }
}
