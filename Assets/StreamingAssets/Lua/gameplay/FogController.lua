local Fog=Class('FogController')
function Fog:ctor(cs) self.cs=cs end
function Fog:Update()
    local player=GameBridge.Player()
    if not player then return end
    local add=self.cs.MoveSpeed*Time.deltaTime*(self.cs.isGoRight and 1 or -1)
    local fogs={self.cs.Fog1,self.cs.Fog2,self.cs.Fog3}
    for _,fog in ipairs(fogs) do if fog then fog.transform.position=fog.transform.position+Vector3(add,0,0) end end
    local y=player.transform.position.y
    GameBridge.SetFogAlpha(Mathf.Abs(y-self.cs.transform.position.y)>17 and 0 or 1-Mathf.Abs(y-self.cs.transform.position.y)/17)
    if y-self.cs.transform.position.y>25 then self.cs.transform.position=player.transform.position+Vector3(0,Random.Range(70,200),0); self.cs.isCrossed=true else self.cs.isCrossed=false end
end
return Fog
