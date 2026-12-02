using UnityEngine;

/// <summary>
/// Mobile-friendly placement validation for a building preview.
/// Attach to the preview prefab and configure the masks in the Inspector.
/// </summary>
public sealed class BuildingPlacementValidator : MonoBehaviour
{
    [Header("Placement")]
    [SerializeField] private float gridSize = 1f;
    [SerializeField] private float rayStartHeight = 30f;
    [SerializeField] private float rayDistance = 60f;
    [SerializeField, Range(0f, 60f)] private float maxGroundSlope = 12f;

    [Header("Collision")]
    [SerializeField] private Vector3 footprintHalfExtents = new Vector3(2f, 1f, 2f);
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private LayerMask blockingLayers;

    public bool IsValid { get; private set; }
    public Vector3 LastValidPosition { get; private set; }

    /// <summary>
    /// Snaps the requested point to the build grid, finds the ground below it,
    /// and rejects steep or obstructed locations.
    /// </summary>
    public bool TryValidate(Vector3 requestedPosition, out Vector3 placementPosition)
    {
        Vector3 snapped = SnapToGrid(requestedPosition);
        Vector3 rayOrigin = snapped + Vector3.up * rayStartHeight;

        if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit groundHit,
                rayDistance, groundLayers, QueryTriggerInteraction.Ignore))
        {
            IsValid = false;
            placementPosition = snapped;
            return false;
        }

        if (Vector3.Angle(groundHit.normal, Vector3.up) > maxGroundSlope)
        {
            IsValid = false;
            placementPosition = groundHit.point;
            return false;
        }

        placementPosition = groundHit.point;
        Vector3 center = placementPosition + Vector3.up * footprintHalfExtents.y;

        Collider[] overlaps = Physics.OverlapBox(
            center,
            footprintHalfExtents,
            Quaternion.identity,
            blockingLayers,
            QueryTriggerInteraction.Ignore);

        for (int i = 0; i < overlaps.Length; i++)
        {
            Collider other = overlaps[i];
            if (other == null || other.transform == transform ||
                other.transform.IsChildOf(transform))
            {
                continue;
            }

            IsValid = false;
            return false;
        }

        IsValid = true;
        LastValidPosition = placementPosition;
        return true;
    }

    public void MovePreview(Vector3 requestedPosition)
    {
        if (TryValidate(requestedPosition, out Vector3 validPosition))
        {
            transform.position = validPosition;
        }
        else
        {
            transform.position = SnapToGrid(requestedPosition);
        }
    }

    private Vector3 SnapToGrid(Vector3 position)
    {
        if (gridSize <= 0f)
        {
            return position;
        }

        return new Vector3(
            Mathf.Round(position.x / gridSize) * gridSize,
            position.y,
            Mathf.Round(position.z / gridSize) * gridSize);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = IsValid ? Color.green : Color.red;
        Gizmos.DrawWireCube(
            transform.position + Vector3.up * footprintHalfExtents.y,
            footprintHalfExtents * 2f);
    }
#endif
}
