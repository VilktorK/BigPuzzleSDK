// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

[PuzzleInfo("Players grow quieter and start to loose color in outer radius. Players are muted and change colors in the inner radius.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleSilentZone : MonoBehaviour {
    [Min(0.5f)]
    [SerializeField] private float outerRadius = 15f;

    [Min(0f)]
    [SerializeField] private float innerRadius = 10f;

    [Tooltip("The zone is on when the puzzle starts. Turn it off here to switch it on later with TurnOn.")]
    [SerializeField] private bool startOn = true;

    // Read-only for scripts
    public float OuterRadius => outerRadius;
    public float InnerRadius => innerRadius;
    public bool IsOn => false;

    // Host only
    public void TurnOn() { }
    public void TurnOff() { }
    public void Toggle() { }

    private void OnDrawGizmos() {
        // Sizes are in metres whatever this object's scale is
        Gizmos.matrix = Matrix4x4.TRS(transform.position, Quaternion.identity, Vector3.one);
        float outer = Mathf.Max(0.5f, outerRadius);
        float inner = Mathf.Clamp(innerRadius, 0f, outer);
        Gizmos.color = new Color(0.55f, 0.35f, 1f, 0.06f);
        Gizmos.DrawSphere(Vector3.zero, outer);
        Gizmos.color = new Color(0.55f, 0.35f, 1f, 0.9f);
        Gizmos.DrawWireSphere(Vector3.zero, outer);
        Gizmos.color = new Color(0.55f, 0.35f, 1f, 0.55f);
        Gizmos.DrawWireSphere(Vector3.zero, inner);
    }
}

}
