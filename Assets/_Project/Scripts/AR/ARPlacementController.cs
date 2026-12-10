using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ARSprinkler.AR
{
    /// <summary>
    /// Tap-to-place: detects horizontal planes, places the scenario on the tapped plane,
    /// pins it to an AR anchor, then turns plane detection off.
    /// Hierarchy after placement:  [Scene Anchor (ARAnchor)] -> [ScenarioRoot (prefab instance)]
    /// The anchor keeps the scene aligned with the real table; move/rotate/scale act on ScenarioRoot.
    /// Put this on the XR Origin (next to ARRaycastManager and ARPlaneManager).
    /// </summary>
    [RequireComponent(typeof(ARRaycastManager), typeof(ARPlaneManager))]
    public class ARPlacementController : MonoBehaviour
    {
        [Tooltip("Prefab every teammate's content goes under (warehouse model, sprinklers, overlays).")]
        [SerializeField] GameObject scenarioRootPrefab;

        [Tooltip("Uniform scale for the tabletop view. Model is authored at 1 unit = 1 m.")]
        [SerializeField] float tabletopScale = 0.05f;

        /// <summary>Fired once the scene is placed and anchored. Teammates load content after this.</summary>
        public event Action<Transform> ScenePlaced;
        /// <summary>Fired just before the scene is removed. Teammates clear their state here.</summary>
        public event Action SceneReset;

        public bool IsPlaced => ScenarioRoot != null;
        public Transform ScenarioRoot { get; private set; }

        ARRaycastManager raycastManager;
        ARPlaneManager planeManager;
        GameObject anchorObject;
        static readonly List<ARRaycastHit> hits = new();

        void Awake()
        {
            raycastManager = GetComponent<ARRaycastManager>();
            planeManager = GetComponent<ARPlaneManager>();
            planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal; // tabletop first
        }

        void OnEnable() => EnhancedTouchSupport.Enable();

        void Update()
        {
            if (IsPlaced) return;

            foreach (var touch in Touch.activeTouches)
            {
                if (touch.phase != TouchPhase.Began) continue;
                if (InputUtil.IsOverUI(touch.screenPosition)) continue;
                TryPlace(touch.screenPosition);
                break;
            }
        }

        bool TryPlace(Vector2 screenPosition)
        {
            if (!raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
                return false;

            Pose hitPose = hits[0].pose;

            // Turn the model to face the trainee (rotate around the vertical axis only).
            Quaternion rotation = hitPose.rotation;
            Camera cam = Camera.main;
            if (cam != null)
            {
                Vector3 toCamera = cam.transform.position - hitPose.position;
                toCamera.y = 0f;
                if (toCamera.sqrMagnitude > 0.0001f)
                    rotation = Quaternion.LookRotation(toCamera);
            }

            // 1) Anchor object: ARAnchor keeps this transform locked to the real surface.
            anchorObject = new GameObject("Scene Anchor");
            anchorObject.transform.SetPositionAndRotation(hitPose.position, rotation);
            anchorObject.AddComponent<ARAnchor>();

            // 2) ScenarioRoot as a child, so manual adjustments don't fight the anchor.
            GameObject root = Instantiate(scenarioRootPrefab, anchorObject.transform);
            root.name = "ScenarioRoot";
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one * tabletopScale;
            ScenarioRoot = root.transform;

            SetPlaneDetection(false);
            ScenePlaced?.Invoke(ScenarioRoot);
            return true;
        }

        /// <summary>Hook this to the Reset button's OnClick in the Inspector.</summary>
        public void ResetScene()
        {
            if (!IsPlaced) return;
            SceneReset?.Invoke();
            Destroy(anchorObject);
            anchorObject = null;
            ScenarioRoot = null;
            SetPlaneDetection(true);
        }

        /// <summary>Raycast against detected planes (used by SceneManipulator for dragging).</summary>
        public bool RaycastPlane(Vector2 screenPosition, out Pose pose)
        {
            if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
            {
                pose = hits[0].pose;
                return true;
            }
            pose = default;
            return false;
        }

        public int DetectedPlaneCount => planeManager.trackables.count;

        void SetPlaneDetection(bool on)
        {
            planeManager.enabled = on; // stops/starts detecting new planes
            foreach (var plane in planeManager.trackables)
                plane.gameObject.SetActive(on); // hide/show the plane outlines
        }
    }
}
