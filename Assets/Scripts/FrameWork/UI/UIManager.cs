using System;
using System.Collections.Generic;
using Base;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using RuntimeDiagnosticsToolkit;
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
        private TextMeshProUGUI _heightText;
        private TextMeshProUGUI _maxHistoryHeightText;
        private TextMeshProUGUI _coinsText;
        private Image _fog;
        private float _idleHeight;
        private float _maxHeight;
        private float _maxHistoryHeight;
        private bool _hasHeightBaseline;
        private bool _historyHeightNoticed;

        private Transform _bottomLayer, _midLayer, _topLayer, _systemLayer;
        private Dictionary<string, PanelInfoBase> _panelDic = new();
        private readonly List<UnityAction> _initializeCallbacks = new();
        private bool _isInitializing;
        private bool _isInitialized;

        private UIManager() { }

        /// <summary>
        /// 从 ui 包创建唯一的 UI 根节点。编辑器非 AB 调试模式会直接读取 ArtRes。
        /// </summary>
        public void EnsureInitialized(UnityAction callback = null) {
            if (_isInitialized) {
                callback?.Invoke();
                return;
            }

            if (callback != null) _initializeCallbacks.Add(callback);
            if (_isInitializing) return;
            _isInitializing = true;

            GameObject cameraPrefab = null;
            GameObject canvasPrefab = null;
            GameObject eventSystemPrefab = null;
            var pendingCount = 3;

            void CompleteOne() {
                pendingCount--;
                if (pendingCount > 0) return;

                if (cameraPrefab == null || canvasPrefab == null || eventSystemPrefab == null) {
                    Debug.LogError("UI 根节点加载失败，请检查 ui 包及 ArtRes/ui 资源。");
                    _isInitializing = false;
                    _initializeCallbacks.Clear();
                    return;
                }

                _uiCamera = Object.Instantiate(cameraPrefab).GetComponent<Camera>();
                Object.DontDestroyOnLoad(_uiCamera.gameObject);
                _uiCamera.enabled = false;

                _uiCanvas = Object.Instantiate(canvasPrefab).GetComponent<Canvas>();
                if (_uiCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    _uiCanvas.worldCamera = _uiCamera;
                Object.DontDestroyOnLoad(_uiCanvas.gameObject);
                _bottomLayer = _uiCanvas.transform.Find("Bottom");
                _midLayer = _uiCanvas.transform.Find("Mid");
                _topLayer = _uiCanvas.transform.Find("Top");
                _systemLayer = _uiCanvas.transform.Find("System");
                BindCanvasControls();

                _eventSystem = Object.Instantiate(eventSystemPrefab).GetComponent<EventSystem>();
                Object.DontDestroyOnLoad(_eventSystem.gameObject);

                _isInitialized = true;
                _isInitializing = false;
                var callbacks = _initializeCallbacks.ToArray();
                _initializeCallbacks.Clear();
                foreach (var readyCallback in callbacks) readyCallback?.Invoke();
            }

            GameResourceManager.Instance.LoadAsync<GameObject>("Assets/ArtRes/ui/UICamera.prefab", res => {
                cameraPrefab = res;
                CompleteOne();
            });
            GameResourceManager.Instance.LoadAsync<GameObject>("Assets/ArtRes/ui/Canvas.prefab", res => {
                canvasPrefab = res;
                CompleteOne();
            });
            GameResourceManager.Instance.LoadAsync<GameObject>("Assets/ArtRes/ui/EventSystem.prefab", res => {
                eventSystemPrefab = res;
                CompleteOne();
            });
        }

        private void BindCanvasControls() {
            foreach (var text in _uiCanvas.GetComponentsInChildren<TextMeshProUGUI>(true)) {
                switch (text.name) {
                    case "HeightVaule_Text": _heightText = text; break;
                    case "MaxHeightVaule_Text": _maxHistoryHeightText = text; break;
                    case "CoinsVaule_Text": _coinsText = text; break;
                }
            }

            foreach (var image in _uiCanvas.GetComponentsInChildren<Image>(true))
                if (image.name == "Fog") {
                    _fog = image;
                    break;
                }

            foreach (var button in _uiCanvas.GetComponentsInChildren<Button>(true))
                if (button.name == "ShopShow_Btn") {
                    button.onClick.AddListener(ShowShop);
                    break;
                }

            RuntimeDiagnostics.Log("HUD", $"Canvas bound: height={_heightText != null}, maxHeight={_maxHistoryHeightText != null}, coins={_coinsText != null}, fog={_fog != null}");
        }

        public void RefreshGameHud() {
            if (!_isInitialized) {
                RuntimeDiagnostics.LogThrottled("HUD.NotInitialized", 1f, "HUD", "Refresh skipped: UI root has not initialized.");
                return;
            }

            if (_coinsText != null && GameManager.Instance != null)
                _coinsText.text = GameManager.Instance.coins.ToString();

            RuntimeDiagnostics.LogThrottled(
                "HUD.State", 1f, "HUD",
                $"coins={(GameManager.Instance != null ? GameManager.Instance.coins : -1)}, coinText={_coinsText != null}, player={PlayerController.Instance != null}, heightText={_heightText != null}, maxText={_maxHistoryHeightText != null}");

            var player = PlayerController.Instance;
            if (player == null || _heightText == null || _maxHistoryHeightText == null) {
                RuntimeDiagnostics.LogThrottled("HUD.MissingReference", 1f, "HUD", "Refresh skipped: Player or HUD text binding is missing.");
                return;
            }

            if (!_hasHeightBaseline) {
                _idleHeight = player.transform.position.y;
                _maxHistoryHeight = PlayerPrefs.GetFloat("MaxHistoryHeight", 0f);
                _heightText.text = _maxHeight.ToString("F0");
                _maxHistoryHeightText.text = _maxHistoryHeight.ToString("F0");
                _historyHeightNoticed = _maxHistoryHeight < 0.1f;
                _hasHeightBaseline = true;
                RuntimeDiagnostics.Log("HUD", $"Height baseline={_idleHeight:F2}, savedMax={_maxHistoryHeight:F2}");
            }

            var playerHeight = player.transform.position.y - _idleHeight;
            if (playerHeight > _maxHeight) {
                _maxHeight = playerHeight;
                _heightText.text = _maxHeight.ToString("F0");
                RuntimeDiagnostics.Log("HUD", $"Current height updated={_maxHeight:F2}, playerY={player.transform.position.y:F2}");
            }

            if (playerHeight <= _maxHistoryHeight) return;

            _maxHistoryHeight = playerHeight;
            _maxHistoryHeightText.text = _maxHistoryHeight.ToString("F0");
            RuntimeDiagnostics.Log("HUD", $"Historical height updated={_maxHistoryHeight:F2}");
            PlayerPrefs.SetFloat("MaxHistoryHeight", _maxHistoryHeight);
            PlayerPrefs.Save();
            if (_historyHeightNoticed) return;

            ToastNotification.Show("你已打破历史记录，继续加油吧！", 2.5f, "Info");
            _historyHeightNoticed = true;
        }

        public void ResetMaxHistoryHeight() {
            _maxHistoryHeight = 0f;
            _historyHeightNoticed = true;
            if (_maxHistoryHeightText != null) _maxHistoryHeightText.text = "0";
        }

        /// <summary>Resets only the current round's height; persistent history is intentionally retained.</summary>
        public void ResetCurrentRunHeight() {
            _idleHeight = 0f;
            _maxHeight = 0f;
            _hasHeightBaseline = false;
            _historyHeightNoticed = false;
            if (_heightText != null) _heightText.text = "0";
            RuntimeDiagnostics.Log("HUD", "Current round height reset; a new baseline will be captured after scene load.");
        }

        public void SetFogAlpha(float alpha) {
            if (_fog == null) return;
            _fog.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
        }

        public void ShowShop() {
            if (GameManager.Instance == null) return;
            GameManager.Instance.Pause(false);
            AudioManager.Instance.PlayAudioClip(AudioConfig.OpenShop);
            ShowPanel<ShopPanel>(E_UILayer.Top);
        }

        public void HideShop() {
            if (GameManager.Instance == null) return;
            GameManager.Instance.Resume(false);
            AudioManager.Instance.PlayAudioClip(AudioConfig.CloseShop);
            HidePanel<ShopPanel>();
        }

        /// <summary>
        /// 获取对应层级的父对象
        /// </summary>
        /// <param name="layer">层级枚举</param>
        public Transform GetLayerFather(E_UILayer layer) {
            if (!_isInitialized) return null;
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
            if (!_isInitialized) {
                EnsureInitialized(() => ShowPanel(layer, callback, isSync));
                return;
            }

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

            GameResourceManager.Instance.LoadAsync<GameObject>($"Assets/ArtRes/ui/{panelName}.prefab", (res) => {
                var panelInfo = _panelDic[panelName] as PanelInfo<T>;
                if (panelInfo is null || panelInfo.IsHide) {
                    _panelDic.Remove(panelName);
                    return;
                }

                var father = GetLayerFather(layer) ?? _midLayer;
                var panelObj = Object.Instantiate(res, father, false);
                panelObj.SetActive(true);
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

        public bool IsPanelVisible<T>() where T : BasePanel {
            var panelName = typeof(T).Name;
            return _panelDic.TryGetValue(panelName, out var value)
                   && value is PanelInfo<T> panelInfo
                   && panelInfo.Panel != null
                   && panelInfo.Panel.gameObject.activeInHierarchy;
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
