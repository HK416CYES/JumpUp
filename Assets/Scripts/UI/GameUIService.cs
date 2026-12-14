using System;
using System.Collections.Generic;
using Base;
using RuntimeDiagnosticsToolkit;
using UIFramework;
using UIFramework.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public static class GameUIService {
    public const string Hud = "GameHudPanel", Shop = "ShopPanel", Pause = "PausePanel";
    public const string Notice = "NoticePanel", Dead = "DeadPanel", Toast = "ToastPanel";
    private static readonly List<UnityAction> waiting = new();
    private static readonly Dictionary<IScreenController, Action<IScreenController>> closeCallbacks = new();
    private static bool loading;
    private static int sceneHandle;
    public static UIFrame Frame { get; private set; }
    public static bool Ready => Frame != null && Frame.CameraReady && Frame.IsBoundToMainCamera;
    public static string CurrentWindowId => Frame?.CurrentWindowId;
    public static bool IsTransitioning => Frame != null && Frame.IsTransitioning;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() {
        SceneManager.sceneLoaded -= SceneLoaded;
        Frame = null; loading = false; sceneHandle = -1; waiting.Clear(); closeCallbacks.Clear();
    }
    public static void EnsureInitialized(UnityAction callback = null) {
        if (Ready) { callback?.Invoke(); return; }
        if (callback != null) waiting.Add(callback);
        if (loading) return;
        loading = true;
        if (Frame != null) {
            MonoManager.Instance.AddUpdateListener(CompleteInitialization);
            return;
        }
        try {
            GameResourceManager.Instance.LoadAsync<UISetting>("Assets/ArtRes/ui/GameUISetting.asset", setting => {
                try {
                    if (!setting) throw new InvalidOperationException("Missing GameUISetting");
                    Frame = setting.CreateUIInstance();
                    Frame.InstanceCreated += InitializeScreen;
                    Frame.InstanceRemoving += ReleaseScreen;
                    sceneHandle = SceneManager.GetActiveScene().handle;
                    UnityEngine.Object.DontDestroyOnLoad(Frame.gameObject);
                    EnsureSingleEventSystem();
                    foreach (var adapter in Frame.GetComponentsInChildren<LuaWindowAdapter>(true)) adapter.InitializeLua();
                    foreach (var adapter in Frame.GetComponentsInChildren<LuaPanelControllerAdapter>(true)) adapter.InitializeLua();
                    SceneManager.sceneLoaded -= SceneLoaded;
                    SceneManager.sceneLoaded += SceneLoaded;
                    MonoManager.Instance.AddUpdateListener(CompleteInitialization);
                    CompleteInitialization();
                } catch (Exception exception) { InitializationFailed(exception); }
            });
        } catch (Exception exception) { InitializationFailed(exception); }
    }
    private static void CompleteInitialization() {
        try {
            if (Frame == null || !Frame.TryBindCamera()) return;
            MonoManager.Instance.RemoveUpdateListener(CompleteInitialization);
            loading = false;
            Frame.ShowPanel(Hud);
            var callbacks = waiting.ToArray(); waiting.Clear();
            RuntimeDiagnostics.Log("UI", "Initialized six screens and bound UI camera.");
            foreach (var callback in callbacks) callback?.Invoke();
        } catch (Exception exception) { InitializationFailed(exception); }
    }
    private static void InitializeScreen(IScreenController screen) {
        if (screen is LuaWindowAdapter window) window.InitializeLua();
        else if (screen is LuaPanelControllerAdapter panel) panel.InitializeLua();
    }
    private static void ReleaseScreen(IScreenController screen) {
        if (screen is LuaWindowAdapter window) window.ReleaseLua();
        else if (screen is LuaPanelControllerAdapter panel) panel.ReleaseLua();
    }
    private static void InitializationFailed(Exception exception) {
        MonoManager.Instance.RemoveUpdateListener(CompleteInitialization);
        if (Frame != null) UnityEngine.Object.Destroy(Frame.gameObject);
        Frame = null; loading = false; waiting.Clear();
        RuntimeDiagnostics.LogException("UI/Initialize", exception);
        Debug.LogException(exception);
    }
    private static void SceneLoaded(Scene scene, LoadSceneMode mode) {
        if (Frame == null) return;
        if (sceneHandle != scene.handle) { CancelCloseCallbacks(); Frame.CloseAllWindows(false); }
        sceneHandle = scene.handle;
        Frame.TryBindCamera();
        EnsureSingleEventSystem();
        CallHud("BeginRound");
        (Frame.GetScreen(Shop) as LuaWindowAdapter)?.Call("BeginRound");
    }
    public static ScreenState GetScreenState(string id) => Frame?.GetScreen(id)?.State ?? ScreenState.Hidden;
    public static void ShowPanel(string id) => EnsureInitialized(() => Frame.ShowPanel(id));
    public static void HidePanel(string id) { if (Ready) Frame.HidePanel(id); }
    public static void OpenWindow(string id) => EnsureInitialized(() => Frame.OpenWindow(id));
    public static void CloseWindow(string id, UnityAction completed = null) {
        var screen = Frame?.GetScreen(id);
        if (screen == null || screen.State == ScreenState.Hidden) { completed?.Invoke(); return; }
        if (screen.State == ScreenState.Hiding) return;
        Action<IScreenController> handler = null;
        handler = value => { screen.OutTransitionFinished -= handler; closeCallbacks.Remove(screen); completed?.Invoke(); };
        closeCallbacks[screen] = handler;
        screen.OutTransitionFinished += handler;
        Frame.CloseWindow(id);
    }
    public static void ShowDead() {
        EnsureInitialized(() => { CancelCloseCallbacks(); Frame.CloseAllWindows(false); Frame.OpenWindow(Dead); });
    }
    private static void CancelCloseCallbacks() {
        foreach (var pair in closeCallbacks) pair.Key.OutTransitionFinished -= pair.Value;
        closeCallbacks.Clear();
    }
    internal static void Shutdown() {
        SceneManager.sceneLoaded -= SceneLoaded;
        CancelCloseCallbacks();
        waiting.Clear(); loading = false;
        var mono = UnityEngine.Object.FindFirstObjectByType<MonoManager>();
        if (mono != null) mono.RemoveUpdateListener(CompleteInitialization);
        if (Frame != null) {
            foreach (var adapter in Frame.GetComponentsInChildren<LuaWindowAdapter>(true)) adapter.ReleaseLua();
            foreach (var adapter in Frame.GetComponentsInChildren<LuaPanelControllerAdapter>(true)) adapter.ReleaseLua();
        }
        Frame = null;
    }
    private static void EnsureSingleEventSystem() {
        var own = Frame.GetComponentInChildren<UnityEngine.EventSystems.EventSystem>(true);
        foreach (var other in UnityEngine.Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsSortMode.None))
            if (other != own) other.gameObject.SetActive(false);
        if (own != null) own.gameObject.SetActive(true);
    }
    public static void CallHud(string method) => (Frame?.GetScreen(Hud) as GameHudPanel)?.Call(method);
    public static void SetFogAlpha(float alpha) {
        var hud = Frame?.GetScreen(Hud) as GameHudPanel;
        if (hud != null) hud.Call("SetFogAlpha", alpha);
    }
    public static void HandleHudAction(string action) => (Frame?.GetScreen(Hud) as GameHudPanel)?.Call("ClickBtn", action);
    public static void RefreshShop() => (Frame?.GetScreen(Shop) as ShopPanel)?.Call("OnShow");
    public static void ShowToast(string message, float seconds = 2.5f, string icon = "Info") {
        EnsureInitialized(() => {
            var toast = (ToastPanel)Frame.GetScreen(Toast);
            toast.Call("Present", message, seconds, icon);
            Frame.ShowPanel(Toast);
        });
    }
}
