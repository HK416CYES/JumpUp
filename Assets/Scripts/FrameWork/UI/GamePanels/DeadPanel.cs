public class DeadPanel : BasePanel
{
    public override void ShowMe() { }

    public override void HideMe() { }

    protected override void ClickBtn(string btnName)
    {
        if (btnName == "Restart_Btn") GameManager.Instance.Btn_RestartGame();
        else if (btnName == "Quit_Btn") GameManager.Instance.Btn_QuitGame();
    }
}
