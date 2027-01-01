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
    /// <summary>Small kids cafe sample, 18 x 14 m. The entrance is at the south (Z = 0).</summary>
    public static class KidsCafeBuilder
    {
        private const float H = 4f, DoorWidth = 1.1f;
        private const string Root = "Assets/_GhostFeedback";
        private static Transform cafe;
        private static readonly List<Door> doors = new List<Door>();
        private static readonly List<Light> lamps = new List<Light>();

        private static readonly Color Cream = new Color(0.97f, 0.92f, 0.8f), White = new Color(0.95f, 0.95f, 0.93f),
            Wood = new Color(0.72f, 0.52f, 0.32f), Pink = new Color(0.96f, 0.55f, 0.65f),
            Yellow = new Color(0.98f, 0.8f, 0.25f), Mint = new Color(0.45f, 0.82f, 0.7f),
            Sky = new Color(0.4f, 0.68f, 0.93f), Red = new Color(0.88f, 0.27f, 0.27f),
            Brown = new Color(0.5f, 0.32f, 0.2f), Black = new Color(0.06f, 0.06f, 0.07f),
            Gray = new Color(0.45f, 0.45f, 0.48f);
        private static Color[] Toys => new[] { Pink, Yellow, Mint, Sky, Red };

        // "x0 z0 x1 z1", then d:center = door, a:center = open passage.
        private static readonly string[] Walls =
        {
            "0 0 18 0", "0 14 18 14", "0 0 0 14", "18 0 18 14",
            "0 5 6 5 a:3", "6 0 6 5 a:3.6", "12 0 12 14 d:3 d:7.5", "12 6 18 6"
        };

        [MenuItem("Ghost Feedback/Build Kids Cafe")]
        private static void Build()
        {
            var player = Object.FindAnyObjectByType<PlayerController>();
            var feedback = Object.FindAnyObjectByType<FeedbackManager>();
            var scares = Object.FindAnyObjectByType<HorrorEventManager>(FindObjectsInactive.Include);
            if (player == null || feedback == null || InScene("KidsCafe") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs a Player and the feedback system, and runs only once.", "OK");
                return;
            }

            foreach (string folder in new[] { "Materials", "Prefabs" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + folder)) AssetDatabase.CreateFolder(Root, folder);
            foreach (string old in new[] { "Motel", "SuburbanHouse", "AmericanHouse", "House", "Environment", "TestDoor" })
                SetActive(InScene(old), false);

            doors.Clear();
            lamps.Clear();
            var root = new GameObject("KidsCafe");
            Undo.RegisterCreatedObjectUndo(root, "Build Kids Cafe");
            cafe = root.transform;

            Box("Floor", new Vector3(9, -0.1f, 7), new Vector3(18.2f, 0.2f, 14.2f), Wood);
            Box("Ceiling", new Vector3(9, H + 0.1f, 7), new Vector3(18.2f, 0.2f, 14.2f), White);
            foreach (string spec in Walls) Wall(spec, Cream);
            for (int x = 0; x < 6; x++)
                for (int z = 0; z < 4; z++)
                    Visual("FoamTile", new Vector3(1 + x * 2, 0.01f, 6.1f + z * 2), new Vector3(1.96f, 0.02f, 1.96f),
                        Toys[(x + z * 2) % 4]);

            Place(BallPitPrefab(), new Vector3(3, 0, 10.5f));
            PlayTower();
            Furnish();
            Letters("KIDS", new Vector3(3, 3.2f, 4.85f), 0.16f);

            var dolls = new List<Object>();
            var watchers = new List<Object>();
            for (int i = 0; i < 6; i++)
            {
                bool left = i % 2 == 0;
                var position = new Vector3(left ? 13.95f : 16.05f, 0, 9.2f + i / 2 * 1.3f);
                Box("PartyChair", position + Vector3.up * 0.22f, new Vector3(0.45f, 0.44f, 0.45f), Toys[i % 5]);
                var doll = Place(MascotPrefab("PartyDoll", Toys[(i + 2) % 5], true), position + Vector3.up * 0.44f);
                doll.transform.localScale = Vector3.one * 0.5f;
                doll.transform.rotation = Quaternion.Euler(0, left ? 90 : -90, 0);
                dolls.Add(doll);
                watchers.Add(doll.transform);
            }
            for (int i = 0; i < 3; i++)
            {
                var bear = Place(MascotPrefab("BearMascot", Brown, false), new Vector3(13.3f + i * 1.3f, 0, 5.2f));
                bear.transform.rotation = Quaternion.Euler(0, 180, 0);
                watchers.Add(bear.transform);
            }
            var greeter = Place(MascotPrefab("BearMascot", Brown, false), new Vector3(0.8f, 0, 4.1f));
            greeter.transform.rotation = Quaternion.Euler(0, 150, 0);
            watchers.Add(greeter.transform);

            Lamp(3, 2.5f, 3); Lamp(9, 2.5f, 3); Lamp(3, 10.5f, 3.5f); Lamp(9, 7, 3);
            Lamp(10.9f, 12, 2.5f); Lamp(15, 10, 3); Lamp(15, 3, 1.4f);

            var mood = new SerializedObject(root.AddComponent<KidsCafeMood>());
            mood.FindProperty("feedback").objectReferenceValue = feedback;
            mood.FindProperty("view").objectReferenceValue = player.GetComponentInChildren<Camera>().transform;
            Fill(mood.FindProperty("dolls"), dolls.ToArray());
            Fill(mood.FindProperty("watchers"), watchers.ToArray());
            mood.ApplyModifiedProperties();

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.48f, 0.46f);
            RenderSettings.fog = false;

            var start = new Vector3(3, 0.05f, 1.2f);
            Move(player.gameObject, start, 0);
            Move(InScene("SpawnPoint"), start, 0);
            Move(InScene("ExitZone"), new Vector3(16.6f, 0, 1.4f), 0);
            var ghost = InScene("ChaserGhost");
            Move(ghost, new Vector3(11.3f, 0.05f, 13), 180);
            SetActive(ghost, true);
            var hand = InScene("WallHand");
            Move(hand, new Vector3(0.1f, 1.1f, 10.5f), 90);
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
            // Entrance
            Visual("GlassDoor", new Vector3(3, 1.2f, 0.1f), new Vector3(2, 2.4f, 0.06f), Sky);
            Box("Counter", new Vector3(5, 0.5f, 1.4f), new Vector3(0.7f, 1, 2), Mint);
            Box("ShoeShelf", new Vector3(0.35f, 0.6f, 2), new Vector3(0.5f, 1.2f, 2.4f), Wood);
            // Cafe tables
            foreach (var p in new[] { new Vector3(8, 0, 1.6f), new Vector3(9.8f, 0, 3.9f) })
            {
                Shape(PrimitiveType.Cylinder, "CafeTable", cafe, p + Vector3.up * 0.37f, new Vector3(0.9f, 0.37f, 0.9f), White, true);
                foreach (float s in new[] { -0.75f, 0.75f })
                    Shape(PrimitiveType.Cylinder, "Stool", cafe, p + new Vector3(s, 0.22f, 0), new Vector3(0.38f, 0.22f, 0.38f), Yellow, true);
            }
            // Party room
            Box("PartyTable", new Vector3(15, 0.37f, 10.5f), new Vector3(1.2f, 0.74f, 4), White);
            Shape(PrimitiveType.Cylinder, "Cake", cafe, new Vector3(15, 0.86f, 10.5f), new Vector3(0.5f, 0.12f, 0.5f), Pink, false);
            for (int i = 0; i < 5; i++)
                Visual("Candle", new Vector3(14.86f + i * 0.07f, 1.05f, 10.5f), new Vector3(0.02f, 0.14f, 0.02f), Yellow);
            for (int i = 0; i < 10; i++)
            {
                var top = new Vector3(12.8f + i % 5 * 1.1f, 3.3f - i % 3 * 0.25f, i < 5 ? 13.3f : 6.9f);
                Shape(PrimitiveType.Sphere, "Balloon", cafe, top, new Vector3(0.38f, 0.46f, 0.38f), Toys[i % 5], false);
                Visual("String", top + Vector3.down * 0.65f, new Vector3(0.01f, 0.9f, 0.01f), White);
            }
            for (int i = 0; i < 4; i++)
                Box("Present", new Vector3(17.4f, 0.2f + i % 2 * 0.1f, 11.6f + i * 0.55f), Vector3.one * (0.4f + i % 2 * 0.1f), Toys[i]);
            // Mascot storage
            Box("CostumeRack", new Vector3(13.2f, 0.9f, 0.6f), new Vector3(1.6f, 1.8f, 0.6f), Gray);
            foreach (float x in new[] { 12.9f, 13.5f })
                Shape(PrimitiveType.Sphere, "BearHead", cafe, new Vector3(x, 2.05f, 0.6f), Vector3.one * 0.5f, Brown, false);
            Box("Crate", new Vector3(17.3f, 0.45f, 4.2f), Vector3.one * 0.9f, Wood);
        }

        private static void PlayTower()
        {
            Box("TowerPlatform", new Vector3(9, 1.4f, 11.5f), new Vector3(3, 0.2f, 3), Sky);
            foreach (float x in new[] { 7.5f, 10.5f })
                Box("TowerSide", new Vector3(x, 1.2f, 11.5f), new Vector3(0.1f, 2.4f, 3), Yellow);
            Box("TowerBack", new Vector3(9, 1.2f, 13), new Vector3(3, 2.4f, 0.1f), Pink);
            Box("TowerFront", new Vector3(9, 0.65f, 10.05f), new Vector3(3, 1.3f, 0.08f), Mint);
            Ramp("TowerRamp", 8.2f, 1.3f, Wood);
            Ramp("Slide", 9.8f, 1.3f, Red);
            foreach (float x in new[] { 7.5f, 10.5f })
                foreach (float z in new[] { 10f, 13f })
                    Box("TowerPost", new Vector3(x, 1.75f, z), new Vector3(0.16f, 3.5f, 0.16f), Red);
            Visual("TowerRoof", new Vector3(9, 3.5f, 11.5f), new Vector3(3.4f, 0.12f, 3.4f), Mint);
        }

        private static void Ramp(string name, float x, float width, Color color)
        {
            Vector3 from = new Vector3(x, 0, 7.2f), to = new Vector3(x, 1.5f, 10.05f);
            var rotation = Quaternion.LookRotation(to - from);
            Box(name, (from + to) / 2 - rotation * Vector3.up * 0.05f,
                new Vector3(width, 0.1f, Vector3.Distance(from, to)), color).transform.rotation = rotation;
        }

        // ---- Prefabs: made once, later edits are kept ----

        private static GameObject BallPitPrefab() => Prefab("BallPit", t =>
        {
            foreach (float z in new[] { -2.5f, 2.5f })
                Cube("Curb", t, new Vector3(0, 0.3f, z), new Vector3(5.4f, 0.6f, 0.3f), z < 0 ? Yellow : Sky);
            Cube("Curb", t, new Vector3(-2.55f, 0.3f, 0), new Vector3(0.3f, 0.6f, 5), Mint);
            // The east side has a gap to walk in through.
            foreach (float z in new[] { -1.6f, 1.6f })
                Cube("Curb", t, new Vector3(2.55f, 0.3f, z), new Vector3(0.3f, 0.6f, 1.8f), Pink);

            var random = new System.Random(7);
            float Range(float a, float b) => a + (float)random.NextDouble() * (b - a);
            for (int i = 0; i < 320; i++)
                Shape(PrimitiveType.Sphere, "Ball", t, new Vector3(Range(-2.25f, 2.25f), Range(0.12f, 0.42f), Range(-2.2f, 2.2f)),
                    Vector3.one * 0.26f, Toys[i % 5], false);
        });

        private static GameObject MascotPrefab(string name, Color fur, bool hat) => Prefab(name, t =>
        {
            void Ball(string part, float x, float y, float z, float w, float h, float d, Color color) =>
                Shape(PrimitiveType.Sphere, part, t, new Vector3(x, y, z), new Vector3(w, h, d), color, false);

            Ball("Body", 0, 0.75f, 0, 0.85f, 1.15f, 0.7f, fur);
            Ball("Belly", 0, 0.72f, 0.14f, 0.6f, 0.8f, 0.5f, Cream);
            Ball("Head", 0, 1.55f, 0, 0.8f, 0.72f, 0.72f, fur);
            Ball("Muzzle", 0, 1.45f, 0.3f, 0.34f, 0.25f, 0.24f, Cream);
            Ball("Nose", 0, 1.5f, 0.42f, 0.1f, 0.07f, 0.06f, Black);
            foreach (float s in new[] { -1f, 1f })
            {
                Ball("Ear", s * 0.3f, 1.86f, 0, 0.27f, 0.27f, 0.15f, fur);
                Ball("Eye", s * 0.16f, 1.64f, 0.32f, 0.1f, 0.13f, 0.07f, Black);
                Ball("Arm", s * 0.47f, 0.95f, 0.05f, 0.25f, 0.62f, 0.27f, fur);
                Ball("Leg", s * 0.2f, 0.18f, 0.05f, 0.3f, 0.38f, 0.4f, fur);
            }
            if (hat) Ball("PartyHat", 0, 2, 0, 0.24f, 0.5f, 0.24f, Yellow);
        });

        private static GameObject DoorPrefab() => Prefab("CafeDoor", t =>
        {
            t.gameObject.AddComponent<Door>();
            Cube("Panel", t, new Vector3(DoorWidth / 2, 1.07f, 0), new Vector3(DoorWidth - 0.01f, 2.14f, 0.07f), Pink);
            Cube("Knob", t, new Vector3(DoorWidth - 0.12f, 1, 0), new Vector3(0.07f, 0.07f, 0.18f), Yellow);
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
            var item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, cafe);
            item.transform.position = position;
            return item;
        }

        // ---- Structure ----

        private static void Wall(string spec, Color color)
        {
            string[] part = spec.Split(' ');
            float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            float x0 = N(part[0]), z0 = N(part[1]), x1 = N(part[2]), z1 = N(part[3]);
            bool alongX = Mathf.Approximately(z0, z1);
            float from = (alongX ? x0 : z0) - 0.085f, to = (alongX ? x1 : z1) + 0.085f;
            Vector3 P(float along, float y) => alongX ? new Vector3(along, y, z0) : new Vector3(x0, y, along);
            Vector3 S(float length, float height, float thick) =>
                alongX ? new Vector3(length, height, thick) : new Vector3(thick, height, length);

            void Piece(float a, float b)
            {
                if (b - a < 0.05f) return;
                Box("Wall", P((a + b) / 2, H / 2), S(b - a, H, 0.18f), color);
                // Mint padding on the lower wall, like a real play area
                Visual("WallPad", P((a + b) / 2, 0.5f), S(b - a + 0.02f, 1, 0.24f), Mint);
            }

            for (int i = 4; i < part.Length; i++) // openings are listed from low to high
            {
                bool isDoor = part[i][0] == 'd';
                float center = N(part[i].Substring(2)), width = isDoor ? DoorWidth : 1.8f, top = isDoor ? 2.15f : 2.6f;
                Piece(from, center - width / 2);
                from = center + width / 2;
                Box("Lintel", P(center, (top + H) / 2), S(width, H - top, 0.18f), color);
                if (!isDoor) continue;
                var door = Place(DoorPrefab(), P(center - width / 2, 0));
                door.transform.rotation = Quaternion.Euler(0, alongX ? 0 : -90, 0);
                doors.Add(door.GetComponent<Door>());
            }
            Piece(from, to);
        }

        private static void Letters(string text, Vector3 center, float size)
        {
            var font = new Dictionary<char, string>
            {
                ['K'] = "101101110101101", ['I'] = "111010010010111", ['D'] = "110101101101110", ['S'] = "111100111001111"
            };
            for (int i = 0; i < text.Length; i++)
                for (int p = 0; p < 15; p++)
                    if (font[text[i]][p] == '1')
                        Visual("SignDot", center + new Vector3((i - (text.Length - 1) / 2f) * 4 * size + (p % 3 - 1) * size,
                            (2 - p / 3) * size, 0), Vector3.one * size, Toys[i]);
        }

        private static void Lamp(float x, float z, float intensity)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(cafe, false);
            lamp.transform.position = new Vector3(x, H - 0.5f, z);
            lamp.type = LightType.Point;
            lamp.range = 8;
            lamp.intensity = intensity;
            lamp.color = new Color(1, 0.93f, 0.8f);
            lamp.shadows = LightShadows.Soft;
            lamps.Add(lamp);
        }

        // ---- Helpers ----

        private static Material Mat(Color color)
        {
            string path = $"{Root}/Materials/M_{ColorUtility.ToHtmlStringRGB(color)}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            material.SetFloat("_Smoothness", 0.35f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject Shape(PrimitiveType type, string name, Transform parent,
            Vector3 position, Vector3 size, Color color, bool solid)
        {
            var shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localScale = size;
            shape.GetComponent<Renderer>().sharedMaterial = Mat(color);
            if (!solid) Object.DestroyImmediate(shape.GetComponent<Collider>());
            return shape;
        }

        private static GameObject Cube(string name, Transform parent, Vector3 position, Vector3 size, Color color) =>
            Shape(PrimitiveType.Cube, name, parent, position, size, color, true);

        private static GameObject Box(string name, Vector3 position, Vector3 size, Color color) =>
            Cube(name, cafe, position, size, color);

        private static void Visual(string name, Vector3 position, Vector3 size, Color color) =>
            Shape(PrimitiveType.Cube, name, cafe, position, size, color, false);

        private static GameObject InScene(string name)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.name == name) return root;
            return null;
        }

        private static void SetActive(GameObject item, bool value)
        {
            if (item == null) return;
            Undo.RecordObject(item, "Build Kids Cafe");
            item.SetActive(value);
        }

        private static void Move(GameObject item, Vector3 position, float yaw)
        {
            if (item == null) return;
            Undo.RecordObject(item.transform, "Build Kids Cafe");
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
