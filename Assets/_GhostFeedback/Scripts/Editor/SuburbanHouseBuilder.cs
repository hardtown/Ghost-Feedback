using System.Collections.Generic;
using System.Globalization;
using GhostFeedback.Horror;
using GhostFeedback.Interaction;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    /// <summary>Builds the approved plan. Plan units are feet: x to the right, y toward the street.</summary>
    public static class SuburbanHouseBuilder
    {
        private const float Ft = 0.33f, H = 3f, DoorWidth = 1.1f;
        private const string Root = "Assets/_GhostFeedback";
        private static Transform house;
        private static readonly List<Door> doors = new List<Door>();
        private static readonly List<Light> lamps = new List<Light>();

        private static readonly Color Ivory = new Color(0.95f, 0.9f, 0.8f), White = new Color(0.95f, 0.95f, 0.93f),
            Oak = new Color(0.68f, 0.5f, 0.3f), Walnut = new Color(0.36f, 0.23f, 0.15f),
            Gray = new Color(0.35f, 0.36f, 0.38f), Blue = new Color(0.3f, 0.45f, 0.65f),
            Red = new Color(0.65f, 0.2f, 0.2f), Green = new Color(0.2f, 0.32f, 0.2f),
            Glass = new Color(0.55f, 0.75f, 0.9f), Orange = new Color(1f, 0.5f, 0.1f);

        // "x0 y0 x1 y1", then d:center = door, a:center = open archway.
        private static readonly string[] Basement =
        {
            "0 5 34 5", "0 40 34 40", "0 5 0 40", "34 5 34 40", "2 23 13 23", "2 29 13 29", "2 23 2 29",
            "0 18 22 18 a:16", "22 5 22 18", "22 15 34 15 d:31", "22 18 22 40 a:25", "13 29 13 40 a:35"
        };
        private static readonly string[] Ground =
        {
            "0 5 21 5", "21 0 33 0", "21 0 21 5", "33 0 33 5", "33 5 57 5", "0 5 0 23", "0 23 2 23",
            "2 23 2 40", "2 40 12 40", "12 40 34 40 d:16", "57 5 57 38", "34 38 57 38", "34 16 34 40",
            "2 23 13 23", "2 29 13 29", "13 23 21 23 a:17", "21 23 21 26", "12 29 12 40 d:34",
            "21 26 34 26 a:27", "21 26 21 40 a:33", "34 5 34 16 a:13", "34 10 48 10 d:36 d:41 d:46",
            "39 5 39 10", "44 5 44 10", "48 5 48 16 d:13", "34 16 57 16 d:45"
        };
        private static readonly string[] Upper =
        {
            "0 5 34 5", "0 5 0 23", "0 23 2 23", "2 23 2 29", "2 23 14 23", "2 29 12 29", "12 29 12 40",
            "12 40 34 40", "34 38 34 40", "34 38 57 38", "57 8 57 38", "34 8 57 8", "34 5 34 8",
            "14 5 14 23 d:19", "14 15 18 15", "18 5 18 21", "18 21 28 21 d:23", "28 5 28 19",
            "28 19 36 19 a:31", "34 25 34 38", "34 25 36 25", "36 19 36 25 d:22", "36 19 57 19 d:40 d:50",
            "44 8 44 19", "34 8 34 19", "22 29 34 29 d:28", "22 29 22 40"
        };

        [MenuItem("Ghost Feedback/Build Suburban House")]
        private static void Build()
        {
            var player = Object.FindAnyObjectByType<PlayerController>();
            var scares = Object.FindAnyObjectByType<HorrorEventManager>(FindObjectsInactive.Include);
            if (player == null || GameObject.Find("SuburbanHouse") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback", "Needs a Player, and runs only once.", "OK");
                return;
            }

            foreach (string folder in new[] { "Materials", "Prefabs" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + folder))
                    AssetDatabase.CreateFolder(Root, folder);

            foreach (string name in new[] { "AmericanHouse", "House", "Environment", "TestDoor" })
                SetActive(InScene(name), false);

            doors.Clear();
            lamps.Clear();
            var root = new GameObject("SuburbanHouse");
            Undo.RegisterCreatedObjectUndo(root, "Build Suburban House");
            house = root.transform;

            // Floors and ceilings (x0, y0, x1, y1)
            Slab(0, 5, 34, 40, -H, Gray);
            foreach (var r in new[] { R(0, 5, 34, 23), R(21, 0, 33, 5), R(13, 23, 34, 40), R(2, 29, 13, 40) })
                Slab(r.x, r.y, r.z, r.w, 0, Oak);
            Slab(34, 5, 57, 16, 0, White);
            Slab(34, 16, 57, 38, 0, Gray);
            foreach (var r in new[] { R(0, 5, 34, 23), R(13, 23, 34, 29), R(22, 29, 34, 40), R(34, 8, 57, 38) })
                Slab(r.x, r.y, r.z, r.w, H, Walnut);
            foreach (var r in new[] { R(21, 0, 33, 5), R(2, 29, 12, 40), R(34, 5, 57, 8) })
                Slab(r.x, r.y, r.z, r.w, H, White);
            foreach (var r in new[] { R(0, 5, 34, 29), R(12, 29, 34, 40), R(34, 8, 57, 38), R(2, 23, 13, 29) })
                Slab(r.x, r.y, r.z, r.w, H * 2, White);

            foreach (string w in Basement) Wall(w, -H, Gray);
            foreach (string w in Ground) Wall(w, 0, Ivory);
            foreach (string w in Upper) Wall(w, H, Ivory);

            Stairs(-H);
            Stairs(0);
            Box("Rail", At(13, 27.5f, H + 0.5f), new Vector3(0.1f, 1f, 3 * Ft), White);
            Box("Rail", At(17, 29, H + 0.5f), new Vector3(10 * Ft, 1f, 0.1f), White);

            Furnish();

            foreach (var p in new[] { R(10, 13, 0, 4), R(27, 19, 0, 4), R(27, 6, 0, 3), R(28, 33, 0, 3),
                R(16, 34, 0, 3), R(7, 34, 0, 2), R(41, 13, 0, 2), R(46, 28, 0, 2), R(17, 26, 0, 2),
                R(7, 12, 1, 3), R(23, 14, 1, 2), R(23, 25, 1, 2), R(28, 34, 1, 3), R(46, 28, 1, 3),
                R(50, 13, 1, 2), R(17, 30, -1, 0.7f), R(28, 9, -1, 0.5f), R(16, 43, 0, 3) })
                Lamp(At(p.x, p.y, p.z * H + 2.5f), p.w);

            // Move the existing game objects into the new house.
            var start = At(16, 56, 0.05f);
            Move(player.gameObject, start, 0);
            Move(InScene("SpawnPoint"), start, 0);
            Move(InScene("ExitZone"), At(28, 9, -H), 0);
            var ghost = InScene("ChaserGhost");
            Move(ghost, At(27, 6, 0.05f), 180);
            SetActive(ghost, true);
            var hand = InScene("WallHand");
            Move(hand, At(2, 37, 1.1f) + Vector3.right * 0.1f, 90);
            SetActive(hand, true);

            if (scares != null)
            {
                SetActive(scares.gameObject, true);
                foreach (Transform child in scares.transform)
                    if (child.name == "Cube" || child.name == "Lamp") SetActive(child.gameObject, false);
                var data = new SerializedObject(scares);
                Fill(data.FindProperty("doors"), doors.ToArray());
                Fill(data.FindProperty("lamps"), lamps.ToArray());
                data.ApplyModifiedProperties();
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        }

        private static void Furnish()
        {
            // name, x, y, floor, width, depth, height (meters), color
            Prop("Sofa", 10, 15, 0, 2.6f, 0.9f, 0.7f, Blue, true);
            Prop("CoffeeTable", 7, 12, 0, 1f, 0.7f, 0.4f, Walnut);
            Prop("Fireplace", 0.9f, 14, 0, 0.5f, 2f, 1.3f, Red);
            Prop("TV", 10, 6, 0, 1.6f, 0.3f, 1.1f, Gray);
            Prop("KitchenIsland", 27, 18, 0, 1f, 1.8f, 0.95f, White);
            Prop("LowerCabinets", 32.8f, 17, 0, 0.6f, 3.6f, 0.9f, White);
            Prop("Fridge", 32.6f, 24.5f, 0, 0.9f, 0.9f, 1.9f, Gray);
            Prop("BreakfastTable", 27, 5, 0, 1.2f, 1.2f, 0.75f, Oak);
            Prop("DiningTable", 28, 33, 0, 1.2f, 2f, 0.75f, Walnut);
            Prop("Bookshelf", 3, 33, 0, 0.4f, 1.6f, 2f, Walnut);
            Prop("ShoeCabinet", 20, 38.5f, 0, 0.4f, 0.8f, 0.8f, White);
            Prop("Washer", 55.5f, 8, 0, 0.8f, 1.4f, 0.9f, White);
            Prop("Toilet", 42.5f, 6.5f, 0, 0.45f, 0.6f, 0.45f, White, true);
            Prop("Car", 41, 28, 0, 1.9f, 4f, 1.4f, Red);
            Prop("Bed", 52, 30, 1, 2.2f, 2f, 0.6f, Red);
            Prop("Nightstand", 55.5f, 25, 1, 0.5f, 0.5f, 0.55f, Walnut);
            Prop("SingleBed", 4, 10, 1, 1.2f, 2f, 0.6f, Blue);
            Prop("SingleBed", 31, 36, 1, 1.2f, 2f, 0.6f, Blue);
            Prop("Wardrobe", 41, 9.5f, 1, 1.8f, 0.6f, 2.2f, Walnut);
            Prop("Bathtub", 54, 10, 1, 1.6f, 0.8f, 0.6f, White);
            Prop("Bathtub", 23, 10.5f, 1, 1.6f, 0.8f, 0.6f, White);
            Prop("Sink", 46, 10, 1, 0.8f, 0.5f, 0.9f, White);
            Prop("Boiler", 4, 9, -1, 1.2f, 1.2f, 2f, Red);
            Prop("Shelf", 2, 36, -1, 0.6f, 2f, 1.8f, Walnut);
            Prop("OldSofa", 30, 34, -1, 2.6f, 0.9f, 0.7f, Green, true);

            foreach (var w in new[] { R(6, 5, 0, 0), R(15, 5, 0, 0), R(27, 0, 0, 0), R(7, 40, 0, 0), R(28, 40, 0, 0),
                R(7, 5, 1, 0), R(23, 40, 1, 0), R(31, 40, 1, 0), R(46, 38, 1, 0), R(50, 8, 1, 0) })
            {
                var window = Place(WindowPrefab(), At(w.x, w.y, w.z * H + 1.55f));
                window.name = "Window";
            }

            // Porch and yard
            Box("Lawn", At(28, 51, -0.1f), new Vector3(66 * Ft, 0.19f, 26 * Ft), Green);
            foreach (var f in new[] { R(28, 64, 66, 0), R(-5, 52, 0, 24), R(61, 51, 0, 26),
                R(-1.5f, 40, 7, 0), R(59, 38, 4, 0) })
                Box("Fence", At(f.x, f.y, 0.7f),
                    new Vector3(Mathf.Max(f.z * Ft, 0.15f), 1.4f, Mathf.Max(f.w * Ft, 0.15f)), Walnut);
            Box("GarageDoor", At(45.5f, 38.4f, 1.15f), new Vector3(16 * Ft, 2.3f, 0.06f), White);
            Box("PorchRoof", At(22, 43, 2.8f), new Vector3(22 * Ft, 0.15f, 6 * Ft), Walnut);
            foreach (float x in new[] { 12f, 20f, 33f })
                Box("Post", At(x, 45.5f, 1.4f), new Vector3(0.2f, 2.8f, 0.2f), White);
            foreach (float x in new[] { 12.5f, 19.5f })
                Prop("Pumpkin", x, 47, 0, 0.45f, 0.45f, 0.4f, Orange);
        }

        private static Vector4 R(float a, float b, float c, float d) => new Vector4(a, b, c, d);
        private static Vector3 At(float x, float y, float height) => new Vector3((x - 28) * Ft, height, (22 - y) * Ft);

        private static void Slab(float x0, float y0, float x1, float y1, float top, Color color) =>
            Box("Floor", At((x0 + x1) / 2, (y0 + y1) / 2, top - 0.1f),
                new Vector3((x1 - x0) * Ft, 0.2f, (y1 - y0) * Ft), color);

        private static void Wall(string spec, float floor, Color color)
        {
            string[] part = spec.Split(' ');
            float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            Vector3 a = At(Number(part[0]), Number(part[1]), floor), b = At(Number(part[2]), Number(part[3]), floor);
            bool alongX = Mathf.Abs(a.z - b.z) < 0.01f;
            Vector3 axis = alongX ? Vector3.right : Vector3.forward;
            float from = Mathf.Min(Vector3.Dot(a, axis), Vector3.Dot(b, axis));
            float to = Mathf.Max(Vector3.Dot(a, axis), Vector3.Dot(b, axis));
            Vector3 origin = a - axis * Vector3.Dot(a, axis);

            var openings = new List<Vector2>(); // center, width (negative width = door)
            for (int i = 4; i < part.Length; i++)
            {
                float value = Number(part[i].Substring(2));
                float center = alongX ? (value - 28) * Ft : (22 - value) * Ft;
                openings.Add(new Vector2(center, part[i][0] == 'd' ? -DoorWidth : 1.8f));
            }
            openings.Sort((p, q) => p.x.CompareTo(q.x));

            foreach (Vector2 o in openings)
            {
                float width = Mathf.Abs(o.y);
                Segment(origin, axis, from, o.x - width / 2, color);
                from = o.x + width / 2;
                float top = o.y < 0 ? 2.15f : 2.4f;
                Box("Lintel", origin + axis * o.x + Vector3.up * (top + H) / 2,
                    Size(axis, width, H - top), color);
                if (o.y >= 0) continue;

                var door = Place(DoorPrefab(), origin + axis * (o.x - width / 2));
                door.transform.rotation = Quaternion.Euler(0, alongX ? 0 : -90, 0);
                doors.Add(door.GetComponent<Door>());
            }
            Segment(origin, axis, from, to, color);
        }

        private static Vector3 Size(Vector3 axis, float length, float height) =>
            axis.x > 0 ? new Vector3(length, height, 0.18f) : new Vector3(0.18f, height, length);

        private static void Segment(Vector3 origin, Vector3 axis, float from, float to, Color color)
        {
            if (to - from < 0.05f) return;
            Vector3 middle = origin + axis * ((from + to) / 2);
            Box("Wall", middle + Vector3.up * H / 2, Size(axis, to - from, H), color);
            Vector3 size = Size(axis, to - from, 0.12f) + (axis.x > 0 ? Vector3.forward : Vector3.right) * 0.04f;
            var board = Box("Baseboard", middle + Vector3.up * 0.06f, size, White);
            Object.DestroyImmediate(board.GetComponent<Collider>());
        }

        // U-shaped stair with a landing, from one floor to the next.
        private static void Stairs(float floor)
        {
            Flight(At(13, 27.5f, floor), At(5, 27.5f, floor + H / 2));
            Box("Landing", At(3.5f, 26, floor + H / 2 - 0.05f), new Vector3(3 * Ft, 0.1f, 6 * Ft), Walnut);
            Flight(At(5, 24.5f, floor + H / 2), At(13, 24.5f, floor + H));
        }

        private static void Flight(Vector3 from, Vector3 to)
        {
            var rotation = Quaternion.LookRotation(to - from);
            var ramp = Box("Ramp", (from + to) / 2 - rotation * Vector3.up * 0.05f,
                new Vector3(3 * Ft, 0.1f, Vector3.Distance(from, to)), Walnut);
            ramp.transform.rotation = rotation;
            ramp.GetComponent<Renderer>().enabled = false;

            for (int i = 0; i < 9; i++)
            {
                var step = Box("Step", Vector3.Lerp(from, to, (i + 0.5f) / 9f) + Vector3.down * 0.08f,
                    new Vector3(8 * Ft / 9, 0.16f, 3 * Ft), Walnut);
                Object.DestroyImmediate(step.GetComponent<Collider>());
            }
        }

        private static Material Mat(Color color)
        {
            string path = $"{Root}/Materials/M_{ColorUtility.ToHtmlStringRGB(color)}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
                AssetDatabase.CreateAsset(material, path);
            }
            return material;
        }

        private static GameObject Cube(string name, Transform parent, Vector3 position, Vector3 size, Color color)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = position;
            cube.transform.localScale = size;
            cube.GetComponent<Renderer>().sharedMaterial = Mat(color);
            return cube;
        }

        private static GameObject Box(string name, Vector3 position, Vector3 size, Color color) =>
            Cube(name, house, position, size, color);

        // Creates the prefab once and keeps any later edits to it.
        private static GameObject Prefab(string name, System.Action<Transform> make)
        {
            string path = $"{Root}/Prefabs/{name}.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null) return prefab;

            var temp = new GameObject(name);
            make(temp.transform);
            prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
            Object.DestroyImmediate(temp);
            return prefab;
        }

        private static GameObject Place(GameObject prefab, Vector3 position)
        {
            var item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, house);
            item.transform.position = position;
            return item;
        }

        private static void Prop(string name, float x, float y, int floor, float width, float depth,
            float height, Color color, bool back = false)
        {
            var prefab = Prefab(name, t =>
            {
                Cube("Body", t, Vector3.up * height / 2, new Vector3(width, height, depth), color);
                if (back)
                    Cube("Back", t, new Vector3(0, height, -depth / 2 + 0.1f),
                        new Vector3(width, height, 0.2f), color);
            });
            Place(prefab, At(x, y, floor * H));
        }

        private static GameObject DoorPrefab() => Prefab("PanelDoor", t =>
        {
            t.gameObject.AddComponent<Door>();
            Cube("Panel", t, new Vector3(DoorWidth / 2, 1.07f, 0), new Vector3(DoorWidth, 2.14f, 0.07f), White);
            foreach (float height in new[] { 0.6f, 1.55f })
            {
                var inset = Cube("Inset", t, new Vector3(DoorWidth / 2, height, 0),
                    new Vector3(0.75f, 0.7f, 0.09f), Ivory);
                Object.DestroyImmediate(inset.GetComponent<Collider>());
            }
        });

        // Sits on top of an exterior wall and shows on both sides.
        private static GameObject WindowPrefab() => Prefab("SashWindow", t =>
        {
            Cube("Glass", t, Vector3.zero, new Vector3(1.6f, 1.2f, 0.22f), Glass);
            Cube("FrameH", t, Vector3.zero, new Vector3(1.7f, 0.08f, 0.24f), White);
            Cube("FrameV", t, Vector3.zero, new Vector3(0.08f, 1.3f, 0.24f), White);
        });

        private static void Lamp(Vector3 position, float intensity)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(house, false);
            lamp.transform.position = position;
            lamp.type = LightType.Point;
            lamp.range = 5.5f;
            lamp.intensity = intensity;
            lamp.color = new Color(1f, 0.83f, 0.6f);
            lamps.Add(lamp);
        }

        private static GameObject InScene(string name)
        {
            foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.name == name) return root;
            return null;
        }

        private static void SetActive(GameObject item, bool value)
        {
            if (item == null) return;
            Undo.RecordObject(item, "Build Suburban House");
            item.SetActive(value);
        }

        private static void Move(GameObject item, Vector3 position, float yaw)
        {
            if (item == null) return;
            Undo.RecordObject(item.transform, "Build Suburban House");
            item.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
        }

        private static void Fill(SerializedProperty list, Object[] items)
        {
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
