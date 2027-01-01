using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GhostFeedback.EditorTools
{
    /// <summary>
    /// Swaps box placeholders for real models. Colliders stay on the placeholders,
    /// so walking and ghost paths do not change. Run it again after each rebuild.
    /// </summary>
    public class CafeAssetMap : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public string placeholder;
            [Tooltip("Used in turn. Empty slots are filled by file name when applied.")]
            public GameObject[] models = new GameObject[0];
            [Tooltip("Turn the model if it faces the wrong way: 90, 180 or 270.")]
            public float yaw;
            [Tooltip("Height compared with the box. Chairs need room for a backrest.")]
            [Min(0.1f)] public float height = 1f;
            [HideInInspector] public string[] fileNames;
            [HideInInspector] public string alsoHide = "";
        }

        public List<Entry> entries = new List<Entry>();

        private const string MapPath = "Assets/_GhostFeedback/Data/CafeAssets.asset";
        private const string ModelFolder = "Assets/_GhostFeedback/Art/ThirdParty";
        private const string ArtName = "Art_Model";

        [MenuItem("Ghost Feedback/Apply Design Assets")]
        private static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Play 모드에서는 저장되지 않아요. Play를 끄고 다시 눌러 주세요.", "OK");
                return;
            }

            var cafe = GameObject.Find("KidsCafeLarge");
            if (cafe == null || !AssetDatabase.IsValidFolder(ModelFolder))
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Open the scene with KidsCafeLarge and put the downloaded models in " + ModelFolder, "OK");
                return;
            }

            var map = LoadMap();
            map.FindModels();

            // Start clean, so running this twice never stacks models.
            var all = cafe.GetComponentsInChildren<Transform>(true);
            foreach (var old in all.Where(t => t != null && t.name == ArtName).ToArray())
                if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

            int placed = 0;
            var missing = new List<string>();
            var parts = cafe.GetComponentsInChildren<Transform>(true);
            foreach (Entry entry in map.entries)
            {
                var spots = parts.Where(t => t.name == entry.placeholder).ToArray();
                var models = entry.models.Where(m => m != null).ToArray();
                foreach (var t in parts.Where(t => t.name == entry.placeholder || t.name == entry.alsoHide))
                    Show(t, models.Length == 0);

                if (models.Length == 0) { missing.Add(entry.placeholder); continue; }
                for (int i = 0; i < spots.Length; i++)
                {
                    Fit(spots[i], models[i % models.Length], entry.yaw, entry.height, cafe.transform);
                    placed++;
                }
            }

            EditorSceneManager.MarkSceneDirty(cafe.scene);
            Selection.activeObject = map;
            Debug.Log($"Placed {placed} models. Still boxes: " + (missing.Count == 0 ? "none" : string.Join(", ", missing)));
        }

        private static void Show(Transform item, bool visible)
        {
            if (!item.TryGetComponent(out Renderer renderer)) return;
            Undo.RecordObject(renderer, "Apply Design Assets");
            renderer.enabled = visible;
        }

        // Scales by height and width, then repeats along the long side of counters and tables.
        private static void Fit(Transform spot, GameObject model, float yaw, float height, Transform parent)
        {
            Vector3 size = spot.GetComponent<Renderer>() != null
                ? Vector3.Scale(spot.GetComponent<MeshFilter>().sharedMesh.bounds.size, spot.lossyScale) : Vector3.one;

            var holder = new GameObject(ArtName).transform;
            Undo.RegisterCreatedObjectUndo(holder.gameObject, "Apply Design Assets");
            holder.SetParent(parent, false);

            Bounds bounds = Measure(model, yaw);
            bool longX = size.x > size.z * 1.5f, longZ = size.z > size.x * 1.5f;
            if ((longX && bounds.size.z > bounds.size.x * 1.1f) || (longZ && bounds.size.x > bounds.size.z * 1.1f))
            {
                yaw += 90f;
                bounds = Measure(model, yaw);
            }

            Vector3 unit = bounds.size;
            if (unit.x < 0.0001f || unit.y < 0.0001f || unit.z < 0.0001f) return;
            float scale = size.y * height / unit.y;
            if (!longX) scale = Mathf.Min(scale, size.x / unit.x);
            if (!longZ) scale = Mathf.Min(scale, size.z / unit.z);

            int axis = longX ? 0 : 2;
            int count = longX || longZ ? Mathf.Max(1, Mathf.FloorToInt(size[axis] / (unit[axis] * scale) + 0.1f)) : 1;
            for (int i = 0; i < count; i++)
            {
                var copy = (GameObject)PrefabUtility.InstantiatePrefab(model, holder);
                copy.transform.localRotation = Quaternion.Euler(0, yaw, 0) * model.transform.localRotation;
                copy.transform.localScale = model.transform.localScale * scale;
                Vector3 position = Vector3.zero;
                position[axis] = ((i + 0.5f) / count - 0.5f) * size[axis];
                position.y = -size.y / 2f;
                var foot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                copy.transform.localPosition = position - foot * scale;
                foreach (Collider extra in copy.GetComponentsInChildren<Collider>()) extra.enabled = false;
            }
            holder.SetPositionAndRotation(spot.position, spot.rotation);
        }

        private static Bounds Measure(GameObject model, float yaw)
        {
            var copy = Object.Instantiate(model);
            copy.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0, yaw, 0) * model.transform.localRotation);
            var renderers = copy.GetComponentsInChildren<Renderer>();
            var bounds = renderers.Length > 0 ? renderers[0].bounds : new Bounds();
            foreach (Renderer renderer in renderers) bounds.Encapsulate(renderer.bounds);
            Object.DestroyImmediate(copy);
            return bounds;
        }

        private void FindModels()
        {
            string Clean(string text) => new string(text.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
            var found = new Dictionary<string, GameObject>();
            foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { ModelFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string key = Clean(Path.GetFileNameWithoutExtension(path));
                if (!found.ContainsKey(key) || path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
                    found[key] = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }

            foreach (Entry entry in entries)
            {
                // Anything chosen by hand in the Inspector wins.
                if (entry.models.Any(m => m != null) || entry.fileNames == null) continue;
                entry.models = entry.fileNames.Select(Clean).Where(found.ContainsKey).Select(n => found[n]).ToArray();
            }
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }

        private static CafeAssetMap LoadMap()
        {
            var map = AssetDatabase.LoadAssetAtPath<CafeAssetMap>(MapPath);
            if (map != null) return map;

            map = CreateInstance<CafeAssetMap>();
            void Add(string placeholder, params string[] fileNames) =>
                map.entries.Add(new Entry { placeholder = placeholder, fileNames = fileNames });
            Add("Chair", "chairCushion", "chair");
            Add("Stool", "stoolBar", "stoolBarSquare");
            Add("CafeTable", "tableRound");
            Add("PartyTable", "tableCloth", "table");
            Add("Counter", "kitchenBar", "kitchenCabinet");
            Add("KitchenCounter", "kitchenCabinet");
            Add("KitchenIsland", "kitchenCabinetDrawer", "kitchenCabinet");
            Add("Freezer", "kitchenFridgeLarge", "kitchenFridge");
            Add("ShoeShelf", "bookcaseOpenLow", "bookcaseClosedWide");
            Add("SmallToilet", "toilet");
            Add("SinkCounter", "bathroomCabinet", "bathroomSink");
            Add("CostumeRack", "coatRackStanding", "bookcaseOpen");
            Add("Crate", "cardboardBoxClosed", "cardboardBoxOpen");
            Add("ArcadeCabinet", "arcade-machine", "pinball", "claw-machine", "dance-machine", "gambling-machine");
            map.entries[map.entries.Count - 1].alsoHide = "ArcadeScreen";
            map.entries.Find(e => e.placeholder == "Chair").height = 1.9f;
            map.entries.Find(e => e.placeholder == "SmallToilet").height = 1.8f;

            if (!AssetDatabase.IsValidFolder("Assets/_GhostFeedback/Data"))
                AssetDatabase.CreateFolder("Assets/_GhostFeedback", "Data");
            AssetDatabase.CreateAsset(map, MapPath);
            return map;
        }
    }
}
