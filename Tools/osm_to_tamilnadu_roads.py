#!/usr/bin/env python3
"""
Fetches real Tamil Nadu highways (NH / SH) from OpenStreetMap Overpass API
and exports scaled 1:15 Unity JSON coordinates for BharatDrive-3D.

Usage:
    python3 Tools/osm_to_tamilnadu_roads.py
"""
import json
import math
import urllib.request
import urllib.parse

ORIGIN_LAT = 11.1271
ORIGIN_LON = 78.6569
SCALE = 1.0 / 15.0  # 1:15 ETS2-style driving scale
METERS_PER_DEG_LAT = 111320.0

OVERPASS_URL = "https://overpass-api.de/api/interpreter"
QUERY = """
[out:json][timeout:60];
area["name"="Tamil Nadu"]["admin_level"="4"]->.tn;
(
  way["highway"~"^(motorway|trunk)$"](area.tn);
);
out body;
>;
out skel qt;
"""

def latlon_to_unity(lat, lon):
    cos_lat = math.cos(math.radians(ORIGIN_LAT))
    z = (lat - ORIGIN_LAT) * METERS_PER_DEG_LAT * SCALE
    x = (lon - ORIGIN_LON) * METERS_PER_DEG_LAT * cos_lat * SCALE
    return {"x": round(x, 2), "y": 0.0, "z": round(z, 2)}

def main():
    print("Querying OpenStreetMap Overpass API for Tamil Nadu NH/Trunk highways...")
    data = urllib.parse.urlencode({"data": QUERY}).encode("utf-8")
    req = urllib.request.Request(OVERPASS_URL, data=data)
    with urllib.request.urlopen(req, timeout=90) as resp:
        osm = json.loads(resp.read().decode("utf-8"))

    nodes = {el["id"]: (el["lat"], el["lon"]) for el in osm["elements"] if el["type"] == "node"}
    roads = []
    for el in osm["elements"]:
        if el["type"] != "way":
            continue
        tags = el.get("tags", {})
        pts = [latlon_to_unity(*nodes[nid]) for nid in el.get("nodes", []) if nid in nodes]
        if len(pts) < 2:
            continue
        roads.append({
            "highwayRef": tags.get("ref", "SH"),
            "roadName": tags.get("name", "Tamil Nadu Highway"),
            "widthMeters": 12.0 if tags.get("highway") == "motorway" else 10.0,
            "lanes": int(tags.get("lanes", 2)) if str(tags.get("lanes", "")).isdigit() else 2,
            "points": pts
        })

    out_path = "Assets/_Project/Data/TamilNadu_Roads.json"
    with open(out_path, "w", encoding="utf-8") as f:
        json.dump({"state": "Tamil Nadu", "scale": "1:15", "roads": roads}, f)
    print(f"Saved {len(roads)} Tamil Nadu highway segments to {out_path}")

if __name__ == "__main__":
    main()
