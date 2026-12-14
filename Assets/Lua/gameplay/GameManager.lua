local GameManager = Class('GameManager')
function GameManager:ctor(cs) self.cs = cs end
function GameManager:Awake()
    -- This table belongs to the round, independently of the shop view's lifetime.
    JumpUpPurchasedSkills = {}
    self.cs.coins = 0
    GameBridge.EnsureUiThenShowNotice()
    GameBridge.Trace('Game', 'Awake coins=0')
end
function GameManager:Update()
    if Input.GetKeyDown(KeyCode.Escape) then
        local current=GameUI.CurrentWindowId
        if not GameUI.Ready or GameUI.IsTransitioning then return end
        if current==GameUI.Pause then self:Btn_ResumeGame()
        elseif current==GameUI.Shop then
            GameUI.CloseWindow(GameUI.Shop,function()
                if GameUI.CurrentWindowId~=nil then return end
                self:Resume(false); GameBridge.PlaySound(CS.AudioConfig.CloseShop)
            end)
        elseif current==nil then
            GameBridge.ShowPause()
            if GameUI.CurrentWindowId == GameUI.Pause then self:Pause(true) end
        end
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
    if self.restarting then return end
    self.restarting=true
    GameUI.CloseWindow(GameUI.Dead,function()
        GameBridge.PrepareGameplayRestart()
        self:Resume(true)
        GameBridge.RestartScene()
    end)
end
function GameManager:Btn_QuitGame() GameBridge.Quit() end
function GameManager:Btn_ResumeGame()
    GameUI.CloseWindow(GameUI.Pause,function()
        if GameUI.CurrentWindowId==nil then self:Resume(true) end
    end)
end
function GameManager:ExportState() return { coins = self.cs.coins, doubleCoin = self.cs.isDoubleCoinEnabled, scale = Time.timeScale, restarting=self.restarting } end
function GameManager:AfterReload(s) self.cs.coins=s.coins or 0; self.cs.isDoubleCoinEnabled=s.doubleCoin or false; Time.timeScale=s.scale or 1; self.restarting=s.restarting end
return GameManager
