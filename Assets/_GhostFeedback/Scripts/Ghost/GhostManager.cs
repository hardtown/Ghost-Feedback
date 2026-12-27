using GhostFeedback.Core;
using GhostFeedback.Feedback;
using UnityEngine;

namespace GhostFeedback.Ghosts
{
    /// <summary>Connects ghosts to the game flow and feedback levels.</summary>
    public class GhostManager : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private FeedbackManager feedback;
        [SerializeField] private ChaserGhost[] ghosts;

        private float messageUntil;

        private void OnEnable()
        {
            foreach (ChaserGhost ghost in ghosts) ghost.Caught += OnCaught;
            feedback.Changed += ApplyLevels;
        }

        private void OnDisable()
        {
            foreach (ChaserGhost ghost in ghosts) ghost.Caught -= OnCaught;
            feedback.Changed -= ApplyLevels;
        }

        private void Update()
        {
            foreach (ChaserGhost ghost in ghosts)
                ghost.Active = game.State == GameState.Exploring;
        }

        private void ApplyLevels()
        {
            int level = feedback.GetLevel(FeedbackType.NotScaryEnough);
            foreach (ChaserGhost ghost in ghosts) ghost.SetLevel(level);
        }

        private void OnCaught()
        {
            messageUntil = Time.time + 2f;
            game.RetryLoop();
        }

        private void OnGUI()
        {
            if (Time.time >= messageUntil) return;

            var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 32 };
            GUI.Label(new Rect(0f, Screen.height * 0.3f, Screen.width, 50f), "잡혔다!", style);
        }
    }
}
