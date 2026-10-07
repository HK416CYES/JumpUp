local Panel=Class('NoticePanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:Awake()
    self.toggle=self.cs:GetControl(typeof(UI.Toggle),'Toggle_NoAgain')
end
function Panel:ShowMe() end
function Panel:HideMe() end
function Panel:ClickBtn(name) if name=='Btn_Confirm' then GameBridge.HideNotice() end end
return Panel
