using UnityEngine;

namespace War1947.Economy
{
    /// <summary>Finite in-world resource deposit for the RTS economy.</summary>
    [DisallowMultipleComponent]
    public sealed class ResourceNode : MonoBehaviour
    {
        [SerializeField, Min(0)] private int remainingAmount = 2000;
        public int RemainingAmount => remainingAmount;
        public bool IsDepleted => remainingAmount <= 0;

        public int Extract(int requestedAmount)
        {
            if (requestedAmount <= 0 || IsDepleted) return 0;
            int extracted = Mathf.Min(requestedAmount, remainingAmount);
            remainingAmount -= extracted;
            return extracted;
        }
    }
}