using UnityEngine;

namespace GhostFeedback.Core
{
    /// <summary>Objects that return to their starting state on each new loop.</summary>
    public interface ILoopResettable
    {
        void ResetForLoop();
    }

    /// <summary>Only counts loops.</summary>
    public class LoopManager : MonoBehaviour
    {
        [SerializeField, Min(1)] private int totalLoops = 3;

        public int CurrentLoop { get; private set; } = 1;
        public int TotalLoops => totalLoops;
        public bool IsFinalLoop => CurrentLoop >= totalLoops;

        public void Advance()
        {
            if (!IsFinalLoop) CurrentLoop++;
        }
    }
}
