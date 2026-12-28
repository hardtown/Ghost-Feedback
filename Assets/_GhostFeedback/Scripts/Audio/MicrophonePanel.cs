using GhostFeedback.Core;
using GhostFeedback.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GhostFeedback.Audio
{
    /// <summary>Temporary IMGUI: M opens settings. Also judges the final loop.</summary>
    [RequireComponent(typeof(ScreamDetectionSystem))]
    public class MicrophonePanel : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private PlayerController player;

        private AudioDetectionManager audioInput;
        private ScreamDetectionSystem screams;
        private bool open;
        private bool screamedInFinalLoop;
        private bool unverified;
        private float messageUntil;

        private void Awake()
        {
            audioInput = GetComponent<AudioDetectionManager>();
            screams = GetComponent<ScreamDetectionSystem>();
        }

        private void OnEnable() => GetComponent<ScreamDetectionSystem>().Screamed += OnScream;

        private void OnDisable()
        {
            GetComponent<ScreamDetectionSystem>().Screamed -= OnScream;
            Time.timeScale = 1f;
        }

        private void OnScream()
        {
            if (open || game.State != GameState.Exploring) return;

            messageUntil = Time.unscaledTime + 2f;
            if (game.Loops.IsFinalLoop) screamedInFinalLoop = true;
        }

        private void Update()
        {
            if (game.State == GameState.Exploring && game.Loops.IsFinalLoop
                && !open && !audioInput.Available)
                unverified = true;

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.mKey.wasPressedThisFrame
                && game.State == GameState.Exploring)
                SetOpen(!open);
        }

        private void SetOpen(bool value)
        {
            open = value;
            Time.timeScale = open ? 0f : 1f;
            player.SetControlEnabled(!open);
        }

        private void OnGUI()
        {
            var label = new GUIStyle(GUI.skin.label) { fontSize = 18 };

            string status = !audioInput.Available ? "마이크 꺼짐"
                : audioInput.Calibrating ? "마이크 보정 중... 조용히 해주세요"
                : "마이크 켜짐";
            GUI.Label(new Rect(20f, 55f, 500f, 30f), status + "  (M: 설정)", label);

            var centered = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, fontSize = 30 };

            if (Time.unscaledTime < messageUntil)
                GUI.Label(new Rect(0f, Screen.height * 0.18f, Screen.width, 50f), "비명 감지!", centered);

            if (game.State == GameState.Finished)
            {
                string result = screamedInFinalLoop ? "실패: 마지막 루프에서 비명을 질렀어요"
                    : unverified ? "완료 (마이크 미사용: 미인증)"
                    : "성공: 비명 없이 완료!";
                GUI.Label(new Rect(0f, Screen.height * 0.35f, Screen.width, 50f), result, centered);
            }

            if (open) DrawSettings(label);
        }

        private void DrawSettings(GUIStyle label)
        {
            GUILayout.BeginArea(new Rect(20f, 90f, 420f, Screen.height - 100f), GUI.skin.box);

            GUILayout.Label("마이크 선택", label);
            foreach (string device in Microphone.devices)
            {
                string mark = device == audioInput.Device && audioInput.MicEnabled ? "● " : "";
                if (GUILayout.Button(mark + device)) audioInput.SelectDevice(device);
            }

            GUILayout.Space(10f);
            GUILayout.Label($"감도: {screams.Sensitivity:F2}", label);
            screams.Sensitivity = GUILayout.HorizontalSlider(screams.Sensitivity, 0f, 1f);
            GUILayout.Space(15f);

            if (GUILayout.Button("주변 소음 보정 (2초간 조용히)")) audioInput.Recalibrate();
            if (GUILayout.Button(audioInput.MicEnabled ? "마이크 끄기" : "마이크 켜기"))
                audioInput.SetMicEnabled(!audioInput.MicEnabled);

            GUILayout.Label($"현재 크기 {audioInput.Rms:F3} / 최대 {audioInput.Peak:F2}", label);
            GUILayout.Label($"주변 소음 {audioInput.NoiseFloor:F3}", label);
            GUILayout.Label($"고음 비율 {audioInput.HighRatio:F2} / 평탄도 {audioInput.Flatness:F2}", label);
            GUILayout.Label("음성은 저장하거나 전송하지 않아요.", label);

            if (GUILayout.Button("닫기 (M)")) SetOpen(false);
            GUILayout.EndArea();
        }
    }
}
