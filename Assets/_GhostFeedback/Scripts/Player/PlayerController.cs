using UnityEngine;
using UnityEngine.InputSystem;

namespace GhostFeedback.Player
{
    /// <summary>First-person movement and mouse look. Knows nothing about game state.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraPivot;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float walkSpeed = 2.8f;
        [SerializeField, Min(0f)] private float sprintSpeed = 4.8f;
        [SerializeField] private float gravity = -20f;

        [Header("Look")]
        [SerializeField, Range(0.01f, 1f)] private float mouseSensitivity = 0.1f;
        [SerializeField, Range(30f, 89f)] private float maxPitch = 80f;

        private CharacterController controller;
        private InputAction move, look, sprint, unlock, relock;
        private float pitch;
        private float verticalVelocity;

        /// <summary>Set false for menus, the feedback screen, or cutscenes.</summary>
        public bool ControlEnabled { get; private set; } = true;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();

            if (cameraPivot == null)
            {
                Debug.LogError("PlayerController: assign Camera Pivot in the Inspector.", this);
                enabled = false;
                return;
            }

            move = new InputAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");

            look = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
            sprint = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
            unlock = new InputAction("Unlock", InputActionType.Button, "<Keyboard>/escape");
            relock = new InputAction("Relock", InputActionType.Button, "<Mouse>/leftButton");
        }

        private void OnEnable()
        {
            if (move == null) return;
            move.Enable();
            look.Enable();
            sprint.Enable();
            unlock.Enable();
            relock.Enable();
            SetCursorLocked(ControlEnabled);
        }

        private void OnDisable()
        {
            if (move == null) return;
            move.Disable();
            look.Disable();
            sprint.Disable();
            unlock.Disable();
            relock.Disable();
            SetCursorLocked(false);
        }

        private void OnDestroy()
        {
            move?.Dispose();
            look?.Dispose();
            sprint?.Dispose();
            unlock?.Dispose();
            relock?.Dispose();
        }

        public void SetControlEnabled(bool value)
        {
            ControlEnabled = value;
            SetCursorLocked(value);
        }

        private void Update()
        {
            if (ControlEnabled)
            {
                if (unlock.WasPressedThisFrame()) SetCursorLocked(false);
                else if (relock.WasPressedThisFrame()) SetCursorLocked(true);

                if (Cursor.lockState == CursorLockMode.Locked) Look();
            }

            Move();
        }

        private void Look()
        {
            // Mouse delta is already per-frame, so no Time.deltaTime here.
            Vector2 delta = look.ReadValue<Vector2>() * mouseSensitivity;

            transform.Rotate(0f, delta.x, 0f);
            pitch = Mathf.Clamp(pitch - delta.y, -maxPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void Move()
        {
            Vector2 input = ControlEnabled
                ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f)
                : Vector2.zero;

            float speed = sprint.IsPressed() ? sprintSpeed : walkSpeed;
            Vector3 velocity = (transform.right * input.x + transform.forward * input.y) * speed;

            // A small downward force keeps the controller grounded on slopes and steps.
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;
            velocity.y = verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }

        private static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
