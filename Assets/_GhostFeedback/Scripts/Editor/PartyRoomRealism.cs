using System.Collections.Generic;
using GhostFeedback.Horror;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static GhostFeedback.EditorTools.CafeKit;

namespace GhostFeedback.EditorTools
{
    /// <summary>
    /// Dresses party room A of KidsCafeLarge with realistic surfaces and props.
    /// Walls, doors, colliders and dolls stay. Safe to run again, and needed after each rebuild.
    /// </summary>
    public static class PartyRoomRealism
    {
        // Wall centre lines of the room, in meters.
        private const float West = 27.5f, East = 34f, North = 9f, Ceiling = 3f;
        private const float DoorHalf = 0.555f, DoorTop = 2.15f;
        private const float TableX = 30.75f, TableZ = 5f;
        private const string RoomName = "PartyRoomA_Realistic";

        private static Mesh chairSeat, chairBack;

        [MenuItem("Ghost Feedback/Make Party Room A Realistic")]
        private static void Build()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Ghost Feedback", "Play를 끄고 다시 눌러 주세요.", "OK");
                return;
            }

            var cafe = GameObject.Find("KidsCafeLarge");
            string textures = FindFolder("PartyRoomTextures", "Floor_Color");
            if (cafe == null || textures == null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "KidsCafeLarge가 있는 씬을 열고, PartyRoomTextures 폴더가 있는지 확인해 주세요.", "OK");
                return;
            }

            Transform old = cafe.transform.Find(RoomName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

            ImportTextures(textures);
            var root = new GameObject(RoomName);
            Undo.RegisterCreatedObjectUndo(root, "Realistic Party Room");
            room = root.transform;
            prefix = "PartyA_";
            room.SetParent(cafe.transform, false);
            chairSeat = chairBack = null;

            Material floor = Mat("Floor", textures, "Floor", Color.white, 2f);
            Material wall = Mat("Wall", textures, "Wall", Color.white, 2f);
            Material ceiling = Mat("Ceiling", textures, "Ceiling", Color.white, 0.6f);
            Material trim = Mat("Trim", textures, "Plastic", new Color(0.86f, 0.84f, 0.79f), 0.6f, 0.7f);
            Material rose = Mat("VinylRose", textures, "Vinyl", new Color(0.78f, 0.56f, 0.52f), 0.5f);
            Material mint = Mat("VinylMint", textures, "Vinyl", new Color(0.8f, 0.74f, 0.62f), 0.5f);

            // Thin skins over the existing surfaces. None of them has a collider.
            float midX = (West + East) / 2f, midZ = North / 2f;
            Box("Floor", new Vector3(midX, 0.006f, midZ), new Vector3(East - West, 0.014f, North), 0f, floor);
            Box("Ceiling", new Vector3(midX, Ceiling + 0.03f, midZ), new Vector3(East - West, 0.06f, North), 0f, ceiling);

            Side(false, West, 1f, 0f, North, 5f, wall, trim, rose, mint);
            Side(false, East, -1f, 0f, North, 2f, wall, trim, rose, mint);
            Side(true, North, -1f, West, East, 32f, wall, trim, rose, mint);
            Side(true, 0f, 1f, West, East, float.NaN, wall, trim, rose, mint);

            Material metal = Plain("Metal", new Color(0.62f, 0.62f, 0.64f), 0.95f, 0.62f);
            Table(textures, metal);
            MovePlaceholders(cafe.transform, textures, metal);
            Doors(cafe.transform, textures, metal);
            Balloons();
            Flags();
            LightRoom(cafe.transform, midX, midZ);
            Look();

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(cafe.scene);
            Debug.Log("Party room A is ready.");
        }

        // ---- Walls ----

        private static void Side(bool alongX, float plane, float inward, float from, float to, float door,
            Material wall, Material trim, Material padA, Material padB)
        {
            Vector3 P(float along, float y, float off) => alongX
                ? new Vector3(along, y, plane + inward * off) : new Vector3(plane + inward * off, y, along);
            Vector3 S(float length, float height, float thick) => alongX
                ? new Vector3(length, height, thick) : new Vector3(thick, height, length);

            void Run(float a, float b)
            {
                float length = b - a, middle = (a + b) / 2f;
                if (length < 0.05f) return;
                Box("WallSkin", P(middle, Ceiling / 2f, 0.11f), S(length, Ceiling, 0.05f), 0f, wall);
                Box("Skirting", P(middle, 0.05f, 0.155f), S(length, 0.1f, 0.05f), 0.008f, trim);
                Box("PadCap", P(middle, 1.1f, 0.165f), S(length, 0.05f, 0.08f), 0.01f, trim);

                int count = Mathf.Max(1, Mathf.RoundToInt(length / 1.05f));
                float width = length / count;
                for (int i = 0; i < count; i++)
                    Box("SafetyPad", P(a + (i + 0.5f) * width, 0.587f, 0.165f),
                        S(width - 0.008f, 0.965f, 0.08f), 0.028f, i % 2 == 0 ? padA : padB);
            }

            // Start at the inner corner so that skins do not overlap.
            from += 0.13f;
            to -= 0.13f;
            if (float.IsNaN(door))
            {
                Run(from, to);
                return;
            }

            float edge = DoorHalf + 0.1f;
            Run(from, door - edge);
            Run(door + edge, to);
            Box("WallSkin", P(door, (DoorTop + Ceiling) / 2f + 0.05f, 0.11f),
                S(edge * 2f, Ceiling - DoorTop - 0.1f, 0.05f), 0f, wall);
            // Door stops hide the ends of the old green pads.
            foreach (float s in new[] { -1f, 1f })
                Box("DoorStop", P(door + s * 0.537f, DoorTop / 2f, 0.082f), S(0.03f, DoorTop, 0.085f), 0.004f, trim);
            foreach (float s in new[] { -1f, 1f })
                Box("DoorFrame", P(door + s * (DoorHalf + 0.05f), DoorTop / 2f, 0.125f),
                    S(0.1f, DoorTop, 0.08f), 0.01f, trim);
            Box("DoorFrame", P(door, DoorTop + 0.05f, 0.125f), S(edge * 2f, 0.1f, 0.08f), 0.01f, trim);
        }

        // ---- Furniture ----

        internal static void Table(string textures, Material metal, float tableX = TableX)
        {
            Material cloth = Mat("Cloth", textures, "Cloth", new Color(0.9f, 0.87f, 0.82f), 0.5f);
            Material card = Plain("Card", new Color(0.93f, 0.92f, 0.89f), 0f, 0.25f);
            Material pink = Plain("CardPink", new Color(0.8f, 0.42f, 0.5f), 0f, 0.3f);
            Material cream = Plain("Frosting", new Color(0.95f, 0.88f, 0.8f), 0f, 0.42f);
            Material icing = Plain("Icing", new Color(0.86f, 0.5f, 0.56f), 0f, 0.5f);

            Box("TableTop", new Vector3(tableX, 0.735f, TableZ), new Vector3(1.26f, 0.03f, 4.06f), 0.012f, cloth);
            Show("TableCloth", Drape(0.63f, 2.03f, 0.3f), new Vector3(tableX, 0.742f, TableZ), cloth, room);
            foreach (float x in new[] { -0.5f, 0.5f })
                foreach (float z in new[] { -1.85f, 1.85f })
                    Turned("TableLeg", new Vector3(tableX + x, 0f, TableZ + z), metal,
                        new Vector2(0.03f, 0f), new Vector2(0.022f, 0.03f), new Vector2(0.022f, 0.6f));

            const float top = 0.752f;
            var plate = new[] { new Vector2(0f, 0.004f), new Vector2(0.07f, 0.004f), new Vector2(0.105f, 0.018f),
                new Vector2(0.11f, 0.02f), new Vector2(0.105f, 0.022f), new Vector2(0.07f, 0.008f), new Vector2(0f, 0.008f) };
            for (int i = 0; i < 6; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f, z = 3.7f + i / 2 * 1.3f;
                Turned("PaperPlate", new Vector3(tableX + side * 0.42f, top, z), i % 3 == 0 ? pink : card, plate);
                Turned("PaperCup", new Vector3(tableX + side * 0.3f, top, z + 0.2f), i % 3 == 0 ? card : pink,
                    new Vector2(0f, 0f), new Vector2(0.026f, 0f), new Vector2(0.037f, 0.088f),
                    new Vector2(0.039f, 0.09f), new Vector2(0.035f, 0.088f), new Vector2(0.025f, 0.01f), new Vector2(0f, 0.01f));
            }

            // Two tier cake
            var cake = new Vector3(tableX, top, TableZ);
            Turned("CakeStand", cake, card, new Vector2(0.1f, 0f), new Vector2(0.03f, 0.02f), new Vector2(0.03f, 0.09f),
                new Vector2(0.24f, 0.1f), new Vector2(0.245f, 0.108f), new Vector2(0f, 0.112f));
            Turned("CakeLower", cake + Vector3.up * 0.112f, cream, new Vector2(0.2f, 0f), new Vector2(0.2f, 0.11f),
                new Vector2(0.192f, 0.125f), new Vector2(0.175f, 0.13f), new Vector2(0f, 0.13f));
            Turned("CakeUpper", cake + Vector3.up * 0.242f, icing, new Vector2(0.12f, 0f), new Vector2(0.12f, 0.09f),
                new Vector2(0.113f, 0.103f), new Vector2(0.1f, 0.107f), new Vector2(0f, 0.107f));
            Dollops(cake + Vector3.up * 0.25f, 0.172f, 20, 0.032f, icing);
            Dollops(cake + Vector3.up * 0.356f, 0.095f, 12, 0.026f, cream);
            for (int i = 0; i < 6; i++)
            {
                Vector3 spot = cake + Vector3.up * 0.347f + Around(i, 6, 0.055f);
                Turned("Candle", spot, i % 2 == 0 ? pink : card, new Vector2(0.0045f, 0f),
                    new Vector2(0.0045f, 0.07f), new Vector2(0f, 0.071f));
                Turned("Wick", spot + Vector3.up * 0.07f, Plain("Wick", new Color(0.05f, 0.04f, 0.04f), 0f, 0.1f),
                    new Vector2(0.001f, 0f), new Vector2(0.001f, 0.01f), new Vector2(0f, 0.01f));
            }
        }

        private static Vector3 Around(int i, int count, float radius)
        {
            float angle = i * Mathf.PI * 2f / count;
            return new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
        }

        private static void Dollops(Vector3 centre, float radius, int count, float size, Material material)
        {
            for (int i = 0; i < count; i++)
                Turned("Cream", centre + Around(i, count, radius) + Vector3.down * size * 0.3f, material,
                    new Vector2(size * 0.5f, 0f), new Vector2(size * 0.52f, size * 0.25f),
                    new Vector2(size * 0.3f, size * 0.6f), new Vector2(0f, size));
        }

        // Keeps the old boxes as invisible colliders and centres the table, chairs and dolls.
        private static void MovePlaceholders(Transform cafe, string textures, Material metal)
        {
            var colors = new[] { new Color(0.75f, 0.3f, 0.33f), new Color(0.82f, 0.62f, 0.22f), new Color(0.3f, 0.52f, 0.66f) };
            int chairs = 0;
            foreach (Transform item in cafe)
            {
                Vector3 p = item.position;
                if (p.x < West + 0.1f || p.x > East - 0.1f || p.z < 0.1f || p.z > North - 0.1f) continue;

                switch (item.name)
                {
                    case "Cake":
                    case "Balloon":
                    case "String":
                        Undo.RecordObject(item.gameObject, "Realistic Party Room");
                        item.gameObject.SetActive(false);
                        break;
                    case "PartyTable":
                        MoveX(item, TableX);
                        Hide(item);
                        break;
                    case "PartyDoll":
                        MoveX(item, TableX + (item.forward.x > 0f ? -1.05f : 1.05f));
                        break;
                    case "Chair":
                        float side = item.forward.x > 0f ? -1f : 1f;
                        MoveX(item, TableX + side * 1.05f);
                        Hide(item);
                        int tone = chairs++ % colors.Length;
                        Chair(new Vector3(item.position.x, 0f, item.position.z), -side * 90f,
                            Mat("Chair" + tone, textures, "Plastic", colors[tone], 0.6f), metal);
                        break;
                }
            }
        }

        private static void MoveX(Transform item, float x)
        {
            Undo.RecordObject(item, "Realistic Party Room");
            item.position = new Vector3(x, item.position.y, item.position.z);
        }

        private static void Hide(Transform item)
        {
            var renderer = item.GetComponent<Renderer>();
            Undo.RecordObject(renderer, "Realistic Party Room");
            renderer.enabled = false;
        }

        internal static void Chair(Vector3 position, float yaw, Material shell, Material metal)
        {
            var chair = new GameObject("KidsChair").transform;
            chair.SetParent(room, false);
            // Rebuilt for each room, so a scene change never leaves a stale mesh behind.
            if (chairSeat == null || chairBack == null)
            {
                chairSeat = RoundedBox(new Vector3(0.4f, 0.035f, 0.38f), 0.016f, Vector3.zero);
                chairBack = RoundedBox(new Vector3(0.38f, 0.24f, 0.028f), 0.013f, Vector3.zero);
            }

            Show("Seat", chairSeat, new Vector3(0f, 0.42f, 0f), shell, chair);
            Show("Back", chairBack, new Vector3(0f, 0.68f, -0.215f), shell, chair).transform.localRotation =
                Quaternion.Euler(-6f, 0f, 0f);
            foreach (float x in new[] { -0.165f, 0.165f })
            {
                Turned("Leg", new Vector3(x, 0f, 0.15f), metal, chair, new Vector2(0.014f, 0f),
                    new Vector2(0.011f, 0.02f), new Vector2(0.011f, 0.41f));
                Turned("Post", new Vector3(x, 0f, -0.19f), metal, chair, new Vector2(0.014f, 0f),
                    new Vector2(0.011f, 0.02f), new Vector2(0.011f, 0.72f), new Vector2(0f, 0.725f));
            }
            chair.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        }

        // Covers the plain door panels. The skins swing with the door and have no collider.
        private static void Doors(Transform cafe, string textures, Material metal)
        {
            Material paint = Mat("DoorPaint", textures, "Plastic", new Color(0.66f, 0.42f, 0.42f), 0.6f, 0.75f);
            Material glass = Plain("DoorGlass", new Color(0.1f, 0.12f, 0.13f), 0f, 0.93f);
            foreach (GhostFeedback.Interaction.Door door in cafe.GetComponentsInChildren<GhostFeedback.Interaction.Door>(true))
            {
                Vector3 p = door.transform.position;
                if (p.x < West - 0.1f || p.x > East + 0.1f || p.z < -0.1f || p.z > North + 0.1f) continue;

                SkinDoor(door.transform, paint, glass, metal);
            }
        }

        // ---- Decorations ----

        internal static void Balloons(float firstX = 28.1f, float step = 0.56f)
        {
            var colors = new[] { new Color(0.78f, 0.16f, 0.2f), new Color(0.9f, 0.66f, 0.16f),
                new Color(0.2f, 0.45f, 0.72f), new Color(0.9f, 0.88f, 0.84f) };
            Material ribbon = Plain("Ribbon", new Color(0.85f, 0.83f, 0.78f), 0f, 0.5f);
            var shape = new List<Vector2> { new Vector2(0f, -0.212f), new Vector2(0.014f, -0.21f), new Vector2(0.007f, -0.198f) };
            for (int i = 1; i <= 14; i++)
            {
                float t = i / 14f, angle = t * Mathf.PI;
                float taper = Mathf.Lerp(0.78f, 1f, Mathf.Clamp01(t * 2f));
                shape.Add(new Vector2(Mathf.Sin(angle) * 0.145f * taper, -Mathf.Cos(angle) * 0.19f));
            }

            for (int i = 0; i < 9; i++)
            {
                // Resting against the ceiling along the south wall
                float x = firstX + i * step, z = 0.5f + i * 37 % 10 * 0.05f;
                float y = Ceiling - 0.2f - i * 53 % 7 * 0.02f;
                var balloon = Turned("Balloon", new Vector3(x, y, z), Plain("Balloon" + i % 4, colors[i % 4], 0f, 0.86f), shape.ToArray());
                balloon.transform.localRotation = Quaternion.Euler(i * 29 % 13 - 6f, i * 40f, i * 17 % 11 - 5f);
                float length = 1f + i * 31 % 9 * 0.06f;
                Turned("Ribbon", new Vector3(x, y - 0.2f - length, z), ribbon, new Vector2(0.0015f, 0f), new Vector2(0.0015f, length));
            }
        }

        private static void Flags()
        {
            var colors = new[] { new Color(0.75f, 0.33f, 0.38f), new Color(0.84f, 0.68f, 0.3f), new Color(0.4f, 0.62f, 0.56f) };
            var mesh = new Mesh { name = "Flag" };
            mesh.vertices = new[] { new Vector3(-0.1f, 0f), new Vector3(0.1f, 0f), new Vector3(0f, -0.24f),
                new Vector3(-0.1f, 0f), new Vector3(0.1f, 0f), new Vector3(0f, -0.24f) };
            mesh.uv = new[] { Vector2.up, Vector2.one, Vector2.right * 0.5f, Vector2.up, Vector2.one, Vector2.right * 0.5f };
            mesh.triangles = new[] { 0, 1, 2, 3, 5, 4 };
            mesh.RecalculateNormals();

            // Hung in two swags over the long west and east walls
            for (int wall = 0; wall < 2; wall++)
                for (int i = 0; i < 28; i++)
                {
                    float t = i % 14 / 13f, z = 0.5f + i / 14 * 4f + t * 3.9f;
                    float y = 2.78f - Mathf.Sin(t * Mathf.PI) * 0.24f;
                    var flag = Show("Flag", mesh, new Vector3(wall == 0 ? West + 0.16f : East - 0.16f, y, z),
                        Plain("Flag" + i % 3, colors[i % 3], 0f, 0.12f), room);
                    flag.transform.localRotation = Quaternion.Euler(Mathf.Cos(t * Mathf.PI) * 9f, 90f, 0f);
                }
        }

        // ---- Light and look ----

        private static void LightRoom(Transform cafe, float x, float z)
        {
            Light lamp = null;
            foreach (Light light in cafe.GetComponentsInChildren<Light>(true))
            {
                Vector3 p = light.transform.position;
                if (light.name == "Lamp" && p.x > West && p.x < East && p.z > 0f && p.z < North) lamp = light;
            }
            if (lamp == null)
            {
                Debug.LogWarning("Party room A has no lamp.");
                return;
            }

            // The cafe's own lamp is reused, so dimming and flickering still work.
            Undo.RecordObject(lamp, "Realistic Party Room");
            Undo.RecordObject(lamp.transform, "Realistic Party Room");
            lamp.transform.SetPositionAndRotation(new Vector3(x, Ceiling - 0.06f, z), Quaternion.Euler(90f, 0f, 0f));
            lamp.type = LightType.Spot;
            // Wider cones stretch the shadow map until shadows turn into blotches.
            lamp.spotAngle = 124f;
            lamp.innerSpotAngle = 60f;
            lamp.range = 7f;
            lamp.intensity = 10f;
            lamp.color = new Color(1f, 0.9f, 0.76f);
            lamp.shadows = LightShadows.Soft;
            lamp.shadowBias = 0.3f;
            lamp.shadowNormalBias = 0.5f;
            var shadow = new SerializedObject(lamp.GetUniversalAdditionalLightData());
            shadow.FindProperty("m_UsePipelineSettings").boolValue = false;
            shadow.FindProperty("m_AdditionalLightsShadowResolutionTier").intValue = 2;
            shadow.ApplyModifiedProperties();
            foreach (Transform fixture in lamp.transform) fixture.gameObject.SetActive(false);

            const string glowPath = Root + "/Materials/PartyA_LightPanelGlow.mat";
            var glow = AssetDatabase.LoadAssetAtPath<Material>(glowPath);
            if (glow == null)
            {
                glow = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(glow, glowPath);
            }
            glow.SetColor("_BaseColor", lamp.color * 2.5f);
            EditorUtility.SetDirty(glow);

            var bounce = new Light[2];
            for (int i = 0; i < 2; i++)
            {
                bounce[i] = new GameObject("BounceLight").AddComponent<Light>();
                bounce[i].transform.SetParent(room, false);
                bounce[i].transform.position = new Vector3(x, 1.9f, i == 0 ? 1.9f : 7.1f);
                bounce[i].type = LightType.Point;
                bounce[i].range = 5f;
                bounce[i].intensity = 0.9f;
                bounce[i].color = new Color(1f, 0.84f, 0.7f);
                bounce[i].shadows = LightShadows.None;
            }

            var panel = Box("LightPanel", new Vector3(x, Ceiling - 0.008f, z), new Vector3(1.16f, 0.016f, 1.16f), 0.004f, glow);
            panel.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            Material frame = Plain("LightFrame", new Color(0.85f, 0.85f, 0.84f), 0f, 0.5f);
            foreach (float s in new[] { -0.6f, 0.6f })
            {
                Box("LightFrame", new Vector3(x + s, Ceiling - 0.012f, z), new Vector3(0.04f, 0.024f, 1.24f), 0.005f, frame);
                Box("LightFrame", new Vector3(x, Ceiling - 0.012f, z + s), new Vector3(1.16f, 0.024f, 0.04f), 0.005f, frame);
            }

            var probe = new GameObject("ReflectionProbe").AddComponent<ReflectionProbe>();
            probe.transform.SetParent(room, false);
            probe.transform.position = new Vector3(x, 1.5f, z);
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces;
            probe.boxProjection = true;
            probe.blendDistance = 0f; // Full strength right up to the walls
            probe.size = new Vector3(East - West, 3.1f, North);
            probe.resolution = 128;
            probe.importance = 2;
            probe.nearClipPlane = 0.05f;
            probe.farClipPlane = 15f;

            var data = new SerializedObject(panel.AddComponent<LampGlow>());
            data.FindProperty("lamp").objectReferenceValue = lamp;
            data.FindProperty("panel").objectReferenceValue = panel.GetComponent<Renderer>();
            data.FindProperty("probe").objectReferenceValue = probe;
            data.FindProperty("fullIntensity").floatValue = lamp.intensity;
            data.FindProperty("glowColor").colorValue = lamp.color;
            data.FindProperty("glowStrength").floatValue = 2.5f;
            data.FindProperty("logState").boolValue = false;
            var fills = data.FindProperty("bounceLights");
            fills.arraySize = bounce.Length;
            for (int i = 0; i < bounce.Length; i++) fills.GetArrayElementAtIndex(i).objectReferenceValue = bounce[i];
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        // Film look for the whole scene. Turn off the RealisticVolume object to compare.
        private static void Look()
        {
            // Less flat fill light, so corners and shadows read better.
            RenderSettings.ambientLight = new Color(0.34f, 0.32f, 0.3f);

            if (Camera.main != null)
            {
                var camera = Camera.main.GetUniversalAdditionalCameraData();
                Undo.RecordObject(camera, "Realistic Party Room");
                camera.renderPostProcessing = true;
                camera.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            }
            if (GameObject.Find("RealisticVolume") != null) return;

            const string path = Root + "/Data/RealisticLook.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);

                T Add<T>() where T : VolumeComponent
                {
                    T part = profile.Add<T>();
                    part.name = typeof(T).Name;
                    AssetDatabase.AddObjectToAsset(part, profile);
                    return part;
                }

                Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);
                var bloom = Add<Bloom>();
                bloom.threshold.Override(1.1f);
                bloom.intensity.Override(0.25f);
                Add<Vignette>().intensity.Override(0.24f);
                var grade = Add<ColorAdjustments>();
                grade.contrast.Override(8f);
                grade.saturation.Override(-10f);
                var grain = Add<FilmGrain>();
                grain.type.Override(FilmGrainLookup.Thin1);
                grain.intensity.Override(0.15f);
                EditorUtility.SetDirty(profile);
            }

            var holder = new GameObject("RealisticVolume");
            Undo.RegisterCreatedObjectUndo(holder, "Realistic Party Room");
            var volume = holder.AddComponent<Volume>();
            volume.priority = 10f;
            volume.sharedProfile = profile;
        }
    }
}
