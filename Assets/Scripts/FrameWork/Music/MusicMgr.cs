using System.Collections.Generic;
using Base;
using UnityEngine;
using UnityEngine.Events;
using ObjectPool;

/// <summary>
/// 音乐音效管理器
/// </summary>
public class MusicMgr : SingletonBase<MusicMgr> {
    private AudioSource BGM = null;
    private float BGMVolume = 0.5f;

    private List<AudioSource> soundList = new();
    private float soundVolume = 0.5f;
    private bool soundIsPlay = true;

    private MusicMgr() {
        MonoManager.Instance.AddUpdateListener(Update);
    }

    private void Update() {
        if (!soundIsPlay) return;

        for (var i = soundList.Count - 1; i >= 0; i--)
            if (!soundList[i].isPlaying) {
                soundList[i].clip = null;
                PoolManager.Instance.PushObj(soundList[i].gameObject);
                soundList.RemoveAt(i);
            }
    }

    #region BGM

    public void PlayBGM(string name) {
        if (BGM is null) {
            var obj = new GameObject("BGM");
            BGM = obj.AddComponent<AudioSource>();
            Object.DontDestroyOnLoad(obj);
        }

        ResMgr.Instance.LoadAsync<AudioClip>(name, (clip) => {
            BGM.clip = clip;
            BGM.loop = true;
            BGM.volume = BGMVolume;
            BGM.Play();
        });
    }

    public void StopBGM() {
        BGM?.Stop();
    }

    public void PauseBGM() {
        BGM?.Pause();
    }

    public void ResumeBGM() {
        BGM?.Play();
    }

    public void ChangeBGMVolume(float volume) {
        BGMVolume = volume;
        if (BGM is null) return;
        BGM.volume = volume;
    }

    #endregion

    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="name">音效名</param>
    /// <param name="isLoop">是否循环</param>
    /// <param name="isSync">是否异步加载</param>
    /// <param name="callBack">回调函数</param>
    public void PlaySound(string name, bool isLoop = false, bool isSync = false,
        UnityAction<AudioSource> callBack = null) {
        ResMgr.Instance.LoadAsync<AudioClip>(name, (clip) => {
            var source = PoolManager.Instance.GetObj("Perfabs/Sound/SoundObj").GetComponent<AudioSource>();
            source.Stop();
            source.clip = clip;
            source.loop = isLoop;
            source.volume = soundVolume;
            source.Play();
            if (!soundList.Contains(source)) soundList.Add(source);
            callBack?.Invoke(source);
        });
    }

    public void StopSound(AudioSource source) {
        source.Stop();
        if (soundList.Contains(source)) soundList.Remove(source);
        source.clip = null;
        PoolManager.Instance.PushObj(source.gameObject);
    }

    public void ChangeSoundVolume(float volume) {
        soundVolume = volume;
        foreach (var audioSource in soundList) audioSource.volume = volume;
    }

    public void PlayOrPauseSound(bool isPLay) {
        if (isPLay) {
            soundIsPlay = true;
            foreach (var audioSource in soundList)
                audioSource.Play();
        }
        else {
            soundIsPlay = false;
            foreach (var audioSource in soundList)
                audioSource.Pause();
        }
    }

    /// <summary>
    /// 清空音效相关记录，过场景时在清空缓存池前调用！
    /// </summary>
    public void ClearSound() {
        foreach (var audioSource in soundList) {
            audioSource.Stop();
            audioSource.clip = null;
            PoolManager.Instance.PushObj(audioSource.gameObject);
        }

        soundList.Clear();
    }
}