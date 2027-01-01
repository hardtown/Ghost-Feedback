using GhostFeedback.Feedback;
using GhostFeedback.Horror;
using GhostFeedback.Interaction;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    /// <summary>Basement, ground floor and second floor. North is +Z.</summary>
    public static class AmericanHouseBuilder
    {
        private const float Level = 3.2f;
        private static Transform house;

        private static readonly Color Cream = new Color(0.96f, 0.9f, 0.78f);
        private static readonly Color Wood = new Color(0.55f, 0.36f, 0.22f);
        private static readonly Color Concrete = new Color(0.22f, 0.22f, 0.24f);
        private static readonly Color White = new Color(0.93f, 0.93f, 0.9f);
        private static readonly Color Red = new Color(0.72f, 0.24f, 0.25f);
        private static readonly Color Blue = new Color(0.28f, 0.42f, 0.7f);
        private static readonly Color Green = new Color(0.36f, 0.55f, 0.38f);

        [MenuItem("Ghost Feedback/Build American House")]
        private static void Build()
        {
            var player = Object.FindAnyObjectByType<PlayerController>();
            var feedback = Object.FindAnyObjectByType<FeedbackManager>();

            if (player == null || feedback == null || GameObject.Find("AmericanHouse") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs a Player and the feedback system, and runs only once.", "OK");
                return;
            }

            // Old map and ghosts are switched off, not deleted.
            foreach (string name in new[] { "Environment", "TestDoor", "House", "Horror", "ChaserGhost", "WallHand" })
            {
                var old = GameObject.Find(name);
                if (old == null) continue;
                Undo.RecordObject(old, "Build American House");
                old.SetActive(false);
            }

            var root = new GameObject("AmericanHouse");
            Undo.RegisterCreatedObjectUndo(root, "Build American House");
            house = root.transform;

            // Floors. The stair openings are x 0.6..2 (down) and x -2..-0.6 (up).
            Box("BasementFloor", 0f, -Level - 0.1f, 0f, 16f, 0.2f, 14f, Concrete);
            Slab(0f, 0.6f, 2f, Wood);
            Slab(Level, -2f, -0.6f, Wood);
            Box("Roof", 0f, Level * 2f - 0.1f, 0f, 16f, 0.2f, 14f, White);

            for (int floor = -1; floor <= 1; floor++)
            {
                float y = floor * Level;
                Color color = floor < 0 ? Concrete : Cream;
                Wall(0f, y, 7f, 16.2f, Level, 0.2f, color);
                Wall(0f, y, -7f, 16.2f, Level, 0.2f, color);
                Wall(8f, y, 0f, 0.2f, Level, 14f, color);
                Wall(-8f, y, 0f, 0.2f, Level, 14f, color);
                if (floor < 0) continue;

                foreach (float x in new[] { -2f, 2f })
                {
                    Wall(x, y, -6.05f, 0.2f, 3f, 1.9f, color);
                    Wall(x, y, 0.25f, 0.2f, 3f, 8.3f, color);
                    Wall(x, y, 6.3f, 0.2f, 3f, 1.4f, color);
                    AddDoor(x, y, -4.5f);
                    AddDoor(x, y, 5f);
                }
                Wall(-5f, y, 0f, 6f, 3f, 0.2f, color);
                Wall(5f, y, 0f, 6f, 3f, 0.2f, color);
            }

            Stairs(-1.3f, 0f, Level);
            Stairs(1.3f, 0f, -Level);

            // Railings around the openings
            Box("Rail", 0.6f, 0.5f, 0.5f, 0.1f, 1f, 5f, White);
            Box("Rail", 1.3f, 0.5f, 3f, 1.4f, 1f, 0.1f, White);
            Box("Rail", -0.6f, Level + 0.5f, 0.5f, 0.1f, 1f, 5f, White);
            Box("Rail", -1.3f, Level + 0.5f, -2f, 1.4f, 1f, 0.1f, White);

            Furnish();

            // Lamps
            var warm = new Color(1f, 0.85f, 0.62f);
            foreach (float y in new[] { 0f, Level })
            {
                foreach (float x in new[] { -5f, 5f })
                {
                    Lamp(x, y + 2.6f, -3.5f, 4f, warm);
                    Lamp(x, y + 2.6f, 3.5f, 4f, warm);
                }
                Lamp(0f, y + 2.6f, -4f, 3f, warm);
                Lamp(0f, y + 2.6f, 5f, 3f, warm);
            }
            Lamp(-3f, -0.6f, -1f, 1.2f, new Color(1f, 0.55f, 0.35f));

            var dimmer = new SerializedObject(Undo.AddComponent<LampDimmer>(root));
            dimmer.FindProperty("feedback").objectReferenceValue = feedback;
            dimmer.ApplyModifiedProperties();

            Move(player.gameObject, new Vector3(0f, 0.05f, -5.8f));
            Move(GameObject.Find("SpawnPoint"), new Vector3(0f, 0.05f, -5.8f));
            Move(GameObject.Find("ExitZone"), new Vector3(-6.5f, -Level, 5.5f));

            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        }

        private static void Furnish()
        {
            float u = Level, b = -Level;

            // Front door and windows
            Box("FrontDoor", 0f, 1.15f, -6.87f, 1.4f, 2.3f, 0.06f, Red);
            foreach (float y in new[] { 1.6f, u + 1.6f })
                foreach (float x in new[] { -5f, 5f })
                {
                    Box("Window", x, y, -6.88f, 2f, 1.2f, 0.04f, new Color(0.6f, 0.8f, 0.95f));
                    Box("Window", x, y, 6.88f, 2f, 1.2f, 0.04f, new Color(0.6f, 0.8f, 0.95f));
                }

            // Living room: sofa, table, TV, fireplace
            Box("Sofa", -5f, 0.35f, -2f, 3f, 0.7f, 0.9f, Blue);
            Box("SofaBack", -5f, 0.9f, -1.55f, 3f, 1f, 0.2f, Blue);
            Box("Table", -5f, 0.25f, -3.6f, 1.6f, 0.5f, 0.8f, Wood);
            Box("TV", -5f, 0.7f, -6.5f, 2f, 1.4f, 0.4f, Concrete);
            Box("Fireplace", -7.6f, 0.8f, -3.5f, 0.6f, 1.6f, 2f, Red);
            // Kitchen
            Box("Counter", -7.5f, 0.45f, 3.5f, 0.8f, 0.9f, 5f, White);
            Box("Island", -5f, 0.45f, 3.5f, 1.2f, 0.9f, 2f, Wood);
            Box("Fridge", -3f, 1f, 6.4f, 1f, 2f, 0.9f, White);
            // Dining room
            Box("DiningTable", 5f, 0.4f, -3.5f, 2.6f, 0.8f, 1.4f, Wood);
            foreach (float x in new[] { 4.2f, 5.8f })
                foreach (float z in new[] { -4.6f, -2.4f })
                    Box("Chair", x, 0.3f, z, 0.5f, 0.6f, 0.5f, Wood);
            // Study
            Box("Desk", 6.8f, 0.4f, 3.5f, 0.9f, 0.8f, 2f, Wood);
            Box("Bookshelf", 4.5f, 1.1f, 6.6f, 3f, 2.2f, 0.5f, Wood);
            // Upstairs: two bedrooms, bathroom, kids room
            Box("Bed", -6.2f, u + 0.3f, -3.5f, 2.8f, 0.6f, 2.2f, Red);
            Box("Wardrobe", -4f, u + 1.1f, -0.5f, 2f, 2.2f, 0.7f, Wood);
            Box("Bed", -6.5f, u + 0.3f, 4f, 2.2f, 0.6f, 1.6f, Green);
            Box("Bathtub", 6.8f, u + 0.35f, -3.5f, 1f, 0.7f, 2.4f, White);
            Box("Sink", 4f, u + 0.45f, -6.5f, 1f, 0.9f, 0.6f, White);
            Box("Bed", 6.5f, u + 0.3f, 4.5f, 2.2f, 0.6f, 1.4f, Blue);
            Box("ToyChest", 4f, u + 0.3f, 1f, 1.2f, 0.6f, 0.7f, Red);
            // Basement: pillars, boiler, boxes, shelves
            foreach (float x in new[] { -4f, 4f })
                foreach (float z in new[] { -2f, 3f })
                    Box("Pillar", x, b + 1.5f, z, 0.4f, 3f, 0.4f, Concrete);
            Box("Boiler", 6.5f, b + 1f, 5.5f, 1.4f, 2f, 1.4f, Red * 0.5f);
            Box("Shelf", -7.5f, b + 1f, -1f, 0.6f, 2f, 5f, Wood * 0.6f);
            Box("Crate", 5f, b + 0.5f, -4f, 1f, 1f, 1f, Wood * 0.6f);
            Box("Crate", 6.1f, b + 0.4f, -4.3f, 0.8f, 0.8f, 0.8f, Wood * 0.6f);
            Wall(-5f, b, 2.5f, 5f, 3f, 0.2f, Concrete);
        }

        private static void Slab(float y, float holeMin, float holeMax, Color color)
        {
            float c = y - 0.1f;
            Box("Floor", (-8f + holeMin) / 2f, c, 0f, holeMin + 8f, 0.2f, 14f, color);
            Box("Floor", (holeMax + 8f) / 2f, c, 0f, 8f - holeMax, 0.2f, 14f, color);
            float x = (holeMin + holeMax) / 2f, width = holeMax - holeMin;
            Box("Floor", x, c, -4.5f, width, 0.2f, 5f, color);
            Box("Floor", x, c, 5f, width, 0.2f, 4f, color);
        }

        // Runs from z -2 to z 3. An invisible ramp carries the player; steps are visual.
        private static void Stairs(float x, float from, float to)
        {
            float rise = to - from;
            float angle = Mathf.Atan2(rise, 5f) * Mathf.Rad2Deg;
            var rotation = Quaternion.Euler(-angle, 0f, 0f);
            var ramp = Box("Ramp", x, 0f, 0f, 1.4f, 0.1f, Mathf.Sqrt(25f + rise * rise), Wood);
            ramp.transform.localRotation = rotation;
            ramp.transform.localPosition =
                new Vector3(x, from + rise / 2f, 0.5f) - rotation * Vector3.up * 0.05f;
            ramp.GetComponent<Renderer>().enabled = false;

            for (int i = 0; i < 16; i++)
            {
                float t = (i + 0.5f) / 16f;
                var step = Box("Step", x, from + rise * t - 0.1f, -2f + 5f * t, 1.4f, 0.2f, 5f / 16f, Wood);
                Object.DestroyImmediate(step.GetComponent<Collider>());
            }
        }

        private static void Wall(float x, float floorY, float z, float width, float height, float depth, Color color)
        {
            Box("Wall", x, floorY + height / 2f, z, width, height, depth, color);
        }

        private static void AddDoor(float x, float y, float z)
        {
            var hinge = new GameObject("Door");
            hinge.transform.SetParent(house, false);
            hinge.transform.SetPositionAndRotation(new Vector3(x, y, z - 0.6f), Quaternion.Euler(0f, -90f, 0f));
            hinge.AddComponent<Door>();

            var panel = Box("Panel", 0f, 0f, 0f, 1.2f, 2.2f, 0.1f, White);
            panel.transform.SetParent(hinge.transform, false);
            panel.transform.localPosition = new Vector3(0.6f, 1.1f, 0f);
            panel.transform.localRotation = Quaternion.identity;

            Box("Lintel", x, y + 2.6f, z, 0.2f, 0.8f, 1.2f, Cream);
        }

        private static GameObject Box(string name, float x, float y, float z,
            float width, float height, float depth, Color color)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(house, false);
            box.transform.localPosition = new Vector3(x, y, z);
            box.transform.localScale = new Vector3(width, height, depth);
            color.a = 1f;
            var renderer = box.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(renderer.sharedMaterial) { color = color };
            return box;
        }

        private static void Lamp(float x, float y, float z, float intensity, Color color)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(house, false);
            lamp.transform.localPosition = new Vector3(x, y, z);
            lamp.type = LightType.Point;
            lamp.range = 5.5f;
            lamp.intensity = intensity;
            lamp.color = color;
        }

        private static void Move(GameObject item, Vector3 position)
        {
            if (item == null) return;
            Undo.RecordObject(item.transform, "Build American House");
            item.transform.SetPositionAndRotation(position, Quaternion.identity);
        }
    }
}
