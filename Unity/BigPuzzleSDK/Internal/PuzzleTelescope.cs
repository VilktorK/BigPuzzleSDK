// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

// Just the scope of the game's fixed telescope, not the stand or the swivel it turns on (add those as separate
// Vanilla Objects and parent the scope under the swivel). Players step up and look through it. With Invisible Ink View
// on it is the Invisible Ink challenge's scope, whose colour filter shows invisible peg tiles; off, it is a plain
// scope (the Optical Telegraph's).
[PuzzleInfo("The scope, with the pole and swivel it stands on (the pair for the chosen view is shown). Move them like any object.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleTelescope : MonoBehaviour {
    [Tooltip("On: the Invisible Ink challenge's colour filter, which shows peg tiles that have Invisible Ink View on. Off: a plain telescope.")]
    [SerializeField] private bool invisibleInkView;

#if UNITY_EDITOR
    // The prefab holds the pole and swivel for both telescopes as children (they can be dragged around like any object): only the pair
    // that matches Invisible Ink View is switched on, so only that pair shows and gets built in the game
    private void OnValidate() {
        UnityEditor.EditorApplication.delayCall += ShowActivePair;
    }

    private void ShowActivePair() {
        if (this == null || UnityEditor.EditorUtility.IsPersistent(this)) return;
        foreach (Transform child in transform) {
            bool xray = child.name.EndsWith("(X-ray)"), normal = child.name.EndsWith("(Normal)");
            if (!xray && !normal) continue;
            bool show = xray == invisibleInkView;
            if (child.gameObject.activeSelf == show) continue;
            UnityEditor.Undo.RecordObject(child.gameObject, "Telescope pole and swivel");
            child.gameObject.SetActive(show);
            UnityEditor.EditorUtility.SetDirty(child.gameObject);
        }
    }
#endif
}

}
