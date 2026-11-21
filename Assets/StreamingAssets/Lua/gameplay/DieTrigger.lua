local DieTrigger = Class('DieTrigger')
function DieTrigger:ctor(cs) self.cs = cs end
function DieTrigger:OnTriggerEnter2D(collision)
    if collision:CompareTag('Player') then
        GameBridge.ShowDead()
        local game=GameBridge.Game()
        if game then game:Pause(true) else GameBridge.TraceWarning('Death', 'Player died without GameManager') end
    end
end
return DieTrigger
