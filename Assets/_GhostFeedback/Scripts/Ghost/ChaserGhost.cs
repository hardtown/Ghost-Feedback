using System;
using System.Collections.Generic;
using GhostFeedback.Core;
using UnityEngine;

namespace GhostFeedback.Ghosts
{
    /// <summary>
    /// Finds its way around walls on a small grid. It is a ghost, so doors and
    /// furniture never block it. Walls are BoxColliders whose name starts with "Wall".
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class ChaserGhost : MonoBehaviour, ILoopResettable
    {
        private const float CellSize = 0.4f;
        private const float Clearance = 0.25f;

        [SerializeField] private GhostData data;
        [SerializeField] private Transform target;
        [SerializeField] private Transform visual;
        [SerializeField] private Renderer[] eyes;

        private readonly List<Bounds> walls = new List<Bounds>();
        private Vector3 origin, startPosition, waypoint;
        private Quaternion startRotation;
        private int width, depth;
        private float waitTimer, pathTimer;
        private int level;

        public bool Active { get; set; }
        public event Action Caught;

        private void Awake()
        {
            // Movement is path based, so physics collision is not used.
            GetComponent<CharacterController>().enabled = false;
            startPosition = transform.position;
            startRotation = transform.rotation;

            if (data == null || target == null || visual == null)
            {
                Debug.LogError("ChaserGhost: assign Data, Target and Visual.", this);
                enabled = false;
                return;
            }

            waitTimer = data.startDelay;
        }

        private void Start()
        {
            var area = new Bounds(startPosition, Vector3.zero);

            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
                foreach (BoxCollider box in root.GetComponentsInChildren<BoxCollider>())
                {
                    if (!box.name.StartsWith("Wall")) continue;

                    Bounds bounds = box.bounds;
                    // Only walls on the ghost's own floor.
                    float height = startPosition.y + 1f;
                    if (bounds.min.y > height || bounds.max.y < height) continue;
                    area.Encapsulate(bounds);
                    bounds.Expand(Clearance * 2f);
                    walls.Add(bounds);
                }

            origin = area.min;
            width = Mathf.CeilToInt(area.size.x / CellSize) + 1;
            depth = Mathf.CeilToInt(area.size.z / CellSize) + 1;
        }

        public void SetLevel(int newLevel)
        {
            level = newLevel;
            if (level == 0 || eyes == null) return;

            foreach (Renderer eye in eyes) eye.material.color = Color.red;
        }

        public void ResetForLoop()
        {
            if (data == null) return;

            transform.SetPositionAndRotation(startPosition, startRotation);
            waitTimer = data.startDelay;
            pathTimer = 0f;
        }

        private void Update()
        {
            visual.localPosition = Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.08f);

            if (!Active) return;

            if (waitTimer > 0f)
            {
                waitTimer -= Time.deltaTime;
                return;
            }

            if (Mathf.Abs(target.position.y - transform.position.y) > 1.5f) return;

            Vector3 goal = target.position;
            goal.y = transform.position.y;
            bool canSee = IsClear(transform.position, goal);

            if (canSee && Vector3.Distance(transform.position, goal) <= data.catchDistance)
            {
                Caught?.Invoke();
                return;
            }

            pathTimer -= Time.deltaTime;
            if (canSee) waypoint = goal;
            else if (pathTimer <= 0f || Vector3.Distance(transform.position, waypoint) < 0.1f)
            {
                waypoint = NextWaypoint(goal);
                pathTimer = 0.25f;
            }

            Vector3 direction = waypoint - transform.position;
            if (direction.sqrMagnitude < 0.0001f) return;

            transform.rotation = Quaternion.LookRotation(direction);
            float speed = data.moveSpeed + level * data.speedPerLevel;
            transform.position = Vector3.MoveTowards(transform.position, waypoint, speed * Time.deltaTime);
        }

        private bool Blocked(Vector3 point)
        {
            foreach (Bounds wall in walls)
                if (point.x > wall.min.x && point.x < wall.max.x
                    && point.z > wall.min.z && point.z < wall.max.z) return true;
            return false;
        }

        private bool IsClear(Vector3 from, Vector3 to)
        {
            int steps = Mathf.CeilToInt(Vector3.Distance(from, to) / 0.1f);
            for (int i = 1; i <= steps; i++)
                if (Blocked(Vector3.Lerp(from, to, (float)i / steps))) return false;
            return true;
        }

        private Vector2Int Cell(Vector3 point) => new Vector2Int(
            Mathf.RoundToInt((point.x - origin.x) / CellSize),
            Mathf.RoundToInt((point.z - origin.z) / CellSize));

        private Vector3 Point(Vector2Int cell) => new Vector3(
            origin.x + cell.x * CellSize, transform.position.y, origin.z + cell.y * CellSize);

        // Breadth first search from the player back to the ghost.
        private Vector3 NextWaypoint(Vector3 goal)
        {
            var toward = new Dictionary<Vector2Int, Vector2Int>();
            var queue = new Queue<Vector2Int>();
            Vector2Int first = Cell(goal), mine = Cell(transform.position);
            toward[first] = first;
            queue.Enqueue(first);
            Vector2Int[] steps = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

            while (queue.Count > 0 && !toward.ContainsKey(mine))
            {
                Vector2Int cell = queue.Dequeue();
                foreach (Vector2Int step in steps)
                {
                    Vector2Int next = cell + step;
                    if (next.x < 0 || next.y < 0 || next.x >= width || next.y >= depth) continue;
                    if (toward.ContainsKey(next) || (next != mine && Blocked(Point(next)))) continue;

                    toward[next] = cell;
                    queue.Enqueue(next);
                }
            }

            if (!toward.ContainsKey(mine)) return transform.position;

            // Skip ahead to the farthest cell that can be reached in a straight line.
            Vector2Int current = mine;
            Vector3 best = Point(toward[mine]);
            while (current != first)
            {
                current = toward[current];
                if (!IsClear(transform.position, Point(current))) break;
                best = Point(current);
            }
            return best;
        }
    }
}
