local Platform = Class('Platform')
function Platform:ctor(cs) self.cs=cs end
function Platform:Start() self:Register() end
function Platform:OnEnable() self:Register() end
function Platform:OnDisable()
    local m=GameBridge.PlatformManager()
    if m then m.platformsActive:Remove(self.cs) end
end
function Platform:Register()
    local m=GameBridge.PlatformManager()
    if m and not self.cs.isdefult and not m.platformsActive:Contains(self.cs) then
        m.platformsActive:Add(self.cs)
        GameBridge.NormalizeActivePlatforms(m)
        GameBridge.Trace('Platform', 'registered name='..self.cs.name..' active='..m.platformsActive.Count)
    elseif not m then GameBridge.TraceWarning('Platform', 'Register without PlatformCreateManager: '..self.cs.name) end
end
function Platform:ActivateAsRuntimePlatform() self.cs.isdefult=false; self:Register() end
function Platform:Update()
    local p=GameBridge.Player()
    if p and p.transform.position.y-self.cs.transform.position.y>6 then
        -- Keep the original rule even when the player transform is moved directly in Scene view.
        GameBridge.SyncDeathTriggerToPlatform(self.cs)
        local m=GameBridge.PlatformManager()
        if not m then GameBridge.TraceWarning('Platform', 'recycle without PlatformCreateManager'); return end
        GameBridge.Trace('Platform', 'recycle name='..self.cs.name..' y='..self.cs.transform.position.y..' active='..m.platformsActive.Count)
        m.platformsActive:Remove(self.cs); m:CreateNewPlatform()
        if not GameBridge.PushPooled(self.cs.gameObject,m:GetPoolName(self.cs)) then GameObject.Destroy(self.cs.gameObject) end
    end
end
return Platform
