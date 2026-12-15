using UnityEngine;

namespace CricketSim.Gameplay
{
    /// <summary>Put a trigger collider on the boundary volume. Set boundaryRuns to 4 or 6.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class CricketBoundaryTrigger : MonoBehaviour
    {
        [Range(4, 6)] public int boundaryRuns = 4;

        void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            CricketBallRuntime ball = other.GetComponentInParent<CricketBallRuntime>();
            if (ball) ball.ResolveBoundary(boundaryRuns);
        }
    }
}