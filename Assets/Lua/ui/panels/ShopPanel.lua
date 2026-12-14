local Panel=Class('ShopPanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:Awake() assert(self.cs.coinsText,'Shop missing coins text'); self:BeginRound() end
function Panel:BeginRound()
    for i=0,self.cs.skills.Length-1 do
        local skill=self.cs.skills[i]
        local action=skill:GetComponent(typeof(UI.Button)).onClick:GetPersistentMethodName(0)
        assert(action ~= '', 'Shop skill requires a purchase action')
        skill.isSkillEnabled=JumpUpPurchasedSkills[action] == true
        skill.btnIsBuied:SetActive(skill.isSkillEnabled)
    end
end
function Panel:OnShow()
    self:BeginRound()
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
