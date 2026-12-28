using UnityEngine;

namespace GhostFeedback.Ghosts
{
    [CreateAssetMenu(menuName = "Ghost Feedback/Wall Hand Data")]
    public class WallHandData : ScriptableObject
    {
        [Min(0.5f)] public float triggerRange = 2.5f;
        [Min(0.1f)] public float warningTime = 0.7f;
        [Min(0.5f)] public float reach = 1.8f;
        [Min(0.5f)] public float extendSpeed = 4f;
        [Min(0f)] public float holdTime = 0.8f;
        [Min(0f)] public float cooldown = 3f;
        [Min(0.1f)] public float catchRadius = 0.6f;
    }
}
