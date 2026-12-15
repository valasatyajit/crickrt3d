using UnityEngine;
using CricketSim;

namespace CricketSim.Gameplay
{
    /// <summary>Place on the bat collider. Requires BatImpactPhysics on the same object.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class CricketBatContact : MonoBehaviour
    {
        public BatImpactPhysics impactPhysics;
        public CricketBatsmanController batsman;

        void Awake()
        {
            if (!impactPhysics) impactPhysics = GetComponent<BatImpactPhysics>();
        }

        void OnCollisionEnter(Collision collision)
        {
            CricketBallPhysics ball = collision.collider.GetComponentInParent<CricketBallPhysics>();
            if (!ball || !impactPhysics || !batsman || !batsman.IsSwinging) return;

            Vector3 contact = collision.contactCount > 0
                ? collision.GetContact(0).point
                : ball.transform.position;

            if (impactPhysics.TryStrike(ball, contact, batsman.BatVelocity))
            {
                CricketBallRuntime runtime = ball.GetComponent<CricketBallRuntime>();
                if (runtime) runtime.MarkBatHit();
            }
        }
    }
}