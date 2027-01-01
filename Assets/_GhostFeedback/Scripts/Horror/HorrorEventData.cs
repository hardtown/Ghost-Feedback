using UnityEngine;

namespace GhostFeedback.Horror
{
    [CreateAssetMenu(menuName = "Ghost Feedback/Horror Event Data")]
    public class HorrorEventData : ScriptableObject
    {
        [Min(1f)] public float minInterval = 6f;
        [Min(1f)] public float maxInterval = 12f;
        [Tooltip("Seconds removed from each wait per jump scare level.")]
        [Min(0f)] public float fasterPerLevel = 2f;
    }
}
