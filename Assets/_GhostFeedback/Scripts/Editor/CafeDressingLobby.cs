using UnityEngine;
using static GhostFeedback.EditorTools.CafeKit;

namespace GhostFeedback.EditorTools
{
    /// <summary>Lobby and front corridor props.</summary>
    public static partial class CafeDressing
    {
        private static void Lobby(Transform cafe)
        {
            Material boards = Mat("Boards", textures, "Boards", new Color(1.6f, 1.55f, 1.5f), 1f);
            Material stone = Mat("CounterTop", textures, "Terrazzo", new Color(1.1f, 1.1f, 1.1f), 1.2f);
            Material dark = Plain("DarkPlastic", new Color(0.06f, 0.065f, 0.07f), 0f, 0.55f);
            Material teal = Mat("LobbyTeal", basics, "Plastic", new Color(0.22f, 0.44f, 0.45f), 0.6f, 0.7f);
            Material cushion = Mat("LobbyCushion", basics, "Vinyl", new Color(0.78f, 0.36f, 0.28f), 0.5f);
            Material pink = Glow("NeonPink", new Color(1f, 0.12f, 0.35f), 2.2f);
            Material aqua = Glow("NeonAqua", new Color(0.1f, 0.9f, 0.85f), 1.9f);
            Material amber = Glow("NeonAmber", new Color(1f, 0.5f, 0.06f), 2.2f);

            // The simple boxes stay as invisible colliders.
            foreach (Transform item in cafe)
            {
                if (item.name == "Counter" || item.name == "ShoeShelf") Hide(item);
                if (item.name == "GlassDoor" || item.name == "SignDot") item.gameObject.SetActive(false);
            }

            // Reception desk, staff side toward the east wall
            Box("DeskFront", new Vector3(24.66f, 0.52f, 3f), new Vector3(0.1f, 1.04f, 3.1f), 0.02f, boards);
            foreach (float z in new[] { 1.5f, 4.5f }) Box("DeskSide", new Vector3(25f, 0.52f, z), new Vector3(0.78f, 1.04f, 0.08f), 0.02f, boards);
            Box("DeskStripe", new Vector3(24.6f, 0.78f, 3f), new Vector3(0.03f, 0.12f, 2.9f), 0.008f, teal);
            Box("DeskTop", new Vector3(24.98f, 1.07f, 3f), new Vector3(0.94f, 0.06f, 3.24f), 0.02f, stone);
            Box("DeskKick", new Vector3(24.63f, 0.06f, 3f), new Vector3(0.08f, 0.12f, 3f), 0.005f, darkTrim);
            // Screen that counts visitors
            Box("ScreenBody", new Vector3(25.02f, 1.38f, 3.7f), new Vector3(0.05f, 0.36f, 0.56f), 0.012f, dark);
            Picture(signs, "Screen", new Vector3(24.985f, 1.38f, 3.7f), Vector3.left, 0.52f, 0.325f, 1.1f);
            Box("ScreenFoot", new Vector3(25.06f, 1.15f, 3.7f), new Vector3(0.05f, 0.14f, 0.06f), 0.008f, dark);
            Box("ScreenBase", new Vector3(25.06f, 1.105f, 3.7f), new Vector3(0.2f, 0.016f, 0.26f), 0.006f, dark);
            // Service bell, tray of entry bands
            var bell = new Vector3(24.78f, 1.1f, 2.7f);
            Turned("BellBase", bell, dark, new Vector2(0.05f, 0f), new Vector2(0.05f, 0.012f), new Vector2(0f, 0.012f));
            Turned("Bell", bell + Vector3.up * 0.014f, Plain("Brass", new Color(0.82f, 0.62f, 0.28f), 0.95f, 0.78f), new Vector2(0.046f, 0f),
                new Vector2(0.043f, 0.016f), new Vector2(0.03f, 0.032f), new Vector2(0.008f, 0.04f), new Vector2(0.006f, 0.052f), new Vector2(0f, 0.055f));
            Box("Tray", new Vector3(24.85f, 1.11f, 2f), new Vector3(0.26f, 0.025f, 0.36f), 0.008f, teal);
            for (int i = 0; i < 7; i++)
                Turned("EntryBand", new Vector3(24.78f + i % 2 * 0.13f, 1.124f + i % 3 * 0.004f, 1.88f + i * 0.04f),
                    i % 2 == 0 ? cushion : teal, new Vector2(0.03f, 0f), new Vector2(0.033f, 0f), new Vector2(0.033f, 0.014f), new Vector2(0.03f, 0.014f), new Vector2(0.03f, 0f));
            // Shelf behind the desk, neon above it
            for (int i = 0; i < 3; i++)
                Box("WallShelf", new Vector3(27.2f, 1.25f + i * 0.36f, 2.4f), new Vector3(0.28f, 0.03f, 2.2f), 0.006f, boards);
            var toys = new[] { cushion, teal, trim, Plain("Mustard", new Color(0.8f, 0.58f, 0.2f), 0f, 0.4f) };
            for (int i = 0; i < 15; i++)
                Box("ShelfBox", new Vector3(27.2f, 1.265f + i % 3 * 0.36f + 0.07f + i * 7 % 4 * 0.014f, 1.5f + i / 3 * 0.44f + i * 5 % 3 * 0.04f),
                    new Vector3(0.18f, 0.14f + i * 7 % 4 * 0.028f, 0.2f + i * 3 % 3 * 0.04f), 0.008f, toys[i * 5 % 4]);
            Neon("KIDS", new Vector3(27.28f, 2.95f, 2.4f), Vector3.left, 0.52f, pink, aqua, amber);
            Glimmer("NeonLight", new Vector3(26.7f, 2.9f, 2.4f), new Color(1f, 0.45f, 0.5f), 1.2f, 4f);

            // Shoe lockers, 7 x 4, with a few small shoes left behind
            for (int i = 0; i <= 7; i++) Box("LockerSide", new Vector3(16f + i * 0.43f, 0.78f, 0.38f), new Vector3(0.025f, 1.5f, 0.42f), 0.003f, boards);
            for (int i = 0; i <= 4; i++) Box("LockerShelf", new Vector3(17.5f, 0.06f + i * 0.36f, 0.38f), new Vector3(3.03f, 0.025f, 0.42f), 0.003f, boards);
            Box("LockerBack", new Vector3(17.5f, 0.78f, 0.17f), new Vector3(3f, 1.46f, 0.02f), 0f, teal);
            foreach (int slot in new[] { 1, 4, 9, 10, 15, 17, 22, 26 })
                foreach (float s in new[] { -0.055f, 0.055f })
                {
                    var spot = new Vector3(16.215f + slot % 7 * 0.43f + s, 0.075f + slot / 7 * 0.36f, 0.4f);
                    Box("ShoeSole", spot + Vector3.up * 0.009f, new Vector3(0.07f, 0.018f, 0.17f), 0.008f, trim);
                    Box("ShoeTop", spot + new Vector3(0f, 0.042f, -0.02f), new Vector3(0.066f, 0.055f, 0.12f), 0.022f, toys[slot % 4]);
                }

            // Entrance: dark glass doors, night outside
            Material night = Plain("NightGlass", new Color(0.015f, 0.02f, 0.032f), 0f, 0.94f);
            foreach (float s in new[] { -0.61f, 0.61f })
            {
                Box("EntryGlass", new Vector3(21.5f + s, 1.2f, 0.19f), new Vector3(1.1f, 2.2f, 0.02f), 0f, night);
                foreach (float e in new[] { -0.56f, 0.56f }) Box("EntryFrame", new Vector3(21.5f + s + e, 1.2f, 0.2f), new Vector3(0.07f, 2.36f, 0.07f), 0.008f, metal);
                foreach (float y in new[] { 0.06f, 2.35f }) Box("EntryFrame", new Vector3(21.5f + s, y, 0.2f), new Vector3(1.16f, 0.09f, 0.07f), 0.008f, metal);
                Rod(room, new Vector3(21.5f + Mathf.Sign(s) * 0.13f, 0.85f, 0.29f), new Vector3(21.5f + Mathf.Sign(s) * 0.13f, 1.45f, 0.29f), 0.014f, metal);
            }
            Picture(signs, "Exit", new Vector3(21.5f, 2.72f, 0.2f), Vector3.forward, 0.75f, 0.25f, 1.3f, darkTrim);
            Glimmer("ExitLight", new Vector3(21.5f, 2.6f, 0.6f), new Color(0.35f, 1f, 0.6f), 0.35f, 2.5f);
            Box("DoorMat", new Vector3(21.5f, 0.02f, 1f), new Vector3(2.2f, 0.018f, 1.2f), 0.008f, Mat("DoorMat", textures, "PlainCarpet", new Color(0.24f, 0.22f, 0.22f), 1f));

            // North wall: title, rules, height chart, clock
            Neon("KIDS CAFE", new Vector3(21.5f, 3.32f, 8.8f), Vector3.back, 0.5f, amber, pink, aqua);
            Glimmer("NeonLight", new Vector3(21.5f, 3.2f, 8.2f), new Color(1f, 0.62f, 0.45f), 1.2f, 4.5f);
            Picture(signs, "Rules", new Vector3(18.5f, 1.85f, 8.84f), Vector3.back, 0.95f, 1.3f, 0f, boards);
            Picture(signs, "Height", new Vector3(24.1f, 1.23f, 8.8f), Vector3.back, 0.4f, 1.5f, 0f, trim);
            Picture(signs, "Poster5", new Vector3(25.6f, 1.95f, 8.84f), Vector3.back, 0.6f, 0.83f, 0f, darkTrim);
            Picture(signs, "Clock", new Vector3(17.2f, 2.55f, 8.84f), Vector3.back, 0.4f, 0.4f, 0f, darkTrim);

            // West wall: bench and posters
            Box("BenchSeat", new Vector3(16.02f, 0.43f, 2.6f), new Vector3(0.5f, 0.12f, 2.5f), 0.045f, cushion);
            Box("BenchBase", new Vector3(16f, 0.19f, 2.6f), new Vector3(0.42f, 0.36f, 2.4f), 0.01f, boards);
            Box("BenchBack", new Vector3(15.76f, 0.78f, 2.6f), new Vector3(0.1f, 0.5f, 2.5f), 0.04f, cushion);
            Solid("BenchCollider", new Vector3(16f, 0.4f, 2.6f), new Vector3(0.55f, 0.8f, 2.5f));
            Picture(signs, "Poster1", new Vector3(15.66f, 1.95f, 1.9f), Vector3.right, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster3", new Vector3(15.66f, 1.95f, 3.1f), Vector3.right, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "SignCafe", new Vector3(15.72f, 2.95f, 6f), Vector3.right, 1.3f, 0.41f, 0f, darkTrim);
            Picture(signs, "SignPartyA", new Vector3(27.28f, 2.52f, 5f), Vector3.left, 0.95f, 0.3f, 0f, darkTrim);

            Material pot = Plain("Pot", new Color(0.62f, 0.34f, 0.24f), 0f, 0.3f), soil = Plain("Soil", new Color(0.1f, 0.07f, 0.05f), 0f, 0.05f);
            Material leaf = Plain("Leaf", new Color(0.13f, 0.27f, 0.12f), 0f, 0.42f);
            Plant(new Vector3(23.4f, 0f, 0.55f), 1.15f, pot, soil, leaf, 3);
            Plant(new Vector3(27f, 0f, 8.5f), 1.25f, trim, soil, leaf, 8);
            Plant(new Vector3(15.95f, 0f, 8.55f), 1f, pot, soil, leaf, 12);

            // Beams break up the high ceiling
            foreach (float x in new[] { 18.5f, 24.5f })
                Box("Beam", new Vector3(x, 3.9f, 4.5f), new Vector3(0.24f, 0.22f, 8.7f), 0.015f, boards);
        }

        private static void FrontCorridor()
        {
            Material dark = Plain("DarkPlastic", new Color(0.06f, 0.065f, 0.07f), 0f, 0.55f);
            Material red = Plain("SafetyRed", new Color(0.62f, 0.06f, 0.05f), 0f, 0.6f);
            Material pot = Plain("Pot", new Color(0.62f, 0.34f, 0.24f), 0f, 0.3f), soil = Plain("Soil", new Color(0.1f, 0.07f, 0.05f), 0f, 0.05f);
            Material leaf = Plain("Leaf", new Color(0.13f, 0.27f, 0.12f), 0f, 0.42f);
            var paints = new[]
            {
                Mat("BaffleTeal", basics, "Wall", new Color(0.5f, 0.76f, 0.74f), 2f), Mat("BaffleMustard", basics, "Wall", new Color(1f, 0.82f, 0.46f), 2f),
                Mat("BaffleCoral", basics, "Wall", new Color(0.96f, 0.6f, 0.5f), 2f), Mat("BaffleBlue", basics, "Wall", new Color(0.56f, 0.7f, 0.9f), 2f)
            };

            // Short walls from alternating sides, joined by a beam, so the far end is never in full view.
            // The name starts with "Wall", so the chasing ghost walks around them.
            var gates = new[] { new Vector2(7.3f, -1f), new Vector2(18.95f, 1f), new Vector2(23.7f, -1f), new Vector2(34.4f, 1f) };
            for (int i = 0; i < gates.Length; i++)
            {
                float x = gates[i].x, side = gates[i].y, z = side < 0f ? 9.8f : 11.7f;
                var wall = Box("WallBaffle", new Vector3(x, 1.65f, z), new Vector3(0.28f, 3.3f, 1.42f), 0.02f, paints[i]);
                wall.AddComponent<BoxCollider>();
                Box("BaffleEdge", new Vector3(x, 1.3f, z - side * 0.7f), new Vector3(0.34f, 2.6f, 0.07f), 0.02f, trim);
                Box("BaffleBeam", new Vector3(x, 2.95f, 10.75f), new Vector3(0.28f, 0.7f, 3.24f), 0.02f, paints[i]);
                Box("BaffleBase", new Vector3(x, 0.06f, z), new Vector3(0.33f, 0.12f, 1.45f), 0.01f, trim);
                Picture(signs, "Poster" + (i * 2 % 6 + 1), new Vector3(x - 0.155f, 1.62f, z), Vector3.left, 0.72f, 1f, 0f, darkTrim);
                Picture(signs, "Poster" + ((i * 2 + 3) % 6 + 1), new Vector3(x + 0.155f, 1.62f, z), Vector3.right, 0.72f, 1f, 0f, darkTrim);
            }

            // Hanging signs, readable from both directions
            void Hanging(string picture, float x, float z)
            {
                Box("SignBoard", new Vector3(x, 2.66f, z), new Vector3(0.03f, 0.32f, 0.96f), 0.006f, darkTrim);
                foreach (float s in new[] { -1f, 1f })
                {
                    Picture(signs, picture, new Vector3(x + s * 0.006f, 2.66f, z), Vector3.right * s, 0.92f, 0.288f, 0.75f);
                    Rod(room, new Vector3(x, 2.82f, z + s * 0.38f), new Vector3(x, 3.3f, z + s * 0.38f), 0.006f, metal);
                }
            }
            Hanging("SignKitchen", 2.5f, 9.75f); Hanging("SignCafe", 9.5f, 9.75f); Hanging("SignLobby", 21.5f, 9.75f);
            Hanging("SignPartyA", 32f, 9.75f); Hanging("SignPartyB", 37f, 9.75f); Hanging("SignToilet", 41f, 9.75f);
            Hanging("SignPool", 5.5f, 11.75f); Hanging("SignHall", 16.4f, 11.75f); Hanging("SignHall", 25.9f, 11.75f); Hanging("SignVillage", 37f, 11.75f);

            // Wall pictures between the openings
            Picture(signs, "Poster2", new Vector3(5.6f, 1.85f, 9.15f), Vector3.forward, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster6", new Vector3(13.2f, 1.85f, 9.15f), Vector3.forward, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster4", new Vector3(28.6f, 1.85f, 9.15f), Vector3.forward, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster1", new Vector3(39.3f, 1.85f, 9.15f), Vector3.forward, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster3", new Vector3(2.4f, 1.85f, 12.35f), Vector3.back, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster5", new Vector3(32.4f, 1.85f, 12.35f), Vector3.back, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster6", new Vector3(40.6f, 1.85f, 12.35f), Vector3.back, 0.68f, 0.94f, 0f, darkTrim);

            // Both ends: exit sign, and a vending machine that lights the far end
            Picture(signs, "Exit", new Vector3(0.16f, 2.6f, 10.75f), Vector3.right, 0.75f, 0.25f, 1.3f, darkTrim);
            Glimmer("ExitLight", new Vector3(0.7f, 2.5f, 10.75f), new Color(0.35f, 1f, 0.6f), 0.4f, 3f);
            Box("VendingBody", new Vector3(42.4f, 0.98f, 10.75f), new Vector3(0.78f, 1.92f, 1.1f), 0.03f, red);
            Solid("VendingCollider", new Vector3(42.4f, 1f, 10.75f), new Vector3(0.8f, 2f, 1.1f));
            Box("VendingWindow", new Vector3(42.005f, 1.25f, 10.62f), new Vector3(0.012f, 1.1f, 0.74f), 0f, Glow("VendingGlow", new Color(0.8f, 0.94f, 1f), 1.5f));
            var cans = new[] { red, Plain("CanGreen", new Color(0.1f, 0.4f, 0.22f), 0.3f, 0.6f), Plain("CanBlue", new Color(0.1f, 0.24f, 0.5f), 0.3f, 0.6f), Plain("CanGold", new Color(0.75f, 0.52f, 0.14f), 0.3f, 0.6f) };
            for (int i = 0; i < 24; i++)
                Turned("Can", new Vector3(41.965f, 0.78f + i / 6 * 0.27f, 10.33f + i % 6 * 0.117f), cans[i * 7 / 3 % 4],
                    new Vector2(0.028f, 0f), new Vector2(0.032f, 0.008f), new Vector2(0.032f, 0.105f), new Vector2(0.027f, 0.115f), new Vector2(0f, 0.115f));
            Box("VendingPanel", new Vector3(41.995f, 1.3f, 11.13f), new Vector3(0.03f, 0.5f, 0.16f), 0.006f, dark);
            Box("VendingSlot", new Vector3(41.995f, 0.4f, 10.62f), new Vector3(0.03f, 0.22f, 0.7f), 0.006f, dark);
            Glimmer("VendingLight", new Vector3(41.5f, 1.3f, 10.7f), new Color(0.75f, 0.9f, 1f), 1.1f, 4f);

            // Fire extinguishers and plants
            foreach (var p in new[] { new Vector3(8f, 0f, 12.2f), new Vector3(30.2f, 0f, 9.3f) })
            {
                Turned("Extinguisher", p, red, new Vector2(0f, 0f), new Vector2(0.075f, 0f), new Vector2(0.08f, 0.015f), new Vector2(0.08f, 0.4f),
                    new Vector2(0.06f, 0.46f), new Vector2(0.025f, 0.49f), new Vector2(0.025f, 0.53f), new Vector2(0f, 0.53f));
                Box("ExtinguisherHandle", p + new Vector3(0.03f, 0.55f, 0f), new Vector3(0.14f, 0.03f, 0.03f), 0.008f, dark);
            }
            Plant(new Vector3(7.8f, 0f, 9.45f), 1f, pot, soil, leaf, 21);
            Plant(new Vector3(19.5f, 0f, 12.1f), 1.05f, trim, soil, leaf, 22);
            Plant(new Vector3(34.95f, 0f, 12.1f), 1f, pot, soil, leaf, 24);

            // Balls that rolled out of the pool
            var ballColors = new[] { paints[0], paints[1], paints[2], paints[3] };
            foreach (var p in new[] { new Vector2(5.1f, 12.1f), new Vector2(6.2f, 11.6f), new Vector2(4.3f, 11.2f), new Vector2(9f, 11.9f), new Vector2(3.2f, 10.2f), new Vector2(11.6f, 10.1f) })
                Ball(room, new Vector3(p.x, 0.055f, p.y), 0.085f, ballColors[Mathf.RoundToInt(p.x * 7f) % 4]);
        }
    }
}
