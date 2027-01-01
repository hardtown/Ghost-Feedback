using System.Collections.Generic;
using System.Globalization;
using GhostFeedback.Feedback;
using GhostFeedback.Horror;
using GhostFeedback.Interaction;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GhostFeedback.EditorTools
{
    /// <summary>Two floor roadside motel in meters. North (+Z) is the room row.</summary>
    public static class MotelBuilder
    {
        private const float H = 3f, DoorWidth = 1.1f;
        private const string Root = "Assets/_GhostFeedback";
        private static Transform motel;
        private static readonly List<Door> doors = new List<Door>();
        private static readonly List<Light> lamps = new List<Light>();

        private static readonly Color Plaster = new Color(0.72f, 0.66f, 0.55f), Brick = new Color(0.36f, 0.2f, 0.16f),
            Concrete = new Color(0.42f, 0.42f, 0.41f), Asphalt = new Color(0.13f, 0.13f, 0.14f),
            Carpet = new Color(0.3f, 0.13f, 0.12f), Wood = new Color(0.33f, 0.21f, 0.13f),
            White = new Color(0.82f, 0.81f, 0.76f), Metal = new Color(0.25f, 0.26f, 0.28f),
            Teal = new Color(0.13f, 0.35f, 0.36f), Glass = new Color(0.2f, 0.28f, 0.34f),
            Neon = new Color(1f, 0.15f, 0.25f);

        // "x0 z0 x1 z1", then d:center = door, a:center = open passage.
        private static readonly string[] Basement =
        {
            "-12 -14 0 -14", "-12 -3 0 -3", "-12 -14 -12 -3", "0 -14 0 -3",
            "-6 -14 -6 -3 d:-11", "-6 -8 0 -8 a:-3", "-10.8 -8.9 -10.8 -3"
        };
        private static readonly string[] RoomRow =
        {
            "-12 8 8 8 d:-8.9 d:-4.9 d:-0.9 d:3.1 d:7.1", "-12 14 8 14",
            "-12 8 -12 14", "-8 8 -8 14", "-4 8 -4 14", "0 8 0 14", "4 8 4 14", "8 8 8 14",
            "11 8 11 12.1", "8 12.1 11 12.1"
        };
        private static readonly string[] GroundOnly =
        {
            "11 -3 11 8 d:-0.5 d:4", "16 -3 16 8", "11 8 16 8", "11 2 16 2", "11 -3 16 -3",
            "-12 -9 -5 -9", "-12 -3 -5 -3", "-12 -9 -12 -3", "-5 -9 -5 -3 d:-5", "-9 -9 -9 -3 d:-4"
        };

        [MenuItem("Ghost Feedback/Build Motel")]
        private static void Build()
        {
            var player = Object.FindAnyObjectByType<PlayerController>();
            var feedback = Object.FindAnyObjectByType<FeedbackManager>();
            var scares = Object.FindAnyObjectByType<HorrorEventManager>(FindObjectsInactive.Include);
            if (player == null || feedback == null || InScene("Motel") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs a Player and the feedback system, and runs only once.", "OK");
                return;
            }

            foreach (string folder in new[] { "Materials", "Prefabs" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + folder)) AssetDatabase.CreateFolder(Root, folder);
            foreach (string old in new[] { "SuburbanHouse", "AmericanHouse", "House", "Environment", "TestDoor" })
                SetActive(InScene(old), false);

            doors.Clear();
            lamps.Clear();
            var root = new GameObject("Motel");
            Undo.RegisterCreatedObjectUndo(root, "Build Motel");
            motel = root.transform;

            // Lot, with an opening for the basement stairs
            Slab(-12.1f, -18.1f, -11.95f, 8, 0, Asphalt);
            Slab(-11.95f, -18.1f, -10.75f, -8.9f, 0, Asphalt);
            Slab(-11.95f, -4.4f, -10.75f, 8, 0, Asphalt);
            Slab(-10.75f, -18.1f, 16.1f, 8, 0, Asphalt);
            Slab(-12, 8, 11, 14, 0, Carpet);
            Slab(-12, -14, 0, -3, -H, Concrete);
            Slab(-12, 6, 8, 14, H, Concrete);
            Slab(8, 6, 11, 8, H, Concrete);
            Slab(-12.2f, 5.5f, 11.2f, 14.2f, H * 2, Metal);
            Slab(11, -3, 16.1f, 8, H, Metal);
            Slab(-12.1f, -9.1f, -4.9f, -2.9f, H, Metal);
            Visual("Walkway", new Vector3(-0.5f, 0.01f, 7), new Vector3(23, 0.02f, 2), Concrete);
            Visual("OfficeFloor", new Vector3(-7.85f, 0.01f, -6), new Vector3(5.7f, 0.02f, 6), Wood);
            Visual("UtilityFloor", new Vector3(13.5f, 0.01f, 2.5f), new Vector3(5, 0.02f, 11), White);

            foreach (string w in Basement) Wall(w, -H, Concrete);
            foreach (string w in GroundOnly) Wall(w, 0, Plaster);
            for (int f = 0; f < 2; f++) foreach (string w in RoomRow) Wall(w, f * H, Plaster);

            // The yard wall joins the buildings, so there is no way out.
            Yard(2, -18, 28.2f, 0.25f);
            Yard(-12, -13.5f, 0.25f, 9);
            Yard(-12, 2.5f, 0.25f, 11);
            Yard(16, -10.5f, 0.25f, 15);
            for (int i = 0; i < 13; i++)
                Visual("GateBar", new Vector3(-1 + i * 0.5f, 1.3f, -17.8f), new Vector3(0.06f, 2.6f, 0.06f), Metal);
            foreach (float y in new[] { 0.3f, 1.4f, 2.5f })
                Visual("GateRail", new Vector3(2, y, -17.8f), new Vector3(6.2f, 0.08f, 0.08f), Metal);

            // Outdoor stairs with a landing, and the basement stairs
            Flight(new Vector3(8.75f, 0, 8), new Vector3(8.75f, 1.5f, 10.6f), 1.4f);
            Box("Landing", new Vector3(9.5f, 1.45f, 11.35f), new Vector3(3, 0.1f, 1.5f), Concrete);
            Flight(new Vector3(10.25f, 1.5f, 10.6f), new Vector3(10.25f, 3, 8), 1.4f);
            Box("StairDivider", new Vector3(9.5f, 2, 9.3f), new Vector3(0.1f, 4, 2.6f), Plaster);
            Flight(new Vector3(-11.35f, 0, -4.4f), new Vector3(-11.35f, -H, -8.9f), 1.2f);

            Rail(new Vector3(-12, H, 6), new Vector3(11, H, 6));
            Rail(new Vector3(-12, H, 6), new Vector3(-12, H, 8));
            Rail(new Vector3(11, H, 6), new Vector3(11, H, 8));
            Rail(new Vector3(8, H, 8), new Vector3(9.5f, H, 8));
            Rail(new Vector3(-10.75f, 0, -8.9f), new Vector3(-10.75f, 0, -4.4f));
            for (int i = 0; i < 6; i++)
                Box("Post", new Vector3(-11.8f + i * 4, 3, 6), new Vector3(0.14f, 6, 0.14f), White);

            // Ten copies of one room prefab
            var walkway = new List<Light>();
            for (int f = 0; f < 2; f++)
                for (int i = 0; i < 5; i++)
                {
                    float x = -10 + i * 4, y = f * H;
                    Place(RoomPrefab(), new Vector3(x, y, 11)).name = $"Room_{f + 1}0{i + 1}";
                    Place(WindowPrefab(), new Vector3(x - 0.7f, y + 1.5f, 8));
                    Letters($"{f + 1}0{i + 1}", new Vector3(x + 1.1f, y + 2.45f, 7.87f), 0.04f, 0, White, false);
                    Lamp(new Vector3(x, y + 2.5f, 10.3f), 2.2f, 4.5f, true);
                    if (i % 2 == 0) walkway.Add(Lamp(new Vector3(x + 1, y + 2.5f, 7), 2, 5, false));
                }

            Furnish();
            GameObject[] sign = Letters("MOTEL", new Vector3(11, 5, -14), 0.28f, 180, Neon, true);
            Box("SignPole", new Vector3(11, 2.1f, -14.3f), new Vector3(0.25f, 4.2f, 0.25f), Metal);
            Visual("SignBoard", new Vector3(11, 5, -14.3f), new Vector3(6.2f, 2.1f, 0.2f), Metal);
            Lamp(new Vector3(11, 4.6f, -13), 4, 9, false).color = Neon;

            var failure = new SerializedObject(root.AddComponent<MotelLightFailure>());
            failure.FindProperty("feedback").objectReferenceValue = feedback;
            Fill(failure.FindProperty("walkwayLamps"), walkway.ToArray());
            Fill(failure.FindProperty("signLetters"), sign);
            failure.ApplyModifiedProperties();

            Night(player);

            var start = new Vector3(-6, 0.05f, -7);
            Move(player.gameObject, start, 0);
            Move(InScene("SpawnPoint"), start, 0);
            Move(InScene("ExitZone"), new Vector3(6.75f, H, 10.6f), 0);
            var ghost = InScene("ChaserGhost");
            Move(ghost, new Vector3(9, 0.05f, 4), 200);
            SetActive(ghost, true);
            var hand = InScene("WallHand");
            Move(hand, new Vector3(-11.9f, 1.1f, 8.8f), 90);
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
            EditorSceneManager.MarkSceneDirty(root.scene);
        }

        private static void Furnish()
        {
            // Office
            Box("Counter", new Vector3(-7.6f, 0.55f, -7), new Vector3(0.6f, 1.1f, 3.6f), Wood);
            Box("KeyRack", new Vector3(-8.85f, 1.6f, -7), new Vector3(0.08f, 0.9f, 1.6f), Wood);
            Box("WaitingSofa", new Vector3(-6.4f, 0.35f, -3.6f), new Vector3(1.6f, 0.7f, 0.7f), Teal);
            Lamp(new Vector3(-7, 2.5f, -6), 2.5f, 6, true);
            Lamp(new Vector3(-10, 2.5f, -4), 1, 4, true);
            // Laundry and ice room
            for (int i = 0; i < 4; i++)
                Box("Washer", new Vector3(15.5f, 0.5f, 3 + i), new Vector3(0.75f, 1, 0.8f), White);
            Box("FoldingTable", new Vector3(13, 0.4f, 7.4f), new Vector3(2, 0.8f, 0.7f), Metal);
            Box("IceMachine", new Vector3(15.4f, 0.9f, 0.5f), new Vector3(0.9f, 1.8f, 1.1f), White);
            Box("VendingMachine", new Vector3(15.4f, 0.95f, -1.5f), new Vector3(0.9f, 1.9f, 1), Teal);
            Lamp(new Vector3(13.5f, 2.5f, 5), 2, 5.5f, true);
            Lamp(new Vector3(13.5f, 2.5f, -0.5f), 2, 5, true);
            // Basement
            Box("Boiler", new Vector3(-7, -2, -4.5f), new Vector3(1.4f, 2, 1.6f), Brick);
            Box("CCTVDesk", new Vector3(-1, -2.6f, -11), new Vector3(0.8f, 0.8f, 2.4f), Metal);
            for (int i = 0; i < 3; i++)
                Box("Monitor", new Vector3(-0.8f, -1.95f, -11.7f + i * 0.7f), new Vector3(0.3f, 0.45f, 0.55f), Glass);
            Box("StorageShelf", new Vector3(-0.5f, -2, -5.5f), new Vector3(0.6f, 2, 3), Wood);
            Lamp(new Vector3(-9, -0.6f, -11), 0.8f, 5, true);
            Lamp(new Vector3(-3, -0.6f, -11), 0.6f, 4.5f, true);
            // Dry pool behind a curb, and parked cars
            Visual("PoolTiles", new Vector3(1.5f, 0.01f, -1.5f), new Vector3(7, 0.02f, 5), Teal);
            foreach (float z in new[] { -4f, 1f })
                Box("PoolCurb", new Vector3(1.5f, 0.25f, z), new Vector3(7.3f, 0.5f, 0.3f), Concrete);
            foreach (float x in new[] { -2f, 5f })
                Box("PoolCurb", new Vector3(x, 0.25f, -1.5f), new Vector3(0.3f, 0.5f, 5), Concrete);
            foreach (float x in new[] { -1f, 5f }) Place(CarPrefab(), new Vector3(x, 0, -12));
        }

        private static void Night(PlayerController player)
        {
            var sun = InScene("Directional Light");
            if (sun != null && sun.TryGetComponent(out Light light))
            {
                Undo.RecordObject(light, "Build Motel");
                light.intensity = 0.12f;
                light.color = new Color(0.5f, 0.6f, 1);
            }
            var sky = new Color(0.02f, 0.025f, 0.05f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.09f, 0.1f, 0.14f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.018f;
            RenderSettings.fogColor = sky;
            var camera = player.GetComponentInChildren<Camera>();
            Undo.RecordObject(camera, "Build Motel");
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = sky;
        }

        // ---- Prefabs: made once, later edits are kept ----

        private static GameObject RoomPrefab() => Prefab("MotelRoom", t =>
        {
            Cube("Bed", t, new Vector3(-0.95f, 0.3f, -0.6f), new Vector3(2, 0.6f, 1.5f), Teal);
            Cube("Pillow", t, new Vector3(-1.6f, 0.66f, -0.6f), new Vector3(0.45f, 0.14f, 1.2f), White);
            Cube("Headboard", t, new Vector3(-1.86f, 0.65f, -0.6f), new Vector3(0.08f, 1.3f, 1.7f), Wood);
            Cube("Nightstand", t, new Vector3(-1.65f, 0.28f, 0.55f), new Vector3(0.45f, 0.55f, 0.45f), Wood);
            Cube("TVStand", t, new Vector3(1.7f, 0.3f, -0.6f), new Vector3(0.4f, 0.6f, 1.2f), Wood);
            Cube("TV", t, new Vector3(1.72f, 0.9f, -0.6f), new Vector3(0.3f, 0.55f, 0.75f), Metal);
            // Bathroom at the back
            Cube("Wall", t, new Vector3(-0.7f, 1.39f, 1.2f), new Vector3(2.4f, 2.78f, 0.12f), White);
            Cube("Wall", t, new Vector3(1.78f, 1.39f, 1.2f), new Vector3(0.36f, 2.78f, 0.12f), White);
            Cube("Lintel", t, new Vector3(1.05f, 2.45f, 1.2f), new Vector3(1.1f, 0.68f, 0.12f), White);
            Cube("Bathtub", t, new Vector3(-1.15f, 0.28f, 2.5f), new Vector3(1.5f, 0.55f, 0.75f), White);
            Cube("Toilet", t, new Vector3(0.2f, 0.25f, 2.55f), new Vector3(0.45f, 0.5f, 0.65f), White);
            Cube("Sink", t, new Vector3(1.65f, 0.45f, 2.3f), new Vector3(0.45f, 0.9f, 0.6f), White);
        });

        private static GameObject DoorPrefab() => Prefab("MotelDoor", t =>
        {
            t.gameObject.AddComponent<Door>();
            Cube("Panel", t, new Vector3(DoorWidth / 2, 1.07f, 0), new Vector3(DoorWidth - 0.01f, 2.14f, 0.07f), Teal);
            Cube("Knob", t, new Vector3(DoorWidth - 0.12f, 1, 0), new Vector3(0.07f, 0.07f, 0.18f), Metal);
        });

        private static GameObject WindowPrefab() => Prefab("MotelWindow", t =>
        {
            Cube("Glass", t, Vector3.zero, new Vector3(1.5f, 1.1f, 0.2f), Glass);
            foreach (float s in new[] { -1f, 1f })
            {
                Cube("Frame", t, new Vector3(0, s * 0.6f, 0), new Vector3(1.66f, 0.1f, 0.25f), White);
                Cube("Frame", t, new Vector3(s * 0.78f, 0, 0), new Vector3(0.1f, 1.1f, 0.25f), White);
            }
        });

        private static GameObject CarPrefab() => Prefab("OldCar", t =>
        {
            Cube("Body", t, new Vector3(0, 0.6f, 0), new Vector3(1.8f, 0.6f, 4.3f), Brick);
            Cube("Cabin", t, new Vector3(0, 1.15f, -0.2f), new Vector3(1.6f, 0.55f, 2.1f), Glass);
            foreach (float x in new[] { -0.8f, 0.8f })
                foreach (float z in new[] { -1.35f, 1.35f })
                    Cube("Wheel", t, new Vector3(x, 0.32f, z), new Vector3(0.25f, 0.64f, 0.64f), Asphalt);
        });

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
            var item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, motel);
            item.transform.position = position;
            return item;
        }

        // ---- Structure ----

        private static void Slab(float x0, float z0, float x1, float z1, float top, Color color) =>
            Box("Floor", new Vector3((x0 + x1) / 2, top - 0.1f, (z0 + z1) / 2),
                new Vector3(x1 - x0, 0.2f, z1 - z0), color);

        // The name starts with "Wall" so the ghost's path grid covers the whole yard.
        private static void Yard(float x, float z, float width, float depth)
        {
            Box("WallYard", new Vector3(x, 1.6f, z), new Vector3(width, 3.2f, depth), Brick);
            Visual("YardWallCap", new Vector3(x, 3.25f, z), new Vector3(width + 0.1f, 0.1f, depth + 0.1f), Concrete);
        }

        private static void Wall(string spec, float floor, Color color)
        {
            string[] part = spec.Split(' ');
            float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            float x0 = N(part[0]), z0 = N(part[1]), x1 = N(part[2]), z1 = N(part[3]);
            bool alongX = Mathf.Approximately(z0, z1);
            // Ends run slightly past the corner so that corners close.
            float from = (alongX ? x0 : z0) - 0.085f, to = (alongX ? x1 : z1) + 0.085f;
            Vector3 P(float along, float y) => alongX ? new Vector3(along, floor + y, z0) : new Vector3(x0, floor + y, along);
            Vector3 S(float length, float height, float thick) =>
                alongX ? new Vector3(length, height, thick) : new Vector3(thick, height, length);

            void Piece(float a, float b)
            {
                if (b - a < 0.05f) return;
                Box("Wall", P((a + b) / 2, 1.495f), S(b - a, 2.99f, 0.18f), color);
                Visual("Baseboard", P((a + b) / 2, 0.06f), S(b - a + 0.02f, 0.12f, 0.22f), Wood);
            }

            for (int i = 4; i < part.Length; i++) // openings are listed from low to high
            {
                bool isDoor = part[i][0] == 'd';
                float center = N(part[i].Substring(2)), width = isDoor ? DoorWidth : 1.8f, top = isDoor ? 2.15f : 2.4f;
                Piece(from, center - width / 2);
                from = center + width / 2;
                Box("Lintel", P(center, (top + 2.99f) / 2), S(width, 2.99f - top, 0.18f), color);
                if (!isDoor) continue;
                var door = Place(DoorPrefab(), P(center - width / 2, 0));
                door.transform.rotation = Quaternion.Euler(0, alongX ? 0 : -90, 0);
                doors.Add(door.GetComponent<Door>());
            }
            Piece(from, to);
        }

        private static void Flight(Vector3 from, Vector3 to, float width)
        {
            var rotation = Quaternion.LookRotation(to - from);
            var ramp = Box("Ramp", (from + to) / 2 - rotation * Vector3.up * 0.05f,
                new Vector3(width, 0.1f, Vector3.Distance(from, to)), Concrete);
            ramp.transform.rotation = rotation;
            ramp.GetComponent<Renderer>().enabled = false;
            int count = Mathf.RoundToInt(Mathf.Abs(to.y - from.y) / 0.19f);
            for (int i = 0; i < count; i++)
                Visual("Step", Vector3.Lerp(from, to, (i + 0.5f) / count) + Vector3.down * 0.09f,
                    new Vector3(width, 0.18f, Mathf.Abs(to.z - from.z) / count), Concrete);
        }

        private static void Rail(Vector3 a, Vector3 b)
        {
            bool alongX = Mathf.Approximately(a.z, b.z);
            float length = Vector3.Distance(a, b);
            Vector3 middle = (a + b) / 2;
            Vector3 S(float height) => alongX ? new Vector3(length, height, 0.06f) : new Vector3(0.06f, height, length);

            var block = new GameObject("RailCollider");
            block.transform.SetParent(motel, false);
            block.transform.position = middle + Vector3.up * 0.55f;
            block.AddComponent<BoxCollider>().size = S(1.1f);
            Visual("RailBar", middle + Vector3.up * 1.05f, S(0.06f), Metal);
            Visual("RailBar", middle + Vector3.up * 0.15f, S(0.05f), Metal);
            int count = Mathf.Max(2, Mathf.RoundToInt(length / 0.3f));
            for (int i = 0; i <= count; i++)
                Visual("RailPost", Vector3.Lerp(a, b, (float)i / count) + Vector3.up * 0.55f,
                    new Vector3(0.03f, 1, 0.03f), Metal);
        }

        // Small block letters, so text never shows through walls.
        private static GameObject[] Letters(string text, Vector3 center, float size, float yaw, Color color, bool glow)
        {
            var font = new Dictionary<char, string>
            {
                ['0'] = "111101101101111", ['1'] = "010110010010111", ['2'] = "111001111100111",
                ['3'] = "111001111001111", ['4'] = "101101111001001", ['5'] = "111100111001111",
                ['M'] = "101111111101101", ['O'] = "111101101101111", ['T'] = "111010010010010",
                ['E'] = "111100111100111", ['L'] = "100100100100111"
            };
            var group = new GameObject("Text_" + text).transform;
            group.SetParent(motel, false);
            var letters = new GameObject[text.Length];
            Material material = Mat(color, glow);
            for (int i = 0; i < text.Length; i++)
            {
                letters[i] = new GameObject("Letter_" + text[i]);
                letters[i].transform.SetParent(group, false);
                letters[i].transform.localPosition = new Vector3((i - (text.Length - 1) / 2f) * 4 * size, 0, 0);
                for (int p = 0; p < 15; p++)
                {
                    if (font[text[i]][p] == '0') continue;
                    var dot = Cube("Dot", letters[i].transform,
                        new Vector3((p % 3 - 1) * size, (2 - p / 3) * size, 0), Vector3.one * size, color);
                    dot.GetComponent<Renderer>().sharedMaterial = material;
                    Object.DestroyImmediate(dot.GetComponent<Collider>());
                }
            }
            group.SetPositionAndRotation(center, Quaternion.Euler(0, yaw, 0));
            return letters;
        }

        private static Light Lamp(Vector3 position, float intensity, float range, bool shadows)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(motel, false);
            lamp.transform.position = position;
            lamp.type = LightType.Point;
            lamp.range = range;
            lamp.intensity = intensity;
            lamp.color = new Color(1, 0.78f, 0.5f);
            lamp.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            lamps.Add(lamp);
            return lamp;
        }

        // ---- Helpers ----

        private static Material Mat(Color color, bool glow = false)
        {
            string path = $"{Root}/Materials/M_{ColorUtility.ToHtmlStringRGB(color)}{(glow ? "_Glow" : "")}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            material.SetFloat("_Smoothness", 0.15f);
            if (glow)
            {
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                material.SetColor("_EmissionColor", color * 3);
            }
            AssetDatabase.CreateAsset(material, path);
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
            Cube(name, motel, position, size, color);

        private static void Visual(string name, Vector3 position, Vector3 size, Color color) =>
            Object.DestroyImmediate(Box(name, position, size, color).GetComponent<Collider>());

        private static GameObject InScene(string name)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.name == name) return root;
            return null;
        }

        private static void SetActive(GameObject item, bool value)
        {
            if (item == null) return;
            Undo.RecordObject(item, "Build Motel");
            item.SetActive(value);
        }

        private static void Move(GameObject item, Vector3 position, float yaw)
        {
            if (item == null) return;
            Undo.RecordObject(item.transform, "Build Motel");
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
