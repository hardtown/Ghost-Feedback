using GhostFeedback.Player;
using UnityEngine;

namespace GhostFeedback.Core
{
    /// <summary>Trigger zone that ends the current loop.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class LoopExit : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;

        private void OnTriggerEnter(Collider other)
        {
            if (gameManager != null && other.GetComponent<PlayerController>() != null)
                gameManager.CompleteLoop();
        }
    }
}
