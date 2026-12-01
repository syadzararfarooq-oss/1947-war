using UnityEngine;
using War1947.Core;

namespace War1947.Units
{
    [DisallowMultipleComponent]
    public sealed class UnitSelectable : MonoBehaviour
    {
        [SerializeField] private TeamId team = TeamId.Pakistan;
        [SerializeField, Min(1f)] private float moveSpeed = 3.5f;
        [SerializeField] private Transform selectionIndicator;
        private Vector3 destination;
        private bool hasDestination;

        public TeamId Team => team;
        public bool IsSelected { get; private set; }

        private void Awake()
        {
            destination = transform.position;
            if (selectionIndicator != null) selectionIndicator.gameObject.SetActive(false);
        }

        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            if (selectionIndicator != null) selectionIndicator.gameObject.SetActive(selected);
        }

        public void IssueMoveOrder(Vector3 worldPosition)
        {
            destination = worldPosition;
            hasDestination = true;
        }

        private void Update()
        {
            if (!hasDestination) return;
            transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.deltaTime);
            Vector3 direction = destination - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(direction);
            if ((transform.position - destination).sqrMagnitude < 0.01f)
            {
                transform.position = destination;
                hasDestination = false;
            }
        }
    }
}
