# BharatDrive 3D — Photorealistic 3D Models & Android APK Guide

Right now, all cars and buildings use lightweight placeholder geometry so **every script, physics system, cockpit needle, Tamil Nadu highway, mission, petrol bunk, and toll gate works out of the box** when you press **Play** in Unity.

When you're ready to upgrade to **Euro Truck Simulator-level realistic 3D car exteriors & interiors**, follow these steps:

---

## 1. Importing High-Detail 3D Car Models & Interiors
1. Download or model `.fbx` / `.glb` 3D assets for:
   - **Mahindra Scorpio-N**, **Toyota Fortuner**, **Hyundai Creta**, **Tata Nexon**, **Maruti Suzuki Swift**
   - Make sure each car model has:
     - Separate **4 Wheel meshes** (`FL`, `FR`, `RL`, `RR`)
     - Separate **Steering Wheel** mesh
     - Separate **Speedometer Needle**, **RPM Needle**, and **Fuel Needle** meshes
     - Separate **Left / Right Wiper** meshes
2. Drag the `.fbx` files into `Assets/_Project/Models/Vehicles/`.
3. Attach the existing scripts from `Assets/_Project/Scripts/`:
   - `RealisticCarController` → assign the 4 `WheelCollider`s and 4 wheel meshes
   - `DashboardController` → assign `speedNeedle`, `rpmNeedle`, `fuelNeedle`
   - `SteeringWheelVisual` → assign to your 3D steering wheel
   - `WiperController` → assign `leftWiperBlade` & `rightWiperBlade`

---

## 2. Exporting the Android `.apk`
1. Open **File → Build Settings**.
2. Select **Android** and click **Switch Platform**.
3. Verify **Player Settings**:
   - Orientation is already locked to **Landscape Left / Landscape Right** (`ProjectSettings.asset`).
   - Minimum API Level: **Android 7.0 (API 24)**, Target: **API 34**.
   - Architecture: **ARM64** enabled.
4. Click **Build** (saves `BharatDrive3D.apk`) or **Build and Run** with your Android phone plugged in via USB.
