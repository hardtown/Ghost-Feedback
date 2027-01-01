using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace GhostFeedback.EditorTools
{
    /// <summary>Shared materials, meshes and small parts for dressing the cafe. Set room and prefix first.</summary>
    internal static class CafeKit
    {
        internal const string Root = "Assets/_GhostFeedback";
        internal static Transform room;
        internal static string prefix = "Cafe_";

        // ---- Small parts ----

        // Covers a plain door panel. The skin swings with the door and has no collider.
        internal static void SkinDoor(Transform door, Material paint, Material glass, Material metal)
        {
            Transform old = door.Find("DoorSkin");
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            Transform knob = door.Find("Knob");
            if (knob != null) Hide(knob);
            var skin = new GameObject("DoorSkin");
            Undo.RegisterCreatedObjectUndo(skin, "Realistic Party Room");
            skin.transform.SetParent(door, false);

            void Part(string name, Vector3 centre, Vector3 size, float radius, Material material) =>
                Show(name, RoundedBox(size, radius, centre), centre, material, skin.transform);

            Part("Slab", new Vector3(0.55f, 1.07f, 0f), new Vector3(1.095f, 2.145f, 0.076f), 0.006f, paint);
            Part("KickPlate", new Vector3(0.55f, 0.15f, 0f), new Vector3(1f, 0.24f, 0.084f), 0.003f, metal);
            Part("Window", new Vector3(0.55f, 1.55f, 0f), new Vector3(0.26f, 0.62f, 0.082f), 0.003f, glass);
            foreach (float s in new[] { -1f, 1f })
            {
                Part("WindowTrim", new Vector3(0.55f + s * 0.145f, 1.55f, 0f), new Vector3(0.035f, 0.69f, 0.096f), 0.006f, paint);
                Part("WindowTrim", new Vector3(0.55f, 1.55f + s * 0.328f, 0f), new Vector3(0.26f, 0.035f, 0.096f), 0.006f, paint);
                Part("HandlePlate", new Vector3(0.98f, 1f, s * 0.042f), new Vector3(0.05f, 0.2f, 0.01f), 0.004f, metal);
                Part("Handle", new Vector3(0.93f, 1.03f, s * 0.085f), new Vector3(0.13f, 0.02f, 0.02f), 0.009f, metal);
                Part("HandleNeck", new Vector3(0.98f, 1.03f, s * 0.065f), new Vector3(0.022f, 0.022f, 0.05f), 0.006f, metal);
            }
        }

        internal static void Hide(Transform item)
        {
            if (!item.TryGetComponent(out Renderer renderer)) return;
            Undo.RecordObject(renderer, "Dress Cafe");
            renderer.enabled = false;
        }

        // Material that shows its own brightness, for lamps, screens and neon.
        internal static Material Glow(string name, Color color, float strength, Texture2D picture = null)
        {
            string path = $"{Root}/Materials/{prefix}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(material, path);
            }
            Color bright = color * strength;
            bright.a = 1f;
            material.SetColor("_BaseColor", bright);
            material.SetTexture("_BaseMap", picture);
            EditorUtility.SetDirty(material);
            return material;
        }

        // A flat picture that faces the given direction, with a thin backing board.
        internal static GameObject Picture(string folder, string picture, Vector3 position, Vector3 facing,
            float width, float height, float glow = 0f, Material frame = null)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{folder}/{picture}.png");
            Material material = glow > 0f ? Glow("Pic" + picture, Color.white, glow, texture) : Plain("Pic" + picture, Color.white, 0f, 0.3f);
            material.SetTexture("_BaseMap", texture);

            float w = width / 2f, h = height / 2f;
            var mesh = new Mesh { name = "Picture" };
            mesh.vertices = new[] { new Vector3(-w, -h), new Vector3(w, -h), new Vector3(w, h), new Vector3(-w, h) };
            mesh.uv = new[] { new Vector2(1, 0), new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1) };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();

            var holder = new GameObject(picture);
            holder.transform.SetParent(room, false);
            Show("Face", mesh, new Vector3(0f, 0f, 0.012f), material, holder.transform);
            if (frame != null)
                Show("Board", RoundedBox(new Vector3(width + 0.05f, height + 0.05f, 0.022f), 0.006f, Vector3.zero),
                    Vector3.zero, frame, holder.transform);
            holder.transform.SetPositionAndRotation(position, Quaternion.LookRotation(facing));
            return holder;
        }

        // Invisible box that stops the player.
        internal static void Solid(string name, Vector3 centre, Vector3 size)
        {
            var box = new GameObject(name);
            box.transform.SetParent(room, false);
            box.transform.position = centre;
            box.AddComponent<BoxCollider>().size = size;
        }

        internal static Light Glimmer(string name, Vector3 position, Color color, float intensity, float range)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(room, false);
            light.transform.position = position;
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            return light;
        }

        internal static void Rod(Transform parent, Vector3 from, Vector3 to, float radius, Material material)
        {
            var rod = Turned("Rod", Vector3.zero, material, parent, new Vector2(radius, 0f), new Vector2(radius, Vector3.Distance(from, to)));
            rod.transform.localPosition = from;
            rod.transform.localRotation = Quaternion.FromToRotation(Vector3.up, to - from);
        }

        internal static void Ball(Transform parent, Vector3 position, float diameter, Material material)
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(ball.GetComponent<Collider>());
            ball.name = "Ball";
            ball.transform.SetParent(parent, false);
            ball.transform.localPosition = position;
            ball.transform.localScale = Vector3.one * diameter;
            ball.GetComponent<Renderer>().sharedMaterial = material;
        }

        // Letters bent from glowing tube. x grows to the reader's right.
        internal static Transform Neon(string text, Vector3 centre, Vector3 facing, float height, params Material[] colors)
        {
            var strokes = new Dictionary<char, string>
            {
                ['K'] = "0,0 0,1.6|1,1.6 0,.75 1,0", ['I'] = ".5,0 .5,1.6", ['D'] = "0,0 0,1.6 .5,1.6 .9,1.3 1,.8 .9,.3 .5,0 0,0",
                ['S'] = "1,1.35 .75,1.6 .25,1.6 0,1.35 0,1.05 .25,.85 .75,.75 1,.5 1,.25 .75,0 .25,0 0,.25",
                ['C'] = "1,1.35 .7,1.6 .3,1.6 0,1.2 0,.4 .3,0 .7,0 1,.25", ['A'] = "0,0 .5,1.6 1,0|.2,.6 .8,.6",
                ['F'] = "1,1.6 0,1.6 0,0|0,.85 .8,.85", ['E'] = "1,1.6 0,1.6 0,0 1,0|0,.85 .8,.85",
                ['P'] = "0,0 0,1.6 .7,1.6 1,1.35 1,1 .7,.75 0,.75", ['L'] = "0,1.6 0,0 1,0", ['Y'] = "0,1.6 .5,.8 1,1.6|.5,.8 .5,0"
            };
            var sign = new GameObject("Neon_" + text.Replace(" ", "")).transform;
            sign.SetParent(room, false);
            float unit = height / 1.6f, step = 1.45f, start = -(text.Length * step - 0.45f) / 2f;
            for (int i = 0; i < text.Length; i++)
            {
                if (!strokes.ContainsKey(text[i])) continue;
                Material material = colors[i % colors.Length];
                foreach (string stroke in strokes[text[i]].Split('|'))
                {
                    Vector3? last = null;
                    foreach (string pair in stroke.Split(' '))
                    {
                        string[] xy = pair.Split(',');
                        float x = float.Parse(xy[0], System.Globalization.CultureInfo.InvariantCulture) + start + i * step;
                        float y = float.Parse(xy[1], System.Globalization.CultureInfo.InvariantCulture) - 0.8f;
                        var point = new Vector3(-x * unit, y * unit, 0f);
                        Ball(sign, point, height * 0.075f, material);
                        if (last != null) Rod(sign, last.Value, point, height * 0.0375f, material);
                        last = point;
                    }
                }
            }
            sign.SetPositionAndRotation(centre, Quaternion.LookRotation(facing));
            return sign;
        }

        internal static void Plant(Vector3 position, float height, Material pot, Material soil, Material leaf, int seed)
        {
            Turned("Pot", position, pot, new Vector2(0.14f, 0f), new Vector2(0.2f, 0.34f), new Vector2(0.215f, 0.36f),
                new Vector2(0.215f, 0.4f), new Vector2(0.18f, 0.4f), new Vector2(0.18f, 0.35f));
            Turned("Soil", position + Vector3.up * 0.35f, soil, new Vector2(0.182f, 0f), new Vector2(0f, 0.01f));
            var random = new System.Random(seed);
            for (int i = 0; i < 18; i++)
            {
                float reach = height * (0.55f + 0.45f * (float)random.NextDouble());
                var blade = Show("Leaf", Leaf(reach, 0.05f + 0.03f * (float)random.NextDouble(), 0.35f + 0.6f * (float)random.NextDouble()),
                    position + Vector3.up * 0.34f, leaf, room);
                blade.transform.rotation = Quaternion.Euler(0f, i * 137.5f, 0f);
            }
            Solid("PlantCollider", position + Vector3.up * 0.4f, new Vector3(0.42f, 0.8f, 0.42f));
        }

        // A long blade that rises and then bends outward along +Z. Seen from both sides.
        private static Mesh Leaf(float length, float width, float bend)
        {
            const int rows = 7;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            for (int side = 0; side < 2; side++)
            {
                Vector3 point = Vector3.zero;
                int first = vertices.Count;
                for (int r = 0; r <= rows; r++)
                {
                    float t = (float)r / rows, angle = (0.12f + t * t * 1.5f) * bend * 1.3f;
                    var forward = new Vector3(0f, Mathf.Cos(angle), Mathf.Sin(angle));
                    if (r > 0) point += forward * length / rows;
                    float half = width * Mathf.Sin(Mathf.Lerp(0.35f, Mathf.PI, t));
                    Vector3 normal = new Vector3(0f, forward.z, -forward.y) * (side == 0 ? 1f : -1f);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        vertices.Add(point + Vector3.right * s * half);
                        normals.Add(normal);
                        uvs.Add(new Vector2(s * 0.5f + 0.5f, t));
                    }
                    if (r == rows) continue;
                    int a = first + r * 2;
                    triangles.AddRange(side == 0 ? new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 } : new[] { a, a + 1, a + 2, a + 1, a + 3, a + 2 });
                }
            }
            return Finish("Leaf", vertices, normals, uvs, triangles);
        }

        // ---- Materials ----

        internal static string FindFolder(string folder, string texture)
        {
            foreach (string guid in AssetDatabase.FindAssets(texture + " t:Texture2D", new[] { Root }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains(folder)) return path.Substring(0, path.LastIndexOf('/'));
            }
            return null;
        }

        internal static void ImportTextures(string folder)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                bool normal = path.Contains("_Normal"), mask = path.Contains("_Mask");
                var type = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                if (importer.textureType == type && importer.sRGBTexture == (!normal && !mask) && importer.anisoLevel == 8) continue;

                importer.textureType = type;
                importer.sRGBTexture = !normal && !mask;
                importer.anisoLevel = 8;
                importer.SaveAndReimport();
            }
        }

        internal static Material Plain(string name, Color color, float metallic, float smoothness)
        {
            string path = $"{Root}/Materials/{prefix}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }

        // size: how many meters one copy of the texture covers.
        internal static Material Mat(string name, string folder, string texture, Color tint, float size, float smoothness = 1f)
        {
            Texture2D Load(string map) => AssetDatabase.LoadAssetAtPath<Texture2D>($"{folder}/{texture}_{map}.png");
            Material material = Plain(name, tint, 0f, smoothness);
            material.SetTexture("_BaseMap", Load("Color"));
            material.SetTextureScale("_BaseMap", Vector2.one / size);
            Texture2D normal = Load("Normal"), mask = Load("Mask");
            if (normal == null || mask == null) return material;
            material.SetTexture("_BumpMap", normal);
            material.EnableKeyword("_NORMALMAP");
            material.SetTexture("_MetallicGlossMap", mask);
            material.EnableKeyword("_METALLICSPECGLOSSMAP");
            material.SetTexture("_OcclusionMap", mask);
            material.EnableKeyword("_OCCLUSIONMAP");
            return material;
        }

        // ---- Meshes, with UVs in meters ----

        internal static GameObject Show(string name, Mesh mesh, Vector3 position, Material material, Transform parent)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.AddComponent<MeshFilter>().sharedMesh = mesh;
            item.AddComponent<MeshRenderer>().sharedMaterial = material;
            return item;
        }

        internal static GameObject Box(string name, Vector3 position, Vector3 size, float radius, Material material) =>
            Show(name, RoundedBox(size, radius, position), position, material, room);

        internal static GameObject Turned(string name, Vector3 position, Material material, params Vector2[] profile) =>
            Turned(name, position, material, room, profile);

        internal static GameObject Turned(string name, Vector3 position, Material material, Transform parent,
            params Vector2[] profile) => Show(name, Lathe(profile), position, material, parent);

        // uvOrigin keeps the texture continuous across neighbouring pieces.
        internal static Mesh RoundedBox(Vector3 size, float radius, Vector3 uvOrigin)
        {
            int bevel = radius < 0.01f ? 1 : radius < 0.03f ? 2 : 3;
            Vector3 half = size / 2f, core = half - Vector3.one * radius;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();

            List<float> Steps(float h)
            {
                var steps = new List<float>();
                if (radius <= 0f) return new List<float> { -h, h };
                for (int i = 0; i <= bevel; i++) steps.Add(-h + radius * i / bevel);
                for (int i = bevel; i >= 0; i--) steps.Add(h - radius * i / bevel);
                return steps;
            }

            for (int axis = 0; axis < 3; axis++)
            {
                int ua = axis == 0 ? 2 : 0, va = axis == 1 ? 2 : 1;
                List<float> us = Steps(half[ua]), vs = Steps(half[va]);
                foreach (float sign in new[] { -1f, 1f })
                {
                    Vector3 face = Vector3.zero, eu = Vector3.zero, ev = Vector3.zero;
                    face[axis] = sign;
                    eu[ua] = 1f;
                    ev[va] = 1f;
                    bool flip = Vector3.Dot(Vector3.Cross(eu, ev), face) < 0f;
                    int first = vertices.Count;

                    foreach (float u in us)
                        foreach (float v in vs)
                        {
                            Vector3 point = Vector3.zero;
                            point[axis] = sign * half[axis];
                            point[ua] = u;
                            point[va] = v;
                            Vector3 normal = face;
                            if (radius > 0f)
                            {
                                var inner = new Vector3(Mathf.Clamp(point.x, -core.x, core.x),
                                    Mathf.Clamp(point.y, -core.y, core.y), Mathf.Clamp(point.z, -core.z, core.z));
                                normal = (point - inner).normalized;
                                point = inner + normal * radius;
                            }
                            vertices.Add(point);
                            normals.Add(normal);
                            uvs.Add(new Vector2(u + uvOrigin[ua], v + uvOrigin[va]));
                        }

                    for (int i = 0; i < us.Count - 1; i++)
                        for (int j = 0; j < vs.Count - 1; j++)
                        {
                            int a = first + i * vs.Count + j, b = a + vs.Count, c = b + 1, d = a + 1;
                            triangles.AddRange(flip ? new[] { a, c, b, a, d, c } : new[] { a, b, c, a, c, d });
                        }
                }
            }
            return Finish("RoundedBox", vertices, normals, uvs, triangles);
        }

        // Hanging cloth around a table top, with folds that grow toward the hem. Seen from both sides.
        internal static Mesh Drape(float halfX, float halfZ, float drop)
        {
            const int rows = 8;
            const float corner = 0.05f;
            var points = new List<Vector2>();
            var outward = new List<Vector2>();

            // Walk around a rounded rectangle.
            void Edge(Vector2 a, Vector2 b, Vector2 normal)
            {
                int count = Mathf.CeilToInt(Vector2.Distance(a, b) / 0.025f);
                for (int i = 0; i < count; i++) { points.Add(Vector2.Lerp(a, b, (float)i / count)); outward.Add(normal); }
            }
            void Corner(Vector2 centre, float startDegrees)
            {
                for (int i = 0; i < 8; i++)
                {
                    float angle = (startDegrees + i * 90f / 8f) * Mathf.Deg2Rad;
                    var normal = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    points.Add(centre + normal * corner);
                    outward.Add(normal);
                }
            }
            float ix = halfX - corner, iz = halfZ - corner;
            Edge(new Vector2(halfX, -iz), new Vector2(halfX, iz), Vector2.right);
            Corner(new Vector2(ix, iz), 0f);
            Edge(new Vector2(ix, halfZ), new Vector2(-ix, halfZ), Vector2.up);
            Corner(new Vector2(-ix, iz), 90f);
            Edge(new Vector2(-halfX, iz), new Vector2(-halfX, -iz), Vector2.left);
            Corner(new Vector2(-ix, -iz), 180f);
            Edge(new Vector2(-ix, -halfZ), new Vector2(ix, -halfZ), Vector2.down);
            Corner(new Vector2(ix, -iz), 270f);

            int around = points.Count;
            var vertices = new List<Vector3>();
            var uvs = new List<Vector2>();
            float length = 0f;
            for (int i = 0; i <= around; i++)
            {
                int k = i % around;
                if (i > 0) length += Vector2.Distance(points[k], points[i - 1]);
                float turn = i * Mathf.PI * 2f / around;
                float fold = Mathf.Sin(turn * 31f) * 0.6f + Mathf.Sin(turn * 47f + 1.3f) * 0.4f;
                for (int r = 0; r <= rows; r++)
                {
                    float t = (float)r / rows;
                    Vector2 p = points[k] + outward[k] * (0.004f + t * 0.02f + t * t * fold * 0.02f);
                    vertices.Add(new Vector3(p.x, -drop * t, p.y));
                    uvs.Add(new Vector2(length, -drop * t));
                }
            }

            var front = new List<int>();
            for (int i = 0; i < around; i++)
                for (int r = 0; r < rows; r++)
                {
                    int a = i * (rows + 1) + r, b = a + 1, c = a + rows + 1, d = c + 1;
                    front.AddRange(new[] { a, c, b, b, c, d });
                }
            var mesh = new Mesh { name = "Drape" };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(front, 0);
            mesh.RecalculateNormals();

            // Add the inside as a mirrored copy.
            var normals = new List<Vector3>(mesh.normals);
            int total = vertices.Count;
            for (int i = 0; i < total; i++)
            {
                vertices.Add(vertices[i]);
                uvs.Add(uvs[i]);
                normals.Add(-normals[i]);
            }
            int indices = front.Count;
            for (int i = 0; i < indices; i += 3)
                front.AddRange(new[] { front[i] + total, front[i + 2] + total, front[i + 1] + total });
            return Finish("Drape", vertices, normals, uvs, front);
        }

        // Spins a (radius, height) outline around Y. The outline runs from bottom to top on the outside.
        internal static Mesh Lathe(Vector2[] profile)
        {
            const int sides = 24;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();

            Vector2 Normal(int from)
            {
                Vector2 step = profile[from + 1] - profile[from];
                return new Vector2(step.y, -step.x).normalized;
            }

            for (int i = 0; i < profile.Length - 1; i++)
            {
                Vector2 own = Normal(i);
                int first = vertices.Count;
                for (int end = 0; end < 2; end++)
                {
                    // Smooth gentle bends and keep hard corners crisp.
                    int other = end == 0 ? i - 1 : i + 1;
                    Vector2 normal = own;
                    if (other >= 0 && other < profile.Length - 1 && Vector2.Dot(own, Normal(other)) > 0.6f)
                        normal = (own + Normal(other)).normalized;

                    Vector2 point = profile[i + end];
                    for (int s = 0; s <= sides; s++)
                    {
                        float angle = s * Mathf.PI * 2f / sides, cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
                        vertices.Add(new Vector3(cos * point.x, point.y, sin * point.x));
                        normals.Add(new Vector3(cos * normal.x, normal.y, sin * normal.x));
                        uvs.Add(new Vector2((float)s / sides, point.y));
                    }
                }
                for (int s = 0; s < sides; s++)
                {
                    int a = first + s, b = a + sides + 1;
                    triangles.AddRange(new[] { a, b, b + 1, a, b + 1, a + 1 });
                }
            }
            return Finish("Turned", vertices, normals, uvs, triangles);
        }

        internal static Mesh Finish(string name, List<Vector3> vertices, List<Vector3> normals, List<Vector2> uvs, List<int> triangles)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
