using System;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace BigPuzzleSDK {

// Runtime (mod) version of the SDK's PuzzleSilentZone: a copy of the game's own speechless field (the bell at the top of the Silent
// Gauntlet and in the Ending Gate). Players inside can't be heard and the world changes colour around them, exactly like the game's,
// because it is the game's: each player's own PlayerSpeechless reads the zone it stands in. Nothing is sent over the network except
// the zone's on/off state, which the game already syncs.
public class PuzzleSilentZone : PuzzleVanillaCopy {
    public PuzzleSilentZone(IntPtr ptr) : base(ptr) { }

    // Set in the Inspector (filled in by the loader); the names must match the Unity-side fields
    private float outerRadius = 15f;
    private float innerRadius = 10f;
    private bool startOn = true;

    private TrackedPeckState state;
    private const int OffValue = 0, OnValue = 1;   // the game's own state labels: 0 off, 1 on, 2 animating (switching on)

    // Read-only for scripts
    public float OuterRadius => outerRadius;
    public float InnerRadius => innerRadius;
    public bool IsOn { get { try { return state != null && state.currentPeckContext != null && state.currentPeckContext.state != OffValue; } catch (Exception) { return startOn; } } }

    // Called from SetupCopy on the fresh copy, before anything wakes
    internal void SetupZone(GameObject copy) {
        try {
            float outer = Mathf.Max(outerRadius, 0.5f);
            float inner = Mathf.Clamp(innerRadius, 0f, outer);

            // The game measures how deep a player is from the zone's centre: full effect inside the inner radius, fading out to the outer
            foreach (Component c in copy.GetComponentsInChildren(Il2CppType.Of<SpeechlessZone>(), true)) {
                SpeechlessZone zone = c != null ? c.TryCast<SpeechlessZone>() : null;
                if (zone == null) continue;
                zone.outerRadius = outer;
                zone.innerRadius = inner;
                // The distorting camera effect is the game's post-processing, which it skips for players standing in a "no visuals" zone.
                // The gauntlet's own one is a box around its building (removed below); here the whole zone counts, so only the silence stays
                zone.noVisualZone = zone.playerZone;
                // The zone listens to its areas when it wakes, so if it already has, make it listen again with the new one
                if (zone.enabled) { zone.enabled = false; zone.enabled = true; }
            }

            // The trigger that tells the zone who is inside: as wide as the outer radius, whatever the copy's own scale is
            SphereCollider sphere = copy.GetComponent<SphereCollider>();
            if (sphere != null) {
                Vector3 s = copy.transform.lossyScale;
                float scale = Mathf.Max(0.0001f, Mathf.Max(Mathf.Abs(s.x), Mathf.Max(Mathf.Abs(s.y), Mathf.Abs(s.z))));
                sphere.isTrigger = true;
                sphere.radius = outer / scale;
            }

            // The gauntlet's own no-visuals area (a box around its building) isn't wanted here
            foreach (Component c in copy.GetComponentsInChildren(Il2CppType.Of<Transform>(), true)) {
                Transform t = c != null ? c.TryCast<Transform>() : null;
                if (t != null && t.name == "NoSpeechlessVisualsZone") UnityEngine.Object.DestroyImmediate(t.gameObject);
            }

            // The game's speechless sound (the field's hum, the emitter and orb loops, the sound it makes switching off) is only audio: what silences
            // players is the zone and each player's own PlayerSpeechless. The Silent Gauntlet only has these sounds at its very end, so the copy has none
            foreach (Component c in copy.GetComponentsInChildren(Il2CppType.Of<SpeechlessSound>(), true)) {
                if (c != null) UnityEngine.Object.DestroyImmediate(c);
            }

            // The bell itself (the glowing ball that wobbles at the Silent Gauntlet's entrance) and its lights are not part of the effect
            foreach (Component c in copy.GetComponentsInChildren(Il2CppType.Of<Transform>(), true)) {
                Transform t = c != null ? c.TryCast<Transform>() : null;
                if (t != null && (t.name == "BellPivot" || t.name == "Lights")) UnityEngine.Object.DestroyImmediate(t.gameObject);
            }

            foreach (Component c in copy.GetComponentsInChildren(Il2CppType.Of<TrackedPeckState>(), true)) {
                TrackedPeckState st = c != null ? c.TryCast<TrackedPeckState>() : null;
                if (st == null || st.name != "SpeechlessFieldLogic") continue;
                state = st;
                st.hasInitialState = true;
                st.initialState = startOn ? OnValue : OffValue;
            }
            if (state == null) Plugin.log.LogWarning($"[PuzzleSilentZone] '{name}': the copy has no on/off state, so it can't be switched.");
        } catch (Exception ex) {
            Plugin.log.LogWarning($"[PuzzleSilentZone] '{name}': could not set up the zone: {ex.GetType().Name}: {ex.Message}");
        }
    }

    // Host: players inside go quiet and the colours change (the bell rings in)
    public void TurnOn() { Set(OnValue); }

    // Host: players are heard again
    public void TurnOff() { Set(OffValue); }

    public void Toggle() { Set(IsOn ? OffValue : OnValue); }

    private void Set(int value) {
        if (!PuzzleSDK.IsHost || state == null) return;
        try { state.SetState(value); }
        catch (Exception ex) { Plugin.log.LogWarning($"[PuzzleSilentZone] '{name}': could not switch: {ex.GetType().Name}: {ex.Message}"); }
    }
}

}
