using System.Collections.Generic;
using UnityEngine;
using static GhostFeedback.EditorTools.CafeKit;
using static GhostFeedback.EditorTools.CafeShapes;

namespace GhostFeedback.EditorTools
{
    /// <summary>Ball pit, play hall, mini village and maze props.</summary>
    public static partial class CafeDressing
    {
        private static Material[] Vinyls() => new[]
        {
            Mat("SoftRed", basics, "Vinyl", new Color(0.8f, 0.24f, 0.22f), 0.5f), Mat("SoftYellow", basics, "Vinyl", new Color(1.15f, 0.84f, 0.26f), 0.5f),
            Mat("SoftBlue", basics, "Vinyl", new Color(0.24f, 0.46f, 0.7f), 0.5f), Mat("SoftGreen", basics, "Vinyl", new Color(0.36f, 0.62f, 0.4f), 0.5f)
        };

        private static void PlayHall()
        {
            Material[] soft = Vinyls();
            Material red = soft[0], yellow = soft[1], blue = soft[2], green = soft[3];
            Material plastic = Plain("SlidePlastic", new Color(0.84f, 0.2f, 0.16f), 0f, 0.82f), tube = Plain("TubePlastic", new Color(0.93f, 0.66f, 0.13f), 0f, 0.8f);
            Material net = Net(textures, new Color(0.95f, 0.9f, 0.8f)), hole = Plain("Inside", new Color(0.02f, 0.02f, 0.022f), 0f, 0.2f);

            // Padded frame
            foreach (float x in new[] { 18f, 21f, 24f })
                foreach (float z in new[] { 16.5f, 20.5f })
                    for (int i = 0; i < 3; i++)
                        Tube("TowerPost", new[] { new Vector3(x, i * 1.5f, z), new Vector3(x, i * 1.5f + 1.49f, z) }, 0.1f, soft[(i + (int)x) % 3]);
            foreach (float y in new[] { 2.6f, 4.45f })
            {
                foreach (float z in new[] { 16.5f, 20.5f })
                    if (y > 3f || z > 20f) Tube("TowerBeam", new[] { new Vector3(18f, y, z), new Vector3(24f, y, z) }, 0.065f, y > 3f ? blue : yellow);
                foreach (float x in new[] { 18f, 24f })
                    Tube("TowerBeam", new[] { new Vector3(x, y, 16.5f), new Vector3(x, y, 20.5f) }, 0.065f, y > 3f ? blue : yellow);
            }
            Tube("TowerBeam", new[] { new Vector3(19.75f, 2.6f, 16.5f), new Vector3(22.25f, 2.6f, 16.5f) }, 0.065f, yellow);

            // Safety nets, open where the stairs and slide begin
            Vector3 up = Vector3.up * 2.75f;
            Sheet("Net", new Vector3(18f, 1.7f, 16.5f), Vector3.forward * 4f, up, net);
            Sheet("Net", new Vector3(24f, 1.7f, 16.5f), Vector3.forward * 4f, up, net);
            Sheet("Net", new Vector3(18f, 1.7f, 20.5f), Vector3.right * 6f, up, net);
            Sheet("Net", new Vector3(19.75f, 1.7f, 16.5f), Vector3.right * 2.5f, up, net);
            Sheet("Net", new Vector3(18f, 3.1f, 18.1f), Vector3.right * 2.4f, Vector3.up * 1.35f, net);

            // Decks
            Box("Deck", new Vector3(21f, 1.6f, 18.5f), new Vector3(6f, 0.2f, 4f), 0.03f, blue);
            Box("DeckEdge", new Vector3(21f, 1.6f, 16.47f), new Vector3(6.06f, 0.24f, 0.08f), 0.03f, yellow);
            Box("TopBlock", new Vector3(19.2f, 2.38f, 19.3f), new Vector3(2.38f, 1.34f, 2.38f), 0.06f, red);
            Box("TopMat", new Vector3(19.2f, 3.06f, 19.3f), new Vector3(2.42f, 0.09f, 2.42f), 0.035f, yellow);
            foreach (float x in new[] { 18.65f, 19.75f }) Porthole(new Vector3(x, 2.42f, 18.1f), Vector3.back, 0.24f, yellow, hole);

            // Padded walls under the deck
            for (int i = 0; i < 5; i++)
                foreach (float z in new[] { 16.58f, 20.52f })
                {
                    var at = new Vector3(18.6f + i * 1.2f, 0.75f, z);
                    Box("TowerPad", at, new Vector3(1.17f, 1.47f, 0.12f), 0.045f, soft[(i + (z > 18f ? 2 : 0)) % 4]);
                    if (i % 2 == 0 && z < 18f) Porthole(at + new Vector3(0f, 0.05f, -0.06f), Vector3.back, 0.27f, trim, hole);
                }
            for (int i = 0; i < 4; i++)
                foreach (float x in new[] { 18f, 24f })
                    Box("TowerPad", new Vector3(x, 0.75f, 17f + i), new Vector3(0.12f, 1.47f, 0.97f), 0.045f, soft[(i + (x > 20f ? 1 : 3)) % 4]);

            // Soft steps over the two ramps
            for (int i = 0; i < 7; i++)
            {
                float height = 1.7f * (i + 0.6f) / 7f;
                Box("Step", new Vector3(19f, height / 2f, 13.62f + i * 0.45f), new Vector3(1.4f, height, 0.46f), 0.035f, soft[i % 4]);
            }
            for (int i = 0; i < 6; i++)
            {
                float height = 1.4f * (i + 0.6f) / 6f;
                Box("Step", new Vector3(22.85f - i * 0.46f, 1.7f + height / 2f, 19.4f), new Vector3(0.47f, height, 1.3f), 0.035f, soft[(i + 2) % 4]);
            }

            // Slide
            var bed = new[] { V(16.6f, 1.74f), V(16.2f, 1.66f), V(15.6f, 1.34f), V(14.4f, 0.64f), V(13.7f, 0.24f), V(13.2f, 0.1f), V(12.95f, 0.1f),
                V(12.95f, 0.03f), V(13.25f, 0.03f), V(13.75f, 0.17f), V(14.45f, 0.57f), V(15.65f, 1.27f), V(16.22f, 1.59f), V(16.6f, 1.67f) };
            Show("SlideBed", Extrude(bed, 1.24f), new Vector3(23f, 0f, 0f), plastic, room);
            foreach (float s in new[] { -0.64f, 0.64f })
            {
                Vector3 P(float z, float y) => new Vector3(23f + s, y, z);
                Tube("SlideSide", new[] { P(16.6f, 1.9f), P(16.2f, 1.8f), P(15.6f, 1.48f), P(14.4f, 0.78f), P(13.7f, 0.38f), P(13.2f, 0.2f), P(12.95f, 0.14f) }, 0.085f, yellow);
            }
            Box("SlideMat", new Vector3(23f, 0.035f, 12.98f), new Vector3(1.6f, 0.05f, 0.5f), 0.02f, green);

            // Tube slide out of the top deck. Dark inside.
            var path = new[] { new Vector3(18.1f, 3.62f, 19.5f), new Vector3(17.3f, 3.5f, 19.5f), new Vector3(16.5f, 3f, 19f), new Vector3(16.2f, 2.2f, 17.9f), new Vector3(16.5f, 1.4f, 16.8f), new Vector3(16.8f, 0.75f, 15.9f), new Vector3(16.8f, 0.5f, 15.1f) };
            Tube("TubeSlide", path, 0.43f, tube, true, 20);
            for (int i = 1; i < path.Length; i++)
            {
                Vector3 along = (path[Mathf.Min(i + 1, path.Length - 1)] - path[i - 1]).normalized;
                Turned("TubeRing", path[i], i == path.Length - 1 ? red : tube, V(0.4f, -0.05f), V(0.47f, -0.05f), V(0.48f, -0.03f), V(0.48f, 0.03f), V(0.47f, 0.05f), V(0.4f, 0.05f))
                    .transform.rotation = Quaternion.FromToRotation(Vector3.up, along);
            }
            foreach (Vector3 foot in new[] { path[2], path[4] }) Tube("TubeLeg", new[] { new Vector3(foot.x, 0f, foot.z), foot + Vector3.down * 0.4f }, 0.05f, blue);
            Solid("TubeSlideCollider", new Vector3(16.7f, 0.7f, 16f), new Vector3(0.95f, 1.4f, 2f));
            Solid("TubeSlideCollider", new Vector3(16.4f, 1f, 18.2f), new Vector3(0.9f, 2f, 2.2f));

            // Loose foam blocks in the corner
            var blocks = new[] { new Vector3(26.9f, 0.25f, 20.7f), new Vector3(26.3f, 0.25f, 20.8f), new Vector3(26.9f, 0.75f, 20.7f), new Vector3(26.95f, 0.25f, 20.05f), new Vector3(25.6f, 0.25f, 20.2f) };
            for (int i = 0; i < blocks.Length; i++)
                Box("FoamBlock", blocks[i], Vector3.one * 0.5f, 0.04f, soft[i % 4]).transform.rotation = Quaternion.Euler(0f, i * 17f % 25f - 8f, 0f);
            Solid("FoamCollider", new Vector3(26.7f, 0.5f, 20.6f), new Vector3(1.2f, 1f, 1.5f));
            Turned("FoamRoll", new Vector3(25f, 0.24f, 20.9f), red, V(0f, 0f), V(0.2f, 0f), V(0.24f, 0.04f), V(0.24f, 0.86f), V(0.2f, 0.9f), V(0f, 0.9f)).transform.rotation = Quaternion.Euler(0f, 24f, 90f);
        }

        private static void Porthole(Vector3 centre, Vector3 facing, float radius, Material ring, Material inside)
        {
            Group("Porthole", centre, Quaternion.FromToRotation(Vector3.up, facing), () =>
            {
                Turned("Ring", Vector3.zero, ring, V(radius + 0.05f, -0.02f), V(radius + 0.05f, 0.02f), V(radius + 0.025f, 0.04f), V(radius, 0.02f), V(radius, 0f));
                Turned("Dark", Vector3.zero, inside, V(radius, 0.004f), V(0f, 0.005f));
            });
        }

        private static void BallPit(Transform cafe)
        {
            Material[] soft = Vinyls();
            Transform pit = cafe.Find("GrandBallPit");
            foreach (Transform part in pit) Hide(part);

            Box("PitWall", new Vector3(4.8f, 0.3f, 14.2f), new Vector3(8.44f, 0.62f, 0.34f), 0.09f, soft[1]);
            Box("PitWall", new Vector3(4.8f, 0.3f, 19.8f), new Vector3(8.44f, 0.62f, 0.34f), 0.09f, soft[2]);
            Box("PitWall", new Vector3(0.75f, 0.3f, 17f), new Vector3(0.34f, 0.62f, 5.5f), 0.09f, soft[3]);
            foreach (float z in new[] { 15.25f, 18.75f }) Box("PitWall", new Vector3(8.85f, 0.3f, z), new Vector3(0.34f, 0.62f, 2.14f), 0.09f, soft[0]);
            Box("PitFloor", new Vector3(4.8f, 0.12f, 17f), new Vector3(7.8f, 0.24f, 5.3f), 0f, Plain("PitDark", new Color(0.05f, 0.09f, 0.14f), 0f, 0.2f));

            // Hundreds of balls, joined into one mesh per colour
            var colors = new[] { new Color(0.78f, 0.15f, 0.16f), new Color(0.92f, 0.66f, 0.12f), new Color(0.14f, 0.38f, 0.7f), new Color(0.2f, 0.56f, 0.34f), new Color(0.88f, 0.84f, 0.76f) };
            var groups = new List<Vector3>[5];
            for (int i = 0; i < 5; i++) groups[i] = new List<Vector3>();
            var random = new System.Random(11);
            float Range(float a, float b) => a + (float)random.NextDouble() * (b - a);
            int row = 0;
            for (float z = 14.5f; z < 19.55f; z += 0.172f, row++)
                for (float x = 1.06f + row % 2 * 0.1f; x < 8.6f; x += 0.2f)
                    groups[random.Next(5)].Add(new Vector3(x + Range(-0.03f, 0.03f), Range(0.27f, 0.4f), z + Range(-0.03f, 0.03f)));
            // A few escaped through the gap.
            for (int i = 0; i < 14; i++) groups[i % 5].Add(new Vector3(Range(8.9f, 10.6f), 0.1f, Range(15.6f, 18.4f)));
            for (int i = 0; i < 5; i++) Show("PitBalls", Balls(groups[i], 0.1f), Vector3.zero, Plain("PitBall" + i, colors[i], 0f, 0.72f), room);

            Octopus(new Vector3(4.8f, 0f, 17f));
            foreach (var p in new[] { new Vector3(2.2f, 3.2f, 15f), new Vector3(7.3f, 3.4f, 15.6f), new Vector3(2.9f, 3.5f, 19f), new Vector3(7.1f, 3.1f, 18.9f) }) Jellyfish(p);
        }

        private static Mesh Balls(List<Vector3> centres, float radius)
        {
            const int rings = 7, sides = 11;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            foreach (Vector3 centre in centres)
            {
                int first = vertices.Count;
                for (int r = 0; r <= rings; r++)
                    for (int s = 0; s <= sides; s++)
                    {
                        float polar = Mathf.PI * r / rings, around = Mathf.PI * 2f * s / sides;
                        var d = new Vector3(Mathf.Sin(polar) * Mathf.Cos(around), Mathf.Cos(polar), Mathf.Sin(polar) * Mathf.Sin(around));
                        vertices.Add(centre + d * radius);
                        normals.Add(d);
                        uvs.Add(new Vector2((float)s / sides, (float)r / rings));
                        if (r == rings || s == sides) continue;
                        int a = first + r * (sides + 1) + s, b = a + 1, c = a + sides + 1, e = c + 1;
                        triangles.AddRange(new[] { a, b, c, b, e, c });
                    }
            }
            return Finish("Balls", vertices, normals, uvs, triangles);
        }

        // Stuffed octopus on the island. It has been sewn shut at the mouth.
        private static void Octopus(Vector3 at)
        {
            Material fur = Mat("FurPlum", textures, "Fur", new Color(0.62f, 0.4f, 0.62f), 0.25f, 0.6f), pale = Mat("FurCream", textures, "Fur", new Color(1f, 0.92f, 0.78f), 0.25f, 0.6f);
            Material button = Plain("ButtonEye", new Color(0.02f, 0.018f, 0.018f), 0f, 0.88f), thread = Plain("Thread", new Color(0.12f, 0.07f, 0.06f), 0f, 0.2f);
            Group("PlushOctopus", at, 90f, () =>
            {
                Turned("Island", Vector3.zero, Vinyls()[3], V(0.8f, 0f), V(0.8f, 0.44f), V(0.74f, 0.5f), V(0f, 0.5f));
                Turned("Body", Vector3.up * 0.46f, fur, V(0.3f, 0f), V(0.46f, 0.12f), V(0.44f, 0.3f), V(0.5f, 0.55f), V(0.54f, 0.8f), V(0.48f, 1.05f), V(0.32f, 1.25f), V(0.12f, 1.34f), V(0f, 1.35f));
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI / 4f + 0.2f, curl = i % 2 == 0 ? 0.35f : -0.35f;
                    Vector3 D(float r, float y, float turn) => new Vector3(Mathf.Cos(a + turn) * r, y, Mathf.Sin(a + turn) * r);
                    Tube("Arm", new[] { D(0.28f, 0.62f, 0f), D(0.62f, 0.62f, 0f), D(0.95f, 0.5f, curl * 0.3f), D(1.25f, 0.42f, curl * 0.7f), D(1.45f, 0.55f, curl) }, 0.1f, fur);
                    Ball(room, D(1.45f, 0.55f, curl), 0.2f, pale);
                }
                foreach (float s in new[] { -1f, 1f })
                {
                    Group("Eye", new Vector3(s * 0.2f, 1.22f, 0.49f), Quaternion.Euler(86f, s * 22f, 0f), () =>
                    {
                        Turned("Button", Vector3.zero, button, V(0.085f, 0f), V(0.09f, 0.016f), V(0.08f, 0.03f), V(0.06f, 0.024f), V(0f, 0.022f));
                        Rod(room, new Vector3(-0.025f, 0.026f, -0.025f), new Vector3(0.025f, 0.026f, 0.025f), 0.006f, pale);
                        Rod(room, new Vector3(0.025f, 0.026f, -0.025f), new Vector3(-0.025f, 0.026f, 0.025f), 0.006f, pale);
                    });
                }
                Tube("Mouth", new[] { new Vector3(-0.17f, 1.02f, 0.475f), new Vector3(0f, 0.95f, 0.5f), new Vector3(0.17f, 1.02f, 0.475f) }, 0.01f, thread, false, 6);
                for (int i = 0; i < 6; i++)
                {
                    float x = -0.13f + i * 0.052f, y = 0.95f + x * x * 2.4f;
                    Rod(room, new Vector3(x, y - 0.035f, 0.5f), new Vector3(x + 0.01f, y + 0.035f, 0.5f), 0.006f, thread);
                }
            });
        }

        private static void Jellyfish(Vector3 at)
        {
            Material glow = Glow("JellyGlow", new Color(0.42f, 0.85f, 0.95f), 0.85f), ribbon = Plain("JellyRibbon", new Color(0.62f, 0.82f, 0.86f), 0f, 0.4f);
            Rod(room, at + Vector3.up * 0.24f, new Vector3(at.x, 4.2f, at.z), 0.004f, ribbon);
            Turned("JellyBell", at, glow, V(0.22f, 0.02f), V(0.27f, 0f), V(0.28f, 0.06f), V(0.23f, 0.16f), V(0.13f, 0.23f), V(0f, 0.25f));
            for (int i = 0; i < 7; i++)
            {
                float a = i * Mathf.PI * 2f / 7f, r = 0.17f;
                Vector3 T(float y, float wave) => at + new Vector3(Mathf.Cos(a) * (r + wave), y, Mathf.Sin(a) * (r + wave));
                Tube("Tentacle", new[] { T(0.02f, 0f), T(-0.2f, 0.04f), T(-0.42f, -0.03f), T(-0.6f - i % 3 * 0.1f, 0.03f) }, 0.009f, ribbon, false, 6);
            }
        }

        private static void Village()
        {
            Material road = Mat("Road", textures, "Road", new Color(1.2f, 1.2f, 1.2f), 2f), line = Plain("RoadLine", new Color(0.86f, 0.82f, 0.66f), 0f, 0.2f);
            Vector3 R(float x, float z, float y = 0.018f) => new Vector3(x, y, z);
            Ribbon("RoadEdge", new[] { R(31.2f, 17f, 0.016f), R(33.5f, 16.8f, 0.016f), R(35.5f, 15.2f, 0.016f), R(36.8f, 14.1f, 0.016f), R(37f, 12.7f, 0.016f) }, 1.9f, trim);
            Ribbon("RoadEdge", new[] { R(37f, 14.2f, 0.0165f), R(38.5f, 15f, 0.0165f), R(39f, 17f, 0.0165f), R(39.2f, 19.3f, 0.0165f), R(39.9f, 21.3f, 0.0165f) }, 1.6f, trim);
            Ribbon("Road", new[] { R(31.2f, 17f, 0.02f), R(33.5f, 16.8f, 0.02f), R(35.5f, 15.2f, 0.02f), R(36.8f, 14.1f, 0.02f), R(37f, 12.7f, 0.02f) }, 1.7f, road);
            Ribbon("Road", new[] { R(37f, 14.2f, 0.021f), R(38.5f, 15f, 0.021f), R(39f, 17f, 0.021f), R(39.2f, 19.3f, 0.021f), R(39.9f, 21.3f, 0.021f) }, 1.4f, road);
            foreach (var d in new[] { new Vector3(32f, 93f, 16.97f), new Vector3(33.2f, 98f, 16.85f), new Vector3(34.3f, 125f, 16.25f), new Vector3(35.3f, 130f, 15.4f), new Vector3(38.95f, 12f, 16.6f), new Vector3(39.1f, 6f, 17.8f), new Vector3(39.2f, 8f, 19f) })
                Box("RoadDash", new Vector3(d.x, 0.024f, d.z), new Vector3(0.07f, 0.006f, 0.55f), 0f, line).transform.rotation = Quaternion.Euler(0f, d.y, 0f);

            Material Side(string name, float r, float g, float b) => Mat("House" + name, textures, "Siding", new Color(r, g, b), 1f);
            Material Roof(string name, float r, float g, float b) => Mat("Roof" + name, textures, "Shingle", new Color(r, g, b), 1f);
            Material red = Plain("SignRed", new Color(0.78f, 0.14f, 0.14f), 0f, 0.5f);

            House(new Vector3(33.3f, 0f, 20.1f), Side("Rose", 0.95f, 0.72f, 0.72f), Roof("Grey", 0.5f, 0.54f, 0.62f), Plain("DoorCream", new Color(0.9f, 0.86f, 0.74f), 0f, 0.55f));
            Turned("SignDisc", new Vector3(33.3f, 2.86f, 18.72f), trim, V(0.3f, 0f), V(0.3f, 0.03f), V(0f, 0.035f)).transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            foreach (float s in new[] { -0.16f, 0.16f }) Rod(room, new Vector3(33.3f + s, 2.1f, 18.84f), new Vector3(33.3f + s, 2.8f, 18.74f), 0.014f, darkTrim);
            Box("Cross", new Vector3(33.3f, 2.86f, 18.68f), new Vector3(0.36f, 0.11f, 0.03f), 0.01f, red);
            Box("Cross", new Vector3(33.3f, 2.86f, 18.68f), new Vector3(0.11f, 0.36f, 0.032f), 0.01f, red);

            House(new Vector3(36.8f, 0f, 18f), Side("Mint", 0.66f, 0.88f, 0.78f), Roof("Red", 0.74f, 0.32f, 0.26f), Plain("DoorTealPaint", new Color(0.18f, 0.4f, 0.42f), 0f, 0.55f));
            // Shop awning
            for (int i = 0; i < 9; i++)
                Box("Awning", new Vector3(35.76f + i * 0.26f, 2.06f, 16.5f), new Vector3(0.26f, 0.025f, 0.62f), 0.006f, i % 2 == 0 ? red : trim).transform.rotation = Quaternion.Euler(-24f, 0f, 0f);

            House(new Vector3(41.2f, 0f, 15f), Side("Butter", 1f, 0.88f, 0.56f), Roof("Blue", 0.34f, 0.48f, 0.68f), red);

            StreetLamp(new Vector3(34.9f, 0f, 17.6f));
            StreetLamp(new Vector3(38f, 0f, 20.2f));
            StreetLamp(new Vector3(39.2f, 0f, 13.5f));
            Tree(new Vector3(31.8f, 0f, 14.2f), 1f);
            Tree(new Vector3(33f, 0f, 13.5f), 0.8f);
            Tree(new Vector3(41.9f, 0f, 18.2f), 1.05f);
            Tree(new Vector3(35.6f, 0f, 20.7f), 0.85f);

            // Child-sized car
            Group("ToyCar", new Vector3(34.2f, 0f, 14.3f), 118f, () =>
            {
                Material paint = Plain("CarPaint", new Color(0.2f, 0.42f, 0.66f), 0f, 0.88f), rubber = Plain("DarkPlastic", new Color(0.06f, 0.065f, 0.07f), 0f, 0.55f);
                Box("Body", new Vector3(0f, 0.34f, 0f), new Vector3(0.66f, 0.28f, 1.16f), 0.12f, paint);
                Box("Cabin", new Vector3(0f, 0.55f, -0.1f), new Vector3(0.54f, 0.3f, 0.56f), 0.11f, paint);
                Box("Windscreen", new Vector3(0f, 0.57f, 0.13f), new Vector3(0.42f, 0.17f, 0.1f), 0.03f, rubber);
                foreach (float s in new[] { -1f, 1f })
                {
                    Box("SideWindow", new Vector3(s * 0.262f, 0.57f, -0.1f), new Vector3(0.05f, 0.15f, 0.32f), 0.02f, rubber);
                    Ball(room, new Vector3(s * 0.2f, 0.37f, 0.56f), 0.13f, Glow("CarLight", new Color(1f, 0.85f, 0.55f), 1.5f));
                    foreach (float z in new[] { -0.36f, 0.36f })
                    {
                        Turned("Tyre", new Vector3(s * 0.25f, 0.17f, z), rubber, V(0f, 0f), V(0.14f, 0f), V(0.17f, 0.03f), V(0.17f, 0.1f), V(0.14f, 0.13f), V(0f, 0.13f)).transform.localRotation = Quaternion.Euler(0f, 0f, -90f * s);
                        Turned("Hub", new Vector3(s * 0.38f, 0.17f, z), trim, V(0.07f, 0f), V(0.05f, 0.015f), V(0f, 0.02f)).transform.localRotation = Quaternion.Euler(0f, 0f, -90f * s);
                    }
                }
                Solid("CarCollider", new Vector3(0f, 0.4f, 0f), new Vector3(0.7f, 0.8f, 1.2f));
            });
        }

        // Front faces -Z. The glowing window of KidsCafeMood shows through the same frame.
        private static void House(Vector3 at, Material siding, Material roof, Material door)
        {
            Material glass = Plain("DoorGlass", new Color(0.1f, 0.12f, 0.13f), 0f, 0.93f);
            Group("ToyHouseBody", at, 0f, () =>
            {
                Box("Body", new Vector3(0f, 1.1f, 0f), new Vector3(2.48f, 2.2f, 2.48f), 0f, siding);
                Show("Gable", Extrude(new[] { V(-1.24f, 2.2f), V(1.24f, 2.2f), V(0f, 3.34f) }, 2.48f), Vector3.zero, siding, room);
                foreach (float s in new[] { -1f, 1f })
                {
                    Box("Roof", new Vector3(0f, 2.8f, s * 0.7f), new Vector3(2.9f, 0.09f, 1.98f), 0.012f, roof).transform.localRotation = Quaternion.Euler(s * 42.6f, 0f, 0f);
                    foreach (float z in new[] { -1f, 1f }) Box("CornerBoard", new Vector3(s * 1.22f, 1.1f, z * 1.22f), new Vector3(0.12f, 2.2f, 0.12f), 0.01f, trim);
                }
                Box("Ridge", new Vector3(0f, 3.43f, 0f), new Vector3(2.94f, 0.07f, 0.16f), 0.02f, trim);
                Box("Plinth", new Vector3(0f, 0.08f, 0f), new Vector3(2.56f, 0.16f, 2.56f), 0.015f, trim);
                Box("Chimney", new Vector3(0.75f, 3.2f, 0.55f), new Vector3(0.3f, 0.9f, 0.3f), 0.015f, Plain("Brick", new Color(0.5f, 0.24f, 0.18f), 0f, 0.15f));
                Box("ChimneyCap", new Vector3(0.75f, 3.66f, 0.55f), new Vector3(0.38f, 0.07f, 0.38f), 0.012f, trim);

                // Door
                Box("DoorFrame", new Vector3(-0.78f, 0.88f, -1.25f), new Vector3(0.74f, 1.62f, 0.06f), 0.012f, trim);
                Box("Door", new Vector3(-0.78f, 0.86f, -1.28f), new Vector3(0.6f, 1.5f, 0.05f), 0.012f, door);
                foreach (float y in new[] { 0.5f, 1.02f }) Box("DoorPanel", new Vector3(-0.78f, y, -1.305f), new Vector3(0.4f, 0.4f, 0.02f), 0.008f, door);
                Box("DoorWindow", new Vector3(-0.78f, 1.4f, -1.303f), new Vector3(0.3f, 0.2f, 0.016f), 0.004f, glass);
                Ball(room, new Vector3(-0.55f, 0.84f, -1.33f), 0.05f, metal);
                Box("Doorstep", new Vector3(-0.78f, 0.05f, -1.45f), new Vector3(0.8f, 0.1f, 0.36f), 0.02f, trim);

                // Window with a flower box
                Box("WindowGlass", new Vector3(0f, 1.5f, -1.235f), new Vector3(0.7f, 0.6f, 0.03f), 0f, glass);
                foreach (float s in new[] { -1f, 1f })
                {
                    Box("WindowFrame", new Vector3(s * 0.375f, 1.5f, -1.29f), new Vector3(0.06f, 0.72f, 0.12f), 0.01f, trim);
                    Box("WindowFrame", new Vector3(0f, 1.5f + s * 0.33f, -1.29f), new Vector3(0.8f, 0.06f, 0.12f), 0.01f, trim);
                }
                Box("Muntin", new Vector3(0f, 1.5f, -1.335f), new Vector3(0.03f, 0.62f, 0.02f), 0.003f, trim);
                Box("Muntin", new Vector3(0f, 1.5f, -1.335f), new Vector3(0.72f, 0.03f, 0.02f), 0.003f, trim);
                Box("FlowerBox", new Vector3(0f, 1.07f, -1.36f), new Vector3(0.76f, 0.15f, 0.18f), 0.015f, door);
                Material leaf = Plain("LeafGreen", new Color(0.16f, 0.3f, 0.13f), 0f, 0.45f);
                for (int i = 0; i < 7; i++)
                {
                    var spot = new Vector3(-0.3f + i * 0.1f, 1.17f + i * 5 % 3 * 0.02f, -1.36f);
                    Ball(room, spot, 0.11f, leaf);
                    if (i % 2 == 0) Ball(room, spot + new Vector3(0.01f, 0.06f, -0.03f), 0.065f, Plain("Petal" + i % 3, i % 3 == 0 ? new Color(0.9f, 0.4f, 0.45f) : new Color(0.95f, 0.8f, 0.3f), 0f, 0.3f));
                }
            });
        }

        private static void StreetLamp(Vector3 at)
        {
            Turned("LampPost", at, darkTrim, V(0.12f, 0f), V(0.12f, 0.05f), V(0.06f, 0.14f), V(0.035f, 0.3f), V(0.028f, 2f), V(0.06f, 2.05f), V(0.09f, 2.1f));
            Ball(room, at + Vector3.up * 2.2f, 0.26f, Glow("StreetGlow", new Color(1f, 0.8f, 0.5f), 1.9f));
            Turned("LampCap", at + Vector3.up * 2.3f, darkTrim, V(0.13f, 0f), V(0.1f, 0.05f), V(0.02f, 0.1f), V(0f, 0.14f));
            Solid("LampPostCollider", at + Vector3.up, new Vector3(0.16f, 2f, 0.16f));
        }

        private static void Tree(Vector3 at, float scale)
        {
            Material bark = Mat("Bark", textures, "Boards", new Color(0.8f, 0.66f, 0.55f), 0.6f), felt = Mat("FurLeaf", textures, "Fur", new Color(0.3f, 0.52f, 0.28f), 0.4f, 0.4f);
            Group("FeltTree", at, at.x * 40f, () =>
            {
                Turned("Trunk", Vector3.zero, bark, V(0.17f, 0f), V(0.11f, 0.15f), V(0.08f, 0.6f), V(0.09f, 1.2f));
                for (int i = 0; i < 4; i++)
                {
                    float r = 0.72f - i * 0.16f;
                    Turned("Felt", new Vector3(0f, 0.72f + i * 0.44f, 0f), felt, V(0f, 0.03f), V(r * 0.9f, 0f), V(r, 0.05f), V(r * 0.72f, 0.28f), V(r * 0.34f, 0.6f), V(0f, 0.68f));
                }
                Solid("TreeCollider", Vector3.up * 0.8f, new Vector3(0.4f, 1.6f, 0.4f));
            }).localScale = Vector3.one * scale;
        }

        private static void Maze()
        {
            Material mirror = Plain("Mirror", new Color(0.82f, 0.86f, 0.88f), 1f, 0.97f);
            Material pink = Glow("NeonPink", new Color(1f, 0.12f, 0.35f), 2.2f), aqua = Glow("NeonAqua", new Color(0.1f, 0.9f, 0.85f), 1.9f);
            Material pad = Mat("MazePad", basics, "Vinyl", new Color(0.3f, 0.16f, 0.46f), 0.5f);

            // Free wall ends get soft caps.
            foreach (var p in new[] { V(3f, 29f), V(6f, 27f), V(9f, 29f), V(11f, 29f), V(4.5f, 27f), V(7.5f, 28f) })
                Box("EndCap", new Vector3(p.x, 1.4f, p.y), new Vector3(0.34f, 2.8f, 0.34f), 0.07f, pad);

            // Funhouse mirrors: position, facing along x
            var mirrors = new[] { new Vector4(3.15f, 0f, 25.9f, 1f), new Vector4(5.85f, 0f, 29.6f, -1f), new Vector4(8.85f, 0f, 26.4f, -1f), new Vector4(9.15f, 0f, 27.6f, 1f), new Vector4(11.15f, 0f, 26.6f, 1f), new Vector4(0.15f, 0f, 29.6f, 1f) };
            for (int i = 0; i < mirrors.Length; i++)
            {
                Vector4 m = mirrors[i];
                Material glow = i % 2 == 0 ? pink : aqua;
                Group("FunhouseMirror", new Vector3(m.x, 1.3f, m.z), Quaternion.LookRotation(Vector3.right * m.w), () =>
                {
                    Show("Glass", Extrude(Oval(0.48f, 1.02f), 0.02f), Vector3.zero, mirror, room).transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                    Show("Frame", Extrude(Oval(0.55f, 1.09f), 0.02f), new Vector3(0f, 0f, -0.008f), darkTrim, room).transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                    Vector2[] ring = Oval(0.515f, 1.055f);
                    var path = new Vector3[ring.Length + 1];
                    for (int k = 0; k <= ring.Length; k++) path[k] = new Vector3(ring[k % ring.Length].x, ring[k % ring.Length].y, 0.02f);
                    Tube("NeonRing", path, 0.012f, glow, false, 6);
                });
            }

            // Stars stuck to the black ceiling
            var random = new System.Random(5);
            Material star = Glow("StarGlow", new Color(0.62f, 1f, 0.5f), 0.9f);
            for (int i = 0; i < 46; i++)
                Show("Star", Extrude(Star(0.05f + 0.05f * (float)random.NextDouble()), 0.008f), new Vector3(0.4f + 13.7f * (float)random.NextDouble(), 2.792f, 25.4f + 5.2f * (float)random.NextDouble()), star, room)
                    .transform.rotation = Quaternion.Euler(0f, 0f, 90f) * Quaternion.Euler((float)random.NextDouble() * 360f, 0f, 0f);
        }

        private static Vector2[] Oval(float width, float height)
        {
            var points = new Vector2[32];
            for (int i = 0; i < 32; i++)
            {
                float a = i * Mathf.PI / 16f, wobble = 1f + 0.07f * Mathf.Sin(a * 4f + 0.6f);
                points[i] = new Vector2(Mathf.Cos(a) * width * wobble, Mathf.Sin(a) * height);
            }
            return points;
        }
    }
}
