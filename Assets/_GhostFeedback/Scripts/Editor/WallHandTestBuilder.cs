using GhostFeedback.Core;
using GhostFeedback.Feedback;
using GhostFeedback.Ghosts;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    public static class WallHandTestBuilder
    {
        private const string DataPath = "Assets/_GhostFeedback/Data/WallHand.asset";

        [MenuItem("Ghost Feedback/Add Wall Hand")]
        private static void Build()
        {
            var game = Object.FindAnyObjectByType<GameManager>();
            var player = Object.FindAnyObjectByType<PlayerController>();
            var feedback = Object.FindAnyObjectByType<FeedbackManager>();

            if (game == null || player == null || feedback == null || GameObject.Find("WallHand") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs the feedback system, and runs only once.", "OK");
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/_GhostFeedback"))
                AssetDatabase.CreateFolder("Assets", "_GhostFeedback");
            if (!AssetDatabase.IsValidFolder("Assets/_GhostFeedback/Data"))
                AssetDatabase.CreateFolder("Assets/_GhostFeedback", "Data");

            var data = AssetDatabase.LoadAssetAtPath<WallHandData>(DataPath);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<WallHandData>();
                AssetDatabase.CreateAsset(data, DataPath);
                AssetDatabase.SaveAssets();
            }

            // Inner face of the east wall, facing into the room.
            var root = new GameObject("WallHand");
            Undo.RegisterCreatedObjectUndo(root, "Add Wall Hand");
            root.transform.SetPositionAndRotation(new Vector3(4.9f, 1.1f, 0f), Quaternion.Euler(0f, -90f, 0f));

            var arm = new GameObject("Arm").transform;
            arm.SetParent(root.transform, false);

            var color = new Color(0.55f, 0.45f, 0.75f);
            Box("Forearm", arm, new Vector3(0f, 0f, -1.75f), new Vector3(0.22f, 0.22f, 3f), color);
            var palm = Box("Palm", arm, new Vector3(0f, 0f, -0.2f), new Vector3(0.45f, 0.4f, 0.14f), color);
            for (int i = 0; i < 4; i++)
                Box("Finger" + i, arm, new Vector3(-0.165f + i * 0.11f, 0.1f, -0.08f),
                    new Vector3(0.08f, 0.1f, 0.16f), color);

            var hand = Undo.AddComponent<WallHand>(root);
            var serialized = new SerializedObject(hand);
            serialized.FindProperty("data").objectReferenceValue = data;
            serialized.FindProperty("game").objectReferenceValue = game;
            serialized.FindProperty("feedback").objectReferenceValue = feedback;
            serialized.FindProperty("target").objectReferenceValue = player.transform;
            serialized.FindProperty("arm").objectReferenceValue = arm;
            serialized.FindProperty("palm").objectReferenceValue = palm;
            serialized.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
        }

        private static Transform Box(string name, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(box.GetComponent<Collider>());
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;

            var renderer = box.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(renderer.sharedMaterial) { color = color };
            return box.transform;
        }
    }
}
