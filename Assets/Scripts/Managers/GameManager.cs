using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; set; }
    public int coins; //玩家收集的金币数量
    public bool isDoubleCoinEnabled = false; // 是否启用双倍金币技能
    [SerializeField]
    private bool resetPlayerPrefs = false; // 是否在编辑器中重置PlayerPrefs
    private void Awake()
    {
        Instance = this;
        coins = 0;
        MyFrameWork.UIManager.Instance.EnsureInitialized(() => {
            if (PlayerPrefs.GetInt("NoticeNoAgain", 0) == 0)
                MyFrameWork.UIManager.Instance.ShowPanel<NoticePanel>(E_UILayer.System);
        });
#if UNITY_EDITOR
        if (resetPlayerPrefs)
        {
            PlayerPrefsReset_Editor();
        }
#endif
    }

    private void Update()
    {
        PauseUpdate();
        MyFrameWork.UIManager.Instance.RefreshGameHud();
    }

    /// <summary>
    /// 暂停菜单
    /// </summary>
    private void PauseUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (MyFrameWork.UIManager.Instance.IsPanelVisible<PausePanel>())
                Btn_ResumeGame();
            else
            {
                Pause(); // 按下Esc键暂停游戏
                MyFrameWork.UIManager.Instance.ShowPanel<PausePanel>(E_UILayer.Top); // 显示暂停面板
            }
        }
    }

    /// <summary>
    /// 游戏暂停方法
    /// </summary>
    public void Pause(bool isAudioPause = true)
    {
        if (isAudioPause)
        {
            AudioManager.Instance.PauseAudioSourceAll();
            AudioManager.Instance.PlayAudioClip(AudioConfig.PauseGame); // 播放暂停音效
        }
        Time.timeScale = 0; // 暂停游戏
    }

    /// <summary>
    /// 游戏恢复方法
    /// </summary>
    public void Resume(bool isAudioUnpause = true)
    {
        if (isAudioUnpause)
        {
            AudioManager.Instance.ContinueAudioSourceAll();
            AudioManager.Instance.PlayAudioClip(AudioConfig.UnpauseGame); // 播放恢复音效
        }
        Time.timeScale = 1; // 恢复游戏
    }

    /// <summary>
    /// 重置存档数据时调用
    /// </summary>
    public void PlayerPrefsReset_Editor()
    {
        PlayerPrefs.DeleteAll(); // 删除所有PlayerPrefs数据
        MyFrameWork.UIManager.Instance.ResetMaxHistoryHeight();
        PlayerPrefs.Save(); // 保存更改
    }

    /// <summary>
    /// 增加/减少金币数量
    /// </summary>
    /// <param name="vaule">增减数量</param>
    public void AddCoin(int vaule = 1)
    {
        coins += vaule; // 增加金币数量
    }

    /// <summary>
    /// 按钮注册事件:重启游戏
    /// </summary>
    public void Btn_RestartGame()
    {
        MyFrameWork.UIManager.Instance.HidePanel<DeadPanel>(true);
        Resume(); // 恢复游戏
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// 按钮注册事件:退出游戏
    /// </summary>
    public void Btn_QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>
    /// 按钮注册事件:恢复游戏
    /// </summary>
    public void Btn_ResumeGame()
    {
        Resume(); // 恢复游戏
        MyFrameWork.UIManager.Instance.HidePanel<PausePanel>(); // 隐藏暂停面板
    }
}
