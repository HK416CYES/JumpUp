local Manager=Class('PlatformCreateManager')
function Manager:ctor(cs) self.cs=cs; self.allWeight=0; self.ready=false end
function Manager:Awake()
    GameBridge.Trace('PlatformManager', 'Awake prefabCount='..tostring(self.cs.platformPrefabs and self.cs.platformPrefabs.Length or -1)..' active='..tostring(self.cs.platformsActive and self.cs.platformsActive.Count or -1))
end
function Manager:Start()
    local loaded=0
    for i=0,self.cs.platformPrefabs.Length-1 do
        local p=self.cs.platformPrefabs[i]
        local name=p.platformObject and p.platformObject.name or p.platformName
        local prefab=GameBridge.LoadPrefab('Assets/ArtRes/prefab/'..name..'.prefab')
        if prefab then p.platformObject=prefab; self.cs.platformPrefabs[i]=p; loaded=loaded+1
        else GameBridge.TraceWarning('PlatformManager', 'Prefab load failed: '..tostring(name)) end
    end
    local coinName=self.cs.coinObject and self.cs.coinObject.name or 'Coin'
    local coin=GameBridge.LoadPrefab('Assets/ArtRes/prefab/'..coinName..'.prefab')
    if coin then self.cs.coinObject=coin
    else GameBridge.TraceWarning('PlatformManager', 'Coin prefab load failed: '..tostring(coinName)) end
    self:CalculateWeight(); self.ready=true
    GameBridge.Trace('PlatformManager', 'Start ready='..tostring(self.ready)..' loaded='..loaded..' totalWeight='..self.allWeight..' active='..self.cs.platformsActive.Count)
end
function Manager:CalculateWeight()
    self.allWeight=0
    for i=0,self.cs.platformPrefabs.Length-1 do self.allWeight=self.allWeight+self.cs.platformPrefabs[i].weight end
end
function Manager:CreateNewPlatform()
    GameBridge.NormalizeActivePlatforms(self.cs)
    if not self.ready then GameBridge.TraceWarning('PlatformManager', 'Create blocked: manager is not ready'); return end
    if self.allWeight<=0 then GameBridge.TraceWarning('PlatformManager', 'Create blocked: total platform weight is '..self.allWeight); return end
    if self.cs.platformsActive.Count==0 then GameBridge.TraceWarning('PlatformManager', 'Create blocked: no active platform anchor'); return end
    local roll=Random.Range(1,self.allWeight+1); local total=0; local selected=self.cs.platformPrefabs[0]
    for i=0,self.cs.platformPrefabs.Length-1 do local p=self.cs.platformPrefabs[i]; total=total+p.weight; if roll<=total then selected=p; break end end
    local last=self.cs.platformsActive[self.cs.platformsActive.Count-1].transform.position
    if self.last and self.last.y>last.y then last=self.last end
    local left=Random.Range(0,2)==0; local y=last.y+Random.Range(self.cs.minHeight,self.cs.maxHeight)
    local minx,maxx
    if left then
        minx=Mathf.Max(self.cs.minX,last.x-selected.maxDisX)
        maxx=last.x-selected.minDisX
        -- Match the original C# fallback: if left has no space, generate right of the anchor.
        if maxx<minx then minx=last.x+selected.minDisX; maxx=Mathf.Min(self.cs.maxX,last.x+selected.maxDisX) end
    else
        minx=last.x+selected.minDisX
        maxx=Mathf.Min(self.cs.maxX,last.x+selected.maxDisX)
        -- Match the original C# fallback: if right has no space, generate left of the anchor.
        if minx>maxx then maxx=last.x-selected.minDisX; minx=Mathf.Max(self.cs.minX,last.x-selected.maxDisX) end
    end
    local pos=Vector3(Random.Range(minx,maxx),y,0); self.last=pos
    local obj=GameBridge.GetPooled(selected.platformObject,selected.platformObject.name,pos,Quaternion.identity)
    if not obj then GameBridge.TraceWarning('PlatformManager', 'Pool returned null for '..tostring(selected.platformObject and selected.platformObject.name)); return end
    local platform=obj:GetComponent(typeof(CS.Platform)); if platform then platform:ActivateAsRuntimePlatform()
    else GameBridge.TraceWarning('PlatformManager', 'Spawned object has no Platform adapter: '..obj.name) end
    if Random.Range(1,101)<=self.cs.coinProbability then GameBridge.GetPooled(self.cs.coinObject,self.cs.coinObject.name,pos+Vector3.up,Quaternion.identity) end
    GameBridge.Trace('PlatformManager', 'Created '..obj.name..' at=('..string.format('%.2f',pos.x)..','..string.format('%.2f',pos.y)..') anchor=('..string.format('%.2f',last.x)..','..string.format('%.2f',last.y)..') active='..self.cs.platformsActive.Count)
end
function Manager:GetPoolName(platform)
    for i=0,self.cs.platformPrefabs.Length-1 do local p=self.cs.platformPrefabs[i]; if p.platformObject and (platform.name==p.platformObject.name or platform.name==p.platformObject.name..'(Clone)') then return p.platformObject.name end end
    return platform.name
end
function Manager:GetCoinPoolName() return self.cs.coinObject and self.cs.coinObject.name or nil end
function Manager:ExportState() return { last=self.last, ready=self.ready } end
function Manager:AfterReload(state) self.last=state.last; self.ready=state.ready; self:CalculateWeight() end
return Manager
