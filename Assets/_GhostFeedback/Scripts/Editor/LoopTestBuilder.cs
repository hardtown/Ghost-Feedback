using GhostFeedback.Core;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    public static class LoopTestBuilder
    {
        [MenuItem("Ghost Feedback/Add Loop System")]
        private static void Build()
        {
            var player = Object.FindAnyObjectByType<PlayerController>();

            if (player == null || GameObject.Find("GameSystems") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs a Player and no existing GameSystems object. Nothing was changed.", "OK");
                return;
            }

            var spawn = new GameObject("SpawnPoint");
            Undo.RegisterCreatedObjectUndo(spawn, "Add Loop System");
            spawn.transform.SetPositionAndRotation(player.transform.position, player.transform.rotation);

            var systems = new GameObject("GameSystems");
            Undo.RegisterCreatedObjectUndo(systems, "Add Loop System");
            Undo.AddComponent<LoopManager>(systems);
            var manager = systems.GetComponent<GameManager>();
            if (manager == null) manager = Undo.AddComponent<GameManager>(systems);
            Undo.AddComponent<LoopDebugUI>(systems);

            var data = new SerializedObject(manager);
            data.FindProperty("player").objectReferenceValue = player;
            data.FindProperty("spawnPoint").objectReferenceValue = spawn.transform;
            data.ApplyModifiedProperties();

            var exit = new GameObject("ExitZone");
            Undo.RegisterCreatedObjectUndo(exit, "Add Loop System");
            exit.transform.position = new Vector3(0f, 0f, 4.2f);
            var trigger = Undo.AddComponent<BoxCollider>(exit);
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1f, 0f);
            trigger.size = new Vector3(1.5f, 2f, 1f);

            var exitData = new SerializedObject(Undo.AddComponent<LoopExit>(exit));
            exitData.FindProperty("gameManager").objectReferenceValue = manager;
            exitData.ApplyModifiedProperties();

            var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Undo.RegisterCreatedObjectUndo(marker, "Add Loop System");
            marker.name = "Marker";
            Object.DestroyImmediate(marker.GetComponent<BoxCollider>());
            marker.transform.SetParent(exit.transform, false);
            marker.transform.localPosition = new Vector3(0f, 0.01f, 0f);
            marker.transform.localScale = new Vector3(1.5f, 0.02f, 1f);
            var renderer = marker.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(renderer.sharedMaterial) { color = Color.green };

            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        }
    }
}
