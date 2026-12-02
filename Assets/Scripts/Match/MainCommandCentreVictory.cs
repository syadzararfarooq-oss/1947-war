using System;
using UnityEngine;
using War1947.Core;
using War1947.Units;

namespace War1947.Match
{
    /// <summary>
    /// Ends a match when a faction's Main Command Centre is destroyed.
    /// Assign each faction's HQ UnitHealth in the Inspector.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainCommandCentreVictory : MonoBehaviour
    {
        [SerializeField] private UnitHealth pakistanCommandCentre;
        [SerializeField] private UnitHealth indiaCommandCentre;

        public TeamId Winner { get; private set; } = TeamId.Neutral;
        public bool IsMatchOver { get; private set; }
        public event Action<TeamId> MatchWon;

        private void Update()
        {
            if (IsMatchOver || pakistanCommandCentre == null || indiaCommandCentre == null)
                return;

            bool pakistanLost = pakistanCommandCentre.IsDestroyed;
            bool indiaLost = indiaCommandCentre.IsDestroyed;

            if (!pakistanLost && !indiaLost) return;

            // A same-frame mutual destruction is a draw, not an arbitrary faction win.
            if (pakistanLost && indiaLost)
                Finish(TeamId.Neutral);
            else
                Finish(pakistanLost ? TeamId.India : TeamId.Pakistan);
        }

        private void Finish(TeamId winner)
        {
            if (IsMatchOver) return;
            IsMatchOver = true;
            Winner = winner;
            MatchWon?.Invoke(winner);
            Time.timeScale = 0f;
        }

        /// <summary>Call before starting/restarting a match.</summary>
        public void ResetMatch()
        {
            Time.timeScale = 1f;
            IsMatchOver = false;
            Winner = TeamId.Neutral;
        }

        private void OnDestroy()
        {
            // Avoid leaving the rest of the app paused when this scene object is removed.
            Time.timeScale = 1f;
        }
    }
}
