using UnityEngine;
using BharatDrive.Vehicle;

namespace BharatDrive.Cockpit
{
    /// <summary>
    /// Rotates the 3D cockpit steering wheel smoothly based on front wheel steer angle.
    /// </summary>
    public class SteeringWheelVisual : MonoBehaviour
    {
        public RealisticCarController car;
        public float maxWheelVisualRotation = 450f;
        public Vector3 rotationAxis = Vector3.forward;

        private float _currentVisualAngle;
        private Quaternion _baseRotation;

        private void Awake()
        {
            _baseRotation = transform.localRotation;
        }

        private void Update()
        {
            if (car == null || car.config == null) return;

            float steerNorm = Mathf.Clamp(car.CurrentSteerAngle / Mathf.Max(1f, car.config.maxSteerAngle), -1f, 1f);
            float targetAngle = -steerNorm * maxWheelVisualRotation;
            _currentVisualAngle = Mathf.Lerp(_currentVisualAngle, targetAngle, Time.deltaTime * 10f);

            transform.localRotation = _baseRotation * Quaternion.AngleAxis(_currentVisualAngle, rotationAxis);
        }
    }
}
