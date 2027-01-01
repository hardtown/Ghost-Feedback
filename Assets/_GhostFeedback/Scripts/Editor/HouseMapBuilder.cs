using GhostFeedback.Interaction;
using GhostFeedback.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GhostFeedback.EditorTools
{
    /// <summary>Greybox house: one corridor and four rooms. North is +Z.</summary>
    public static class HouseMapBuilder
    {
        private const float WallHeight = 3f;

        [MenuItem("Ghost Feedback/Build House Map")]
        private static void Build()
        {
            var player = Object.FindAnyObjectByType<PlayerController>();

            if (player == null || GameObject.Find("House") != null)
            {
                EditorUtility.DisplayDialog("Ghost Feedback",
                    "Needs a Player and no existing House. Nothing was changed.", "OK");
                return;
            }

            // The old test room is hidden, not deleted.
            Hide("Environment");
            Hide("TestDoor");

            var house = Create("House", null);

            var wall = new Color(0.98f, 0.85f, 0.78f);
            Floor(house, "Corridor", 0f, 0f, 3f, 16f, new Color(0.75f, 0.6f, 0.45f));
            Floor(house, "LivingRoom", -4.25f, -4f, 5.5f, 8f, new Color(0.7f, 0.85f, 0.65f));
            Floor(house, "Bedroom", -4.25f, 4f, 5.5f, 8f, new Color(0.65f, 0.75f, 0.95f));
            Floor(house, "Kitchen", 4.25f, -4f, 5.5f, 8f, new Color(0.98f, 0.9f, 0.6f));
            Floor(house, "PlayRoom", 4.25f, 4f, 5.5f, 8f, new Color(0.9f, 0.7f, 0.85f));

            // Outer walls
            Wall(house, 0f, 8f, 14.2f, 0.2f, wall);
            Wall(house, 0f, -8f, 14.2f, 0.2f, wall);
            Wall(house, 7f, 0f, 0.2f, 16f, wall);
            Wall(house, -7f, 0f, 0.2f, 16f, wall);

            // Corridor walls, with doorways at z = -4 and z = 4
            foreach (float x in new[] { -1.5f, 1.5f })
            {
                Wall(house, x, -6.3f, 0.2f, 3.4f, wall);
                Wall(house, x, 0f, 0.2f, 6.8f, wall);
                Wall(house, x, 6.3f, 0.2f, 3.4f, wall);
                AddDoor(house, x, -4f);
                AddDoor(house, x, 4f);
            }

            // Walls between rooms
            Wall(house, -4.25f, 0f, 5.5f, 0.3f, wall);
            Wall(house, 4.25f, 0f, 5.5f, 0.3f, wall);

            Move(player.gameObject, new Vector3(0f, 0.05f, -7f), 0f);
            Move(GameObject.Find("SpawnPoint"), new Vector3(0f, 0.05f, -7f), 0f);
            Move(GameObject.Find("ExitZone"), new Vector3(5f, 0f, 6f), 0f);
            Move(GameObject.Find("ChaserGhost"), new Vector3(0f, 0.05f, 7f), 180f);
            Move(GameObject.Find("WallHand"), new Vector3(1.4f, 1.1f, 0f), -90f);

            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        }

        private static GameObject Create(string name, Transform parent)
        {
            var created = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(created, "Build House Map");
            if (parent != null) created.transform.SetParent(parent, false);
            return created;
        }

        private static void Hide(string name)
        {
            var found = GameObject.Find(name);
            if (found == null) return;

            Undo.RecordObject(found, "Build House Map");
            found.SetActive(false);
        }

        private static void Move(GameObject item, Vector3 position, float yaw)
        {
            if (item == null) return;

            Undo.RecordObject(item.transform, "Build House Map");
            item.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        }

        private static void Floor(GameObject house, string name, float x, float z,
            float width, float depth, Color color)
        {
            Box(house.transform, name, new Vector3(x, -0.1f, z), new Vector3(width, 0.2f, depth), color);
        }

        private static void Wall(GameObject house, float x, float z, float width, float depth, Color color)
        {
            Box(house.transform, "Wall", new Vector3(x, WallHeight / 2f, z),
                new Vector3(width, WallHeight, depth), color);
        }

        private static void AddDoor(GameObject house, float x, float z)
        {
            var hinge = Create("Door", house.transform);
            hinge.transform.SetPositionAndRotation(new Vector3(x, 0f, z - 0.6f), Quaternion.Euler(0f, -90f, 0f));
            Undo.AddComponent<Door>(hinge);

            Box(hinge.transform, "Panel", new Vector3(0.6f, 1.1f, 0f), new Vector3(1.2f, 2.2f, 0.1f),
                new Color(0.6f, 0.35f, 0.2f));

            // Fills the gap above the door.
            Box(house.transform, "Lintel", new Vector3(x, 2.6f, z), new Vector3(0.2f, 0.8f, 1.2f),
                new Color(0.98f, 0.85f, 0.78f));
        }

        private static void Box(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Undo.RegisterCreatedObjectUndo(box, "Build House Map");
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;

            var renderer = box.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(renderer.sharedMaterial) { color = color };
        }
    }
}
