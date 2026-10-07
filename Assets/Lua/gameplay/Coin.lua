local Coin = Class('Coin')
function Coin:ctor(cs) self.cs = cs end
function Coin:Update()
    local player = GameBridge.Player()
    if player and player.transform.position.y - self.cs.transform.position.y > 6 then self:Recycle() end
end
function Coin:OnTriggerEnter2D(collision)
    if collision:CompareTag('Player') then
        local game = GameBridge.Game()
        if not game then GameBridge.TraceWarning('Coin', 'collision without GameManager'); self:Recycle(); return end
        game:AddCoin(game.isDoubleCoinEnabled and 2 or 1)
        GameBridge.PlaySound(CS.AudioConfig.GetCoinSound)
        GameBridge.Trace('Coin', 'collected name='..self.cs.name..' total='..game.coins)
        self:Recycle()
    end
end
function Coin:Recycle()
    local manager = GameBridge.PlatformManager()
    if not manager then GameBridge.TraceWarning('Coin', 'Recycle without PlatformCreateManager; destroy'); GameObject.Destroy(self.cs.gameObject); return end
    if not GameBridge.PushPooled(self.cs.gameObject, manager:GetCoinPoolName()) then GameObject.Destroy(self.cs.gameObject) end
end
return Coin
