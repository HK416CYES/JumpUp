local Panel=Class('PausePanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:ClickBtn(action)
    local screen=self.cs:GetComponent(typeof(CS.ScreenManager))
    local game=GameBridge.Game()
    if action=='Resume_Btn' and game then game:Btn_ResumeGame()
    elseif action=='Quit_Btn' and game then game:Btn_QuitGame()
    elseif action=='Btn_Apply' and screen then screen:Btn_Apply()
    elseif action=='Btn_Reset' and screen then screen:Btn_Reset() end
end
function Panel:ExportState() return {} end
function Panel:AfterReload(s) end
return Panel
