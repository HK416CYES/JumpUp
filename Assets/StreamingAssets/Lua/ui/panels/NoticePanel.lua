local Panel=Class('NoticePanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:Awake() assert(self.cs.noAgain,'Notice missing toggle') end
function Panel:OnShow() self.cs.noAgain:SetIsOnWithoutNotify(GameBridge.GetNoticeNoAgain()) end
function Panel:ClickBtn(action)
    if action=='Btn_Confirm' then
        GameBridge.SaveNoticeNoAgain(self.cs.noAgain.isOn)
        GameBridge.HideNotice()
    end
end
function Panel:ExportState() return {} end
function Panel:AfterReload(s) end
return Panel
