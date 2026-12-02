using UnityEngine;
using War1947.Core;

namespace War1947.Economy
{
    /// <summary>
    /// Simple RTS harvester loop: periodically extracts from a finite resource node
    /// and deposits credits into the matching faction bank. Assign references in Inspector.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HarvesterCollector : MonoBehaviour
    {
        [SerializeField] private TeamId team = TeamId.Pakistan;
        [SerializeField] private ResourceNode targetNode;
        [SerializeField] private ResourceBank resourceBank;
        [SerializeField, Min(0.1f)] private float harvestRadius = 2f;
        [SerializeField, Min(0.1f)] private float secondsPerLoad = 2f;
        [SerializeField, Min(1)] private int unitsPerLoad = 25;
        [SerializeField] private bool autoStopWhenDepleted = true;

        private float nextHarvestTime;
        public bool IsWorking { get; private set; }

        public void SetTarget(ResourceNode node)
        {
            targetNode = node;
            IsWorking = node != null;
            nextHarvestTime = 0f;
        }

        private void Update()
        {
            if (!IsWorking || targetNode == null || resourceBank == null)
                return;
            if (resourceBank.Team != team || targetNode.IsDepleted)
            {
                if (autoStopWhenDepleted) IsWorking = false;
                return;
            }
            if (Time.time < nextHarvestTime ||
                Vector3.Distance(transform.position, targetNode.transform.position) > harvestRadius)
                return;

            nextHarvestTime = Time.time + secondsPerLoad;
            int extracted = targetNode.Extract(unitsPerLoad);
            if (extracted > 0) resourceBank.Add(extracted);
            if (targetNode.IsDepleted && autoStopWhenDepleted) IsWorking = false;
        }
    }
}