using GhostFeedback.Interaction;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    public static class InteractionTestBuilder
    {
        [MenuItem("Ghost Feedback/Add Test Door")]
        private static void Build()
        {
            var player = Object.FindAnyObjectByType<PlayerController>();
            Camera camera = player != null ? player.GetComponentInChildren<Camera>() : null;

            if (camera == null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback", "Run Build Test Room first.", "OK");
                return;
            }

            if (!player.TryGetComponent(out InteractionManager manager))
                manager = Undo.AddComponent<InteractionManager>(player.gameObject);

            var serialized = new SerializedObject(manager);
            serialized.FindProperty("viewOrigin").objectReferenceValue = camera.transform;
            serialized.ApplyModifiedProperties();

            if (GameObject.Find("TestDoor") == null)
            {
                var hinge = new GameObject("TestDoor");
                Undo.RegisterCreatedObjectUndo(hinge, "Add Test Door");
                hinge.transform.position = new Vector3(-0.6f, 0f, 3f);
                Undo.AddComponent<Door>(hinge);

                var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Undo.RegisterCreatedObjectUndo(panel, "Add Test Door");
                panel.name = "Panel";
                panel.transform.SetParent(hinge.transform, false);
                panel.transform.localPosition = new Vector3(0.6f, 1.1f, 0f);
                panel.transform.localScale = new Vector3(1.2f, 2.2f, 0.1f);
            }

            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        }
    }
}
