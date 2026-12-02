using System;
using UnityEngine;
using War1947.Core;
using War1947.SaveSystem;

namespace War1947.Buildings
{
    [DisallowMultipleComponent]
    public sealed class CapturableBuilding : MonoBehaviour, IGameSaveParticipant
    {
        [Serializable] private sealed class OwnershipSave { public TeamId owner; }
        [SerializeField] private TeamId owner = TeamId.Neutral;
        [SerializeField] private string saveId;
        public TeamId Owner => owner;
        public string SaveId => saveId;
        public event Action<TeamId> OwnershipChanged;

        public bool CanBeCapturedBy(TeamId team) => team != TeamId.Neutral && team != owner;

        public bool TrySetOwner(TeamId newOwner)
        {
            if (newOwner == TeamId.Neutral || newOwner == owner) return false;
            owner = newOwner;
            OwnershipChanged?.Invoke(owner);
            return true;
        }

        public string CaptureSaveState() => JsonUtility.ToJson(new OwnershipSave { owner = owner });

        public void RestoreSaveState(string state)
        {
            OwnershipSave data = JsonUtility.FromJson<OwnershipSave>(state);
            if (data == null) return;
            owner = data.owner;
            OwnershipChanged?.Invoke(owner);
        }
    }
}
