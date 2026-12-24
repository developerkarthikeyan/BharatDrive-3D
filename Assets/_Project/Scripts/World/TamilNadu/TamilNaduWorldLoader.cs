using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.World.TamilNadu
{
    /// <summary>
    /// Loads the full 1:15 scaled Tamil Nadu highway network and city markers
    /// from Resources/Data/ (works in both Unity Editor and Android APK builds).
    /// </summary>
    public class TamilNaduWorldLoader : MonoBehaviour
    {
        public OsmStateRoadDataset Dataset { get; private set; }
        public List<Vector3> CityWorldPositions { get; private set; } = new List<Vector3>();
        public List<OsmCityNode> Cities { get; private set; } = new List<OsmCityNode>();
        public List<PetrolBunkZone> PetrolBunks { get; private set; } = new List<PetrolBunkZone>();
        public List<TollPlazaZone> TollPlazas { get; private set; } = new List<TollPlazaZone>();

        public Vector3 ChennaiSpawnPoint { get; private set; } = new Vector3(0f, 1.2f, 0f);

        public void LoadAndBuild(DayNightCycle dayNight)
        {
            var hwAsset = Resources.Load<TextAsset>("Data/TamilNadu_Highways");
            var cityAsset = Resources.Load<TextAsset>("Data/TamilNadu_Cities");

            if (hwAsset == null)
            {
                Debug.LogWarning("[TamilNaduWorldLoader] Missing Resources/Data/TamilNadu_Highways.json");
                return;
            }

            Dataset = JsonUtility.FromJson<OsmStateRoadDataset>(hwAsset.text);
            if (cityAsset != null)
            {
                var cityData = JsonUtility.FromJson<OsmStateRoadDataset>(cityAsset.text);
                if (cityData != null && cityData.cities != null)
                    Cities = cityData.cities;
            }

            var nightLights = new List<Light>();

            // Build all 9 Tamil Nadu highway corridors
            if (Dataset != null && Dataset.roads != null)
            {
                foreach (var seg in Dataset.roads)
                {
                    RoadMeshBuilder.BuildRoad($"{seg.highwayRef}_{seg.roadName}", seg.points, seg.widthMeters, transform);

                    // Spawn a Petrol Bunk & FASTag Toll Plaza near the midpoint of major corridors
                    if (seg.points.Count > 10)
                    {
                        int bunkIdx = seg.points.Count / 3;
                        Vector3 bunkPos = seg.points[bunkIdx];
                        Vector3 bunkFwd = (seg.points[bunkIdx + 1] - bunkPos).normalized;
                        var bunk = SpawnRoadsideBunk($"{seg.highwayRef} Bharat Petroleum", bunkPos, bunkFwd, nightLights);
                        PetrolBunks.Add(bunk);

                        int tollIdx = (seg.points.Count * 2) / 3;
                        Vector3 tollPos = seg.points[tollIdx];
                        Vector3 tollFwd = (seg.points[tollIdx + 1] - tollPos).normalized;
                        var toll = SpawnTollPlaza($"{seg.highwayRef} FASTag Toll", tollPos, tollFwd);
                        TollPlazas.Add(toll);

                        SpawnRoadsideProps(seg.points, seg.widthMeters, nightLights);
                    }
                }
            }

            // Compute city world positions & spawn city pillars
            float cosLat = Mathf.Cos(11.1271f * Mathf.Deg2Rad);
            float scale = 1f / 15f;
            float mPerDeg = 111320f;

            foreach (var c in Cities)
            {
                float z = (c.lat - 11.1271f) * mPerDeg * scale;
                float x = (c.lon - 78.6569f) * mPerDeg * cosLat * scale;
                float y = c.name == "Ooty" ? 58f : 0f;
                var pos = new Vector3(x, y, z);
                CityWorldPositions.Add(pos);

                if (c.name == "Chennai")
                    ChennaiSpawnPoint = pos + new Vector3(0f, 1.2f, -35f);

                SpawnCityMarker(c.name, pos);
            }

            if (dayNight != null && nightLights.Count > 0)
            {
                var combined = new List<Light>();
                if (dayNight.nightOnlyLights != null) combined.AddRange(dayNight.nightOnlyLights);
                combined.AddRange(nightLights);
                dayNight.nightOnlyLights = combined.ToArray();
            }
        }

        private void SpawnCityMarker(string cityName, Vector3 pos)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = $"CityMarker_{cityName}";
            marker.transform.SetParent(transform, false);
            marker.transform.position = pos + new Vector3(14f, 4f, 0f);
            marker.transform.localScale = new Vector3(1.5f, 8f, 6f);
            Destroy(marker.GetComponent<Collider>());
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = new Color(0.05f, 0.48f, 0.22f);
            marker.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private PetrolBunkZone SpawnRoadsideBunk(string stationName, Vector3 roadPos, Vector3 forward, List<Light> nightLights)
        {
            Vector3 leftShoulder = Vector3.Cross(Vector3.up, forward).normalized * -11f;
            var bunkObj = new GameObject($"PetrolBunk_{stationName}");
            bunkObj.transform.SetParent(transform, false);
            bunkObj.transform.position = roadPos + leftShoulder;
            bunkObj.transform.rotation = Quaternion.LookRotation(forward);

            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.transform.SetParent(bunkObj.transform, false);
            roof.transform.localPosition = new Vector3(0f, 4.6f, 0f);
            roof.transform.localScale = new Vector3(10f, 0.5f, 13f);
            var roofMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            roofMat.color = new Color(0.05f, 0.32f, 0.72f);
            roof.GetComponent<Renderer>().sharedMaterial = roofMat;

            var lObj = new GameObject("CanopyLight");
            lObj.transform.SetParent(bunkObj.transform, false);
            lObj.transform.localPosition = new Vector3(0f, 4.0f, 0f);
            var pl = lObj.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.range = 24f;
            pl.intensity = 4.2f;
            nightLights.Add(pl);

            var trig = new GameObject("RefuelTrigger");
            trig.transform.SetParent(bunkObj.transform, false);
            var box = trig.AddComponent<BoxCollider>();
            box.size = new Vector3(8f, 3f, 12f);
            box.isTrigger = true;
            var zone = trig.AddComponent<PetrolBunkZone>();
            zone.stationName = stationName;
            return zone;
        }

        private TollPlazaZone SpawnTollPlaza(string tollName, Vector3 roadPos, Vector3 forward)
        {
            var tollObj = new GameObject($"TollPlaza_{tollName}");
            tollObj.transform.SetParent(transform, false);
            tollObj.transform.position = roadPos;
            tollObj.transform.rotation = Quaternion.LookRotation(forward);

            var canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            canopy.transform.SetParent(tollObj.transform, false);
            canopy.transform.localPosition = new Vector3(0f, 5.2f, 0f);
            canopy.transform.localScale = new Vector3(16f, 0.6f, 5f);
            var cMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            cMat.color = new Color(0.85f, 0.42f, 0.08f); // NHAI FASTag Orange
            canopy.GetComponent<Renderer>().sharedMaterial = cMat;

            var barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barrier.name = "BoomBarrier";
            barrier.transform.SetParent(tollObj.transform, false);
            barrier.transform.localPosition = new Vector3(-4f, 1.3f, 0f);
            barrier.transform.localScale = new Vector3(7f, 0.16f, 0.16f);
            Destroy(barrier.GetComponent<Collider>());

            var box = tollObj.AddComponent<BoxCollider>();
            box.size = new Vector3(15f, 4f, 14f);
            box.isTrigger = true;

            var zone = tollObj.AddComponent<TollPlazaZone>();
            zone.plazaName = tollName;
            zone.boomBarrier = barrier.transform;
            return zone;
        }

        private void SpawnRoadsideProps(List<Vector3> points, float roadWidth, List<Light> nightLights)
        {
            var trunkMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            trunkMat.color = new Color(0.36f, 0.24f, 0.14f);
            var leafMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            leafMat.color = new Color(0.12f, 0.42f, 0.14f);
            var poleMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            poleMat.color = new Color(0.45f, 0.48f, 0.52f);

            float sideDist = roadWidth * 0.5f + 3.8f;
            for (int i = 2; i < points.Count - 2; i += 10)
            {
                Vector3 fwd = (points[i + 1] - points[i]).normalized;
                Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized;
                float side = (i % 20 == 2) ? 1f : -1f;
                Vector3 basePos = points[i] + right * (side * sideDist);

                // Tamil Nadu Palm / Coconut Tree
                var tree = new GameObject("TN_PalmTree");
                tree.transform.SetParent(transform, false);
                tree.transform.position = basePos;

                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.transform.SetParent(tree.transform, false);
                trunk.transform.localPosition = new Vector3(0f, 3.5f, 0f);
                trunk.transform.localScale = new Vector3(0.35f, 3.5f, 0.35f);
                Destroy(trunk.GetComponent<Collider>());
                trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;

                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.transform.SetParent(tree.transform, false);
                crown.transform.localPosition = new Vector3(0f, 7.1f, 0f);
                crown.transform.localScale = new Vector3(3.4f, 1.4f, 3.4f);
                Destroy(crown.GetComponent<Collider>());
                crown.GetComponent<Renderer>().sharedMaterial = leafMat;

                // Streetlight every 20 points
                if (i % 20 == 2)
                {
                    var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    pole.name = "HighwayStreetlight";
                    pole.transform.SetParent(transform, false);
                    pole.transform.position = points[i] + right * (roadWidth * 0.5f + 1.1f) + new Vector3(0f, 3.6f, 0f);
                    pole.transform.localScale = new Vector3(0.18f, 3.6f, 0.18f);
                    Destroy(pole.GetComponent<Collider>());
                    pole.GetComponent<Renderer>().sharedMaterial = poleMat;

                    var lampObj = new GameObject("StreetLamp");
                    lampObj.transform.SetParent(pole.transform, false);
                    lampObj.transform.localPosition = new Vector3(-1.2f, 0.9f, 0f);
                    var sl = lampObj.AddComponent<Light>();
                    sl.type = LightType.Point;
                    sl.range = 22f;
                    sl.intensity = 3.2f;
                    sl.color = new Color(1f, 0.85f, 0.55f);
                    nightLights.Add(sl);
                }
            }
        }

        public (string cityName, string tamilName, float distanceKm) GetNearestCity(Vector3 playerPos)
        {
            if (Cities.Count == 0) return ("Tamil Nadu", "தமிழ்நாடு", 0f);
            int bestIdx = 0;
            float bestDist = float.MaxValue;
            for (int i = 0; i < CityWorldPositions.Count; i++)
            {
                float d = Vector3.Distance(playerPos, CityWorldPositions[i]);
                if (d < bestDist)
                {
                    bestDist = d;
                    bestIdx = i;
                }
            }
            // Convert 1:15 Unity meters back to real-world km
            float realKm = (bestDist * 15f) / 1000f;
            return (Cities[bestIdx].name, Cities[bestIdx].tamilName, realKm);
        }
    }
}
