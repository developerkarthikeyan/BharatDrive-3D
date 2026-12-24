using UnityEngine;

namespace BharatDrive.Core
{
    /// <summary>
    /// Persists player progress (₹ Wallet, Selected Car, Odometer, Steering Mode)
    /// across Android & Unity Editor sessions via PlayerPrefs.
    /// </summary>
    public static class SaveSystem
    {
        private const string KeyWallet = "BD3D_WalletInr";
        private const string KeyCar = "BD3D_SelectedCar";
        private const string KeyOdometer = "BD3D_OdometerKm";
        private const string KeySteerMode = "BD3D_SteerMode";

        public static void SaveAll(float walletInr, string carName, float odometerKm, SteerControlMode steerMode)
        {
            PlayerPrefs.SetFloat(KeyWallet, walletInr);
            PlayerPrefs.SetString(KeyCar, carName);
            PlayerPrefs.SetFloat(KeyOdometer, odometerKm);
            PlayerPrefs.SetInt(KeySteerMode, (int)steerMode);
            PlayerPrefs.Save();
        }

        public static float LoadWallet(float defaultBalance = 5000f)
        {
            return PlayerPrefs.HasKey(KeyWallet) ? PlayerPrefs.GetFloat(KeyWallet) : defaultBalance;
        }

        public static string LoadSelectedCar(string defaultCar = "Mahindra Scorpio-N")
        {
            return PlayerPrefs.GetString(KeyCar, defaultCar);
        }

        public static float LoadOdometerKm()
        {
            return PlayerPrefs.GetFloat(KeyOdometer, 0f);
        }

        public static SteerControlMode LoadSteerMode()
        {
            return (SteerControlMode)PlayerPrefs.GetInt(KeySteerMode, (int)SteerControlMode.Buttons);
        }
    }
}
