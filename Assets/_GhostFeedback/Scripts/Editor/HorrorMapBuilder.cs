using GhostFeedback.Core;
using GhostFeedback.Feedback;
using GhostFeedback.Horror;
using GhostFeedback.Interaction;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    public static class HorrorMapBuilder
    {
        private const string DataPath = "Assets/_GhostFeedback/Data/HorrorEvents.asset";

        [MenuItem("Ghost Feedback/Add Furniture And Scares")]
        private static void Build()
        {
            var game = Object.FindAnyObjectByType<GameManager>();
            var player = Object.FindAnyObjectByType<PlayerController>();
            var feedback = Object.FindAnyObjectByType<FeedbackManager>();
            var house = GameObject.Find("House");

            if (game == null || player == null || feedback == null || house == null
                || GameObject.Find("Horror") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs the House map, and runs only once.", "OK");
                return;
            }

            var data = AssetDatabase.LoadAssetAtPath<HorrorEventData>(DataPath);
            if (data == null)
            {
                if (!AssetDatabase.IsValidFolder("Assets/_GhostFeedback/Data"))
                    AssetDatabase.CreateFolder("Assets/_GhostFeedback", "Data");
                data = ScriptableObject.CreateInstance<HorrorEventData>();
                AssetDatabase.CreateAsset(data, DataPath);
                AssetDatabase.SaveAssets();
            }

            var root = new GameObject("Horror");
            Undo.RegisterCreatedObjectUndo(root, "Add Furniture And Scares");
            Transform t = root.transform;

            var wood = new Color(0.55f, 0.35f, 0.2f);
            var red = new Color(0.9f, 0.35f, 0.4f);
            var blue = new Color(0.3f, 0.5f, 0.9f);
            // Living room
            Box(t, -6.3f, 0.4f, -4f, 0.9f, 0.8f, 3f, red);
            Box(t, -6.75f, 1f, -4f, 0.2f, 1.2f, 3f, red);
            Box(t, -4.5f, 0.25f, -4f, 1f, 0.5f, 1.6f, wood);
            Box(t, -4f, 1.1f, -7.6f, 2.5f, 2.2f, 0.5f, wood);
            // Bedroom
            Box(t, -5.8f, 0.3f, 5.5f, 1.8f, 0.6f, 2.8f, blue);
            Box(t, -5.8f, 0.72f, 6.5f, 1.2f, 0.25f, 0.6f, Color.white);
            Box(t, -3.5f, 1.2f, 7.5f, 1.6f, 2.4f, 0.7f, wood);
            // Kitchen
            Box(t, 6.5f, 0.5f, -4f, 0.8f, 1f, 4f, Color.white);
            Box(t, 4f, 0.45f, -5.5f, 1.6f, 0.9f, 1.6f, wood);
            Box(t, 2.4f, 1.1f, -7.5f, 1f, 2.2f, 0.8f, Color.gray);
            // Play room
            Box(t, 6.3f, 0.3f, 2f, 0.6f, 0.6f, 0.6f, red);
            Box(t, 5.6f, 0.2f, 1.4f, 0.4f, 0.4f, 0.4f, blue);
            Box(t, 3f, 0.6f, 7.5f, 1.8f, 1.2f, 0.6f, Color.yellow);
            // Corridor paintings (flat, so nothing blocks the ghost)
            foreach (float z in new[] { -6.2f, -2f, 2f, 6.2f })
                Box(t, -1.37f, 1.6f, z, 0.05f, 0.7f, 0.9f, wood);

            var lamps = new[]
            {
                Lamp(t, -4.25f, -4f), Lamp(t, -4.25f, 4f), Lamp(t, 4.25f, -4f),
                Lamp(t, 4.25f, 4f), Lamp(t, 0f, -3f), Lamp(t, 0f, 4f)
            };

            var ghost = new GameObject("ScareGhost").transform;
            ghost.SetParent(t, false);
            Ball(ghost, Vector3.zero, new Vector3(0.6f, 0.75f, 0.4f), Color.white);
            Ball(ghost, new Vector3(-0.12f, 0.1f, 0.19f), Vector3.one * 0.13f, Color.black);
            Ball(ghost, new Vector3(0.12f, 0.1f, 0.19f), Vector3.one * 0.13f, Color.black);
            Ball(ghost, new Vector3(0f, -0.15f, 0.19f), new Vector3(0.14f, 0.2f, 0.08f), Color.black);
            ghost.gameObject.SetActive(false);

            var manager = Undo.AddComponent<HorrorEventManager>(root);
            var s = new SerializedObject(manager);
            s.FindProperty("data").objectReferenceValue = data;
            s.FindProperty("game").objectReferenceValue = game;
            s.FindProperty("feedback").objectReferenceValue = feedback;
            s.FindProperty("player").objectReferenceValue = player.transform;
            s.FindProperty("view").objectReferenceValue = player.GetComponentInChildren<Camera>().transform;
            s.FindProperty("scareGhost").objectReferenceValue = ghost;
            Fill(s.FindProperty("doors"), house.GetComponentsInChildren<Door>());
            Fill(s.FindProperty("lamps"), lamps);
            s.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
        }

        private static void Fill(SerializedProperty list, Object[] items)
        {
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }

        private static Light Lamp(Transform parent, float x, float z)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(parent, false);
            lamp.transform.localPosition = new Vector3(x, 2.6f, z);
            lamp.type = LightType.Point;
            lamp.range = 6f;
            lamp.intensity = 4f;
            lamp.color = new Color(1f, 0.85f, 0.6f);
            return lamp;
        }

        private static void Box(Transform parent, float x, float y, float z,
            float width, float height, float depth, Color color)
        {
            Shape(PrimitiveType.Cube, parent, new Vector3(x, y, z), new Vector3(width, height, depth), color);
        }

        private static void Ball(Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            var ball = Shape(PrimitiveType.Sphere, parent, position, scale, color);
            Object.DestroyImmediate(ball.GetComponent<Collider>());
        }

        private static GameObject Shape(PrimitiveType type, Transform parent,
            Vector3 position, Vector3 scale, Color color)
        {
            var shape = GameObject.CreatePrimitive(type);
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localScale = scale;
            var renderer = shape.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(renderer.sharedMaterial) { color = color };
            return shape;
        }
    }
}
