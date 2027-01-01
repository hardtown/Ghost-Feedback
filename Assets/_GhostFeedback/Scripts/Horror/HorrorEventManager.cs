using GhostFeedback.Core;
using GhostFeedback.Feedback;
using GhostFeedback.Interaction;
using UnityEngine;

namespace GhostFeedback.Horror
{
    /// <summary>Picks random scares and controls the lamps.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class HorrorEventManager : MonoBehaviour, ILoopResettable
    {
        [SerializeField] private HorrorEventData data;
        [SerializeField] private GameManager game;
        [SerializeField] private FeedbackManager feedback;
        [SerializeField] private Transform player;
        [SerializeField] private Transform view;
        [SerializeField] private Transform scareGhost;
        [SerializeField] private Door[] doors;
        [SerializeField] private Light[] lamps;

        private FlickerEvent flicker;
        private HorrorEvent[] events;
        private HorrorEvent current;
        private float[] lampIntensity;
        private float wait;

        private void Start()
        {
            var source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = CreateThump();

            flicker = new FlickerEvent();
            // The face scare stays last: it needs jump scare level 1.
            events = new HorrorEvent[]
            {
                flicker,
                new DoorSlamEvent(doors, player, source),
                new PeekEvent(scareGhost, view),
                new FaceEvent(scareGhost, view, source, doors, player)
            };

            lampIntensity = new float[lamps.Length];
            for (int i = 0; i < lamps.Length; i++) lampIntensity[i] = lamps[i].intensity;

            ResetForLoop();
        }

        public void ResetForLoop()
        {
            current?.Stop();
            current = null;
            if (data != null) wait = data.maxInterval;
        }

        private void Update()
        {
            // A script reload during Play clears the event list, so build it again.
            if (events == null) Start();

            if (game.State != GameState.Exploring)
            {
                current?.Stop();
                current = null;
            }
            else if (current != null)
            {
                if (!current.Tick(Time.deltaTime))
                {
                    current.Stop();
                    current = null;
                }
            }
            else if ((wait -= Time.deltaTime) <= 0f)
            {
                StartRandomEvent();
            }

            float dim = Mathf.Pow(0.6f, feedback.GetLevel(FeedbackType.TooBright));
            for (int i = 0; i < lamps.Length; i++)
                lamps[i].intensity = lampIntensity[i] * dim * flicker.Factor;
        }

        private void StartRandomEvent()
        {
            int level = feedback.GetLevel(FeedbackType.NotEnoughJumpScares);
            int count = level > 0 ? events.Length : events.Length - 1;
            HorrorEvent next = events[Random.Range(0, count)];

            if (!next.TryStart())
            {
                wait = 1f;
                return;
            }

            current = next;
            wait = Mathf.Max(3f, Random.Range(data.minInterval, data.maxInterval)
                - level * data.fasterPerLevel);
        }

        // A short generated knock, so no audio file is needed.
        private static AudioClip CreateThump()
        {
            const int rate = 44100;
            var samples = new float[rate / 5];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / rate;
                float tone = Mathf.Sin(2f * Mathf.PI * 75f * t) + Random.Range(-0.3f, 0.3f);
                samples[i] = tone * Mathf.Exp(-t * 25f) * 0.7f;
            }

            var clip = AudioClip.Create("Thump", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
