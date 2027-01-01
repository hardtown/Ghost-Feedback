using GhostFeedback.Feedback;
using UnityEngine;

namespace GhostFeedback.Horror
{
    /// <summary>
    /// The cafe "improves" with each review: it darkens, party dolls take seats,
    /// and mascots turn toward the player whenever nobody is looking.
    /// </summary>
    public class KidsCafeMood : MonoBehaviour
    {
        [SerializeField] private FeedbackManager feedback;
        [SerializeField] private Transform view;
        [SerializeField] private GameObject[] dolls;
        [SerializeField] private Transform[] watchers;
        [SerializeField] private Light[] failingLamps = new Light[0];
        [SerializeField, Min(0)] private int dollsPerReview = 3;
        [SerializeField, Range(0.2f, 1f)] private float ambientPerDarkness = 0.45f;

        private Color ambient;
        private int reviews;

        private void Start()
        {
            ambient = RenderSettings.ambientLight;
            feedback.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (feedback != null) feedback.Changed -= Refresh;
        }

        private void Refresh()
        {
            int dark = feedback.GetLevel(FeedbackType.TooBright);
            reviews = dark + feedback.GetLevel(FeedbackType.NotScaryEnough)
                + feedback.GetLevel(FeedbackType.NotEnoughJumpScares);

            RenderSettings.ambientLight = ambient * Mathf.Pow(ambientPerDarkness, dark);
            foreach (Light lamp in failingLamps) lamp.gameObject.SetActive(dark == 0);
            for (int i = 0; i < dolls.Length; i++) dolls[i].SetActive(i < reviews * dollsPerReview);
        }

        private void Update()
        {
            if (reviews == 0) return;

            foreach (Transform watcher in watchers)
            {
                Vector3 toWatcher = watcher.position + Vector3.up - view.position;
                if (Vector3.Angle(view.forward, toWatcher) < 60f) continue;

                toWatcher.y = 0f;
                if (toWatcher.sqrMagnitude > 0.1f)
                    watcher.rotation = Quaternion.LookRotation(-toWatcher);
            }
        }
    }
}
