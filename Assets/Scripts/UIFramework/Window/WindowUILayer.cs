using System;
using System.Collections.Generic;
using UIFramework.Core;
using UnityEngine;
namespace UIFramework.Window {
    public class WindowUILayer : UILayer<IWindowController> {
        [SerializeField] private WindowParaLayer priorityParaLayer;
        private readonly Queue<WindowHistoryEntry> queue = new();
        private readonly HashSet<IScreenController> transitioning = new();
        private WindowHistoryEntry? replacement;
        private bool resetting;
        public IWindowController CurrentWindow { get; private set; }
        public bool IsTransitioning => transitioning.Count > 0;
        public event Action RequestScreenBlock;
        public event Action RequestScreenUnblock;
        internal event Action<IScreenController> RequestDiscarded;
        internal bool IsReserved(IScreenController screen) {
            if (CurrentWindow == screen || replacement?.Screen == screen || transitioning.Contains(screen)) return true;
            foreach (var entry in queue) if (entry.Screen == screen) return true;
            return false;
        }
        private void DiscardPending() {
            if (replacement.HasValue) RequestDiscarded?.Invoke(replacement.Value.Screen);
            replacement = null;
            while (queue.Count > 0) RequestDiscarded?.Invoke(queue.Dequeue().Screen);
        }
        protected override void ProcessScreenRegister(string id, IWindowController screen) {
            base.ProcessScreenRegister(id, screen);
            screen.InTransitionFinished += InFinished;
            screen.OutTransitionFinished += OutFinished;
            screen.CloseRequest += CloseRequested;
        }
        protected override void ProcessScreenUnregister(string id, IWindowController screen) {
            screen.InTransitionFinished -= InFinished; screen.OutTransitionFinished -= OutFinished;
            screen.CloseRequest -= CloseRequested;
            transitioning.Remove(screen);
            if (CurrentWindow == screen) CurrentWindow = null;
            if (replacement?.Screen == screen) replacement = null;
            for (int i = queue.Count; i > 0; i--) {
                var entry = queue.Dequeue();
                if (entry.Screen != screen) queue.Enqueue(entry);
            }
            base.ProcessScreenUnregister(id, screen);
            Refresh();
        }
        public override void ShowScreen(IWindowController screen) => ShowScreen<IWindowProperties>(screen, null);
        public override void ShowScreen<TProps>(IWindowController screen, TProps props) {
            if (screen == CurrentWindow) return;
            var entry = new WindowHistoryEntry(screen, props as IWindowProperties);
            if (CurrentWindow == null) { Open(entry); return; }
            var priority = props is IWindowProperties p && p.SuppressPrefabProperties ? p.WindowQueuePriority : screen.WindowPriority;
            if (priority != WindowPriority.ForceForeground) {
                foreach (var pending in queue) if (pending.Screen == screen) return;
                queue.Enqueue(entry); return;
            }
            DiscardPending();
            replacement = entry;
            HideScreen(CurrentWindow);
        }
        public override void HideScreen(IWindowController screen) {
            if (screen == null || screen != CurrentWindow || screen.State == ScreenState.Hiding) return;
            transitioning.Add(screen); RequestScreenBlock?.Invoke(); screen.Hide();
        }
        private void Open(WindowHistoryEntry entry) {
            CurrentWindow = entry.Screen;
            transitioning.Add(entry.Screen); RequestScreenBlock?.Invoke();
            if (entry.Screen.IsPopup) priorityParaLayer.DarkenBG();
            entry.Show();
        }
        private void InFinished(IScreenController screen) { transitioning.Remove(screen); Refresh(); }
        private void OutFinished(IScreenController screen) {
            transitioning.Remove(screen);
            if (screen == CurrentWindow) CurrentWindow = null;
            if (!resetting && CurrentWindow == null) {
                var next = replacement; replacement = null;
                if (!next.HasValue && queue.Count > 0) next = queue.Dequeue();
                if (next.HasValue) Open(next.Value);
            }
            Refresh();
        }
        private void CloseRequested(IScreenController screen) => HideScreen(screen as IWindowController);
        private void Refresh() {
            if (priorityParaLayer) priorityParaLayer.SetDarken(CurrentWindow != null && CurrentWindow.IsPopup);
            if (transitioning.Count == 0) RequestScreenUnblock?.Invoke();
        }
        public override void HideAll(bool animate = true) {
            DiscardPending(); resetting = true;
            foreach (var screen in new List<IWindowController>(registeredScreens.Values)) {
                if (!screen.IsVisible) continue;
                transitioning.Add(screen); RequestScreenBlock?.Invoke(); screen.Hide(animate);
            }
            resetting = false; Refresh();
        }
        public override void ReparentScreen(IScreenController controller, Transform target) {
            if (controller is IWindowController window && window.IsPopup) priorityParaLayer.AddScreen(target);
            else base.ReparentScreen(controller, target);
        }
    }
}
