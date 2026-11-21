using System;
using DG.Tweening;
using UnityEngine;

namespace UIFramework.ViewAnimation {
    public sealed class GameScreenAnimation : AniComponent {
        public RectTransform content;
        public CanvasGroup group;
        public bool isOut;
        public float duration = .18f;
        public Vector2 offset;
        public float scale = 1f;
        public Ease ease = Ease.OutCubic;
        private Vector2 position;
        private Vector3 originalScale;
        private Sequence sequence;
        private bool first = true;
        private void Awake() {
            position = content.anchoredPosition;
            originalScale = content.localScale;
        }
        public override void Animate(Transform target, Action complete) {
            Cancel();
            if (!isOut && (first || group.alpha <= .001f)) {
                content.anchoredPosition = position + offset;
                content.localScale = originalScale * scale;
                group.alpha = 0;
            }
            first = false;
            sequence = DOTween.Sequence().SetUpdate(true);
            sequence.Join(group.DOFade(isOut ? 0 : 1, duration));
            sequence.Join(content.DOAnchorPos(position + (isOut ? offset : Vector2.zero), duration).SetEase(ease));
            sequence.Join(content.DOScale(originalScale * (isOut ? scale : 1), duration).SetEase(ease));
            sequence.OnComplete(() => {
                if (isOut) { content.anchoredPosition = position; content.localScale = originalScale; }
                complete?.Invoke();
            });
        }
        public override void Cancel() { sequence?.Kill(); sequence = null; }
        public override void ResetToHidden() {
            content.anchoredPosition = position;
            content.localScale = originalScale;
            group.alpha = 0;
        }
        private void OnDestroy() => Cancel();
    }
}
