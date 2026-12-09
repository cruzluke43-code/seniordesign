using UnityEngine;

namespace ARSprinkler.AR
{
    /// <summary>
    /// Add to any sprinkler head prefab (it also needs a Collider) so the trainee can tap it.
    /// Visual highlighting is left to the visualization workstream.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SelectableSprinkler : MonoBehaviour
    {
        [Tooltip("ID that matches the scenario data (e.g. \"config-A-head-3\").")]
        public string sprinklerId;
    }
}
