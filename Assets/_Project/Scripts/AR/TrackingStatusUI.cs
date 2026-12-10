using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARSprinkler.AR
{
    /// <summary>
    /// Shows a short hint to the trainee based on the AR session state and placement progress.
    /// Put this on a UI object and assign a TextMeshPro text and the placement controller.
    /// </summary>
    public class TrackingStatusUI : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [SerializeField] GameObject panel; // optional background; hidden when there is nothing to say
        [SerializeField] ARPlacementController placement;

        void Update()
        {
            string message = GetMessage();
            if (label != null) label.text = message;
            if (panel != null) panel.SetActive(!string.IsNullOrEmpty(message));
        }

        string GetMessage()
        {
            switch (ARSession.state)
            {
                case ARSessionState.Unsupported:
                    return "This device doesn't support AR.";
                case ARSessionState.NeedsInstall:
                case ARSessionState.Installing:
                    return "Installing AR services...";
                case ARSessionState.None:
                case ARSessionState.CheckingAvailability:
                case ARSessionState.Ready:
                    return "Starting AR...";
                case ARSessionState.SessionInitializing:
                    return ReasonMessage(ARSession.notTrackingReason);
            }

            // SessionTracking
            if (placement != null && !placement.IsPlaced)
            {
                return placement.DetectedPlaneCount == 0
                    ? "Slowly move your device to scan the table."
                    : "Tap a highlighted surface to place the scene.";
            }
            return string.Empty; // placed and tracking: no message
        }

        static string ReasonMessage(NotTrackingReason reason) => reason switch
        {
            NotTrackingReason.InsufficientLight => "Too dark. Find more light.",
            NotTrackingReason.ExcessiveMotion => "Move your device more slowly.",
            NotTrackingReason.InsufficientFeatures => "Point at a textured surface.",
            NotTrackingReason.Initializing => "Hold steady while AR starts...",
            NotTrackingReason.Relocalizing => "Hold steady while tracking recovers...",
            _ => "Tracking lost. Move your device slowly.",
        };
    }
}
