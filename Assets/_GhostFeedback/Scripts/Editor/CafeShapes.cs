using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static GhostFeedback.EditorTools.CafeKit;

namespace GhostFeedback.EditorTools
{
    /// <summary>Larger shapes for cafe props: tubes, cut-out profiles, curtains, nets and soft toys.</summary>
    internal static class CafeShapes
    {
        // Builds parts around the origin and then moves them together.
        internal static Transform Group(string name, Vector3 position, Quaternion rotation, System.Action build)
        {
            Transform outer = room;
            var group = new GameObject(name).transform;
            group.SetParent(outer, false);
            room = group;
            build();
            room = outer;
            group.SetPositionAndRotation(position, rotation);
            return group;
        }

        internal static Transform Group(string name, Vector3 position, float yaw, System.Action build) =>
            Group(name, position, Quaternion.Euler(0f, yaw, 0f), build);

        // Cut-out material that is visible from both sides.
        internal static Material Net(string folder, Color tint)
        {
            Material material = Plain("Net", tint, 0f, 0.15f);
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/Net_Color.png"));
            material.SetTextureScale("_BaseMap", Vector2.one * 2f);
            material.SetFloat("_AlphaClip", 1f);
            material.SetFloat("_Cutoff", 0.4f);
            material.SetFloat("_Cull", 0f);
            material.EnableKeyword("_ALPHATEST_ON");
            material.renderQueue = 2450;
            return material;
        }

        internal static void Sheet(string name, Vector3 corner, Vector3 right, Vector3 up, Material material)
        {
            var mesh = new Mesh { name = name };
            float w = right.magnitude, h = up.magnitude;
            mesh.vertices = new[] { Vector3.zero, right, right + up, up };
            mesh.uv = new[] { Vector2.zero, new Vector2(w, 0f), new Vector2(w, h), new Vector2(0f, h) };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            Show(name, mesh, corner, material, room);
        }

        // A round tube along a smooth path. Hollow tubes also show their inside.
        internal static GameObject Tube(string name, Vector3[] path, float radius, Material material, bool hollow = false, int sides = 14)
        {
            var points = new List<Vector3>();
            for (int i = 0; i < path.Length - 1; i++)
            {
                Vector3 a = path[Mathf.Max(0, i - 1)], b = path[i], c = path[i + 1], d = path[Mathf.Min(path.Length - 1, i + 2)];
                int steps = path.Length == 2 ? 1 : Mathf.Max(2, Mathf.CeilToInt(Vector3.Distance(b, c) / 0.16f));
                for (int k = 0; k < steps; k++)
                {
                    float t = (float)k / steps;
                    points.Add(0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t));
                }
            }
            points.Add(path[path.Length - 1]);

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            for (int layer = 0; layer < (hollow ? 2 : 1); layer++)
            {
                float flip = layer == 0 ? 1f : -1f, length = 0f;
                int first = vertices.Count;
                Vector3 side = Vector3.zero;
                for (int i = 0; i < points.Count; i++)
                {
                    Vector3 along = (points[Mathf.Min(i + 1, points.Count - 1)] - points[Mathf.Max(i - 1, 0)]).normalized;
                    if (i == 0) side = Vector3.Cross(along, Mathf.Abs(along.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
                    else length += Vector3.Distance(points[i], points[i - 1]);
                    side = Vector3.ProjectOnPlane(side, along).normalized;
                    Vector3 up = Vector3.Cross(side, along);
                    for (int s = 0; s <= sides; s++)
                    {
                        float angle = s * Mathf.PI * 2f / sides;
                        Vector3 outward = side * Mathf.Cos(angle) + up * Mathf.Sin(angle);
                        vertices.Add(points[i] + outward * (radius - layer * 0.02f));
                        normals.Add(outward * flip);
                        uvs.Add(new Vector2(angle * radius, length));
                        if (s == sides || i == points.Count - 1) continue;
                        int a = first + i * (sides + 1) + s, b = a + 1, c = a + sides + 1, d = c + 1;
                        bool outside = Vector3.Dot(Vector3.Cross(side * Mathf.Cos(angle + 0.1f) + up * Mathf.Sin(angle + 0.1f) - outward, along), outward) > 0f;
                        triangles.AddRange(outside == (layer == 0) ? new[] { a, b, c, b, d, c } : new[] { a, c, b, b, c, d });
                    }
                }
            }
            return Show(name, Finish("Tube", vertices, normals, uvs, triangles), Vector3.zero, material, room);
        }

        // Gives a flat outline thickness along X. Outline points are (z, y).
        internal static Mesh Extrude(Vector2[] outline, float width)
        {
            float area = 0f;
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 a = outline[i], b = outline[(i + 1) % outline.Length];
                area += a.x * b.y - b.x * a.y;
            }
            var points = new List<Vector2>(outline);
            if (area < 0f) points.Reverse();

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 normal)
            {
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), normal) < 0f) (b, c) = (c, b);
                foreach (Vector3 v in new[] { a, b, c })
                {
                    triangles.Add(vertices.Count);
                    vertices.Add(v);
                    normals.Add(normal);
                    uvs.Add(Mathf.Abs(normal.x) > 0.5f ? new Vector2(v.z, v.y) : new Vector2(v.x, Mathf.Abs(normal.y) > 0.7f ? v.z : v.y));
                }
            }
            Vector3 At(Vector2 p, float s) => new Vector3(s * width / 2f, p.y, p.x);

            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i], b = points[(i + 1) % points.Count], step = (b - a).normalized;
                var normal = new Vector3(0f, -step.x, step.y);
                Face(At(a, -1f), At(b, -1f), At(b, 1f), normal);
                Face(At(a, -1f), At(b, 1f), At(a, 1f), normal);
            }

            // Ear clipping for the two end caps
            float Cross(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            var left = new List<Vector2>(points);
            int guard = 0;
            while (left.Count > 2 && guard++ < 500)
                for (int i = 0; i < left.Count; i++)
                {
                    Vector2 a = left[(i + left.Count - 1) % left.Count], b = left[i], c = left[(i + 1) % left.Count];
                    if (Cross(a, b, c) <= 0f) continue;
                    bool clear = true;
                    foreach (Vector2 p in left)
                        if (p != a && p != b && p != c && Cross(a, b, p) >= 0f && Cross(b, c, p) >= 0f && Cross(c, a, p) >= 0f) clear = false;
                    if (!clear) continue;
                    Face(At(a, -1f), At(b, -1f), At(c, -1f), Vector3.left);
                    Face(At(a, 1f), At(b, 1f), At(c, 1f), Vector3.right);
                    left.RemoveAt(i);
                    break;
                }
            return Finish("Extruded", vertices, normals, uvs, triangles);
        }

        // Heavy cloth with vertical folds, hanging down from its position along X.
        internal static void Curtain(string name, Vector3 top, float width, float height, int folds, float depth, Material material)
        {
            int columns = folds * 10;
            const int rows = 6;
            var vertices = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            for (int i = 0; i <= columns; i++)
                for (int r = 0; r <= rows; r++)
                {
                    float u = (float)i / columns, v = (float)r / rows;
                    float wave = Mathf.Sin(u * folds * Mathf.PI * 2f) + 0.3f * Mathf.Sin(u * folds * 5.1f + 1f);
                    vertices.Add(new Vector3((u - 0.5f) * width, -v * height, wave * depth * (0.55f + 0.45f * v)));
                    uvs.Add(new Vector2(u * width * 1.5f, -v * height));
                }
            for (int i = 0; i < columns; i++)
                for (int r = 0; r < rows; r++)
                {
                    int a = i * (rows + 1) + r, b = a + 1, c = a + rows + 1, d = c + 1;
                    triangles.AddRange(new[] { a, b, c, b, d, c });
                }
            var half = new Mesh();
            half.SetVertices(vertices);
            half.SetTriangles(triangles, 0);
            half.RecalculateNormals();
            var normals = new List<Vector3>(half.normals);
            Object.DestroyImmediate(half);

            int total = vertices.Count, indices = triangles.Count;
            for (int i = 0; i < total; i++)
            {
                vertices.Add(vertices[i]);
                uvs.Add(uvs[i]);
                normals.Add(-normals[i]);
            }
            for (int i = 0; i < indices; i += 3) triangles.AddRange(new[] { triangles[i] + total, triangles[i + 2] + total, triangles[i + 1] + total });
            Show(name, Finish("Curtain", vertices, normals, uvs, triangles), top, material, room);
        }

        internal static Vector2[] Star(float radius)
        {
            var outline = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.PI / 2f + i * Mathf.PI / 5f, r = i % 2 == 0 ? radius : radius * 0.45f;
                outline[i] = new Vector2(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
            }
            return outline;
        }

        internal static void CardboardBox(Vector3 position, Vector3 size, float yaw, bool open = false)
        {
            Material card = Plain("Cardboard", new Color(0.56f, 0.41f, 0.26f), 0f, 0.08f), tape = Plain("Tape", new Color(0.7f, 0.58f, 0.38f), 0f, 0.5f);
            Group("CardboardBox", position, yaw, () =>
            {
                Box("Carton", new Vector3(0f, size.y / 2f, 0f), size, 0.008f, card);
                if (!open)
                {
                    Box("TapeTop", new Vector3(0f, size.y + 0.0015f, 0f), new Vector3(0.05f, 0.004f, size.z + 0.006f), 0f, tape);
                    foreach (float s in new[] { -1f, 1f })
                        Box("TapeSide", new Vector3(0f, size.y - 0.05f, s * (size.z / 2f + 0.0015f)), new Vector3(0.05f, 0.1f, 0.004f), 0f, tape);
                    return;
                }
                Box("Dark", new Vector3(0f, size.y + 0.001f, 0f), new Vector3(size.x - 0.03f, 0.004f, size.z - 0.03f), 0f, Plain("BoxInside", new Color(0.05f, 0.035f, 0.025f), 0f, 0f));
                foreach (float s in new[] { -1f, 1f })
                {
                    Box("Flap", new Vector3(s * (size.x / 2f + size.x * 0.17f), size.y + 0.03f, 0f), new Vector3(size.x * 0.4f, 0.006f, size.z), 0f, card)
                        .transform.localRotation = Quaternion.Euler(0f, 0f, s * -24f);
                    Box("Flap", new Vector3(0f, size.y + 0.05f, s * (size.z / 2f + size.z * 0.14f)), new Vector3(size.x, 0.006f, size.z * 0.34f), 0f, card)
                        .transform.localRotation = Quaternion.Euler(s * 34f, 0f, 0f);
                }
            });
        }

        internal static Material Glass(string name, Color color)
        {
            Material material = Plain(name, color, 0f, 0.95f);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_SrcBlend", 5f);
            material.SetFloat("_DstBlend", 10f);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = 3000;
            return material;
        }

        // A flat strip along the floor, for roads.
        internal static void Ribbon(string name, Vector3[] path, float width, Material material)
        {
            var points = new List<Vector3>();
            for (int i = 0; i < path.Length - 1; i++)
            {
                Vector3 a = path[Mathf.Max(0, i - 1)], b = path[i], c = path[i + 1], d = path[Mathf.Min(path.Length - 1, i + 2)];
                for (int k = 0; k < 10; k++)
                {
                    float t = k / 10f;
                    points.Add(0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t));
                }
            }
            points.Add(path[path.Length - 1]);
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 along = (points[Mathf.Min(i + 1, points.Count - 1)] - points[Mathf.Max(i - 1, 0)]).normalized;
                Vector3 right = Vector3.Cross(Vector3.up, along) * width / 2f;
                foreach (float s in new[] { -1f, 1f })
                {
                    Vector3 point = points[i] + right * s;
                    vertices.Add(point);
                    normals.Add(Vector3.up);
                    uvs.Add(new Vector2(point.x, point.z));
                }
                if (i == points.Count - 1) continue;
                int a = i * 2;
                triangles.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 });
            }
            Show(name, Finish("Ribbon", vertices, normals, uvs, triangles), Vector3.zero, material, room);
        }

        // ---- Soft toys ----

        // A slightly lumpy ball, saved once and shared by every toy.
        private static Mesh PlushBall()
        {
            const string path = Root + "/Data/PlushBall.asset";
            var saved = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (saved != null) return saved;

            const int rings = 28, sides = 40;
            var vertices = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            for (int r = 0; r <= rings; r++)
                for (int s = 0; s <= sides; s++)
                {
                    float polar = Mathf.PI * r / rings, around = Mathf.PI * 2f * (s % sides) / sides;
                    var d = new Vector3(Mathf.Sin(polar) * Mathf.Cos(around), Mathf.Cos(polar), Mathf.Sin(polar) * Mathf.Sin(around));
                    float lump = Mathf.PerlinNoise(d.x * 2.1f + 7f, d.y * 2.1f + d.z * 1.3f + 7f) + 0.5f * Mathf.PerlinNoise(d.z * 5f + 20f, d.y * 5f + d.x * 3f + 20f);
                    vertices.Add(d * (0.475f + lump * 0.035f));
                    uvs.Add(new Vector2((float)s / sides * 1.6f, (float)r / rings * 0.8f));
                    if (r == rings || s == sides) continue;
                    int a = r * (sides + 1) + s, b = a + 1, c = a + sides + 1, e = c + 1;
                    triangles.AddRange(new[] { a, b, c, b, e, c });
                }
            var mesh = new Mesh { name = "PlushBall" };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            if (Vector3.Dot(mesh.normals[sides * 10], vertices[sides * 10]) < 0f)
            {
                triangles.Reverse();
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals();
            }
            // Close the seam where the texture wraps.
            Vector3[] normals = mesh.normals;
            for (int r = 0; r <= rings; r++)
            {
                int a = r * (sides + 1), b = a + sides;
                normals[a] = normals[b] = (normals[a] + normals[b]).normalized;
            }
            mesh.normals = normals;
            mesh.RecalculateTangents();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>Turns the plain bears and dolls into worn stuffed toys. They still move as before.</summary>
        internal static void Plush(Transform cafe, string folder)
        {
            Mesh ball = PlushBall();
            Material Fur(string name, float r, float g, float b) => Mat("Fur" + name, folder, "Fur", new Color(r, g, b), 0.25f, 0.6f);
            var furs = new[] { Fur("Mint", 0.52f, 0.78f, 0.66f), Fur("Rose", 0.9f, 0.6f, 0.62f), Fur("Honey", 0.92f, 0.7f, 0.4f), Fur("Sky", 0.56f, 0.72f, 0.88f), Fur("Ash", 0.66f, 0.62f, 0.6f) };
            Material brown = Fur("Brown", 0.6f, 0.38f, 0.24f), cream = Fur("Cream", 1f, 0.92f, 0.78f);
            Material button = Plain("ButtonEye", new Color(0.02f, 0.018f, 0.018f), 0f, 0.88f), thread = Plain("Thread", new Color(0.12f, 0.07f, 0.06f), 0f, 0.2f);
            Material nose = Plain("ToyNose", new Color(0.05f, 0.035f, 0.035f), 0f, 0.6f);
            Material bow = Plain("ToyBow", new Color(0.62f, 0.12f, 0.14f), 0f, 0.3f), patch = Plain("ToyPatch", new Color(0.4f, 0.46f, 0.6f), 0f, 0.12f);
            Material hat = Plain("PartyHatRed", new Color(0.8f, 0.24f, 0.26f), 0f, 0.35f), hatBand = Plain("PartyHatCream", new Color(0.95f, 0.88f, 0.72f), 0f, 0.35f);

            GameObject bearDetail = null, dollDetail = null;
            int index = 0;
            foreach (Transform toy in cafe)
            {
                bool bear = toy.name == "BearMascot";
                if (!bear && toy.name != "PartyDoll") continue;

                Transform old = toy.Find("PlushDetail");
                if (old != null) Object.DestroyImmediate(old.gameObject);
                Material fur = bear ? brown : furs[index++ % furs.Length];
                foreach (Transform part in toy)
                {
                    if (!part.TryGetComponent(out MeshRenderer renderer) || !part.TryGetComponent(out MeshFilter filter)) continue;
                    switch (part.name)
                    {
                        case "Body": case "Head": case "Ear": case "Arm": case "Leg":
                            filter.sharedMesh = ball; renderer.sharedMaterial = fur; break;
                        case "Belly": case "Muzzle":
                            filter.sharedMesh = ball; renderer.sharedMaterial = cream; break;
                        case "Nose": renderer.sharedMaterial = nose; break;
                        case "Eye": case "PartyHat": renderer.enabled = false; break;
                    }
                    PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
                }

                GameObject template = bear ? bearDetail : dollDetail;
                GameObject detail;
                if (template == null)
                {
                    Transform outer = room;
                    detail = new GameObject("PlushDetail");
                    room = detail.transform;
                    Face(button, thread, cream);
                    foreach (float s in new[] { -1f, 1f })
                        Tube("Shoulder", new[] { new Vector3(s * 0.2f, 1.12f, 0f), new Vector3(s * 0.38f, 1.14f, 0.03f), new Vector3(s * 0.47f, 1.02f, 0.05f) }, 0.1f, fur);
                    if (bear) Costume(bow, patch, thread);
                    else Hat(hat, hatBand);
                    room = outer;
                    if (bear) bearDetail = detail;
                    else dollDetail = detail;
                }
                else
                {
                    detail = Object.Instantiate(template);
                    detail.name = "PlushDetail";
                }
                foreach (Transform part in detail.transform)
                    if (part.name == "Shoulder") part.GetComponent<Renderer>().sharedMaterial = fur;
                detail.transform.SetParent(toy, false);
            }
        }

        private static void Face(Material button, Material thread, Material cream)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                // Sewn-on button eyes
                Group("ButtonEye", new Vector3(s * 0.16f, 1.63f, 0.335f), Quaternion.Euler(83f, s * 20f, 0f), () =>
                {
                    Turned("Button", Vector3.zero, button, new Vector2(0.062f, 0f), new Vector2(0.066f, 0.012f), new Vector2(0.06f, 0.022f), new Vector2(0.045f, 0.018f), new Vector2(0f, 0.016f));
                    Rod(room, new Vector3(-0.02f, 0.019f, -0.02f), new Vector3(0.02f, 0.019f, 0.02f), 0.005f, cream);
                    Rod(room, new Vector3(0.02f, 0.019f, -0.02f), new Vector3(-0.02f, 0.019f, 0.02f), 0.005f, cream);
                });
                Tube("Mouth", new[] { new Vector3(0f, 1.44f, 0.425f), new Vector3(s * 0.045f, 1.4f, 0.415f), new Vector3(s * 0.1f, 1.415f, 0.385f) }, 0.007f, thread, false, 6);
            }
            Rod(room, new Vector3(0f, 1.48f, 0.43f), new Vector3(0f, 1.435f, 0.428f), 0.007f, thread);
            // Belly seam
            for (int i = 0; i < 8; i++)
            {
                float y = 0.46f + i * 0.075f, bend = (y - 0.72f) / 0.4f, z = 0.14f + 0.262f * Mathf.Sqrt(Mathf.Max(0.05f, 1f - bend * bend));
                Rod(room, new Vector3(-0.028f, y, z), new Vector3(0.028f, y + 0.012f, z), 0.005f, thread);
            }
        }

        private static void Costume(Material bow, Material patch, Material thread)
        {
            foreach (float s in new[] { -1f, 1f })
                Box("Bow", new Vector3(s * 0.1f, 1.2f, 0.36f), new Vector3(0.17f, 0.13f, 0.06f), 0.028f, bow).transform.localRotation = Quaternion.Euler(0f, s * -14f, s * 12f);
            Box("BowKnot", new Vector3(0f, 1.2f, 0.385f), new Vector3(0.06f, 0.07f, 0.06f), 0.02f, bow);
            Group("Patch", new Vector3(0.27f, 0.62f, 0.265f), Quaternion.Euler(0f, 42f, 8f), () =>
            {
                Box("Cloth", Vector3.zero, new Vector3(0.17f, 0.17f, 0.05f), 0.015f, patch);
                for (int i = 0; i < 4; i++)
                    foreach (float s in new[] { -1f, 1f })
                    {
                        float p = -0.06f + i * 0.04f;
                        Rod(room, new Vector3(p, s * 0.065f, 0.027f), new Vector3(p, s * 0.1f, 0.022f), 0.004f, thread);
                        Rod(room, new Vector3(s * 0.065f, p, 0.027f), new Vector3(s * 0.1f, p, 0.022f), 0.004f, thread);
                    }
            });
        }

        private static void Hat(Material red, Material cream)
        {
            Group("PartyHatCone", new Vector3(0.03f, 1.84f, 0f), Quaternion.Euler(4f, 0f, -9f), () =>
            {
                for (int i = 0; i < 5; i++)
                    Turned("Cone", new Vector3(0f, i * 0.085f, 0f), i % 2 == 0 ? red : cream, new Vector2(0.17f - i * 0.034f, 0f), new Vector2(0.136f - i * 0.034f, 0.085f));
                Ball(room, new Vector3(0f, 0.43f, 0f), 0.085f, cream);
            });
        }
    }
}
