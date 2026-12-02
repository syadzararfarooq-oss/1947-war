using UnityEngine;
using War1947.Core;

namespace War1947.Units
{
    /// <summary>Explicit-target combat component. Targeting/selection remains controlled by game rules.</summary>
    [DisallowMultipleComponent]
    public sealed class UnitCombat : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float attackRange = 5f;
        [SerializeField, Min(0.1f)] private float damagePerShot = 10f;
        [SerializeField, Min(0.05f)] private float secondsPerShot = 1f;
        [SerializeField] private UnitHealth ownHealth;
        private float nextShotTime;

        public float AttackRange => attackRange;
        public bool CanAttack(UnitHealth target)
        {
            if (target == null || target.IsDestroyed || ownHealth == null || ownHealth.IsDestroyed)
                return false;
            if (target.Team == ownHealth.Team || target.Team == TeamId.Neutral)
                return false;
            return Vector3.Distance(transform.position, target.transform.position) <= attackRange;
        }

        public bool TryAttack(UnitHealth target)
        {
            if (!CanAttack(target) || Time.time < nextShotTime)
                return false;

            nextShotTime = Time.time + secondsPerShot;
            return target.ApplyDamage(damagePerShot, ownHealth.Team);
        }

        private void Reset()
        {
            ownHealth = GetComponent<UnitHealth>();
        }

        private void Awake()
        {
            if (ownHealth == null) ownHealth = GetComponent<UnitHealth>();
        }
    }
}
