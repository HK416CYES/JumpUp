public class ShopPanel : LuaWindowAdapter
{
    protected override string LuaPanelModule => "ui.panels.ShopPanel";
    public TMPro.TMP_Text coinsText;
    public ShopButton[] skills;
}
