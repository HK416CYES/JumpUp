local Panel=Class('ShopPanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:Awake() assert(self.cs.coinsText,'Shop missing coins text'); self:BeginRound() end
function Panel:BeginRound()
    for i=0,self.cs.skills.Length-1 do
        local skill=self.cs.skills[i]
        skill.isSkillEnabled=false
        skill.btnIsBuied:SetActive(false)
    end
end
function Panel:OnShow()
    local game=GameBridge.Game()
    if game then self.cs.coinsText.text=tostring(game.coins) end
end
function Panel:ClickBtn(action)
    if action=='HideShop_Btn' then
        GameUI.CloseWindow(GameUI.Shop,function()
            if GameUI.CurrentWindowId~=nil then return end
            local game=GameBridge.Game()
            if game then game:Resume(false); GameBridge.PlaySound(CS.AudioConfig.CloseShop) end
        end)
    end
end
function Panel:ExportState() return {} end
function Panel:AfterReload(s) end
return Panel
