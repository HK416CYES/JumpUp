using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class LuaMain : MonoBehaviour {
    private static LuaMain _instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateRuntimeHost() {
        if (_instance != null) return;
        var host = new GameObject("LuaMain");
        DontDestroyOnLoad(host);
        _instance = host.AddComponent<LuaMain>();
    }

    private void Awake() {
        // A legacy LuaMain component remains on the scene's GameManager object.
        // The runtime host is created before the scene, so destroying this whole
        // GameObject would also destroy GameManager, PlatformCreateManager and AudioManager.
        if (_instance != null && _instance != this) { Destroy(this); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        LuaManager.Instance.Init();
    }
    // Start is called before the first frame update
    private void Start() {
        if (LuaGameBridge.HasDisplaySettings()) {
            var modes = new[] { FullScreenMode.ExclusiveFullScreen, FullScreenMode.FullScreenWindow, FullScreenMode.Windowed };
            var mode = Mathf.Clamp(LuaGameBridge.GetSavedScreenMode(), 0, modes.Length - 1);
            Screen.SetResolution(LuaGameBridge.GetSavedScreenWidth(), LuaGameBridge.GetSavedScreenHeight(), modes[mode]);
        }
        LuaManager.Instance.LoadModule("bootstrap.Bootstrap");
    }

    // Update is called once per frame
    private void Update() {
        if (Input.GetKeyDown(KeyCode.F6)) {
            var succeeded = LuaManager.Instance.ReloadAll(out var message);
            Debug.Log(message);
            GameUIService.ShowToast(message, 2.5f, succeeded ? "Info" : "Error");
        }
        LuaManager.Instance.Tick();
    }

    private void OnDestroy() {
        if (_instance != this) return;
        _instance = null;
        GameUIService.Shutdown();
        LuaManager.Instance.Dispose();
    }
}
