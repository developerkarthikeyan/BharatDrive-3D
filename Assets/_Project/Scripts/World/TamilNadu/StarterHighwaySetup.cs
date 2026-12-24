using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BharatDrive.Core;
using BharatDrive.Vehicle;
using BharatDrive.Cockpit;
using BharatDrive.UI;

namespace BharatDrive.World.TamilNadu
{
    /// <summary>
    /// Phase 1 Self-Contained Scene Bootstrapper:
    /// Pressing Play in an empty scene automatically builds:
    /// - Tamil Nadu NH48 Starter Highway + Terrain + Green NH Signboards
    /// - Bharat Petroleum Petrol Bunk (with night canopy lights + refueling trigger)
    /// - Drivable Mahindra Scorpio-N with Right-Hand-Drive Cockpit, Speedometer, RPM & Fuel Needles
    /// - 24-Hour Day/Night Cycle
    /// - Landscape Touch HUD (Left = Steering, Right = Brake/Gas/Handbrake Pedals)
    /// </summary>
    public class StarterHighwaySetup : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBootstrapIfEmpty()
        {
            if (FindObjectOfType<RealisticCarController>() != null) return;
            var root = new GameObject("Phase1_TamilNadu_Bootstrapper");
            root.AddComponent<StarterHighwaySetup>();
        }

        private void Start()
        {
            SetupManagers();
            var dayNight = SetupEnvironment();
            var starterBunk = BuildTamilNaduHighwayAndBunk(dayNight);

            // Phase 2: Load full Tamil Nadu 9-corridor highway network + Traffic AI
            var tnWorldObj = new GameObject("TamilNadu_FullNetwork");
            var tnWorld = tnWorldObj.AddComponent<TamilNaduWorldLoader>();
            tnWorld.LoadAndBuild(dayNight);

            var trafficObj = new GameObject("TamilNadu_TrafficSpawner");
            var spawner = trafficObj.AddComponent<TrafficSpawner>();
            spawner.SpawnTrafficOnNetwork(tnWorld.Dataset);

            var (car, fuel, lights, camMgr) = BuildScorpioNWithCockpit();
            var garage = car.gameObject.AddComponent<GarageManager>();
            garage.targetCar = car;
            garage.targetFuel = fuel;
            garage.carBodyShell = car.transform.Find("BodyShell");

            var wiper = car.gameObject.AddComponent<WiperController>();

            var weatherObj = new GameObject("MonsoonWeather");
            var weather = weatherObj.AddComponent<WeatherSystem>();
            weather.Initialize(car.transform, car);

            var missionObj = new GameObject("TamilNadu_Missions");
            var missions = missionObj.AddComponent<MissionManager>();
            missions.Initialize(tnWorld, car.transform);

            BuildLandscapeHud(car, fuel, lights, camMgr, dayNight, starterBunk, garage, tnWorld, missions, weather, wiper);
        }

        private static void SetupManagers()
        {
            if (FindObjectOfType<GameManager>() == null)
                new GameObject("GameManager").AddComponent<GameManager>();
            if (FindObjectOfType<StateExpansionManager>() == null)
                new GameObject("StateExpansionManager").AddComponent<StateExpansionManager>();
            if (FindObjectOfType<InputManager>() == null)
                new GameObject("InputManager").AddComponent<InputManager>();
            if (FindObjectOfType<WalletSystem>() == null)
                new GameObject("WalletSystem").AddComponent<WalletSystem>();

            if (FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
        }

        private static DayNightCycle SetupEnvironment()
        {
            var sunObj = GameObject.Find("Directional Light") ?? new GameObject("Directional Light");
            var sun = sunObj.GetComponent<Light>() ?? sunObj.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;

            var dnObj = new GameObject("DayNightCycle");
            var dn = dnObj.AddComponent<DayNightCycle>();
            dn.sunLight = sun;
            dn.SetupDefaultGradients();
            return dn;
        }

        private static PetrolBunkZone BuildTamilNaduHighwayAndBunk(DayNightCycle dayNight)
        {
            var world = new GameObject("TamilNadu_World");

            // Ground plane
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "TamilNadu_Terrain";
            ground.transform.SetParent(world.transform);
            ground.transform.position = new Vector3(0f, -0.05f, 450f);
            ground.transform.localScale = new Vector3(120f, 1f, 160f);
            var gMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            gMat.color = new Color(0.42f, 0.36f, 0.24f); // Warm TN red-brown soil
            ground.GetComponent<Renderer>().sharedMaterial = gMat;

            // 1.4 km curved NH48 highway spline
            var pts = new List<Vector3>();
            for (int i = 0; i <= 70; i++)
            {
                float z = i * 20f;
                float x = Mathf.Sin(i * 0.08f) * 18f;
                pts.Add(new Vector3(x, 0f, z));
            }
            RoadMeshBuilder.BuildRoad("NH48_Chennai_Vellore_Starter", pts, 12f, world.transform);

            // Green NH Signboards
            CreateSignboard("NH48 | CHENNAI 45 KM\nசென்னை 45 கி.மீ", new Vector3(8f, 0f, 90f), world.transform);
            CreateSignboard("VELLORE 92 KM\nவேலூர் 92 கி.மீ", new Vector3(Mathf.Sin(15 * 0.08f) * 18f + 8f, 0f, 300f), world.transform);

            // Petrol Bunk at z = 180m on the left shoulder (Indian left-hand traffic)
            float bunkZ = 180f;
            float bunkX = Mathf.Sin(9 * 0.08f) * 18f - 12f;
            var bunkObj = new GameObject("PetrolBunk_BharatPetroleum");
            bunkObj.transform.SetParent(world.transform);
            bunkObj.transform.position = new Vector3(bunkX, 0f, bunkZ);

            // Canopy Roof
            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.transform.SetParent(bunkObj.transform, false);
            roof.transform.localPosition = new Vector3(0f, 4.6f, 0f);
            roof.transform.localScale = new Vector3(11f, 0.5f, 14f);
            var roofMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            roofMat.color = new Color(0.05f, 0.32f, 0.72f); // BPCL Blue
            roof.GetComponent<Renderer>().sharedMaterial = roofMat;

            // Fuel Dispenser Island
            var pump = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pump.transform.SetParent(bunkObj.transform, false);
            pump.transform.localPosition = new Vector3(-2.5f, 1.0f, 0f);
            pump.transform.localScale = new Vector3(1.2f, 2.0f, 3.0f);
            var pumpMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            pumpMat.color = new Color(0.95f, 0.75f, 0.08f);
            pump.GetComponent<Renderer>().sharedMaterial = pumpMat;

            // Bunk Night Light
            var lightObj = new GameObject("BunkCanopyLight");
            lightObj.transform.SetParent(bunkObj.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 4.1f, 0f);
            var pLight = lightObj.AddComponent<Light>();
            pLight.type = LightType.Point;
            pLight.range = 24f;
            pLight.intensity = 4.5f;
            pLight.color = new Color(1f, 0.95f, 0.85f);
            dayNight.nightOnlyLights = new[] { pLight };

            // Refuel Trigger Zone
            var triggerObj = new GameObject("RefuelZoneTrigger");
            triggerObj.transform.SetParent(bunkObj.transform, false);
            triggerObj.transform.localPosition = new Vector3(1.5f, 1.2f, 0f);
            var box = triggerObj.AddComponent<BoxCollider>();
            box.size = new Vector3(6.5f, 3f, 12f);
            box.isTrigger = true;
            var bunkZone = triggerObj.AddComponent<PetrolBunkZone>();
            bunkZone.stationName = "Bharat Petroleum - NH48";

            return bunkZone;
        }

        private static void CreateSignboard(string label, Vector3 pos, Transform parent)
        {
            var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
            post.name = "NH_Signboard";
            post.transform.SetParent(parent);
            post.transform.position = pos + new Vector3(0f, 2.2f, 0f);
            post.transform.localScale = new Vector3(0.2f, 4.4f, 0.2f);

            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.transform.SetParent(post.transform, false);
            board.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            board.transform.localScale = new Vector3(16f, 0.45f, 0.4f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = new Color(0.02f, 0.42f, 0.18f); // Indian NH Green
            board.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static (RealisticCarController, FuelSystem, VehicleLights, CameraManager) BuildScorpioNWithCockpit()
        {
            var carObj = new GameObject("Mahindra_ScorpioN");
            carObj.transform.position = new Vector3(0f, 0.9f, 12f);

            var rb = carObj.AddComponent<Rigidbody>();
            rb.mass = 1950f;

            // Body visual
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "BodyShell";
            body.transform.SetParent(carObj.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            body.transform.localScale = new Vector3(1.92f, 1.15f, 4.65f);
            var bodyMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            bodyMat.color = new Color(0.12f, 0.14f, 0.17f); // Napoli Black
            body.GetComponent<Renderer>().sharedMaterial = bodyMat;

            // 4 WheelColliders + Visual Cylinders
            var (flCol, flVis) = CreateWheel("Wheel_FL", new Vector3(-0.85f, 0.38f, 1.42f), carObj.transform);
            var (frCol, frVis) = CreateWheel("Wheel_FR", new Vector3(0.85f, 0.38f, 1.42f), carObj.transform);
            var (rlCol, rlVis) = CreateWheel("Wheel_RL", new Vector3(-0.85f, 0.38f, -1.38f), carObj.transform);
            var (rrCol, rrVis) = CreateWheel("Wheel_RR", new Vector3(0.85f, 0.38f, -1.38f), carObj.transform);

            var car = carObj.AddComponent<RealisticCarController>();
            car.config = VehicleConfig.CreateRuntimePreset("Mahindra Scorpio-N");
            car.frontLeftCollider = flCol;
            car.frontRightCollider = frCol;
            car.rearLeftCollider = rlCol;
            car.rearRightCollider = rrCol;
            car.frontLeftMesh = flVis;
            car.frontRightMesh = frVis;
            car.rearLeftMesh = rlVis;
            car.rearRightMesh = rrVis;

            var fuel = carObj.AddComponent<FuelSystem>();
            fuel.currentFuelLiters = 42f;

            var lights = carObj.AddComponent<VehicleLights>();
            lights.headlightSpots = new[]
            {
                CreateHeadlight("Headlight_L", new Vector3(-0.65f, 0.72f, 2.35f), carObj.transform),
                CreateHeadlight("Headlight_R", new Vector3(0.65f, 0.72f, 2.35f), carObj.transform)
            };

            // Right-Hand Drive Cockpit Dashboard + Steering Wheel
            var dashRoot = new GameObject("Cockpit_Dashboard");
            dashRoot.transform.SetParent(carObj.transform, false);
            dashRoot.transform.localPosition = new Vector3(0.38f, 0.92f, 0.78f); // Right-side driver (India)

            var wheelRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheelRing.name = "SteeringWheel";
            wheelRing.transform.SetParent(dashRoot.transform, false);
            wheelRing.transform.localPosition = new Vector3(0f, 0.04f, -0.22f);
            wheelRing.transform.localRotation = Quaternion.Euler(72f, 0f, 0f);
            wheelRing.transform.localScale = new Vector3(0.34f, 0.03f, 0.34f);
            Destroy(wheelRing.GetComponent<Collider>());
            var sw = wheelRing.AddComponent<SteeringWheelVisual>();
            sw.car = car;
            sw.rotationAxis = Vector3.up;

            var dashCtrl = dashRoot.AddComponent<DashboardController>();
            dashCtrl.car = car;
            dashCtrl.fuelSystem = fuel;
            dashCtrl.lights = lights;

            // Camera Setup
            var cam = Camera.main;
            if (cam == null)
            {
                var camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                cam = camObj.AddComponent<Camera>();
            }
            var camMgr = cam.gameObject.AddComponent<CameraManager>();
            camMgr.vehicleTarget = carObj.transform;

            var cockpitAnchor = new GameObject("CockpitAnchor").transform;
            cockpitAnchor.SetParent(carObj.transform, false);
            cockpitAnchor.localPosition = new Vector3(0.38f, 1.32f, 0.12f); // Right-Hand Drive eye position
            camMgr.cockpitAnchor = cockpitAnchor;

            return (car, fuel, lights, camMgr);
        }

        private static (WheelCollider, Transform) CreateWheel(string name, Vector3 localPos, Transform parent)
        {
            var colObj = new GameObject(name);
            colObj.transform.SetParent(parent, false);
            colObj.transform.localPosition = localPos;
            var wc = colObj.AddComponent<WheelCollider>();
            wc.radius = 0.38f;
            wc.suspensionDistance = 0.22f;

            var vis = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            vis.name = name + "_Visual";
            vis.transform.SetParent(colObj.transform, false);
            vis.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            vis.transform.localScale = new Vector3(0.76f, 0.14f, 0.76f);
            Destroy(vis.GetComponent<Collider>());

            return (wc, vis.transform);
        }

        private static Light CreateHeadlight(string name, Vector3 localPos, Transform parent)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPos;
            var l = obj.AddComponent<Light>();
            l.type = LightType.Spot;
            l.spotAngle = 55f;
            l.range = 65f;
            l.intensity = 4f;
            l.enabled = false;
            return l;
        }

        private static void BuildLandscapeHud(
            RealisticCarController car,
            FuelSystem fuel,
            VehicleLights lights,
            CameraManager camMgr,
            DayNightCycle dayNight,
            PetrolBunkZone bunk,
            GarageManager garage,
            TamilNaduWorldLoader tnWorld,
            MissionManager missions,
            WeatherSystem weather,
            WiperController wiper)
        {
            var canvasObj = new GameObject("LandscapeHUD_Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            var hud = canvasObj.AddComponent<LandscapeTouchHUD>();
            hud.car = car;
            hud.fuelSystem = fuel;
            hud.lights = lights;
            hud.cameraManager = camMgr;
            hud.dayNight = dayNight;
            hud.activeBunk = bunk;
            hud.garageManager = garage;
            hud.tnWorld = tnWorld;
            hud.missionManager = missions;
            hud.weatherSystem = weather;
            hud.wiperController = wiper;

            // Left Side: Steering Buttons
            hud.steerLeftBtn = CreateTouchBtn(canvasObj.transform, "SteerLeft", "<", new Vector2(140f, 140f), new Vector2(140f, 130f), new Vector2(0f, 0f));
            hud.steerRightBtn = CreateTouchBtn(canvasObj.transform, "SteerRight", ">", new Vector2(310f, 140f), new Vector2(140f, 130f), new Vector2(0f, 0f));

            // Right Side: Brake + Gas + Handbrake Pedals
            hud.brakePedalBtn = CreateTouchBtn(canvasObj.transform, "BrakePedal", "BRAKE", new Vector2(-330f, 140f), new Vector2(140f, 160f), new Vector2(1f, 0f));
            hud.gasPedalBtn = CreateTouchBtn(canvasObj.transform, "GasPedal", "GAS", new Vector2(-150f, 160f), new Vector2(150f, 200f), new Vector2(1f, 0f));
            hud.handbrakeBtn = CreateTouchBtn(canvasObj.transform, "Handbrake", "P", new Vector2(-490f, 120f), new Vector2(100f, 100f), new Vector2(1f, 0f));

            // Top Center Telemetry
            hud.speedText = CreateText(canvasObj.transform, "SpeedText", "0 km/h", new Vector2(0f, -45f), new Vector2(0.5f, 1f), 36);
            hud.gearText = CreateText(canvasObj.transform, "GearText", "1", new Vector2(180f, -45f), new Vector2(0.5f, 1f), 36);
            hud.modeText = CreateText(canvasObj.transform, "ModeText", "AUTO", new Vector2(-180f, -45f), new Vector2(0.5f, 1f), 26);
            hud.fuelText = CreateText(canvasObj.transform, "FuelText", "FUEL 42L", new Vector2(0f, -95f), new Vector2(0.5f, 1f), 22);
            hud.timeText = CreateText(canvasObj.transform, "TimeText", "10:30 AM", new Vector2(-380f, -45f), new Vector2(0.5f, 1f), 24);
            hud.carNameText = CreateText(canvasObj.transform, "CarName", "Mahindra Scorpio-N", new Vector2(380f, -45f), new Vector2(0.5f, 1f), 22);
            hud.gpsCityText = CreateText(canvasObj.transform, "GpsCity", "GPS: Tamil Nadu", new Vector2(160f, -45f), new Vector2(0f, 1f), 22);
            hud.walletText = CreateText(canvasObj.transform, "Wallet", "₹5000", new Vector2(160f, -90f), new Vector2(0f, 1f), 24);
            hud.missionText = CreateText(canvasObj.transform, "MissionText", "JOB: Pondicherry", new Vector2(220f, -135f), new Vector2(0f, 1f), 20);
            hud.steerModeText = CreateText(canvasObj.transform, "SteerModeText", "STEER: BTN", new Vector2(150f, 240f), new Vector2(0f, 0f), 18);

            // Top Right Action Buttons (Row 1 & Row 2)
            CreateActionBtn(canvasObj.transform, "CamBtn", "CAM", new Vector2(-140f, -50f), new Vector2(1f, 1f), hud.OnCameraClicked);
            CreateActionBtn(canvasObj.transform, "LightBtn", "LIGHTS", new Vector2(-270f, -50f), new Vector2(1f, 1f), hud.OnHeadlightsClicked);
            CreateActionBtn(canvasObj.transform, "GearModeBtn", "M/A", new Vector2(-400f, -50f), new Vector2(1f, 1f), hud.OnToggleGearModeClicked);
            CreateActionBtn(canvasObj.transform, "GarageBtn", "CAR", new Vector2(-530f, -50f), new Vector2(1f, 1f), hud.OnNextCarClicked);

            CreateActionBtn(canvasObj.transform, "JobBtn", "JOB", new Vector2(-140f, -115f), new Vector2(1f, 1f), hud.OnCycleMissionClicked);
            CreateActionBtn(canvasObj.transform, "RainBtn", "RAIN", new Vector2(-270f, -115f), new Vector2(1f, 1f), hud.OnToggleWeatherClicked);
            CreateActionBtn(canvasObj.transform, "WiperBtn", "WIPER", new Vector2(-400f, -115f), new Vector2(1f, 1f), hud.OnToggleWipersClicked);
            CreateActionBtn(canvasObj.transform, "SteerBtn", "GYRO", new Vector2(-530f, -115f), new Vector2(1f, 1f), hud.OnCycleSteerModeClicked);
            CreateActionBtn(canvasObj.transform, "DayNightBtn", "D/N", new Vector2(-660f, -50f), new Vector2(1f, 1f), hud.OnJumpDayNightClicked);
        }

        private static MobileTouchButton CreateTouchBtn(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size, Vector2 anchor)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            var img = obj.AddComponent<Image>();
            img.color = new Color(0.1f, 0.12f, 0.16f, 0.65f);

            var txt = CreateText(obj.transform, "Label", label, Vector2.zero, new Vector2(0.5f, 0.5f), 28);
            txt.rectTransform.sizeDelta = size;

            return obj.AddComponent<MobileTouchButton>();
        }

        private static void CreateActionBtn(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 anchor, UnityEngine.Events.UnityAction onClick)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(115f, 55f);

            var img = obj.AddComponent<Image>();
            img.color = new Color(0.15f, 0.18f, 0.24f, 0.8f);
            var btn = obj.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            var txt = CreateText(obj.transform, "Label", label, Vector2.zero, new Vector2(0.5f, 0.5f), 20);
            txt.rectTransform.sizeDelta = rt.sizeDelta;
        }

        private static Text CreateText(Transform parent, string name, string content, Vector2 anchoredPos, Vector2 anchor, int fontSize)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(260f, 50f);

            var t = obj.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.text = content;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            return t;
        }
    }
}
