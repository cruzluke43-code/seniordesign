using System;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ARSprinkler.AR
{
    /// <summary>
    /// Tap a sprinkler head to select it. Virtual objects are checked first, so a tap on a
    /// sprinkler never moves the whole scene. Put this on the XR Origin.
    /// </summary>
    public class SprinklerSelector : MonoBehaviour
    {
        [SerializeField] ARPlacementController placement;

        /// <summary>Teammates subscribe to this to react to a selected sprinkler.</summary>
        public event Action<SelectableSprinkler> SprinklerSelected;
        public SelectableSprinkler Selected { get; private set; }

        void OnEnable() => EnhancedTouchSupport.Enable();

        void Update()
        {
            if (placement == null || !placement.IsPlaced) return;

            foreach (var touch in Touch.activeTouches)
            {
                if (touch.phase != TouchPhase.Began) continue;
                if (InputUtil.IsOverUI(touch.screenPosition)) continue;

                if (TryGetSprinkler(touch.screenPosition, out var sprinkler))
                {
                    Selected = sprinkler;
                    SprinklerSelected?.Invoke(sprinkler);
                }
            }
        }

        public static bool HitsSprinkler(Vector2 screenPosition) =>
            TryGetSprinkler(screenPosition, out _);

        static bool TryGetSprinkler(Vector2 screenPosition, out SelectableSprinkler sprinkler)
        {
            sprinkler = null;
            Camera cam = Camera.main; // the AR Camera in the XR Origin is tagged MainCamera
            if (cam == null) return false;

            Ray ray = cam.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 20f))
                sprinkler = hit.collider.GetComponentInParent<SelectableSprinkler>();
            return sprinkler != null;
        }
    }
}
