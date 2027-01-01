using UnityEngine;
using static GhostFeedback.EditorTools.CafeKit;
using static GhostFeedback.EditorTools.CafeShapes;

namespace GhostFeedback.EditorTools
{
    /// <summary>Theater, arcade, storage and corridor props.</summary>
    public static partial class CafeDressing
    {
        private static void Theater(Transform cafe)
        {
            Material boards = Mat("StageBoards", textures, "Boards", new Color(1.1f, 0.85f, 0.66f), 1f);
            Material velvet = Plain("Velvet", new Color(0.42f, 0.035f, 0.05f), 0f, 0.28f), deep = Plain("VelvetDeep", new Color(0.2f, 0.02f, 0.04f), 0f, 0.22f);
            Material gold = Plain("Gold", new Color(0.85f, 0.62f, 0.24f), 0.9f, 0.6f), dark = Plain("DarkPlastic", new Color(0.06f, 0.065f, 0.07f), 0f, 0.55f);

            Box("StageTop", new Vector3(25.5f, 0.375f, 29.35f), new Vector3(4.9f, 0.06f, 2.76f), 0.015f, boards);
            Box("StageFront", new Vector3(25.5f, 0.17f, 28.02f), new Vector3(4.8f, 0.34f, 0.06f), 0.01f, darkTrim);
            foreach (float x in new[] { 23.1f, 27.9f }) Box("StageSide", new Vector3(x, 0.17f, 29.35f), new Vector3(0.06f, 0.34f, 2.66f), 0.01f, darkTrim);
            for (int i = 0; i < 9; i++)
            {
                float x = 23.5f + i * 0.5f;
                Box("FootlightCase", new Vector3(x, 0.44f, 28.12f), new Vector3(0.14f, 0.08f, 0.1f), 0.015f, dark);
                Ball(room, new Vector3(x, 0.455f, 28.17f), 0.065f, Glow("Footlight", new Color(1f, 0.7f, 0.36f), 2.2f));
            }

            // Curtains
            Curtain("BackCurtain", new Vector3(25.5f, 4.1f, 30.68f), 5.6f, 3.72f, 16, 0.07f, deep);
            foreach (float s in new[] { -1f, 1f })
            {
                Curtain("SideCurtain", new Vector3(25.5f + s * 2.35f, 4.1f, 28.45f), 1.15f, 3.7f, 5, 0.09f, velvet);
                Tube("TieBack", new[] { new Vector3(25.5f + s * 2.9f, 1.6f, 28.34f), new Vector3(25.5f + s * 2.35f, 1.5f, 28.28f), new Vector3(25.5f + s * 1.8f, 1.62f, 28.34f) }, 0.025f, gold, false, 8);
            }
            Curtain("Valance", new Vector3(25.5f, 4.3f, 28.3f), 6f, 0.7f, 18, 0.06f, velvet);
            Tube("Fringe", new[] { new Vector3(22.5f, 3.6f, 28.28f), new Vector3(28.5f, 3.6f, 28.28f) }, 0.022f, gold);
            Rod(room, new Vector3(22.4f, 4.32f, 28.35f), new Vector3(28.6f, 4.32f, 28.35f), 0.03f, metal);

            // Cardboard moon and stars on strings
            foreach (var p in new[] { new Vector3(24f, 3f, 30.1f), new Vector3(24.9f, 3.35f, 30.2f), new Vector3(25.8f, 2.8f, 30.1f), new Vector3(27f, 3.1f, 30.2f) })
            {
                Show("StageStar", Extrude(Star(0.2f), 0.02f), p, gold, room).transform.rotation = Quaternion.Euler(0f, 84f + p.x * 31f % 20f, 0f);
                Rod(room, p + Vector3.up * 0.19f, new Vector3(p.x, 4.5f, p.z), 0.003f, dark);
            }

            // Spot cans on a bar
            Rod(room, new Vector3(22.8f, 4.2f, 27f), new Vector3(28.2f, 4.2f, 27f), 0.025f, dark);
            for (int i = 0; i < 4; i++)
                Group("SpotCan", new Vector3(23.4f + i * 1.4f, 4.02f, 27f), Quaternion.Euler(-130f, i * 12f - 18f, 0f), () =>
                {
                    Turned("Can", Vector3.zero, dark, V(0f, -0.14f), V(0.08f, -0.13f), V(0.1f, 0f), V(0.11f, 0.16f), V(0.1f, 0.16f), V(0.09f, 0.1f));
                    Turned("Lens", Vector3.up * 0.1f, Glow("SpotLens", new Color(1f, 0.82f, 0.56f), 1.6f), V(0.095f, 0f), V(0f, 0.012f));
                });

            // Folding seats, numbered but never sold out
            Transform first = null;
            foreach (Transform chair in cafe)
            {
                Vector3 p = chair.position;
                if (chair.name != "Chair" || p.z < 25f) continue;
                if (first != null)
                {
                    Transform copy = Object.Instantiate(first, room);
                    copy.name = "TheaterSeat";
                    copy.position = new Vector3(p.x, 0f, p.z);
                    continue;
                }
                first = Group("TheaterSeat", new Vector3(p.x, 0f, p.z), 0f, () =>
                {
                    Box("Cushion", new Vector3(0f, 0.38f, 0.02f), new Vector3(0.44f, 0.12f, 0.42f), 0.05f, velvet);
                    Box("SeatPan", new Vector3(0f, 0.31f, 0.02f), new Vector3(0.4f, 0.04f, 0.38f), 0.012f, dark);
                    Box("BackRest", new Vector3(0f, 0.7f, -0.23f), new Vector3(0.44f, 0.56f, 0.1f), 0.045f, velvet).transform.localRotation = Quaternion.Euler(-9f, 0f, 0f);
                    Box("BackShell", new Vector3(0f, 0.68f, -0.28f), new Vector3(0.42f, 0.56f, 0.03f), 0.012f, dark).transform.localRotation = Quaternion.Euler(-9f, 0f, 0f);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        Box("SeatSide", new Vector3(s * 0.26f, 0.28f, -0.04f), new Vector3(0.04f, 0.56f, 0.32f), 0.015f, dark);
                        Box("ArmRest", new Vector3(s * 0.26f, 0.58f, -0.02f), new Vector3(0.07f, 0.04f, 0.4f), 0.017f, boards);
                    }
                });
            }
            Picture(signs, "Poster5", new Vector3(33.82f, 2f, 29.2f), Vector3.left, 0.72f, 1f, 0f, gold);
            Picture(signs, "Poster3", new Vector3(21.68f, 2f, 27.4f), Vector3.right, 0.72f, 1f, 0f, gold);
        }

        private static void Arcade()
        {
            var places = new[] { new Vector3(42.4f, 270f, 26f), new Vector3(42.4f, 270f, 27.1f), new Vector3(42.4f, 270f, 28.2f), new Vector3(42.4f, 270f, 29.3f),
                new Vector3(37.3f, 180f, 28.3f), new Vector3(38.4f, 180f, 28.3f), new Vector3(39.5f, 180f, 28.3f) };
            for (int i = 0; i < places.Length; i++) Cabinet(new Vector3(places[i].x, 0f, places[i].z), places[i].y, i);
            Glimmer("ScreenLight", new Vector3(41.5f, 1.3f, 26.6f), new Color(0.5f, 0.8f, 1f), 1.1f, 2.8f);
            Glimmer("ScreenLight", new Vector3(41.5f, 1.3f, 28.8f), new Color(1f, 0.55f, 0.8f), 1.1f, 2.8f);
            Glimmer("ScreenLight", new Vector3(38.4f, 1.3f, 27.3f), new Color(0.6f, 0.7f, 1f), 1.1f, 2.8f);
            ClawMachine(new Vector3(34.75f, 0f, 29.9f), 90f);

            Material pink = Glow("NeonPink", new Color(1f, 0.12f, 0.35f), 2.2f), aqua = Glow("NeonAqua", new Color(0.1f, 0.9f, 0.85f), 1.9f);
            Neon("PLAY", new Vector3(38.4f, 2.5f, 30.8f), Vector3.back, 0.5f, pink, aqua);
            foreach (float y in new[] { 2.9f, 2.96f })
                Tube("WallNeon", new[] { new Vector3(42.84f, y, 25.3f), new Vector3(42.84f, y, 30.7f) }, 0.014f, y > 2.93f ? pink : aqua, false, 6);
        }

        private static void Cabinet(Vector3 at, float yaw, int index)
        {
            Material paint = Mat("Cabinet" + index % 4, basics, "Plastic", new[] { new Color(0.56f, 0.12f, 0.28f), new Color(0.12f, 0.34f, 0.24f), new Color(0.36f, 0.16f, 0.5f), new Color(0.58f, 0.34f, 0.12f) }[index % 4], 0.6f, 0.75f);
            Material dark = Plain("DarkPlastic", new Color(0.06f, 0.065f, 0.07f), 0f, 0.55f), red = Plain("SignRed", new Color(0.78f, 0.14f, 0.14f), 0f, 0.5f);
            Group("ArcadeMachine", at, yaw, () =>
            {
                // Side view (depth, height); the player stands on the +Z side.
                var outline = new[] { V(-0.39f, 0.02f), V(0.34f, 0.02f), V(0.34f, 0.72f), V(0.43f, 0.8f), V(0.43f, 0.92f), V(0.22f, 1.02f), V(0.09f, 1.5f), V(0.3f, 1.6f), V(0.3f, 1.86f), V(-0.3f, 1.86f), V(-0.39f, 1.7f) };
                foreach (float s in new[] { -1f, 1f }) Show("SidePanel", Extrude(outline, 0.035f), new Vector3(s * 0.38f, 0f, 0f), paint, room);
                var inner = new[] { V(-0.37f, 0.06f), V(0.3f, 0.06f), V(0.3f, 0.73f), V(0.39f, 0.81f), V(0.39f, 0.88f), V(0.18f, 0.98f), V(0.05f, 1.48f), V(0.27f, 1.6f), V(0.27f, 1.83f), V(-0.3f, 1.83f), V(-0.37f, 1.7f) };
                Show("Inside", Extrude(inner, 0.73f), Vector3.zero, dark, room);

                int game = index % 4 + 1;
                Picture(signs, "Game" + game, new Vector3(0f, 1.235f, 0.117f), new Vector3(0f, 0.25f, 0.968f), 0.58f, 0.435f, 1.35f);
                Picture(signs, "Marquee" + game, new Vector3(0f, 1.715f, 0.262f), Vector3.forward, 0.71f, 0.174f, 1.5f);

                // Controls on the sloping panel
                Quaternion slope = Quaternion.Euler(25.5f, 0f, 0f);
                Group("Controls", new Vector3(0f, 0.935f, 0.29f), slope, () =>
                {
                    Rod(room, new Vector3(-0.2f, 0f, 0f), new Vector3(-0.2f, 0.08f, 0f), 0.007f, metal);
                    Ball(room, new Vector3(-0.2f, 0.095f, 0f), 0.042f, red);
                    Turned("StickBase", new Vector3(-0.2f, 0f, 0f), metal, V(0.035f, 0f), V(0.03f, 0.008f), V(0f, 0.01f));
                    for (int k = 0; k < 6; k++)
                        Turned("Button", new Vector3(0.06f + k % 3 * 0.075f, 0f, -0.03f + k / 3 * 0.07f), Glow("Button" + k % 3, new[] { new Color(1f, 0.3f, 0.3f), new Color(1f, 0.8f, 0.3f), new Color(0.4f, 0.8f, 1f) }[k % 3], 0.8f),
                            V(0.022f, 0f), V(0.022f, 0.012f), V(0.016f, 0.018f), V(0f, 0.019f));
                });
                // Coin door
                Box("CoinDoor", new Vector3(0f, 0.42f, 0.302f), new Vector3(0.34f, 0.4f, 0.014f), 0.006f, metal);
                foreach (float s in new[] { -1f, 1f })
                {
                    Box("CoinSlot", new Vector3(s * 0.08f, 0.5f, 0.312f), new Vector3(0.07f, 0.09f, 0.014f), 0.005f, dark);
                    Box("CoinLight", new Vector3(s * 0.08f, 0.515f, 0.32f), new Vector3(0.03f, 0.03f, 0.004f), 0f, Glow("CoinLight", new Color(1f, 0.25f, 0.15f), 1.3f));
                }
            });
        }

        // A claw machine full of toy heads
        private static void ClawMachine(Vector3 at, float yaw)
        {
            Material paint = Mat("SoftRedShell", basics, "Plastic", new Color(0.72f, 0.2f, 0.34f), 0.6f, 0.8f), dark = Plain("DarkPlastic", new Color(0.06f, 0.065f, 0.07f), 0f, 0.55f);
            Group("ClawMachine", at, yaw, () =>
            {
                Solid("ClawCollider", new Vector3(0f, 1f, 0f), new Vector3(1f, 2f, 1f));
                Box("Base", new Vector3(0f, 0.4f, 0f), new Vector3(1f, 0.8f, 1f), 0.04f, paint);
                Box("Head", new Vector3(0f, 1.93f, 0f), new Vector3(1f, 0.26f, 1f), 0.04f, paint);
                Picture(signs, "Marquee4", new Vector3(0f, 1.94f, 0.5f), Vector3.forward, 0.86f, 0.21f, 1.4f);
                foreach (float x in new[] { -0.47f, 0.47f })
                    foreach (float z in new[] { -0.47f, 0.47f }) Box("Post", new Vector3(x, 1.3f, z), new Vector3(0.05f, 1.04f, 0.05f), 0.012f, metal);
                Material glass = Glass("CaseGlass", new Color(0.8f, 0.92f, 0.94f, 0.16f));
                Box("Glass", new Vector3(0f, 1.3f, 0.47f), new Vector3(0.9f, 1f, 0.01f), 0f, glass);
                foreach (float x in new[] { -0.47f, 0.47f }) Box("Glass", new Vector3(x, 1.3f, 0f), new Vector3(0.01f, 1f, 0.9f), 0f, glass);
                Box("Back", new Vector3(0f, 1.3f, -0.47f), new Vector3(0.9f, 1f, 0.02f), 0f, Glow("ClawBack", new Color(0.55f, 0.4f, 0.85f), 0.5f));
                Box("Chute", new Vector3(-0.28f, 0.35f, 0.5f), new Vector3(0.26f, 0.26f, 0.02f), 0.01f, dark);

                var names = new[] { "FurMint", "FurRose", "FurHoney", "FurSky" };
                var tints = new[] { new Color(0.52f, 0.78f, 0.66f), new Color(0.9f, 0.6f, 0.62f), new Color(0.92f, 0.7f, 0.4f), new Color(0.56f, 0.72f, 0.88f) };
                Material eye = Plain("ButtonEye", new Color(0.02f, 0.018f, 0.018f), 0f, 0.88f);
                for (int i = 0; i < 16; i++)
                {
                    Material fur = Mat(names[i % 4], textures, "Fur", tints[i % 4], 0.25f, 0.6f);
                    var spot = new Vector3(-0.33f + i % 4 * 0.22f, 0.9f + i * 7 % 5 * 0.03f, -0.33f + i / 4 * 0.22f);
                    Group("ToyHead", spot, Quaternion.Euler(-i * 9 % 30, i * 47 % 80 - 40f, i * 13 % 40 - 20f), () =>
                    {
                        Ball(room, Vector3.zero, 0.22f, fur);
                        foreach (float s in new[] { -1f, 1f })
                        {
                            Ball(room, new Vector3(s * 0.08f, 0.09f, 0f), 0.08f, fur);
                            Ball(room, new Vector3(s * 0.045f, 0.025f, 0.098f), 0.028f, eye);
                        }
                    });
                }
                // Claw
                Rod(room, new Vector3(0.1f, 1.42f, 0.05f), new Vector3(0.1f, 1.8f, 0.05f), 0.008f, metal);
                Turned("ClawHub", new Vector3(0.1f, 1.36f, 0.05f), metal, V(0f, 0f), V(0.04f, 0.01f), V(0.04f, 0.06f), V(0f, 0.08f));
                for (int i = 0; i < 3; i++)
                {
                    float a = i * Mathf.PI * 2f / 3f;
                    Vector3 C(float r, float y) => new Vector3(0.1f + Mathf.Cos(a) * r, y, 0.05f + Mathf.Sin(a) * r);
                    Tube("ClawFinger", new[] { C(0.03f, 1.38f), C(0.1f, 1.34f), C(0.11f, 1.26f), C(0.04f, 1.2f) }, 0.008f, metal, false, 6);
                }
                Rod(room, new Vector3(0.2f, 0.8f, 0.52f), new Vector3(0.2f, 0.92f, 0.56f), 0.01f, metal);
                Ball(room, new Vector3(0.2f, 0.94f, 0.567f), 0.05f, dark);
            });
        }

        private static void Storage()
        {
            Material dark = Plain("DarkPlastic", new Color(0.06f, 0.065f, 0.07f), 0f, 0.55f);
            // Costume rail
            foreach (float x in new[] { 20.42f, 21.28f })
            {
                Rod(room, new Vector3(x, 0.08f, 30.3f), new Vector3(x, 1.78f, 30.3f), 0.016f, metal);
                Rod(room, new Vector3(x, 0.08f, 30.02f), new Vector3(x, 0.08f, 30.58f), 0.016f, metal);
                foreach (float z in new[] { 30.04f, 30.56f }) Ball(room, new Vector3(x, 0.04f, z), 0.07f, dark);
            }
            Rod(room, new Vector3(20.38f, 1.78f, 30.3f), new Vector3(21.32f, 1.78f, 30.3f), 0.016f, metal);
            var cloths = new[] { Mat("FurBrown", textures, "Fur", new Color(0.6f, 0.38f, 0.24f), 0.25f, 0.6f), Plain("CostumeRed", new Color(0.5f, 0.1f, 0.1f), 0f, 0.2f),
                Mat("FurMint", textures, "Fur", new Color(0.52f, 0.78f, 0.66f), 0.25f, 0.6f), Plain("CostumeBlue", new Color(0.14f, 0.2f, 0.38f), 0f, 0.2f), Mat("FurRose", textures, "Fur", new Color(0.9f, 0.6f, 0.62f), 0.25f, 0.6f) };
            for (int i = 0; i < 6; i++)
                Group("Costume", new Vector3(20.5f + i * 0.145f, 1.72f, 30.3f), 90f + i * 7 % 12 - 6f, () =>
                {
                    Curtain("Cloth", new Vector3(0f, -0.08f, 0f), 0.5f, 1.05f + i % 3 * 0.12f, 3, 0.03f, cloths[i % 5]);
                    foreach (float s in new[] { -1f, 1f }) Rod(room, Vector3.zero, new Vector3(s * 0.24f, -0.1f, 0f), 0.007f, metal);
                });

            // Boxes on the old crate, one open
            CardboardBox(new Vector3(15.2f, 0f, 27.7f), new Vector3(0.88f, 0.52f, 0.86f), 3f);
            CardboardBox(new Vector3(15.08f, 0.52f, 27.6f), new Vector3(0.6f, 0.4f, 0.56f), -11f, true);
            CardboardBox(new Vector3(15.1f, 0f, 28.5f), new Vector3(0.5f, 0.36f, 0.44f), 18f);
            Solid("BoxCollider", new Vector3(15.1f, 0.2f, 28.5f), new Vector3(0.5f, 0.4f, 0.5f));
            // A spare head looks out of the open box.
            Material fur = cloths[0], eye = Plain("ButtonEye", new Color(0.02f, 0.018f, 0.018f), 0f, 0.88f);
            Group("SpareHead", new Vector3(15.1f, 0.98f, 27.62f), 74f, () =>
            {
                Ball(room, Vector3.zero, 0.42f, fur);
                foreach (float s in new[] { -1f, 1f })
                {
                    Ball(room, new Vector3(s * 0.15f, 0.17f, 0f), 0.15f, fur);
                    Ball(room, new Vector3(s * 0.085f, 0.05f, 0.186f), 0.05f, eye);
                }
            });
        }

        private static void SideCorridors()
        {
            Picture(signs, "Poster2", new Vector3(14.33f, 1.9f, 17.6f), Vector3.left, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster4", new Vector3(11.17f, 1.9f, 14.2f), Vector3.right, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster1", new Vector3(27.67f, 1.9f, 14.8f), Vector3.right, 0.68f, 0.94f, 0f, darkTrim);
            Picture(signs, "Poster6", new Vector3(30.83f, 1.9f, 19.8f), Vector3.left, 0.68f, 0.94f, 0f, darkTrim);
        }

        private static void Pipes(float z, float side, float height, Material paint, Material second)
        {
            Tube("Pipe", new[] { new Vector3(0.2f, height, z), new Vector3(42.8f, height, z) }, 0.07f, paint);
            Tube("Pipe", new[] { new Vector3(0.2f, height - 0.03f, z + side * 0.17f), new Vector3(42.8f, height - 0.03f, z + side * 0.17f) }, 0.04f, second);
            for (int i = 0; i < 15; i++)
            {
                float x = 1.4f + i * 2.9f;
                Box("PipeClamp", new Vector3(x, height + 0.03f, z + side * 0.07f), new Vector3(0.05f, 0.2f, 0.36f), 0.012f, metal);
                Tube("PipeJoint", new[] { new Vector3(x + 1.1f, height, z), new Vector3(x + 1.24f, height, z) }, 0.085f, paint);
            }
        }

        private static void StaffCorridor()
        {
            Pipes(24.55f, -1f, 2.84f, Plain("PipeGrey", new Color(0.5f, 0.52f, 0.52f), 0.2f, 0.45f), Plain("PipeRed", new Color(0.5f, 0.12f, 0.1f), 0.1f, 0.45f));
            CardboardBox(new Vector3(42.3f, 0f, 23.08f), new Vector3(0.88f, 0.5f, 0.86f), -4f);
            CardboardBox(new Vector3(42.4f, 0.5f, 23.16f), new Vector3(0.6f, 0.42f, 0.56f), 14f);
            CardboardBox(new Vector3(42.45f, 0f, 24.2f), new Vector3(0.56f, 0.4f, 0.6f), 8f);
            Solid("BoxCollider", new Vector3(42.45f, 0.25f, 24.2f), new Vector3(0.6f, 0.5f, 0.6f));

            // Laundry cart
            Group("LaundryCart", new Vector3(21f, 0f, 22.05f), 4f, () =>
            {
                Material canvas = Plain("Canvas", new Color(0.62f, 0.58f, 0.48f), 0f, 0.1f);
                Box("Bag", new Vector3(0f, 0.5f, 0f), new Vector3(0.96f, 0.6f, 0.52f), 0.05f, canvas);
                foreach (float x in new[] { -0.48f, 0.48f })
                    foreach (float z in new[] { -0.26f, 0.26f })
                    {
                        Rod(room, new Vector3(x, 0.08f, z), new Vector3(x, 0.86f, z), 0.014f, metal);
                        Ball(room, new Vector3(x, 0.045f, z), 0.08f, darkTrim);
                    }
                foreach (float z in new[] { -0.26f, 0.26f }) Rod(room, new Vector3(-0.5f, 0.84f, z), new Vector3(0.5f, 0.84f, z), 0.014f, metal);
                foreach (float x in new[] { -0.5f, 0.5f }) Rod(room, new Vector3(x, 0.84f, -0.26f), new Vector3(x, 0.84f, 0.26f), 0.014f, metal);
                for (int i = 0; i < 6; i++)
                    Box("Cloth", new Vector3(-0.32f + i * 0.13f, 0.8f + i % 2 * 0.03f, i % 3 * 0.1f - 0.1f), new Vector3(0.26f, 0.12f, 0.24f), 0.055f, i % 2 == 0 ? trim : canvas).transform.localRotation = Quaternion.Euler(i * 7f, i * 40f, i * 5f);
                Solid("CartCollider", new Vector3(0f, 0.45f, 0f), new Vector3(1.05f, 0.9f, 0.6f));
            });
        }

        private static void BackstageCorridor()
        {
            Pipes(34.05f, -1f, 2.82f, Plain("PipeRust", new Color(0.34f, 0.2f, 0.14f), 0.3f, 0.3f), Plain("PipeGrey", new Color(0.5f, 0.52f, 0.52f), 0.2f, 0.45f));
            CardboardBox(new Vector3(9f, 0f, 34f), new Vector3(0.7f, 0.5f, 0.6f), 7f);
            CardboardBox(new Vector3(9.05f, 0.5f, 34f), new Vector3(0.5f, 0.34f, 0.46f), -12f);
            CardboardBox(new Vector3(33.6f, 0f, 34f), new Vector3(0.66f, 0.56f, 0.6f), -6f, true);
            foreach (float x in new[] { 9f, 33.6f }) Solid("BoxCollider", new Vector3(x, 0.4f, 34f), new Vector3(0.75f, 0.8f, 0.65f));
            // Forgotten stage scenery
            Material paint = Plain("SceneryCloud", new Color(0.72f, 0.74f, 0.76f), 0f, 0.15f);
            Show("SceneryStar", Extrude(Star(0.7f), 0.04f), new Vector3(24f, 0.62f, 34.18f), Plain("SceneryStar", new Color(0.76f, 0.58f, 0.2f), 0f, 0.15f), room).transform.rotation = Quaternion.Euler(0f, 90f, 8f);
            Box("SceneryBoard", new Vector3(25.2f, 0.75f, 34.2f), new Vector3(1.1f, 1.5f, 0.04f), 0.01f, paint).transform.rotation = Quaternion.Euler(8f, 0f, 0f);
        }
    }
}
