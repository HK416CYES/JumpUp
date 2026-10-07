using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using RuntimeDiagnosticsToolkit;

/// <summary>Small non-generic surface used by Lua for framework services that expose generic C# APIs.</summary>
public static class LuaGameBridge
{
    private const string NoticeNoAgainKey = "NoticeNoAgain";
    private const string ScreenWidthKey = "ScreenWidth";
    private const string ScreenHeightKey = "ScreenHeight";
    private const string ScreenModeKey = "ScreenMode";

    public static void ShowNotice() => MyFrameWork.UIManager.Instance.ShowPanel<NoticePanel>(E_UILayer.System);
    public static void HideNotice() => MyFrameWork.UIManager.Instance.HidePanel<NoticePanel>();
    public static void EnsureUiThenShowNotice() => MyFrameWork.UIManager.Instance.EnsureInitialized(() => {
        var suppress = GetNoticeNoAgain();
        RuntimeDiagnostics.Log("Persistence", "Notice startup decision: suppress=" + suppress);
        if (!suppress) ShowNotice();
    });
    public static void ShowPause() => MyFrameWork.UIManager.Instance.ShowPanel<PausePanel>(E_UILayer.Top);
    public static void ShowDead() => MyFrameWork.UIManager.Instance.ShowPanel<DeadPanel>(E_UILayer.Top);
    public static void HidePause() => MyFrameWork.UIManager.Instance.HidePanel<PausePanel>();
    public static void HideDead() => MyFrameWork.UIManager.Instance.HidePanel<DeadPanel>(true);
    public static void HideShop() => MyFrameWork.UIManager.Instance.HideShop();
    public static bool IsPauseVisible() => MyFrameWork.UIManager.Instance.IsPanelVisible<PausePanel>();
    public static void PrepareGameplayRestart() {
        MyFrameWork.UIManager.Instance.ResetCurrentRunHeight();
        ObjectPool.PoolManager.Instance.ClearGameObjectPoolsForSceneRestart();
        RuntimeDiagnostics.Log("Restart", "Cleared runtime object pools and reset current-round HUD height.");
    }
    public static void RestartScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    public static void Quit() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public static GameObject LoadPrefab(string path) => GameResourceManager.Instance.Load<GameObject>(path);
    public static AudioClip LoadAudio(string path) => GameResourceManager.Instance.Load<AudioClip>(path);
    public static GameObject GetPooled(GameObject prefab, string poolName, Vector3 position, Quaternion rotation) =>
        prefab == null ? null : ObjectPool.PoolManager.Instance.GetObj(prefab, poolName, position, rotation);
    public static bool PushPooled(GameObject gameObject, string poolName) =>
        gameObject != null && !string.IsNullOrEmpty(poolName) && ObjectPool.PoolManager.Instance.PushObj(gameObject, poolName);
    /// <summary>Restores the original platform-chain invariant: only active platforms are kept and they are ordered bottom to top.</summary>
    public static void NormalizeActivePlatforms(PlatformCreateManager manager) {
        if (manager == null) return;
        manager.platformsActive.RemoveAll(platform => platform == null || !platform.gameObject.activeInHierarchy);
        manager.platformsActive.Sort((left, right) => left.transform.position.y.CompareTo(right.transform.position.y));
    }
    public static void SetDropdownOptions(TMP_Dropdown dropdown, string[] options) {
        if (dropdown == null) return;
        dropdown.ClearOptions();
        dropdown.AddOptions(new List<string>(options));
        dropdown.RefreshShownValue();
    }
    public static bool GetNoticeNoAgain() => PlayerPrefs.GetInt(NoticeNoAgainKey, 0) == 1;
    public static void SaveNoticeNoAgain(bool suppress) {
        PlayerPrefs.SetInt(NoticeNoAgainKey, suppress ? 1 : 0);
        PlayerPrefs.Save();
        RuntimeDiagnostics.Log("Persistence", "Saved NoticeNoAgain=" + (suppress ? 1 : 0));
    }
    public static bool HasDisplaySettings() =>
        PlayerPrefs.HasKey(ScreenWidthKey) && PlayerPrefs.HasKey(ScreenHeightKey) && PlayerPrefs.HasKey(ScreenModeKey);
    public static int GetSavedScreenWidth() => PlayerPrefs.GetInt(ScreenWidthKey);
    public static int GetSavedScreenHeight() => PlayerPrefs.GetInt(ScreenHeightKey);
    public static int GetSavedScreenMode() => PlayerPrefs.GetInt(ScreenModeKey);
    public static void SaveDisplaySettings(int width, int height, int mode) {
        PlayerPrefs.SetInt(ScreenWidthKey, width);
        PlayerPrefs.SetInt(ScreenHeightKey, height);
        PlayerPrefs.SetInt(ScreenModeKey, mode);
        PlayerPrefs.Save();
        RuntimeDiagnostics.Log("Persistence", $"Saved display settings: {width}x{height}, mode={mode}");
    }
    public static void ClearDisplaySettings() {
        PlayerPrefs.DeleteKey(ScreenWidthKey);
        PlayerPrefs.DeleteKey(ScreenHeightKey);
        PlayerPrefs.DeleteKey(ScreenModeKey);
        PlayerPrefs.Save();
        RuntimeDiagnostics.Log("Persistence", "Cleared display settings.");
    }
    public static void ClearAllPersistentData() {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        MyFrameWork.UIManager.Instance.ResetMaxHistoryHeight();
        RuntimeDiagnostics.Log("Persistence", "Cleared all PlayerPrefs data.");
    }
    // XLua cannot infer C# generic method arguments from Lua's typeof(T) value.
    public static Toggle GetToggle(BasePanel panel, string controlName) =>
        panel == null ? null : panel.GetControl<Toggle>(controlName);
    public static bool IsGroundAt(Transform first, Transform second) {
        var layer = LayerMask.GetMask("Ground");
        return Physics2D.OverlapCircle(first.position, .2f, layer) != null ||
               Physics2D.OverlapCircle(second.position, .2f, layer) != null;
    }
    // Some scene controllers are hosted below disabled roots. Their Awake methods still
    // establish the C# singleton, but FindFirstObjectByType's default excludes them.
    // Always prefer that established reference and include inactive objects as a fallback.
    public static PlatformCreateManager PlatformManager() => PlatformCreateManager.Instance ?? Object.FindFirstObjectByType<PlatformCreateManager>(FindObjectsInactive.Include);
    public static PlayerController Player() => PlayerController.Instance ?? Object.FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
    public static GameManager Game() => GameManager.Instance ?? Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
    public static DieTrigger DeathTrigger() => DieTrigger.Instance ?? Object.FindFirstObjectByType<DieTrigger>(FindObjectsInactive.Include);
    public static AudioManager Audio() => AudioManager.Instance ?? Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
    /// <summary>
    /// Original Platform.Update behavior: moving a platform out of the lower play area
    /// moves the death line to that platform's height while preserving the line's X.
    /// Kept in C# so it also works when the player is moved from the Scene view.
    /// </summary>
    public static void SyncDeathTriggerToPlatform(Platform platform) {
        if (platform == null) return;
        var trigger = DeathTrigger();
        if (trigger == null) {
            TraceWarning("Death", "Platform recycled without DieTrigger: " + platform.name);
            return;
        }

        var triggerPosition = trigger.transform.position;
        trigger.transform.position = new Vector2(triggerPosition.x, platform.transform.position.y);
        RuntimeDiagnostics.Log("Death", $"Synced to recycled platform={platform.name}, platformY={platform.transform.position.y:F2}, triggerY={trigger.transform.position.y:F2}");
    }
    public static void PlaySound(string path) { var audio = Audio(); if (audio != null) audio.PlayAudioClip(path); else TraceWarning("Audio", "missing AudioManager path=" + path); }
    public static void PauseAudio(bool pause) { var audio = Audio(); if (audio == null) return; if (pause) audio.PauseAudioSourceAll(); else audio.ContinueAudioSourceAll(); }
    public static void RefreshGameHud() => MyFrameWork.UIManager.Instance.RefreshGameHud();
    public static void ResetMaxHistoryHeight() => MyFrameWork.UIManager.Instance.ResetMaxHistoryHeight();
    public static void SetFogAlpha(float alpha) => MyFrameWork.UIManager.Instance.SetFogAlpha(alpha);
    public static void Trace(string category, string message) => RuntimeDiagnostics.LogThrottled("Lua." + category + "." + message, 1f, "Lua/" + category, message);
    public static void TraceWarning(string category, string message) => RuntimeDiagnostics.LogWarning("Lua/" + category, message);
    public static void TraceFrame(string category, string message) => RuntimeDiagnostics.LogThrottled("LuaFrame." + category, 1f, "Lua/" + category, message);
}
