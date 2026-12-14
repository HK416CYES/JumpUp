local ScreenManager=Class('ScreenManager')
function ScreenManager:ctor(cs) self.cs=cs; self.modes={Unity.FullScreenMode.ExclusiveFullScreen,Unity.FullScreenMode.FullScreenWindow,Unity.FullScreenMode.Windowed} end
function ScreenManager:Awake()
    assert(self.cs.resolutionDropdown and self.cs.screenModeDropdown, 'Missing serialized screen dropdowns')
end
function ScreenManager:Start()
    self:InitializeOptions()
    if JumpUpDisplayDraft then
        self.cs.screenModeDropdown:SetValueWithoutNotify(JumpUpDisplayDraft.mode)
        for i=0,self.resolutions.Length-1 do
            local res=self.resolutions[i]
            if res.width==JumpUpDisplayDraft.width and res.height==JumpUpDisplayDraft.height then
                self.cs.resolutionDropdown:SetValueWithoutNotify(i)
                break
            end
        end
        self:DropDown_ScreenModeChange()
    end
end
function ScreenManager:RememberDraft()
    if not self.resolutions then return end
    local index=self.cs.resolutionDropdown.value
    local res=index<self.resolutions.Length and self.resolutions[index]
    JumpUpDisplayDraft={mode=self.cs.screenModeDropdown.value,width=res and res.width,height=res and res.height}
end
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
function ScreenManager:ExportState() return {} end
function ScreenManager:AfterReload(s) self.resolutions=Screen.resolutions end
return ScreenManager
