using System;
using UnityEngine;
using War1947.SaveSystem;

namespace War1947.Economy
{
    [DisallowMultipleComponent]
    public sealed class ResourceNode : MonoBehaviour, IGameSaveParticipant
    {
        [Serializable] private sealed class NodeSave { public int remainingAmount; }
        [SerializeField, Min(0)] private int remainingAmount = 2000;
        [SerializeField] private string saveId;
        public int RemainingAmount => remainingAmount;
        public bool IsDepleted => remainingAmount <= 0;
        public string SaveId => saveId;

        public int Extract(int requestedAmount)
        {
            if (requestedAmount <= 0 || IsDepleted) return 0;
            int extracted = Mathf.Min(requestedAmount, remainingAmount);
            remainingAmount -= extracted;
            return extracted;
        }

        public string CaptureSaveState() => JsonUtility.ToJson(new NodeSave { remainingAmount = remainingAmount });

        public void RestoreSaveState(string state)
        {
            NodeSave data = JsonUtility.FromJson<NodeSave>(state);
            if (data != null) remainingAmount = Mathf.Max(0, data.remainingAmount);
        }
    }
}
