local ScreenManager=Class('ScreenManager')
function ScreenManager:ctor(cs) self.cs=cs; self.modes={Unity.FullScreenMode.ExclusiveFullScreen,Unity.FullScreenMode.FullScreenWindow,Unity.FullScreenMode.Windowed} end
function ScreenManager:Awake()
    if not self.cs.resolutionDropdown or not self.cs.screenModeDropdown then
        local dropdowns=self.cs:GetComponentsInChildren(typeof(TMP.TMP_Dropdown),true)
        for i=0,dropdowns.Length-1 do if dropdowns[i].name=='Resolution_Dropdown' then self.cs.resolutionDropdown=dropdowns[i] elseif dropdowns[i].name=='ScreenMode_Dropdown' then self.cs.screenModeDropdown=dropdowns[i] end end
    end
end
function ScreenManager:Start() self:InitializeOptions(); self:LoadPlayerSettings() end
function ScreenManager:InitializeOptions()
    GameBridge.SetDropdownOptions(self.cs.screenModeDropdown, {'全屏（重启）','窗口全屏','窗口模式'})
    self.resolutions=Screen.resolutions
    local options={}
    for i=0,self.resolutions.Length-1 do table.insert(options,self.resolutions[i].width..'×'..self.resolutions[i].height) end
    GameBridge.SetDropdownOptions(self.cs.resolutionDropdown, options)
end
function ScreenManager:Btn_Apply()
    local res=self.resolutions[self.cs.resolutionDropdown.value]; local mode=self.modes[self.cs.screenModeDropdown.value+1]
    Screen.SetResolution(res.width,res.height,mode); PlayerPrefs.SetInt('ScreenWidth',res.width); PlayerPrefs.SetInt('ScreenHeight',res.height); PlayerPrefs.SetInt('ScreenMode',self.cs.screenModeDropdown.value); PlayerPrefs.Save()
end
function ScreenManager:Btn_Reset() PlayerPrefs.DeleteKey('ScreenWidth'); PlayerPrefs.DeleteKey('ScreenHeight'); PlayerPrefs.DeleteKey('ScreenMode'); self:InitializeOptions() end
function ScreenManager:DropDown_ScreenModeChange()
    local full=self.cs.screenModeDropdown.value==1
    if self.cs.BlackMask then self.cs.BlackMask:SetActive(full) end
    self.cs.resolutionDropdown.enabled=not full
end
function ScreenManager:LoadPlayerSettings()
    if PlayerPrefs.HasKey('ScreenWidth') and PlayerPrefs.HasKey('ScreenHeight') and PlayerPrefs.HasKey('ScreenMode') then Screen.SetResolution(PlayerPrefs.GetInt('ScreenWidth'),PlayerPrefs.GetInt('ScreenHeight'),self.modes[PlayerPrefs.GetInt('ScreenMode')+1]) end
end
return ScreenManager
