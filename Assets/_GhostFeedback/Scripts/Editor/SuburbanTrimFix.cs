using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    /// <summary>Recreates every baseboard to match its wall. Safe to run again.</summary>
    public static class SuburbanTrimFix
    {
        [MenuItem("Ghost Feedback/Rebuild Baseboards")]
        private static void Rebuild()
        {
            var house = GameObject.Find("SuburbanHouse");
            var walls = new List<Transform>();
            var boards = new List<Transform>();

            if (house != null)
                foreach (Transform part in house.transform)
                {
                    if (part.name == "Wall") walls.Add(part);
                    else if (part.name == "Baseboard") boards.Add(part);
                }

            if (boards.Count == 0)
            {
                EditorUtility.DisplayDialog("Ghost Feedback", "No baseboards found in SuburbanHouse.", "OK");
                return;
            }

            Material material = boards[0].GetComponent<Renderer>().sharedMaterial;
            foreach (Transform board in boards) Undo.DestroyObjectImmediate(board.gameObject);

            foreach (Transform wall in walls)
            {
                Vector3 size = wall.localScale, position = wall.localPosition;
                bool alongX = Mathf.Abs(size.z - 0.18f) < 0.001f;

                var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Undo.RegisterCreatedObjectUndo(board, "Rebuild Baseboards");
                Object.DestroyImmediate(board.GetComponent<Collider>());
                board.name = "Baseboard";
                board.transform.SetParent(house.transform, false);
                board.transform.localPosition =
                    new Vector3(position.x, position.y - size.y / 2f + 0.06f, position.z);
                // Slightly longer than the wall so that corners close.
                board.transform.localScale = alongX
                    ? new Vector3(size.x + 0.05f, 0.12f, 0.22f)
                    : new Vector3(0.22f, 0.12f, size.z + 0.05f);
                board.GetComponent<Renderer>().sharedMaterial = material;
            }

            EditorSceneManager.MarkSceneDirty(house.scene);
            Debug.Log($"Rebuilt {walls.Count} baseboards.");
        }
    }
}
