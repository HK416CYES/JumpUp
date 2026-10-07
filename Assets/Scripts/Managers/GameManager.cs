using UnityEngine;
public class GameManager : LuaBehaviourAdapter
{
    public static GameManager Instance { get; set; }
    public int coins;
    public bool isDoubleCoinEnabled;
    [SerializeField] private bool resetPlayerPrefs;
    public bool ResetPlayerPrefsOnAwake => resetPlayerPrefs;
    private void Awake() { Instance = this; BindLua("gameplay.GameManager"); LuaCall("Awake"); }
    private void Update() => LuaCall("Update");
    public void Pause(bool isAudioPause = true) => LuaCall("Pause", isAudioPause);
    public void Resume(bool isAudioUnpause = true) => LuaCall("Resume", isAudioUnpause);
    public void PlayerPrefsReset_Editor() => LuaCall("PlayerPrefsReset_Editor");
    public void AddCoin(int vaule = 1) => LuaCall("AddCoin", vaule);
    public void Btn_RestartGame() => LuaCall("Btn_RestartGame");
    public void Btn_QuitGame() => LuaCall("Btn_QuitGame");
    public void Btn_ResumeGame() => LuaCall("Btn_ResumeGame");
    protected override void OnDestroy() { if (Instance == this) Instance = null; base.OnDestroy(); }
}
