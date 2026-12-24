# BharatDrive 3D (India Realistic Driving Simulator)

**Landscape-only Android 3D Driving Simulator** built in **Unity 2022.3 LTS (URP)**, expanding India state-by-state starting with **Tamil Nadu**.

---

## Phase 1: Foundation & Core Drivable Prototype
- **State-by-State Architecture:** `StateExpansionManager` starts with **Tamil Nadu (`TN`)**, structured to add Kerala (`KL`), Karnataka (`KA`), etc. cleanly.
- **Realistic Car Physics & Top Indian Cars (`VehicleConfig`):**
  - Default Phase 1 vehicle: **Mahindra Scorpio-N** (plus presets for **Maruti Suzuki Swift**, **Tata Nexon**, **Hyundai Creta**, **Toyota Fortuner**).
  - WheelCollider suspension, speed-sensitive steering, anti-roll bars, and **Manual + Automatic** transmission.
- **Right-Hand-Drive Cockpit & Gauges:** Working speedometer needle, RPM needle, fuel gauge, steering wheel rotation, and camera switcher (Cockpit / Chase / Hood / Bumper).
- **Fuel Consumption & Petrol Bunk:** Live RPM/throttle fuel burn, low-fuel warning, and **Bharat Petroleum** roadside refueling bay with Indian Rupee (₹/L) readout.
- **24-Hour Day/Night Cycle:** Dynamic sun, ambient/fog gradients, night canopy lights, and Low/High beam headlights.
- **Landscape Mobile Controls:** Steering on the **Left**, Pedals (Brake / Gas / Handbrake) on the **Right**.
- **Tamil Nadu Road Pipeline:** `Tools/osm_to_tamilnadu_roads.py` fetches real Tamil Nadu National & Trunk Highways from OpenStreetMap at a 1:15 driving scale.

---

## Quick Start in Unity
1. Open this folder in **Unity Hub** using **Unity 2022.3.40f1 LTS** (URP).
2. Switch Build Target to **Android** (`File -> Build Settings -> Android`).
3. Open any empty scene and press **Play** — `StarterHighwaySetup` automatically spawns the Tamil Nadu NH48 starter highway, Petrol Bunk, Mahindra Scorpio-N, Day/Night sky, and Landscape Touch HUD.

### Editor Keyboard Shortcuts (for PC testing)
- `W / S` or `Up / Down`: Gas / Brake
- `A / D` or `Left / Right`: Steer
- `Space`: Handbrake
- `T`: Toggle Auto / Manual
- `E / Q`: Shift Up / Down (Manual mode)
- `C`: Switch Camera (Cockpit / Chase / Hood / Bumper)
- `L`: Headlights (Off / Low / High)
- `Z / X`: Left / Right Indicators

### Generate Full Tamil Nadu Highway Data (Optional)
```bash
python3 Tools/osm_to_tamilnadu_roads.py
```
