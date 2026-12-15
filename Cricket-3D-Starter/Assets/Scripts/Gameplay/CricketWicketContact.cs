using UnityEngine;
using CricketSim;

namespace CricketSim.Gameplay
{
    /// <summary>Attach to the wicket/stump collider to register a bowled hit.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class CricketWicketContact : MonoBehaviour
    {
        void OnCollisionEnter(Collision collision)
        {
            CricketBallPhysics ball = collision.collider.GetComponentInParent<CricketBallPhysics>();
            if (!ball) return;

            CricketBallRuntime runtime = ball.GetComponent<CricketBallRuntime>();
            if (runtime) runtime.ResolveWicket();
        }
    }
}