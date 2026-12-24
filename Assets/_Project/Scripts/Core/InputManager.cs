using UnityEngine;

namespace BharatDrive.Core
{
    public enum SteerControlMode
    {
        Buttons,
        TouchWheel,
        GyroTilt
    }

    /// <summary>
    /// Unified input manager: Landscape Mobile Touch (Left = Steering, Right = Pedals)
    /// plus Keyboard fallback for testing inside Unity Editor.
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        [Header("Mobile Control Settings")]
        public SteerControlMode steerMode = SteerControlMode.Buttons;
        [Range(0.5f, 3f)] public float gyroSensitivity = 1.6f;

        // Continuous inputs (-1..1 / 0..1)
        public float SteerInput { get; private set; }
        public float ThrottleInput { get; private set; }
        public float BrakeInput { get; private set; }
        public bool HandbrakeInput { get; private set; }

        // Touch state driven by LandscapeTouchHUD
        private float _touchSteer;
        private float _touchThrottle;
        private float _touchBrake;
        private bool _touchHandbrake;

        // Events for discrete actions
        public System.Action OnShiftUp;
        public System.Action OnShiftDown;
        public System.Action OnToggleTransmission;
        public System.Action OnCycleCamera;
        public System.Action OnToggleHeadlights;
        public System.Action OnToggleLeftIndicator;
        public System.Action OnToggleRightIndicator;
        public System.Action OnHornPressed;
        public System.Action OnEngineToggle;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            // Keyboard fallback for Unity Editor testing
            float keySteer = Input.GetAxis("Horizontal");
            float keyVertical = Input.GetAxis("Vertical");
            float keyThrottle = keyVertical > 0f ? keyVertical : 0f;
            float keyBrake = keyVertical < 0f ? -keyVertical : 0f;
            bool keyHandbrake = Input.GetKey(KeyCode.Space);

            float gyroSteer = 0f;
            if (steerMode == SteerControlMode.GyroTilt && SystemInfo.supportsAccelerometer)
            {
                gyroSteer = Mathf.Clamp(Input.acceleration.x * gyroSensitivity, -1f, 1f);
            }

            SteerInput = Mathf.Clamp(
                Mathf.Abs(keySteer) > 0.05f ? keySteer : (steerMode == SteerControlMode.GyroTilt ? gyroSteer : _touchSteer),
                -1f, 1f);
            ThrottleInput = Mathf.Clamp01(Mathf.Max(keyThrottle, _touchThrottle));
            BrakeInput = Mathf.Clamp01(Mathf.Max(keyBrake, _touchBrake));
            HandbrakeInput = keyHandbrake || _touchHandbrake;

            // Editor keyboard shortcuts
            if (Input.GetKeyDown(KeyCode.E)) OnShiftUp?.Invoke();
            if (Input.GetKeyDown(KeyCode.Q)) OnShiftDown?.Invoke();
            if (Input.GetKeyDown(KeyCode.T)) OnToggleTransmission?.Invoke();
            if (Input.GetKeyDown(KeyCode.C)) OnCycleCamera?.Invoke();
            if (Input.GetKeyDown(KeyCode.L)) OnToggleHeadlights?.Invoke();
            if (Input.GetKeyDown(KeyCode.Z)) OnToggleLeftIndicator?.Invoke();
            if (Input.GetKeyDown(KeyCode.X)) OnToggleRightIndicator?.Invoke();
            if (Input.GetKeyDown(KeyCode.H)) OnHornPressed?.Invoke();
            if (Input.GetKeyDown(KeyCode.I)) OnEngineToggle?.Invoke();
        }

        public void SetTouchSteer(float value) => _touchSteer = Mathf.Clamp(value, -1f, 1f);
        public void SetTouchThrottle(float value) => _touchThrottle = Mathf.Clamp01(value);
        public void SetTouchBrake(float value) => _touchBrake = Mathf.Clamp01(value);
        public void SetTouchHandbrake(bool held) => _touchHandbrake = held;
    }
}
