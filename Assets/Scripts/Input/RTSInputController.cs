using System.Collections.Generic;
using UnityEngine;
using War1947.Core;
using War1947.Units;

namespace War1947.Input
{
    /// <summary>Prototype controls: select friendly units; tap ground to move them.</summary>
    [DisallowMultipleComponent]
    public sealed class RTSInputController : MonoBehaviour
    {
        [SerializeField] private Camera worldCamera;
        [SerializeField] private TeamId playerTeam = TeamId.Pakistan;
        [SerializeField] private LayerMask unitMask = ~0;
        [SerializeField] private LayerMask groundMask = ~0;
        [SerializeField] private float dragThresholdPixels = 18f;
        private readonly List<UnitSelectable> selectedUnits = new List<UnitSelectable>();
        private Vector2 pointerDown;
        private bool pointerHeld;

        private void Awake()
        {
            if (worldCamera == null) worldCamera = GetComponent<Camera>();
            if (worldCamera == null) worldCamera = Camera.main;
        }

        private void Update()
        {
            if (worldCamera == null) return;
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                pointerDown = UnityEngine.Input.mousePosition;
                pointerHeld = true;
            }
            if (UnityEngine.Input.GetMouseButtonUp(0) && pointerHeld)
            {
                Vector2 pointerUp = UnityEngine.Input.mousePosition;
                bool dragged = Vector2.Distance(pointerDown, pointerUp) >= dragThresholdPixels;
                pointerHeld = false;
                if (dragged) SelectInScreenRect(pointerDown, pointerUp);
                else HandleTap(pointerUp);
            }
        }

        private void HandleTap(Vector2 screenPosition)
        {
            Ray ray = worldCamera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit unitHit, 500f, unitMask))
            {
                UnitSelectable unit = unitHit.collider.GetComponentInParent<UnitSelectable>();
                if (unit != null && unit.Team == playerTeam)
                {
                    ClearSelection();
                    AddSelection(unit);
                    return;
                }
            }

            RemoveInvalidSelections();
            if (selectedUnits.Count == 0) return;
            if (Physics.Raycast(ray, out RaycastHit groundHit, 500f, groundMask))
                foreach (UnitSelectable unit in selectedUnits)
                    if (unit != null && unit.Team == playerTeam)
                        unit.IssueMoveOrder(groundHit.point);
        }

        private void SelectInScreenRect(Vector2 start, Vector2 end)
        {
            ClearSelection();
            Rect rect = Rect.MinMaxRect(Mathf.Min(start.x, end.x), Mathf.Min(start.y, end.y), Mathf.Max(start.x, end.x), Mathf.Max(start.y, end.y));
            foreach (UnitSelectable unit in FindObjectsOfType<UnitSelectable>())
            {
                if (unit == null || unit.Team != playerTeam) continue;
                Vector3 screen = worldCamera.WorldToScreenPoint(unit.transform.position);
                if (screen.z > 0f && rect.Contains(screen, true)) AddSelection(unit);
            }
        }

        private void AddSelection(UnitSelectable unit)
        {
            if (unit == null || unit.Team != playerTeam || selectedUnits.Contains(unit)) return;
            selectedUnits.Add(unit);
            unit.SetSelected(true);
        }

        private void RemoveInvalidSelections()
        {
            selectedUnits.RemoveAll(unit => unit == null || unit.Team != playerTeam);
        }

        private void ClearSelection()
        {
            foreach (UnitSelectable unit in selectedUnits)
                if (unit != null) unit.SetSelected(false);
            selectedUnits.Clear();
        }
    }
}
