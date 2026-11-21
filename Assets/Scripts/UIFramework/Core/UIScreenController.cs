using System;
using UIFramework.ViewAnimation;
using UnityEngine;
namespace UIFramework.Core {
    public enum ScreenState { Hidden, Showing, Visible, Hiding }
    public abstract class UIScreenController<TProps> : MonoBehaviour, IScreenController where TProps : IScreenProperties {
        [SerializeField] private AniComponent animIn;
        [SerializeField] private AniComponent animOut;
        [SerializeField] private TProps properties;
        private int transition;
        public string ScreenId { get; set; }
        public ScreenState State { get; private set; } = ScreenState.Hidden;
        public bool IsVisible => State != ScreenState.Hidden;
        public AniComponent AnimIn { get => animIn; set => animIn = value; }
        public AniComponent AnimOut { get => animOut; set => animOut = value; }
        public Action<IScreenController> InTransitionFinished { get; set; }
        public Action<IScreenController> OutTransitionFinished { get; set; }
        public Action<IScreenController> CloseRequest { get; set; }
        public Action<IScreenController> ScreenDestroyed { get; set; }
        protected TProps Properties { get => properties; set => properties = value; }
        protected virtual void Awake() => AddListeners();
        protected virtual void AddListeners() { }
        protected virtual void RemoveListeners() { }
        protected virtual void OnPropertiesSet() { }
        protected virtual void WhileHiding() { }
        protected virtual void HierarchyFixOnShow() { }
        protected virtual void OnShown() { }
        protected virtual void OnHidden() { }
        protected virtual void SetProperties(TProps props) => Properties = props;
        public void Show(IScreenProperties props = null) {
            if (props != null) {
                if (!(props is TProps typed)) throw new ArgumentException("Incorrect screen properties: " + ScreenId);
                SetProperties(typed);
            }
            if (State == ScreenState.Visible || State == ScreenState.Showing) return;
            var ticket = ++transition;
            CancelAnimations();
            State = ScreenState.Showing;
            gameObject.SetActive(true);
            HierarchyFixOnShow();
            OnPropertiesSet();
            SetInteraction(false);
            Action complete = () => {
                if (ticket != transition || this == null) return;
                State = ScreenState.Visible;
                SetInteraction(true);
                OnShown();
                InTransitionFinished?.Invoke(this);
            };
            if (animIn) animIn.Animate(transform, complete); else complete();
        }
        public void Hide(bool animate = true) {
            if (State == ScreenState.Hidden || (animate && State == ScreenState.Hiding)) return;
            var ticket = ++transition;
            CancelAnimations();
            State = ScreenState.Hiding;
            SetInteraction(false);
            WhileHiding();
            Action complete = () => {
                if (ticket != transition || this == null) return;
                State = ScreenState.Hidden;
                if (animIn) animIn.ResetToHidden();
                gameObject.SetActive(false);
                OnHidden();
                OutTransitionFinished?.Invoke(this);
            };
            if (animate && animOut) animOut.Animate(transform, complete); else complete();
        }
        private void SetInteraction(bool enabled) {
            var group = GetComponent<CanvasGroup>();
            if (group) group.interactable = enabled;
        }
        private void CancelAnimations() { if (animIn) animIn.Cancel(); if (animOut) animOut.Cancel(); }
        protected virtual void OnDestroy() {
            ++transition;
            CancelAnimations();
            RemoveListeners();
            ScreenDestroyed?.Invoke(this);
            InTransitionFinished = null; OutTransitionFinished = null;
            CloseRequest = null; ScreenDestroyed = null;
        }
    }
}
