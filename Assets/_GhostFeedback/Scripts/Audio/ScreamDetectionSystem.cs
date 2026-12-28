using System;
using UnityEngine;

namespace GhostFeedback.Audio
{
    /// <summary>Decides whether the measured sound is a scream.</summary>
    [RequireComponent(typeof(AudioDetectionManager))]
    public class ScreamDetectionSystem : MonoBehaviour
    {
        [SerializeField] private ScreamData data;

        private AudioDetectionManager audioInput;
        private float duration;
        private float gap;
        private float nextAllowed;

        [NonSerialized] public float Sensitivity = 0.5f;
        public event Action Screamed;

        private void Awake()
        {
            audioInput = GetComponent<AudioDetectionManager>();
            if (data == null)
            {
                Debug.LogError("ScreamDetectionSystem: assign Scream Data.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (!audioInput.Available || audioInput.Calibrating)
            {
                duration = 0f;
                return;
            }

            if (LooksLikeScream())
            {
                duration += Time.unscaledDeltaTime;
                gap = 0f;
            }
            else
            {
                gap += Time.unscaledDeltaTime;
                if (gap > data.allowedGap) duration = 0f;
            }

            if (duration >= data.minDuration && Time.unscaledTime >= nextAllowed)
            {
                duration = 0f;
                nextAllowed = Time.unscaledTime + data.cooldown;
                Screamed?.Invoke();
            }
        }

        private bool LooksLikeScream()
        {
            float aboveNoise = 20f * Mathf.Log10(Mathf.Max(audioInput.Rms, 1e-5f) / audioInput.NoiseFloor);

            return aboveNoise >= Mathf.Lerp(data.aboveNoiseDb.x, data.aboveNoiseDb.y, Sensitivity)
                && audioInput.Rms >= Mathf.Lerp(data.minRms.x, data.minRms.y, Sensitivity)
                && audioInput.Peak >= Mathf.Lerp(data.minPeak.x, data.minPeak.y, Sensitivity)
                && audioInput.HighRatio >= data.minHighRatio
                && audioInput.Flatness <= data.maxFlatness;
        }
    }
}
