using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioSource soundAudiosource;
    public AudioSource BGMAudioSource;
    public AudioClip getCoin;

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
        AudioClip ac = Resources.Load<AudioClip>(path);
        AudioSource.PlayClipAtPoint(ac, playPosition);
    }
    public void PlayAudioClip(string path, AudioSource audioSource)
    {
        AudioClip ac = Resources.Load<AudioClip>(path);
        audioSource.PlayOneShot(ac);
    }
    public void PlayAudioClip(string path)
    {
        AudioClip ac = Resources.Load<AudioClip>(path);
        soundAudiosource.PlayOneShot(ac);
    }

    /// <summary>
    /// 播放BGM
    /// </summary>
    /// <param name="path"></param>
    public void PlayBGM(string path)
    {
        AudioClip ac = Resources.Load<AudioClip>(path);
        BGMAudioSource.clip = ac;
        BGMAudioSource.Play();
    }
}
