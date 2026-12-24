using UnityEngine;
using UnityEngine.UI;
using BharatDrive.Core;
using BharatDrive.Vehicle;
using BharatDrive.Cockpit;
using BharatDrive.World;

using BharatDrive.World.TamilNadu;

namespace BharatDrive.UI
{
    /// <summary>
    /// Landscape Mobile HUD:
    /// - Left Side: Steering (Left / Right) + Turn Indicators
    /// - Right Side: Brake / Gas / Handbrake Pedals + Manual/Auto Gear Shifter
    /// - Top Bar: Speed, Gear, Fuel Bar, Time of Day, GPS Nearest City, ₹ Wallet, Garage, Camera, Headlights
    /// </summary>
    public class LandscapeTouchHUD : MonoBehaviour
    {
        [Header("References")]
        public RealisticCarController car;
        public FuelSystem fuelSystem;
        public VehicleLights lights;
        public CameraManager cameraManager;
        public DayNightCycle dayNight;
        public PetrolBunkZone activeBunk;
        public GarageManager garageManager;
        public TamilNaduWorldLoader tnWorld;
        public MissionManager missionManager;
        public WeatherSystem weatherSystem;
        public WiperController wiperController;

        [Header("Touch Controls (Left = Steer, Right = Pedals)")]
        public MobileTouchButton steerLeftBtn;
        public MobileTouchButton steerRightBtn;
        public MobileTouchButton gasPedalBtn;
        public MobileTouchButton brakePedalBtn;
        public MobileTouchButton handbrakeBtn;

        [Header("Telemetry UI")]
        public Text speedText;
        public Text gearText;
        public Text modeText;
        public Text fuelText;
        public Image fuelFillBar;
        public Text timeText;
        public Text carNameText;
        public Text gpsCityText;
        public Text walletText;
        public Text missionText;
        public Text steerModeText;
        public GameObject refuelPanel;
        public Button refuelButton;
        public Text refuelStatusText;

        private bool _isRefuelingHeld;

        private void Update()
        {
            if (InputManager.Instance != null)
            {
                float steer = 0f;
                if (steerLeftBtn != null && steerLeftBtn.IsPressed) steer -= 1f;
                if (steerRightBtn != null && steerRightBtn.IsPressed) steer += 1f;
                InputManager.Instance.SetTouchSteer(steer);

                InputManager.Instance.SetTouchThrottle(gasPedalBtn != null && gasPedalBtn.IsPressed ? 1f : 0f);
                InputManager.Instance.SetTouchBrake(brakePedalBtn != null && brakePedalBtn.IsPressed ? 1f : 0f);
                InputManager.Instance.SetTouchHandbrake(handbrakeBtn != null && handbrakeBtn.IsPressed);
            }

            UpdateTelemetryUI();
        }

        private void UpdateTelemetryUI()
        {
            if (car != null)
            {
                if (speedText != null) speedText.text = $"{Mathf.RoundToInt(car.CurrentSpeedKmh)} km/h";
                if (gearText != null) gearText.text = car.GetGearDisplay();
                if (modeText != null) modeText.text = car.transmissionMode == TransmissionMode.Automatic ? "AUTO" : "MANUAL";
                if (carNameText != null && car.config != null) carNameText.text = car.config.carName;

                if (tnWorld != null && gpsCityText != null)
                {
                    var (city, _, km) = tnWorld.GetNearestCity(car.transform.position);
                    gpsCityText.text = $"GPS: {city} ({km:0.0} km)";
                }
            }

            if (WalletSystem.Instance != null && walletText != null)
            {
                walletText.text = $"₹{WalletSystem.Instance.balanceInr:0}";
            }

            if (missionManager != null && missionText != null)
            {
                if (!string.IsNullOrEmpty(missionManager.LastCompletionBanner))
                {
                    missionText.text = missionManager.LastCompletionBanner;
                }
                else if (missionManager.CurrentMission != null)
                {
                    var m = missionManager.CurrentMission;
                    missionText.text = $"JOB: {m.destinationCity} ({missionManager.DistanceRemainingKm:0.0} km) | +₹{m.rewardInr:0}";
                }
            }

            if (InputManager.Instance != null && steerModeText != null)
            {
                steerModeText.text = InputManager.Instance.steerMode == SteerControlMode.GyroTilt ? "STEER: GYRO" : "STEER: BTN";
            }

            if (fuelSystem != null)
            {
                if (fuelFillBar != null)
                {
                    fuelFillBar.fillAmount = fuelSystem.FuelNormalized;
                    fuelFillBar.color = fuelSystem.IsLowFuel ? new Color(0.95f, 0.25f, 0.15f) : new Color(0.2f, 0.85f, 0.35f);
                }
                if (fuelText != null)
                {
                    fuelText.text = $"FUEL {fuelSystem.currentFuelLiters:0.0}L / {fuelSystem.TankCapacity:0}L";
                }
            }

            if (dayNight != null && timeText != null)
            {
                timeText.text = dayNight.GetFormattedTime();
            }

            // Find any bunk player is currently inside
            if (tnWorld != null && tnWorld.PetrolBunks != null)
            {
                activeBunk = null;
                foreach (var b in tnWorld.PetrolBunks)
                {
                    if (b != null && b.PlayerInside) { activeBunk = b; break; }
                }
            }

            if (refuelPanel != null)
            {
                bool inBunk = activeBunk != null && activeBunk.PlayerInside;
                refuelPanel.SetActive(inBunk);
                if (inBunk && refuelStatusText != null)
                {
                    refuelStatusText.text = activeBunk.GetPromptText(car, fuelSystem);
                }
            }

            if (_isRefuelingHeld && activeBunk != null && activeBunk.PlayerInside)
            {
                activeBunk.TryRefuelStep(car, fuelSystem, Time.deltaTime);
            }
        }

        // UI Button Hooks
        public void OnShiftUpClicked() => InputManager.Instance?.OnShiftUp?.Invoke();
        public void OnShiftDownClicked() => InputManager.Instance?.OnShiftDown?.Invoke();
        public void OnToggleGearModeClicked() => InputManager.Instance?.OnToggleTransmission?.Invoke();
        public void OnCameraClicked() => InputManager.Instance?.OnCycleCamera?.Invoke();
        public void OnHeadlightsClicked() => InputManager.Instance?.OnToggleHeadlights?.Invoke();
        public void OnLeftIndicatorClicked() => InputManager.Instance?.OnToggleLeftIndicator?.Invoke();
        public void OnRightIndicatorClicked() => InputManager.Instance?.OnToggleRightIndicator?.Invoke();
        public void OnHornClicked() => InputManager.Instance?.OnHornPressed?.Invoke();
        public void OnNextCarClicked() => garageManager?.SelectNextCar();
        public void OnCycleMissionClicked() => missionManager?.CycleMission();
        public void OnToggleWeatherClicked() => weatherSystem?.ToggleWeather();
        public void OnToggleWipersClicked() => wiperController?.ToggleWipers();

        public void OnCycleSteerModeClicked()
        {
            if (InputManager.Instance == null) return;
            InputManager.Instance.steerMode = InputManager.Instance.steerMode == SteerControlMode.Buttons
                ? SteerControlMode.GyroTilt
                : SteerControlMode.Buttons;
        }

        public void OnJumpDayNightClicked()
        {
            if (dayNight == null) return;
            dayNight.currentHour = dayNight.IsNight ? 10.5f : 21.5f;
        }

        public void OnSaveGameClicked()
        {
            float wallet = WalletSystem.Instance != null ? WalletSystem.Instance.balanceInr : 5000f;
            string carName = car != null && car.config != null ? car.config.carName : "Mahindra Scorpio-N";
            SteerControlMode sm = InputManager.Instance != null ? InputManager.Instance.steerMode : SteerControlMode.Buttons;
            SaveSystem.SaveAll(wallet, carName, 0f, sm);
        }

        public void SetRefuelHeld(bool held) => _isRefuelingHeld = held;
    }
}
