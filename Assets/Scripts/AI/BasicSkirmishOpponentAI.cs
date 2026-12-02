using UnityEngine;
using War1947.Core;
using War1947.Units;

namespace War1947.AI
{
    /// <summary>
    /// Lightweight prototype opponent controller for offline skirmish.
    /// Only considers targets explicitly supplied in knownEnemyTargets;
    /// the scene/visibility system is responsible for updating that list.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BasicSkirmishOpponentAI : MonoBehaviour
    {
        [SerializeField] private TeamId controlledTeam = TeamId.India;
        [SerializeField] private UnitHealth[] knownEnemyTargets;
        [SerializeField, Min(0.25f)] private float thinkInterval = 1f;
        [SerializeField, Min(1)] private int maxControlledUnitsPerTick = 24;
        [SerializeField] private bool enableMovementOrders = true;

        private float nextThinkTime;

        public TeamId ControlledTeam => controlledTeam;

        private void Update()
        {
            if (Time.timeScale <= 0f || Time.time < nextThinkTime)
                return;

            nextThinkTime = Time.time + Mathf.Max(0.25f, thinkInterval);
            IssueOrders();
        }

        /// <summary>Replace the AI's currently visible/known enemy target list.</summary>
        public void SetKnownEnemyTargets(UnitHealth[] targets)
        {
            knownEnemyTargets = targets;
        }

        private void IssueOrders()
        {
            if (controlledTeam == TeamId.Neutral || knownEnemyTargets == null ||
                knownEnemyTargets.Length == 0)
                return;

            UnitSelectable[] units = FindObjectsOfType<UnitSelectable>();
            int processed = 0;

            foreach (UnitSelectable unit in units)
            {
                if (unit == null || unit.Team != controlledTeam)
                    continue;

                UnitHealth ownHealth = unit.GetComponent<UnitHealth>();
                if (ownHealth == null || ownHealth.IsDestroyed)
                    continue;

                UnitHealth target = FindNearestValidTarget(unit.transform.position);
                if (target == null)
                    continue;

                UnitCombat combat = unit.GetComponent<UnitCombat>();
                if (combat != null && combat.CanAttack(target))
                {
                    combat.TryAttack(target);
                }
                else if (enableMovementOrders)
                {
                    unit.IssueMoveOrder(target.transform.position);
                }

                processed++;
                if (processed >= maxControlledUnitsPerTick)
                    break;
            }
        }

        private UnitHealth FindNearestValidTarget(Vector3 fromPosition)
        {
            UnitHealth nearest = null;
            float nearestDistance = float.PositiveInfinity;

            foreach (UnitHealth candidate in knownEnemyTargets)
            {
                if (candidate == null || candidate.IsDestroyed ||
                    candidate.Team == TeamId.Neutral || candidate.Team == controlledTeam ||
                    !candidate.gameObject.activeInHierarchy)
                    continue;

                float distance = (candidate.transform.position - fromPosition).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = candidate;
                }
            }

            return nearest;
        }
    }
}
