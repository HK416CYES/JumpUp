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
function ShopButton:Buy()
    local game=GameBridge.Game()
    if not game then GameBridge.TraceWarning('Shop', 'Buy without GameManager'); return end
    self.cs.isSkillEnabled=true; game:AddCoin(-self.cs.costValue); GameBridge.PlaySound(CS.AudioConfig.BuyOrSell)
end
function ShopButton:Btn_Skill_DoubleJump() local player=GameBridge.Player(); if player then self:Buy(); player.isDoubleJumpEnabled=true end end
function ShopButton:Btn_Skill_SuperJump(value) local player=GameBridge.Player(); if player then self:Buy(); player.jumpForce=player.jumpForce*value end end
function ShopButton:Btn_Skill_DoubleCoin() local game=GameBridge.Game(); if game then self:Buy(); game.isDoubleCoinEnabled=true end end
return ShopButton
