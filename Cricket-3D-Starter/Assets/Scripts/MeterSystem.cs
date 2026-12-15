using UnityEngine;

/// <summary>Simple timing meter for the legacy bowling prototype. Replace with a mobile UI in a later phase.</summary>
public sealed class MeterSystem : MonoBehaviour
{
    [Range(0f, 1f)] public float timing = 0.5f;
    [Range(0.1f, 3f)] public float oscillationsPerSecond = 1f;
    public bool autoOscillate = true;
    public bool active = true;

    void Update()
    {
        if (active && autoOscillate)
            timing = Mathf.PingPong(Time.time * oscillationsPerSecond, 1f);
    }

    public float GetAccuracy()
    {
        // Peak accuracy is at the centre of the meter.
        float accuracy = 1f - Mathf.Abs(Mathf.Clamp01(timing) - 0.5f) * 2f;
        active = false;
        return Mathf.Clamp01(accuracy);
    }

    public void SetActive(bool enabled)
    {
        active = enabled;
    }
}
