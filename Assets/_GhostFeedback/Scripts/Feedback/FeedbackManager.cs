using System;
using UnityEngine;

namespace GhostFeedback.Feedback
{
    public enum FeedbackType { TooBright, NotScaryEnough, NotEnoughJumpScares }

    /// <summary>Stores the permanent horror levels. Other systems listen to Changed.</summary>
    public class FeedbackManager : MonoBehaviour
    {
        private readonly int[] levels = new int[3];

        public event Action Changed;

        public int GetLevel(FeedbackType type) => levels[(int)type];

        public void Apply(FeedbackType type)
        {
            levels[(int)type]++;
            Changed?.Invoke();
        }
    }
}
