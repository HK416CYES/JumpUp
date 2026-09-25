using System;
using System.Collections.Generic;
using Base;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

public enum E_UILayer {
    /// <summary> 底层 </summary>
    Bottom,

    /// <summary> 中层 </summary>
    Mid,

    /// <summary> 高层 </summary>
    Top,

    /// <summary> 系统层 </summary>
    System
}

namespace MyFrameWork {
    /// <summary>
    /// 管理所有UI面板的管理器，面板类名要和面板预制体名一致
    /// </summary>
    public class UIManager : SingletonBase<UIManager> {
        private abstract class PanelInfoBase { }

        private class PanelInfo<T> : PanelInfoBase where T : BasePanel {
            public T Panel;
            public UnityAction<T> Callback;
            public bool IsHide = false;

            public PanelInfo(UnityAction<T> callback) {
                Callback += callback;
            }
        }

        private Camera _uiCamera;
        private Canvas _uiCanvas;
        private EventSystem _eventSystem;

        private Transform _bottomLayer, _midLayer, _topLayer, _systemLayer;
        private Dictionary<string, PanelInfoBase> _panelDic = new();

        private UIManager() {
            _uiCamera = Object.Instantiate(ResMgr.Instance.Load<GameObject>("UI/UICamera")).GetComponent<Camera>();
            Object.DontDestroyOnLoad(_uiCamera);
            Camera.main.GetUniversalAdditionalCameraData().cameraStack.Add(_uiCamera);

            _uiCanvas = Object.Instantiate(ResMgr.Instance.Load<GameObject>("UI/Canvas")).GetComponent<Canvas>();
            _uiCanvas.worldCamera = _uiCamera;
            Object.DontDestroyOnLoad(_uiCanvas);

            _bottomLayer = _uiCanvas.transform.Find("Bottom");
            _midLayer = _uiCanvas.transform.Find("Mid");
            _topLayer = _uiCanvas.transform.Find("Top");
            _systemLayer = _uiCanvas.transform.Find("System");

            _eventSystem = Object.Instantiate(ResMgr.Instance.Load<GameObject>("UI/EventSystem"))
                .GetComponent<EventSystem>();
            Object.DontDestroyOnLoad(_eventSystem);
        }

        /// <summary>
        /// 获取对应层级的父对象
        /// </summary>
        /// <param name="layer">层级枚举</param>
        public Transform GetLayerFather(E_UILayer layer) {
            return layer switch {
                E_UILayer.Bottom => _bottomLayer,
                E_UILayer.Mid => _midLayer,
                E_UILayer.Top => _topLayer,
                E_UILayer.System => _systemLayer,
                _ => throw new ArgumentOutOfRangeException(nameof(layer), layer, null)
            };
        }

        /// <summary>
        /// 显示面板
        /// </summary>
        /// <param name="layer">面板层级</param>
        /// <param name="callback">回调</param>
        /// <param name="isSync">是否异步</param>
        /// <typeparam name="T">面板类型</typeparam>
        public void ShowPanel<T>(E_UILayer layer = E_UILayer.Mid, UnityAction<T> callback = null, bool isSync = false)
            where T : BasePanel {
            var panelName = typeof(T).Name;
            if (_panelDic.ContainsKey(panelName)) {
                if (_panelDic[panelName] is PanelInfo<T> panelInfo) {
                    if (panelInfo.Panel is null) {
                        panelInfo.IsHide = false;
                        panelInfo.Callback += callback;
                    }
                    else {
                        if (!panelInfo.Panel.gameObject.activeSelf) panelInfo.Panel.gameObject.SetActive(true);
                        panelInfo.Panel.ShowMe();
                        callback?.Invoke(panelInfo.Panel);
                    }
                }

                return;
            }

            _panelDic.Add(panelName, new PanelInfo<T>(callback));

            ABResMgr.Instance.LoadResAsync<GameObject>("ui", panelName, (res) => {
                var panelInfo = _panelDic[panelName] as PanelInfo<T>;
                if (panelInfo is null || panelInfo.IsHide) {
                    _panelDic.Remove(panelName);
                    return;
                }

                var father = GetLayerFather(layer) ?? _midLayer;
                var panelObj = Object.Instantiate(res, father, false);
                var panel = panelObj.GetComponent<T>();
                panelInfo.Panel = panel;
                panel.ShowMe();
                panelInfo.Callback?.Invoke(panel);
                panelInfo.Callback = null;
            }, isSync);
        }

        /// <summary>
        /// 隐藏面板
        /// </summary>
        /// <typeparam name="T">面板类型</typeparam>
        public void HidePanel<T>(bool isDestory = false) where T : BasePanel {
            var panelName = typeof(T).Name;
            if (!_panelDic.ContainsKey(panelName)) return;
            if (_panelDic[panelName] is not PanelInfo<T> panelInfo) return;
            if (panelInfo.Panel is null) {
                panelInfo.IsHide = true;
                panelInfo.Callback = null;
            }
            else {
                panelInfo.Panel.HideMe();

                if (isDestory) {
                    Object.Destroy(panelInfo.Panel.gameObject);
                    _panelDic.Remove(panelName);
                }
                else {
                    panelInfo.Panel.gameObject.SetActive(false);
                }
            }
        }

        public void GetPanel<T>(UnityAction<T> callBack) where T : BasePanel {
            var panelName = typeof(T).Name;
            if (!_panelDic.TryGetValue(panelName, out var value)) return;
            if (value is not PanelInfo<T> panelInfo) return;

            if (panelInfo.Panel is null)
                panelInfo.Callback += callBack;
            else if (!panelInfo.IsHide)
                callBack?.Invoke(panelInfo.Panel);
        }

        /// <summary>
        /// 为控件添加自定义UI事件
        /// </summary>
        /// <param name="control">控件</param>
        /// <param name="type">事件类型</param>
        /// <param name="callback">响应回调</param>
        public static void AddCustomEventListener(UIBehaviour control, EventTriggerType type,
            UnityAction<BaseEventData> callback) {
            var trigger = control.gameObject.GetComponent<EventTrigger>();
            if (trigger is null) trigger = control.gameObject.AddComponent<EventTrigger>();

            var entry = new EventTrigger.Entry {
                eventID = type
            };
            entry.callback.AddListener(callback);
            trigger.triggers.Add(entry);
        }
    }
}