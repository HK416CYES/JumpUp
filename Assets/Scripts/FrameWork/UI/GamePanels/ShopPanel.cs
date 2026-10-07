public class ShopPanel : LuaPanelAdapter
{
    protected override string LuaPanelModule => "ui.panels.ShopPanel";
    public override void ShowMe() => Call("ShowMe");
    public override void HideMe() => Call("HideMe");
}
