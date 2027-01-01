using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace GhostFeedback.EditorTools
{
    /// <summary>
    /// Keeps generated meshes in one small binary file instead of inside the scene file,
    /// so the scene stays well under GitHub's 100 MB limit.
    /// </summary>
    [PreferBinarySerialization]
    public class CafeMeshLibrary : ScriptableObject
    {
        internal static void Store(Transform root)
        {
            string path = $"{CafeKit.Root}/Data/{root.gameObject.scene.name}_Meshes.asset";
            var library = AssetDatabase.LoadAssetAtPath<CafeMeshLibrary>(path);
            if (library == null)
            {
                library = CreateInstance<CafeMeshLibrary>();
                AssetDatabase.CreateAsset(library, path);
            }

            var used = new HashSet<Mesh>();
            var shared = new Dictionary<Hash128, Mesh>();
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                Mesh mesh = filter.sharedMesh;
                if (mesh == null) continue;
                string home = AssetDatabase.GetAssetPath(mesh);
                if (home != "" && home != path) continue;

                if (home == "" && !used.Contains(mesh))
                {
                    // Identical shapes are stored once.
                    Hash128 key = Key(mesh);
                    if (shared.TryGetValue(key, out Mesh same)) filter.sharedMesh = mesh = same;
                    else
                    {
                        shared[key] = mesh;
                        MeshUtility.SetMeshCompression(mesh, ModelImporterMeshCompression.Low);
                        AssetDatabase.AddObjectToAsset(mesh, library);
                    }
                }
                used.Add(mesh);

                // Tiny parts do not need their own shadow.
                if (mesh.bounds.size.magnitude < 0.14f && filter.TryGetComponent(out MeshRenderer renderer))
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
            }

            foreach (Object item in AssetDatabase.LoadAllAssetsAtPath(path))
                if (item is Mesh mesh && !used.Contains(mesh)) DestroyImmediate(mesh, true);

            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
        }

        private static Hash128 Key(Mesh mesh)
        {
            var hash = new Hash128();
            hash.Append(mesh.vertices);
            hash.Append(mesh.uv);
            hash.Append(mesh.triangles);
            return hash;
        }
    }
}
