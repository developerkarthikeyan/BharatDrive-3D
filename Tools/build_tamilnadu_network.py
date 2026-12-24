#!/usr/bin/env python3
"""
Builds a connected, 1:15 scaled Tamil Nadu National & State Highway network
(with realistic curves and Ooty Ghat elevation) into Assets/_Project/Data/TamilNadu_Highways.json.
"""
import json
import math

ORIGIN_LAT = 11.1271
ORIGIN_LON = 78.6569
SCALE = 1.0 / 15.0
METERS_PER_DEG_LAT = 111320.0

CITIES = {
    "Chennai":        (13.0827, 80.2707, 0.0),
    "Pondicherry":    (11.9416, 79.8083, 0.0),
    "Vellore":        (12.9165, 79.1325, 2.0),
    "Krishnagiri":    (12.5186, 78.2137, 6.0),
    "Salem":          (11.6643, 78.1460, 4.0),
    "Coimbatore":     (11.0168, 76.9558, 5.0),
    "Ooty":           (11.4102, 76.6950, 58.0),  # Hill station elevation
    "Tiruchirappalli":(10.7905, 78.7047, 1.5),
    "Thanjavur":      (10.7870, 79.1378, 1.0),
    "Madurai":        (9.9252,  78.1198, 2.0),
    "Rameswaram":     (9.2876,  79.3129, 0.5),
    "Tirunelveli":    (8.7139,  77.7567, 1.5),
    "Kanyakumari":    (8.0883,  77.5385, 0.5),
}

CORRIDORS = [
    ("NH48", "Chennai - Vellore - Krishnagiri Highway", 14.0, 4, ["Chennai", "Vellore", "Krishnagiri"]),
    ("NH44-N", "Krishnagiri - Salem Highway", 14.0, 4, ["Krishnagiri", "Salem"]),
    ("NH44-S", "Salem - Madurai - Tirunelveli - Kanyakumari", 14.0, 4, ["Salem", "Madurai", "Tirunelveli", "Kanyakumari"]),
    ("NH32-ECR", "Chennai - Pondicherry - Thanjavur Coastal (ECR)", 11.0, 2, ["Chennai", "Pondicherry", "Thanjavur"]),
    ("NH38", "Chennai - Trichy - Madurai Trunk", 12.0, 4, ["Chennai", "Tiruchirappalli", "Madurai"]),
    ("NH83", "Thanjavur - Trichy - Coimbatore Highway", 12.0, 2, ["Thanjavur", "Tiruchirappalli", "Coimbatore"]),
    ("NH544", "Salem - Coimbatore Express", 14.0, 4, ["Salem", "Coimbatore"]),
    ("NH181", "Coimbatore - Ooty Ghat Road", 9.5, 2, ["Coimbatore", "Ooty"]),
    ("NH87", "Madurai - Rameswaram Pamban Corridor", 11.0, 2, ["Madurai", "Rameswaram"]),
]

def latlon_to_unity(lat, lon, elev):
    cos_lat = math.cos(math.radians(ORIGIN_LAT))
    z = (lat - ORIGIN_LAT) * METERS_PER_DEG_LAT * SCALE
    x = (lon - ORIGIN_LON) * METERS_PER_DEG_LAT * cos_lat * SCALE
    return (x, elev, z)

def subdivide_segment(p0, p1, step_meters=120.0, add_ghat_hairpins=False):
    dx = p1[0] - p0[0]
    dy = p1[1] - p0[1]
    dz = p1[2] - p0[2]
    dist = math.sqrt(dx * dx + dz * dz)
    steps = max(4, int(dist / step_meters))
    pts = []
    # Perpendicular vector for gentle highway curves / ghat hairpins
    px, pz = (-dz / max(1e-5, dist), dx / max(1e-5, dist))
    for i in range(steps + 1):
        t = i / steps
        wave = math.sin(t * math.pi * (8.0 if add_ghat_hairpins else 2.0)) * (45.0 if add_ghat_hairpins else 25.0)
        # Fade wave to 0 at endpoints so intersections connect cleanly
        envelope = math.sin(t * math.pi)
        offset = wave * envelope
        pts.append({
            "x": round(p0[0] + dx * t + px * offset, 2),
            "y": round(p0[1] + dy * t, 2),
            "z": round(p0[2] + dz * t + pz * offset, 2),
        })
    return pts

def main():
    roads = []
    for ref, name, width, lanes, city_seq in CORRIDORS:
        all_pts = []
        for idx in range(len(city_seq) - 1):
            c_a = latlon_to_unity(*CITIES[city_seq[idx]])
            c_b = latlon_to_unity(*CITIES[city_seq[idx + 1]])
            seg_pts = subdivide_segment(c_a, c_b, step_meters=120.0, add_ghat_hairpins=(ref == "NH181"))
            if idx > 0:
                seg_pts = seg_pts[1:]
            all_pts.extend(seg_pts)
        roads.append({
            "highwayRef": ref,
            "roadName": name,
            "widthMeters": width,
            "lanes": lanes,
            "points": all_pts
        })

    out = {
        "state": "Tamil Nadu",
        "scale": "1:15",
        "originLat": ORIGIN_LAT,
        "originLon": ORIGIN_LON,
        "roads": roads
    }
    out_path = "Assets/_Project/Data/TamilNadu_Highways.json"
    with open(out_path, "w", encoding="utf-8") as f:
        json.dump(out, f)
    total_pts = sum(len(r["points"]) for r in roads)
    print(f"Generated {len(roads)} Tamil Nadu highway corridors ({total_pts} spline points) -> {out_path}")

if __name__ == "__main__":
    main()
