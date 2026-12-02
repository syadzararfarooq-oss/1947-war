using System;
using UnityEngine;
using War1947.Core;

namespace War1947.Economy
{
    /// <summary>Runtime resource storage for one faction. UI and production systems can subscribe to Changed.</summary>
    [DisallowMultipleComponent]
    public sealed class ResourceBank : MonoBehaviour
    {
        [SerializeField] private TeamId team = TeamId.Pakistan;
        [SerializeField, Min(0)] private int startingCredits = 500;

        public TeamId Team => team;
        public int Credits { get; private set; }
        public event Action<int> Changed;

        private void Awake()
        {
            Credits = Mathf.Max(0, startingCredits);
            Changed?.Invoke(Credits);
        }

        public bool CanAfford(int amount) => amount >= 0 && Credits >= amount;

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Credits < amount) return false;
            Credits -= amount;
            Changed?.Invoke(Credits);
            return true;
        }

        public void Add(int amount)
        {
            if (amount <= 0) return;
            Credits = (int)Mathf.Min(int.MaxValue, (long)Credits + amount);
            Changed?.Invoke(Credits);
        }

        public void SetCreditsForScenario(int amount)
        {
            Credits = Mathf.Max(0, amount);
            Changed?.Invoke(Credits);
        }
    }
}