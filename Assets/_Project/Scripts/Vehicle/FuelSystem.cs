using UnityEngine;
using BharatDrive.Core;

namespace BharatDrive.Vehicle
{
    /// <summary>
    /// Simulates realistic fuel tank capacity, RPM/throttle-based fuel burn,
    /// low-fuel warning, and Petrol Bunk refueling.
    /// </summary>
    [RequireComponent(typeof(RealisticCarController))]
    public class FuelSystem : MonoBehaviour
    {
        public float currentFuelLiters = 45f;
        public float lowFuelThresholdRatio = 0.15f;

        public float TankCapacity => _car != null && _car.config != null ? _car.config.fuelTankCapacityLiters : 57f;
        public float FuelNormalized => Mathf.Clamp01(currentFuelLiters / Mathf.Max(1f, TankCapacity));
        public bool HasFuel => currentFuelLiters > 0.01f;
        public bool IsLowFuel => FuelNormalized <= lowFuelThresholdRatio;
        public bool IsFull => currentFuelLiters >= TankCapacity - 0.05f;

        private RealisticCarController _car;

        private void Awake()
        {
            _car = GetComponent<RealisticCarController>();
            if (_car.config != null)
            {
                currentFuelLiters = Mathf.Min(currentFuelLiters, _car.config.fuelTankCapacityLiters);
            }
        }

        private void Update()
        {
            if (_car == null || !_car.engineRunning || !HasFuel) return;

            float throttle = InputManager.Instance != null ? InputManager.Instance.ThrottleInput : 0f;
            float baseBurnPerSec = _car.config.baseFuelBurnLitersPerHour / 3600f;
            float loadBurnPerSec = (_car.CurrentRpm / Mathf.Max(1f, _car.config.maxRpm))
                                   * (0.35f + throttle * 1.4f)
                                   * _car.config.loadFuelBurnFactor * 10f;

            currentFuelLiters = Mathf.Max(0f, currentFuelLiters - (baseBurnPerSec + loadBurnPerSec) * Time.deltaTime);
        }

        public float Refuel(float litersToAdd)
        {
            float before = currentFuelLiters;
            currentFuelLiters = Mathf.Clamp(currentFuelLiters + litersToAdd, 0f, TankCapacity);
            return currentFuelLiters - before;
        }
    }
}
