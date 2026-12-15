using UnityEngine;
using UnityEngine.UI;

namespace CricketSim.Gameplay
{
    /// <summary>Legacy Unity UI Text scoreboard. Assign each field in the Inspector.</summary>
    public sealed class CricketScoreboardUI : MonoBehaviour
    {
        public CricketMatchManager match;
        public Text scoreText;
        public Text oversText;
        public Text wicketsText;
        public Text statusText;

        void Update()
        {
            if (!match) return;
            if (scoreText) scoreText.text = $"RUNS  {match.Runs}";
            if (oversText) oversText.text = $"OVERS  {match.OversText}";
            if (wicketsText) wicketsText.text = $"WICKETS  {match.Wickets}";
            if (statusText) statusText.text = match.InningsComplete ? "INNINGS COMPLETE" : "PLAY";
        }
    }
}