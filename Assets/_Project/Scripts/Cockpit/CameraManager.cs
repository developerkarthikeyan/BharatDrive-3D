using UnityEngine;
using BharatDrive.Core;

namespace BharatDrive.Cockpit
{
    public enum CameraViewMode
    {
        Cockpit,
        Chase,
        Hood,
        Bumper
    }

    /// <summary>
    /// Manages Cockpit (First-Person), Chase, Hood, and Bumper cameras.
    /// </summary>
    public class CameraManager : MonoBehaviour
    {
        public Transform vehicleTarget;
        public Transform cockpitAnchor;
        public Transform hoodAnchor;
        public Transform bumperAnchor;

        [Header("Chase Camera Settings")]
        public Vector3 chaseOffset = new Vector3(0f, 2.35f, -5.8f);
        public float chaseFollowSpeed = 8f;
        public float chaseLookHeight = 1.1f;

        public CameraViewMode CurrentMode { get; private set; } = CameraViewMode.Cockpit;

        private void OnEnable()
        {
            if (InputManager.Instance != null)
                InputManager.Instance.OnCycleCamera += CycleCamera;
        }

        private void OnDisable()
        {
            if (InputManager.Instance != null)
                InputManager.Instance.OnCycleCamera -= CycleCamera;
        }

        public void CycleCamera()
        {
            CurrentMode = (CameraViewMode)(((int)CurrentMode + 1) % 4);
        }

        public void SetCameraMode(CameraViewMode mode) => CurrentMode = mode;

        private void LateUpdate()
        {
            if (vehicleTarget == null) return;

            switch (CurrentMode)
            {
                case CameraViewMode.Cockpit:
                    SnapToAnchor(cockpitAnchor, new Vector3(-0.38f, 1.32f, 0.22f)); // Right-hand drive India!
                    break;
                case CameraViewMode.Hood:
                    SnapToAnchor(hoodAnchor, new Vector3(0f, 1.42f, 0.95f));
                    break;
                case CameraViewMode.Bumper:
                    SnapToAnchor(bumperAnchor, new Vector3(0f, 0.68f, 2.25f));
                    break;
                case CameraViewMode.Chase:
                    Vector3 desiredPos = vehicleTarget.TransformPoint(chaseOffset);
                    transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * chaseFollowSpeed);
                    Vector3 lookTarget = vehicleTarget.position + Vector3.up * chaseLookHeight;
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(lookTarget - transform.position),
                        Time.deltaTime * chaseFollowSpeed);
                    break;
            }
        }

        private void SnapToAnchor(Transform anchor, Vector3 fallbackLocalOffset)
        {
            if (anchor != null)
            {
                transform.SetPositionAndRotation(anchor.position, anchor.rotation);
            }
            else
            {
                transform.SetPositionAndRotation(
                    vehicleTarget.TransformPoint(fallbackLocalOffset),
                    vehicleTarget.rotation);
            }
        }
    }
}
