local ShopButton = Class('ShopButton')
function ShopButton:ctor(cs) self.cs=cs end
function ShopButton:Start() self.button = self.cs:GetComponent(typeof(UI.Button)); self.button.enabled = false end
function ShopButton:Update()
    self.cs.cost.text = tostring(self.cs.costValue)
    if self.cs.isSkillEnabled then self.cs.btnIsBuied:SetActive(true); self.button.enabled=false; return end
    local game=GameBridge.Game()
    local canBuy=game and game.coins >= self.cs.costValue
    self.cs.btnMask:SetActive(not canBuy); self.button.enabled=canBuy
end
function ShopButton:Buy(action)
    local game=GameBridge.Game()
    if not game or JumpUpPurchasedSkills[action] or game.coins<self.cs.costValue then return false end
    JumpUpPurchasedSkills[action]=true
    self.cs.isSkillEnabled=true; game:AddCoin(-self.cs.costValue); GameBridge.PlaySound(CS.AudioConfig.BuyOrSell)
    GameUI.RefreshShop()
    return true
end
function ShopButton:Btn_Skill_DoubleJump() local player=GameBridge.Player(); if player and self:Buy('Btn_Skill_DoubleJump') then player.isDoubleJumpEnabled=true end end
function ShopButton:Btn_Skill_SuperJump(value) local player=GameBridge.Player(); if player and self:Buy('Btn_Skill_SuperJump') then player.jumpForce=player.jumpForce*value end end
function ShopButton:Btn_Skill_DoubleCoin() local game=GameBridge.Game(); if game and self:Buy('Btn_Skill_DoubleCoin') then game.isDoubleCoinEnabled=true end end
function ShopButton:ExportState() return {} end
function ShopButton:AfterReload(s) self.button=self.cs:GetComponent(typeof(UI.Button)) end
return ShopButton
