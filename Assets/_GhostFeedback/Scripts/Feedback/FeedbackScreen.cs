using GhostFeedback.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GhostFeedback.Feedback
{
    /// <summary>Temporary IMGUI screen: loop counter and the three choices.</summary>
    [RequireComponent(typeof(GameManager), typeof(FeedbackManager))]
    public class FeedbackScreen : MonoBehaviour
    {
        private static readonly string[] Options =
        {
            "1. 집이 너무 밝아요",
            "2. 귀신이 별로 안 무서워요",
            "3. 점프 스케어가 부족해요"
        };

        private GameManager game;
        private FeedbackManager feedback;

        private void Awake()
        {
            game = GetComponent<GameManager>();
            feedback = GetComponent<FeedbackManager>();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.digit1Key.wasPressedThisFrame) Choose(FeedbackType.TooBright);
            else if (keyboard.digit2Key.wasPressedThisFrame) Choose(FeedbackType.NotScaryEnough);
            else if (keyboard.digit3Key.wasPressedThisFrame) Choose(FeedbackType.NotEnoughJumpScares);
        }

        private void Choose(FeedbackType type)
        {
            // Ignores input unless a loop has just ended, so a choice counts only once.
            if (game.State != GameState.LoopComplete) return;

            feedback.Apply(type);
            game.StartNextLoop();
        }

        private void OnGUI()
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = 24 };
            GUI.Label(new Rect(20f, 20f, 300f, 40f),
                $"루프 {game.Loops.CurrentLoop} / {game.Loops.TotalLoops}", style);

            if (game.State == GameState.Exploring) return;

            style.alignment = TextAnchor.MiddleCenter;
            var title = new Rect(0f, Screen.height * 0.25f, Screen.width, 40f);

            if (game.State == GameState.Finished)
            {
                GUI.Label(title, "모든 루프 완료!", style);
                return;
            }

            GUI.Label(title, "이번 집은 어땠나요?", style);

            var button = new GUIStyle(GUI.skin.button) { fontSize = 22 };
            for (int i = 0; i < Options.Length; i++)
            {
                var area = new Rect(Screen.width * 0.5f - 180f, Screen.height * 0.35f + i * 60f, 360f, 48f);
                if (GUI.Button(area, Options[i], button)) Choose((FeedbackType)i);
            }
        }
    }
}
