using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    [Header("UI 绑定")]
    public TMP_Dropdown resolutionDropdown;  // 分辨率下拉菜单
    public TMP_Dropdown screenModeDropdown; // 屏幕模式下拉菜单
    public GameObject BlackMask; // 黑色遮罩，窗口全屏时挡住分辨率下拉菜单

    
    private Resolution[] _supportedResolutions; // 可用的的分辨率列表
    private readonly FullScreenMode[] _supportedScreenModes = new FullScreenMode[]{
        FullScreenMode.ExclusiveFullScreen,
        FullScreenMode.FullScreenWindow,
        FullScreenMode.Windowed
    };//可用的屏幕模式列表

    private void Awake()
    {
        if (resolutionDropdown == null || screenModeDropdown == null)
        {
            foreach (var dropdown in GetComponentsInChildren<TMP_Dropdown>(true))
            {
                if (dropdown.name == "Resolution_Dropdown") resolutionDropdown = dropdown;
                else if (dropdown.name == "ScreenMode_Dropdown") screenModeDropdown = dropdown;
            }
        }

        if (BlackMask == null)
        {
            foreach (var childTransform in GetComponentsInChildren<Transform>(true))
                if (childTransform.name == "BlackMask")
                {
                    BlackMask = childTransform.gameObject;
                    break;
                }
        }
    }

    void Start()
    {
        // 初始化设备支持的屏幕设置
        InitializeOptions();
        // 加载玩家保存的设置
        LoadPlayerSettings();
    }

    /// <summary>
    /// 获取并填充分辨率与屏幕模式选项
    /// </summary>
    private void InitializeOptions()
    {
        #region 屏幕模式选项生成
        screenModeDropdown.options.Clear();// 清除屏幕模式现有选项
        List<string> screenMode_Options = new List<string>
        {
            "全屏（重启）",
            "窗口全屏",
            "窗口模式"
        };// 屏幕模式选项列表
        screenModeDropdown.AddOptions(screenMode_Options);
        FullScreenMode currentScreenMode = Screen.fullScreenMode; // 获取当前屏幕模式
        foreach (var mode in _supportedScreenModes)
        {
            if (mode == currentScreenMode)
            {
                screenModeDropdown.value = (int)mode; // 设置当前屏幕模式索引
            }
        }
        screenModeDropdown.RefreshShownValue();
        #endregion

        #region 分辨率选项生成
        resolutionDropdown.options.Clear();// 清除分辨率现有选项
        _supportedResolutions = Screen.resolutions;// 获取设备支持的所有分辨率
        List<string> resolution_Options = new List<string>();//分辨率选项列表
        int currentIndex = 0;

        // 遍历所有分辨率并生成分辨率选项与当前分辨率的索引
        for (int i = 0; i < _supportedResolutions.Length; i++)
        {
            string option = $"{_supportedResolutions[i].width}×{_supportedResolutions[i].height}";
            if (resolution_Options.Count != 0)//options不为空
            {
                if (resolution_Options[resolution_Options.Count - 1] == option)
                {
                    continue; // 如果当前分辨率与上一个选项相同，则跳过
                }
            }
            resolution_Options.Add(option);
            
            // 标记当前分辨率
            if (_supportedResolutions[i].width == Screen.currentResolution.width &&
                _supportedResolutions[i].height == Screen.currentResolution.height)
            {
                currentIndex = i;
            }
        }

        resolutionDropdown.AddOptions(resolution_Options);
        resolutionDropdown.value = currentIndex;
        resolutionDropdown.RefreshShownValue();// 刷新下拉菜单显示
        #endregion
    }

    /// <summary>
    /// 按钮点击事件：应用分辨率设置
    /// </summary>
    public void Btn_Apply()
    {
        int selectedResIndex = resolutionDropdown.value;
        Resolution res = _supportedResolutions[selectedResIndex];
        int selectedModeIndex = screenModeDropdown.value;
        FullScreenMode mode = _supportedScreenModes[selectedModeIndex];

        // 窗口全屏模式强制使用桌面分辨率
        if (mode == FullScreenMode.FullScreenWindow)
        {
            res = Screen.currentResolution; // 忽略用户设置，直接使用桌面分辨率
        }

        if (mode == FullScreenMode.ExclusiveFullScreen)
        {
            // 保存设置
            SavePlayerSettings(Screen.width, Screen.height, selectedModeIndex);
            GameManager.Instance.Btn_QuitGame();
            return;
        }

        // 关键API调用
        Screen.SetResolution(res.width, res.height, mode);

        // 保存设置
        SavePlayerSettings(Screen.width, Screen.height, selectedModeIndex);
    }

    public void Btn_Reset()
    {
        PlayerPrefs.SetInt("ScreenWidth", Screen.currentResolution.width);
        PlayerPrefs.SetInt("ScreenHeight", Screen.currentResolution.height);
        PlayerPrefs.SetInt("ScreenMode", 1); // 重置为窗口模式
        PlayerPrefs.Save();
        InitializeOptions();
        LoadPlayerSettings();
    }

    /// <summary>
    /// 屏幕模式下拉菜单变更事件
    /// </summary>
    public void DropDown_ScreenModeChange()
    {
        if (screenModeDropdown.value == 1)//设置为窗口全屏时
        {
            BlackMask.SetActive(true); // 显示黑色遮罩，挡住分辨率下拉菜单
            resolutionDropdown.enabled = false; // 禁用分辨率下拉菜单
        }
        else
        {
            BlackMask.SetActive(false);
            resolutionDropdown.enabled = true;
        }
    }

    // 保存设置到PlayerPrefs
    private void SavePlayerSettings(int width, int height, int selectedModeIndex)
    {
        PlayerPrefs.SetInt("ScreenWidth", width);
        PlayerPrefs.SetInt("ScreenHeight", height);
        PlayerPrefs.SetInt("ScreenMode", selectedModeIndex);
        PlayerPrefs.Save();
    }

    // 加载玩家设置
    private void LoadPlayerSettings()
    {
        // 检查是否存在保存的设置
        if (!PlayerPrefs.HasKey("ScreenWidth")) return;
        if (!PlayerPrefs.HasKey("ScreenHeight")) return;
        if (!PlayerPrefs.HasKey("ScreenMode")) return;

        int width = PlayerPrefs.GetInt("ScreenWidth");
        int height = PlayerPrefs.GetInt("ScreenHeight");
        int screenModeIndex = PlayerPrefs.GetInt("ScreenMode");

        // 应用设置
        Screen.SetResolution(width, height, _supportedScreenModes[screenModeIndex]);
        screenModeDropdown.value = screenModeIndex;
    }
}
