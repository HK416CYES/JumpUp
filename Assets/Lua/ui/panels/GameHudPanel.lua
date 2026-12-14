local Panel=Class('GameHudPanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:Awake()
    assert(self.cs.heightText and self.cs.historyText and self.cs.coinsText and self.cs.fog, 'HUD missing serialized controls')
    self:BeginRound()
end
function Panel:BeginRound()
    self:ResetCurrentRunHeight()
    self.history=PlayerPrefs.GetFloat('MaxHistoryHeight',0)
    self.cs.historyText.text=string.format('%.0f',self.history)
end
function Panel:ResetCurrentRunHeight()
    self.baseline=nil; self.height=0; self.noticed=false
    self.cs.heightText.text='0'
end
function Panel:ResetMaxHistoryHeight()
    self.history=0; self.noticed=true
    self.cs.historyText.text='0'
end
function Panel:Refresh()
    local game=GameBridge.Game()
    if game then self.cs.coinsText.text=tostring(game.coins) end
    local player=GameBridge.Player()
    if not player then return end
    if self.baseline==nil then
        self.baseline=player.transform.position.y
        self.noticed=self.history<0.1
        GameBridge.Trace('HUD','baseline='..self.baseline..' savedMax='..self.history)
    end
    local height=math.max(0,player.transform.position.y-self.baseline)
    if height>self.height then self.height=height; self.cs.heightText.text=string.format('%.0f',height) end
    if height>self.history then
        self.history=height
        self.cs.historyText.text=string.format('%.0f',height)
        PlayerPrefs.SetFloat('MaxHistoryHeight',height); PlayerPrefs.Save()
        if not self.noticed then
            self.noticed=true
            GameUI.ShowToast('你已打破历史记录，继续加油吧！',2.5,'Info')
        end
    end
end
function Panel:SetFogAlpha(alpha) self.cs.fog.color=CS.UnityEngine.Color(1,1,1,Mathf.Clamp01(alpha)) end
function Panel:ClickBtn(action)
    if action~='Shop' or GameUI.IsTransitioning or GameUI.CurrentWindowId~=nil then return end
    local game=GameBridge.Game()
    if game then
        GameUI.OpenWindow(GameUI.Shop)
        if GameUI.CurrentWindowId == GameUI.Shop then
            game:Pause(false)
            GameBridge.PlaySound(CS.AudioConfig.OpenShop)
        end
    end
end
function Panel:ExportState() return {baseline=self.baseline,height=self.height,history=self.history,noticed=self.noticed} end
function Panel:AfterReload(s)
    if s then self.baseline=s.baseline; self.height=s.height; self.history=s.history; self.noticed=s.noticed end
end
return Panel
