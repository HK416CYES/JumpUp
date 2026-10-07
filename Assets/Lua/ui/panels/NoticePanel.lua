local Panel=Class('NoticePanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:Awake()
    self.toggle=GameBridge.GetToggle(self.cs,'Toggle_NoAgain')
    if self.toggle then self.toggle.isOn=GameBridge.GetNoticeNoAgain() end
end
function Panel:ShowMe() end
function Panel:HideMe() end
function Panel:ClickBtn(name)
    if name=='Btn_Confirm' then
        GameBridge.SaveNoticeNoAgain(self.toggle and self.toggle.isOn or false)
        GameBridge.HideNotice()
    end
end
return Panel
