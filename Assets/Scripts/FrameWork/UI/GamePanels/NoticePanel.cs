public class NoticePanel : LuaPanelAdapter
{
    protected override string LuaPanelModule => "ui.panels.NoticePanel";
    public override void ShowMe() => Call("ShowMe");
    public override void HideMe() => Call("HideMe");
}
