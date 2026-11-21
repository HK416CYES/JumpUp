local ScreenManager=Class('ScreenManager')
function ScreenManager:ctor(cs) self.cs=cs; self.modes={Unity.FullScreenMode.ExclusiveFullScreen,Unity.FullScreenMode.FullScreenWindow,Unity.FullScreenMode.Windowed} end
function ScreenManager:Awake()
    assert(self.cs.resolutionDropdown and self.cs.screenModeDropdown, 'Missing serialized screen dropdowns')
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
    Screen.SetResolution(res.width,res.height,mode); GameBridge.SaveDisplaySettings(res.width,res.height,self.cs.screenModeDropdown.value)
end
function ScreenManager:Btn_Reset() GameBridge.ClearDisplaySettings(); self:InitializeOptions() end
function ScreenManager:DropDown_ScreenModeChange()
    local full=self.cs.screenModeDropdown.value==1
    if self.cs.BlackMask then self.cs.BlackMask:SetActive(full) end
    self.cs.resolutionDropdown.enabled=not full
end
function ScreenManager:LoadPlayerSettings()
    if GameBridge.HasDisplaySettings() then Screen.SetResolution(GameBridge.GetSavedScreenWidth(),GameBridge.GetSavedScreenHeight(),self.modes[GameBridge.GetSavedScreenMode()+1]) end
end
function ScreenManager:ExportState() return {} end
function ScreenManager:AfterReload(s) self.resolutions=Screen.resolutions end
return ScreenManager
