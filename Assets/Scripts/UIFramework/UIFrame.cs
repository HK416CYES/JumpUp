using System;
using UIFramework.Core;
using System.Collections.Generic;
using UIFramework.Panel;
using UIFramework.Window;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace UIFramework {
    /// <summary>
    /// 所有的对外接口封装在此，相当于UIManager
    /// </summary>
    public class UIFrame : MonoBehaviour {
        [SerializeField] [Tooltip("如果需要手动初始化该UI框架，则将此置为false")]
        private bool initializeOnAwake = true;

        private PanelUILayer panelLayer;
        private WindowUILayer windowLayer;

        private Canvas mainCanvas;
        private GraphicRaycaster graphicRaycaster;
        private Camera boundCamera;
        private bool inputBlocked;
        private readonly Dictionary<string, GameObject> lazy = new();
        private readonly LinkedList<(IScreenController screen, double time)> hidden = new();
        private readonly Dictionary<string, LinkedListNode<(IScreenController screen, double time)>> nodes = new();
        private readonly List<IScreenController> pending = new();
        private int capacity;
        private float grace;
        public event Action<IScreenController> InstanceCreated;
        public event Action<IScreenController> InstanceRemoving;

        internal void ConfigureCache(int count, float seconds) {
            capacity = Mathf.Max(0, count);
            grace = Mathf.Max(0, seconds);
        }

        internal void RegisterLazy(GameObject prefab) {
            lazy.Add(prefab.name, prefab);
        }

        private void Forget(string id) {
            if (nodes.TryGetValue(id, out var node)) {
                hidden.Remove(node);
                nodes.Remove(id);
            }
        }

        private void Consider(IScreenController screen) {
            if (!lazy.ContainsKey(screen.ScreenId)) return;
            pending.Remove(screen);
            pending.Add(screen);
        }

        private bool CanCache(IScreenController screen) {
            return GetScreen(screen.ScreenId) == screen &&
                   screen.State == ScreenState.Hidden && !windowLayer.IsReserved(screen);
        }

        private void LateUpdate() {
            foreach (var screen in pending) {
                if (!CanCache(screen)) continue;
                Forget(screen.ScreenId);
                nodes.Add(screen.ScreenId, hidden.AddLast((screen, Time.unscaledTimeAsDouble)));
            }

            pending.Clear();
            if (hidden.Count <= capacity) return;
            var oldest = hidden.First.Value;
            if (Time.unscaledTimeAsDouble - oldest.time < grace) return;
            Forget(oldest.screen.ScreenId);
            if (CanCache(oldest.screen)) RemoveInstance(oldest.screen);
        }

        private void RemoveInstance(IScreenController screen) {
            var id = screen.ScreenId;
            screen.OutTransitionFinished -= Consider;
            InstanceRemoving?.Invoke(screen);
            if (screen is IWindowController window) windowLayer.UnregisterScreen(id, window);
            else panelLayer.UnregisterScreen(id, (IPanelController)screen);
            Destroy(((Component)screen).gameObject);
        }

        private void Acquire(string id) {
            if (!lazy.TryGetValue(id, out var prefab)) return;
            Forget(id);
            if (GetScreen(id) != null) return;
            var clone = Instantiate(prefab, transform);
            var screen = clone.GetComponent<IScreenController>();
            try {
                RegisterScreen(id, screen, clone.transform);
                InstanceCreated?.Invoke(screen);
                screen.OutTransitionFinished += Consider;
            }
            catch (Exception error) {
                if (GetScreen(id) == screen) RemoveInstance(screen);
                else Destroy(clone);
                throw new InvalidOperationException("Failed to initialize screen " + id, error);
            }
        }

        public bool CameraReady { get; private set; }
        public bool IsBoundToMainCamera => boundCamera != null && boundCamera == Camera.main;
        public bool IsTransitioning => windowLayer != null && windowLayer.IsTransitioning;
        public string CurrentWindowId => windowLayer?.CurrentWindow?.ScreenId;

        public IScreenController GetScreen(string id) {
            return (IScreenController)windowLayer.GetScreen(id) ?? panelLayer.GetScreen(id);
        }

        /// <summary>
        /// 主Canvas
        /// </summary>
        public Canvas MainCanvas {
            get {
                if (!mainCanvas) mainCanvas = GetComponentInChildren<Canvas>(true);
                return mainCanvas;
            }
        }

        /// <summary> 主Canvas的相机 </summary>
        public Camera UICamera => MainCanvas.worldCamera;

        private void Awake() {
            if (initializeOnAwake) Initialize();
        }

        /// <summary>
        /// 初始化
        /// </summary>
        public virtual void Initialize() {
            if (panelLayer == null) {
                panelLayer = gameObject.GetComponentInChildren<PanelUILayer>(true);
                if (panelLayer == null) Debug.LogError("[UI Frame] UI Frame lacks Panel Layer!");
                else panelLayer.Initialize();
            }

            if (windowLayer == null) {
                windowLayer = gameObject.GetComponentInChildren<WindowUILayer>(true);
                if (windowLayer == null) {
                    Debug.LogError("[UI Frame] UI Frame lacks Window Layer!");
                }
                else {
                    windowLayer.Initialize();
                    windowLayer.RequestScreenBlock += OnRequestScreenBlock;
                    windowLayer.RequestScreenUnblock += OnRequestScreenUnblock;
                    windowLayer.RequestDiscarded += Consider;
                }
            }

            graphicRaycaster = MainCanvas.GetComponent<GraphicRaycaster>();
            if (panelLayer == null || windowLayer == null || graphicRaycaster == null)
                throw new InvalidOperationException("UIFrame missing required layers or raycaster");
            TryBindCamera();
        }

        private void Update() {
            if (!CameraReady || boundCamera != Camera.main) TryBindCamera();
        }

        public bool TryBindCamera() {
            var main = Camera.main;
            if (boundCamera != main) {
                if (boundCamera != null && boundCamera.TryGetComponent<UniversalAdditionalCameraData>(out var oldData))
                    oldData.cameraStack?.Remove(UICamera);
                boundCamera = null;
            }

            CameraReady = false;
            if (MainCanvas.renderMode != RenderMode.ScreenSpaceCamera || UICamera == null)
                throw new InvalidOperationException("UIFrame requires Screen Space Camera and a serialized UI camera");
            if (main != null) {
                var baseData = main.GetUniversalAdditionalCameraData();
                var uiData = UICamera.GetUniversalAdditionalCameraData();
                if (baseData.renderType != CameraRenderType.Base || uiData.renderType != CameraRenderType.Overlay || baseData.cameraStack == null)
                    throw new InvalidOperationException("Invalid URP Base/Overlay camera configuration");
                uiData.SetRenderer(-1);
                main.cullingMask &= ~(1 << LayerMask.NameToLayer("UI"));
                var stack = baseData.cameraStack;
                stack.RemoveAll(camera => camera == null || camera == UICamera);
                stack.Add(UICamera);
                boundCamera = main;
                CameraReady = true;
            }

            if (graphicRaycaster != null) graphicRaycaster.enabled = CameraReady && !inputBlocked;
            return CameraReady;
        }

        private void OnDestroy() {
            if (boundCamera != null && boundCamera.TryGetComponent<UniversalAdditionalCameraData>(out var data))
                data.cameraStack?.Remove(UICamera);
            if (windowLayer != null) {
                windowLayer.RequestScreenBlock -= OnRequestScreenBlock;
                windowLayer.RequestScreenUnblock -= OnRequestScreenUnblock;
                windowLayer.RequestDiscarded -= Consider;
            }
        }

        /// <summary>
        /// 通过id显示面板
        /// </summary>
        public void ShowPanel(string screenId) {
            Acquire(screenId);
            panelLayer.ShowScreenById(screenId);
        }

        /// <summary>
        /// 通过id显示面板（带属性）
        /// </summary>
        public void ShowPanel<T>(string screenId, T properties) where T : IPanelProperties {
            Acquire(screenId);
            panelLayer.ShowScreenById(screenId, properties);
        }

        /// <summary>
        /// 通过id隐藏面板
        /// </summary>
        public void HidePanel(string screenId) {
            if (panelLayer.IsScreenRegistered(screenId)) panelLayer.HideScreenById(screenId);
        }

        /// <summary>
        /// 通过id显示窗口
        /// </summary>
        public void OpenWindow(string screenId) {
            Acquire(screenId);
            windowLayer.ShowScreenById(screenId);
        }

        /// <summary>
        /// 通过id显示窗口（带属性）
        /// </summary>
        public void OpenWindow<T>(string screenId, T properties) where T : IWindowProperties {
            Acquire(screenId);
            windowLayer.ShowScreenById(screenId, properties);
        }

        /// <summary>
        /// 通过id隐藏窗口
        /// </summary>
        public void CloseWindow(string screenId) {
            if (windowLayer.IsScreenRegistered(screenId)) windowLayer.HideScreenById(screenId);
        }

        /// <summary>
        /// 关闭当前窗口
        /// </summary>
        public void CloseCurrentWindow() {
            if (windowLayer.CurrentWindow != null) CloseWindow(windowLayer.CurrentWindow.ScreenId);
        }

        /// <summary>
        /// 二次包装方法，给ID即显示，搜到什么算什么
        /// </summary>
        /// <param name="screenId"></param>
        public void ShowScreen(string screenId) {
            Acquire(screenId);
            if (IsScreenRegistered(screenId, out var type)) {
                if (type == typeof(IWindowController)) OpenWindow(screenId);
                else if (type == typeof(IPanelController)) ShowPanel(screenId);
            }
            else {
                Debug.LogError($"Tried to open Screen id {screenId} but it's not registered as Window or Panel!");
            }
        }

        /// <summary>
        /// 注册界面，不注册显示不出来
        /// </summary>
        public void RegisterScreen(string screenId, IScreenController controller, Transform screenTransform) {
            if (IsScreenRegistered(screenId)) throw new InvalidOperationException("Duplicate screen ID: " + screenId);
            switch (controller) {
                case IWindowController window: {
                    windowLayer.RegisterScreen(screenId, window);
                    if (screenTransform != null) windowLayer.ReparentScreen(controller, screenTransform);
                    break;
                }
                case IPanelController panel: {
                    panelLayer.RegisterScreen(screenId, panel);
                    if (screenTransform != null) panelLayer.ReparentScreen(controller, screenTransform);
                    break;
                }
            }
        }

        /// <summary>
        /// 注册面板，不注册显示不出来
        /// </summary>
        public void RegisterPanel<TPanel>(string screenId, TPanel controller) where TPanel : IPanelController {
            panelLayer.RegisterScreen(screenId, controller);
        }

        /// <summary>
        /// 注销面板
        /// </summary>
        public void UnregisterPanel<TPanel>(string screenId, TPanel controller) where TPanel : IPanelController {
            panelLayer.UnregisterScreen(screenId, controller);
        }

        /// <summary>
        /// 注册窗口，不注册显示不出来
        /// </summary>
        public void RegisterWindow<TWindow>(string screenId, TWindow controller) where TWindow : IWindowController {
            windowLayer.RegisterScreen(screenId, controller);
        }

        /// <summary>
        /// 注销窗口
        /// </summary>
        public void UnregisterWindow<TWindow>(string screenId, TWindow controller) where TWindow : IWindowController {
            windowLayer.UnregisterScreen(screenId, controller);
        }

        /// <summary>
        /// 根据面板Id检测该面板是否开启中
        /// </summary>
        public bool IsPanelOpen(string panelId) {
            return panelLayer.IsPanelVisible(panelId);
        }

        /// <summary>
        /// 隐藏所有界面
        /// </summary>
        /// <param name="animate"></param>
        public void HideAll(bool animate = true) {
            CloseAllWindows(animate);
            HideAllPanels(animate);
        }

        /// <summary>
        /// 隐藏所有面板层界面
        /// </summary>
        /// <param name="animate"></param>
        public void HideAllPanels(bool animate = true) {
            panelLayer.HideAll(animate);
        }

        /// <summary>
        /// 隐藏所有窗口层界面
        /// </summary>
        /// <param name="animate"></param>
        public void CloseAllWindows(bool animate = true) {
            windowLayer.HideAll(animate);
        }

        /// <summary>
        /// 检测界面是否已注册
        /// </summary>
        public bool IsScreenRegistered(string screenId) {
            return windowLayer.IsScreenRegistered(screenId) || panelLayer.IsScreenRegistered(screenId);
        }

        /// <summary>
        /// 检测界面是否已注册
        /// </summary>
        /// <param name="type">界面类型，是面板还是窗口</param>
        public bool IsScreenRegistered(string screenId, out Type type) {
            if (windowLayer.IsScreenRegistered(screenId)) {
                type = typeof(IWindowController);
                return true;
            }

            if (panelLayer.IsScreenRegistered(screenId)) {
                type = typeof(IPanelController);
                return true;
            }

            type = null;
            return false;
        }

        private void OnRequestScreenBlock() {
            inputBlocked = true;
            if (graphicRaycaster != null) graphicRaycaster.enabled = false;
        }

        private void OnRequestScreenUnblock() {
            inputBlocked = false;
            if (graphicRaycaster != null) graphicRaycaster.enabled = CameraReady;
        }
    }
}