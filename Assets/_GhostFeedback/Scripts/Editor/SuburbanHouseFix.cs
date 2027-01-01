using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    /// <summary>Fixes walls poking through floors and light leaking. Safe to run twice.</summary>
    public static class SuburbanHouseFix
    {
        private const float FloorHeight = 3f, Trim = 0.01f;

        // Corners stop at the wall centre lines, which leaves a notch. Fill it and
        // move the two windows that cross a wall or the TV.
        [MenuItem("Ghost Feedback/Fix Corners And Windows")]
        private static void FixCorners()
        {
            var house = GameObject.Find("SuburbanHouse");
            if (house == null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback", "Open the scene with SuburbanHouse.", "OK");
                return;
            }

            var walls = new System.Collections.Generic.List<Transform>();
            foreach (Transform part in house.transform)
                if (part.name == "Wall") walls.Add(part);

            int corners = 0;
            foreach (Transform wall in walls)
            {
                bool alongX = Mathf.Abs(wall.localScale.z - 0.18f) < 0.001f;
                int axis = alongX ? 0 : 2, cross = alongX ? 2 : 0;

                foreach (float side in new[] { -1f, 1f })
                {
                    Vector3 position = wall.localPosition, scale = wall.localScale;
                    float end = position[axis] + side * scale[axis] / 2f;

                    // Extend only an end that meets a wall running the other way.
                    bool meets = walls.Exists(other =>
                    {
                        Vector3 p = other.localPosition, size = other.localScale;
                        return Mathf.Abs(size[axis] - 0.18f) < 0.001f
                            && Mathf.Abs(p.y - position.y) < 0.1f
                            && Mathf.Abs(p[axis] - end) < 0.01f
                            && Mathf.Abs(position[cross] - p[cross]) <= size[cross] / 2f + 0.01f;
                    });
                    if (!meets) continue;

                    Undo.RecordObject(wall, "Fix Corners And Windows");
                    scale[axis] += 0.085f;
                    position[axis] += side * 0.0425f;
                    wall.localScale = scale;
                    wall.localPosition = position;
                    corners++;
                }
            }

            // Plan feet: x = (feet - 28) * 0.33
            foreach (Transform part in house.transform)
            {
                if (part.name == "Window")
                {
                    MoveX(part, 6f, 5.5f, 5f);
                    MoveX(part, 15f, 15.5f, 5f);
                    if (part.localPosition.y > 3f) MoveX(part, 23f, 25f, 40f);
                }
                if (part.name == "TV") MoveX(part, 10f, 10.5f, 6f);
            }

            EditorSceneManager.MarkSceneDirty(house.scene);
            Debug.Log($"Closed {corners} wall ends.");
        }

        private static void MoveX(Transform item, float fromFeet, float toFeet, float planY)
        {
            Vector3 position = item.localPosition;
            if (Mathf.Abs(position.x - (fromFeet - 28f) * 0.33f) > 0.05f) return;
            if (Mathf.Abs(position.z - (22f - planY) * 0.33f) > 1f) return;

            Undo.RecordObject(item, "Fix Corners And Windows");
            position.x = (toFeet - 28f) * 0.33f;
            item.localPosition = position;
        }

        [MenuItem("Ghost Feedback/Fix Walls And Lights")]
        private static void Fix()
        {
            var house = GameObject.Find("SuburbanHouse");
            if (house == null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback", "Open the scene with SuburbanHouse.", "OK");
                return;
            }

            int walls = 0, lights = 0;

            foreach (Transform part in house.transform)
            {
                if (part.name != "Wall" && part.name != "Lintel") continue;

                Vector3 position = part.localPosition, scale = part.localScale;
                float top = position.y + scale.y / 2f;
                if (Mathf.Abs(top - Mathf.Round(top / FloorHeight) * FloorHeight) > 0.002f) continue;

                // Keep the bottom in place and end just below the floor above.
                Undo.RecordObject(part, "Fix Walls And Lights");
                scale.y -= Trim;
                position.y -= Trim / 2f;
                part.localScale = scale;
                part.localPosition = position;
                walls++;
            }

            foreach (Light lamp in house.GetComponentsInChildren<Light>(true))
            {
                Undo.RecordObject(lamp, "Fix Walls And Lights");
                lamp.shadows = LightShadows.Hard;
                lights++;
            }

            EditorSceneManager.MarkSceneDirty(house.scene);
            Debug.Log($"Fixed {walls} walls and {lights} lamps.");
        }
    }
}
