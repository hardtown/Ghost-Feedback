using GhostFeedback.Core;
using GhostFeedback.Feedback;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    public static class FeedbackTestBuilder
    {
        [MenuItem("Ghost Feedback/Add Feedback System")]
        private static void Build()
        {
            var manager = Object.FindAnyObjectByType<GameManager>();
            var sunObject = GameObject.Find("Directional Light");
            Light sun = sunObject != null ? sunObject.GetComponent<Light>() : null;

            if (manager == null || sun == null || manager.GetComponent<FeedbackManager>() != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs GameSystems and a Directional Light, and runs only once.", "OK");
                return;
            }

            GameObject systems = manager.gameObject;

            // The new screen replaces the temporary loop UI.
            if (systems.TryGetComponent(out LoopDebugUI oldUI)) Undo.DestroyObjectImmediate(oldUI);

            var feedback = Undo.AddComponent<FeedbackManager>(systems);
            Undo.AddComponent<FeedbackScreen>(systems);

            var data = new SerializedObject(Undo.AddComponent<DarknessEffect>(systems));
            data.FindProperty("feedback").objectReferenceValue = feedback;
            data.FindProperty("sun").objectReferenceValue = sun;
            data.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(systems.scene);
        }
    }
}
