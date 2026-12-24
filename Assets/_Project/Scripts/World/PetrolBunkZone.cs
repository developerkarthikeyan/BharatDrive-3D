using UnityEngine;
using BharatDrive.Vehicle;

namespace BharatDrive.World
{
    /// <summary>
    /// Indian Highway Petrol Bunk refueling zone.
    /// Player pulls into the bay, stops the car (< 3 km/h), and holds REFUEL to fill the tank.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PetrolBunkZone : MonoBehaviour
    {
        [Header("Station Details")]
        public string stationName = "Bharat Petroleum - NH48";
        public float refuelRateLitersPerSec = 6.5f;
        public float pricePerLiterInr = 102.50f;

        public bool PlayerInside { get; private set; }
        public float LastSessionCostInr { get; private set; }
        public float LastSessionLiters { get; private set; }

        private void Awake()
        {
            var col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<RealisticCarController>() != null)
            {
                PlayerInside = true;
                LastSessionCostInr = 0f;
                LastSessionLiters = 0f;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<RealisticCarController>() != null)
            {
                PlayerInside = false;
            }
        }

        public bool TryRefuelStep(RealisticCarController car, FuelSystem fuel, float dt)
        {
            if (!PlayerInside || car == null || fuel == null) return false;
            if (car.CurrentSpeedKmh > 3.0f) return false;
            if (fuel.IsFull) return false;

            float litersRequested = refuelRateLitersPerSec * dt;
            float cost = litersRequested * pricePerLiterInr;
            if (BharatDrive.Core.WalletSystem.Instance != null &&
                !BharatDrive.Core.WalletSystem.Instance.TrySpend(cost, "Petrol Bunk"))
            {
                return false;
            }

            float added = fuel.Refuel(litersRequested);
            LastSessionLiters += added;
            LastSessionCostInr += added * pricePerLiterInr;
            return added > 0f;
        }

        public string GetPromptText(RealisticCarController car, FuelSystem fuel)
        {
            if (car == null || fuel == null) return stationName;
            if (car.CurrentSpeedKmh > 3.0f) return $"{stationName}\nStop car to refuel";
            if (fuel.IsFull) return $"{stationName}\nTank Full! ({LastSessionLiters:0.0}L | ₹{LastSessionCostInr:0})";
            return $"{stationName}\nHold REFUEL (₹{pricePerLiterInr:0.00}/L) | Filled: {LastSessionLiters:0.0}L (₹{LastSessionCostInr:0})";
        }
    }
}
