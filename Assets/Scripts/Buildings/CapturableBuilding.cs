using System;
using UnityEngine;
using War1947.Core;

namespace War1947.Buildings
{
    /// <summary>Faction ownership state for eligible neutral or enemy structures.</summary>
    [DisallowMultipleComponent]
    public sealed class CapturableBuilding : MonoBehaviour
    {
        [SerializeField] private TeamId owner = TeamId.Neutral;
        public TeamId Owner => owner;
        public event Action<TeamId> OwnershipChanged;

        public bool CanBeCapturedBy(TeamId team) =>
            team != TeamId.Neutral && team != owner;

        public bool TrySetOwner(TeamId newOwner)
        {
            if (newOwner == TeamId.Neutral || newOwner == owner) return false;
            owner = newOwner;
            OwnershipChanged?.Invoke(owner);
            return true;
        }
    }
}