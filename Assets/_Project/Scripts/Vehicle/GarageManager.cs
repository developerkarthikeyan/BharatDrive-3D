using UnityEngine;

namespace BharatDrive.Vehicle
{
    /// <summary>
    /// Allows live switching between top-selling Indian cars in the Garage.
    /// Updates physics config, fuel tank, and body proportions/paint.
    /// </summary>
    public class GarageManager : MonoBehaviour
    {
        public RealisticCarController targetCar;
        public FuelSystem targetFuel;
        public Transform carBodyShell;

        public readonly string[] AvailableCars = new[]
        {
            "Mahindra Scorpio-N",
            "Toyota Fortuner",
            "Hyundai Creta",
            "Tata Nexon",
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
            {
                var rend = carBodyShell.GetComponent<Renderer>();
                switch (carName)
                {
                    case "Toyota Fortuner":
                        carBodyShell.localScale = new Vector3(1.98f, 1.22f, 4.80f);
                        if (rend != null) rend.material.color = new Color(0.92f, 0.93f, 0.95f); // Pearl White
                        break;
                    case "Hyundai Creta":
                        carBodyShell.localScale = new Vector3(1.82f, 1.05f, 4.32f);
                        if (rend != null) rend.material.color = new Color(0.68f, 0.14f, 0.16f); // Fiery Red
                        break;
                    case "Tata Nexon":
                        carBodyShell.localScale = new Vector3(1.80f, 1.04f, 3.99f);
                        if (rend != null) rend.material.color = new Color(0.14f, 0.34f, 0.56f); // Creative Ocean Blue
                        break;
                    case "Maruti Suzuki Swift":
                        carBodyShell.localScale = new Vector3(1.73f, 0.92f, 3.86f);
                        if (rend != null) rend.material.color = new Color(0.86f, 0.42f, 0.08f); // Sizzling Orange
                        break;
                    default: // Mahindra Scorpio-N
                        carBodyShell.localScale = new Vector3(1.92f, 1.15f, 4.65f);
                        if (rend != null) rend.material.color = new Color(0.12f, 0.14f, 0.17f); // Napoli Black
                        break;
                }
            }
        }
    }
}
