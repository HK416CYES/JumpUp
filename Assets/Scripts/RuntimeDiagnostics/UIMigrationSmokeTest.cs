#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UIFramework.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;

/// <summary>Opt-in local Player test. No server; restores the single Lua file it probes before exit.</summary>
public sealed class UIMigrationSmokeTest : MonoBehaviour {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install() {
        if (!Environment.GetCommandLineArgs().Contains("--ui-smoke-test")) return;
        UnityEngine.Object.FindFirstObjectByType<LuaMain>().gameObject.AddComponent<UIMigrationSmokeTest>();
    }
    private static void Check(bool condition, string message) {
        if (!condition) throw new InvalidOperationException(message);
    }
    private async void Start() {
        Application.runInBackground = true;
        string path = null, original = null;
        var result = 1;
        try {
            for (int i=0; i<100 && !GameUIService.Ready; i++) await Task.Delay(200);
            Check(GameUIService.Ready, "UI startup failed (check persistent Lua overrides and AB manifest)");
            var frame = GameUIService.Frame;
            Check(frame.MainCanvas.renderMode == RenderMode.ScreenSpaceCamera, "Wrong Canvas mode");
            Check(UnityEngine.Object.FindObjectsByType<UIFramework.UIFrame>(FindObjectsSortMode.None).Length == 1, "Duplicate UI root");
            Check(UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length == 1, "Duplicate EventSystem");
            Check(UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Count(c => c.name == "UICamera") == 1, "Duplicate UI camera");
            Check(Camera.main.GetUniversalAdditionalCameraData().cameraStack.Last() == frame.UICamera, "UI camera not last");
            Time.timeScale=0; frame.CloseAllWindows(false);
            frame.OpenWindow(GameUIService.Pause);
            await Task.Delay(700);
            Check(frame.GetScreen(GameUIService.Pause).State == ScreenState.Visible, "Paused entrance failed");
            frame.CloseWindow(GameUIService.Pause);
            await Task.Delay(400);
            Check(frame.GetScreen(GameUIService.Pause).State == ScreenState.Hidden, "Paused exit failed");
            GameUIService.ShowToast("Windows 中文提示验证",.25f,"Info");
            await Task.Delay(800);
            Check(frame.GetScreen(GameUIService.Toast).State == ScreenState.Hidden, "Paused Toast failed");
            path=Path.Combine(Application.persistentDataPath,"Lua","ui","panels","ToastPanel.lua");
            original=File.ReadAllText(path);
            Check(original.Contains("self.cs:SetMessage(text,icon)"), "Existing persistent Lua override predates UI migration");
            var probe=original.Replace("self.cs:SetMessage(text,icon)", "self.cs:SetMessage(text..' [PlayerHotReloadProbe]',icon)");
            File.WriteAllText(path,probe);
            Check(LuaManager.Instance.ReloadAll(out var updated), updated);
            GameUIService.ShowToast("Windows 覆盖验证",1,"Info");
            var toast=(ToastPanel)frame.GetScreen(GameUIService.Toast);
            Check(toast.message.text.EndsWith("[PlayerHotReloadProbe]"), "Persistent Lua override not applied");
            File.WriteAllText(path,original);
            Check(LuaManager.Instance.ReloadAll(out var restored),restored);
            GameUIService.ShowToast("Windows 正式逻辑验证",1,"Info");
            Check(toast.message.text=="Windows 正式逻辑验证","Restored Lua not applied");
            Debug.Log("[UI_SMOKE_PASS] ScreenSpaceCamera, AB startup, unique root/camera/events, paused animations/Toast, persistent Lua file override and reload/restoration");
            result=0;
        } catch (Exception exception) {
            Debug.LogError("[UI_SMOKE_FAIL] "+exception);
        } finally {
            if (path != null && original != null) File.WriteAllText(path,original);
            Application.Quit(result);
        }
    }
}
#endif
