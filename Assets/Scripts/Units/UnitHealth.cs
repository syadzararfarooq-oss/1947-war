using UnityEngine;
using War1947.Core;
using War1947.SaveSystem;

namespace War1947.Units
{
    /// <summary>Lightweight health and elimination state for RTS units and buildings.</summary>
    [DisallowMultipleComponent]
    public sealed class UnitHealth : MonoBehaviour, IGameSaveParticipant
    {
        [System.Serializable]
        private sealed class SaveState
        {
            public float currentHealth;
            public bool isDestroyed;
        }

        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private TeamId team = TeamId.Pakistan;
        [SerializeField] private string saveId;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public TeamId Team => team;
        public bool IsDestroyed { get; private set; }
        public string SaveId => saveId;

        private void Awake()
        {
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
            if (IsDestroyed || amount <= 0f || repairTeam != team) return false;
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

        public string CaptureSaveState()
        {
            return JsonUtility.ToJson(new SaveState { currentHealth = CurrentHealth, isDestroyed = IsDestroyed });
        }

        public void RestoreSaveState(string state)
        {
            SaveState data = JsonUtility.FromJson<SaveState>(state);
            if (data == null) return;
            IsDestroyed = data.isDestroyed;
            CurrentHealth = IsDestroyed ? 0f : Mathf.Clamp(data.currentHealth, 0f, maxHealth);
            gameObject.SetActive(!IsDestroyed);
        }
    }
}
