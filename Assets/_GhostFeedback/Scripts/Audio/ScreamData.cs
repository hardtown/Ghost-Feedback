using UnityEngine;

namespace GhostFeedback.Audio
{
    [CreateAssetMenu(menuName = "Ghost Feedback/Scream Data")]
    public class ScreamData : ScriptableObject
    {
        [Header("Loudness (the first value is used at sensitivity 0, the second at 1)")]
        public Vector2 aboveNoiseDb = new Vector2(30f, 14f);
        public Vector2 minRms = new Vector2(0.15f, 0.03f);
        public Vector2 minPeak = new Vector2(0.5f, 0.15f);

        [Header("Sound shape")]
        [Range(0f, 1f)] public float minHighRatio = 0.35f;
        [Range(0f, 1f)] public float maxFlatness = 0.4f;

        [Header("Timing")]
        [Min(0.1f)] public float minDuration = 0.35f;
        [Min(0f)] public float allowedGap = 0.1f;
        [Min(0f)] public float cooldown = 1.5f;
    }
}
