local Wall = Class('Wall')
function Wall:ctor(cs) self.cs = cs end
function Wall:Update()
    local player = GameBridge.Player()
    if player then self.cs.transform.position = Vector2(self.cs.transform.position.x, player.transform.position.y) end
end
return Wall
