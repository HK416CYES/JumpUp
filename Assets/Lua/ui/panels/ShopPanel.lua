local Panel=Class('ShopPanel')
function Panel:ctor(cs) self.cs=cs end
function Panel:ShowMe()
    local text=self.cs:GetComponentInChildren(typeof(TMP.TextMeshProUGUI),true)
    local game=GameBridge.Game()
    if text and game then text.text=tostring(game.coins) end
end
function Panel:HideMe() end
function Panel:ClickBtn(name) if name=='HideShop_Btn' then GameBridge.HideShop() end end
return Panel
