local Camera=Class('CaremaController')
function Camera:ctor(cs) self.cs=cs; self.velocity=Vector3.zero end
function Camera:LateUpdate()
    if not self.cs.target then return end
    local p=Vector3(self.cs.target.position.x+self.cs.offset.x,self.cs.target.position.y+self.cs.offset.y,self.cs.transform.position.z)
    if self.cs.enableBoundaries then p.x=Mathf.Clamp(p.x,self.cs.minXBoundary,self.cs.maxXBoundary) end
    self.cs.transform.position=Vector3.SmoothDamp(self.cs.transform.position,p,self.velocity,self.cs.smoothTime)
end
function Camera:SetTarget(target) self.cs.target=target end
function Camera:ExportState() return { velocity=self.velocity } end
function Camera:AfterReload(s) self.velocity=s.velocity or Vector3.zero end
return Camera
