using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    /// <summary>Builds a greybox room and player in the open scene. Must live in an Editor folder.</summary>
    public static class PrototypeSceneBuilder
    {
        [MenuItem("Ghost Feedback/Build Test Room")]
        private static void Build()
        {
            // Never duplicate or overwrite objects that are already there.
            if (GameObject.Find("Player") != null || GameObject.Find("Environment") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "This scene already has a Player or Environment object. Nothing was changed.", "OK");
                return;
            }

            var environment = new GameObject("Environment");
            Undo.RegisterCreatedObjectUndo(environment, "Build Test Room");

            CreateBox(environment, "Floor", new Vector3(0f, -0.1f, 0f), new Vector3(10f, 0.2f, 10f));
            CreateBox(environment, "Wall_N", new Vector3(0f, 1.5f, 5f), new Vector3(10f, 3f, 0.2f));
            CreateBox(environment, "Wall_S", new Vector3(0f, 1.5f, -5f), new Vector3(10f, 3f, 0.2f));
            CreateBox(environment, "Wall_E", new Vector3(5f, 1.5f, 0f), new Vector3(0.2f, 3f, 10f));
            CreateBox(environment, "Wall_W", new Vector3(-5f, 1.5f, 0f), new Vector3(0.2f, 3f, 10f));

            var player = new GameObject("Player");
            Undo.RegisterCreatedObjectUndo(player, "Build Test Room");
            player.transform.position = new Vector3(0f, 0.05f, 0f);

            var controller = Undo.AddComponent<CharacterController>(player);
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            var pivot = new GameObject("CameraPivot");
            Undo.RegisterCreatedObjectUndo(pivot, "Build Test Room");
            pivot.transform.SetParent(player.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 1.6f, 0f);

            Camera camera = Camera.main;
            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
                Undo.RegisterCreatedObjectUndo(cameraObject, "Build Test Room");
                camera = Undo.AddComponent<Camera>(cameraObject);
                Undo.AddComponent<AudioListener>(cameraObject);
            }

            Undo.SetTransformParent(camera.transform, pivot.transform, "Build Test Room");
            Undo.RecordObject(camera.transform, "Build Test Room");
            Undo.RecordObject(camera, "Build Test Room");
            camera.transform.localPosition = Vector3.zero;
            camera.transform.localRotation = Quaternion.identity;
            camera.nearClipPlane = 0.05f;
            camera.fieldOfView = 70f;

            var playerController = Undo.AddComponent<PlayerController>(player);
            var serialized = new SerializedObject(playerController);
            serialized.FindProperty("cameraPivot").objectReferenceValue = pivot.transform;
            serialized.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(player.scene);
            Selection.activeGameObject = player;
        }

        private static void CreateBox(GameObject parent, string name, Vector3 position, Vector3 scale)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Undo.RegisterCreatedObjectUndo(box, "Build Test Room");
            box.name = name;
            box.transform.SetParent(parent.transform, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;
        }
    }
}
