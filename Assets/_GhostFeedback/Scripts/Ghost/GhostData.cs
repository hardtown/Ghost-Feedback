using UnityEngine;

namespace GhostFeedback.Ghosts
{
    [CreateAssetMenu(menuName = "Ghost Feedback/Ghost Data")]
    public class GhostData : ScriptableObject
    {
        [Min(0f)] public float moveSpeed = 1.6f;
        [Min(0f)] public float speedPerLevel = 0.5f;
        [Min(0f)] public float startDelay = 3f;
        [Min(0.5f)] public float catchDistance = 0.9f;
    }
}
