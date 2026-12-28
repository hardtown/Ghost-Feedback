using GhostFeedback.Audio;
using GhostFeedback.Core;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    public static class MicTestBuilder
    {
        private const string DataPath = "Assets/_GhostFeedback/Data/Scream.asset";

        [MenuItem("Ghost Feedback/Add Microphone System")]
        private static void Build()
        {
            var game = Object.FindAnyObjectByType<GameManager>();
            var player = Object.FindAnyObjectByType<PlayerController>();

            if (game == null || player == null || GameObject.Find("AudioSystems") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs GameSystems and a Player, and runs only once.", "OK");
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/_GhostFeedback"))
                AssetDatabase.CreateFolder("Assets", "_GhostFeedback");
            if (!AssetDatabase.IsValidFolder("Assets/_GhostFeedback/Data"))
                AssetDatabase.CreateFolder("Assets/_GhostFeedback", "Data");

            var data = AssetDatabase.LoadAssetAtPath<ScreamData>(DataPath);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<ScreamData>();
                AssetDatabase.CreateAsset(data, DataPath);
                AssetDatabase.SaveAssets();
            }

            // Stays inactive until every reference is assigned.
            var holder = new GameObject("AudioSystems");
            Undo.RegisterCreatedObjectUndo(holder, "Add Microphone System");
            holder.SetActive(false);
            holder.AddComponent<AudioDetectionManager>();
            var screams = holder.AddComponent<ScreamDetectionSystem>();
            var panel = holder.AddComponent<MicrophonePanel>();

            var screamData = new SerializedObject(screams);
            screamData.FindProperty("data").objectReferenceValue = data;
            screamData.ApplyModifiedProperties();

            var panelData = new SerializedObject(panel);
            panelData.FindProperty("game").objectReferenceValue = game;
            panelData.FindProperty("player").objectReferenceValue = player;
            panelData.ApplyModifiedProperties();

            holder.SetActive(true);
            EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
        }
    }
}
