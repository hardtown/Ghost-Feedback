using GhostFeedback.Player;
using UnityEngine;

namespace GhostFeedback.Core
{
    public enum GameState { Exploring, LoopComplete, Finished }

    /// <summary>Controls the game flow. Loop counting lives in LoopManager.</summary>
    [RequireComponent(typeof(LoopManager))]
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private Transform spawnPoint;

        public GameState State { get; private set; } = GameState.Exploring;
        public LoopManager Loops { get; private set; }

        private void Awake()
        {
            Loops = GetComponent<LoopManager>();

            if (player == null || spawnPoint == null)
            {
                Debug.LogError("GameManager: assign Player and Spawn Point.", this);
                enabled = false;
            }
        }

        public void CompleteLoop()
        {
            if (!enabled || State != GameState.Exploring) return;

            State = Loops.IsFinalLoop ? GameState.Finished : GameState.LoopComplete;
            player.SetControlEnabled(false);
        }

        public void StartNextLoop()
        {
            if (State != GameState.LoopComplete) return;

            Loops.Advance();
            ResetWorld();
            MovePlayerToSpawn();
            State = GameState.Exploring;
            player.SetControlEnabled(true);
        }

        /// <summary>Restarts the current loop, e.g. after being caught.</summary>
        public void RetryLoop()
        {
            if (!enabled || State != GameState.Exploring) return;

            ResetWorld();
            MovePlayerToSpawn();
        }

        private void ResetWorld()
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
                foreach (var resettable in root.GetComponentsInChildren<ILoopResettable>(true))
                    resettable.ResetForLoop();
        }

        private void MovePlayerToSpawn()
        {
            // CharacterController overrides position changes unless it is disabled.
            var controller = player.GetComponent<CharacterController>();
            controller.enabled = false;
            player.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
            controller.enabled = true;
        }
    }
}
