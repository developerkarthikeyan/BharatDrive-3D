using System;
using UnityEngine;

namespace BharatDrive.Core
{
    /// <summary>
    /// Tracks player's Indian Rupee (₹) wallet for Petrol Bunk refueling and FASTag Toll Plazas.
    /// </summary>
    public class WalletSystem : MonoBehaviour
    {
        public static WalletSystem Instance { get; private set; }

        public float balanceInr = 5000f;
        public string lastTransactionMessage = "";

        public event Action<float, string> OnBalanceChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public bool TrySpend(float amountInr, string reason)
        {
            if (amountInr <= 0f) return true;
            if (balanceInr < amountInr)
            {
                lastTransactionMessage = $"Insufficient ₹ for {reason}";
                return false;
            }
            balanceInr -= amountInr;
            lastTransactionMessage = $"-₹{amountInr:0} ({reason})";
            OnBalanceChanged?.Invoke(balanceInr, lastTransactionMessage);
            return true;
        }

        public void AddMoney(float amountInr, string reason)
        {
            balanceInr += amountInr;
            lastTransactionMessage = $"+₹{amountInr:0} ({reason})";
            OnBalanceChanged?.Invoke(balanceInr, lastTransactionMessage);
        }
    }
}
