// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

// The scope of the game's fixed telescope. The prefab is Pole > Swivel > Telescope (this scope), so the whole thing is placed by the pole. Players step up and look through it. With Invisible Ink View
// on it is the Invisible Ink challenge's scope, whose colour filter shows invisible peg tiles; off, it is a plain
// scope (the Optical Telegraph's).
[PuzzleInfo("The scope, on the swivel and pole it stands on. Move or turn the Pole to place the whole telescope, turn the Swivel left and right, and tilt the Telescope up and down: each is parented to the one before it. Select the Telescope to see a line showing where it points.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleTelescope : MonoBehaviour {
    [Tooltip("On: the Invisible Ink challenge's colour filter, which shows peg tiles that have Invisible Ink View on. Off: a plain telescope.")]
    [SerializeField] private bool invisibleInkView;

#if UNITY_EDITOR
    // Where the scope looks, as a line from its centre (shown while it is selected): the scope's tube points along its own down axis
    private const float AimLineLength = 5000f;
    private void OnDrawGizmosSelected() {
        Vector3 from = transform.position;
        Vector3 dir = transform.rotation * Vector3.down;
        Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.9f);
        Gizmos.DrawLine(from, from + dir * AimLineLength);
    }

    // The prefab is a chain: Pole > Swivel > Telescope. The pole and swivel are the game's own parts, and the invisible ink scope has its own
    // pair, so the Invisible Ink View switch changes which game objects those two are
    private void OnValidate() {
        UnityEditor.EditorApplication.delayCall += SyncParts;
    }

    private void SyncParts() {
        if (this == null || UnityEditor.EditorUtility.IsPersistent(this)) return;
        ShowActivePair();
        Transform swivel = transform.parent;
        Transform pole = swivel != null ? swivel.parent : null;
        SetKind(pole, invisibleInkView ? "telescope_lobbyvision" : "telescope", "telescope");
        SetKind(swivel, invisibleInkView ? "telescope_swivel_lv" : "telescope_swivel", "telescope");
    }

    // Only a Vanilla Object that is already one of the telescope's parts is changed (never whatever else this scope was put under)
    private static void SetKind(Transform part, string kind, string mustStartWith) {
        if (part == null) return;
        PuzzleVanillaObject obj = part.GetComponent<PuzzleVanillaObject>();
        if (obj == null) return;
        var so = new UnityEditor.SerializedObject(obj);
        UnityEditor.SerializedProperty property = so.FindProperty("objectKind");
        if (property == null || !property.stringValue.StartsWith(mustStartWith) || property.stringValue == kind) return;
        property.stringValue = kind;
        so.ApplyModifiedProperties();
    }

    // Older puzzles hold the pole and swivel for both telescopes as children of the scope: only the pair that matches Invisible Ink View is switched on
    private void ShowActivePair() {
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
