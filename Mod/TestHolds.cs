using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace BigPuzzleSDK {

// Test players (TestPlayers): a body that the creator leaves with F1 to F4 keeps holding the N-Hold buttons it held.
// So one person can hold every button of a group, one body at a time. When the game lets such a hold go, the host
// holds the button again. When the creator takes the body back, a hold that was kept this way is let go: the creator
// holds the button again with the body, like a player.
internal static class TestHolds {
    private sealed class Kept {
        public PuzzleButtonNHold button;
        public PlayerCharacter body;
        public bool forced;   // KeepHeld had to hold it again at least once
    }

    private static readonly List<Kept> kept = new List<Kept>();

    // Before the creator leaves 'leaving': the buttons it holds stay held
    internal static void Pin(PlayerCharacter leaving) {
        foreach (PuzzleVanillaCopy c in PuzzleVanillaCopy.all) {
            if (!(c is PuzzleButtonNHold button) || button == null || !button.gameObject.activeInHierarchy || !button.HeldBy(leaving)) continue;
            kept.Add(new Kept { button = button, body = leaving });
            Plugin.log.LogInfo($"[Test players] '{leaving.name}' keeps holding '{button.name}'.");
        }
    }

    // The creator controls 'body' again, or it is removed: its kept holds end
    internal static void Unpin(PlayerCharacter body) {
        for (int i = kept.Count - 1; i >= 0; i--) {
            Kept k = kept[i];
            if (k.body != null && body != null && k.body.Pointer != body.Pointer) continue;
            if (k.forced && k.button != null) k.button.ReleaseKept();
            kept.RemoveAt(i);
        }
    }

    // Host, every frame while test bodies exist
    internal static void Tick(PlayerCharacter controlled) {
        if (kept.Count == 0 || !NetworkServer.active) return;
        for (int i = kept.Count - 1; i >= 0; i--) {
            Kept k = kept[i];
            if (k.button == null || k.body == null) { kept.RemoveAt(i); continue; }   // the puzzle reloaded, or the body is gone
            if (controlled != null && k.body.Pointer == controlled.Pointer) continue;
            if (k.button.gameObject.activeInHierarchy && k.button.KeepHeld()) k.forced = true;
        }
    }

    internal static void Clear() { kept.Clear(); }
}

} // namespace BigPuzzleSDK
