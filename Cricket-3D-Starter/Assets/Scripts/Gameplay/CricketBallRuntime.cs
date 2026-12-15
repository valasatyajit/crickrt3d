using UnityEngine;
using CricketSim;

namespace CricketSim.Gameplay
{
    /// <summary>Tracks a live delivery so boundary/wicket events can only score once.</summary>
    [RequireComponent(typeof(CricketBallPhysics))]
    public sealed class CricketBallRuntime : MonoBehaviour
    {
        public CricketMatchManager matchManager;
        public bool WasHit { get; private set; }
        public bool IsResolved { get; private set; }
        Vector3 deliveryStart;

        void OnEnable()
        {
            deliveryStart = transform.position;
            WasHit = false;
            IsResolved = false;
        }

        public void MarkBatHit()
        {
            if (!IsResolved) WasHit = true;
        }

        public void ResolveBoundary(int runs)
        {
            if (IsResolved || !WasHit || !matchManager) return;
            IsResolved = true;
            matchManager.RegisterDelivery(runs, false, true);
            gameObject.SetActive(false);
        }

        public void ResolveWicket()
        {
            if (IsResolved || !matchManager) return;
            IsResolved = true;
            matchManager.RegisterDelivery(0, true, true);
            gameObject.SetActive(false);
        }

        public float DistanceTravelled => Vector3.Distance(deliveryStart, transform.position);
    }
}