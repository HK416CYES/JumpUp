public class DeadPanel : LuaPanelAdapter
{
    protected override string LuaPanelModule => "ui.panels.DeadPanel";
    public override void ShowMe() => Call("ShowMe");
    public override void HideMe() => Call("HideMe");
}
