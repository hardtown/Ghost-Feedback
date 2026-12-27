using System;
using GhostFeedback.Core;
using UnityEngine;

namespace GhostFeedback.Ghosts
{
    /// <summary>Walks straight at its target. NavMesh can replace this once the house has rooms.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class ChaserGhost : MonoBehaviour, ILoopResettable
    {
        [SerializeField] private GhostData data;
        [SerializeField] private Transform target;
        [SerializeField] private Transform visual;
        [SerializeField] private Renderer[] eyes;

        private CharacterController controller;
        private Vector3 startPosition;
        private Quaternion startRotation;
        private float waitTimer;
        private int level;

        public bool Active { get; set; }
        public event Action Caught;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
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

        public void SetLevel(int newLevel)
        {
            level = newLevel;
            if (level == 0 || eyes == null) return;

            foreach (Renderer eye in eyes) eye.material.color = Color.red;
        }

        public void ResetForLoop()
        {
            if (controller == null || data == null) return;

            controller.enabled = false;
            transform.SetPositionAndRotation(startPosition, startRotation);
            controller.enabled = true;
            waitTimer = data.startDelay;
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

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;

            if (toTarget.magnitude <= data.catchDistance)
            {
                Caught?.Invoke();
                return;
            }

            Vector3 direction = toTarget.normalized;
            transform.rotation = Quaternion.LookRotation(direction);
            float speed = data.moveSpeed + level * data.speedPerLevel;
            controller.Move(direction * (speed * Time.deltaTime));
        }
    }
}
