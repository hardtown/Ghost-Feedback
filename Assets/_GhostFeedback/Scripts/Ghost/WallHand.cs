using GhostFeedback.Core;
using GhostFeedback.Feedback;
using UnityEngine;

namespace GhostFeedback.Ghosts
{
    /// <summary>The object's forward (Z) points out of the wall into the room.</summary>
    public class WallHand : MonoBehaviour, ILoopResettable
    {
        private enum State { Hidden, Warning, Extending, Holding, Retracting, Cooldown }

        private const float MaxReach = 2.8f;
        private const float PeekDistance = 0.3f;

        [SerializeField] private WallHandData data;
        [SerializeField] private GameManager game;
        [SerializeField] private FeedbackManager feedback;
        [SerializeField] private Transform target;
        [SerializeField] private Transform arm;
        [SerializeField] private Transform palm;

        private State state;
        private float timer;
        private float extension;
        private float messageUntil;

        private int Level => feedback.GetLevel(FeedbackType.NotEnoughJumpScares);

        private void Awake()
        {
            if (data == null || game == null || feedback == null
                || target == null || arm == null || palm == null)
            {
                Debug.LogError("WallHand: assign all references in the Inspector.", this);
                enabled = false;
            }
        }

        public void ResetForLoop()
        {
            // A short cooldown so the hand never strikes right after a restart.
            state = State.Cooldown;
            timer = 1f;
            SetExtension(0f);
        }

        private void Update()
        {
            if (game.State != GameState.Exploring) return;

            timer -= Time.deltaTime;

            switch (state)
            {
                case State.Hidden:
                    if (FlatDistance(transform.position) <= data.triggerRange)
                    {
                        state = State.Warning;
                        timer = Mathf.Max(0.25f, data.warningTime - 0.2f * Level);
                    }
                    break;

                case State.Warning:
                    SetExtension(PeekDistance + Mathf.Sin(Time.time * 30f) * 0.05f);
                    if (timer <= 0f) state = State.Extending;
                    break;

                case State.Extending:
                    float reach = Mathf.Min(MaxReach, data.reach + 0.4f * Level);
                    SetExtension(Mathf.MoveTowards(extension, reach, data.extendSpeed * Time.deltaTime));
                    if (TryCatch()) return;
                    if (Mathf.Approximately(extension, reach))
                    {
                        state = State.Holding;
                        timer = data.holdTime;
                    }
                    break;

                case State.Holding:
                    if (TryCatch()) return;
                    if (timer <= 0f) state = State.Retracting;
                    break;

                case State.Retracting:
                    SetExtension(Mathf.MoveTowards(extension, 0f, data.extendSpeed * 0.5f * Time.deltaTime));
                    if (extension <= 0f)
                    {
                        state = State.Cooldown;
                        timer = data.cooldown;
                    }
                    break;

                case State.Cooldown:
                    if (timer <= 0f) state = State.Hidden;
                    break;
            }
        }

        private bool TryCatch()
        {
            if (FlatDistance(palm.position) > data.catchRadius) return false;

            messageUntil = Time.time + 2f;
            game.RetryLoop();
            return true;
        }

        private float FlatDistance(Vector3 from)
        {
            // The hand sits 1.1 above its floor. Ignore players on other floors.
            if (Mathf.Abs(target.position.y - (from.y - 1.1f)) > 1.5f) return float.MaxValue;

            Vector3 offset = target.position - from;
            offset.y = 0f;
            return offset.magnitude;
        }

        private void SetExtension(float value)
        {
            extension = value;
            arm.localPosition = new Vector3(0f, 0f, value);
        }

        private void OnGUI()
        {
            if (Time.time >= messageUntil) return;

            var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 32 };
            GUI.Label(new Rect(0f, Screen.height * 0.3f, Screen.width, 50f), "손에 잡혔다!", style);
        }
    }
}
