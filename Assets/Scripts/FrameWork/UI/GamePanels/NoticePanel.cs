using UnityEngine.UI;
using UnityEngine;

public class NoticePanel : BasePanel
{
    private Toggle _noAgainToggle;

    protected override void Awake()
    {
        base.Awake();
        _noAgainToggle = GetControl<Toggle>("Toggle_NoAgain");
        if (_noAgainToggle != null)
            _noAgainToggle.onValueChanged.AddListener(isOn => {
                PlayerPrefs.SetInt("NoticeNoAgain", isOn ? 1 : 0);
                PlayerPrefs.Save();
            });
    }

    public override void ShowMe() { }

    public override void HideMe() { }

    protected override void ClickBtn(string btnName)
    {
        if (btnName == "Btn_Confirm") MyFrameWork.UIManager.Instance.HidePanel<NoticePanel>();
    }
}
