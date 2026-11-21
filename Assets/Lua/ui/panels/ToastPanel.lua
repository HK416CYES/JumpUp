local Panel=Class('ToastPanel')
function Panel:ctor(cs) self.cs=cs; self.remaining=0; self.duration=0 end
function Panel:Present(text,seconds,icon)
    self.cs:SetMessage(text,icon)
    self.duration=seconds; self.remaining=seconds; self.timing=true
end
function Panel:Update()
    if not self.timing then return end
    if self.duration<=0 then self.cs.timer.fillAmount=1; return end
    self.remaining=self.remaining-Time.unscaledDeltaTime
    self.cs.timer.fillAmount=math.max(0,self.remaining/self.duration)
    if self.remaining<=0 then self.timing=false; GameUI.HidePanel(GameUI.Toast) end
end
function Panel:ExportState() return {remaining=self.remaining,duration=self.duration,timing=self.timing} end
function Panel:AfterReload(s)
    if s then self.remaining=s.remaining; self.duration=s.duration; self.timing=s.timing end
end
return Panel
