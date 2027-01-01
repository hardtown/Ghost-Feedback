using GhostFeedback.Feedback;
using UnityEngine;

namespace GhostFeedback.Horror
{
    /// <summary>Dims every child lamp as the "too bright" level rises.</summary>
    public class LampDimmer : MonoBehaviour
    {
        [SerializeField] private FeedbackManager feedback;

        private Light[] lamps;
        private float[] intensity;

        private void Start()
        {
            if (feedback == null) return;

            lamps = GetComponentsInChildren<Light>();
            intensity = new float[lamps.Length];
            for (int i = 0; i < lamps.Length; i++) intensity[i] = lamps[i].intensity;

            feedback.Changed += Refresh;
        }

        private void OnDestroy()
        {
            if (feedback != null) feedback.Changed -= Refresh;
        }

        private void Refresh()
        {
            float dim = Mathf.Pow(0.6f, feedback.GetLevel(FeedbackType.TooBright));
            for (int i = 0; i < lamps.Length; i++) lamps[i].intensity = intensity[i] * dim;
        }
    }
}
