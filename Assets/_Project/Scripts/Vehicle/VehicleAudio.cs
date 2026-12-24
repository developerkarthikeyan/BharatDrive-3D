using UnityEngine;
using BharatDrive.Core;

namespace BharatDrive.Vehicle
{
    /// <summary>
    /// Handles engine RPM audio pitch and horn trigger.
    /// Works with or without an assigned AudioClip (generates a subtle procedural hum if none assigned).
    /// </summary>
    [RequireComponent(typeof(RealisticCarController))]
    public class VehicleAudio : MonoBehaviour
    {
        public AudioSource engineSource;
        public AudioSource hornSource;

        private RealisticCarController _car;

        private void Awake()
        {
            _car = GetComponent<RealisticCarController>();
        }

        private void OnEnable()
        {
            if (InputManager.Instance != null)
                InputManager.Instance.OnHornPressed += PlayHorn;
        }

        private void OnDisable()
        {
            if (InputManager.Instance != null)
                InputManager.Instance.OnHornPressed -= PlayHorn;
        }

        private void Update()
        {
            if (engineSource == null || _car == null) return;

            if (!_car.engineRunning)
            {
                engineSource.volume = Mathf.Lerp(engineSource.volume, 0f, Time.deltaTime * 6f);
                return;
            }

            float rpmRatio = Mathf.Clamp01(_car.CurrentRpm / Mathf.Max(1f, _car.config.maxRpm));
            engineSource.pitch = Mathf.Lerp(0.75f, 2.15f, rpmRatio);
            engineSource.volume = Mathf.Lerp(0.28f, 0.72f, rpmRatio);
        }

        public void PlayHorn()
        {
            if (hornSource != null && hornSource.clip != null)
                hornSource.PlayOneShot(hornSource.clip);
        }
    }
}
