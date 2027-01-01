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
    /// <summary>Large kids cafe, about 43 x 34.5 m, with five linked corridors. The lobby is at the south (Z = 0).</summary>
    public static class KidsCafeLargeBuilder
    {
        private const float H = 5f, DoorWidth = 1.1f;
        private const string Root = "Assets/_GhostFeedback";
        private static Transform cafe;

        // The plan below uses 2 m corridors. Each one is widened by this much.
        private const float Widen = 1.5f;
        private static bool usePlan = true;

        private static float PlanX(float x) => x + Widen * (Mathf.Clamp01((x - 11) / 2) + Mathf.Clamp01((x - 26) / 2));
        private static float PlanZ(float z) => z + Widen * (Mathf.Clamp01((z - 9) / 2)
            + Mathf.Clamp01((z - 20) / 2) + Mathf.Clamp01((z - 28) / 2));
        private static Vector3 Plan(Vector3 p) => usePlan ? new Vector3(PlanX(p.x), p.y, PlanZ(p.z)) : p;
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
            "0 0 40 0", "0 30 40 30", "0 0 0 30", "40 0 40 30",
            // Kitchen, cafe, lobby, party rooms, restroom
            "5 0 5 9 d:7", "14 0 14 9 a:6", "26 0 26 9 d:5", "31 0 31 9 d:2", "36 0 36 9",
            "0 9 40 9 d:2.5 a:9.5 a:20 d:29 d:34 d:38",
            // Ball pit, play hall, mini village
            "0 11 11 11 a:5.5", "13 11 26 11 a:14.9 a:24.4", "28 11 40 11 a:34",
            "11 11 11 20 a:15.5", "13 11 13 20 a:13", "26 11 26 20 a:18", "28 11 28 20 a:15.5",
            "0 20 11 20 a:3", "13 20 26 20 a:24.4", "28 20 40 20 d:37",
            // Maze, costume storage, theater, arcade
            "0 22 40 22 a:1.5 d:16.5 a:25 a:35", "0 28 40 28 a:11 d:17.5 d:28 d:38",
            "13 22 13 28", "20 22 20 28 d:26", "31 22 31 28 d:24",
            "3 22 3 26", "6 24 6 28", "9 22 9 26", "11 22 11 26", "3 24 4.5 24", "7.5 25 9 25"
        };

        [MenuItem("Ghost Feedback/Build Large Kids Cafe")]
        private static void Build()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Play 모드에서는 저장되지 않아요. Play를 끄고 다시 눌러 주세요.", "OK");
                return;
            }

            var player = Object.FindAnyObjectByType<PlayerController>();
            var feedback = Object.FindAnyObjectByType<FeedbackManager>();
            var scares = Object.FindAnyObjectByType<HorrorEventManager>(FindObjectsInactive.Include);
            if (player == null || feedback == null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs a Player and the feedback system.", "OK");
                return;
            }

            var existing = InScene("KidsCafeLarge");
            if (existing != null)
            {
                if (!EditorUtility.DisplayDialog("Ghost Feedback",
                    "Rebuild the cafe? Objects you moved by hand inside KidsCafeLarge will be lost.", "Rebuild", "Cancel")) return;
                Undo.DestroyObjectImmediate(existing);
            }

            foreach (string folder in new[] { "Materials", "Prefabs" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + folder)) AssetDatabase.CreateFolder(Root, folder);
            foreach (string old in new[] { "KidsCafe", "Motel", "SuburbanHouse", "AmericanHouse", "House", "Environment", "TestDoor" })
                SetActive(InScene(old), false);

            doors.Clear();
            lamps.Clear();
            var root = new GameObject("KidsCafeLarge");
            Undo.RegisterCreatedObjectUndo(root, "Build Kids Cafe");
            cafe = root.transform;

            usePlan = false;
            float width = PlanX(40), depth = PlanZ(30);
            Box("Floor", new Vector3(width / 2, -0.1f, depth / 2), new Vector3(width + 0.2f, 0.2f, depth + 0.2f), Wood);
            Box("Ceiling", new Vector3(width / 2, H + 0.1f, depth / 2), new Vector3(width + 0.2f, 0.2f, depth + 0.2f), White);
            foreach (string spec in Walls) Wall(spec, Cream);
            usePlan = true;

            // Low ceilings make the corridors feel narrow next to the open halls.
            Corridor("FrontCorridor", 20, 10, width, 2 + Widen, Mint);
            Corridor("StaffCorridor", 20, 21, width, 2 + Widen, Gray);
            Corridor("BackstageCorridor", 20, 29, width, 2 + Widen, Brown);
            Corridor("WestCorridor", 12, 15.5f, 2 + Widen, 9, Yellow);
            Corridor("EastCorridor", 27, 15.5f, 2 + Widen, 9, Sky);

            for (int x = 0; x < 6; x++)
                for (int z = 0; z < 4; z++)
                    Visual("FoamTile", new Vector3(14.3f + x * 2.1f, 0.01f, 12.3f + z * 2.1f), new Vector3(2.06f, 0.02f, 2.06f),
                        Toys[(x + z * 2) % 4]);

            Place(BallPitPrefab(), new Vector3(4.8f, 0, 15.5f));
            PlayTower();
            Furnish();
            Letters("KIDS", new Vector3(20, 3.7f, 8.85f), 0.2f);

            // Shown in this order as reviews come in.
            var dolls = new List<Object>();
            var watchers = new List<Object>();
            Party(29, dolls, watchers);
            foreach (var p in new[] { new Vector3(30.3f, 1.5f, 17.32f), new Vector3(33.8f, 1.5f, 15.22f), new Vector3(38.2f, 1.5f, 12.22f) })
            {
                var glow = Shape(PrimitiveType.Cube, "HouseWindowLit", cafe, p, new Vector3(0.7f, 0.6f, 0.08f), Yellow, false);
                glow.GetComponent<Renderer>().sharedMaterial = GlowMat(Yellow);
                dolls.Add(glow);
            }
            for (int i = 0; i < 9; i++)
            {
                float x = new[] { 20.9f, 21.9f, 22.9f, 26.6f, 27.7f, 28.8f }[i % 6], z = i < 6 ? 23.9f : 22.9f;
                Seat(new Vector3(x, 0, z), 0, i, dolls, watchers);
            }
            Party(33.5f, dolls, watchers);

            foreach (var p in new[] { new Vector4(15, 0, 8.3f, 150), new Vector4(23, 0.4f, 26.6f, 180), new Vector4(25, 0.4f, 26.6f, 180),
                new Vector4(13.9f, 0, 23.2f, 60), new Vector4(18.9f, 0, 23.2f, 0), new Vector4(19.2f, 0, 24.7f, 270), new Vector4(0.9f, 0, 29.1f, 90) })
            {
                var bear = Place(MascotPrefab("BearMascot", Brown, false), new Vector3(p.x, p.y, p.z));
                bear.transform.rotation = Quaternion.Euler(0, p.w, 0);
                watchers.Add(bear.transform);
            }

            // Each room is split into equal cells with one lamp in the middle of each.
            RoomLamps(0, 0, 5, 9);      // Kitchen
            RoomLamps(5, 0, 14, 9);     // Cafe
            RoomLamps(14, 0, 26, 9);    // Lobby
            RoomLamps(26, 0, 31, 9);    // Party room A
            RoomLamps(31, 0, 36, 9);    // Party room B
            RoomLamps(36, 0, 40, 9);    // Restroom
            RoomLamps(0, 11, 11, 20);   // Ball pit
            RoomLamps(13, 11, 26, 20);  // Play hall
            RoomLamps(28, 11, 40, 20);  // Mini village
            RoomLamps(13, 22, 20, 28, 0.5f); // Costume storage
            RoomLamps(20, 22, 31, 28);  // Theater
            RoomLamps(31, 22, 40, 28, 0.6f); // Arcade
            foreach (float x in new[] { 1.5f, 4.5f, 7.5f, 10, 12 }) // One per maze lane
                Lamp(x, 26.3f, 2.2f, H - 0.5f, 5, false);

            CorridorLamps(0, 9, 40, 11, 2.4f);
            CorridorLamps(11, 11, 13, 20, 2.4f);
            CorridorLamps(26, 11, 28, 20, 2.4f);
            CorridorLamps(0, 28, 40, 30, 1.3f);
            int firstStaffLamp = lamps.Count;
            CorridorLamps(0, 20, 40, 22, 1.8f);

            var mood = new SerializedObject(root.AddComponent<KidsCafeMood>());
            mood.FindProperty("feedback").objectReferenceValue = feedback;
            mood.FindProperty("view").objectReferenceValue = player.GetComponentInChildren<Camera>().transform;
            Fill(mood.FindProperty("dolls"), dolls.ToArray());
            Fill(mood.FindProperty("watchers"), watchers.ToArray());
            Fill(mood.FindProperty("failingLamps"), lamps.GetRange(firstStaffLamp, lamps.Count - firstStaffLamp).ToArray());
            mood.FindProperty("dollsPerReview").intValue = 12;
            mood.ApplyModifiedProperties();

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.48f, 0.46f);
            RenderSettings.fog = false;

            var start = new Vector3(20, 0.05f, 1.5f);
            Move(player.gameObject, start, 0);
            Move(InScene("SpawnPoint"), start, 0);
            Move(InScene("ExitZone"), new Vector3(14.6f, 0, 26.6f), 0);
            var ghost = InScene("ChaserGhost");
            Move(ghost, new Vector3(29.5f, 0.05f, 27), 180);
            SetActive(ghost, true);
            var hand = InScene("WallHand");
            Move(hand, new Vector3(0.1f, 1.1f, 15.5f), 90);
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
            // Lobby
            Visual("GlassDoor", new Vector3(20, 1.2f, 0.1f), new Vector3(2.4f, 2.4f, 0.06f), Sky);
            Box("Counter", new Vector3(23.5f, 0.5f, 3), new Vector3(0.8f, 1, 3), Mint);
            Box("ShoeShelf", new Vector3(16, 0.6f, 0.4f), new Vector3(3, 1.2f, 0.5f), Wood);
            // Cafe and kitchen
            foreach (var p in new[] { new Vector3(7.5f, 0, 2), new Vector3(11.5f, 0, 2), new Vector3(7.5f, 0, 5), new Vector3(11.3f, 0, 4.2f) })
            {
                Shape(PrimitiveType.Cylinder, "CafeTable", cafe, p + Vector3.up * 0.37f, new Vector3(0.9f, 0.37f, 0.9f), White, true);
                foreach (float s in new[] { -0.75f, 0.75f })
                    Shape(PrimitiveType.Cylinder, "Stool", cafe, p + new Vector3(s, 0.22f, 0), new Vector3(0.38f, 0.22f, 0.38f), Yellow, true);
            }
            Box("KitchenCounter", new Vector3(0.5f, 0.45f, 3.5f), new Vector3(0.8f, 0.9f, 6), White);
            Box("KitchenIsland", new Vector3(3, 0.45f, 3.5f), new Vector3(0.9f, 0.9f, 2.4f), Gray);
            Box("Freezer", new Vector3(4.4f, 1, 0.6f), new Vector3(0.9f, 2, 0.9f), White);
            // Restroom
            foreach (float x in new[] { 37.3f, 38.7f })
                Box("StallPanel", new Vector3(x, 1, 1), new Vector3(0.06f, 2, 1.8f), Sky);
            foreach (float x in new[] { 36.7f, 38, 39.3f })
                Box("SmallToilet", new Vector3(x, 0.2f, 0.5f), new Vector3(0.4f, 0.4f, 0.55f), White);
            Box("SinkCounter", new Vector3(39.6f, 0.35f, 5.5f), new Vector3(0.55f, 0.7f, 2.4f), White);
            // Mini village: hospital, shop, house
            House(30.3f, 18.6f, Pink, White);
            House(33.8f, 16.5f, Mint, Red);
            House(38.2f, 13.5f, Yellow, Sky);
            foreach (var size in new[] { new Vector3(0.5f, 0.15f, 0.06f), new Vector3(0.15f, 0.5f, 0.06f) })
                Visual("HospitalCross", new Vector3(30.3f, 2.1f, 17.3f), size, Red);
            // Theater
            Box("Stage", new Vector3(24, 0.2f, 26.35f), new Vector3(4.8f, 0.4f, 2.7f), Wood);
            foreach (float x in new[] { 21.7f, 26.3f })
                Visual("Curtain", new Vector3(x, 2, 27.2f), new Vector3(0.7f, 3.2f, 1), Red);
            Visual("CurtainBack", new Vector3(24, 2.2f, 27.75f), new Vector3(4.8f, 3.6f, 0.08f), Red);
            // Arcade
            for (int i = 0; i < 7; i++)
            {
                bool row = i < 4;
                var p = row ? new Vector3(39.4f, 0.9f, 23 + i * 1.1f) : new Vector3(34.3f + (i - 4) * 1.1f, 0.9f, 25.3f);
                // Forward is the side players stand on, which imported models follow.
                Box("ArcadeCabinet", p, new Vector3(0.8f, 1.8f, 0.8f), Toys[i % 5])
                    .transform.rotation = Quaternion.Euler(0, row ? -90 : 180, 0);
                var offset = row ? new Vector3(-0.42f, 0.35f, 0) : new Vector3(0, 0.35f, -0.42f);
                Shape(PrimitiveType.Cube, "ArcadeScreen", cafe, p + offset,
                    row ? new Vector3(0.05f, 0.5f, 0.6f) : new Vector3(0.6f, 0.5f, 0.05f), Sky, false)
                    .GetComponent<Renderer>().sharedMaterial = GlowMat(Sky);
            }
            // Costume storage
            Box("CostumeRack", new Vector3(19.35f, 0.9f, 27.3f), new Vector3(0.9f, 1.8f, 0.6f), Gray);
            Box("Crate", new Vector3(13.7f, 0.45f, 24.7f), Vector3.one * 0.9f, Wood);
            Box("Crate", new Vector3(39.3f, 0.45f, 20.9f), Vector3.one * 0.9f, Wood);
        }

        private static void House(float x, float z, Color body, Color roof)
        {
            Box("ToyHouse", new Vector3(x, 1.2f, z), new Vector3(2.5f, 2.4f, 2.5f), body);
            Visual("ToyRoof", new Vector3(x, 2.5f, z), new Vector3(2.9f, 0.25f, 2.9f), roof);
            Visual("ToyDoor", new Vector3(x - 0.7f, 0.8f, z - 1.26f), new Vector3(0.8f, 1.6f, 0.06f), Wood);
            Visual("HouseWindow", new Vector3(x, 1.5f, z - 1.26f), new Vector3(0.7f, 0.6f, 0.04f), Black);
        }

        private static void Party(float x, List<Object> dolls, List<Object> watchers)
        {
            Box("PartyTable", new Vector3(x, 0.37f, 5), new Vector3(1.2f, 0.74f, 4), White);
            Shape(PrimitiveType.Cylinder, "Cake", cafe, new Vector3(x, 0.86f, 5), new Vector3(0.5f, 0.12f, 0.5f), Pink, false);
            for (int i = 0; i < 5; i++)
            {
                var top = new Vector3(x - 1.8f + i * 0.9f, 3.2f - i % 3 * 0.25f, 0.8f);
                Shape(PrimitiveType.Sphere, "Balloon", cafe, top, new Vector3(0.38f, 0.46f, 0.38f), Toys[i], false);
                Visual("String", top + Vector3.down * 0.65f, new Vector3(0.01f, 0.9f, 0.01f), White);
            }
            for (int i = 0; i < 6; i++)
                Seat(new Vector3(x + (i % 2 == 0 ? -1.05f : 1.05f), 0, 3.7f + i / 2 * 1.3f), i % 2 == 0 ? 90 : -90, i, dolls, watchers);
        }

        private static void Seat(Vector3 position, float yaw, int index, List<Object> dolls, List<Object> watchers)
        {
            Box("Chair", position + Vector3.up * 0.22f, new Vector3(0.45f, 0.44f, 0.45f), Toys[index % 5])
                .transform.rotation = Quaternion.Euler(0, yaw, 0);
            var doll = Place(MascotPrefab("PartyDoll", Mint, true), position + Vector3.up * 0.44f);
            doll.transform.localScale = Vector3.one * 0.5f;
            doll.transform.rotation = Quaternion.Euler(0, yaw, 0);
            dolls.Add(doll);
            watchers.Add(doll.transform);
        }

        private static void Corridor(string name, float x, float z, float width, float depth, Color stripe)
        {
            Visual(name + "_Ceiling", new Vector3(x, 3.45f, z), new Vector3(width, 0.1f, depth), White);
            bool alongX = width > depth;
            Visual(name + "_Stripe", new Vector3(x, 0.012f, z),
                alongX ? new Vector3(width, 0.02f, 0.5f) : new Vector3(0.5f, 0.02f, depth), stripe);
        }

        // Two decks above the floor. The ghost stays below.
        private static void PlayTower()
        {
            Box("LowerDeck", new Vector3(19.5f, 1.6f, 17), new Vector3(6, 0.2f, 4), Sky);
            Box("UpperDeck", new Vector3(17.7f, 2.4f, 17.8f), new Vector3(2.4f, 1.4f, 2.4f), Pink);
            Ramp("TowerRamp", new Vector3(17.5f, 0, 11.9f), new Vector3(17.5f, 1.7f, 15.05f), 1.4f, Wood);
            Ramp("Slide", new Vector3(21.5f, 0, 11.9f), new Vector3(21.5f, 1.7f, 15.05f), 1.4f, Red);
            Ramp("UpperRamp", new Vector3(21.6f, 1.7f, 17.9f), new Vector3(18.85f, 3.1f, 17.9f), 1.3f, Yellow);

            TowerRail(16.5f, 17, 0.1f, 4, 1.7f); TowerRail(22.5f, 17, 0.1f, 4, 1.7f);
            TowerRail(19.5f, 19, 6, 0.1f, 1.7f); TowerRail(19.5f, 15, 2.5f, 0.1f, 1.7f);
            TowerRail(16.5f, 17.8f, 0.1f, 2.4f, 3.1f); TowerRail(17.7f, 19, 2.4f, 0.1f, 3.1f);
            TowerRail(17.7f, 16.6f, 2.4f, 0.1f, 3.1f);
            foreach (float x in new[] { 16.5f, 22.5f })
                foreach (float z in new[] { 15f, 19f })
                    Box("TowerPost", new Vector3(x, 2.4f, z), new Vector3(0.18f, 4.8f, 0.18f), Red);
            // Closes the space under the decks
            Box("TowerPanel", new Vector3(19.5f, 0.75f, 15.1f), new Vector3(6, 1.5f, 0.08f), Mint);
            foreach (float x in new[] { 16.5f, 22.5f })
                Box("TowerPanel", new Vector3(x, 0.75f, 17), new Vector3(0.08f, 1.5f, 4), Yellow);
            Box("TowerPanel", new Vector3(19.5f, 0.75f, 19), new Vector3(6, 1.5f, 0.08f), Mint);
        }

        private static void TowerRail(float x, float z, float width, float depth, float floor) =>
            Box("TowerRail", new Vector3(x, floor + 0.45f, z), new Vector3(width, 0.9f, depth), Yellow);

        private static void Ramp(string name, Vector3 from, Vector3 to, float width, Color color)
        {
            var rotation = Quaternion.LookRotation(to - from);
            Box(name, (from + to) / 2 - rotation * Vector3.up * 0.05f,
                new Vector3(width, 0.1f, Vector3.Distance(from, to)), color).transform.rotation = rotation;
        }

        // ---- Prefabs: made once, later edits are kept ----

        private static GameObject BallPitPrefab() => Prefab("GrandBallPit", t =>
        {
            foreach (float z in new[] { -2.8f, 2.8f })
                Cube("Curb", t, new Vector3(0, 0.3f, z), new Vector3(8.4f, 0.6f, 0.3f), z < 0 ? Yellow : Sky);
            Cube("Curb", t, new Vector3(-4.05f, 0.3f, 0), new Vector3(0.3f, 0.6f, 5.6f), Mint);
            // The east side has a gap to walk in through.
            foreach (float z in new[] { -1.75f, 1.75f })
                Cube("Curb", t, new Vector3(4.05f, 0.3f, z), new Vector3(0.3f, 0.6f, 2.1f), Pink);
            Shape(PrimitiveType.Cylinder, "Island", t, new Vector3(0, 0.25f, 0), new Vector3(1.6f, 0.25f, 1.6f), Mint, true);

            var random = new System.Random(7);
            float Range(float a, float b) => a + (float)random.NextDouble() * (b - a);
            for (int i = 0; i < 650; i++)
                Shape(PrimitiveType.Sphere, "Ball", t, new Vector3(Range(-3.75f, 3.75f), Range(0.12f, 0.42f), Range(-2.5f, 2.5f)),
                    Vector3.one * 0.27f, Toys[i % 5], false);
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
            item.transform.position = Plan(position);
            return item;
        }

        // ---- Structure ----

        private static void Wall(string spec, Color color)
        {
            string[] part = spec.Split(' ');
            float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            float x0 = PlanX(N(part[0])), z0 = PlanZ(N(part[1])), x1 = PlanX(N(part[2])), z1 = PlanZ(N(part[3]));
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
                float value = N(part[i].Substring(2)), center = alongX ? PlanX(value) : PlanZ(value), width = isDoor ? DoorWidth : 2.6f, top = isDoor ? 2.15f : 2.6f;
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

        private static void RoomLamps(float x0, float z0, float x1, float z1, float brightness = 1)
        {
            LampGrid(x0, z0, x1, z1, 7.5f, (width, depth, at) =>
                Lamp(at.x, at.y, (3 + width * depth * 0.04f) * brightness, H - 0.5f,
                    new Vector2(width, depth).magnitude / 2 + 3.5f, true));
        }

        private static void CorridorLamps(float x0, float z0, float x1, float z1, float intensity)
        {
            LampGrid(x0, z0, x1, z1, 6, (width, depth, at) => Lamp(at.x, at.y, intensity, 2.95f, 6, false));
        }

        private static void LampGrid(float x0, float z0, float x1, float z1, float cell,
            System.Action<float, float, Vector2> place)
        {
            x0 = PlanX(x0); x1 = PlanX(x1); z0 = PlanZ(z0); z1 = PlanZ(z1);
            int columns = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / cell));
            int rows = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / cell));
            float width = (x1 - x0) / columns, depth = (z1 - z0) / rows;
            usePlan = false; // These are already real positions.
            for (int c = 0; c < columns; c++)
                for (int r = 0; r < rows; r++)
                    place(width, depth, new Vector2(x0 + (c + 0.5f) * width, z0 + (r + 0.5f) * depth));
            usePlan = true;
        }

        private static void Lamp(float x, float z, float intensity, float height, float range, bool shadows)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(cafe, false);
            lamp.transform.position = Plan(new Vector3(x, height, z));
            lamp.type = LightType.Point;
            lamp.range = range;
            lamp.intensity = intensity;
            lamp.color = new Color(1, 0.93f, 0.8f);
            lamp.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            lamps.Add(lamp);

            // Visible ceiling fixture right above the light
            var fixture = Shape(PrimitiveType.Cylinder, "Fixture", lamp.transform, Vector3.up * 0.43f,
                new Vector3(0.8f, 0.04f, 0.8f), White, false).GetComponent<Renderer>();
            fixture.sharedMaterial = GlowMat(White);
            fixture.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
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

        private static Material GlowMat(Color color)
        {
            string path = $"{Root}/Materials/M_{ColorUtility.ToHtmlStringRGB(color)}_Glow.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Mat(color));
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeIndirectEmission;
            material.SetColor("_EmissionColor", color * 2);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject Shape(PrimitiveType type, string name, Transform parent,
            Vector3 position, Vector3 size, Color color, bool solid)
        {
            var shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = parent == cafe ? Plan(position) : position;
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
            item.transform.SetPositionAndRotation(Plan(position), Quaternion.Euler(0, yaw, 0));
        }

        private static void Fill(SerializedProperty list, Object[] items)
        {
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
