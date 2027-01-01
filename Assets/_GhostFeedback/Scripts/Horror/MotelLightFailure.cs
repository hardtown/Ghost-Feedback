using GhostFeedback.Feedback;
using UnityEngine;

namespace GhostFeedback.Horror
{
    /// <summary>Each "too bright" choice kills two walkway lamps and one sign letter.</summary>
    public class MotelLightFailure : MonoBehaviour
    {
        [SerializeField] private FeedbackManager feedback;
        [SerializeField] private Light[] walkwayLamps;
        [SerializeField] private GameObject[] signLetters;

        private void OnEnable() { if (feedback != null) feedback.Changed += Refresh; }
        private void OnDisable() { if (feedback != null) feedback.Changed -= Refresh; }

        private void Refresh()
        {
            int level = feedback.GetLevel(FeedbackType.TooBright);
            for (int i = 0; i < walkwayLamps.Length; i++) walkwayLamps[i].enabled = i >= level * 2;
            for (int i = 0; i < signLetters.Length; i++) signLetters[i].SetActive(i >= level);
        }
    }
}
