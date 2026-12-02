using UnityEngine;

namespace War1947.Input
{
    /// <summary>Mobile-friendly camera: two-finger pan and pinch zoom; right-mouse controls in Editor.</summary>
    [DisallowMultipleComponent]
    public sealed class RTSCameraController : MonoBehaviour
    {
        [SerializeField] private float panSpeed = 0.025f;
        [SerializeField] private float zoomSpeed = 0.02f;
        [SerializeField] private float minHeight = 8f;
        [SerializeField] private float maxHeight = 35f;
        [SerializeField] private Vector2 worldXBounds = new Vector2(-80f, 80f);
        [SerializeField] private Vector2 worldZBounds = new Vector2(-80f, 80f);
        private float previousPinchDistance;

        private void Update()
        {
            if (UnityEngine.Input.touchCount == 2)
            {
                Touch a = UnityEngine.Input.GetTouch(0);
                Touch b = UnityEngine.Input.GetTouch(1);
                Vector2 midpoint = (a.position + b.position) * 0.5f;
                Vector2 previousMidpoint = midpoint - ((a.deltaPosition + b.deltaPosition) * 0.5f);
                Vector2 panDelta = midpoint - previousMidpoint;
                Pan(panDelta);
                float pinchDistance = Vector2.Distance(a.position, b.position);
                if (previousPinchDistance > 0f)
                    Zoom((previousPinchDistance - pinchDistance) * zoomSpeed);
                previousPinchDistance = pinchDistance;
            }
            else
            {
                previousPinchDistance = 0f;
#if UNITY_EDITOR || UNITY_STANDALONE
                if (UnityEngine.Input.GetMouseButton(1))
                {
                    Vector2 delta = new Vector2(UnityEngine.Input.GetAxis("Mouse X"), UnityEngine.Input.GetAxis("Mouse Y"));
                    Pan(delta * 30f);
                }
                Zoom(-UnityEngine.Input.GetAxis("Mouse ScrollWheel") * 10f);
#endif
            }
            ClampPosition();
        }

        private void Pan(Vector2 screenDelta)
        {
            Vector3 right = transform.right;
            Vector3 forward = transform.forward;
            right.y = 0f;
            forward.y = 0f;
            if (right.sqrMagnitude > 0.001f) right.Normalize();
            if (forward.sqrMagnitude > 0.001f) forward.Normalize();
            transform.position -= (right * screenDelta.x + forward * screenDelta.y) * panSpeed;
        }

        private void Zoom(float amount)
        {
            Vector3 position = transform.position;
            position.y = Mathf.Clamp(position.y + amount, minHeight, maxHeight);
            transform.position = position;
        }

        private void ClampPosition()
        {
            Vector3 p = transform.position;
            p.x = Mathf.Clamp(p.x, worldXBounds.x, worldXBounds.y);
            p.z = Mathf.Clamp(p.z, worldZBounds.x, worldZBounds.y);
            transform.position = p;
        }
    }
}