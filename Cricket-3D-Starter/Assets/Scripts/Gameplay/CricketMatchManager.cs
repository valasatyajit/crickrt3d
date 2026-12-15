using UnityEngine;

namespace CricketSim.Gameplay
{
    /// <summary>Core innings score and over tracking. Attach once to a MatchManager object.</summary>
    public sealed class CricketMatchManager : MonoBehaviour
    {
        [Min(1)] public int oversPerInnings = 20;
        [Min(1)] public int wicketsPerInnings = 10;

        public int Runs { get; private set; }
        public int Wickets { get; private set; }
        public int LegalBalls { get; private set; }
        public bool InningsComplete { get; private set; }
        public bool StrikerAtEndA { get; private set; } = true;

        public int Overs => LegalBalls / 6;
        public int BallsInCurrentOver => LegalBalls % 6;
        public string OversText => $"{Overs}.{BallsInCurrentOver}";

        public void RegisterDelivery(int runs, bool wicket, bool legalBall)
        {
            if (InningsComplete) return;

            Runs += Mathf.Max(0, runs);
            if (wicket) Wickets = Mathf.Min(wicketsPerInnings, Wickets + 1);

            if ((runs & 1) == 1) StrikerAtEndA = !StrikerAtEndA;

            if (legalBall)
            {
                LegalBalls++;
                if (BallsInCurrentOver == 0) StrikerAtEndA = !StrikerAtEndA;
            }

            InningsComplete = Wickets >= wicketsPerInnings ||
                              LegalBalls >= oversPerInnings * 6;
        }

        public void ResetInnings()
        {
            Runs = 0;
            Wickets = 0;
            LegalBalls = 0;
            InningsComplete = false;
            StrikerAtEndA = true;
        }
    }
}