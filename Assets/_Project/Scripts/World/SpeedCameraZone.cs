using UnityEngine;
using BharatDrive.Core;
using BharatDrive.Vehicle;

namespace BharatDrive.World
{
    /// <summary>
    /// Tamil Nadu Highway Speed Camera (e-Challan).
    /// Issues a ₹500 fine if player passes faster than speedLimitKmh.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SpeedCameraZone : MonoBehaviour
    {
        public string cameraLocation = "NH48 Speed Camera";
        public float speedLimitKmh = 100f;
        public float fineInr = 500f;

        private float _cooldown;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Update()
        {
            if (_cooldown > 0f) _cooldown -= Time.deltaTime;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_cooldown > 0f) return;
            var car = other.GetComponentInParent<RealisticCarController>();
            if (car == null) return;

            if (car.CurrentSpeedKmh > speedLimitKmh)
            {
                _cooldown = 15f;
                if (WalletSystem.Instance != null)
                {
                    WalletSystem.Instance.TrySpend(fineInr, $"e-Challan ({Mathf.RoundToInt(car.CurrentSpeedKmh)} km/h)");
                }
            }
        }
    }
}
