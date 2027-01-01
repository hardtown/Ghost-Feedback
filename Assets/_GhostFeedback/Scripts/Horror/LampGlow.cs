using UnityEngine;

namespace GhostFeedback.Horror
{
    /// <summary>Makes a light panel, bounce lights and reflections follow a lamp as it dims or flickers.</summary>
    public class LampGlow : MonoBehaviour
    {
        [SerializeField] private Light lamp;
        [SerializeField] private Renderer panel;
        [SerializeField] private ReflectionProbe probe;
        [Tooltip("Weak lights without shadows that imitate light bouncing off the walls.")]
        [SerializeField] private Light[] bounceLights = new Light[0];
        [SerializeField, Min(0f)] private float bounceIntensity = 0.9f;
        [SerializeField, Min(0.01f)] private float fullIntensity = 1f;
        [SerializeField] private Color glowColor = Color.white;
        [SerializeField, Min(0f)] private float glowStrength = 3f;
        [Tooltip("Writes the lamp state to the Console once, for troubleshooting.")]
        [SerializeField] private bool logState;

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private float shown = -1f;
        private float age;

        private void LateUpdate()
        {
            if (lamp == null || panel == null) return;

            float level = lamp.isActiveAndEnabled ? Mathf.Clamp01(lamp.intensity / fullIntensity) : 0f;
            if (!Mathf.Approximately(level, shown))
            {
                shown = level;
                // The dark panel keeps a little grey, like a switched off fixture.
                Color color = glowColor * (glowStrength * level) + Color.white * 0.06f;
                color.a = 1f;
                panel.material.SetColor(BaseColor, color);
                foreach (Light bounce in bounceLights) bounce.intensity = bounceIntensity * level;
                if (probe != null) probe.intensity = level;
            }

            if (!logState || (age += Time.deltaTime) < 2f) return;
            logState = false;
            Debug.Log($"[LampGlow] lamp={lamp.intensity:F2} on={lamp.isActiveAndEnabled} level={level:F2} "
                + $"panel={panel.material.GetColor(BaseColor)} shader={panel.material.shader.name} visible={panel.isVisible}");
        }
    }
}
