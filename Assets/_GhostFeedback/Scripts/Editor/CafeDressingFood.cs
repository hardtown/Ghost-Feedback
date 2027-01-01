using UnityEngine;
using static GhostFeedback.EditorTools.CafeKit;
using static GhostFeedback.EditorTools.CafeShapes;

namespace GhostFeedback.EditorTools
{
    /// <summary>Kitchen, cafe, party room B and restroom props.</summary>
    public static partial class CafeDressing
    {
        private static Vector2 V(float x, float y) => new Vector2(x, y);

        private static void Kitchen()
        {
            Material steel = Plain("Steel", new Color(0.66f, 0.67f, 0.68f), 0.9f, 0.62f);
            Material dark = Plain("DarkPlastic", new Color(0.06f, 0.065f, 0.07f), 0f, 0.55f);
            Material white = Plain("Ceramic", new Color(0.9f, 0.89f, 0.86f), 0f, 0.82f);
            Material enamel = Plain("Enamel", new Color(0.62f, 0.16f, 0.13f), 0f, 0.75f);
            Material wood = Mat("Boards", textures, "Boards", new Color(1.6f, 1.55f, 1.5f), 1f);
            Material hole = Plain("Inside", new Color(0.02f, 0.02f, 0.022f), 0f, 0.2f);

            // Counter along the west wall
            Box("Toe", new Vector3(0.46f, 0.05f, 3.5f), new Vector3(0.66f, 0.1f, 5.9f), 0f, dark);
            Box("Cabinet", new Vector3(0.49f, 0.48f, 3.5f), new Vector3(0.72f, 0.76f, 5.96f), 0.006f, steel);
            Box("CounterTop", new Vector3(0.51f, 0.885f, 3.5f), new Vector3(0.84f, 0.045f, 6.04f), 0.012f, steel);
            Box("Splash", new Vector3(0.15f, 1.05f, 3.5f), new Vector3(0.02f, 0.3f, 6f), 0.004f, steel);
            for (int i = 0; i < 8; i++)
            {
                float z = 0.5f + 0.375f + i * 0.75f;
                Box("CabinetDoor", new Vector3(0.858f, 0.48f, z), new Vector3(0.022f, 0.7f, 0.72f), 0.006f, i == 5 || i == 6 ? dark : steel);
                Box("Pull", new Vector3(0.895f, 0.76f, z), new Vector3(0.018f, 0.018f, 0.4f), 0.008f, metal);
            }

            // Sink
            Box("SinkHole", new Vector3(0.52f, 0.909f, 2f), new Vector3(0.5f, 0.006f, 0.72f), 0f, hole);
            foreach (float s in new[] { -1f, 1f })
            {
                Box("SinkRim", new Vector3(0.52f + s * 0.26f, 0.913f, 2f), new Vector3(0.03f, 0.014f, 0.78f), 0.006f, metal);
                Box("SinkRim", new Vector3(0.52f, 0.913f, 2f + s * 0.375f), new Vector3(0.52f, 0.014f, 0.03f), 0.006f, metal);
            }
            Tube("Tap", new[] { new Vector3(0.2f, 0.9f, 2f), new Vector3(0.2f, 1.2f, 2f), new Vector3(0.3f, 1.32f, 2f), new Vector3(0.44f, 1.25f, 2f), new Vector3(0.45f, 1.16f, 2f) }, 0.016f, metal);

            // Stove with pots, hood above
            Box("StoveTop", new Vector3(0.52f, 0.915f, 5f), new Vector3(0.7f, 0.016f, 1.4f), 0.005f, dark);
            for (int i = 0; i < 4; i++)
            {
                var at = new Vector3(0.36f + i % 2 * 0.33f, 0.923f, 4.65f + i / 2 * 0.7f);
                Turned("Burner", at, metal, V(0.12f, 0f), V(0.12f, 0.016f), V(0.1f, 0.016f), V(0.1f, 0.004f), V(0.04f, 0.004f), V(0.04f, 0.018f), V(0f, 0.018f));
                Turned("Knob", new Vector3(0.87f, 0.84f, 4.55f + i * 0.28f), enamel, V(0.026f, 0f), V(0.022f, 0.03f), V(0f, 0.032f)).transform.rotation = Quaternion.Euler(0f, 0f, -90f);
            }
            Pot(new Vector3(0.36f, 0.94f, 4.65f), 0.15f, 0.24f, steel, hole, metal);
            Pot(new Vector3(0.69f, 0.94f, 5.35f), 0.12f, 0.14f, enamel, hole, dark);
            Box("HoodLip", new Vector3(0.52f, 1.96f, 5f), new Vector3(0.78f, 0.1f, 1.7f), 0.01f, steel);
            Box("HoodBody", new Vector3(0.4f, 2.2f, 5f), new Vector3(0.54f, 0.4f, 1.3f), 0.05f, steel);
            Box("HoodPipe", new Vector3(0.34f, 2.7f, 5f), new Vector3(0.36f, 0.66f, 0.5f), 0.02f, steel);

            // Shelves with plates and jars
            foreach (float y in new[] { 1.55f, 2f })
            {
                Box("Shelf", new Vector3(0.3f, y, 2f), new Vector3(0.3f, 0.03f, 2.6f), 0.006f, wood);
                foreach (float z in new[] { 0.9f, 3.1f }) Box("Bracket", new Vector3(0.24f, y - 0.07f, z), new Vector3(0.2f, 0.11f, 0.02f), 0.004f, metal);
            }
            for (int i = 0; i < 9; i++)
            {
                Plate(new Vector3(0.3f, 1.567f + i % 3 * 0.016f, 0.95f + i / 3 * 0.3f), 0.11f, white);
                var jar = new Vector3(0.3f, 2.016f, 0.86f + i * 0.27f);
                Material food = Plain("Jar" + i % 4, new[] { new Color(0.72f, 0.5f, 0.26f), new Color(0.6f, 0.2f, 0.18f), new Color(0.84f, 0.78f, 0.64f), new Color(0.3f, 0.4f, 0.24f) }[i % 4], 0f, 0.86f);
                Turned("Jar", jar, food, V(0f, 0f), V(0.06f, 0f), V(0.066f, 0.02f), V(0.066f, 0.14f), V(0.05f, 0.16f));
                Turned("Lid", jar + Vector3.up * 0.16f, metal, V(0.056f, 0f), V(0.056f, 0.026f), V(0f, 0.028f));
            }
            for (int i = 0; i < 5; i++) Mug(new Vector3(0.3f, 1.567f, 1.95f + i * 0.2f), i % 2 == 0 ? enamel : white, 40f * i);

            // Work table in the middle
            Box("TableTop", new Vector3(3f, 0.885f, 3.5f), new Vector3(0.94f, 0.04f, 2.46f), 0.01f, steel);
            Box("TableShelf", new Vector3(3f, 0.25f, 3.5f), new Vector3(0.84f, 0.03f, 2.3f), 0.006f, steel);
            foreach (float x in new[] { 2.6f, 3.4f })
                foreach (float z in new[] { 2.36f, 4.64f }) Rod(room, new Vector3(x, 0f, z), new Vector3(x, 0.87f, z), 0.022f, metal);
            CardboardBox(new Vector3(3f, 0.265f, 2.9f), new Vector3(0.6f, 0.36f, 0.5f), 4f);
            Pot(new Vector3(2.9f, 0.265f, 3.9f), 0.19f, 0.28f, steel, hole, metal);
            Box("CuttingBoard", new Vector3(3.02f, 0.917f, 3f), new Vector3(0.36f, 0.024f, 0.52f), 0.01f, wood);
            Group("Knife", new Vector3(3.05f, 0.935f, 3.06f), 28f, () =>
            {
                Box("Blade", new Vector3(0f, 0f, 0.1f), new Vector3(0.036f, 0.003f, 0.22f), 0f, metal);
                Box("Handle", new Vector3(0f, 0.002f, -0.07f), new Vector3(0.026f, 0.016f, 0.12f), 0.007f, dark);
            });
            // Twelve cupcakes for one guest
            Box("CupcakeTray", new Vector3(3f, 0.913f, 4.1f), new Vector3(0.5f, 0.016f, 0.68f), 0.006f, metal);
            Material icing = Plain("Icing", new Color(0.86f, 0.5f, 0.56f), 0f, 0.5f), paper = Plain("CakePaper", new Color(0.9f, 0.84f, 0.7f), 0f, 0.2f);
            for (int i = 0; i < 11; i++)
            {
                var at = new Vector3(2.84f + i % 3 * 0.16f, 0.921f, 3.86f + i / 3 * 0.16f);
                Turned("CakeCup", at, paper, V(0.035f, 0f), V(0.05f, 0.05f));
                Turned("CakeIcing", at + Vector3.up * 0.048f, i % 4 == 1 ? paper : icing, V(0.054f, 0f), V(0.056f, 0.012f), V(0.042f, 0.034f), V(0.018f, 0.052f), V(0f, 0.056f));
            }

            // Pans hang over the table
            foreach (float x in new[] { 2.7f, 3.3f })
            {
                Rod(room, new Vector3(x, 2.25f, 2.5f), new Vector3(x, 2.25f, 4.5f), 0.014f, metal);
                foreach (float z in new[] { 2.55f, 4.45f }) Rod(room, new Vector3(x, 2.25f, z), new Vector3(x, 3f, z), 0.005f, dark);
            }
            for (int i = 0; i < 6; i++)
            {
                float size = 0.11f + i % 3 * 0.025f, x = i % 2 == 0 ? 2.7f : 3.3f, z = 2.75f + i * 0.3f;
                Group("HangingPan", new Vector3(x, 2.22f, z), i * 31f, () =>
                {
                    Box("PanHandle", new Vector3(0f, -0.1f, 0f), new Vector3(0.026f, 0.2f, 0.012f), 0.005f, dark);
                    Turned("Pan", new Vector3(0f, -0.2f - size, -0.015f), i % 2 == 0 ? dark : Plain("Copper", new Color(0.72f, 0.4f, 0.25f), 0.95f, 0.7f),
                        V(0f, 0f), V(size * 0.85f, 0f), V(size, 0.04f), V(size * 0.97f, 0.04f), V(size * 0.82f, 0.006f), V(0f, 0.006f)).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                });
            }

            // Tall fridge
            Box("FridgeBody", new Vector3(4.4f, 1.02f, 0.55f), new Vector3(0.9f, 1.96f, 0.8f), 0.02f, steel);
            foreach (float s in new[] { -1f, 1f })
            {
                Box("FridgeDoor", new Vector3(4.4f + s * 0.224f, 1.05f, 0.975f), new Vector3(0.436f, 1.86f, 0.05f), 0.014f, steel);
                Rod(room, new Vector3(4.4f + s * 0.045f, 0.8f, 1.035f), new Vector3(4.4f + s * 0.045f, 1.45f, 1.035f), 0.012f, metal);
            }
            Box("FridgeFoot", new Vector3(4.4f, 0.05f, 0.9f), new Vector3(0.86f, 0.09f, 0.06f), 0f, dark);
            Picture(signs, "Poster4", new Vector3(4.62f, 1.5f, 1.003f), Vector3.forward, 0.2f, 0.28f);
        }

        private static void Pot(Vector3 at, float radius, float height, Material body, Material inside, Material handle)
        {
            Turned("Pot", at, body, V(0f, 0f), V(radius, 0f), V(radius, height), V(radius + 0.01f, height + 0.006f), V(radius - 0.01f, height));
            Turned("PotInside", at + Vector3.up * (height * 0.7f), inside, V(radius - 0.004f, 0f), V(0f, 0.002f));
            foreach (float s in new[] { -1f, 1f })
                Box("PotHandle", at + new Vector3(0f, height * 0.8f, s * (radius + 0.03f)), new Vector3(0.09f, 0.018f, 0.06f), 0.008f, handle);
        }

        private static void Plate(Vector3 at, float radius, Material material) =>
            Turned("Plate", at, material, V(0f, 0f), V(radius * 0.6f, 0f), V(radius, 0.016f), V(radius * 0.98f, 0.019f), V(radius * 0.62f, 0.006f), V(0f, 0.006f));

        private static void Mug(Vector3 at, Material material, float yaw)
        {
            Group("Mug", at, yaw, () =>
            {
                Turned("Cup", Vector3.zero, material, V(0f, 0f), V(0.036f, 0f), V(0.04f, 0.09f), V(0.036f, 0.09f), V(0.033f, 0.012f), V(0f, 0.012f));
                Turned("Cocoa", Vector3.up * 0.07f, Plain("Cocoa", new Color(0.12f, 0.06f, 0.035f), 0f, 0.8f), V(0.036f, 0f), V(0f, 0.001f));
                Tube("MugHandle", new[] { new Vector3(0.038f, 0.072f, 0f), new Vector3(0.066f, 0.06f, 0f), new Vector3(0.062f, 0.03f, 0f), new Vector3(0.037f, 0.022f, 0f) }, 0.006f, material, false, 8);
            });
        }

        private static void CakeSlice(Vector3 at, float yaw, Material cake, Material icing)
        {
            Group("CakeSlice", at, yaw, () =>
            {
                var wedge = new[] { V(-0.06f, -0.045f), V(0.07f, 0f), V(-0.06f, 0.045f) };
                Show("Sponge", Extrude(wedge, 0.06f), new Vector3(0f, 0.03f, 0f), cake, room).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                Show("Cream", Extrude(wedge, 0.014f), new Vector3(0f, 0.067f, 0f), icing, room).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                Ball(room, new Vector3(0f, 0.085f, -0.035f), 0.026f, Plain("Cherry", new Color(0.62f, 0.04f, 0.06f), 0f, 0.85f));
            });
        }

        private static void CafeRoom()
        {
            Material wood = Mat("Boards", textures, "Boards", new Color(1.6f, 1.55f, 1.5f), 1f);
            Material stone = Mat("CounterTop", textures, "Terrazzo", new Color(1.1f, 1.1f, 1.1f), 1.2f);
            Material white = Plain("Ceramic", new Color(0.9f, 0.89f, 0.86f), 0f, 0.82f);
            Material dark = Plain("DarkPlastic", new Color(0.06f, 0.065f, 0.07f), 0f, 0.55f);
            Material teal = Mat("LobbyTeal", basics, "Plastic", new Color(0.22f, 0.44f, 0.45f), 0.6f, 0.7f);
            Material coral = Plain("ChairCoral", new Color(0.78f, 0.32f, 0.25f), 0f, 0.6f), mustard = Plain("Mustard", new Color(0.8f, 0.58f, 0.2f), 0f, 0.4f);
            Material sponge = Plain("Sponge", new Color(0.76f, 0.55f, 0.32f), 0f, 0.1f), icing = Plain("Icing", new Color(0.86f, 0.5f, 0.56f), 0f, 0.5f);
            Material bulb = Glow("PendantBulb", new Color(1f, 0.78f, 0.48f), 2.6f);

            var tables = new[] { new Vector3(7.5f, 0f, 2f), new Vector3(11.88f, 0f, 2f), new Vector3(7.5f, 0f, 5f), new Vector3(11.53f, 0f, 4.2f) };
            var seats = new[] { new[] { 6.75f, 8.25f }, new[] { 10.75f, 13.19f }, new[] { 6.75f, 8.25f }, new[] { 10.55f, 12.84f } };
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = tables[i];
                Turned("TableFoot", p, dark, V(0.28f, 0f), V(0.28f, 0.02f), V(0.05f, 0.05f), V(0.035f, 0.09f), V(0.035f, 0.68f), V(0.12f, 0.7f));
                Turned("TableTop", p + Vector3.up * 0.7f, stone, V(0f, 0f), V(0.43f, 0f), V(0.45f, 0.01f), V(0.45f, 0.035f), V(0.44f, 0.042f), V(0f, 0.042f));
                for (int s = 0; s < 2; s++)
                    PartyRoomRealism.Chair(new Vector3(seats[i][s], 0f, p.z), (s == 0 ? 90f : -90f) + i * 13 % 9 - 4f, i % 2 == 0 ? coral : teal, metal);

                Vector3 top = p + Vector3.up * 0.743f;
                Plate(top + new Vector3(-0.22f, 0f, 0.05f), 0.1f, white);
                if (i != 2) CakeSlice(top + new Vector3(-0.22f, 0.007f, 0.05f), 40f + i * 70f, sponge, icing);
                Mug(top + new Vector3(0.24f, 0f, -0.1f), i % 2 == 0 ? mustard : white, i * 50f);
                Box("Napkins", top + new Vector3(0.02f, 0.04f, 0.25f), new Vector3(0.11f, 0.08f, 0.06f), 0.006f, metal);

                // Low pendant lamp
                Vector3 lamp = p + Vector3.up * 1.95f;
                Rod(room, lamp + Vector3.up * 0.2f, p + Vector3.up * 3.3f, 0.006f, dark);
                Turned("Shade", lamp, i % 2 == 0 ? coral : teal, V(0.215f, 0f), V(0.22f, 0f), V(0.17f, 0.1f), V(0.06f, 0.18f), V(0.03f, 0.23f), V(0f, 0.235f));
                Turned("ShadeInside", lamp + Vector3.up * 0.004f, white, V(0.05f, 0.165f), V(0.165f, 0.095f), V(0.212f, 0f));
                Ball(room, lamp + Vector3.up * 0.06f, 0.1f, bulb);
            }

            // Cake counter with the big menu above it
            Solid("CafeCounter", new Vector3(5.52f, 0.65f, 3.2f), new Vector3(0.7f, 1.3f, 2.7f));
            Box("CounterBody", new Vector3(5.5f, 0.45f, 3.2f), new Vector3(0.62f, 0.9f, 2.64f), 0.015f, wood);
            Box("CounterStripe", new Vector3(5.82f, 0.62f, 3.2f), new Vector3(0.025f, 0.14f, 2.5f), 0.008f, coral);
            Box("CounterKick", new Vector3(5.8f, 0.06f, 3.2f), new Vector3(0.05f, 0.12f, 2.6f), 0.004f, darkTrim);
            Box("CounterTop", new Vector3(5.52f, 0.92f, 3.2f), new Vector3(0.72f, 0.045f, 2.74f), 0.015f, stone);
            for (int i = 0; i < 6; i++)
            {
                var at = new Vector3(5.52f, 0.95f, 2.25f + i * 0.26f);
                Plate(at, 0.1f, white);
                CakeSlice(at + Vector3.up * 0.007f, 90f + i * 11f, sponge, i % 2 == 0 ? icing : white);
            }
            Material glass = Glass("CaseGlass", new Color(0.8f, 0.92f, 0.94f, 0.16f));
            Box("CaseFront", new Vector3(5.78f, 1.13f, 2.9f), new Vector3(0.01f, 0.36f, 1.66f), 0f, glass);
            Box("CaseTop", new Vector3(5.52f, 1.315f, 2.9f), new Vector3(0.54f, 0.014f, 1.7f), 0.005f, metal);
            foreach (float x in new[] { 5.27f, 5.77f })
                foreach (float z in new[] { 2.07f, 3.73f }) Rod(room, new Vector3(x, 0.94f, z), new Vector3(x, 1.31f, z), 0.008f, metal);
            // Till
            Box("Till", new Vector3(5.52f, 1.02f, 4.2f), new Vector3(0.34f, 0.15f, 0.36f), 0.02f, dark);
            Box("TillScreen", new Vector3(5.46f, 1.2f, 4.2f), new Vector3(0.03f, 0.2f, 0.28f), 0.008f, dark).transform.rotation = Quaternion.Euler(0f, 0f, 14f);
            Picture(signs, "Menu", new Vector3(5.19f, 2.25f, 3.2f), Vector3.right, 2.4f, 1.35f, 0f, darkTrim);

            Material pot = Plain("PotClay", new Color(0.62f, 0.34f, 0.24f), 0f, 0.25f), soil = Plain("Soil", new Color(0.08f, 0.055f, 0.04f), 0f, 0.05f), leaf = Plain("LeafGreen", new Color(0.16f, 0.3f, 0.13f), 0f, 0.45f);
            Plant(new Vector3(15f, 0f, 0.5f), 1.1f, pot, soil, leaf, 21);
            Plant(new Vector3(5.6f, 0f, 0.55f), 0.9f, pot, soil, leaf, 33);
            Picture(signs, "Poster3", new Vector3(9.7f, 1.95f, 0.17f), Vector3.forward, 0.68f, 0.94f, 0f, darkTrim);
        }

        private static void PartyB(Transform cafe)
        {
            foreach (Transform item in cafe)
                if ((item.name == "Balloon" || item.name == "String") && item.position.x > 34f) Hide(item);
            PartyRoomRealism.Table(basics, metal, 36.5f);
            PartyRoomRealism.Balloons(34.35f, 0.53f);
            var shells = new[] { Plain("ChairCoral", new Color(0.78f, 0.32f, 0.25f), 0f, 0.6f), Plain("ChairSky", new Color(0.3f, 0.5f, 0.68f), 0f, 0.6f), Plain("Mustard", new Color(0.8f, 0.58f, 0.2f), 0f, 0.4f) };
            for (int i = 0; i < 6; i++)
                PartyRoomRealism.Chair(new Vector3(i % 2 == 0 ? 35.45f : 37.55f, 0f, 3.7f + i / 2 * 1.3f), i % 2 == 0 ? 90f : -90f, shells[i % 3], metal);
            // Presents nobody opened
            for (int i = 0; i < 5; i++)
            {
                float size = 0.3f + i * 3 % 4 * 0.06f;
                var at = new Vector3(38.45f, size / 2f, 7.9f - i * 0.48f);
                Group("Present", at, i * 23 % 30 - 12f, () =>
                {
                    Box("Wrap", Vector3.zero, Vector3.one * size, 0.006f, shells[i % 3]);
                    Box("Ribbon", Vector3.zero, new Vector3(0.05f, size + 0.008f, size + 0.008f), 0.003f, trim);
                    Box("Ribbon", Vector3.zero, new Vector3(size + 0.008f, size + 0.008f, 0.05f), 0.003f, trim);
                    foreach (float s in new[] { -1f, 1f })
                        Box("Bow", new Vector3(s * 0.05f, size / 2f + 0.03f, 0f), new Vector3(0.1f, 0.05f, 0.05f), 0.022f, trim).transform.localRotation = Quaternion.Euler(0f, 0f, s * 24f);
                });
            }
            Picture(signs, "Poster2", new Vector3(38.84f, 1.9f, 4.4f), Vector3.left, 0.68f, 0.94f, 0f, darkTrim);
        }

        private static void Restroom()
        {
            Material white = Plain("Ceramic", new Color(0.9f, 0.89f, 0.86f), 0f, 0.82f);
            Material panel = Mat("StallPanel", basics, "Plastic", new Color(0.86f, 0.6f, 0.34f), 0.6f, 0.7f);
            Material hole = Plain("Inside", new Color(0.02f, 0.02f, 0.022f), 0f, 0.2f);
            Material water = Plain("Water", new Color(0.12f, 0.2f, 0.2f), 0f, 0.96f);

            foreach (float x in new[] { 40.3f, 41.7f })
            {
                Box("Partition", new Vector3(x, 1.08f, 1f), new Vector3(0.04f, 1.8f, 1.76f), 0.012f, panel);
                foreach (float z in new[] { 0.4f, 1.8f }) Rod(room, new Vector3(x, 0f, z), new Vector3(x, 0.19f, z), 0.016f, metal);
            }
            Rod(room, new Vector3(39.15f, 2.02f, 1.86f), new Vector3(42.85f, 2.02f, 1.86f), 0.018f, metal);
            // Doors stand open, the middle one only a little.
            var hinges = new[] { 39.2f, 40.34f, 41.74f };
            var angles = new[] { 78f, 14f, 84f };
            for (int i = 0; i < 3; i++)
                Group("StallDoor", new Vector3(hinges[i], 0f, 1.86f), angles[i], () =>
                {
                    Box("Door", new Vector3(0.5f, 1.08f, 0f), new Vector3(0.98f, 1.7f, 0.03f), 0.01f, panel);
                    Ball(room, new Vector3(0.92f, 1f, 0.03f), 0.04f, metal);
                });
            Solid("StallDoorCollider", new Vector3(41f, 1f, 1.9f), new Vector3(1.3f, 2f, 0.06f));

            foreach (float x in new[] { 39.7f, 41f, 42.3f })
            {
                Group("Toilet", new Vector3(x, 0f, 0.56f), 0f, () =>
                {
                    Transform bowl = Group("Bowl", Vector3.zero, 0f, () =>
                    {
                        Turned("Base", Vector3.zero, white, V(0.11f, 0f), V(0.1f, 0.05f), V(0.09f, 0.14f), V(0.15f, 0.26f), V(0.165f, 0.31f), V(0.13f, 0.315f), V(0.11f, 0.25f));
                        Turned("Seat", Vector3.up * 0.315f, white, V(0.11f, 0f), V(0.172f, 0f), V(0.175f, 0.014f), V(0.16f, 0.024f), V(0.115f, 0.02f), V(0.11f, 0f));
                        Turned("Water", Vector3.up * 0.24f, water, V(0.13f, 0f), V(0f, 0.001f));
                    });
                    bowl.localScale = new Vector3(1f, 1f, 1.25f);
                    Box("Tank", new Vector3(0f, 0.5f, -0.3f), new Vector3(0.36f, 0.34f, 0.16f), 0.035f, white);
                    Box("TankLid", new Vector3(0f, 0.685f, -0.3f), new Vector3(0.38f, 0.035f, 0.18f), 0.014f, white);
                    Box("Lid", new Vector3(0f, 0.48f, -0.195f), new Vector3(0.33f, 0.34f, 0.02f), 0.009f, white);
                    Box("Flush", new Vector3(-0.12f, 0.6f, -0.212f), new Vector3(0.06f, 0.018f, 0.025f), 0.007f, metal);
                });
                Turned("PaperRoll", new Vector3(x + 0.48f, 0.62f, 0.7f), Plain("Card", new Color(0.93f, 0.92f, 0.89f), 0f, 0.25f), V(0.02f, 0f), V(0.055f, 0f), V(0.055f, 0.1f), V(0.02f, 0.1f)).transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            }

            // Low sinks for children, tall mirror
            Box("SinkCabinet", new Vector3(42.62f, 0.33f, 5.5f), new Vector3(0.46f, 0.64f, 2.34f), 0.012f, panel);
            Box("SinkTop", new Vector3(42.6f, 0.68f, 5.5f), new Vector3(0.56f, 0.05f, 2.44f), 0.016f, white);
            for (int i = 0; i < 3; i++)
            {
                float z = 4.75f + i * 0.75f;
                Turned("Basin", new Vector3(42.57f, 0.7f, z), white, V(0.17f, 0f), V(0.2f, 0.04f), V(0.21f, 0.07f), V(0.2f, 0.075f), V(0.17f, 0.03f), V(0.05f, 0.012f), V(0f, 0.012f));
                Turned("Drain", new Vector3(42.57f, 0.713f, z), hole, V(0.022f, 0f), V(0f, 0.002f));
                Tube("Tap", new[] { new Vector3(42.82f, 0.7f, z), new Vector3(42.82f, 0.9f, z), new Vector3(42.76f, 0.95f, z), new Vector3(42.67f, 0.9f, z) }, 0.013f, metal);
            }
            Box("Mirror", new Vector3(42.79f, 1.65f, 5.5f), new Vector3(0.016f, 1.1f, 2.3f), 0f, Plain("Mirror", new Color(0.82f, 0.86f, 0.88f), 1f, 0.97f));
            foreach (float s in new[] { -1f, 1f })
            {
                Box("MirrorFrame", new Vector3(42.785f, 1.65f + s * 0.57f, 5.5f), new Vector3(0.035f, 0.05f, 2.4f), 0.008f, darkTrim);
                Box("MirrorFrame", new Vector3(42.785f, 1.65f, 5.5f + s * 1.17f), new Vector3(0.035f, 1.14f, 0.05f), 0.008f, darkTrim);
            }
            Picture(signs, "Poster6", new Vector3(39.18f, 1.8f, 5.5f), Vector3.right, 0.6f, 0.83f, 0f, darkTrim);
            // Mop and bucket
            Turned("Bucket", new Vector3(39.5f, 0f, 3f), Plain("ChairSky", new Color(0.3f, 0.5f, 0.68f), 0f, 0.6f), V(0f, 0f), V(0.13f, 0f), V(0.17f, 0.28f), V(0.16f, 0.28f), V(0.125f, 0.02f), V(0f, 0.02f));
            Rod(room, new Vector3(39.52f, 0.05f, 3.02f), new Vector3(39.2f, 1.5f, 3.15f), 0.014f, trim);
        }
    }
}
