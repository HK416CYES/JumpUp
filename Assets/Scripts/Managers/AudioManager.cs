using UnityEngine;
public class AudioManager : LuaBehaviourAdapter
{
    public static AudioManager Instance { get; private set; }
    public AudioSource soundAudiosource;
    public AudioSource BGMAudioSource;
    public AudioClip getCoin;
    private void Awake() { Instance = this; BindLua("gameplay.AudioManager"); LuaCall("Awake"); }
    private void Start() => LuaCall("Start");
    public void PauseAudioSourceAll() => LuaCall("PauseAudioSourceAll");
    public void ContinueAudioSourceAll() => LuaCall("ContinueAudioSourceAll");
    public void PlayAudioClip(string path, Vector3 position) => LuaCall("PlayAudioClipAt", path, position);
    public void PlayAudioClip(string path, AudioSource source) => LuaCall("PlayAudioClipOn", path, source);
    public void PlayAudioClip(string path) => LuaCall("PlayAudioClip", path);
    public void PlayBGM(string path) => LuaCall("PlayBGM", path);
    protected override void OnDestroy() { if (Instance == this) Instance = null; base.OnDestroy(); }
}
