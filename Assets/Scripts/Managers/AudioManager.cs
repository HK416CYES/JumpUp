using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioSource soundAudiosource;
    public AudioSource BGMAudioSource;
    public AudioClip getCoin;
    private readonly Dictionary<string, AudioClip> _clips = new();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PlayBGM(AudioConfig.BGM);// 播放背景音乐
    }

    /// <summary>
    /// 停止所有音频播放
    /// </summary>
    public void PauseAudioSourceAll()
    {
        soundAudiosource.Pause();
        BGMAudioSource.Pause();
    }
    /// <summary>
    /// 继续播放所有音频
    /// </summary>
    public void ContinueAudioSourceAll()
    {
        soundAudiosource.UnPause();
        BGMAudioSource.UnPause();
    }

    public void PlayAudioClip(string path, Vector3 playPosition)
    {
        LoadClip(path, ac => AudioSource.PlayClipAtPoint(ac, playPosition));
    }
    public void PlayAudioClip(string path, AudioSource audioSource)
    {
        LoadClip(path, ac => audioSource.PlayOneShot(ac));
    }
    public void PlayAudioClip(string path)
    {
        LoadClip(path, ac => soundAudiosource.PlayOneShot(ac));
    }

    /// <summary>
    /// 播放BGM
    /// </summary>
    /// <param name="path"></param>
    public void PlayBGM(string path)
    {
        LoadClip(path, ac => {
            BGMAudioSource.clip = ac;
            BGMAudioSource.Play();
        });
    }

    private void LoadClip(string assetPath, System.Action<AudioClip> callback)
    {
        if (_clips.TryGetValue(assetPath, out var clip) && clip != null)
        {
            callback?.Invoke(clip);
            return;
        }

        GameResourceManager.Instance.LoadAsync<AudioClip>(assetPath, loadedClip => {
            if (loadedClip == null) return;
            _clips[assetPath] = loadedClip;
            callback?.Invoke(loadedClip);
        });
    }
}
