using UnityEngine;
using War1947.Core;
using War1947.Buildings;

namespace War1947.Units
{
    /// <summary>Hold an engineer near an eligible structure to capture it over time.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UnitSelectable))]
    public sealed class EngineerCapture : MonoBehaviour
    {
        private UnitSelectable unit;
        private TeamId Team => unit != null ? unit.Team : TeamId.Neutral;
        [SerializeField, Min(0.5f)] private float captureRange = 2.5f;
        [SerializeField, Min(1f)] private float secondsToCapture = 8f;
        private CapturableBuilding target;
        private float progress;

        private void Awake() { unit = GetComponent<UnitSelectable>(); }

        public float Progress => Mathf.Clamp01(progress / secondsToCapture);
        public bool IsCapturing => target != null;

        public bool BeginCapture(CapturableBuilding building)
        {
            if (building == null || !building.CanBeCapturedBy(Team) ||
                Vector3.Distance(transform.position, building.transform.position) > captureRange)
                return false;
            target = building;
            progress = 0f;
            return true;
        }

        public void CancelCapture()
        {
            target = null;
            progress = 0f;
        }

        private void Update()
        {
            if (target == null) return;
            if (!target.CanBeCapturedBy(Team) ||
                Vector3.Distance(transform.position, target.transform.position) > captureRange)
            {
                CancelCapture();
                return;
            }

            progress += Time.deltaTime;
            if (progress >= secondsToCapture)
            {
                target.TrySetOwner(Team);
                CancelCapture();
            }
        }
    }
}