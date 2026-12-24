using UnityEngine;
using BharatDrive.Cockpit;

namespace BharatDrive.Vehicle
{
    /// <summary>
    /// Builds detailed multi-part 3D Indian car exteriors (4 distinct silhouettes:
    /// Mahindra Scorpio-N, Toyota Fortuner, Hyundai Creta, Maruti Suzuki Swift)
    /// and a Right-Hand-Drive 3D Cockpit with glowing Speedometer/RPM/Fuel dials,
    /// rotating needles, steering wheel, and animated windshield wipers.
    /// </summary>
    public static class DetailedVehicleBuilder
    {
        public static GameObject BuildBodyAndCockpit(
            Transform vehicleRoot,
            string carName,
            RealisticCarController car,
            FuelSystem fuel,
            VehicleLights lights,
            WiperController wiper)
        {
            var bodyRoot = new GameObject("BodyShell");
            bodyRoot.transform.SetParent(vehicleRoot, false);

            // Dimensions & Paint per model
            Color paintColor = new Color(0.12f, 0.14f, 0.17f); // Scorpio-N Napoli Black
            float len = 4.65f, wid = 1.92f, hgt = 0.72f, cabLen = 2.4f, cabH = 0.62f;
            bool hasRoofRails = true;

            switch (carName)
            {
                case "Toyota Fortuner":
                    paintColor = new Color(0.92f, 0.93f, 0.95f); // Pearl White
                    len = 4.80f; wid = 1.96f; hgt = 0.76f; cabLen = 2.55f; cabH = 0.66f;
                    break;
                case "Hyundai Creta":
                    paintColor = new Color(0.68f, 0.14f, 0.16f); // Fiery Red
                    len = 4.32f; wid = 1.82f; hgt = 0.64f; cabLen = 2.25f; cabH = 0.56f;
                    break;
                case "Maruti Suzuki Swift":
                    paintColor = new Color(0.86f, 0.42f, 0.08f); // Sizzling Orange
                    len = 3.86f; wid = 1.73f; hgt = 0.56f; cabLen = 2.05f; cabH = 0.52f;
                    hasRoofRails = false;
                    break;
            }

            var paintMat = MakeMat(paintColor, 0.65f);
            var glassMat = MakeMat(new Color(0.08f, 0.12f, 0.16f), 0.9f);
            var trimMat = MakeMat(new Color(0.09f, 0.09f, 0.10f), 0.25f);
            var chromeMat = MakeMat(new Color(0.78f, 0.80f, 0.84f), 0.85f);

            // Lower Chassis Body
            AddPart("LowerBody", bodyRoot.transform, new Vector3(0f, 0.58f, 0f), new Vector3(wid, hgt, len), paintMat, true);
            // Front & Rear Bumpers
            AddPart("FrontBumper", bodyRoot.transform, new Vector3(0f, 0.34f, len * 0.5f + 0.04f), new Vector3(wid * 0.98f, 0.26f, 0.14f), trimMat, false);
            AddPart("RearBumper", bodyRoot.transform, new Vector3(0f, 0.34f, -len * 0.5f - 0.04f), new Vector3(wid * 0.98f, 0.26f, 0.14f), trimMat, false);
            // Front Grille
            AddPart("FrontGrille", bodyRoot.transform, new Vector3(0f, 0.62f, len * 0.5f + 0.02f), new Vector3(wid * 0.52f, 0.26f, 0.06f), chromeMat, false);

            // Cabin & Roof
            AddPart("CabinRoof", bodyRoot.transform, new Vector3(0f, 0.58f + hgt * 0.5f + cabH * 0.5f, -0.22f), new Vector3(wid * 0.86f, cabH, cabLen), paintMat, false);
            // Windshield (sloped)
            var ws = AddPart("Windshield", bodyRoot.transform, new Vector3(0f, 0.58f + hgt * 0.5f + cabH * 0.45f, cabLen * 0.5f - 0.16f), new Vector3(wid * 0.82f, cabH * 0.95f, 0.06f), glassMat, false);
            ws.transform.localRotation = Quaternion.Euler(-26f, 0f, 0f);
            // Side Mirrors
            AddPart("Mirror_L", bodyRoot.transform, new Vector3(-wid * 0.54f, 0.98f, 0.65f), new Vector3(0.22f, 0.12f, 0.14f), paintMat, false);
            AddPart("Mirror_R", bodyRoot.transform, new Vector3(wid * 0.54f, 0.98f, 0.65f), new Vector3(0.22f, 0.12f, 0.14f), paintMat, false);

            if (hasRoofRails)
            {
                float roofY = 0.58f + hgt * 0.5f + cabH + 0.04f;
                AddPart("RoofRail_L", bodyRoot.transform, new Vector3(-wid * 0.36f, roofY, -0.25f), new Vector3(0.06f, 0.06f, cabLen * 0.78f), chromeMat, false);
                AddPart("RoofRail_R", bodyRoot.transform, new Vector3(wid * 0.36f, roofY, -0.25f), new Vector3(0.06f, 0.06f, cabLen * 0.78f), chromeMat, false);
            }

            // Lights (Brake, Reverse, Indicators)
            var brL = AddPart("BrakeLight_L", bodyRoot.transform, new Vector3(-wid * 0.38f, 0.68f, -len * 0.5f - 0.02f), new Vector3(0.32f, 0.14f, 0.05f), MakeMat(Color.red * 0.4f, 0.5f), false);
            var brR = AddPart("BrakeLight_R", bodyRoot.transform, new Vector3(wid * 0.38f, 0.68f, -len * 0.5f - 0.02f), new Vector3(0.32f, 0.14f, 0.05f), MakeMat(Color.red * 0.4f, 0.5f), false);
            var indL = AddPart("Indicator_L", bodyRoot.transform, new Vector3(-wid * 0.44f, 0.64f, len * 0.5f + 0.02f), new Vector3(0.16f, 0.10f, 0.05f), MakeMat(new Color(0.5f, 0.25f, 0f), 0.5f), false);
            var indR = AddPart("Indicator_R", bodyRoot.transform, new Vector3(wid * 0.44f, 0.64f, len * 0.5f + 0.02f), new Vector3(0.16f, 0.10f, 0.05f), MakeMat(new Color(0.5f, 0.25f, 0f), 0.5f), false);

            if (lights != null)
            {
                lights.brakeLightRenderers = new[] { brL.GetComponent<Renderer>(), brR.GetComponent<Renderer>() };
                lights.leftIndicatorRenderers = new[] { indL.GetComponent<Renderer>() };
                lights.rightIndicatorRenderers = new[] { indR.GetComponent<Renderer>() };
            }

            // Right-Hand Drive 3D Cockpit Interior
            BuildCockpitCluster(bodyRoot.transform, car, fuel, lights, wiper, trimMat, chromeMat);

            return bodyRoot;
        }

        private static void BuildCockpitCluster(
            Transform parent,
            RealisticCarController car,
            FuelSystem fuel,
            VehicleLights lights,
            WiperController wiper,
            Material trimMat,
            Material chromeMat)
        {
            var dash = new GameObject("Cockpit_Dashboard");
            dash.transform.SetParent(parent, false);
            dash.transform.localPosition = new Vector3(0.38f, 0.94f, 0.62f); // Right-Hand Drive (India)

            // Dashboard Console
            AddPart("DashConsole", dash.transform, new Vector3(-0.38f, -0.08f, 0.15f), new Vector3(1.48f, 0.24f, 0.42f), trimMat, false);

            // Infotainment Screen
            var screenMat = MakeMat(new Color(0.05f, 0.22f, 0.35f), 0.8f);
            screenMat.EnableKeyword("_EMISSION");
            screenMat.SetColor("_EmissionColor", new Color(0.06f, 0.24f, 0.38f));
            AddPart("InfotainmentScreen", dash.transform, new Vector3(-0.38f, 0.06f, 0.04f), new Vector3(0.28f, 0.16f, 0.03f), screenMat, false);

            // Glowing Gauge Dials (Speedometer + RPM + Fuel)
            var dialMat = MakeMat(new Color(0.04f, 0.05f, 0.07f), 0.4f);
            dialMat.EnableKeyword("_EMISSION");
            dialMat.SetColor("_EmissionColor", new Color(0.08f, 0.16f, 0.24f));

            var needleMat = MakeMat(Color.red, 0.5f);
            needleMat.EnableKeyword("_EMISSION");
            needleMat.SetColor("_EmissionColor", new Color(2.0f, 0.2f, 0.1f));

            var speedNeedle = CreateDialWithNeedle("SpeedDial", dash.transform, new Vector3(0.08f, 0.06f, 0.02f), 0.11f, dialMat, needleMat);
            var rpmNeedle = CreateDialWithNeedle("RpmDial", dash.transform, new Vector3(-0.08f, 0.06f, 0.02f), 0.095f, dialMat, needleMat);
            var fuelNeedle = CreateDialWithNeedle("FuelDial", dash.transform, new Vector3(0.0f, 0.02f, 0.02f), 0.055f, dialMat, needleMat);

            var dashCtrl = dash.AddComponent<DashboardController>();
            dashCtrl.car = car;
            dashCtrl.fuelSystem = fuel;
            dashCtrl.lights = lights;
            dashCtrl.speedNeedle = speedNeedle;
            dashCtrl.rpmNeedle = rpmNeedle;
            dashCtrl.fuelNeedle = fuelNeedle;

            // 3D Steering Wheel with spokes
            var wheelPivot = new GameObject("SteeringWheelPivot");
            wheelPivot.transform.SetParent(dash.transform, false);
            wheelPivot.transform.localPosition = new Vector3(0f, 0.02f, -0.22f);
            wheelPivot.transform.localRotation = Quaternion.Euler(18f, 0f, 0f);

            var wheelRim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheelRim.transform.SetParent(wheelPivot.transform, false);
            wheelRim.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            wheelRim.transform.localScale = new Vector3(0.32f, 0.025f, 0.32f);
            Object.Destroy(wheelRim.GetComponent<Collider>());
            wheelRim.GetComponent<Renderer>().sharedMaterial = trimMat;

            AddPart("WheelSpoke_H", wheelPivot.transform, Vector3.zero, new Vector3(0.28f, 0.035f, 0.03f), chromeMat, false);
            AddPart("WheelSpoke_V", wheelPivot.transform, new Vector3(0f, -0.07f, 0f), new Vector3(0.035f, 0.14f, 0.03f), chromeMat, false);

            var sw = wheelPivot.AddComponent<SteeringWheelVisual>();
            sw.car = car;
            sw.rotationAxis = Vector3.forward;

            // Windshield Wipers
            if (wiper != null)
            {
                var wL = new GameObject("Wiper_L").transform;
                wL.SetParent(dash.transform, false);
                wL.localPosition = new Vector3(-0.45f, 0.12f, 0.25f);
                AddPart("Blade_L", wL, new Vector3(0.22f, 0f, 0f), new Vector3(0.44f, 0.015f, 0.015f), trimMat, false);

                var wR = new GameObject("Wiper_R").transform;
                wR.SetParent(dash.transform, false);
                wR.localPosition = new Vector3(0.02f, 0.12f, 0.25f);
                AddPart("Blade_R", wR, new Vector3(0.22f, 0f, 0f), new Vector3(0.44f, 0.015f, 0.015f), trimMat, false);

                wiper.leftWiperBlade = wL;
                wiper.rightWiperBlade = wR;
            }
        }

        private static Transform CreateDialWithNeedle(string name, Transform parent, Vector3 localPos, float radius, Material dialMat, Material needleMat)
        {
            var dial = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            dial.name = name;
            dial.transform.SetParent(parent, false);
            dial.transform.localPosition = localPos;
            dial.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            dial.transform.localScale = new Vector3(radius * 2f, 0.01f, radius * 2f);
            Object.Destroy(dial.GetComponent<Collider>());
            dial.GetComponent<Renderer>().sharedMaterial = dialMat;

            var needlePivot = new GameObject(name + "_NeedlePivot");
            needlePivot.transform.SetParent(parent, false);
            needlePivot.transform.localPosition = localPos + new Vector3(0f, 0f, -0.012f);

            var needle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            needle.transform.SetParent(needlePivot.transform, false);
            needle.transform.localPosition = new Vector3(0f, radius * 0.42f, 0f);
            needle.transform.localScale = new Vector3(0.008f, radius * 0.84f, 0.006f);
            Object.Destroy(needle.GetComponent<Collider>());
            needle.GetComponent<Renderer>().sharedMaterial = needleMat;

            return needlePivot.transform;
        }

        private static GameObject AddPart(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, bool keepCollider)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPos;
            obj.transform.localScale = scale;
            if (!keepCollider) Object.Destroy(obj.GetComponent<Collider>());
            obj.GetComponent<Renderer>().sharedMaterial = mat;
            return obj;
        }

        private static Material MakeMat(Color color, float smoothness)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = color;
            mat.SetFloat("_Smoothness", smoothness);
            return mat;
        }
    }
}
