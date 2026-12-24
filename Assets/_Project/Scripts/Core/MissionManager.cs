using System;
using System.Collections.Generic;
using UnityEngine;
using BharatDrive.World.TamilNadu;

namespace BharatDrive.Core
{
    [Serializable]
    public class DrivingMission
    {
        public string title;
        public string originCity;
        public string destinationCity;
        public float rewardInr;
        public string cargoOrPassenger;
    }

    /// <summary>
    /// Manages Tamil Nadu inter-city passenger & cargo missions.
    /// Completing a trip awards ₹ to WalletSystem.
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public TamilNaduWorldLoader tnWorld;
        public Transform playerVehicle;

        public List<DrivingMission> availableMissions = new List<DrivingMission>
        {
            new DrivingMission { title = "ECR Coastal Ride", originCity = "Chennai", destinationCity = "Pondicherry", rewardInr = 1200f, cargoOrPassenger = "IT Weekend Trip" },
            new DrivingMission { title = "NH48 Express", originCity = "Chennai", destinationCity = "Vellore", rewardInr = 1100f, cargoOrPassenger = "Medical Supplies" },
            new DrivingMission { title = "Nilgiris Ghat Climb", originCity = "Coimbatore", destinationCity = "Ooty", rewardInr = 1800f, cargoOrPassenger = "Tea Estate Tourists" },
            new DrivingMission { title = "Pamban Pilgrim Drop", originCity = "Madurai", destinationCity = "Rameswaram", rewardInr = 1500f, cargoOrPassenger = "Family Pilgrimage" },
            new DrivingMission { title = "Southern Tip Run", originCity = "Tirunelveli", destinationCity = "Kanyakumari", rewardInr = 1300f, cargoOrPassenger = "Express Parcel" },
        };

        public int ActiveMissionIndex { get; private set; }
        public DrivingMission CurrentMission => availableMissions.Count > 0 ? availableMissions[ActiveMissionIndex] : null;
        public float DistanceRemainingKm { get; private set; }
        public string LastCompletionBanner { get; private set; }

        private Vector3 _destinationPos;
        private GameObject _beaconObj;
        private float _bannerTimer;

        public void Initialize(TamilNaduWorldLoader world, Transform player)
        {
            tnWorld = world;
            playerVehicle = player;
            CreateBeacon();
            ActivateMission(0);
        }

        public void CycleMission()
        {
            if (availableMissions.Count == 0) return;
            ActivateMission((ActiveMissionIndex + 1) % availableMissions.Count);
        }

        public void ActivateMission(int index)
        {
            ActiveMissionIndex = Mathf.Clamp(index, 0, availableMissions.Count - 1);
            var m = CurrentMission;
            if (m == null || tnWorld == null) return;

            int cityIdx = tnWorld.Cities.FindIndex(c => c.name == m.destinationCity);
            if (cityIdx >= 0 && cityIdx < tnWorld.CityWorldPositions.Count)
            {
                _destinationPos = tnWorld.CityWorldPositions[cityIdx];
                if (_beaconObj != null)
                {
                    _beaconObj.transform.position = _destinationPos + new Vector3(0f, 18f, 0f);
                    _beaconObj.SetActive(true);
                }
            }
        }

        private void Update()
        {
            if (_bannerTimer > 0f)
            {
                _bannerTimer -= Time.deltaTime;
                if (_bannerTimer <= 0f) LastCompletionBanner = "";
            }

            if (playerVehicle == null || CurrentMission == null) return;

            float distMeters = Vector3.Distance(playerVehicle.position, _destinationPos);
            DistanceRemainingKm = (distMeters * 15f) / 1000f;

            // Arrival radius (35 Unity meters)
            if (distMeters <= 35f)
            {
                float reward = CurrentMission.rewardInr;
                string dest = CurrentMission.destinationCity;
                if (WalletSystem.Instance != null)
                    WalletSystem.Instance.AddMoney(reward, $"Delivered to {dest}");

                LastCompletionBanner = $"MISSION COMPLETE! +₹{reward:0} ({dest})";
                _bannerTimer = 5f;
                CycleMission();
            }
        }

        private void CreateBeacon()
        {
            _beaconObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            _beaconObj.name = "Mission_Destination_Beacon";
            _beaconObj.transform.localScale = new Vector3(6f, 22f, 6f);
            Destroy(_beaconObj.GetComponent<Collider>());
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = new Color(0.15f, 0.95f, 0.35f, 0.45f);
            _beaconObj.GetComponent<Renderer>().sharedMaterial = mat;
        }
    }
}
