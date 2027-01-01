using GhostFeedback.Core;
using UnityEngine;

namespace GhostFeedback.Interaction
{
    /// <summary>Put on the hinge object. The door panel is its child.</summary>
    public class Door : MonoBehaviour, IInteractable, ILoopResettable
    {
        [SerializeField, Range(30f, 120f)] private float openAngle = 90f;
        [SerializeField, Min(1f)] private float degreesPerSecond = 160f;

        private Quaternion closedRotation;
        private Quaternion targetRotation;
        private Vector3 closedForward;
        private bool isOpen;

        private float lockedUntil;
        private bool slamming;
        private Collider[] panels;
        private Collider passer;

        public bool IsOpen => isOpen;
        private bool Locked => Time.time < lockedUntil;

        public string Prompt => Locked ? "문이 안 열린다!" : isOpen ? "[E] 문 닫기" : "[E] 문 열기";

        private void Awake()
        {
            closedRotation = targetRotation = transform.localRotation;
            closedForward = transform.forward;
        }

        public void Interact(Transform interactor)
        {
            if (Locked) return;

            slamming = false;
            isOpen = !isOpen;
            if (isOpen) LetThrough(interactor);

            if (!isOpen)
            {
                targetRotation = closedRotation;
                return;
            }

            // Swing away from whoever opens the door.
            float side = Vector3.Dot(closedForward, interactor.position - transform.position);
            float yaw = side < 0f ? -openAngle : openAngle;
            targetRotation = closedRotation * Quaternion.Euler(0f, yaw, 0f);
        }

        /// <summary>Shuts fast and stays locked for a moment.</summary>
        public void Slam(float lockSeconds)
        {
            isOpen = false;
            slamming = true;
            targetRotation = closedRotation;
            lockedUntil = Time.time + lockSeconds;
        }

        public void ResetForLoop()
        {
            lockedUntil = 0f;
            slamming = false;
            isOpen = false;
            transform.localRotation = targetRotation = closedRotation;
        }

        // An open or moving door never blocks the player.
        private void LetThrough(Transform interactor)
        {
            if (passer != null || !interactor.TryGetComponent(out CharacterController body)) return;

            passer = body;
            panels = GetComponentsInChildren<Collider>();
            foreach (Collider panel in panels) Physics.IgnoreCollision(panel, passer, true);
        }

        // Solid again once it is shut and nobody stands in the doorway.
        private void BlockAgain()
        {
            if (passer == null || isOpen || Quaternion.Angle(transform.localRotation, closedRotation) > 0.5f) return;
            foreach (Collider panel in panels)
                if (panel.bounds.Intersects(passer.bounds)) return;

            foreach (Collider panel in panels) Physics.IgnoreCollision(panel, passer, false);
            passer = null;
        }

        private void Update()
        {
            BlockAgain();
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation, targetRotation,
                (slamming ? 900f : degreesPerSecond) * Time.deltaTime);
        }
    }
}
