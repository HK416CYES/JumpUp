using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
namespace UIFramework.Window {
    public class WindowParaLayer : MonoBehaviour {
        [SerializeField] private GameObject darkenBgObject;
        private Tween fade;
        private bool visible;
        public void AddScreen(Transform screen) => screen.SetParent(transform, false);
        public void DarkenBG() { SetDarken(true); darkenBgObject.transform.SetAsLastSibling(); }
        public void RefreshDarken() => SetDarken(false);
        public void SetDarken(bool show) {
            if (visible == show) return;
            visible = show; fade?.Kill();
            var group = darkenBgObject.GetComponent<CanvasGroup>();
            darkenBgObject.SetActive(true); group.blocksRaycasts = true;
            if (show) fade = group.DOFade(1f, .15f).SetUpdate(true);
            else fade = group.DOFade(0f, .12f).SetUpdate(true).OnComplete(() => {
                if (!visible) darkenBgObject.SetActive(false);
            });
        }
        private void OnDestroy() => fade?.Kill();
    }
}
