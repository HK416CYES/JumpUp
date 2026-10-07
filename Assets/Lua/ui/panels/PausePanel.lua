local Panel=Class('PausePanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:ShowMe() end
function Panel:HideMe() end
function Panel:ClickBtn(name)
    local screen=self.cs:GetComponent(typeof(CS.ScreenManager))
    local game=GameBridge.Game()
    if name=='Resume_Btn' and game then game:Btn_ResumeGame()
    elseif name=='Quit_Btn' and game then game:Btn_QuitGame()
    elseif name=='Btn_Apply' and screen then screen:Btn_Apply()
    elseif name=='Btn_Reset' and screen then screen:Btn_Reset() end
end
return Panel
