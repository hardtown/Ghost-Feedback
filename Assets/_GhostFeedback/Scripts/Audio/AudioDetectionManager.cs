using System.Collections;
using UnityEngine;

namespace GhostFeedback.Audio
{
    /// <summary>
    /// Reads the microphone and measures it. Audio stays in a one second memory buffer:
    /// nothing is saved to disk or sent anywhere.
    /// </summary>
    public class AudioDetectionManager : MonoBehaviour
    {
        private const int Window = 2048;

        private AudioClip clip;
        private float[] buffer;
        private readonly float[] real = new float[Window];
        private readonly float[] imaginary = new float[Window];
        private int sampleRate;
        private int lastPosition = -1;

        public string Device { get; private set; }
        public bool MicEnabled { get; private set; } = true;
        public bool Available => MicEnabled && clip != null && Microphone.IsRecording(Device);
        public bool Calibrating { get; private set; }

        public float Rms { get; private set; }
        public float Peak { get; private set; }
        public float NoiseFloor { get; private set; } = 0.005f;
        public float HighRatio { get; private set; }
        public float Flatness { get; private set; } = 1f;

        private void Start()
        {
            if (Microphone.devices.Length > 0) SelectDevice(Microphone.devices[0]);
        }

        private void OnDisable() => StopCapture();

        public void SelectDevice(string device)
        {
            StopCapture();
            Device = device;
            MicEnabled = true;

            Microphone.GetDeviceCaps(device, out int min, out int max);
            sampleRate = max == 0 ? 44100 : Mathf.Clamp(44100, min, max);
            clip = Microphone.Start(device, true, 1, sampleRate);

            if (clip == null)
            {
                Debug.LogWarning("Could not start the microphone: " + device);
                return;
            }

            buffer = new float[Window * clip.channels];
            StartCoroutine(Calibrate());
        }

        public void SetMicEnabled(bool value)
        {
            if (value)
            {
                string device = Device;
                if (string.IsNullOrEmpty(device) && Microphone.devices.Length > 0)
                    device = Microphone.devices[0];
                if (!string.IsNullOrEmpty(device)) SelectDevice(device);
            }
            else
            {
                StopCapture();
                MicEnabled = false;
            }
        }

        /// <summary>Measures the background noise for two seconds. Stay quiet.</summary>
        public void Recalibrate()
        {
            if (!Available || Calibrating) return;
            StartCoroutine(Calibrate());
        }

        private IEnumerator Calibrate()
        {
            Calibrating = true;
            yield return new WaitForSecondsRealtime(0.5f);

            float sum = 0f;
            int count = 0;
            for (float t = 0f; t < 2f; t += Time.unscaledDeltaTime)
            {
                sum += Rms;
                count++;
                yield return null;
            }

            NoiseFloor = Mathf.Max(0.001f, sum / Mathf.Max(1, count));
            Calibrating = false;
        }

        private void StopCapture()
        {
            StopAllCoroutines();
            Calibrating = false;
            if (clip != null)
            {
                Microphone.End(Device);
                Destroy(clip);
                clip = null;
            }
            Rms = Peak = HighRatio = 0f;
            Flatness = 1f;
            lastPosition = -1;
        }

        private void Update()
        {
            if (!Available) return;

            int position = Microphone.GetPosition(Device);
            if (position == lastPosition) return;
            // Wait for the first full window after starting.
            if (lastPosition < 0 && position < Window) return;
            lastPosition = position;

            int offset = (position - Window + clip.samples) % clip.samples;
            clip.GetData(buffer, offset);
            Analyze();
        }

        private void Analyze()
        {
            float squares = 0f, peak = 0f;

            for (int i = 0; i < Window; i++)
            {
                float sample = buffer[i * clip.channels];
                squares += sample * sample;
                peak = Mathf.Max(peak, Mathf.Abs(sample));

                float hann = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * i / (Window - 1));
                real[i] = sample * hann;
                imaginary[i] = 0f;
            }

            Rms = Mathf.Sqrt(squares / Window);
            Peak = peak;
            Fft(real, imaginary);

            float voice = 0f, high = 0f, logSum = 0f, linearSum = 0f;
            int bins = 0;

            for (int i = 1; i < Window / 2; i++)
            {
                float frequency = i * (float)sampleRate / Window;
                if (frequency < 100f || frequency > 5000f) continue;

                float power = real[i] * real[i] + imaginary[i] * imaginary[i] + 1e-12f;
                voice += power;
                if (frequency < 900f) continue;

                high += power;
                logSum += Mathf.Log(power);
                linearSum += power;
                bins++;
            }

            HighRatio = voice > 0f ? high / voice : 0f;
            // Near 0 for a pitched voice, higher for hiss, wind or bumps.
            Flatness = bins > 0 ? Mathf.Exp(logSum / bins) / (linearSum / bins) : 1f;
        }

        private static void Fft(float[] re, float[] im)
        {
            int n = re.Length;

            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i < j)
                {
                    (re[i], re[j]) = (re[j], re[i]);
                    (im[i], im[j]) = (im[j], im[i]);
                }
            }

            for (int length = 2; length <= n; length <<= 1)
            {
                float angle = -2f * Mathf.PI / length;
                for (int start = 0; start < n; start += length)
                {
                    for (int k = 0; k < length / 2; k++)
                    {
                        float c = Mathf.Cos(angle * k), s = Mathf.Sin(angle * k);
                        int a = start + k, b = a + length / 2;
                        float r = re[b] * c - im[b] * s;
                        float m = re[b] * s + im[b] * c;
                        re[b] = re[a] - r;
                        im[b] = im[a] - m;
                        re[a] += r;
                        im[a] += m;
                    }
                }
            }
        }
    }
}
