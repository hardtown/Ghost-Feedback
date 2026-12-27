using UnityEngine;
using UnityEngine.InputSystem;

namespace GhostFeedback.Core
{
    /// <summary>Temporary screen text until FeedbackManager and UIManager exist.</summary>
    [RequireComponent(typeof(GameManager))]
    public class LoopDebugUI : MonoBehaviour
    {
        private GameManager game;

        private void Awake() => game = GetComponent<GameManager>();

        private void Update()
        {
            if (game.State == GameState.LoopComplete && Keyboard.current != null
                && Keyboard.current.enterKey.wasPressedThisFrame)
                game.StartNextLoop();
        }

        private void OnGUI()
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = 24 };
            GUI.Label(new Rect(20f, 20f, 300f, 40f),
                $"루프 {game.Loops.CurrentLoop} / {game.Loops.TotalLoops}", style);

            if (game.State == GameState.Exploring) return;

            style.alignment = TextAnchor.MiddleCenter;
            string message = game.State == GameState.Finished
                ? "모든 루프 완료!"
                : "루프 완료! Enter를 누르세요";
            GUI.Label(new Rect(0f, Screen.height * 0.4f, Screen.width, 40f), message, style);
        }
    }
}
