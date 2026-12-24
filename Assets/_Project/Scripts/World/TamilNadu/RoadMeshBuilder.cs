using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.World.TamilNadu
{
    /// <summary>
    /// Generates drivable 3D Indian highway meshes (asphalt + collider + markings)
    /// from scaled OpenStreetMap point lists.
    /// </summary>
    public static class RoadMeshBuilder
    {
        public static GameObject BuildRoad(string name, List<Vector3> points, float widthMeters, Transform parent)
        {
            if (points == null || points.Count < 2) return null;

            var roadObj = new GameObject(name);
            if (parent != null) roadObj.transform.SetParent(parent, false);

            var mf = roadObj.AddComponent<MeshFilter>();
            var mr = roadObj.AddComponent<MeshRenderer>();
            var mc = roadObj.AddComponent<MeshCollider>();

            int count = points.Count;
            var verts = new Vector3[count * 2];
            var uvs = new Vector2[count * 2];
            var tris = new int[(count - 1) * 6];

            float halfW = widthMeters * 0.5f;
            float distAccum = 0f;

            for (int i = 0; i < count; i++)
            {
                Vector3 forward;
                if (i == 0) forward = (points[1] - points[0]).normalized;
                else if (i == count - 1) forward = (points[i] - points[i - 1]).normalized;
                else forward = (points[i + 1] - points[i - 1]).normalized;

                if (i > 0) distAccum += Vector3.Distance(points[i], points[i - 1]);

                Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
                verts[i * 2] = points[i] - right * halfW;
                verts[i * 2 + 1] = points[i] + right * halfW;

                uvs[i * 2] = new Vector2(0f, distAccum * 0.1f);
                uvs[i * 2 + 1] = new Vector2(1f, distAccum * 0.1f);

                if (i < count - 1)
                {
                    int triIdx = i * 6;
                    int v = i * 2;
                    tris[triIdx] = v;
                    tris[triIdx + 1] = v + 2;
                    tris[triIdx + 2] = v + 1;

                    tris[triIdx + 3] = v + 1;
                    tris[triIdx + 4] = v + 2;
                    tris[triIdx + 5] = v + 3;
                }
            }

            var mesh = new Mesh { name = name + "_Mesh" };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            mf.sharedMesh = mesh;
            mc.sharedMesh = mesh;

            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = new Color(0.16f, 0.17f, 0.19f); // Dark Indian NH asphalt
            mr.sharedMaterial = mat;

            return roadObj;
        }
    }
}
