local Panel=Class('DeadPanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:ShowMe() end
function Panel:HideMe() end
function Panel:ClickBtn(name)
    local game=GameBridge.Game()
    if not game then return end
    if name=='Restart_Btn' then game:Btn_RestartGame() elseif name=='Quit_Btn' then game:Btn_QuitGame() end
end
return Panel
