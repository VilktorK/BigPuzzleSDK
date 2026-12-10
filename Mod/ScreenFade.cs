using System;
using UnityEngine;
using UnityEngine.UI;

namespace BigPuzzleSDK {

    // Moves this PC's player while its screen is black (PuzzlePlayer.TeleportWithFade): the screen fades to black, the
    // body moves, the screen stays black for a moment and then fades back in. It runs on the PC that controls the body,
    // so the move always falls in the dark, whatever the network delay. The black layer covers the whole screen and is
    // built from Unity UI the first time it is needed, as HostNotice does.
    internal static class ScreenFade {
        internal const float OutSeconds = 0.4f;    // clear to black
        internal const float DarkSeconds = 0.3f;   // black, after the move
        internal const float InSeconds = 0.6f;     // black to clear

        private enum Phase { Clear, Out, Dark, In }
        private static Phase phase = Phase.Clear;
        private static float darkUntil;

        // The move that waits for the dark
        private static bool moveWaiting;
        private static PlayerCharacter body;
        private static Vector3 target;
        private static Quaternion? facing;

        private static GameObject root;
        private static CanvasGroup group;
        private static bool broken;   // building the layer failed once: the moves still happen at the black moment

        // How dark the screen is: 0 is clear, 1 is black
        internal static float Alpha { get; private set; }

        // True from the start of a fade-out to the end of the fade-in
        internal static bool Busy => phase != Phase.Clear;

        // Fades to black, then moves the body. A second move before the dark replaces the first. During a fade-in the
        // screen turns back to black from where it is. When the screen is already black, the body moves at once and
        // the screen stays black for the full dark time again.
        internal static void MoveInDark(PlayerCharacter pc, Vector3 position, Quaternion? rotation) {
            moveWaiting = true;
            body = pc;
            target = position;
            facing = rotation;
            Build();
            if (phase == Phase.Dark) {
                MoveNow();
                darkUntil = Time.unscaledTime + DarkSeconds;
                return;
            }
            phase = Phase.Out;
        }

        // Called every frame by BigPuzzleEditor
        internal static void Tick() {
            switch (phase) {
                case Phase.Clear:
                    return;
                case Phase.Out:
                    Alpha = Mathf.Min(1f, Alpha + Time.unscaledDeltaTime / OutSeconds);
                    if (Alpha >= 1f) {
                        MoveNow();
                        phase = Phase.Dark;
                        darkUntil = Time.unscaledTime + DarkSeconds;
                    }
                    break;
                case Phase.Dark:
                    if (Time.unscaledTime >= darkUntil) phase = Phase.In;
                    break;
                case Phase.In:
                    Alpha = Mathf.Max(0f, Alpha - Time.unscaledDeltaTime / InSeconds);
                    if (Alpha <= 0f) phase = Phase.Clear;
                    break;
            }
            Show();
        }

        private static void MoveNow() {
            if (!moveWaiting) return;
            moveWaiting = false;
            if (body != null) PlayerCommands.Place(body, target, facing);
            body = null;
        }

        private static void Show() {
            if (root == null || group == null) return;
            group.alpha = Alpha;
            bool visible = Alpha > 0f;
            if (root.activeSelf != visible) root.SetActive(visible);
        }

        // The screen-wide black layer (made the first time a move waits for the dark)
        private static void Build() {
            if (root != null || broken) return;
            try {
                root = new GameObject("BigPuzzleSDK Fade");
                UnityEngine.Object.DontDestroyOnLoad(root);

                Canvas canvas = root.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 31999;   // above the game's own UI, below the SDK's messages (HostNotice)

                group = root.AddComponent<CanvasGroup>();
                group.interactable = false;
                group.blocksRaycasts = false;   // never gets in the way of the mouse
                group.alpha = 0f;

                var cover = new GameObject("Black");
                cover.transform.SetParent(root.transform, false);
                Image image = cover.AddComponent<Image>();
                image.color = Color.black;
                image.raycastTarget = false;
                RectTransform rect = cover.GetComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;

                root.SetActive(false);
            } catch (Exception ex) {
                broken = true;
                Plugin.log.LogWarning($"[SDK] could not build the screen fade ({ex.GetType().Name}: {ex.Message}); players move without it.");
                if (root != null) UnityEngine.Object.Destroy(root);
                root = null;
                group = null;
            }
        }
    }

} // namespace BigPuzzleSDK
