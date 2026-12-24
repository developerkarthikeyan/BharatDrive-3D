using UnityEngine;
using BharatDrive.Core;
using BharatDrive.Vehicle;

namespace BharatDrive.World
{
    /// <summary>
    /// NHAI FASTag Toll Plaza along Tamil Nadu highways.
    /// Deducts ₹85 via WalletSystem and lifts the boom barrier.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class TollPlazaZone : MonoBehaviour
    {
        public string plazaName = "NH48 FASTag Toll";
        public float tollFeeInr = 85f;
        public Transform boomBarrier;

        private bool _barrierOpen;
        private float _openTimer;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Update()
        {
            if (boomBarrier != null)
            {
                float targetZ = _barrierOpen ? -75f : 0f;
                Quaternion targetRot = Quaternion.Euler(0f, 0f, targetZ);
                boomBarrier.localRotation = Quaternion.Slerp(boomBarrier.localRotation, targetRot, Time.deltaTime * 6f);
            }

            if (_barrierOpen)
            {
                _openTimer -= Time.deltaTime;
                if (_openTimer <= 0f) _barrierOpen = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<RealisticCarController>() == null) return;
            if (_barrierOpen) return;

            if (WalletSystem.Instance != null)
                WalletSystem.Instance.TrySpend(tollFeeInr, plazaName);

            _barrierOpen = true;
            _openTimer = 6f;
        }
    }
}
