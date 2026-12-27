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

        public string Prompt => isOpen ? "[E] 문 닫기" : "[E] 문 열기";

        private void Awake()
        {
            closedRotation = targetRotation = transform.localRotation;
            closedForward = transform.forward;
        }

        public void Interact(Transform interactor)
        {
            isOpen = !isOpen;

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

        public void ResetForLoop()
        {
            isOpen = false;
            transform.localRotation = targetRotation = closedRotation;
        }

        private void Update()
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation, targetRotation, degreesPerSecond * Time.deltaTime);
        }
    }
}
