using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    /// <summary>Rebuilds the window prefab and closes the upstairs bathroom gap.</summary>
    public static class SuburbanWindowFix
    {
        private const string PrefabPath = "Assets/_GhostFeedback/Prefabs/SashWindow.prefab";

        [MenuItem("Ghost Feedback/Fix Windows And Bathroom Gap")]
        private static void Fix()
        {
            var house = GameObject.Find("SuburbanHouse");
            if (house == null || AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback", "Open the scene with SuburbanHouse.", "OK");
                return;
            }

            RebuildWindow();
            CloseBathroomGap(house.transform);
            EditorSceneManager.MarkSceneDirty(house.scene);
        }

        private static void RebuildWindow()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            Material glass = root.transform.Find("Glass").GetComponent<Renderer>().sharedMaterial;
            Transform oldFrame = root.transform.Find("FrameH") ?? root.transform.Find("Frame");
            Material white = oldFrame.GetComponent<Renderer>().sharedMaterial;

            for (int i = root.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(root.transform.GetChild(i).gameObject);

            // Glass inside a border, thin dividers that stop at the border, and a sill.
            Part(root, "Glass", 0f, 0f, 1.5f, 1.1f, 0.2f, glass);
            Part(root, "Frame", 0f, 0.6f, 1.66f, 0.1f, 0.25f, white);
            Part(root, "Frame", 0f, -0.6f, 1.66f, 0.1f, 0.25f, white);
            Part(root, "Frame", -0.78f, 0f, 0.1f, 1.1f, 0.25f, white);
            Part(root, "Frame", 0.78f, 0f, 0.1f, 1.1f, 0.25f, white);
            Part(root, "Divider", 0f, 0f, 1.46f, 0.035f, 0.22f, white);
            Part(root, "Divider", 0f, 0f, 0.035f, 1.1f, 0.215f, white);
            Part(root, "Sill", 0f, -0.68f, 1.8f, 0.06f, 0.32f, white);

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void Part(GameObject root, string name, float x, float y,
            float width, float height, float depth, Material material)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(root.transform, false);
            part.transform.localPosition = new Vector3(x, y, 0f);
            part.transform.localScale = new Vector3(width, height, depth);
            part.GetComponent<Renderer>().sharedMaterial = material;
        }

        // The bathroom's east wall stopped short of its south wall.
        private static void CloseBathroomGap(Transform house)
        {
            var gap = new Vector3(0f, 4.495f, 0.66f);
            Transform sample = null;
            foreach (Transform part in house)
            {
                if (part.name != "Wall") continue;
                if (Vector3.Distance(part.localPosition, gap) < 0.05f) return;
                if (part.localPosition.y > 3f) sample = part;
            }
            if (sample == null) return;

            var wall = Object.Instantiate(sample.gameObject, house);
            Undo.RegisterCreatedObjectUndo(wall, "Close Bathroom Gap");
            // Keeps the "Wall" prefix so ghosts treat it as a wall.
            wall.name = "Wall";
            wall.transform.localPosition = gap;
            wall.transform.localScale = new Vector3(0.18f, 2.99f, 0.75f);
        }
    }
}
