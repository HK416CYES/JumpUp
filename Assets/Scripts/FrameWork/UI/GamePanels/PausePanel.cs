public class PausePanel : LuaPanelAdapter
{
    protected override string LuaPanelModule => "ui.panels.PausePanel";
    public override void ShowMe() => Call("ShowMe");
    public override void HideMe() => Call("HideMe");
}
