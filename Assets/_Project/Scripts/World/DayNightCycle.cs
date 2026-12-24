using UnityEngine;

namespace BharatDrive.World
{
    /// <summary>
    /// 24-hour Indian sky Day/Night cycle: controls sun rotation, ambient light,
    /// fog color, and triggers night-time lights (petrol bunk canopy, streetlamps).
    /// </summary>
    public class DayNightCycle : MonoBehaviour
    {
        [Header("Time Settings")]
        [Range(0f, 24f)] public float currentHour = 10.5f; // Start at 10:30 AM
        public float dayDurationSeconds = 480f;            // 8 real minutes = 24 game hours
        public bool pauseTime = false;

        [Header("Sun Light")]
        public Light sunLight;
        public Gradient sunColor;
        public Gradient ambientColor;
        public Gradient fogColor;

        [Header("Night Lights")]
        public Light[] nightOnlyLights;

        public bool IsNight => currentHour < 6.0f || currentHour >= 18.5f;

        private void Reset()
        {
            SetupDefaultGradients();
        }

        private void Awake()
        {
            if (sunColor == null || sunColor.colorKeys.Length < 2)
                SetupDefaultGradients();
        }

        private void Update()
        {
            if (!pauseTime && dayDurationSeconds > 0f)
            {
                currentHour += (24f / dayDurationSeconds) * Time.deltaTime;
                if (currentHour >= 24f) currentHour -= 24f;
            }

            float t = currentHour / 24f;

            if (sunLight != null)
            {
                float sunAngle = (t * 360f) - 90f;
                sunLight.transform.rotation = Quaternion.Euler(sunAngle, 165f, 0f);
                sunLight.color = sunColor.Evaluate(t);
                sunLight.intensity = IsNight ? 0.08f : Mathf.Clamp01(Mathf.Sin(t * Mathf.PI * 2f - Mathf.PI * 0.5f) * 1.15f + 0.15f) * 1.3f;
            }

            RenderSettings.ambientLight = ambientColor.Evaluate(t);
            RenderSettings.fog = true;
            RenderSettings.fogColor = fogColor.Evaluate(t);

            if (nightOnlyLights != null)
            {
                bool enableNight = IsNight;
                foreach (var l in nightOnlyLights)
                {
                    if (l != null) l.enabled = enableNight;
                }
            }
        }

        public string GetFormattedTime()
        {
            int h = Mathf.FloorToInt(currentHour);
            int m = Mathf.FloorToInt((currentHour - h) * 60f);
            string ampm = h >= 12 ? "PM" : "AM";
            int h12 = h % 12;
            if (h12 == 0) h12 = 12;
            return $"{h12:00}:{m:00} {ampm}";
        }

        public void SetupDefaultGradients()
        {
            sunColor = new Gradient();
            sunColor.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.15f, 0.2f, 0.35f), 0f),
                    new GradientColorKey(new Color(1f, 0.62f, 0.32f), 0.26f),
                    new GradientColorKey(new Color(1f, 0.96f, 0.88f), 0.5f),
                    new GradientColorKey(new Color(1f, 0.55f, 0.25f), 0.76f),
                    new GradientColorKey(new Color(0.15f, 0.2f, 0.35f), 1f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
            );

            ambientColor = new Gradient();
            ambientColor.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.06f, 0.08f, 0.14f), 0f),
                    new GradientColorKey(new Color(0.45f, 0.38f, 0.35f), 0.26f),
                    new GradientColorKey(new Color(0.62f, 0.66f, 0.72f), 0.5f),
                    new GradientColorKey(new Color(0.42f, 0.32f, 0.28f), 0.76f),
                    new GradientColorKey(new Color(0.06f, 0.08f, 0.14f), 1f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
            );

            fogColor = new Gradient();
            fogColor.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.03f, 0.04f, 0.08f), 0f),
                    new GradientColorKey(new Color(0.75f, 0.58f, 0.45f), 0.26f),
                    new GradientColorKey(new Color(0.68f, 0.80f, 0.92f), 0.5f),
                    new GradientColorKey(new Color(0.65f, 0.45f, 0.38f), 0.76f),
                    new GradientColorKey(new Color(0.03f, 0.04f, 0.08f), 1f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
            );
        }
    }
}
