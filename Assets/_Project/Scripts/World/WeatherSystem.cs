using UnityEngine;
using BharatDrive.Vehicle;

namespace BharatDrive.World
{
    public enum WeatherMode
    {
        Clear,
        MonsoonRain
    }

    /// <summary>
    /// Indian Monsoon Weather system: toggles Clear / Monsoon Rain,
    /// drives rain particles around the car, adjusts fog, and reduces wet tire grip.
    /// </summary>
    public class WeatherSystem : MonoBehaviour
    {
        public WeatherMode currentWeather = WeatherMode.Clear;
        public Transform followTarget;
        public RealisticCarController playerCar;

        private ParticleSystem _rainParticles;

        public void Initialize(Transform target, RealisticCarController car)
        {
            followTarget = target;
            playerCar = car;
            CreateRainParticles();
            ApplyWeather();
        }

        public void ToggleWeather()
        {
            currentWeather = currentWeather == WeatherMode.Clear
                ? WeatherMode.MonsoonRain
                : WeatherMode.Clear;
            ApplyWeather();
        }

        private void Update()
        {
            if (_rainParticles != null && followTarget != null)
            {
                _rainParticles.transform.position = followTarget.position + new Vector3(0f, 14f, 0f);
            }
        }

        private void ApplyWeather()
        {
            bool isRain = currentWeather == WeatherMode.MonsoonRain;

            if (_rainParticles != null)
            {
                if (isRain && !_rainParticles.isPlaying) _rainParticles.Play();
                else if (!isRain && _rainParticles.isPlaying) _rainParticles.Stop();
            }

            RenderSettings.fogDensity = isRain ? 0.0085f : 0.0022f;

            // Adjust WheelCollider grip for wet Tamil Nadu asphalt
            if (playerCar != null)
            {
                float grip = isRain ? 0.72f : 1.0f;
                SetWheelGrip(playerCar.frontLeftCollider, grip);
                SetWheelGrip(playerCar.frontRightCollider, grip);
                SetWheelGrip(playerCar.rearLeftCollider, grip);
                SetWheelGrip(playerCar.rearRightCollider, grip);
            }
        }

        private static void SetWheelGrip(WheelCollider wc, float stiffness)
        {
            if (wc == null) return;
            var fwd = wc.forwardFriction;
            fwd.stiffness = stiffness;
            wc.forwardFriction = fwd;

            var side = wc.sidewaysFriction;
            side.stiffness = stiffness;
            wc.sidewaysFriction = side;
        }

        private void CreateRainParticles()
        {
            var obj = new GameObject("MonsoonRain_Particles");
            obj.transform.SetParent(transform, false);
            _rainParticles = obj.AddComponent<ParticleSystem>();

            var main = _rainParticles.main;
            main.loop = true;
            main.startLifetime = 0.9f;
            main.startSpeed = 24f;
            main.startSize = 0.12f;
            main.maxParticles = 450; // Mobile-friendly count
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = new Color(0.75f, 0.85f, 0.95f, 0.55f);

            var emission = _rainParticles.emission;
            emission.rateOverTime = 380f;

            var shape = _rainParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(28f, 1f, 34f);
            obj.transform.rotation = Quaternion.Euler(95f, 0f, 0f);

            _rainParticles.Stop();
        }
    }
}
