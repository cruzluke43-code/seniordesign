using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ARSprinkler.AR
{
    /// <summary>
    /// After placement: one-finger drag moves the scene along the plane,
    /// two-finger twist rotates it, pinch scales it. Acts on ScenarioRoot (child of the anchor).
    /// Put this on the XR Origin next to ARPlacementController.
    /// </summary>
    public class SceneManipulator : MonoBehaviour
    {
        [SerializeField] ARPlacementController placement;
        [SerializeField] float minScale = 0.02f;
        [SerializeField] float maxScale = 0.2f;

        bool dragging;

        void OnEnable() => EnhancedTouchSupport.Enable();

        void Update()
        {
            if (placement == null || !placement.IsPlaced) { dragging = false; return; }

            Transform target = placement.ScenarioRoot;
            var touches = Touch.activeTouches;

            if (touches.Count == 1)
            {
                Touch t = touches[0];
                if (t.phase == TouchPhase.Began)
                {
                    // Don't drag the scene if the finger started on a button or a sprinkler.
                    dragging = !InputUtil.IsOverUI(t.screenPosition)
                               && !SprinklerSelector.HitsSprinkler(t.screenPosition);
                }
                else if (t.phase == TouchPhase.Moved && dragging)
                {
                    if (placement.RaycastPlane(t.screenPosition, out Pose pose))
                        target.position = pose.position;
                }
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    dragging = false;
                }
            }
            else if (touches.Count == 2)
            {
                dragging = false;
                Touch t0 = touches[0], t1 = touches[1];

                Vector2 current = t1.screenPosition - t0.screenPosition;
                Vector2 previous = (t1.screenPosition - t1.delta) - (t0.screenPosition - t0.delta);
                if (previous.sqrMagnitude < 1f) return;

                // Twist: rotate around the vertical axis. Flip the sign if it feels backwards.
                float angle = Vector2.SignedAngle(previous, current);
                target.Rotate(0f, -angle, 0f, Space.World);

                // Pinch: uniform scale, clamped.
                float factor = current.magnitude / previous.magnitude;
                float newScale = Mathf.Clamp(target.localScale.x * factor, minScale, maxScale);
                target.localScale = Vector3.one * newScale;
            }
        }
    }
}
