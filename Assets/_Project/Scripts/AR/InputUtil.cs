using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ARSprinkler.AR
{
    /// <summary>Small input helpers shared by the AR scripts.</summary>
    public static class InputUtil
    {
        static readonly List<RaycastResult> uiHits = new();

        /// <summary>True if a screen position is over a UI element (button, panel, etc.).
        /// Used so tapping a button doesn't also place or move the scene.</summary>
        public static bool IsOverUI(Vector2 screenPosition)
        {
            if (EventSystem.current == null) return false;
            var data = new PointerEventData(EventSystem.current) { position = screenPosition };
            uiHits.Clear();
            EventSystem.current.RaycastAll(data, uiHits);
            return uiHits.Count > 0;
        }
    }
}
