using System.Collections.Generic;
using GhostFeedback.Horror;
using GhostFeedback.Interaction;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static GhostFeedback.EditorTools.CafeKit;

namespace GhostFeedback.EditorTools
{
    /// <summary>
    /// Gives every zone of KidsCafeLarge its own walls, floor, ceiling and light. Layout, colliders,
    /// ghosts and game systems are not changed. Safe to run again, and needed after each rebuild.
    /// Party room A has its own tool.
    /// </summary>
    public static partial class CafeDressing
    {
        private const string RootName = "CafeDressing";

        private class Zone
        {
            public string name;
            public float x0, z0, x1, z1, height, dadoHeight, light;
            public Material floor, wall, dado, dadoB, ceiling;
            public Color lightColor = new Color(1f, 0.87f, 0.7f);
            public bool corridor;
            public Transform root;
            public bool Contains(float x, float z) => x > x0 && x < x1 && z > z0 && z < z1;
        }

        private static readonly string[] replaced =
        {
            "KitchenCounter", "KitchenIsland", "Freezer", "CafeTable", "Stool", "StallPanel", "SmallToilet", "SinkCounter",
            "LowerDeck", "UpperDeck", "TowerRamp", "Slide", "UpperRamp", "TowerRail", "TowerPost", "TowerPanel",
            "ToyHouse", "ToyRoof", "ToyDoor", "HouseWindow", "HospitalCross", "Stage", "Curtain", "CurtainBack",
            "ArcadeCabinet", "ArcadeScreen", "CostumeRack", "Crate", "PartyTable", "Cake", "Chair"
        };

        private static readonly List<Zone> zones = new List<Zone>();
        private static string textures, signs, basics;
        private static Material trim, darkTrim, metal;

        [MenuItem("Ghost Feedback/Dress Whole Cafe")]
        private static void Build()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Ghost Feedback", "Play를 끄고 다시 눌러 주세요.", "OK");
                return;
            }

            var cafe = GameObject.Find("KidsCafeLarge");
            textures = FindFolder("CafeTextures", "Terrazzo_Color");
            signs = FindFolder("CafeSigns", "Rules");
            basics = FindFolder("PartyRoomTextures", "Floor_Color");
            if (cafe == null || textures == null || signs == null || basics == null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "KidsCafeLarge가 있는 씬을 열고 CafeTextures, CafeSigns, PartyRoomTextures 폴더를 확인해 주세요.", "OK");
                return;
            }

            ImportTextures(textures);
            ImportTextures(signs);
            ImportTextures(basics);
            prefix = "Cafe_";

            Transform old = cafe.transform.Find(RootName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            var root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Dress Cafe");
            root.transform.SetParent(cafe.transform, false);

            QualitySettings.realtimeReflectionProbes = true; // Mirrors and metal reflect the room, not the sky.
            DefineZones();
            foreach (Zone zone in zones)
            {
                zone.root = new GameObject("Zone_" + zone.name).transform;
                zone.root.SetParent(root.transform, false);
                room = zone.root;
                FloorAndCeiling(zone);
            }
            Walls(cafe.transform);
            Doors(cafe.transform);
            Lights(cafe.transform);
            CornerPosts();
            LowerBalloons(cafe.transform);
            RenderSettings.ambientLight = new Color(0.42f, 0.4f, 0.38f);

            foreach (Transform item in cafe.transform)
                if (item.name.EndsWith("Corridor_Ceiling") || item.name.EndsWith("Corridor_Stripe")) Hide(item);

            Dress("Lobby", () => Lobby(cafe.transform));
            Dress("FrontCorridor", FrontCorridor);

            // The old boxes turn invisible but keep blocking the player.
            foreach (Transform item in cafe.transform)
                if (System.Array.IndexOf(replaced, item.name) >= 0) Hide(item);
            Dress("Kitchen", Kitchen);
            Dress("Cafe", CafeRoom);
            Dress("PartyB", () => PartyB(cafe.transform));
            Dress("Restroom", Restroom);
            Dress("BallPit", () => BallPit(cafe.transform));
            Dress("PlayHall", PlayHall);
            Dress("Village", Village);
            Dress("Maze", Maze);
            Dress("Storage", Storage);
            Dress("Theater", () => Theater(cafe.transform));
            Dress("Arcade", Arcade);
            Dress("WestCorridor", SideCorridors);
            Dress("StaffCorridor", StaffCorridor);
            Dress("BackstageCorridor", BackstageCorridor);
            CafeShapes.Plush(cafe.transform, textures);
            CafeMeshLibrary.Store(cafe.transform);

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(cafe.scene);
            Debug.Log("Cafe dressing is ready.");
        }

        private static void Dress(string zone, System.Action action)
        {
            room = zones.Find(z => z.name == zone).root;
            action();
        }

        // ---- Zone styles ----

        private static void DefineZones()
        {
            zones.Clear();
            trim = Mat("Trim", basics, "Plastic", new Color(0.84f, 0.8f, 0.72f), 0.6f, 0.7f);
            darkTrim = Mat("DarkTrim", basics, "Plastic", new Color(0.16f, 0.15f, 0.17f), 0.6f, 0.7f);
            metal = Plain("Metal", new Color(0.6f, 0.6f, 0.62f), 0.95f, 0.6f);

            Material Paint(string name, float r, float g, float b) => Mat("Wall" + name, basics, "Wall", new Color(r, g, b), 2f);
            Material Tex(string name, string texture, float size, float r = 1, float g = 1, float b = 1) =>
                Mat(name, textures, texture, new Color(r, g, b), size);
            Material Pad(string name, float r, float g, float b) => Mat("Pad" + name, basics, "Vinyl", new Color(r, g, b), 0.5f);

            Material tiles = Mat("CeilingTiles", basics, "Ceiling", Color.white, 0.6f);
            Material black = Paint("Black", 0.07f, 0.07f, 0.08f);
            Material boards = Tex("Boards", "Boards", 1f, 1.6f, 1.55f, 1.5f);
            Material whiteTile = Tex("WhiteTile", "Tile", 0.9f);
            Material concrete = Tex("Concrete", "Concrete", 2f);

            Material sea = Tex("Sea", "Sea", 1f);
            sea.SetTextureScale("_BaseMap", new Vector2(1f / 8f, 1f / 4.2f));
            sea.SetFloat("_Smoothness", 0.25f);
            Material glowWall = Glow("GlowWall", Color.white, 0.55f, AssetDatabase.LoadAssetAtPath<Texture2D>(textures + "/Glow_Color.png"));
            glowWall.SetTextureScale("_BaseMap", Vector2.one / 3f);

            Zone Add(string name, float x0, float z0, float x1, float z1, float height, float light,
                Material floor, Material wall, Material ceiling, Material dado = null, float dadoHeight = 0f, Material dadoB = null)
            {
                var zone = new Zone { name = name, x0 = x0, z0 = z0, x1 = x1, z1 = z1, height = height, light = light,
                    floor = floor, wall = wall, ceiling = ceiling, dado = dado, dadoHeight = dadoHeight, dadoB = dadoB };
                zones.Add(zone);
                return zone;
            }
            var cold = new Color(0.86f, 0.95f, 1f);

            Add("Kitchen", 0, 0, 5, 9, 3f, 9f, Tex("KitchenFloor", "Tile", 1.5f, 0.62f, 0.6f, 0.56f), whiteTile, tiles).lightColor = cold;
            Add("Cafe", 5, 0, 15.5f, 9, 3.3f, 8f, Tex("CheckerFloor", "Checker", 1.6f), Paint("Cafe", 1f, 0.86f, 0.74f), tiles, boards, 1.05f);
            Add("Lobby", 15.5f, 0, 27.5f, 9, 4f, 9f, Tex("LobbyFloor", "Terrazzo", 1.8f), Paint("Lobby", 1f, 0.87f, 0.6f),
                Paint("LobbyCeiling", 1f, 1f, 0.98f), boards, 1.1f);
            Add("PartyB", 34, 0, 39, 9, 3f, 8f, Tex("PartyBFloor", "Boards", 1f, 1.1f, 1.05f, 1f), Paint("PartyB", 0.78f, 0.9f, 1f), tiles,
                Pad("Navy", 0.42f, 0.58f, 0.76f), 1.05f, Pad("Butter", 0.84f, 0.72f, 0.44f));
            Add("Restroom", 39, 0, 43, 9, 2.8f, 8f, Tex("RestroomFloor", "Tile", 0.6f, 0.5f, 0.66f, 0.7f), whiteTile, tiles,
                Tex("TealTile", "Tile", 0.9f, 0.34f, 0.62f, 0.62f), 1.2f).lightColor = cold;
            Add("BallPit", 0, 12.5f, 11, 21.5f, 4.2f, 9f, Tex("PoolFloor", "Rubber", 1f, 0.24f, 0.46f, 0.58f), sea,
                Paint("DeepSea", 0.22f, 0.46f, 0.6f)).lightColor = new Color(0.66f, 0.9f, 1f);
            Add("PlayHall", 14.5f, 12.5f, 27.5f, 21.5f, 4.95f, 13f, Tex("HallFloor", "Rubber", 1f, 0.5f, 0.48f, 0.46f),
                Paint("Hall", 1f, 0.96f, 0.86f), Paint("HallCeiling", 0.34f, 0.42f, 0.5f),
                Pad("Coral", 0.82f, 0.42f, 0.34f), 1.3f, Pad("Aqua", 0.34f, 0.6f, 0.62f));
            Add("Village", 31, 12.5f, 43, 21.5f, 4.7f, 12f, Tex("Grass", "Rubber", 1f, 0.36f, 0.56f, 0.3f), Tex("SkyWall", "Sky", 6f),
                Tex("SkyCeiling", "Sky", 6f), Mat("Fence", basics, "Plastic", new Color(0.94f, 0.93f, 0.88f), 0.6f, 0.6f), 0.75f);
            Add("Maze", 0, 25, 14.5f, 31, 2.8f, 3.5f, Tex("MazeFloor", "PlainCarpet", 2f, 0.1f, 0.09f, 0.14f), glowWall, black).lightColor = new Color(0.62f, 0.5f, 1f);
            Add("Storage", 14.5f, 25, 21.5f, 31, 3.1f, 5f, concrete, Paint("Storage", 0.46f, 0.52f, 0.46f), Tex("StorageCeiling", "Concrete", 2f, 0.7f, 0.7f, 0.7f));
            Add("Theater", 21.5f, 25, 34, 31, 4.5f, 6f, Tex("TheaterFloor", "PlainCarpet", 2f, 0.36f, 0.1f, 0.12f),
                Paint("Theater", 0.62f, 0.22f, 0.22f), black, Tex("DarkBoards", "Boards", 1f, 0.6f, 0.5f, 0.46f), 1.1f);
            Add("Arcade", 34, 25, 43, 31, 3.2f, 3.5f, Tex("ArcadeFloor", "Carpet", 2f), Paint("Arcade", 0.24f, 0.24f, 0.5f), black,
                Paint("ArcadeBand", 0.42f, 0.16f, 0.42f), 0.9f).lightColor = new Color(0.72f, 0.6f, 1f);

            Add("FrontCorridor", 0, 9, 43, 12.5f, 3.3f, 7.5f, Tex("CorridorFloor", "Lino", 1.2f), Paint("Corridor", 1f, 0.97f, 0.88f), tiles,
                Paint("CorridorBand", 0.95f, 0.58f, 0.48f), 1.1f).corridor = true;
            Add("WestCorridor", 11, 12.5f, 14.5f, 21.5f, 3.3f, 7f, Tex("WestFloor", "Lino", 1.2f, 1.05f, 0.95f, 0.72f), Paint("West", 1f, 0.92f, 0.66f), tiles,
                Paint("WestBand", 0.5f, 0.72f, 0.72f), 1.1f).corridor = true;
            Add("EastCorridor", 27.5f, 12.5f, 31, 21.5f, 3.3f, 7f, Tex("EastFloor", "Lino", 1.2f, 0.82f, 0.94f, 1.06f), Paint("East", 0.84f, 0.95f, 1f), tiles,
                Paint("EastBand", 0.42f, 0.56f, 0.76f), 1.1f).corridor = true;
            Zone staff = Add("StaffCorridor", 0, 21.5f, 43, 25, 3f, 6f, concrete, Paint("Staff", 0.84f, 0.86f, 0.82f), tiles, Paint("StaffBand", 0.46f, 0.54f, 0.54f), 1.2f);
            staff.corridor = true;
            staff.lightColor = cold;
            Add("BackstageCorridor", 0, 31, 43, 34.5f, 3f, 4f, Tex("BackstageFloor", "Boards", 1f, 0.5f, 0.45f, 0.42f), Paint("Backstage", 0.3f, 0.25f, 0.24f), black,
                null, 0f).corridor = true;
        }

        // ---- Surfaces ----

        private static void FloorAndCeiling(Zone zone)
        {
            float x = (zone.x0 + zone.x1) / 2f, z = (zone.z0 + zone.z1) / 2f, width = zone.x1 - zone.x0, depth = zone.z1 - zone.z0;
            Box("FloorSkin", new Vector3(x, 0.006f, z), new Vector3(width, 0.014f, depth), 0f, zone.floor);
            Box("CeilingSkin", new Vector3(x, zone.height + 0.02f, z), new Vector3(width, 0.04f, depth), 0f, zone.ceiling);
        }

        // Every wall piece gets a skin on each side, cut where one zone ends and the next begins.
        private static void Walls(Transform cafe)
        {
            foreach (Transform piece in cafe)
            {
                bool lintel = piece.name == "Lintel";
                if (piece.name != "Wall" && !lintel) continue;

                Vector3 p = piece.position, size = piece.localScale;
                bool alongX = Mathf.Abs(size.z - 0.18f) < 0.01f;
                float plane = alongX ? p.z : p.x, middle = alongX ? p.x : p.z, half = (alongX ? size.x : size.z) / 2f;
                float bottom = p.y - size.y / 2f;

                foreach (float side in new[] { -1f, 1f })
                    foreach (Zone zone in zones)
                    {
                        float probe = plane + side * 0.3f;
                        if (alongX ? probe <= zone.z0 || probe >= zone.z1 : probe <= zone.x0 || probe >= zone.x1) continue;

                        float min = alongX ? zone.x0 : zone.z0, max = alongX ? zone.x1 : zone.z1;
                        float from = Mathf.Max(middle - half, min + 0.13f), to = Mathf.Min(middle + half, max - 0.13f);
                        if (to - from < 0.05f) continue;

                        room = zone.root;
                        Skin(zone, alongX, plane, side, from, to, bottom);
                        if (lintel && half < 1f && middle > min && middle < max) DoorFrame(alongX, plane, side, middle, half, bottom);
                    }

                if (lintel && half >= 1f) Archway(alongX, plane, middle, half, bottom);
            }
        }

        private static Vector3 At(bool alongX, float plane, float along, float y, float off) =>
            alongX ? new Vector3(along, y, plane + off) : new Vector3(plane + off, y, along);

        private static Vector3 Sized(bool alongX, float length, float height, float thick) =>
            alongX ? new Vector3(length, height, thick) : new Vector3(thick, height, length);

        private static void Skin(Zone zone, bool alongX, float plane, float side, float from, float to, float bottom)
        {
            float length = to - from, middle = (from + to) / 2f, tall = zone.height - bottom;
            if (tall < 0.05f) return;
            Box("WallSkin", At(alongX, plane, middle, bottom + tall / 2f, side * 0.11f), Sized(alongX, length, tall, 0.05f), 0f, zone.wall);
            if (bottom > 0.1f) return;

            if (zone.dado == null)
            {
                Box("Skirting", At(alongX, plane, middle, 0.05f, side * 0.145f), Sized(alongX, length, 0.1f, 0.03f), 0f, darkTrim);
                return;
            }

            Box("Skirting", At(alongX, plane, middle, 0.05f, side * 0.158f), Sized(alongX, length, 0.1f, 0.06f), 0.008f, trim);
            Box("WallCap", At(alongX, plane, middle, zone.dadoHeight + 0.02f, side * 0.16f), Sized(alongX, length, 0.045f, 0.07f), 0.01f, trim);
            float height = zone.dadoHeight - 0.1f;
            if (zone.dadoB == null)
            {
                Box("Dado", At(alongX, plane, middle, 0.1f + height / 2f, side * 0.145f), Sized(alongX, length, height, 0.03f), 0f, zone.dado);
                return;
            }

            int count = Mathf.Max(1, Mathf.RoundToInt(length / 1.05f));
            float width = length / count;
            for (int i = 0; i < count; i++)
                Box("SafetyPad", At(alongX, plane, from + (i + 0.5f) * width, 0.1f + height / 2f, side * 0.165f),
                    Sized(alongX, width - 0.008f, height - 0.005f, 0.08f), 0.028f, i % 2 == 0 ? zone.dado : zone.dadoB);
        }

        private static void DoorFrame(bool alongX, float plane, float side, float middle, float half, float top)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                Box("DoorStop", At(alongX, plane, middle + s * (half - 0.013f), top / 2f, side * 0.082f), Sized(alongX, 0.03f, top, 0.085f), 0.004f, trim);
                Box("DoorFrame", At(alongX, plane, middle + s * (half + 0.055f), top / 2f, side * 0.14f), Sized(alongX, 0.1f, top, 0.12f), 0.01f, trim);
            }
            Box("DoorFrame", At(alongX, plane, middle, top + 0.05f, side * 0.14f), Sized(alongX, half * 2f + 0.21f, 0.1f, 0.12f), 0.01f, trim);
        }

        private static void Archway(bool alongX, float plane, float middle, float half, float top)
        {
            foreach (float s in new[] { -1f, 1f })
                Box("Arch", At(alongX, plane, middle + s * (half + 0.035f), top / 2f, 0f), Sized(alongX, 0.13f, top, 0.44f), 0.025f, trim);
            Box("Arch", At(alongX, plane, middle, top + 0.035f, 0f), Sized(alongX, half * 2f + 0.2f, 0.13f, 0.44f), 0.025f, trim);
        }

        // The side corridors meet the long ones at outside corners that no skin reaches.
        private static void CornerPosts()
        {
            foreach (float z in new[] { 12.5f, 21.5f })
                foreach (float x in new[] { 11f, 14.5f, 27.5f, 31f })
                {
                    room = zones.Find(zone => zone.name == (x < 20f ? "WestCorridor" : "EastCorridor")).root;
                    Box("CornerPost", new Vector3(x, 1.65f, z), new Vector3(0.44f, 3.3f, 0.44f), 0.025f, trim);
                }
        }

        // Party room B has a lower ceiling now.
        private static void LowerBalloons(Transform cafe)
        {
            var hung = new List<Transform>();
            bool high = false;
            foreach (Transform item in cafe)
            {
                if ((item.name != "Balloon" && item.name != "String") || item.position.x < 34f) continue;
                hung.Add(item);
                high |= item.name == "Balloon" && item.position.y > 3f;
            }
            if (!high) return;
            foreach (Transform item in hung)
            {
                Undo.RecordObject(item, "Dress Cafe");
                item.position += Vector3.down * 0.5f;
            }
        }

        private static void Doors(Transform cafe)
        {
            Material glass = Plain("DoorGlass", new Color(0.1f, 0.12f, 0.13f), 0f, 0.93f);
            Material bright = Mat("DoorTeal", basics, "Plastic", new Color(0.26f, 0.46f, 0.47f), 0.6f, 0.75f);
            Material staff = Mat("DoorStaff", basics, "Plastic", new Color(0.4f, 0.41f, 0.4f), 0.6f, 0.75f);
            foreach (Door door in cafe.GetComponentsInChildren<Door>(true))
            {
                Vector3 p = door.transform.position;
                bool partyA = p.x > 27.4f && p.x < 34.1f && p.z < 9.1f;
                if (!partyA) SkinDoor(door.transform, p.z > 21f || p.x < 5.5f ? staff : bright, glass, metal);
            }
        }

        // ---- Light ----

        // The cafe's own lamps are reused, so dimming, flickering and failing still work.
        private static void Lights(Transform cafe)
        {
            var probed = new HashSet<Zone>();
            foreach (Light lamp in cafe.GetComponentsInChildren<Light>(true))
            {
                if (lamp.name != "Lamp") continue;
                Vector3 p = lamp.transform.position;
                Zone zone = zones.Find(z => z.Contains(p.x, p.z));
                if (zone == null) continue;

                room = zone.root;
                float scale = zone.height / 3f;
                Undo.RecordObject(lamp, "Dress Cafe");
                Undo.RecordObject(lamp.transform, "Dress Cafe");
                lamp.transform.SetPositionAndRotation(new Vector3(p.x, zone.height - 0.07f, p.z), Quaternion.Euler(90f, 0f, 0f));
                lamp.type = LightType.Spot;
                lamp.spotAngle = zone.corridor ? 130f : 122f;
                lamp.innerSpotAngle = 60f;
                lamp.range = zone.height + 4.5f;
                lamp.intensity = zone.light * scale * scale;
                lamp.color = zone.lightColor;
                lamp.shadows = LightShadows.Soft;
                lamp.shadowBias = 0.3f;
                lamp.shadowNormalBias = 0.5f;
                var extra = new SerializedObject(lamp.GetUniversalAdditionalLightData());
                extra.FindProperty("m_UsePipelineSettings").boolValue = false;
                extra.FindProperty("m_AdditionalLightsShadowResolutionTier").intValue = zone.corridor ? 1 : 2;
                extra.ApplyModifiedProperties();
                foreach (Transform fixture in lamp.transform) fixture.gameObject.SetActive(false);

                var top = new Vector3(p.x, zone.height, p.z);
                Material glow = Glow("Lamp" + zone.name, zone.lightColor, 2.4f);
                GameObject panel;
                if (zone.corridor)
                {
                    panel = Turned("LampDome", top + Vector3.down * 0.075f, glow, new Vector2(0f, 0f), new Vector2(0.1f, 0.008f),
                        new Vector2(0.17f, 0.03f), new Vector2(0.2f, 0.06f), new Vector2(0.2f, 0.075f));
                    Turned("LampRing", top + Vector3.down * 0.035f, metal, new Vector2(0.2f, 0f), new Vector2(0.225f, 0f), new Vector2(0.225f, 0.035f));
                }
                else
                {
                    panel = Box("LampPanel", top + Vector3.down * 0.008f, new Vector3(1.16f, 0.016f, 1.16f), 0.004f, glow);
                    foreach (float s in new[] { -0.6f, 0.6f })
                    {
                        Box("LampFrame", top + new Vector3(s, -0.012f, 0f), new Vector3(0.04f, 0.024f, 1.24f), 0.005f, metal);
                        Box("LampFrame", top + new Vector3(0f, -0.012f, s), new Vector3(1.16f, 0.024f, 0.04f), 0.005f, metal);
                    }
                }
                panel.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

                float bounceIntensity = Mathf.Clamp(zone.light * 0.21f, 0.5f, 2.6f) * Mathf.Max(1f, scale);
                Light bounce = Glimmer("BounceLight", new Vector3(p.x, zone.height * 0.58f, p.z), Color.Lerp(zone.lightColor, Color.white, 0.2f),
                    bounceIntensity, zone.height + 3.5f);

                ReflectionProbe probe = null;
                if (probed.Add(zone)) probe = Probe(zone);

                var data = new SerializedObject(panel.AddComponent<LampGlow>());
                data.FindProperty("lamp").objectReferenceValue = lamp;
                data.FindProperty("panel").objectReferenceValue = panel.GetComponent<Renderer>();
                data.FindProperty("probe").objectReferenceValue = probe;
                data.FindProperty("fullIntensity").floatValue = lamp.intensity;
                data.FindProperty("glowColor").colorValue = zone.lightColor;
                data.FindProperty("glowStrength").floatValue = 2.4f;
                data.FindProperty("bounceIntensity").floatValue = bounceIntensity;
                var fills = data.FindProperty("bounceLights");
                fills.arraySize = 1;
                fills.GetArrayElementAtIndex(0).objectReferenceValue = bounce;
                data.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // Without this, shiny surfaces indoors would mirror the open sky.
        private static ReflectionProbe Probe(Zone zone)
        {
            var probe = new GameObject("ReflectionProbe").AddComponent<ReflectionProbe>();
            probe.transform.SetParent(room, false);
            probe.transform.position = new Vector3((zone.x0 + zone.x1) / 2f, zone.height * 0.5f, (zone.z0 + zone.z1) / 2f);
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces;
            probe.boxProjection = true;
            probe.blendDistance = 0f; // Full strength right up to the walls
            probe.size = new Vector3(zone.x1 - zone.x0, zone.height + 0.2f, zone.z1 - zone.z0);
            probe.resolution = 128;
            probe.nearClipPlane = 0.05f;
            probe.farClipPlane = 50f;
            return probe;
        }
    }
}
