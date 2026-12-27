using GhostFeedback.Core;
using GhostFeedback.Feedback;
using GhostFeedback.Ghosts;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    public static class GhostTestBuilder
    {
        private const string DataPath = "Assets/_GhostFeedback/Data/ChaserGhost.asset";

        [MenuItem("Ghost Feedback/Add Chasing Ghost")]
        private static void Build()
        {
            var game = Object.FindAnyObjectByType<GameManager>();
            var player = Object.FindAnyObjectByType<PlayerController>();
            var feedback = Object.FindAnyObjectByType<FeedbackManager>();

            if (game == null || player == null || feedback == null || GameObject.Find("ChaserGhost") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs the feedback system, and runs only once.", "OK");
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/_GhostFeedback"))
                AssetDatabase.CreateFolder("Assets", "_GhostFeedback");
            if (!AssetDatabase.IsValidFolder("Assets/_GhostFeedback/Data"))
                AssetDatabase.CreateFolder("Assets/_GhostFeedback", "Data");

            var data = AssetDatabase.LoadAssetAtPath<GhostData>(DataPath);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<GhostData>();
                AssetDatabase.CreateAsset(data, DataPath);
                AssetDatabase.SaveAssets();
            }

            var ghost = new GameObject("ChaserGhost");
            Undo.RegisterCreatedObjectUndo(ghost, "Add Chasing Ghost");
            ghost.transform.SetPositionAndRotation(new Vector3(-3.5f, 0.05f, 3.5f), Quaternion.Euler(0f, 135f, 0f));
            var body = Undo.AddComponent<CharacterController>(ghost);
            body.height = 1.8f;
            body.radius = 0.4f;
            body.center = new Vector3(0f, 0.9f, 0f);

            var visual = new GameObject("Visual");
            visual.transform.SetParent(ghost.transform, false);
            Part(PrimitiveType.Capsule, "Body", visual.transform, new Vector3(0f, 0.95f, 0f),
                new Vector3(0.8f, 0.75f, 0.8f), Color.white);
            var left = Part(PrimitiveType.Sphere, "EyeL", visual.transform, new Vector3(-0.15f, 1.3f, 0.38f),
                Vector3.one * 0.14f, Color.black);
            var right = Part(PrimitiveType.Sphere, "EyeR", visual.transform, new Vector3(0.15f, 1.3f, 0.38f),
                Vector3.one * 0.14f, Color.black);

            var chaser = Undo.AddComponent<ChaserGhost>(ghost);
            var ghostData = new SerializedObject(chaser);
            ghostData.FindProperty("data").objectReferenceValue = data;
            ghostData.FindProperty("target").objectReferenceValue = player.transform;
            ghostData.FindProperty("visual").objectReferenceValue = visual.transform;
            var eyes = ghostData.FindProperty("eyes");
            eyes.arraySize = 2;
            eyes.GetArrayElementAtIndex(0).objectReferenceValue = left;
            eyes.GetArrayElementAtIndex(1).objectReferenceValue = right;
            ghostData.ApplyModifiedProperties();

            // Added while inactive so OnEnable runs only after the references are set.
            var holder = new GameObject("GhostManager");
            Undo.RegisterCreatedObjectUndo(holder, "Add Chasing Ghost");
            holder.SetActive(false);
            var manager = holder.AddComponent<GhostManager>();
            var managerData = new SerializedObject(manager);
            managerData.FindProperty("game").objectReferenceValue = game;
            managerData.FindProperty("feedback").objectReferenceValue = feedback;
            var list = managerData.FindProperty("ghosts");
            list.arraySize = 1;
            list.GetArrayElementAtIndex(0).objectReferenceValue = chaser;
            managerData.ApplyModifiedProperties();
            holder.SetActive(true);

            EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
        }

        private static Renderer Part(PrimitiveType type, string name, Transform parent,
            Vector3 position, Vector3 scale, Color color)
        {
            var part = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;

            var renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(renderer.sharedMaterial) { color = color };
            return renderer;
        }
    }
}
