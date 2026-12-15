using UnityEngine;

/// <summary>Simple aerodynamics for the legacy bowling prototype, not a calibrated cricket simulator.</summary>
[RequireComponent(typeof(Rigidbody))]
public sealed class BallController : MonoBehaviour
{
    Rigidbody body;
    bool initialized;
    bool useSwing;
    float accuracy;
    float direction;
    float swing;
    float spin;

    void Awake() { body = GetComponent<Rigidbody>(); }

    public void ResetPhysics()
    {
        if (!body) body = GetComponent<Rigidbody>();
        initialized = false;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = false;
        gameObject.SetActive(true);
    }

    public void Initialize(bool isSwing, float timingAccuracy, float selectedDirection, float swingForce, float spinAngle)
    {
        if (!body) body = GetComponent<Rigidbody>();
        useSwing = isSwing;
        accuracy = Mathf.Clamp01(timingAccuracy);
        direction = Mathf.Clamp(selectedDirection, -1f, 1f);
        swing = Mathf.Max(0f, swingForce);
        spin = Mathf.Clamp(spinAngle, -60f, 60f);
        initialized = true;
        if (!useSwing)
            body.angularVelocity = Vector3.up * (spin * Mathf.Deg2Rad * direction);
    }

    void FixedUpdate()
    {
        if (!initialized || body.isKinematic || !gameObject.activeInHierarchy) return;
        Vector3 velocity = body.linearVelocity;
        if (velocity.sqrMagnitude < 0.01f) return;
        // Apply a mild lateral acceleration. Values are provisional for prototype testing.
        float lateral = useSwing ? swing * accuracy * direction * 0.18f
                                : spin * Mathf.Deg2Rad * direction * 0.12f;
        body.AddForce(Vector3.right * lateral, ForceMode.Acceleration);
    }
}
