using GhostFeedback.Interaction;
using UnityEngine;

namespace GhostFeedback.Horror
{
    /// <summary>One scare. TryStart returns false if it cannot happen right now.</summary>
    public abstract class HorrorEvent
    {
        public abstract bool TryStart();
        /// <summary>Returns false once the event is over.</summary>
        public virtual bool Tick(float deltaTime) => false;
        public virtual void Stop() { }
    }

    public class FlickerEvent : HorrorEvent
    {
        private float time;
        public float Factor { get; private set; } = 1f;

        public override bool TryStart() { time = 2f; return true; }

        public override bool Tick(float deltaTime)
        {
            time -= deltaTime;
            Factor = Mathf.PerlinNoise(Time.time * 18f, 0f) > 0.5f ? 1f : 0.05f;
            return time > 0f;
        }

        public override void Stop() => Factor = 1f;
    }

    public class DoorSlamEvent : HorrorEvent
    {
        private readonly Door[] doors;
        private readonly Transform player;
        private readonly AudioSource audio;

        public DoorSlamEvent(Door[] doors, Transform player, AudioSource audio)
        {
            this.doors = doors;
            this.player = player;
            this.audio = audio;
        }

        /// <summary>Shuts open doors near the player, but never one they stand in.</summary>
        public static bool SlamOpenDoors(Door[] doors, Transform player, AudioSource audio)
        {
            bool any = false;
            foreach (Door door in doors)
            {
                float distance = Vector3.Distance(door.transform.position, player.position);
                if (!door.IsOpen || distance < 1.6f || distance > 7f) continue;

                door.Slam(2f);
                AudioSource.PlayClipAtPoint(audio.clip, door.transform.position);
                any = true;
            }
            return any;
        }

        public override bool TryStart()
        {
            if (doors.Length == 0) return false;
            if (SlamOpenDoors(doors, player, audio)) return true;

            Door door = doors[Random.Range(0, doors.Length)];
            float distance = Vector3.Distance(door.transform.position, player.position);
            if (distance < 2f || distance > 8f) return false;

            door.Interact(player);
            // Plays at that spot without moving the Horror object.
            AudioSource.PlayClipAtPoint(audio.clip, door.transform.position);
            return true;
        }
    }

    /// <summary>A ghost watches from ahead and vanishes when you look at it.</summary>
    public class PeekEvent : HorrorEvent
    {
        private readonly Transform ghost;
        private readonly Transform view;
        private float life, seen;

        public PeekEvent(Transform ghost, Transform view)
        {
            this.ghost = ghost;
            this.view = view;
        }

        public override bool TryStart()
        {
            Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, forward) * Random.Range(-1f, 1f);
            Vector3 spot = view.position + forward * Random.Range(4f, 6f) + side;
            if (Physics.Linecast(view.position, spot)) return false;

            ghost.localScale = Vector3.one;
            ghost.position = spot;
            ghost.rotation = Quaternion.LookRotation(view.position - spot);
            ghost.gameObject.SetActive(true);
            life = 5f;
            seen = 0f;
            return true;
        }

        public override bool Tick(float deltaTime)
        {
            life -= deltaTime;
            if (Vector3.Angle(view.forward, ghost.position - view.position) < 15f) seen += deltaTime;
            return life > 0f && seen < 0.6f;
        }

        public override void Stop() => ghost.gameObject.SetActive(false);
    }

    /// <summary>A face that pushes out of a nearby wall.</summary>
    public class FaceEvent : HorrorEvent
    {
        private const float Duration = 0.9f;

        private readonly Transform ghost;
        private readonly Transform view;
        private readonly AudioSource audio;
        private readonly Door[] doors;
        private readonly Transform player;
        private Vector3 point, normal;
        private float life;

        public FaceEvent(Transform ghost, Transform view, AudioSource audio, Door[] doors, Transform player)
        {
            this.doors = doors;
            this.player = player;
            this.ghost = ghost;
            this.view = view;
            this.audio = audio;
        }

        public override bool TryStart()
        {
            Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized;

            foreach (float angle in new[] { 0f, -25f, 25f })
            {
                Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * forward;
                if (!Physics.Raycast(view.position, direction, out RaycastHit hit, 4f)) continue;
                if (hit.collider.name != "Wall" || hit.distance < 0.8f) continue;

                point = hit.point;
                normal = hit.normal;
                life = Duration;
                ghost.gameObject.SetActive(true);
                Tick(0f);
                AudioSource.PlayClipAtPoint(audio.clip, point);
                DoorSlamEvent.SlamOpenDoors(doors, player, audio);
                return true;
            }

            return false;
        }

        public override bool Tick(float deltaTime)
        {
            life -= deltaTime;
            // Starts hidden inside the wall and pushes out quickly.
            float out01 = Mathf.Clamp01((Duration - life) / 0.12f);
            ghost.localScale = new Vector3(1.4f, 1.4f, 1f);
            ghost.position = point + normal * Mathf.Lerp(-0.25f, 0.03f, out01);
            ghost.rotation = Quaternion.LookRotation(normal);
            return life > 0f;
        }

        public override void Stop() => ghost.gameObject.SetActive(false);
    }
}
