using UnityEngine;
using BharatDrive.Core;

namespace BharatDrive.Vehicle
{
    /// <summary>
    /// Controls headlights (Off / Low / High), brake lights, reverse lights, and L/R indicators.
    /// </summary>
    [RequireComponent(typeof(RealisticCarController))]
    public class VehicleLights : MonoBehaviour
    {
        public int HeadlightMode { get; private set; } // 0 = Off, 1 = Low Beam, 2 = High Beam
        public bool LeftIndicatorOn { get; private set; }
        public bool RightIndicatorOn { get; private set; }
        public bool IndicatorBlinkState { get; private set; }

        [Header("Scene Light References")]
        public Light[] headlightSpots;
        public Renderer[] brakeLightRenderers;
        public Renderer[] reverseLightRenderers;
        public Renderer[] leftIndicatorRenderers;
        public Renderer[] rightIndicatorRenderers;

        private RealisticCarController _car;
        private float _blinkTimer;

        private void Awake()
        {
            _car = GetComponent<RealisticCarController>();
        }

        private void OnEnable()
        {
            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnToggleHeadlights += CycleHeadlights;
                InputManager.Instance.OnToggleLeftIndicator += ToggleLeftIndicator;
                InputManager.Instance.OnToggleRightIndicator += ToggleRightIndicator;
            }
        }

        private void OnDisable()
        {
            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnToggleHeadlights -= CycleHeadlights;
                InputManager.Instance.OnToggleLeftIndicator -= ToggleLeftIndicator;
                InputManager.Instance.OnToggleRightIndicator -= ToggleRightIndicator;
            }
        }

        private void Update()
        {
            if (LeftIndicatorOn || RightIndicatorOn)
            {
                _blinkTimer += Time.deltaTime;
                if (_blinkTimer >= 0.42f)
                {
                    _blinkTimer = 0f;
                    IndicatorBlinkState = !IndicatorBlinkState;
                }
            }
            else
            {
                _blinkTimer = 0f;
                IndicatorBlinkState = false;
            }

            ApplyLights();
        }

        public void CycleHeadlights()
        {
            HeadlightMode = (HeadlightMode + 1) % 3;
        }

        public void ToggleLeftIndicator()
        {
            LeftIndicatorOn = !LeftIndicatorOn;
            if (LeftIndicatorOn) RightIndicatorOn = false;
        }

        public void ToggleRightIndicator()
        {
            RightIndicatorOn = !RightIndicatorOn;
            if (RightIndicatorOn) LeftIndicatorOn = false;
        }

        private void ApplyLights()
        {
            if (headlightSpots != null)
            {
                foreach (var l in headlightSpots)
                {
                    if (l == null) continue;
                    l.enabled = HeadlightMode > 0;
                    l.intensity = HeadlightMode == 2 ? 7.5f : 3.8f;
                    l.range = HeadlightMode == 2 ? 95f : 55f;
                }
            }

            SetEmission(brakeLightRenderers, _car != null && _car.IsBraking ? new Color(2.5f, 0.1f, 0.1f) : Color.black);
            SetEmission(reverseLightRenderers, _car != null && _car.IsReversing ? new Color(2f, 2f, 2f) : Color.black);
            SetEmission(leftIndicatorRenderers, LeftIndicatorOn && IndicatorBlinkState ? new Color(2.4f, 1.1f, 0f) : Color.black);
            SetEmission(rightIndicatorRenderers, RightIndicatorOn && IndicatorBlinkState ? new Color(2.4f, 1.1f, 0f) : Color.black);
        }

        private static void SetEmission(Renderer[] renderers, Color color)
        {
            if (renderers == null) return;
            foreach (var r in renderers)
            {
                if (r == null || r.material == null) continue;
                r.material.EnableKeyword("_EMISSION");
                r.material.SetColor("_EmissionColor", color);
            }
        }
    }
}
