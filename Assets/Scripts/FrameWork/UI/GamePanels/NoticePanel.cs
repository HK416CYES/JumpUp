using UnityEngine.UI;

public class NoticePanel : BasePanel
{
    private Toggle _noAgainToggle;

    protected override void Awake()
    {
        base.Awake();
        _noAgainToggle = GetControl<Toggle>("Toggle_NoAgain");
        if (_noAgainToggle != null)
            _noAgainToggle.onValueChanged.AddListener(global::UIManager.Instance.Toggle_SaveState);
    }

    public override void ShowMe() { }

    public override void HideMe() { }

    protected override void ClickBtn(string btnName)
    {
        if (btnName == "Btn_Confirm") global::UIManager.Instance.Btn_HideNoticePanel();
    }
}
