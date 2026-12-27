using UnityEngine;

namespace GhostFeedback.Feedback
{
    /// <summary>Dims the scene as the "too bright" level rises.</summary>
    public class DarknessEffect : MonoBehaviour
    {
        [SerializeField] private FeedbackManager feedback;
        [SerializeField] private Light sun;
        [SerializeField, Range(0.1f, 0.9f)] private float dimPerLevel = 0.45f;

        private float sunIntensity;
        private float ambientIntensity;
        private float reflectionIntensity;

        private void Awake()
        {
            if (feedback == null || sun == null)
            {
                Debug.LogError("DarknessEffect: assign Feedback and Sun.", this);
                enabled = false;
                return;
            }

            sunIntensity = sun.intensity;
            ambientIntensity = RenderSettings.ambientIntensity;
            reflectionIntensity = RenderSettings.reflectionIntensity;
        }

        private void OnEnable()
        {
            if (feedback != null) feedback.Changed += Refresh;
        }

        private void OnDisable()
        {
            if (feedback != null) feedback.Changed -= Refresh;
        }

        private void Refresh()
        {
            float factor = Mathf.Pow(dimPerLevel, feedback.GetLevel(FeedbackType.TooBright));
            sun.intensity = sunIntensity * factor;
            RenderSettings.ambientIntensity = ambientIntensity * factor;
            RenderSettings.reflectionIntensity = reflectionIntensity * factor;
        }
    }
}
