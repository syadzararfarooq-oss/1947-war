using UnityEngine;
using War1947.Core;

namespace War1947.Units
{
    /// <summary>Lightweight health and elimination state for RTS units and buildings.</summary>
    [DisallowMultipleComponent]
    public sealed class UnitHealth : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private TeamId team = TeamId.Pakistan;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public TeamId Team => team;
        public bool IsDestroyed { get; private set; }

        private void Awake()
        {
            // Units use UnitSelectable as their single faction source; buildings may keep
            // the serialized team because they do not require a selection component.
            UnitSelectable selectable = GetComponent<UnitSelectable>();
            if (selectable != null) team = selectable.Team;
            CurrentHealth = Mathf.Max(1f, maxHealth);
        }

        public bool ApplyDamage(float amount, TeamId attackerTeam)
        {
            if (IsDestroyed || amount <= 0f || attackerTeam == TeamId.Neutral || attackerTeam == team)
                return false;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            if (CurrentHealth <= 0f)
            {
                IsDestroyed = true;
                SendMessage("OnUnitEliminated", SendMessageOptions.DontRequireReceiver);
                gameObject.SetActive(false);
            }
            return true;
        }

        public bool Repair(float amount, TeamId repairTeam)
        {
            if (IsDestroyed || amount <= 0f || repairTeam != team)
                return false;

            float previous = CurrentHealth;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            return CurrentHealth > previous;
        }

        public void RestoreFullHealth()
        {
            IsDestroyed = false;
            CurrentHealth = Mathf.Max(1f, maxHealth);
            gameObject.SetActive(true);
        }
    }
}
