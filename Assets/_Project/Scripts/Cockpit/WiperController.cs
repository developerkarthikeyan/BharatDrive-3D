using UnityEngine;

namespace BharatDrive.Cockpit
{
    /// <summary>
    /// Animates cockpit windshield wipers when toggled on.
    /// </summary>
    public class WiperController : MonoBehaviour
    {
        public bool wipersOn = false;
        public Transform leftWiperBlade;
        public Transform rightWiperBlade;
        public float sweepAngle = 72f;
        public float sweepSpeed = 4.5f;

        private float _phase;

        public void ToggleWipers()
        {
            wipersOn = !wipersOn;
        }

        private void Update()
        {
            float targetAngle = 0f;
            if (wipersOn)
            {
                _phase += Time.deltaTime * sweepSpeed;
                targetAngle = Mathf.PingPong(_phase, 1f) * sweepAngle;
            }
            else
            {
                _phase = 0f;
            }

            if (leftWiperBlade != null)
            {
                leftWiperBlade.localRotation = Quaternion.Slerp(
                    leftWiperBlade.localRotation,
                    Quaternion.Euler(0f, 0f, targetAngle),
                    Time.deltaTime * 12f);
            }
            if (rightWiperBlade != null)
            {
                rightWiperBlade.localRotation = Quaternion.Slerp(
                    rightWiperBlade.localRotation,
                    Quaternion.Euler(0f, 0f, targetAngle),
                    Time.deltaTime * 12f);
            }
        }
    }
}
