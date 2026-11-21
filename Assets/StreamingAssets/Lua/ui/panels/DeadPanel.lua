local Panel=Class('DeadPanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:ClickBtn(action)
    local game=GameBridge.Game()
    if not game then return end
    if action=='Restart_Btn' then game:Btn_RestartGame()
    elseif action=='Quit_Btn' then game:Btn_QuitGame() end
end
function Panel:ExportState() return {} end
function Panel:AfterReload(s) end
return Panel
