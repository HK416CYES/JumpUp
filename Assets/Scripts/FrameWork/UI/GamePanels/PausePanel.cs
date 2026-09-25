using TMPro;

public class PausePanel : BasePanel
{
    private ScreenManager _screenManager;

    protected override void Awake()
    {
        base.Awake();
        _screenManager = GetComponent<ScreenManager>();
        foreach (var dropdown in GetComponentsInChildren<TMP_Dropdown>(true))
            if (dropdown.name == "ScreenMode_Dropdown")
                dropdown.onValueChanged.AddListener(_ => _screenManager.DropDown_ScreenModeChange());
    }

    public override void ShowMe() { }

    public override void HideMe() { }

    protected override void ClickBtn(string btnName)
    {
        switch (btnName)
        {
            case "Resume_Btn": GameManager.Instance.Btn_ResumeGame(); break;
            case "Quit_Btn": GameManager.Instance.Btn_QuitGame(); break;
            case "Btn_Apply": _screenManager.Btn_Apply(); break;
            case "Btn_Reset": _screenManager.Btn_Reset(); break;
        }
    }
}
