using UnityEngine;
using BharatDrive.Core;

namespace BharatDrive.Vehicle
{
    /// <summary>
    /// Handles engine RPM audio pitch and dual-tone horn.
    /// Automatically synthesizes procedural engine & horn AudioClips if none are assigned,
    /// so audio works out-of-the-box in Unity without external .wav assets.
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
            EnsureAudioSources();
        }

        private void EnsureAudioSources()
        {
            if (engineSource == null)
            {
                engineSource = gameObject.AddComponent<AudioSource>();
                engineSource.loop = true;
                engineSource.spatialBlend = 0f;
                engineSource.volume = 0.35f;
            }
            if (engineSource.clip == null)
            {
                engineSource.clip = CreateEngineLoopClip();
                engineSource.Play();
            }

            if (hornSource == null)
            {
                hornSource = gameObject.AddComponent<AudioSource>();
                hornSource.loop = false;
                hornSource.spatialBlend = 0f;
                hornSource.volume = 0.55f;
            }
            if (hornSource.clip == null)
            {
                hornSource.clip = CreateDualToneHornClip();
            }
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
            if (engineSource == null || _car == null || _car.config == null) return;

            if (!_car.engineRunning)
            {
                engineSource.volume = Mathf.Lerp(engineSource.volume, 0f, Time.deltaTime * 6f);
                return;
            }

            float rpmRatio = Mathf.Clamp01(_car.CurrentRpm / Mathf.Max(1f, _car.config.maxRpm));
            engineSource.pitch = Mathf.Lerp(0.72f, 2.25f, rpmRatio);
            engineSource.volume = Mathf.Lerp(0.24f, 0.58f, rpmRatio);
        }

        public void PlayHorn()
        {
            if (hornSource != null && hornSource.clip != null)
                hornSource.PlayOneShot(hornSource.clip);
        }

        private static AudioClip CreateEngineLoopClip()
        {
            const int sampleRate = 22050;
            const int samples = sampleRate; // 1.0s seamless loop
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                float s = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.55f
                        + Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.30f
                        + Mathf.Sin(2f * Mathf.PI * 165f * t) * 0.15f;
                data[i] = Mathf.Clamp(s * 0.6f, -1f, 1f);
            }
            var clip = AudioClip.Create("ProceduralEngineLoop", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateDualToneHornClip()
        {
            const int sampleRate = 22050;
            const int samples = (int)(sampleRate * 0.35f);
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                float env = Mathf.Min(1f, i / 400f) * Mathf.Min(1f, (samples - i) / 600f);
                float s = (Mathf.Sin(2f * Mathf.PI * 410f * t) + Mathf.Sin(2f * Mathf.PI * 515f * t)) * 0.4f;
                data[i] = s * env;
            }
            var clip = AudioClip.Create("ProceduralHorn", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
