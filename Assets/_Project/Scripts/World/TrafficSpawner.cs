using System.Collections.Generic;
using UnityEngine;
using BharatDrive.World.TamilNadu;

namespace BharatDrive.World
{
    /// <summary>
    /// Spawns Indian traffic vehicles (Sedans, Trucks, TNSTC Buses) across Tamil Nadu corridors.
    /// </summary>
    public class TrafficSpawner : MonoBehaviour
    {
        public int maxVehicles = 14;

        public void SpawnTrafficOnNetwork(OsmStateRoadDataset dataset)
        {
            if (dataset == null || dataset.roads == null || dataset.roads.Count == 0) return;

            int spawned = 0;
            for (int r = 0; r < dataset.roads.Count && spawned < maxVehicles; r++)
            {
                var road = dataset.roads[r];
                if (road.points == null || road.points.Count < 8) continue;

                for (int s = 0; s < 2 && spawned < maxVehicles; s++)
                {
                    TrafficType type = (TrafficType)(spawned % 3);
                    bool reverse = (spawned % 2 == 1);
                    int startIdx = Mathf.Clamp((s + 1) * (road.points.Count / 4), 1, road.points.Count - 3);
                    CreateTrafficVehicle(type, road.points, startIdx, reverse, spawned);
                    spawned++;
                }
            }
        }

        private void CreateTrafficVehicle(TrafficType type, List<Vector3> points, int startIdx, bool reverse, int id)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = $"Traffic_{type}_{id}";
            obj.transform.SetParent(transform, false);

            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            float speed = 17f;

            switch (type)
            {
                case TrafficType.Truck:
                    obj.transform.localScale = new Vector3(2.3f, 2.7f, 7.2f);
                    mat.color = new Color(0.75f, 0.45f, 0.12f); // Indian Highway Truck Brown/Orange
                    speed = 12.5f;
                    break;
                case TrafficType.TnstcBus:
                    obj.transform.localScale = new Vector3(2.4f, 3.0f, 9.5f);
                    mat.color = new Color(0.12f, 0.45f, 0.25f); // TNSTC / SETC Green-White Bus
                    speed = 14.5f;
                    break;
                default:
                    obj.transform.localScale = new Vector3(1.75f, 1.35f, 4.1f);
                    mat.color = new Color(0.85f, 0.85f, 0.88f); // White Sedan
                    speed = 18.5f;
                    break;
            }
            obj.GetComponent<Renderer>().sharedMaterial = mat;

            var ai = obj.AddComponent<TrafficVehicleAI>();
            ai.vehicleType = type;
            ai.cruiseSpeedMs = speed;
            ai.InitPath(points, startIdx, reverse);
        }
    }
}
