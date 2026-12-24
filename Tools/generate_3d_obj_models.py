#!/usr/bin/env python3
"""
Generates real 3D .obj + .mtl mesh files (openable in Blender and Unity)
for 4 top-selling Indian cars + a 3D steering wheel:
- Mahindra_ScorpioN.obj
- Toyota_Fortuner.obj
- Hyundai_Creta.obj
- Maruti_Swift.obj
- SteeringWheel.obj
"""
import math
import os

OUT_DIR = "Assets/_Project/Models/Vehicles"

CAR_SPECS = {
    "Mahindra_ScorpioN": {
        "color": (0.08, 0.09, 0.11),
        "half_w": 0.96,
        "len": 4.66,
        "hood_h": 0.98,
        "roof_h": 1.62,
        "hood_end_z": 0.85,
        "roof_start_z": 0.35,
        "roof_end_z": -1.85,
        "roof_rails": True,
    },
    "Toyota_Fortuner": {
        "color": (0.90, 0.91, 0.93),
        "half_w": 0.98,
        "len": 4.80,
        "hood_h": 1.02,
        "roof_h": 1.68,
        "hood_end_z": 0.95,
        "roof_start_z": 0.40,
        "roof_end_z": -1.95,
        "roof_rails": True,
    },
    "Hyundai_Creta": {
        "color": (0.68, 0.12, 0.14),
        "half_w": 0.91,
        "len": 4.32,
        "hood_h": 0.88,
        "roof_h": 1.48,
        "hood_end_z": 0.78,
        "roof_start_z": 0.28,
        "roof_end_z": -1.65,
        "roof_rails": True,
    },
    "Maruti_Swift": {
        "color": (0.88, 0.38, 0.06),
        "half_w": 0.86,
        "len": 3.86,
        "hood_h": 0.78,
        "roof_h": 1.38,
        "hood_end_z": 0.65,
        "roof_start_z": 0.18,
        "roof_end_z": -1.42,
        "roof_rails": False,
    },
}


class ObjBuilder:
    def __init__(self):
        self.verts = []
        self.groups = []  # (name, mat_name, faces)

    def add_box(self, name, mat, cx, cy, cz, sx, sy, sz, bevel=0.0):
        hx, hy, hz = sx * 0.5, sy * 0.5, sz * 0.5
        base = len(self.verts) + 1
        corners = [
            (cx - hx + bevel, cy - hy, cz - hz + bevel),
            (cx + hx - bevel, cy - hy, cz - hz + bevel),
            (cx + hx - bevel, cy - hy, cz + hz - bevel),
            (cx - hx + bevel, cy - hy, cz + hz - bevel),
            (cx - hx + bevel, cy + hy, cz - hz + bevel),
            (cx + hx - bevel, cy + hy, cz - hz + bevel),
            (cx + hx - bevel, cy + hy, cz + hz - bevel),
            (cx - hx + bevel, cy + hy, cz + hz - bevel),
        ]
        self.verts.extend(corners)
        faces = [
            (base + 0, base + 3, base + 2, base + 1),
            (base + 4, base + 5, base + 6, base + 7),
            (base + 0, base + 1, base + 5, base + 4),
            (base + 2, base + 3, base + 7, base + 6),
            (base + 1, base + 2, base + 6, base + 5),
            (base + 3, base + 0, base + 4, base + 7),
        ]
        self.groups.append((name, mat, faces))

    def add_lofted_profile(self, name, mat, sections):
        """
        sections: list of (z, y_bottom, y_top, half_width_bottom, half_width_top)
        """
        base = len(self.verts) + 1
        for z, yb, yt, wb, wt in sections:
            self.verts.extend([
                (-wb, yb, z),
                ( wb, yb, z),
                ( wt, yt, z),
                (-wt, yt, z),
            ])
        faces = []
        n = len(sections)
        for i in range(n - 1):
            a = base + i * 4
            b = base + (i + 1) * 4
            for k in range(4):
                k2 = (k + 1) % 4
                faces.append((a + k, a + k2, b + k2, b + k))
        # Front & back caps
        faces.append((base + 0, base + 3, base + 2, base + 1))
        last = base + (n - 1) * 4
        faces.append((last + 0, last + 1, last + 2, last + 3))
        self.groups.append((name, mat, faces))

    def add_torus(self, name, mat, major_r=0.17, minor_r=0.022, seg_u=28, seg_v=12):
        base = len(self.verts) + 1
        for i in range(seg_u):
            u = (i / seg_u) * 2.0 * math.pi
            cu, su = math.cos(u), math.sin(u)
            for j in range(seg_v):
                v = (j / seg_v) * 2.0 * math.pi
                cv, sv = math.cos(v), math.sin(v)
                r = major_r + minor_r * cv
                self.verts.append((r * cu, r * su, minor_r * sv))
        faces = []
        for i in range(seg_u):
            ni = (i + 1) % seg_u
            for j in range(seg_v):
                nj = (j + 1) % seg_v
                v00 = base + i * seg_v + j
                v10 = base + ni * seg_v + j
                v11 = base + ni * seg_v + nj
                v01 = base + i * seg_v + nj
                faces.append((v00, v10, v11, v01))
        self.groups.append((name, mat, faces))

    def write(self, obj_path, mtl_name):
        with open(obj_path, "w", encoding="utf-8") as f:
            f.write(f"# BharatDrive 3D Procedural Mesh\nmtllib {mtl_name}\n")
            for vx, vy, vz in self.verts:
                f.write(f"v {vx:.4f} {vy:.4f} {vz:.4f}\n")
            for gname, mat, faces in self.groups:
                f.write(f"o {gname}\nusemtl {mat}\ns 1\n")
                for face in faces:
                    f.write("f " + " ".join(str(idx) for idx in face) + "\n")


def write_mtl(mtl_path, paint_rgb):
    r, g, b = paint_rgb
    with open(mtl_path, "w", encoding="utf-8") as f:
        f.write(
            f"newmtl CarPaint\nKd {r:.3f} {g:.3f} {b:.3f}\nKs 0.8 0.8 0.8\nNs 96\n\n"
            "newmtl DarkTrim\nKd 0.08 0.08 0.09\nKs 0.2 0.2 0.2\nNs 24\n\n"
            "newmtl Chrome\nKd 0.78 0.80 0.84\nKs 0.95 0.95 0.95\nNs 128\n\n"
            "newmtl Glass\nKd 0.06 0.10 0.14\nKs 0.9 0.9 0.9\nNs 120\nd 0.65\n\n"
            "newmtl Headlight\nKd 0.95 0.95 1.00\nKe 0.8 0.8 0.9\n\n"
            "newmtl Taillight\nKd 0.85 0.08 0.08\nKe 0.7 0.05 0.05\n"
        )


def build_car(name, spec):
    ob = ObjBuilder()
    hw = spec["half_w"]
    fz = spec["len"] * 0.5
    rz = -fz

    # Sculpted lower body + hood + cabin loft
    sections = [
        (fz,                   0.30, spec["hood_h"] * 0.86, hw * 0.92, hw * 0.86),
        (fz - 0.35,            0.26, spec["hood_h"],        hw,        hw * 0.95),
        (spec["hood_end_z"],   0.26, spec["hood_h"] + 0.05, hw,        hw * 0.96),
        (spec["roof_start_z"], 0.26, spec["roof_h"],        hw,        hw * 0.82),
        (spec["roof_end_z"],   0.26, spec["roof_h"] - 0.04, hw,        hw * 0.80),
        (rz + 0.15,            0.30, spec["hood_h"] + 0.08, hw * 0.96, hw * 0.88),
        (rz,                   0.34, spec["hood_h"] * 0.92, hw * 0.90, hw * 0.84),
    ]
    ob.add_lofted_profile(f"{name}_Body", "CarPaint", sections)

    # Front & Rear Bumpers
    ob.add_box(f"{name}_FrontBumper", "DarkTrim", 0.0, 0.26, fz + 0.04, hw * 1.94, 0.22, 0.16)
    ob.add_box(f"{name}_RearBumper",  "DarkTrim", 0.0, 0.28, rz - 0.04, hw * 1.92, 0.24, 0.16)

    # Chrome Front Grille
    ob.add_box(f"{name}_FrontGrille", "Chrome", 0.0, spec["hood_h"] * 0.65, fz + 0.02, hw * 1.05, 0.24, 0.06)

    # Headlights & Taillights
    ob.add_box(f"{name}_Headlight_L", "Headlight", -hw * 0.68, spec["hood_h"] * 0.72, fz + 0.01, 0.30, 0.14, 0.06)
    ob.add_box(f"{name}_Headlight_R", "Headlight",  hw * 0.68, spec["hood_h"] * 0.72, fz + 0.01, 0.30, 0.14, 0.06)
    ob.add_box(f"{name}_Taillight_L", "Taillight", -hw * 0.68, spec["hood_h"] * 0.78, rz - 0.01, 0.30, 0.16, 0.06)
    ob.add_box(f"{name}_Taillight_R", "Taillight",  hw * 0.68, spec["hood_h"] * 0.78, rz - 0.01, 0.30, 0.16, 0.06)

    # Side Mirrors
    ob.add_box(f"{name}_Mirror_L", "CarPaint", -hw * 1.06, spec["hood_h"] + 0.08, spec["hood_end_z"] - 0.18, 0.20, 0.11, 0.14)
    ob.add_box(f"{name}_Mirror_R", "CarPaint",  hw * 1.06, spec["hood_h"] + 0.08, spec["hood_end_z"] - 0.18, 0.20, 0.11, 0.14)

    # Roof Rails (SUVs)
    if spec["roof_rails"]:
        rc = (spec["roof_start_z"] + spec["roof_end_z"]) * 0.5
        rl = abs(spec["roof_start_z"] - spec["roof_end_z"]) * 0.85
        ob.add_box(f"{name}_RoofRail_L", "Chrome", -hw * 0.66, spec["roof_h"] + 0.03, rc, 0.05, 0.05, rl)
        ob.add_box(f"{name}_RoofRail_R", "Chrome",  hw * 0.66, spec["roof_h"] + 0.03, rc, 0.05, 0.05, rl)

    mtl_name = f"{name}.mtl"
    write_mtl(os.path.join(OUT_DIR, mtl_name), spec["color"])
    ob.write(os.path.join(OUT_DIR, f"{name}.obj"), mtl_name)


def build_steering_wheel():
    ob = ObjBuilder()
    ob.add_torus("SteeringWheel_Rim", "DarkTrim", major_r=0.17, minor_r=0.022)
    ob.add_box("SteeringWheel_Hub", "DarkTrim", 0.0, 0.0, 0.0, 0.10, 0.09, 0.05)
    ob.add_box("SteeringWheel_Spoke_H", "Chrome", 0.0, 0.0, 0.0, 0.30, 0.03, 0.025)
    ob.add_box("SteeringWheel_Spoke_V", "Chrome", 0.0, -0.075, 0.0, 0.032, 0.15, 0.025)
    write_mtl(os.path.join(OUT_DIR, "SteeringWheel.mtl"), (0.1, 0.1, 0.1))
    ob.write(os.path.join(OUT_DIR, "SteeringWheel.obj"), "SteeringWheel.mtl")


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    for name, spec in CAR_SPECS.items():
        build_car(name, spec)
        print(f"Generated {name}.obj + {name}.mtl")
    build_steering_wheel()
    print("Generated SteeringWheel.obj + SteeringWheel.mtl")


if __name__ == "__main__":
    main()
