using GhostFeedback.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GhostFeedback.Interaction
{
    /// <summary>Finds what the player is looking at and uses it with E.</summary>
    [RequireComponent(typeof(PlayerController))]
    public class InteractionManager : MonoBehaviour
    {
        [SerializeField] private Transform viewOrigin;
        [SerializeField, Min(0.5f)] private float range = 2.2f;

        private PlayerController player;
        private InputAction interact;
        private IInteractable current;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
            interact = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");

            if (viewOrigin == null)
            {
                Debug.LogError("InteractionManager: assign View Origin (Main Camera).", this);
                enabled = false;
            }
        }

        private void OnEnable() => interact?.Enable();
        private void OnDisable()
        {
            interact?.Disable();
            current = null;
        }
        private void OnDestroy() => interact?.Dispose();

        private void Update()
        {
            current = player.ControlEnabled ? FindTarget() : null;

            if (current != null && interact.WasPressedThisFrame())
                current.Interact(transform);
        }

        private IInteractable FindTarget()
        {
            // The closest hit wins, so walls block interaction.
            bool hitSomething = Physics.Raycast(viewOrigin.position, viewOrigin.forward,
                out RaycastHit hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            return hitSomething ? hit.collider.GetComponentInParent<IInteractable>() : null;
        }

        // Temporary prompt until UIManager exists.
        private void OnGUI()
        {
            if (current == null) return;

            var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 24 };
            GUI.Label(new Rect(0f, Screen.height * 0.6f, Screen.width, 40f), current.Prompt, style);
        }
    }
}
