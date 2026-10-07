local GameManager = Class('GameManager')
function GameManager:ctor(cs) self.cs = cs end
function GameManager:Awake()
    self.cs.coins = 0
    GameBridge.EnsureUiThenShowNotice()
    GameBridge.Trace('Game', 'Awake coins=0')
end
function GameManager:Update()
    if Input.GetKeyDown(KeyCode.Escape) then
        if GameBridge.IsPauseVisible() then self:Btn_ResumeGame()
        else self:Pause(true); GameBridge.ShowPause() end
    end
    GameBridge.RefreshGameHud()
    local player=GameBridge.Player()
    GameBridge.TraceFrame('Hud', 'coins='..self.cs.coins..' player='..tostring(player ~= nil)..(player and ' y='..player.transform.position.y or ''))
end
function GameManager:Pause(audio) if audio then GameBridge.PauseAudio(true); GameBridge.PlaySound(CS.AudioConfig.PauseGame) end; Time.timeScale = 0 end
function GameManager:Resume(audio) if audio then GameBridge.PauseAudio(false); GameBridge.PlaySound(CS.AudioConfig.UnpauseGame) end; Time.timeScale = 1 end
function GameManager:PlayerPrefsReset_Editor() GameBridge.ClearAllPersistentData() end
function GameManager:AddCoin(value) self.cs.coins = self.cs.coins + value; GameBridge.Trace('Coin', 'AddCoin value='..value..' total='..self.cs.coins) end
function GameManager:Btn_RestartGame()
    GameBridge.HideDead()
    GameBridge.PrepareGameplayRestart()
    self:Resume(true)
    GameBridge.RestartScene()
end
function GameManager:Btn_QuitGame() GameBridge.Quit() end
function GameManager:Btn_ResumeGame() self:Resume(true); GameBridge.HidePause() end
function GameManager:ExportState() return { coins = self.cs.coins, doubleCoin = self.cs.isDoubleCoinEnabled, scale = Time.timeScale } end
function GameManager:AfterReload(s) self.cs.coins=s.coins or 0; self.cs.isDoubleCoinEnabled=s.doubleCoin or false; Time.timeScale=s.scale or 1 end
return GameManager
