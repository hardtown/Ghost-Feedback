using GhostFeedback.Interaction;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    /// <summary>Front yard and porch for the American house. The house front is z = -7.</summary>
    public static class EntranceBuilder
    {
        private static Transform entrance;
        private static readonly Color Cream = new Color(0.96f, 0.9f, 0.78f);
        private static readonly Color Dark = new Color(0.14f, 0.11f, 0.13f);
        private static readonly Color Stone = new Color(0.5f, 0.52f, 0.55f);
        private static readonly Color Orange = new Color(1f, 0.5f, 0.1f);

        [MenuItem("Ghost Feedback/Build Haunted Entrance")]
        private static void Build()
        {
            var player = Object.FindAnyObjectByType<PlayerController>();
            var house = GameObject.Find("AmericanHouse");

            if (player == null || house == null || GameObject.Find("Entrance") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs the American house, and runs only once.", "OK");
                return;
            }

            // Switch off the solid front wall and the painted door.
            foreach (Transform child in house.transform)
            {
                Vector3 p = child.localPosition;
                bool frontWall = child.name == "Wall" && p.z < -6.9f && p.y > 0f && p.y < 3f;
                if (!frontWall && child.name != "FrontDoor") continue;
                Undo.RecordObject(child.gameObject, "Build Entrance");
                child.gameObject.SetActive(false);
            }

            var root = new GameObject("Entrance");
            Undo.RegisterCreatedObjectUndo(root, "Build Entrance");
            entrance = root.transform;
            entrance.SetParent(house.transform, false);

            // New front wall with a working door
            Box(-4.35f, 1.6f, -7f, 7.5f, 3.2f, 0.2f, Cream, "Wall");
            Box(4.35f, 1.6f, -7f, 7.5f, 3.2f, 0.2f, Cream, "Wall");
            Box(0f, 2.7f, -7f, 1.2f, 1f, 0.2f, Cream, "Lintel");
            var hinge = new GameObject("Door");
            hinge.transform.SetParent(entrance, false);
            hinge.transform.localPosition = new Vector3(-0.6f, 0f, -7f);
            hinge.AddComponent<Door>();
            var panel = Box(0f, 0f, 0f, 1.2f, 2.2f, 0.1f, new Color(0.5f, 0.08f, 0.1f), "Panel");
            panel.transform.SetParent(hinge.transform, false);
            panel.transform.localPosition = new Vector3(0.6f, 1.1f, 0f);

            // Yard, path and fence
            Box(0f, -0.1f, -12.6f, 18f, 0.2f, 11f, new Color(0.16f, 0.24f, 0.15f), "Lawn");
            Box(0f, 0.01f, -12.6f, 1.6f, 0.02f, 11f, Stone, "Path");
            Box(0f, 0.7f, -18.1f, 18f, 1.4f, 0.15f, Dark, "Fence");
            Box(-9f, 0.7f, -12.6f, 0.15f, 1.4f, 11f, Dark, "Fence");
            Box(9f, 0.7f, -12.6f, 0.15f, 1.4f, 11f, Dark, "Fence");
            foreach (float x in new[] { -8.55f, 8.55f })
                Box(x, 0.7f, -7.05f, 0.9f, 1.4f, 0.15f, Dark, "Fence");

            // Porch
            Box(0f, 3f, -8.1f, 6f, 0.2f, 2.2f, Dark, "PorchRoof");
            foreach (float x in new[] { -2.8f, -1.2f, 1.2f, 2.8f })
                Box(x, 1.5f, -9f, 0.18f, 3f, 0.18f, Cream, "Post");

            // Glowing windows
            foreach (float x in new[] { -5f, 5f })
                foreach (float y in new[] { 1.6f, 4.8f })
                {
                    Glow(Box(x, y, -7.12f, 2f, 1.2f, 0.04f, Orange, "Window"), Orange * 1.5f);
                    Box(x, y, -7.16f, 0.1f, 1.2f, 0.03f, Dark, "Frame");
                    Box(x, y, -7.16f, 2f, 0.1f, 0.03f, Dark, "Frame");
                }

            // Sign above the porch
            Box(0f, 3.75f, -9.1f, 3.6f, 1f, 0.1f, Dark, "Sign");
            var text = new GameObject("SignText").AddComponent<TextMesh>();
            text.transform.SetParent(entrance, false);
            text.transform.localPosition = new Vector3(0f, 3.75f, -9.18f);
            text.text = "귀신의 집";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.GetComponent<MeshRenderer>().sharedMaterial = text.font.material;
            text.fontSize = 80;
            text.characterSize = 0.07f;
            text.anchor = TextAnchor.MiddleCenter;
            text.color = new Color(1f, 0.25f, 0.2f);

            // Gravestones, pumpkins and dead trees
            foreach (float x in new[] { -6.5f, -4.5f, 4.5f, 6.5f })
            {
                Box(x, 0.45f, -13f, 0.7f, 0.9f, 0.2f, Stone, "Grave");
                Box(x * 0.9f, 0.35f, -15.5f, 0.6f, 0.7f, 0.2f, Stone, "Grave");
            }
            foreach (float x in new[] { -2.3f, -1.5f, 1.5f, 2.3f })
            {
                var pumpkin = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                pumpkin.name = "Pumpkin";
                pumpkin.transform.SetParent(entrance, false);
                pumpkin.transform.localPosition = new Vector3(x, 0.2f, -9.5f);
                pumpkin.transform.localScale = new Vector3(0.5f, 0.4f, 0.5f);
                Paint(pumpkin, Orange);
                Glow(pumpkin, Orange * 0.6f);
            }
            foreach (float x in new[] { -7.5f, 7.5f })
            {
                Box(x, 1.6f, -10f, 0.35f, 3.2f, 0.35f, Dark, "Tree");
                Box(x, 2.6f, -10f, 1.8f, 0.14f, 0.14f, Dark, "Branch").transform.Rotate(0f, 0f, 30f);
                Box(x, 2f, -10f, 1.4f, 0.12f, 0.12f, Dark, "Branch").transform.Rotate(0f, 0f, -35f);
            }

            Lamp(0f, 2.5f, -8.2f, 3f, new Color(1f, 0.6f, 0.25f));
            Lamp(-5f, 1.2f, -12f, 2f, new Color(0.4f, 1f, 0.5f));
            Lamp(5f, 1.2f, -12f, 2f, new Color(0.65f, 0.4f, 1f));

            // Evening light
            var sunObject = GameObject.Find("Directional Light");
            if (sunObject != null && sunObject.TryGetComponent(out Light sun))
            {
                Undo.RecordObject(sun, "Build Entrance");
                sun.intensity = 0.35f;
                sun.color = new Color(0.55f, 0.6f, 0.95f);
            }

            var start = new Vector3(0f, 0.05f, -16.5f);
            Move(player.gameObject, start);
            Move(GameObject.Find("SpawnPoint"), start);

            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        }

        private static GameObject Box(float x, float y, float z, float width, float height,
            float depth, Color color, string name)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(entrance, false);
            box.transform.localPosition = new Vector3(x, y, z);
            box.transform.localScale = new Vector3(width, height, depth);
            Paint(box, color);
            return box;
        }

        private static void Paint(GameObject item, Color color)
        {
            color.a = 1f;
            var renderer = item.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(renderer.sharedMaterial) { color = color };
        }

        private static void Glow(GameObject item, Color color)
        {
            Material material = item.GetComponent<Renderer>().sharedMaterial;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color);
        }

        private static void Lamp(float x, float y, float z, float intensity, Color color)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(entrance, false);
            lamp.transform.localPosition = new Vector3(x, y, z);
            lamp.type = LightType.Point;
            lamp.range = 6f;
            lamp.intensity = intensity;
            lamp.color = color;
        }

        private static void Move(GameObject item, Vector3 position)
        {
            if (item == null) return;
            Undo.RecordObject(item.transform, "Build Entrance");
            item.transform.SetPositionAndRotation(position, Quaternion.identity);
        }
    }
}
