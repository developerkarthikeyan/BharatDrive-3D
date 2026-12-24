using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.World.TamilNadu
{
    /// <summary>
    /// Generates drivable 3D Indian highway meshes with procedural asphalt grain,
    /// white edge lines, and dashed center lane markings.
    /// </summary>
    public static class RoadMeshBuilder
    {
        private static Material _sharedAsphaltMat;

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

                uvs[i * 2] = new Vector2(0f, distAccum * 0.12f);
                uvs[i * 2 + 1] = new Vector2(1f, distAccum * 0.12f);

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
            mr.sharedMaterial = GetAsphaltMaterial();

            return roadObj;
        }

        private static Material GetAsphaltMaterial()
        {
            if (_sharedAsphaltMat != null) return _sharedAsphaltMat;

            const int w = 128;
            const int h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Repeat;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float v = y / (float)h;

                    // Subtle asphalt grain
                    float noise = Mathf.PerlinNoise(x * 0.35f, y * 0.35f) * 0.05f;
                    Color c = new Color(0.14f + noise, 0.15f + noise, 0.17f + noise, 1f);

                    // White edge lines
                    if ((u > 0.04f && u < 0.07f) || (u > 0.93f && u < 0.96f))
                        c = new Color(0.92f, 0.92f, 0.90f, 1f);

                    // Dashed center line
                    if (u > 0.485f && u < 0.515f && v < 0.55f)
                        c = new Color(0.95f, 0.85f, 0.25f, 1f); // Indian highway yellow/white center dash

                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();

            _sharedAsphaltMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            _sharedAsphaltMat.mainTexture = tex;
            return _sharedAsphaltMat;
        }
    }
}
